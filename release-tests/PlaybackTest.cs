using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

partial class WorkspaceCommandsTest {
    static ToolStripMenuItem Setting(params string[] path){
        var items=desk.MainMenuStrip.Items;ToolStripMenuItem entry=null;
        foreach(string part in path){
            entry=items.OfType<ToolStripMenuItem>().Single(i=>i.Text.Replace("&","").StartsWith(part));
            items=entry.DropDownItems;
        }
        return entry;
    }
    static async Task VideoDouble(Form p){
        p.Activate();View(p).Focus();
        await Task.Delay(80);
        for(int i=1;i<=2;i++)foreach(string type in new[]{"mousePressed","mouseReleased"})
            await View(p).CoreWebView2.CallDevToolsProtocolMethodAsync("Input.dispatchMouseEvent",
                "{\"type\":\""+type+"\",\"x\":95,\"y\":90,\"button\":\"left\",\"clickCount\":"+i+"}");
        await Task.Delay(100);
    }
    static bool Wheel(Control c,Point pt,int delta){
        var msg=Message.Create(c.Handle,0x20a,(IntPtr)(delta<<16),Pack(pt));
        return ((IMessageFilter)desk).PreFilterMessage(ref msg);
    }
    static async Task TestPlayback(){
        var seen=new System.Collections.Generic.HashSet<Form>();
        desk.MdiChildActivate+=(s,e)=>{var p=desk.ActiveMdiChild;if(p!=null&&seen.Add(p))Attach(p);};
        var a=Open("main",new Rectangle(0,0,520,420),80,false);
        var b=Open("wide",new Rectangle(540,0,520,420),20,false);
        await Ready(a);await Ready(b);Call("TilePages");await Task.Delay(200);
        var main=(Form)Field(desk,"tileLeft");var side=main==a?b:a;
        Level(main).Value=80;Level(side).Value=20;
        await CheckGain(main,80);await CheckGain(side,20);
        Check((int)Field(desk,"fadeMs")==300,"default transition duration");
        var left0=side.Left;
        bool between=false;
        side.LocationChanged+=(s,e)=>{if(side.Left>0&&side.Left<left0)between=true;};
        await View(side).ExecuteScriptAsync("window.samples=[];v.addEventListener('volumechange',()=>samples.push(Math.round(v.volume*100)))");
        Call("SelectFocusPane",side);
        Check(Level(main).Value==20&&Level(side).Value==80,"target sliders");
        await Task.Delay(80);
        Console.WriteLine("Transition left {0} -> {1}, gain {2}",left0,side.Left,await View(side).ExecuteScriptAsync("v.volume"));

        await Task.Delay(320);
        if(SystemInformation.UIEffectsEnabled)Check(between,"no intermediate geometry");
        Check(side.Left==0&&side.Width>main.Width&&Field(desk,"featured")==side,"final focus");
        Check(await View(side).ExecuteScriptAsync("samples.some(x=>x>20&&x<80)")=="true","no intermediate gain");
        await CheckGain(side,80);await CheckGain(main,20);
        Call("ToggleListen",Mixer(main));await Task.Delay(100);
        Check(!View(side).CoreWebView2.IsMuted&&await View(side).ExecuteScriptAsync("v.volume<.8&&v.volume>0")=="true","listen fade");
        Call("ToggleListen",Mixer(side));await Task.Delay(400);
        Check(View(main).CoreWebView2.IsMuted&&!View(side).CoreWebView2.IsMuted,"interrupted listen");
        Call("ToggleListen",Mixer(side));await Task.Delay(400);
        Check(!View(main).CoreWebView2.IsMuted,"restore listen");
        Setting("Settings","Audio follows Focus").PerformClick();await Task.Delay(400);
        Call("SelectFocusPane",main);await Task.Delay(80);Level(main).Value=67;
        await Task.Delay(370);
        Check(!View(main).CoreWebView2.IsMuted&&View(side).CoreWebView2.IsMuted,"audio follows focus");
        await CheckGain(main,67);
        Setting("Settings","Transitions","Instant").PerformClick();
        Setting("Settings","Transitions","Animate").PerformClick();
        Call("SelectFocusPane",side);
        Check(View(main).CoreWebView2.IsMuted&&!View(side).CoreWebView2.IsMuted&&side.Left==0,"instant settings");
        Setting("Settings","Audio follows Focus").PerformClick();Call("ToggleFocus");
        Console.WriteLine("PASS Focus, Listen, native mute, manual override, interrupt and instant modes.");
        var button=(Button)Field(Mixer(main),"Mute");int value=Level(main).Value;
        main.Activate();await Task.Delay(160);
        var pt=button.PointToScreen(new Point(10,10));
        Check(!Wheel(button,pt,120)&&Level(main).Value==value,"wheel default");
        var barSetting=Setting("Settings","Mouse","Scroll over volume bars");
        var titleSetting=Setting("Settings","Mouse","Scroll over title or speaker");
        Check(barSetting.Checked&&!titleSetting.Checked,"slider-only wheel default");
        var slider=Level(main);
        var barPoint=slider.PointToScreen(new Point(slider.Width/2,slider.Height/2));
        int otherLevel=Level(side).Value;
        Check(Wheel(slider,barPoint,-120)&&slider.Value==value-1&&Level(side).Value==otherLevel,"slider down targets one pane");
        Check(Wheel(slider,barPoint,120)&&slider.Value==value&&Level(side).Value==otherLevel,"slider up restores level");
        barSetting.PerformClick();
        Check(!Wheel(slider,barPoint,120)&&slider.Value==value,"slider opt-out");
        barSetting.PerformClick();
        Console.WriteLine("PASS volume slider hover, up and down, other pane unchanged, and opt-out.");
        titleSetting.PerformClick();
        Check(Wheel(button,pt,-120)&&Level(main).Value==value-1,"wheel over speaker");
        var origin=main.PointToScreen(Point.Empty);
        Check(Wheel(main,new Point(origin.X+100,origin.Y-SystemInformation.CaptionHeight/2),120)&&Level(main).Value==value,"wheel over caption");
        Check(!Wheel(View(main),View(main).PointToScreen(new Point(90,90)),120),"website wheel swallowed");
        await VideoDouble(side);Check(Field(desk,"featured")==null,"website default");
        Setting("Settings","Mouse","Double","Focus").PerformClick();
        await VideoDouble(side);Check(Field(desk,"featured")==side,"double focus");
        await VideoDouble(side);Check(Field(desk,"featured")==null,"double restore");
        Call("SetTheater",true);await Task.Delay(230);
        var desktop=(Control)Field(desk,"desktop");
        Check(desktop.BackColor.ToArgb()==Color.Black.ToArgb()&&View(main).DefaultBackgroundColor.ToArgb()==Color.Black.ToArgb(),"black letterbox");
        Check(await View(main).ExecuteScriptAsync("getComputedStyle(v).backgroundColor==='rgb(0, 0, 0)'")=="true","black video surface");
        var rect=side.Bounds;
        var otherRect=main.Bounds;
        Setting("Settings","Transitions","Animate").PerformClick();
        Call("SwapPositions",main,side,true);await Task.Delay(380);
        Check(main.Bounds==rect&&side.Bounds==otherRect,"animated swap");
        Call("RestoreArrangement",false);await Task.Delay(150);
        Check(side.Bounds==rect&&main.Bounds==otherRect,"swap undo");
        Setting("Settings","Transitions","Animate").PerformClick();
        Setting("Settings","Mouse","Double","Maximize").PerformClick();
        await VideoDouble(side);Check(side.Bounds==desktop.ClientRectangle,"theater maximize");
        await VideoDouble(side);Check(side.Bounds==rect,"theater restore");
        Setting("View","Lock layout").PerformClick();await VideoDouble(side);
        Check(side.Bounds==rect,"layout lock");
        Setting("Settings","Mouse","Double","Listen").PerformClick();await VideoDouble(main);
        Check(Field(desk,"listening")==Mixer(main),"locked listen");
        await VideoDouble(main);Check(Field(desk,"listening")==null,"unlisten");
        Setting("View","Lock layout").PerformClick();
        Call("SetTheater",false);await Task.Delay(200);
        Check(desktop.BackColor.ToArgb()!=Color.Black.ToArgb(),"restore desktop");
        await PlayerFullscreen(main,true);await Task.Delay(120);
        Check(View(main).DefaultBackgroundColor.ToArgb()==Color.Black.ToArgb()&&desktop.BackColor.ToArgb()==Color.Black.ToArgb(),"player black");
        var title=(ToolStrip)Field(main,"footer");
        var titlePoint=title.PointToScreen(new Point(22,title.Height/2));
        int old=Level(main).Value;
        Check(Wheel(title,titlePoint,-120)&&Level(main).Value==old-1,"player fullscreen title wheel");
        await PlayerFullscreen(main,false);
        Console.WriteLine("PASS mouse controls, layout lock, pure black in both fullscreen modes and theme restoration.");
        main.Activate();
        await View(main).ExecuteScriptAsync("window.slot=document.createElement('ins');slot.className='adsbygoogle';document.body.append(slot)");
        Check(await View(main).ExecuteScriptAsync("getComputedStyle(slot).display==='none'")=="true","cosmetic filter");
        var test=await View(main).CoreWebView2.CallDevToolsProtocolMethodAsync("Runtime.evaluate",
            "{\"expression\":\"fetch('https://probe.doubleclick.net/banner').then(r=>r.status)\",\"awaitPromise\":true,\"returnByValue\":true}");
        Check(test.Contains("\"value\":204")&&(int)Field(Mixer(main),"BlockedCount")>0,"network filter");
        Setting("Settings","Ad blocking","Allow ads").PerformClick();await Task.Delay(200);
        Check(await View(main).ExecuteScriptAsync("getComputedStyle(slot).display!=='none'")=="true","site exception");
        Check(!(bool)Call("FilterAds",Mixer(main)),"page exception not applied");
        Setting("Settings","Transitions","Audio crossfade  150").PerformClick();
        Call("Save",false);var doc=XElement.Load((string)Field(desk,"layout"));
        Check((bool)doc.Attribute("wheelVolume")&&!(bool)doc.Attribute("animateLayout")&&(string)doc.Attribute("videoDoubleClick")=="Listen"&&(int)doc.Attribute("crossfadeMs")==150&&doc.Element("allowAds")!=null,"save controls");
        Setting("Settings","Ad blocking","Allow ads").PerformClick();
        Setting("Settings","Ad blocking","Block ads").PerformClick();
        Check(!(bool)Call("FilterAds",Mixer(main)),"global disable");
        Call("ReadPreferences",doc);
        Check(!(bool)Call("FilterAds",Mixer(main))&&(int)Field(desk,"fadeMs")==150,"restore controls");
        if(desk.GetType().Assembly.GetName().Version>=new Version(1,0,0,51)){
            Check(Setting("Cast","Roku or wireless TV").Enabled&&Setting("Cast","Casting settings","Test Chromecast capture").Enabled,"Built-in Cast menu");
            Check(desk.GetType().Assembly.GetType("NativeSender")!=null&&desk.GetType().Assembly.GetType("CastCapture")!=null,"Native sender missing");
            Check(!File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Cast.html"))&&File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"CASTING.txt")),"Native Cast packaging");
            var tv=Setting("Cast","Casting settings","Dedicated TV");
            Check(!tv.Checked&&!Setting("Cast","Casting settings","Automatically show").Checked,"Dedicated mode and auto presentation must be opt-in");
            tv.PerformClick();Check(Setting("Settings","Dedicated TV").Checked,"TV opt-in");
            tv.PerformClick();Check(!Setting("Settings","Dedicated TV").Checked,"TV opt-out");
        }else{
            Check(Setting("Cast","Chromecast").Enabled&&Setting("Cast","Windows wireless").Enabled,"Cast menu");
            Check(File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Cast.html")),"Chrome companion absent");
        }
        Console.WriteLine("PASS ad requests, cosmetic filtering, site exception, settings persistence and Cast packaging.");
    }
}

