using System;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

partial class WorkspaceCommandsTest {
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern IntPtr WindowFromPoint(Point p);
    [DllImport("user32.dll")] static extern IntPtr GetAncestor(IntPtr hwnd,uint flags);
    [DllImport("user32.dll")] static extern bool PostMessage(IntPtr hwnd,uint msg,IntPtr w,IntPtr l);

    static int RunFocusPeer(string[] args){
        using(var peer=new Form{Text="PanePilot independent focus test",StartPosition=FormStartPosition.Manual,
            Bounds=new Rectangle(int.Parse(args[1]),int.Parse(args[2]),230,150),ShowInTaskbar=false}){
            var edit=new TextBox{Dock=DockStyle.Fill,Multiline=true};peer.Controls.Add(edit);
            peer.Shown+=(s,e)=>{peer.Activate();edit.Focus();};
            Application.Run(peer);
        }
        return 0;
    }
    static async Task WaitUntil(Func<bool> condition,string failure,int timeout=5000){
        var watch=Stopwatch.StartNew();
        while(watch.ElapsedMilliseconds<timeout){
            if(condition())return;
            await Task.Delay(35);
        }
        Check(condition(),failure);
    }
    static async Task TestBackgroundHover(){
        var initialCursor=Cursor.Position;
        Call("SetTheater",true);
        var overlay=(Form)Field(desk,"theaterControls");
        var screen=desk.RectangleToScreen(desk.ClientRectangle);
        var exposed=new Point(screen.Left+screen.Width/4,screen.Top+24);
        var peerBounds=new Point(screen.Right-240,screen.Top);
        var covered=new Point(peerBounds.X+55,screen.Top+54);
        var away=new Point(exposed.X,screen.Bottom-90);
        var info=new ProcessStartInfo(Application.ExecutablePath,
            "--focus-peer "+peerBounds.X+" "+peerBounds.Y){UseShellExecute=false,CreateNoWindow=true};
        Process peer=null;
        IntPtr other=IntPtr.Zero;
        try{
            Cursor.Position=away;
            await WaitUntil(()=>!overlay.Visible,"overlay failed to hide before testing hover");
            peer=Process.Start(info);
            // The helper is a separate process, including when the runner has only one monitor.
            await WaitUntil(()=>{
                peer.Refresh();
                other=GetAncestor(WindowFromPoint(covered),2);
                uint pid;
                if(other==IntPtr.Zero)return false;
                GetWindowThreadProcessId(other,out pid);
                return pid==peer.Id && GetForegroundWindow()==other;
            },"the independent app did not obtain foreground focus");
            Cursor.Position=covered;await Task.Delay(500);
            Check(!overlay.Visible,"controls opened through another app");
            Check(GetAncestor(WindowFromPoint(exposed),2)==desk.Handle,"expected an exposed part of PanePilot");
            Cursor.Position=exposed;
            await WaitUntil(()=>overlay.Visible&&overlay.Opacity>.99,"controls did not reveal while the other app had focus");
            Check(GetForegroundWindow()==other,"hover stole foreground focus");
            Check(GetAncestor(WindowFromPoint(covered),2)==other,"overlay covered the other app");
            var title=(ToolStrip)Field(overlay,"titleStrip");
            Cursor.Position=title.PointToScreen(new Point(title.Width/4,title.Height/2));
            await Task.Delay(1350);
            Check(overlay.Visible&&overlay.Opacity>.99&&GetForegroundWindow()==other,"controls disappeared while hovered or stole focus");
            Cursor.Position=covered;
            await WaitUntil(()=>!overlay.Visible,"controls did not fade when returning to the other app");
            Check(GetForegroundWindow()==other,"fade changed foreground focus");
            desk.WindowState=FormWindowState.Minimized;Cursor.Position=exposed;
            await Task.Delay(400);Check(!overlay.Visible,"minimized PanePilot revealed the controls");
            Console.WriteLine("PASS real pointer hover with a separate foreground app, covered and exposed window regions, fade, focus retention, and minimized state.");
        }finally{
            if(peer!=null){
                if(other!=IntPtr.Zero && GetAncestor(WindowFromPoint(covered),2)==other){
                    uint pid;GetWindowThreadProcessId(other,out pid);
                    if(pid==peer.Id)PostMessage(other,0x10,IntPtr.Zero,IntPtr.Zero);
                }
                if(!peer.HasExited&&!peer.WaitForExit(800))peer.Kill();
                peer.Dispose();
            }
            Cursor.Position=initialCursor;
            if(desk.WindowState==FormWindowState.Minimized)desk.WindowState=FormWindowState.Normal;
            Call("SetTheater",false);
        }
    }
    [DllImport("user32.dll")]static extern uint GetWindowThreadProcessId(IntPtr hwnd,out uint process);
}
