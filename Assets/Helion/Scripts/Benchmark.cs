#if UNITY_EDITOR
using UnityEngine;
namespace Helion{
public partial class Observatory{
 public void Benchmark(){
    var rt=RenderTexture.GetTemporary(720,1500,24);var prev=studio.targetTexture;
    studio.targetTexture=rt;studio.aspect=.48f;Preview(720,1500);
    bool before=names;names=true;reduced=false;roll=true;paused=false;days=0;Go("Mesa"); Tick(0);
    var sw=new System.Diagnostics.Stopwatch();
    string results="";
    void Measure(string title,int n,System.Action action){
        action();Canvas.ForceUpdateCanvases();
        System.GC.Collect();
        long start=System.GC.GetTotalMemory(false);double worst=0,total=0;
        for(int i=0;i<n;i++){
            sw.Restart();action();Canvas.ForceUpdateCanvases();sw.Stop();
            double ms=sw.Elapsed.TotalMilliseconds;total+=ms;worst=System.Math.Max(worst,ms);
        }
        long bytes=System.GC.GetTotalMemory(false)-start;
        results+=$"{title} n={n} mean={total/n:F3} max={worst:F3} ms heapDeltaBytes/op={bytes/n}\n";
    }
    Measure("options open+close",15,()=>{menu=true;Draw();menu=false;Draw();});
    Measure("simulation + HUD",40,()=>{Tick(.016f);Refresh();});
    string file="Builds/Inicio.png";
    if(System.IO.File.Exists(file))Measure("thumbnail",5,()=>{lastPhotos[0]=null;Thumbnail(file,0);});
    names=before;studio.targetTexture=prev;RenderTexture.ReleaseTemporary(rt);
    System.IO.File.WriteAllText("Builds/benchmark.txt",results);
 }
}}
#endif