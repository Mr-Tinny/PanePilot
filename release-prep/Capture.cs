using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using Microsoft.Web.WebView2.Core;

partial class WorkspaceCommandsTest {
    [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr window, out RectangleEdges rect);
    [StructLayout(LayoutKind.Sequential)] struct RectangleEdges { public int Left,Top,Right,Bottom; }
    static async Task CaptureExample(string example, string outdir) {
        string[] ids=example=="sports"?new[]{"basketball","football"}:example=="esports"?new[]{"broadcast","pov","camera"}:new[]{"harbor","music"};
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
        await Task.Delay(300);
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
            image.Save(Path.Combine(outdir,example+".png"),ImageFormat.Png);
        }
    }
}
