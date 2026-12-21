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
            var away=new Point(screen.Left+screen.Width/5,screen.Bottom-90);
            Cursor.Position=away;
            Call("SetTheater",true);
            await Task.Delay(350);
            var overlay=(Form)Field(desk,"theaterControls");
            Cursor.Position=new Point(screen.Left+screen.Width/5,screen.Top+8);
            await WaitUntil(()=>overlay.Visible && overlay.Opacity>.99,"Top hover failed");
            var headers=overlay.Controls.Cast<Control>().Where(c=>c.GetType().Name=="FullscreenHeader"&&c.Visible).ToList();
            Check(headers.Count==panes.Count,"Expected all three pane headers");
            foreach(var header in headers){
                Check(header.Enabled&&header.Width>0&&header.Height>0,"Inactive header");
                Check(((Control)Field(header,"Bar")).Visible,"Pane controls missing");
            }
            Cursor.Position=away;
            await WaitUntil(()=>!overlay.Visible,"Toolbar did not fade on the video");
            var lower=headers.OrderByDescending(c=>c.Top).First();
            Check(lower.Top>screen.Height/3,"No lower row");
            Cursor.Position=new Point(overlay.Left+lower.Left+lower.Width/2,overlay.Top+lower.Top+4);
            await WaitUntil(()=>overlay.Visible&&overlay.Opacity>.99,"Lower pane hover failed");
            Check(headers.All(c=>c.Visible),"Lower pane failed to reveal all headers");
            Cursor.Position=away;
            await WaitUntil(()=>!overlay.Visible,"Toolbar did not fade after leaving the lower pane");
            Console.WriteLine("PASS All three Windows headers appeared from both top and lower row, then faded over the video.");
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
        if(example=="sports"){
            var settings=(ToolStripMenuItem)Field(desk,"preferences");
            var quality=settings.DropDownItems.OfType<ToolStripMenuItem>().Single(item=>item.Text=="Stream quality");
            var choices=quality.DropDownItems.OfType<ToolStripMenuItem>().ToArray();
            Check((int)Field(desk,"streamQuality")==-1 && choices.Length==8,"Default stream quality");
            var view=View(panes[0]);
            await view.ExecuteScriptAsync(@"(()=>{
                const v=document.createElement('video');
                Object.defineProperty(v,'readyState',{value:3});
                v.style.cssText='display:block;position:fixed;inset:0;width:320px;height:180px';
                v.plyr={media:v,quality:480,options:{quality:[360,480,720,1080]}};
                document.body.appendChild(v);
                window.fixturePlayer=v.plyr;
            })()");
            await Task.Delay(1400);
            Check(await view.ExecuteScriptAsync("window.fixturePlayer.quality")=="1080","Highest available on new player");
            choices.Single(i=>i.Text=="Up to 720p").PerformClick();
            await Task.Delay(1400);
            Check(await view.ExecuteScriptAsync("window.fixturePlayer.quality")=="720","Apply 720p ceiling");
            await view.ExecuteScriptAsync("window.fixturePlayer.quality=480;window.fixturePlayer.media.dispatchEvent(new Event('playing'))");
            await Task.Delay(1000);
            Check(await view.ExecuteScriptAsync("window.fixturePlayer.quality")=="480","Manual choice preserved");
            choices.Single(i=>i.Text=="Use website default").PerformClick();
            Check((int)Field(desk,"streamQuality")==0,"Website default command");
            Console.WriteLine("PASS Windows stream quality menu, highest, 720p, manual override, website default");
        }

    }
}
