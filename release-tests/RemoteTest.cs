using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

partial class WorkspaceCommandsTest {
    static async Task WaitRemote(WebView2 phone,string expr){
        for(int i=0;i<120;i++){
            if(await phone.ExecuteScriptAsync("Boolean("+expr+")")=="true")return;
            await Task.Delay(80);
        }
        throw new Exception("Phone failed: "+expr+" "+await phone.ExecuteScriptAsync("document.body&&document.body.innerText.slice(0,200)"));
    }
    static async Task Mouse(WebView2 view,string action,int x,int y,string extra){
        await view.CoreWebView2.CallDevToolsProtocolMethodAsync("Input.dispatchMouseEvent",
            "{\"type\":\""+action+"\",\"x\":"+x+",\"y\":"+y+","+extra+"}");
    }
    static async Task Drag(Form pane,int x,int y,bool wheel=false){
        pane.Activate();var view=View(pane);view.Focus();await Task.Delay(80);
        const string right="\"button\":\"right\",\"buttons\":2";
        await Mouse(view,"mousePressed",150,160,right+",\"clickCount\":1");
        await Mouse(view,"mouseMoved",x,y,right);
        if(wheel)await Mouse(view,"mouseWheel",x,y,right+",\"deltaY\":-120,\"deltaX\":0");
        await Task.Delay(70);
        await Mouse(view,"mouseReleased",x,y,"\"button\":\"right\",\"buttons\":0,\"clickCount\":1");
        await Task.Delay(300);
    }
    static async Task TestRemote(){
        var seen=new System.Collections.Generic.HashSet<Form>();
        desk.MdiChildActivate+=(s,e)=>{var p=desk.ActiveMdiChild;if(p!=null&&seen.Add(p))Attach(p);};
        var a=Open("main",new Rectangle(0,0,500,440),40,false);
        var b=Open("wide",new Rectangle(510,0,500,440),20,false);
        await Ready(a);await Ready(b);Call("TilePages");await Task.Delay(200);
        var left=(Form)Field(desk,"tileLeft");var side=left==a?b:a;
        int context=0;
        View(left).CoreWebView2.ContextMenuRequested+=(s,e)=>{e.Handled=true;context++;};
        View(side).CoreWebView2.ContextMenuRequested+=(s,e)=>{e.Handled=true;context++;};
        var gestures=Setting("Settings","Mouse","Right-button");
        Check(!gestures.Checked,"gestures must be opt-in");
        await Drag(left,260,160);
        Check(Field(desk,"featured")==null,"disabled gesture changed focus");
        gestures.PerformClick();await Task.Delay(180);
        int before=context;
        await Drag(left,151,161);
        Check(context>before,"ordinary right-click menu");
        before=context;
        await Drag(left,260,160);
        Check(Field(desk,"featured")==side&&context==before,"right flick and menu suppression");
        await Drag(side,150,260);
        Check(Field(desk,"featured")==null,"down to restore Focus");
        await Drag(side,150,60);Check(Field(desk,"soloPane")==side,"up to maximize");
        await Drag(side,150,255);Check(Field(desk,"soloPane")==null,"down from maximize");
        Setting("View","Lock layout").PerformClick();
        await Drag(left,260,160);Check(Field(desk,"featured")==null,"locked swipe");
        int prior=Level(left).Value;
        await Drag(left,150,160,true);
        Check(Level(left).Value==prior+5&&context==before,"right wheel and context menu");
        Setting("View","Lock layout").PerformClick();Call("Save",false);
        Console.WriteLine("PASS optional gestures, native right click, directional Focus, maximize, restore, lock and right wheel.");
        var host=desk.GetType();var server=host.Assembly.GetType("PhoneServer");
        var adapter=server.GetNestedType("Adapter",BindingFlags.NonPublic);
        var network=Activator.CreateInstance(adapter,true);
        adapter.GetField("Address").SetValue(network,IPAddress.Loopback);
        adapter.GetField("Mask").SetValue(network,IPAddress.Parse("255.0.0.0"));
        Func<string,string,int,string> command=(verb,id,value)=>(string)Call("PhoneCommand",verb,id,value);
        var flags=BindingFlags.Static|BindingFlags.NonPublic;
        string html=(string)host.GetMethod("PhonePage",flags).Invoke(null,null);
        using(var session=(IDisposable)Activator.CreateInstance(server,new object[]{network,desk,command,html}))
        using(var frame=new Form{ShowInTaskbar=false,ClientSize=new Size(390,760),StartPosition=FormStartPosition.Manual,Location=new Point(60,5)})
        using(var phone=new WebView2{Dock=DockStyle.Fill}){
            string url=(string)server.GetProperty("Url").GetValue(session,null);
            Check(url.StartsWith("http://127.0.0.1:")&&url.Split('#')[1].Length==48,"single-use key length");
            var profile=(string)host.GetField("folder",flags).GetValue(null);
            using(var bmp=(Bitmap)host.GetMethod("PhoneCode",flags).Invoke(null,new object[]{url})){
                Check(bmp.Width>180&&bmp.Width==bmp.Height,"QR generation");
                bmp.Save(Path.Combine(profile,"pair.png"));
            }
            string address=url.Split('#')[0];
            using(var wc=new WebClient{Proxy=null}){
                Check(!(await wc.DownloadStringTaskAsync(address)).Contains(url.Split('#')[1]),"key in public page");
                wc.Headers["Origin"]=address.TrimEnd('/');
                try{await wc.UploadDataTaskAsync(address+"control",new byte[0]);throw new Exception("Unsigned command accepted");}
                catch(WebException ex){Check(((HttpWebResponse)ex.Response).StatusCode==HttpStatusCode.Forbidden,"unsigned requests refused");}
            }
            phone.CreationProperties=new CoreWebView2CreationProperties{UserDataFolder=Path.Combine(profile,"TestPhone")};
            frame.Controls.Add(phone);frame.Show();
            await phone.EnsureCoreWebView2Async(null);phone.Source=new Uri(url);
            await WaitRemote(phone,"document.getElementById('status')?.textContent==='Connected'&&document.querySelectorAll('article').length===2");
            Check(await phone.ExecuteScriptAsync("!location.hash && document.body.scrollWidth<=innerWidth && !document.body.innerText.includes('workspace.test')")=="true","remote page width or privacy");
            await Task.Delay(100);
            using(var stream=File.Create(Path.Combine(profile,"remote.png")))await phone.CoreWebView2.CapturePreviewAsync(CoreWebView2CapturePreviewImageFormat.Png,stream);
            await phone.ExecuteScriptAsync("window.one=document.querySelector('article');window.level=one.querySelector('input');level.value=63;level.dispatchEvent(new Event('input'))");
            await WaitRemote(phone,"!busy&&!queue.length");
            Check(Level(a).Value==63&&Level(b).Value!=63,"phone volume");
            foreach(var action in new[]{"mute","listen","focus","max"}){
                string button="one.querySelector('[data-action="+action+"]')";
                await phone.ExecuteScriptAsync(button+".click()");
                await WaitRemote(phone,button+".getAttribute('aria-pressed')==='true'");
                Check(action=="mute"?View(a).CoreWebView2.IsMuted:action=="listen"?Field(desk,"listening")==Mixer(a):
                    action=="focus"?Field(desk,"featured")==a:Field(desk,"soloPane")==a,"phone "+action);
                await phone.ExecuteScriptAsync(button+".click()");
                await WaitRemote(phone,button+".getAttribute('aria-pressed')==='false'");
            }
            await phone.ExecuteScriptAsync("document.getElementById('full').click()");
            await WaitRemote(phone,"document.getElementById('full').getAttribute('aria-pressed')==='true'");
            Check((bool)Field(desk,"theater"),"phone fullscreen");
            await phone.ExecuteScriptAsync("document.getElementById('full').click()");
            await WaitRemote(phone,"document.getElementById('full').getAttribute('aria-pressed')==='false'");
            Setting("View","Lock layout").PerformClick();
            await WaitRemote(phone,"one.querySelector('[data-action=focus]').disabled");
            await phone.ExecuteScriptAsync("send('focus',Array.from(cards.keys())[0])");await Task.Delay(250);
            Check(Field(desk,"featured")==null,"phone bypassed lock");
            Level(a).Value=33;await WaitRemote(phone,"level.value==='33'");
            if(host.Assembly.GetName().Version>=new Version("1.0.0.47")){
                await WaitRemote(phone,"!busy&&!queue.length");
                // Drop a response after the desktop applied a toggle. Reconnect must request state, never repeat it.
                await phone.ExecuteScriptAsync("window.realFetch=window.fetch;window.drops=0;window.fetch=async(...args)=>{const r=await realFetch(...args);if(args[1].headers['X-Pane-Command'].includes('.mute.')){drops++;throw Error('dropped reply')}return r};one.querySelector('[data-action=mute]').click()");
                await WaitRemote(phone,"document.getElementById('status').textContent==='Reconnecting'");
                await WaitRemote(phone,"live&&drops===1&&one.querySelector('[data-action=mute]').getAttribute('aria-pressed')==='true'");
                Check(View(a).CoreWebView2.IsMuted,"Lost response replayed the mute toggle");
                await phone.ExecuteScriptAsync("window.fetch=realFetch;one.querySelector('[data-action=mute]').click()");
                await WaitRemote(phone,"!busy&&!queue.length");
                await phone.ExecuteScriptAsync("document.getElementById('relink').click();window.fetch=async()=>{throw Error('offline')};send('state')");
                await WaitRemote(phone,"document.getElementById('status').textContent==='Offline'");
                await phone.ExecuteScriptAsync("window.fetch=realFetch;window.dispatchEvent(new Event('online'))");
                await Task.Delay(1400);
                Check(await phone.ExecuteScriptAsync("!live")=="true","automatic reconnect disabled");
                await phone.ExecuteScriptAsync("document.getElementById('relink').click()");
                await WaitRemote(phone,"live");
                Console.WriteLine("PASS lost reply, automatic phone reconnection, no duplicated command, manual reconnect setting.");
            }
            await phone.ExecuteScriptAsync("device='00000000000000000000000000000001'; send('state')");
            await WaitRemote(phone,"document.getElementById('status').textContent==='Unpaired'");
            Console.WriteLine("PASS isolated phone QR, unsigned request rejection, mobile page, app sync, volume, mute, Listen, Focus, maximize, fullscreen, layout lock and second-client rejection.");
            session.Dispose();
            Check((bool)server.GetProperty("Expired").GetValue(session,null),"disconnect");
        }
    }
}
