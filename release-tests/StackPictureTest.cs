using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

class StackPictureTest {
    const BindingFlags Flags=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public;
    static Type type;
    static Form desk;
    static object Call(string name,params object[] args){return type.GetMethod(name,Flags).Invoke(desk,args);}
    static string fixture;
    static WebView2 Open(string name){
        var uri=new Uri("https://workspace.test/stream.html?"+name);
        Form pane=null;
        Call("Open",uri,Rectangle.Empty,50,false,(Action<Form>)(p=>pane=p));
        var view=pane.Controls.OfType<WebView2>().Single();
        Action map=()=>view.CoreWebView2.SetVirtualHostNameToFolderMapping("workspace.test",fixture,CoreWebView2HostResourceAccessKind.Allow);
        if(view.CoreWebView2!=null)map();
        else view.CoreWebView2InitializationCompleted+=(s,e)=>{if(e.IsSuccess)map();};
        return view;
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
        fixture=Path.GetFullPath(args[1]);
        Directory.CreateDirectory(args[0]);
        type=Assembly.LoadFrom(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"PanePilot.exe")).GetType("Desk");
        type.GetField("folder",BindingFlags.NonPublic|BindingFlags.Static).SetValue(null,Path.GetFullPath(args[0]));
        desk=(Form)Activator.CreateInstance(type,Flags,null,new object[]{false},null);
        desk.StartPosition=FormStartPosition.Manual;
        var working=Screen.PrimaryScreen.WorkingArea;
        desk.Bounds=new Rectangle(working.X,working.Y,Math.Min(1100,working.Width),Math.Min(760,working.Height));desk.ShowInTaskbar=false;int result=1;
        desk.Shown+=async(s,e)=>{try{
            ((ToolStripMenuItem)type.GetField("reopen",Flags).GetValue(desk)).Checked=false;
            bool fitted=type.Assembly.GetName().Version>=new Version(1,0,0,51);
            var client=desk.Controls.OfType<MdiClient>().Single();
            var a=Open("wide");
            if(fitted&&a.FindForm().Bounds!=client.ClientRectangle)throw new Exception("The first stream did not fill the workspace");
            var b=Open("standard");
            if(fitted&&(a.FindForm().Left!=0||b.FindForm().Right!=client.ClientSize.Width||a.FindForm().Right>b.FindForm().Left))
                throw new Exception("Two streams did not tile automatically");
            var main=Open("main");
            if(fitted&&(main.FindForm().Left!=b.FindForm().Left||b.FindForm().Bottom!=main.FindForm().Top))
                throw new Exception("The third stream did not join the stack");
            if(fitted)Console.WriteLine("PASS automatic layout on one, two and three live Windows panes.");
            main.FindForm().Activate();Call("TilePages");Call("SetShare",.72);
            foreach(var v in new[]{a,b,main}){
                var timer=System.Diagnostics.Stopwatch.StartNew();
                while(v.CoreWebView2==null || await v.ExecuteScriptAsync("!!window.v && v.currentTime>0.1")!="true"){
                    if(timer.Elapsed.TotalSeconds>=40){
                        string state=v.CoreWebView2==null?"browser unavailable":await v.ExecuteScriptAsync(
                            "window.v ? [v.readyState,v.currentTime,v.paused,v.error&&v.error.message,document.visibilityState] : document.title");
                        throw new Exception("Local video did not start in "+v.FindForm().Text+" ("+v.Source+") "+state);
                    }
                    await Task.Delay(100);
                }
            }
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
            if(fitted&&single.Bounds!=client.ClientRectangle)throw new Exception("Remaining stream did not refill the workspace");
            if(single.Padding!=Padding.Empty)throw new Exception("A single pane retained a fullscreen border");
            Console.WriteLine("PASS two side-by-side pictures retain a one-pixel separator after resizing; a single picture has no inset.");
            result=0;
        }catch(Exception ex){Console.WriteLine(ex);}finally{desk.Close();}};
        Application.Run(desk);return result;
    }
}
