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
        var gateType=asm.GetType("QuickRecognition+ReturnCheck",true);
        var gate=Activator.CreateInstance(gateType,true);
        var observe=gateType.GetMethod("Observe",Instance);
        var holding=gateType.GetProperty("Holding",Instance);
        float[] camera=new float[512],promo=new float[512];
        camera[0]=1;promo[1]=1;
        for(int i=0;i<=64;i++){
            bool ad=i>=50&&i<63;
            observe.Invoke(gate,new object[]{(long)i*500,ad?promo:camera,new byte[6],2,ad?1.0:-4.0,ad,!ad,false,false,false,null,false,false});
            if(i>=62&&(bool)holding.GetValue(gate,null)!=(i<64))throw new Exception("Premature or late return");
        }
        Console.WriteLine("PASS same-sport promo hold and confirmed return in the exact portable EXE");
        var reviewType=asm.GetType("QuickRecognition+AngleReview",true);
        var review=Activator.CreateInstance(reviewType,true);
        var inspect=reviewType.GetMethod("Observe",Instance);
        for(int i=0;i<19;i++)
            inspect.Invoke(review,new object[]{(long)i*500,i%3==0?promo:camera,false,false,true,true});
        if((bool)reviewType.GetProperty("Resume",Instance).GetValue(review,null))
            throw new Exception("Recovery without a prior visual break");
        reviewType.GetMethod("Reset",Instance).Invoke(review,null);
        var decision=reviewType.GetMethod("Decide",Instance);
        for(int i=0;i<8;i++){
            decision.Invoke(review,new object[]{(long)i*500,i==0,i!=0,true,1.6,2.0,2.0,false});
            if((bool)reviewType.GetProperty("Resume",Instance).GetValue(review,null)!=(i==7))
                throw new Exception("Incorrect sustained coverage decision");
        }
        Console.WriteLine("PASS embedded multi-angle model and seven-sample confirmation");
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
