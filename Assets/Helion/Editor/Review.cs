using UnityEditor;
using UnityEngine;
using System.IO;
using System.Linq;
namespace Helion{
[InitializeOnLoad]
public static class Review{
 static int frames,errors,route;static double deadline;
 static string key="Helion.Validation";
 static Review(){if(SessionState.GetBool(key,false))Hook();}
 static void Hook(){EditorApplication.update-=Run;EditorApplication.update+=Run;Application.logMessageReceived+=Count;}
 static void Count(string s,string trace,LogType l){if(trace.Contains("UnityEditor.Search."))return;if(l==LogType.Error||l==LogType.Exception||l==LogType.Assert)errors++;}
 static void Check(bool condition,string name){
 if(!condition)throw new System.Exception(name);
 File.AppendAllText("Builds/Testes.txt","PASS  "+name+"\n");}
 public static void Begin(){
 Assembly.Prepare();
 File.WriteAllText("Builds/Testes.txt","");
 var o=Object.FindAnyObjectByType<Observatory>();
 Check(o.data&&o.lens&&o.anchors&&o.planes&&o.session&&o.rays,"EditMode • Referências da cena");
 Check(o.data.maps.All(s=>Resources.Load<Texture>("Textures/"+s)!=null),"EditMode • Dez mapas disponíveis");
 Check(EditorBuildSettings.scenes.Length==7,"Sete cenas no build");
 var w=new SurfaceWindow();
 for(int i=0;i<6;i++)w.Sample(Vector3.zero,.08f);
 Check(!w.Valid,"Amostras insuficientes rejeitadas");
 for(int i=0;i<24;i++)w.Sample(Vector3.right*(i%2)*.004f,.02f);
 Check(w.Valid,"Superfície estável aceita");
 w.Sample(Vector3.up*.018f,.02f);Check(!w.Valid,"Mudança de altura exige nova confirmação");
 for(int i=0;i<30;i++)w.Sample(Vector3.right*i*.004f,.02f);
 Check(!w.Valid,"Deriva contínua rejeitada");
 Check(SurfaceWindow.Follow(Vector3.zero,Vector3.right*.001f,.02f)==Vector3.zero,"Supressão de ruído milimétrico");
 Check(SurfaceWindow.Follow(Vector3.zero,Vector3.right,.02f)==Vector3.right,"Correção de origem sem arrasto residual");
 foreach(var e in o.data.ecc){
 Check(Vector3.Distance(Ephemeris.Orbit(.2f,1,e),Ephemeris.Orbit(1.2f,1,e))<.0001f,"Órbita fechada e="+e);
 Check(Mathf.Abs(Ephemeris.Orbit(.5f,1,e).magnitude-1-e)<.0001f,"Afélio e="+e);}
 SessionState.SetBool(key,true);Hook();EditorApplication.isPlaying=true;}
 static void Run(){
 if(!EditorApplication.isPlaying||++frames<75)return;if(deadline==0)deadline=EditorApplication.timeSinceStartup+70;
 try{
 var o=Object.FindAnyObjectByType<Observatory>();if(!o||!o.TestReady){if(EditorApplication.timeSinceStartup>deadline)throw new System.Exception("Play timeout");return;}
 if(EditorApplication.timeSinceStartup>deadline)throw new System.Exception("Falha ao trocar de cena");
 if(!o.ReadySection)return;
 if(route<6){
   if(route>0)Check(UnityEngine.SceneManagement.SceneManager.GetSceneByName(Gallery.Routes[route-1]).isLoaded,Gallery.Routes[route-1]);
   o.Go(Gallery.Pages[route],route==0?6:route==2?3:-1);route++;return;
 }
 Check(UnityEngine.SceneManagement.SceneManager.GetSceneByName(Gallery.Routes[5]).isLoaded,Gallery.Routes[5]);
 o.Go("Início",6);Capture(o,"Inicio");Capture(o,"InicioCompacto",640,1136);
 o.Go("Mesa");o.Tick(0);Capture(o,"Sistema");
 o.paused=false;float before=o.yaw;o.Tick(.5f);Check(o.yaw>before,"PlayMode • Rotação automática");
 o.paused=true;before=o.days;o.Tick(.5f);Check(o.days==before,"Pausa");
 var p=new Vector2(360,750);
 o.InputFrame(1,p,default);o.InputFrame(1,p+new Vector2(90,60),default);o.InputFrame(0,p,default);
 Check(o.pitch>40,"Arrasto vertical");Check(o.yaw<2,"Giro horizontal");
 o.InputFrame(2,p,p+Vector2.right*100);o.InputFrame(2,p,p+new Vector2(120,40));o.InputFrame(0,p,default);
 Check(o.zoom>1.2f,"Pinça");o.Pinch(100,20);Check(o.zoom==24,"Limite de zoom da mesa");
 o.Interactions(Check);o.Go("Mesa");o.pitch=66;Capture(o,"Topo");
 for(int i=0;i<10;i++){o.Go("Atlas",i);o.Tick(0);Check(PlayerPrefs.GetInt("v"+i)==1,"Diário • "+o.data.names[i]);if(i==3||i==6)Capture(o,o.data.names[i]);}
 o.Go("Atlas",4);Capture(o,"MarteCompacto",640,1136);o.Go("Mesa",3);Capture(o,"Detalhe");
 o.Go("Atlas",3);o.Overlay(1);Capture(o,"Grade");
 o.Go("Mesa");o.Overlay(2);Capture(o,"Opcoes",640,1136);o.Overlay(3);Capture(o,"Imersivo");o.Overlay(4);Capture(o,"Tempo");
 o.Go("Ajustes");Capture(o,"Ajustes");o.Go("Comparar",3);Capture(o,"Comparar");
 o.Go("Laboratório");o.Tests();Capture(o,"Laboratorio");var view=RenderTexture.GetTemporary(720,1500,24);
 try{
     o.studio.targetTexture=view;
     o.NewVersion(Check,n=>Capture(o,n));
     o.Validate15(Check,n=>Capture(o,n));o.Benchmark();
 }finally{o.studio.targetTexture=null;RenderTexture.ReleaseTemporary(view);}
 o.Go("Mesa",4);o.Pinch(6,0);Capture(o,"Marte6x");
 o.Go("Expedições");Capture(o,"Missoes");
 o.Go("Diário");Capture(o,"Diario");
 o.PreviewAR(n=>Capture(o,n),Check);
 o.Go("Mesa");Capture(o,"Compacto",640,1136);
 o.Go("Mesa");Capture(o,"Amplo",900,2000);
 Check(errors==0,"Sem erros de execução em PlayMode");
 SessionState.SetBool(key,false);EditorApplication.Exit(0);}
 catch(System.Exception e){SessionState.SetBool(key,false);Debug.LogException(e);EditorApplication.Exit(1);}}
 static void Capture(Observatory o,string name,int w=720,int h=1500){
 Camera cam=o.studio;
 var rt=RenderTexture.GetTemporary(w,h,24);
 var old=RenderTexture.active;var oldTarget=cam.targetTexture;cam.targetTexture=rt;cam.aspect=(float)w/h;
 o.Preview(w,h);Canvas.ForceUpdateCanvases();cam.Render();RenderTexture.active=rt;
 if(name=="Inicio"){
 var icons=Object.FindObjectsByType<Glyph>();
 Check(icons.Length>=8&&icons.All(g=>g.canvasRenderer.GetMesh()!=null&&g.canvasRenderer.GetMesh().vertexCount>0),"Ícones renderizados na página inicial");}
 var pic=new Texture2D(w,h,TextureFormat.RGB24,false);pic.ReadPixels(new Rect(0,0,w,h),0,0);pic.Apply();
 File.WriteAllBytes("Builds/"+name+".png",pic.EncodeToPNG());Object.Destroy(pic);
 RenderTexture.active=old;cam.targetTexture=oldTarget;RenderTexture.ReleaseTemporary(rt);
 Check(true,"Render • "+name);}
}}