using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

class StackPictureTest {
    const BindingFlags Flags=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public;
    static Type type;
    static Form desk;
    static object Call(string name,params object[] args){return type.GetMethod(name,Flags).Invoke(desk,args);}
    static WebView2 Open(string name,int w,int h,string color){
        var uri=new Uri("https://pictures.test/"+name);
        Call("Open",uri,Rectangle.Empty,50,false,null);
        var f=desk.MdiChildren.Single(p=>uri.Equals(p.Tag));var v=f.Controls.OfType<WebView2>().Single();
        string html="<style>*{margin:0}body{background:black}video{width:100vw;height:100vh;object-fit:contain;display:block}</style><video id=v autoplay muted></video><script>const c=document.createElement('canvas');c.width="+w+";c.height="+h+";const g=c.getContext('2d');function draw(){g.fillStyle='"+color+"';g.fillRect(0,0,c.width,c.height)}draw();v.srcObject=c.captureStream(12);setInterval(draw,70)</script>";
        Action attach=()=>{var core=v.CoreWebView2;core.AddWebResourceRequestedFilter(uri.AbsoluteUri,CoreWebView2WebResourceContext.Document);
            core.WebResourceRequested+=(s,e)=>{if(e.Request.Uri==uri.AbsoluteUri)e.Response=core.Environment.CreateWebResourceResponse(new MemoryStream(Encoding.UTF8.GetBytes(html)),200,"OK","Content-Type: text/html");};};
        if(v.CoreWebView2!=null){attach();v.Reload();}else v.CoreWebView2InitializationCompleted+=(s,e)=>{if(e.IsSuccess)attach();};
        return v;
    }
    static async Task Picture(Form pane,bool upper){
        var v=pane.Controls.OfType<WebView2>().Single();
        using(var stream=new MemoryStream()){
            await v.CoreWebView2.CapturePreviewAsync(CoreWebView2CapturePreviewImageFormat.Png,stream);stream.Position=0;
            using(var b=new Bitmap(stream)){
                var pixel=b.GetPixel(b.Width/2,upper?b.Height-2:1);
                if(Math.Max(pixel.R,Math.Max(pixel.G,pixel.B))<150)
                    throw new Exception("Letterboxing at "+(upper?"upper":"lower")+" seam "+pixel+" viewport "+b.Size);
            }
        }
    }
    [STAThread] static int Main(string[] args){
        Application.EnableVisualStyles();
        type=Assembly.LoadFrom(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"PanePilot.exe")).GetType("Desk");
        type.GetField("folder",BindingFlags.NonPublic|BindingFlags.Static).SetValue(null,Path.GetFullPath(args[0]));
        desk=(Form)Activator.CreateInstance(type,Flags,null,new object[]{false},null);
        desk.Size=new Size(1100,760);desk.ShowInTaskbar=false;int result=1;
        desk.Shown+=async(s,e)=>{try{
            ((ToolStripMenuItem)type.GetField("reopen",Flags).GetValue(desk)).Checked=false;
            var a=Open("wide",640,360,"#28c877");var b=Open("standard",400,300,"#db6540");var main=Open("main",640,360,"#4163bb");
            foreach(var v in new[]{a,b,main}){
                bool ready=false;for(int i=0;i<100&&!ready;i++){await Task.Delay(75);ready=v.CoreWebView2!=null&&await v.ExecuteScriptAsync("!!window.v && v.currentTime>0")== "true";}
                if(!ready)throw new Exception("Test video did not play");
            }
            main.FindForm().Activate();Call("TilePages");Call("SetShare",.72);
            var upper=(Form)type.GetField("tileRight",Flags).GetValue(desk);var lower=(Form)type.GetField("tileBottom",Flags).GetValue(desk);
            foreach(bool full in new[]{false,true,false}){
                Call("SetTheater",full);await Task.Delay(220);
                await Picture(upper,true);await Picture(lower,false);
                var u=upper.Controls.OfType<WebView2>().Single();var l=lower.Controls.OfType<WebView2>().Single();
                var upperPicture=u.RectangleToScreen(u.ClientRectangle);
                var lowerPicture=l.RectangleToScreen(l.ClientRectangle);
                var mainPicture=main.RectangleToScreen(main.ClientRectangle);
                if(full){
                    if(lowerPicture.Top-upperPicture.Bottom!=1 || upperPicture.Left-mainPicture.Right!=1 || lowerPicture.Left-mainPicture.Right!=1)
                        throw new Exception("Expected one pixel between fullscreen pictures: "+mainPicture+" / "+upperPicture+" / "+lowerPicture);
                    if(main.FindForm().Padding!=Padding.Empty||upper.Padding!=new Padding(1,0,0,0)||lower.Padding!=new Padding(1,1,0,0))
                        throw new Exception("Unexpected outer border");
                }else{
                    var bar=lower.Controls.Cast<Control>().Single(c=>c.GetType().Name=="BrowserBar");
                    if(bar.Dock!=DockStyle.Top || (bar.Visible&&bar.Bottom>l.Top) || lower.Padding!=Padding.Empty || lowerPicture.Top<=upperPicture.Bottom)
                        throw new Exception("Lower title and address bar were not restored above the video");
                }
            }
            Console.WriteLine("PASS mixed-aspect videos keep a one-pixel fullscreen separator and restore the lower controls to the top.");
            lower.Close();
            Call("TilePages");Call("SetTheater",true);
            foreach(double split in new[]{.5,.68}){
                Call("SetShare",split);await Task.Delay(150);
                var pictures=desk.MdiChildren.Select(p=>p.Controls.OfType<WebView2>().Single())
                    .Select(v=>v.RectangleToScreen(v.ClientRectangle)).OrderBy(r=>r.Left).ToArray();
                var handle=(Panel)type.GetField("divider",Flags).GetValue(desk);
                if(pictures.Length!=2 || pictures[1].Left-pictures[0].Right!=1 ||
                    pictures[0].Top!=pictures[1].Top || pictures[0].Bottom!=pictures[1].Bottom || handle.Width<12)
                    throw new Exception("Two-pane fullscreen divider or resize target is incorrect");
            }
            upper.Close();await Task.Delay(150);Call("ArrangeFocus");
            var single=desk.MdiChildren.Single();
            if(single.Padding!=Padding.Empty)throw new Exception("A single pane retained a fullscreen border");
            Console.WriteLine("PASS two side-by-side pictures retain a one-pixel separator after resizing; a single picture has no inset.");
            result=0;
        }catch(Exception ex){Console.WriteLine(ex);}finally{desk.Close();}};
        Application.Run(desk);return result;
    }
}
