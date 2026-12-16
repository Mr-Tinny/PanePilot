using System;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

partial class WorkspaceCommandsTest {
    const int NativeCaption=0x00c00000;
    [DllImport("user32.dll",EntryPoint="GetWindowLongW")]static extern int WindowStyle(IntPtr hwnd,int index);
    [DllImport("user32.dll")]static extern IntPtr GetDC(IntPtr hwnd);
    [DllImport("user32.dll")]static extern int ReleaseDC(IntPtr hwnd,IntPtr dc);
    [DllImport("gdi32.dll")]static extern uint GetPixel(IntPtr dc,int x,int y);
    static bool HasSystemTitle(Form p){return (WindowStyle(p.Handle,-16)&NativeCaption)==NativeCaption;}
    static async Task CheckTitleHover(Form pane){
        var strip=(ToolStrip)Field(pane,"footer");
        var title=strip.Items.OfType<ToolStripButton>().First();
        var at=new Point(title.Bounds.Left+title.Width/2,title.Bounds.Top+title.Height/2);
        var dc=GetDC(strip.Handle);
        try{
            for(int pass=0;pass<3;pass++){
                SendMessage(strip.Handle,0x200,IntPtr.Zero,Pack(at));
                title.Select(); // WinForms also uses this selected state for a pointer over the item.
                strip.Update();
                Check(title.Selected,"test did not hover the pane title: enabled="+title.Enabled+" visible="+title.Visible+" width="+title.Width);
                int bright=0,samples=0;
                for(int x=title.Bounds.Left+title.Width/3;x<title.Bounds.Right-3;x+=4){
                    for(int y=title.Bounds.Top+3;y<title.Bounds.Bottom-2;y+=3){
                        uint pixel=GetPixel(dc,x,y);
                        if(pixel==0xffffffff)continue;
                        samples++;
                        if((pixel&255)>125&&((pixel>>8)&255)>125&&((pixel>>16)&255)>125)bright++;
                    }
                }
                Console.WriteLine("Hovered title: {0}/{1} light samples",bright,samples);
                Check(samples>0&&bright<samples/6,"hover painted a light background across the fullscreen title");
                SendMessage(strip.Handle,0x2a3,IntPtr.Zero,IntPtr.Zero);
                await Task.Delay(30);
            }
        }finally{ReleaseDC(strip.Handle,dc);}
    }
    static void InspectLiveTitle(Form pane){
        var strip=(ToolStrip)Field(pane,"footer");Check(strip.Visible&&TitleLevel(pane).Visible,"missing title controls");
        var dc=GetDC(strip.Handle);int light=0,dark=0,samples=0;
        try{
            // Sample the displayed title away from glyphs and the thumb, without repainting the strip first.
            for(int x=strip.Width/3;x<strip.Width/2;x+=5){
                for(int y=3;y<strip.Height-3;y+=3){
                    uint pixel=GetPixel(dc,x,y);
                    if(pixel==0xffffffff)continue;
                    samples++;int red=(int)(pixel&255),green=(int)((pixel>>8)&255),blue=(int)((pixel>>16)&255);
                    if(red>125&&green>125&&blue>125)light++;
                    if(Math.Abs(red-29)<5&&Math.Abs(green-41)<5&&Math.Abs(blue-54)<5)dark++;
                }
            }
        }finally{ReleaseDC(strip.Handle,dc);}
        Console.WriteLine("Title {0}: {1}/{2} dark, {3} light, native caption {4}",pane.Text,dark,samples,light,HasSystemTitle(pane));
        Check(samples>0&&light<samples/6&&dark>samples/2,"title surface was overwritten or unavailable");
    }
    static async Task TestCaptionPaint(){
        var hooked=new System.Collections.Generic.HashSet<Form>();
        desk.MdiChildActivate+=(s,e)=>{var p=desk.ActiveMdiChild;if(p!=null&&hooked.Add(p))Attach(p);};
        var a=Open("left",new Rectangle(2,10,400,310),7,false);var b=Open("right",new Rectangle(420,10,400,310),38,false);
        await Ready(a);await Ready(b);Call("TilePages");
        if(desk.GetType().Assembly.GetName().Version>=new Version(1,0,0,53)){
            Check((bool)Field(desk,"modern") && desk.MainMenuStrip.Dock==DockStyle.Top,"modern startup");
            var handles=new[]{a.Handle,b.Handle,View(a).Handle,View(b).Handle};
            foreach(var p in new[]{a,b}){
                p.Activate();await Task.Delay(100);
                var bar=(Control)Field(Mixer(p),"Bar");
                var url=bar.Controls.OfType<TextBox>().Single();
                Check(!HasSystemTitle(p)&&bar.Dock==DockStyle.Top&&bar.Visible&&url.Visible&&!url.ReadOnly&&url.Text.Contains("workspace.test"),"visible modern address");
                Check(bar.Controls.OfType<Button>().Any(x=>x.Visible&&x.Enabled&&x.AccessibleName=="Close pane"&&x.Left>=url.Right),"modern close");
                Check((bool)Field(p,"current"),"active pane outline");
                Check((TrackBar)Field(Field(desk,"deck"),"source")==Level(p),"toolbar volume binding");
            }
            Call("ShowPaneMenu",b,Mixer(b),desk.PointToScreen(new Point(70,90)),null);
            await Task.Delay(120);
            var options=(ContextMenuStrip)Field(desk,"openPaneMenu");
            Check(options!=null&&options.Visible&&options.Items.Cast<ToolStripItem>().Any(i=>i.Text=="Page options"),"modern menu");
            options.Close();await Task.Delay(120);
            Call("SetTheater",true);await Task.Delay(150);
            Check((bool)Field(desk,"theater")&&!desk.Controls.Contains(desk.MainMenuStrip),"modern fullscreen");
            Call("SetTheater",false);await Task.Delay(150);
            foreach(bool modern in new[]{false,true,false}){
                Call("SetInterface",modern);await Task.Delay(150);
                Check((bool)Field(desk,"modern")==modern && HasSystemTitle(a)!=modern,"interface switch");
                Check(handles.SequenceEqual(new[]{a.Handle,b.Handle,View(a).Handle,View(b).Handle}),"player replaced on switch");
            }
            Console.WriteLine("PASS Modern addresses, close, selection, volume, menu, F11 and Classic switching on live players.");
        }
        var original=new[]{a.Handle,b.Handle,View(a).Handle,View(b).Handle};
        await View(a).ExecuteScriptAsync("window.originalPlayer=v");await View(b).ExecuteScriptAsync("window.originalPlayer=v");
        a.Activate();await PlayerFullscreen(a,true);
        b.Activate();await PlayerFullscreen(b,true);
        await CheckTitleHover(b);
        foreach(var p in new[]{a,b,a,b}){
            p.Activate();View(p).Focus();await Task.Delay(80);
            p.Text="Playing "+((Uri)p.Tag).Query;
            await Task.Delay(90);
            InspectLiveTitle(a);InspectLiveTitle(b);
        }
        desk.Width-=110;await Task.Delay(100);InspectLiveTitle(a);InspectLiveTitle(b);
        Check(!HasSystemTitle(a)&&!HasSystemTitle(b),"a native caption can still repaint the slider title");
        Click("View","Lock layout");var thumb=GrabThumb(TitleLevel(a));thumb.X+=18;
        SendMessage(TitleLevel(a).Handle,0x200,(IntPtr)1,Pack(thumb));SendMessage(TitleLevel(a).Handle,0x202,IntPtr.Zero,Pack(thumb));
        await CheckGain(a,TitleLevel(a).Value);Check(Level(a).Value!=7&&Level(b).Value==38,"wrong pane gained volume");
        Click("View","Lock layout");Call("SetTheater",true);Call("SetTheater",false);
        await Task.Delay(100);InspectLiveTitle(a);InspectLiveTitle(b);
        a.WindowState=FormWindowState.Minimized;await Task.Delay(100);Check(HasSystemTitle(a),"missing minimized caption");
        a.WindowState=FormWindowState.Normal;await Task.Delay(100);InspectLiveTitle(a);
        var title=(ToolStrip)Field(a,"footer");
        title.Items.OfType<ToolStripButton>().Single(i=>i.AccessibleName=="Maximize pane").PerformClick();
        await Task.Delay(100);Check(a.WindowState==FormWindowState.Maximized,"maximize control");InspectLiveTitle(a);
        SendMessage(a.Handle,0x112,(IntPtr)0xf120,IntPtr.Zero);await Task.Delay(100);
        Check(a.WindowState==FormWindowState.Normal,"restore command");InspectLiveTitle(a);
        await PlayerFullscreen(a,false);Check(HasSystemTitle(a),"normal Windows title did not return");InspectLiveTitle(b);
        await PlayerFullscreen(b,false);Check(HasSystemTitle(b),"normal inactive title did not return");
        Check(original.SequenceEqual(new[]{a.Handle,b.Handle,View(a).Handle,View(b).Handle}),"player or pane window was recreated");
        foreach(var p in new[]{a,b})Check(await View(p).ExecuteScriptAsync("window.originalPlayer===v&&!v.paused")=="true","playback changed");
        Console.WriteLine("PASS two fullscreen players, active and inactive pixels, title updates, resizing, volume drag, minimize/maximize/restore, F11 round trip, and playback continuity.");
    }
}
