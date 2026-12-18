using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.UI;
using System.Collections.Generic;
using Touch=UnityEngine.InputSystem.EnhancedTouch.Touch;
namespace Helion {
public partial class Observatory:MonoBehaviour{
 public Ephemeris data;
 public Camera studio,lens;
 public ARSession session;
 public ARRaycastManager rays;
 public ARPlaneManager planes;
 public ARAnchorManager anchors;
 Camera cam=>real?lens:studio;
 bool real,placed,locked,ready,asking,walking;
 ARAnchor anchor;ARPlane floor;

 List<ARRaycastHit> hits=new();
 public string page="Início";
 public int body=6;
 int other=5,quality=1,lesson,step,kg=70;
 bool nightLights,lines=true,names=true,reduced,menu,info,haptic;
 AudioSource sound,music;
 AudioClip click;
 float volume=.45f,ambience;
 string notice="";
 float until;
 public void Message(string msg){notice=msg;until=Time.time+3;}
 System.Collections.IEnumerator Start(){
 EnhancedTouchSupport.Enable();
 largeText=Get("largeText");quality=PlayerPrefs.GetInt("perfil",1);speed=PlayerPrefs.GetInt("tempo",2);
 nightLights=Get("noite",true);names=Get("nomes",true);lines=Get("linhas",true);reduced=Get("reduzir");haptic=Get("vibrar");
 volume=PlayerPrefs.GetFloat("volume",.45f);ambience=PlayerPrefs.GetFloat("som",0);
 sound=gameObject.AddComponent<AudioSource>();music=gameObject.AddComponent<AudioSource>();music.loop=true;music.clip=Resources.Load<AudioClip>("Audio/ambient");click=Resources.Load<AudioClip>("Audio/click_002");music.volume=ambience;music.Play();
 rates=program.speeds;lap=program.walkSpacing;InitUI();busy=true;
 root=Box("Carregamento",0,0,0,0);root.SetParent(canvas.transform,false);root.anchoredPosition=new Vector2(Screen.width/2,-Screen.height/2);root.localScale=Vector3.one*(Screen.width/400f);
 Fill(-58,-67,116,116,Color.white,Resources.Load<Texture>("light"));
 var loadBar=Plate(-64,81,1,2,orange,1);
 int loaded=0;
 foreach(int id in new[]{6,0,3,5,4,9,1,2,7,8}){
    var request=Resources.LoadAsync<Texture>("Textures/"+data.maps[id]);yield return request;
    maps[id]=(Texture)request.asset;loadBar.rectTransform.sizeDelta=new Vector2(++loaded*12.8f,2);
 }
 Make();Monitor();busy=false;Go("Início",6);
 if(!reduced)StartCoroutine(Splash());
 }
 bool Get(string key,bool fallback=false)=>PlayerPrefs.GetInt(key,fallback?1:0)>0;
 void SaveBool(string key,bool v)=>PlayerPrefs.SetInt(key,v?1:0);
 int generation;
 System.Collections.IEnumerator Detail(int i,int ticket){
 var req=Resources.LoadAsync<Texture>("Textures/Ultra/ultra_"+data.maps[i]);yield return req;
 if(ticket==generation&&req.asset)mats[i].mainTexture=(Texture)req.asset;}
 void Apply(){
 generation++;
 if(!Economical&&quality==2&&SystemInfo.systemMemorySize>=5500&&(body==0||body==3||body==4||body==5))StartCoroutine(Detail(body,generation));
 int fps=!Economical&&quality==2?60:30;
 if(Application.targetFrameRate!=fps)Application.targetFrameRate=fps;
 if(QualitySettings.globalTextureMipmapLimit!=(Economical?1:0))QualitySettings.globalTextureMipmapLimit=Economical?1:0;
 var pipe=UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline as UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset;
 float scale=Economical?.72f:quality==1?.9f:1;
 if(pipe&&Mathf.Abs(pipe.renderScale-scale)>.001f)pipe.renderScale=scale;
 Shader.SetGlobalFloat("_BudgetSky",Economical||throttled?1:0);
 Shader.SetGlobalFloat("_QuietSky",exhibit||page=="Início"?0:1);
 for(int i=0;i<10;i++){
 if(mats[i].mainTexture!=maps[i])mats[i].mainTexture=maps[i];
 var mesh=system&&(Economical||i==9)?far:near;
 meshes[i].sharedMesh=mesh;surface[i].localScale=Vector3.one/mesh.bounds.size.x;}
 }
 void Leave(){
 AbortCandidate();moving=placed=real=tracked=havePose=locked=false;
 if(anchor)Destroy(anchor.gameObject);anchor=null;
 rays.gameObject.SetActive(false);session.gameObject.SetActive(false);studio.gameObject.SetActive(true);}
 public void Go(string next,int id=-1){
 if(next=="Comparar"&&page=="Atlas")comparisonOrigin=body;
 if(real&&next!="RA")Leave();
 recovery=false;labZoom=false;support.Reset();
 saved=false;Forget();until=0;page=next;immersive=expanded=grid=fullAtlas=compareAR=handStop=confirm=false;sheet=0;focusBody=-1;searchStart=Time.unscaledTime;lost=0;largeCorrection=false;Navigate(next);body=id;menu=info=false;walking=false;ResetPose();Apply();
 if(page=="Laboratório"){Lesson(0);return;}
 if(page=="Comparar"&&body==other)other=body==3?5:3;
 if(!real&&id>=0&&page!="Início"&&page!="Comparar")Visit(id);
 Draw();}
 void Launch(int id,bool comparing=false){
 #if UNITY_ANDROID && !UNITY_EDITOR
 if(!UnityEngine.Android.Permission.HasUserAuthorizedPermission(UnityEngine.Android.Permission.Camera)){
 if(asking)return;asking=true;
 var cb=new UnityEngine.Android.PermissionCallbacks();
 cb.PermissionGranted+=_=>{asking=false;Launch(id,comparing);};
 cb.PermissionDenied+=_=>{asking=false;Go("Mesa",id);Message("Permita o uso da câmera nos ajustes do celular.");};
 UnityEngine.Android.Permission.RequestUserPermission(UnityEngine.Android.Permission.Camera,cb);return;}
 if(UnityEngine.XR.Management.XRGeneralSettings.Instance.Manager.activeLoader==null){Go("Mesa",id);Message("Este aparelho está sem acesso à RA.");return;}
 real=true;locked=false;placed=false;studio.gameObject.SetActive(false);session.gameObject.SetActive(true);rays.gameObject.SetActive(true);
 Go("RA",id);
 #else
 Go("Mesa",id);
 #endif
 if(comparing){compareAR=true;ResetPose();Draw();}
 }
 void Update(){
 if(!hub||!canvas||busy)return;
 if(preview.width==0&&Screen.safeArea!=rawSafe){if(photo)CloseAlbum();else Draw();}
 if(real)Scan();
 var ts=Touch.activeTouches;
 if(ts.Count>0){
    foreach(var t in ts)if(t.phase==UnityEngine.InputSystem.TouchPhase.Canceled){blocked=true;swipe=0;}
    if(ts.Count==2){
        int a=ts[0].touchId>ts[1].touchId?1:0;
        TouchPair(ts[a].touchId,ts[1-a].touchId,ts[a].screenPosition,ts[1-a].screenPosition);
    }
    else InputFrame(ts.Count,ts[0].screenPosition,ts.Count>1?ts[1].screenPosition:default);
 }
 else {var m=Mouse.current;InputFrame(m!=null&&m.leftButton.isPressed?1:0,m!=null?m.position.ReadValue():default,default);
 if(m!=null&&m.scroll.y.ReadValue()!=0&&exhibit)Pinch(m.scroll.y.ReadValue()>0?1.1f:.91f,0);}
 if(Keyboard.current!=null&&Keyboard.current.escapeKey.wasPressedThisFrame)Back();
 LongPress();Adapt();Tick(Time.deltaTime);Refresh();}
 void OnDestroy(){if(lens)lens.GetComponent<ARCameraManager>().frameReceived-=LightSample;Application.lowMemory-=Trim;if(outline)Destroy(outline.gameObject);if(originRing)Destroy(originRing.gameObject);EnhancedTouchSupport.Disable();if(sight)Destroy(sight.gameObject);if(hub)Destroy(hub.gameObject);}
}}