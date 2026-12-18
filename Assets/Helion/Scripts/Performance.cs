using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
namespace Helion{
public partial class Observatory{
 float exposure=1,warmth,elapsed,pressure,thermalTimer;
 int frames;
 int loadLevel;
 float stableSeconds,cooldown;
 bool thermal;bool throttled=>loadLevel>0;
 bool Economical=>quality==0||loadLevel>=2;
 string Effective=>loadLevel==2?"Proteção térmica e de memória":loadLevel==1?"Efeitos reduzidos":quality==0?"Econômica":quality==1?"Equilibrada":"Alta";
 void Budget(float seconds,bool slow,bool hot){
    cooldown=Mathf.Max(0,cooldown-seconds);
    pressure=slow||hot?pressure+seconds:0;
    stableSeconds=slow||hot?0:stableSeconds+seconds;
    int next=loadLevel;
    if(hot||pressure>=6)next=Mathf.Min(2,loadLevel+1);
    else if(cooldown<=0&&stableSeconds>=30)next=Mathf.Max(0,loadLevel-1);
    if(next==loadLevel)return;
    loadLevel=next;stableSeconds=pressure=0;cooldown=30;Apply();
    if(page=="Ajustes")Draw();
 }
 void Monitor(){
    var manager=lens.GetComponent<ARCameraManager>();
    manager.requestedLightEstimation=LightEstimation.AmbientIntensity|LightEstimation.AmbientColor;
    manager.frameReceived+=LightSample;
    Application.lowMemory+=Trim;
    inertia=PlayerPrefs.GetFloat("inercia",.55f);
 }
 void LightSample(ARCameraFrameEventArgs sample){
    float b=sample.lightEstimation.averageBrightness??1f;
    float c=sample.lightEstimation.averageColorTemperature??6000;
    exposure=Mathf.Lerp(exposure,Mathf.Clamp(.78f+.22f*b,.82f,1.17f),.08f);
    warmth=Mathf.Lerp(warmth,Mathf.Clamp((6000-c)/45000,-.065f,.08f),.08f);
 }
 void Trim(){
    cooldown=90;stableSeconds=0;
    if(loadLevel>=2)return;
    loadLevel=2;Apply();Resources.UnloadUnusedAssets();
    if(page=="Ajustes")Draw();
 }
 bool Hot(){
 #if UNITY_ANDROID && !UNITY_EDITOR
 try{
    using var version=new AndroidJavaClass("android.os.Build$VERSION");
    if(version.GetStatic<int>("SDK_INT")<29)return false;
    using var player=new AndroidJavaClass("com.unity3d.player.UnityPlayer");
    using var activity=player.GetStatic<AndroidJavaObject>("currentActivity");
    using var service=activity.Call<AndroidJavaObject>("getSystemService","power");
    return service.Call<int>("getCurrentThermalStatus")>=3;
 }catch(System.Exception){return false;}
 #else
 return false;
 #endif
 }
 void Adapt(){
    if(Application.isEditor||busy||saving)return;
    elapsed+=Mathf.Min(Time.unscaledDeltaTime,.12f);frames++;
    if(elapsed<2)return;
    if(Time.unscaledTime>=thermalTimer){thermal=Hot();thermalTimer=Time.unscaledTime+12;}
    Budget(elapsed,frames/elapsed<Application.targetFrameRate*.74f,thermal);
    elapsed=0;frames=0;
 }
}}