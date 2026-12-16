using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using Microsoft.Web.WebView2.Core;

partial class WorkspaceCommandsTest {
    [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr window, out RectangleEdges rect);
    [StructLayout(LayoutKind.Sequential)] struct RectangleEdges { public int Left,Top,Right,Bottom; }
    static async Task CaptureLineup(string outdir) {
        Exception failure = null;
        bool saved = false;
        using(var timer = new System.Windows.Forms.Timer()) {
            timer.Interval = 200;
            timer.Tick += async (sender, args) => {
                var dialog = Application.OpenForms.Cast<Form>().FirstOrDefault(f => f.Name == "StreamLineup");
                if(dialog == null) return;
                timer.Stop();
                try {
                    var input = (TextBox) Field(dialog,"paste");
                    input.Text = "https://example.org/live/basketball" + Environment.NewLine + "https://example.org/live/soccer";
                    dialog.GetType().GetMethod("Rebuild", Members).Invoke(dialog,null);
                    var grid = (DataGridView) Field(dialog,"grid");
                    Check(grid.Rows.Count==2,"Expected two previewed streams");
                    grid.Rows[0].Cells["Player"].Value="Basketball";
                    grid.Rows[1].Cells["Player"].Value="Soccer";
                    grid.EndEdit();
                    ((Button) Field(dialog,"open")).Focus();
                    await Task.Delay(300);
                    dialog.Update();
                    RectangleEdges r;
                    Check(GetWindowRect(dialog.Handle,out r),"Dialog bounds");
                    using(var img=new Bitmap(r.Right-r.Left,r.Bottom-r.Top,PixelFormat.Format32bppRgb)){
                        using(var g=Graphics.FromImage(img)){
                            var h=g.GetHdc();
                            try{Check(PrintWindow(dialog.Handle,h,2),"Dialog capture failed");}
                            finally{g.ReleaseHdc(h);}
                        }
                        Directory.CreateDirectory(outdir);
                        img.Save(Path.Combine(outdir,"open-streams.png"),ImageFormat.Png);
                    }
                    saved=true;
                } catch(Exception e) { failure=e; }
                finally { dialog.DialogResult=DialogResult.Cancel;dialog.Close(); }
            };
            timer.Start();
            Call("PromptStreams");
        }
        if(failure!=null)throw failure;
        Check(saved,"Dialog capture missing");
    }
    static async Task CaptureExample(string example, string outdir) {
        if(example=="open-streams"){ await CaptureLineup(outdir); return; }
        string[] ids = example=="sports" ? new[]{"basketball","football"}
                          : example=="esports" ? new[]{"broadcast","pov","camera"}
                          : example=="live" ? new[]{"harbor","music"}
                          : new[]{"basketball","football","music"};
        desk.Width=1120;desk.Height=690;
        desk.ShowInTaskbar=true;
        var hooked=new HashSet<Form>();
        desk.MdiChildActivate+=(s,e)=>{var p=desk.ActiveMdiChild;if(p!=null&&hooked.Add(p))Attach(p);};
        var panes=new List<Form>();
        foreach(var id in ids) {
            var p=Open(id,new Rectangle(5,5,490,350),id==ids[0]?65:15,false);
            panes.Add(p);
            bool ready=false;
            for(int i=0;i<220;i++){
                if(View(p).CoreWebView2!=null && await View(p).ExecuteScriptAsync("!!document.images[0] && document.images[0].complete && document.images[0].naturalWidth>100")=="true"){ready=true;break;}
                await Task.Delay(90);
            }
            Check(ready,"Sample feed failed: "+id);
        }
        panes[0].Activate();
        Call("TilePages");
        if(example=="sports"){
            foreach(ToolStripItem item in desk.MainMenuStrip.Items)
                Console.WriteLine("{0} {1}",item.Text,item.Bounds);
        }
        if(example=="fullscreen"){
            var screen=Screen.FromControl(desk).Bounds;
            Cursor.Position=new Point(screen.Left+screen.Width/2,screen.Top+screen.Height/2);
            Call("SetTheater",true);
            await Task.Delay(2300);
            var overlay=(Form)Field(desk,"theaterControls");
            Check(overlay == null || !overlay.Visible || overlay.Opacity < 0.03,"Fullscreen toolbar should be hidden");
        }
        await Task.Delay(300);
        if(example=="context"){
            var p=panes[0];
            Call("ShowPaneMenu",p,Mixer(p),View(p).PointToScreen(new Point(32,24)),null);
            await Task.Delay(250);
        }
        RectangleEdges r;Check(GetWindowRect(desk.Handle,out r),"window bounds");
        Directory.CreateDirectory(outdir);
        using(var image=new Bitmap(r.Right-r.Left,r.Bottom-r.Top,PixelFormat.Format32bppRgb)){
            using(var g=Graphics.FromImage(image)){
                var h=g.GetHdc();bool painted;
                try{painted=PrintWindow(desk.Handle,h,2);}finally{g.ReleaseHdc(h);}
                Check(painted,"Could not capture native window");
                // Capture each actual WebView independently as Windows composition can omit GPU child surfaces.
                foreach(var pane in panes){
                    var view=View(pane);var pt=view.PointToScreen(Point.Empty);
                    using(var ms=new MemoryStream()){
                        await view.CoreWebView2.CapturePreviewAsync(CoreWebView2CapturePreviewImageFormat.Png,ms);
                        ms.Position=0;using(var child=Image.FromStream(ms)){
                            g.DrawImage(child,new Rectangle(pt.X-r.Left,pt.Y-r.Top,view.ClientSize.Width,view.ClientSize.Height));
                        }
                    }
                }
            }
            if(example=="context"){
                var popup=(ContextMenuStrip)Field(desk,"openPaneMenu");
                Check(popup!=null && popup.Visible,"Missing pane menu");
                using(var snap=new Bitmap(popup.Width,popup.Height)){
                    using(var g=Graphics.FromImage(snap)){
                        var h=g.GetHdc();
                        try{Check(PrintWindow(popup.Handle,h,2),"Menu capture failed");}finally{g.ReleaseHdc(h);}
                    }
                    using(var g=Graphics.FromImage(image))g.DrawImageUnscaled(snap,popup.Left-r.Left,popup.Top-r.Top);
                }
                popup.Close();
            }
            image.Save(Path.Combine(outdir,example+".png"),ImageFormat.Png);
        }
    }
}
