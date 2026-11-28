using System;
using System.Collections;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

partial class WorkspaceCommandsTest {
    const BindingFlags Members = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
    static Form desk;
    static string fixture;

    [STAThread]
    static int Main(string[] args) {
        Application.EnableVisualStyles();
        string profile = Path.GetFullPath(args[0]);
        fixture = Path.GetFullPath(args[1]);
        Directory.CreateDirectory(profile);
        var assembly = Assembly.LoadFrom(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "PanePilot.exe"));
        var deskType = assembly.GetType("Desk", true);
        deskType.GetField("folder", BindingFlags.Static | BindingFlags.NonPublic).SetValue(null, profile);
        desk = (Form)Activator.CreateInstance(deskType, Members, null, new object[] { false }, null);
        desk.ShowInTaskbar = false;
        desk.StartPosition = FormStartPosition.Manual;
        var screen = Screen.PrimaryScreen.WorkingArea;
        desk.Bounds = new Rectangle(screen.Left, screen.Top, Math.Min(screen.Width, 1200), Math.Min(screen.Height, 800));
        Console.WriteLine("Testing {0} on desktop {1}, session {2}", assembly.GetName().Version, screen, Process.GetCurrentProcess().SessionId);
        int result = 1;
        desk.Shown += async (s, e) => {
            try {
                await TestCaptionPaint();
                result = 0;
            } catch (Exception error) {
                Console.Error.WriteLine(error);
                try {
                    SaveFailureScreenshot(args[2]);
                } catch (Exception captureError) {
                    Console.Error.WriteLine("Could not save the failure screenshot: " + captureError.Message);
                }
            } finally {
                desk.Close();
            }
        };
        Application.Run(desk);
        return result;
    }

    static void SaveFailureScreenshot(string path) {
        // Capture the displayed client pixels before closing or repainting either pane.
        var bounds = Rectangle.Intersect(desk.RectangleToScreen(desk.ClientRectangle), SystemInformation.VirtualScreen);
        if (bounds.IsEmpty || bounds.Width <= 0 || bounds.Height <= 0)
            throw new InvalidOperationException("The test window has no visible client area.");
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        using (var image = new Bitmap(bounds.Width, bounds.Height)) {
            using (var graphics = Graphics.FromImage(image)) {
                graphics.CopyFromScreen(bounds.Location, Point.Empty, bounds.Size);
            }
            image.Save(path, System.Drawing.Imaging.ImageFormat.Png);
        }
        Console.WriteLine("Saved {0} x {1} failure screenshot: {2}", bounds.Width, bounds.Height, path);
    }

    static void Check(bool condition, string message) {
        if (!condition) throw new InvalidOperationException(message);
    }

    static object Field(object instance, string name) {
        return instance.GetType().GetField(name, Members).GetValue(instance);
    }

    static object Call(string name, params object[] args) {
        return desk.GetType().GetMethod(name, Members).Invoke(desk, args);
    }

    static object Mixer(Form pane) { return ((IDictionary)Field(desk, "mixers"))[pane]; }
    static WebView2 View(Form pane) { return (WebView2)Field(Mixer(pane), "View"); }
    static TrackBar Level(Form pane) { return (TrackBar)Field(Mixer(pane), "Volume"); }
    static TrackBar TitleLevel(object pane) { return (TrackBar)Field(Field(pane, "titleVolume"), "Slider"); }

    static Form Open(string id, Rectangle bounds, int volume, bool muted) {
        Form pane = null;
        Call("Open", new Uri("https://workspace.test/stream.html?" + id), bounds, volume, muted, (Action<Form>)(p => pane = p));
        return pane;
    }

    static void Attach(Form pane) {
        var view = View(pane);
        Action map = () => view.CoreWebView2.SetVirtualHostNameToFolderMapping("workspace.test", fixture, CoreWebView2HostResourceAccessKind.Allow);
        if (view.CoreWebView2 != null) map();
        else view.CoreWebView2InitializationCompleted += (s, e) => {
            if (e.IsSuccess) map();
            else Console.Error.WriteLine("WebView2 initialization failed: " + e.InitializationException);
        };
    }

    static async Task Ready(Form pane) {
        var view = View(pane);
        var elapsed = Stopwatch.StartNew();
        while (elapsed.Elapsed < TimeSpan.FromSeconds(40)) {
            if (view.CoreWebView2 != null && await view.ExecuteScriptAsync("!!window.v && v.currentTime > 0.1") == "true") return;
            await Task.Delay(100);
        }
        throw new TimeoutException("Local video did not start in " + pane.Text);
    }

    static async Task PlayerFullscreen(Form pane, bool enter) {
        var view = View(pane);
        string script = enter ? "v.requestFullscreen().then(()=>true)" : "document.exitFullscreen().then(()=>true)";
        string result = await view.CoreWebView2.CallDevToolsProtocolMethodAsync("Runtime.evaluate",
            "{\"expression\":\"" + script + "\",\"userGesture\":true,\"awaitPromise\":true}");
        for (int i = 0; i < 100; i++) {
            if (view.CoreWebView2.ContainsFullScreenElement == enter && (bool)Field(pane, "playerFullscreen") == enter) return;
            await Task.Delay(50);
        }
        throw new TimeoutException("Player did not change fullscreen state: " + result);
    }

    static void Click(string group, string itemName) {
        var menu = desk.MainMenuStrip.Items.OfType<ToolStripMenuItem>().Single(i => i.Text.Replace("&", "") == group);
        menu.ShowDropDown();
        var item = menu.DropDownItems.OfType<ToolStripMenuItem>().Single(i => i.Text == itemName);
        Check(item.Enabled, itemName + " disabled");
        item.PerformClick();
        menu.HideDropDown();
    }

    [StructLayout(LayoutKind.Sequential)] struct Thumb { public int Left, Top, Right, Bottom; }
    [DllImport("user32.dll", EntryPoint = "SendMessageW")] static extern IntPtr ThumbRect(IntPtr handle, int msg, IntPtr w, ref Thumb rect);
    [DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr handle, int msg, IntPtr w, IntPtr l);
    static IntPtr Pack(Point p) { return new IntPtr(unchecked((int)(((uint)(ushort)p.Y << 16) | (ushort)p.X))); }

    static Point GrabThumb(TrackBar slider) {
        var thumb = new Thumb();
        ThumbRect(slider.Handle, 0x419, IntPtr.Zero, ref thumb);
        var center = new Point((thumb.Left + thumb.Right) / 2, (thumb.Top + thumb.Bottom) / 2);
        SendMessage(slider.Handle, 0x201, (IntPtr)1, Pack(center));
        Check(slider.Capture, "Volume thumb did not capture pointer");
        return center;
    }

    static async Task CheckGain(Form pane, int expected) {
        for (int i = 0; i < 50; i++) {
            if (Level(pane).Value == expected && await View(pane).ExecuteScriptAsync("Math.round(v.volume*100)===" + expected) == "true") return;
            await Task.Delay(70);
        }
        throw new Exception("Player gain differs from " + expected);
    }
}
