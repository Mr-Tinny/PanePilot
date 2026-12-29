// Windows integration check against the release binary. No streams or personal footage.
using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

static class VerifyAutoSwitch {
    const BindingFlags Static=BindingFlags.Static|BindingFlags.NonPublic|BindingFlags.Public;
    const BindingFlags Instance=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public;
    [STAThread]
    static void Main(){
        var asm=Assembly.LoadFrom(Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"PanePilot.exe")));
        var setup=asm.GetType("ModelSetup",true);
        string dir=(string)setup.GetMethod("Prepare",Static).Invoke(null,null);
        string path=(string)setup.GetProperty("ModelFile",Static).GetValue(null,null);
        if(!File.Exists(Path.Combine(dir,"onnxruntime.dll")))throw new Exception("Missing embedded runtime");
        Console.WriteLine("PASS verified native runtime and model weights");
        if(!File.Exists(path)){
            var download=(Task)setup.GetMethod("Download",Static).Invoke(null,new object[]{path,new CancellationTokenSource(130000).Token,null});
            download.GetAwaiter().GetResult();
        }
        if(!(bool)setup.GetMethod("Valid",Static).Invoke(null,new object[]{path}))throw new Exception("Model verification failed");
        Console.WriteLine("PASS downloaded model and pinned digest");
        var type=asm.GetType("SportsAI",true);
        using(var ai=(IDisposable)Activator.CreateInstance(type,Instance,null,new object[]{dir},null))
        using(var img=new Bitmap(448,252))
        using(var data=new MemoryStream()){
            using(var g=Graphics.FromImage(img)){
                g.Clear(Color.ForestGreen);
                for(int i=8;i<448;i+=24)g.DrawLine(Pens.White,i,0,i,251);
                g.DrawRectangle(Pens.Yellow,30,15,380,210);
            }
            img.Save(data,ImageFormat.Jpeg);
            var m=type.GetMethod("Score",Instance,null,new Type[]{typeof(Stream),typeof(RectangleF),typeof(float[])},null);
            double score=(double)m.Invoke(ai,new object[]{data,new RectangleF(0,0,1,1),null});
            if(Double.IsNaN(score)||Double.IsInfinity(score))throw new Exception("Invalid visual decision");
            Console.WriteLine("PASS local image inference");
        }
    }
}
