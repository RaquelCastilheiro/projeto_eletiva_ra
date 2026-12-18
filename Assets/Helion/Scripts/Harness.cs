#if UNITY_EDITOR
using UnityEngine;
namespace Helion{
public partial class Observatory{
 public void Interactions(System.Action<bool,string> check){
  var p=new Vector2(360,750);
  Go("Mesa");Tick(0);
  check(near&&far&&modelPrefab&&mats[3].shader.isSupported,"Malhas e shader de superfície");
  check(rocks.GetChild(0).GetComponent<Renderer>().sharedMaterial.shader.isSupported,"Regolito em Shader Graph");
  check(pointDirs[4].sqrMagnitude>.99f&&pointDirs[5].sqrMagnitude>.99f,"Marcadores em coordenadas UV");
  paused=false;roll=false;
  float angle=yaw,time=days;Tick(.4f);
  check(angle==yaw&&days>time,"Giro da mesa independente da translação");
  roll=true;paused=true;
  Turn(new Vector2(.12f,.05f),.03f);Pinch(1.5f,26);
  var state=new Vector3(yaw,pitch,zoom);
  Select(3);Tick(0);
  var first=table.rotation;
  Turn(new Vector2(.2f,.4f),.03f);Tick(0);
  check(Quaternion.Angle(first,table.rotation)>40,"Rotação livre da Terra");
  first=table.rotation;
  Pinch(1.25f,38);Tick(0);
  check(Mathf.Abs(Quaternion.Angle(first,table.rotation)-38)<.1f,"Torção no eixo da câmera");
  Select(-1);Tick(0);
  check(Vector3.Distance(state,new Vector3(yaw,pitch,zoom))<.001f,"Retorno ao sistema preserva vista");
  InputFrame(2,p,p+Vector2.right*110);InputFrame(2,p,p+Vector2.right*145);
  float y=yaw;
  InputFrame(1,p,default);InputFrame(1,p+Vector2.right*100,default);InputFrame(0,p,default);
  check(yaw==y&&body==-1,"Soltar um dedo não gira nem seleciona");
  InputFrame(1,p,default);InputFrame(3,p,default);InputFrame(0,p,default);
  check(system,"Terceiro dedo cancela seleção");
  ResetPose();Tick(0);var s=cam.WorldToScreenPoint(pivot[5].position);
  Pick(s);check(body==5,"Escolha por projeção de Júpiter");
  Select(-1);Pinch(.001f,0);check(zoom==.24f,"Limite inferior de escala");
  days=0;paused=false;
  Go("Mesa");Tick(0);
  InputFrame(1,new Vector2(300,175),default);
  InputFrame(1,new Vector2(145,175),default);
  InputFrame(0,p,default);
  check(body==0,"Seletor horizontal abre o Sol");
  Go("Mesa");Tick(0);
  expanded=true;Draw();var timeline=new Vector2(252,71);
  InputFrame(1,timeline,default);InputFrame(1,timeline+new Vector2(170,0),default);InputFrame(0,p,default);
  check(days>70,"Linha do tempo por arrasto");days=0;
  Go("Mesa",3);Tick(0);
  check(System.Array.TrueForAll(tags,t=>!t),"Rótulos ocultos no modo individual");
  var f=System.IO.Path.Combine(Application.temporaryCachePath,"Helion-"+System.Guid.NewGuid()+".png");
  var picture=new Texture2D(12,8);
  try{
    StorePicture(picture,f);Album(new[]{f},0);
    check(photo&&photo.width==12&&menu,"Gravação PNG e abertura da prévia");
    CloseAlbum();check(!menu&&photo==null,"Fechamento do álbum");
  }finally{Destroy(picture);if(System.IO.File.Exists(f))System.IO.File.Delete(f);}
  Go("Mesa");Tick(0);
  string original=PlayerPrefs.GetString(JournalKey,"");
  Log("Marte");string once=PlayerPrefs.GetString(JournalKey);Log("Marte");
  check(once==PlayerPrefs.GetString(JournalKey),"Diário sem entradas consecutivas repetidas");
  PlayerPrefs.SetString(JournalKey,original);journal=null;
  check(Value(3,1).Contains("²⁴"),"Notação científica na ficha");
  float old=quality;
  quality=0;Apply();check(Application.targetFrameRate==30&&surface[2].GetComponent<MeshFilter>().sharedMesh==far,"LOD econômico");
  quality=2;Apply();check(Application.targetFrameRate==60&&surface[2].GetComponent<MeshFilter>().sharedMesh==near,"LOD alto");
  quality=(int)old;Apply();
  ExtraChecks(check);
  paused=false;
 }
 public void Overlay(int mode){
    if(mode==1)OpenGrid(-1);
    if(mode==2){menu=true;Draw();}
    if(mode==3){menu=false;immersive=true;Draw();}
    if(mode==4){immersive=false;expanded=true;Draw();}
 }
 void ExtraChecks(System.Action<bool,string> check){
    using(var edges=new Unity.Collections.NativeArray<Vector2>(new[]{new Vector2(0,0),new Vector2(1,0),new Vector2(1,1),new Vector2(.5f,1),new Vector2(.5f,.5f),new Vector2(0,.5f)},Unity.Collections.Allocator.Temp)){
        check(Footprint.Radius(edges,new Vector2(.25f,.75f))==0,"Recorte côncavo fora do plano");
        check(Mathf.Abs(Footprint.Radius(edges,new Vector2(.25f,.25f))-.238f)<.001f,"Margem física de 12 mm");
        check(Footprint.Radius(edges,new Vector2(.995f,.5f))==0,"Borda bloqueada");
    }
    check(Footprint.Visibility(.18f)==1&&Footprint.Visibility(.5f)<1&&Footprint.Visibility(.5f)>0&&Footprint.Visibility(.81f)==0,"Retenção e perda progressiva");
    check(Intent(.009f,2,.034f,true)==2,"Translação com ruído");
    check(Intent(.035f,1,.01f,true)==1&&Intent(.001f,9,.01f,true)==1,"Pinça ou torção com deriva");
    check(Intent(.005f,.6f,.01f,true)==0,"Zona morta");
    check(Intent(.009f,2,.034f,false)==0,"Trava impede translação");
    check(Sphere(new Ray(Vector3.back,Vector3.forward),Vector3.zero,.5f)==.5f,"Interseção com face próxima");
    Go("Mesa");Tick(0);
    var oldHub=hub.position;
    real=placed=tracked=true;clearance=.65f;height=.18f;hub.position=Vector3.zero;
    pitch=5;planeRotation=Quaternion.Euler(5,0,0);zoom=1;Tick(0);var center=pivot[0].position;
    pitch=45;planeRotation=Quaternion.Euler(45,0,0);zoom=2;Tick(0);
    check(Vector3.Distance(center,pivot[0].position)<.0001f,"Sol fixo de 5° a 45° com zoom");
    check(visibleScale*1.19f*Mathf.Sin(45*Mathf.Deg2Rad)<height,"Inclinação acima do tampo");
    check(Bound(2)*Extent<=clearance,"Escala cabe no contorno");
    var target=Vector3.right*.27f;
    check(!ValidateJump(target,.05f)&&!tracked,"Salto em espera");
    for(int i=0;i<6&&largeCorrection;i++)ValidateJump(target,.05f);
    check(!largeCorrection&&!havePose,"Correção consistente aceita");
    tracked=true;paused=false;float day=days;TrackingLost();Tick(.1f);
    check(!CanTouch&&day==days,"Perda suspende gestos e relógio");
    real=placed=tracked=false;hub.position=oldHub;
    Go("Mesa",3);Tick(0);
    Turn(new Vector2(.16f,.25f),.02f);Tick(0);var face=surface[body].rotation;Tick(5);Tick(2);
    check(Quaternion.Angle(face,surface[body].rotation)<.1f,"Hemisfério mantido após sete segundos");
    var p=(Vector2)cam.WorldToScreenPoint(pivot[3].position)+new Vector2(60,5);
    Vector3 LocalPoint(){var ray=cam.ScreenPointToRay(p);return surface[3].InverseTransformPoint(ray.GetPoint(Sphere(ray,pivot[3].position,RadiusOf(pivot[3])))).normalized;}
    var before=LocalPoint();ZoomOn(p,1.2f,0);Tick(0);
    check(Vector3.Angle(before,LocalPoint())<.1f,"Região sob a pinça preservada");
    info=true;Draw();Back();check(!info&&body==3&&zoom>1,"Fechar ficha preserva foco");
    Go("Atlas",4);OpenGrid(-1);Back();check(!grid&&body==4,"Voltar da grade");
    Go("Comparar",4);Back();check(page=="Atlas"&&body==4,"Retorno do comparador");
    Go("Ajustes");confirm=true;Draw();Back();check(!confirm&&page=="Ajustes","Cancelamento da limpeza");
    Go("Mesa");Tick(0);Overlay(3);check(actions.Count==0&&immersive,"Imersão sem controles");Back();check(!immersive&&exhibit,"Sair da imersão");
    var coords=new Vector3[10];
    float Hull(int i)=>i==6?sizes[i]*1.09f:i==7?sizes[i]*.815f:sizes[i]*.5f;
    bool NoCollision(float time){
        for(int i=0;i<10;i++){
            coords[i]=Ephemeris.Orbit(time/data.period[i]+i*.382f,radii[i],data.ecc[i]);
            if(i==9)coords[i]+=coords[3];
            for(int j=0;j<i;j++)if((coords[i]-coords[j]).magnitude<=Hull(i)+Hull(j))return false;
        }
        return true;
    }
    foreach(float testDay in new[]{206.25f,213.4f,287.45f})check(NoCollision(testDay),"Separação no dia "+testDay);
    bool annual=true;for(int i=0;i<=36526;i++)annual&=NoCollision(i*.01f);
    check(annual,"36.527 amostras anuais com envelopes dos anéis");
    float Radius(int i)=>i==3?radii[9]*(1+data.ecc[9])+Hull(9):Hull(i);
    for(int i=1;i<9;i++)check(radii[i]*(1-data.ecc[i])-Radius(i)>radii[i-1]*(1+data.ecc[i-1])+Radius(i-1),"Separação radial até "+data.names[i]);
    check(radii[9]*(1-data.ecc[9])>Hull(9)+Hull(3),"Lua fora da Terra no perigeu");
    roll=true;days=0;
 }
 public bool TestReady=>canvas&&hub&&!busy;
 public void PreviewAR(System.Action<string> capture,System.Action<bool,string> check){
    Go("Mesa");
    var oldLens=lens;var oldHub=hub.position;
    real=true;page="RA";lens=studio;
    try{
        studio.orthographic=false;studio.transform.position=new Vector3(0,.63f,-.74f);
        studio.transform.LookAt(Vector3.up*.07f);
        hub.position=Vector3.zero;hub.rotation=Quaternion.identity;
        ready=previewing=true;height=Footprint.Hover(studio.transform.position.magnitude);clearance=.7f;ResetPose();proposal=Bound(AutoFit(hub.position));
        sight=Guide(new Color(.4f,.98f,.77f,.95f)).transform;sight.localScale=Vector3.one*Extent*proposal;
        capture("PreviaSimulada");
        check(hub.gameObject.activeSelf&&placePanel&&marker&&ready,"Prévia 3D simulada e controle de confirmação");
        check(Mathf.Abs(hub.localScale.x-.36f*proposal)<.0001f,"Escala da proposta no quadro");
        var pt=new Vector2(425,640);InputFrame(1,pt,default);InputFrame(0,pt,default);
        check(!placed&&aim==pt&&!ready,"Toque altera a mira sem fixar");
        Forget();body=4;placed=tracked=true;shadowFade=1;
        studio.transform.position=new Vector3(0,.66f,-.84f);
        height=Footprint.Hover(studio.transform.position.magnitude);
        studio.transform.LookAt(Vector3.up*height);
        ResetPose();handStop=true;
        var ground=GameObject.CreatePrimitive(PrimitiveType.Cube);
        ground.transform.position=Vector3.down*.02f;
        ground.transform.localScale=new Vector3(5,.04f,4);
        var mat=new Material(Shader.Find("Universal Render Pipeline/Unlit"));
        mat.SetColor("_BaseColor",new Color(.66f,.68f,.72f));ground.GetComponent<MeshRenderer>().sharedMaterial=mat;
        try{
            capture("MarteRASimulada");
            float gap=pivot[4].position.y-RadiusOf(pivot[4]);
            check(gap>=.0799f,"Base de Marte suspensa na cena simulada");
            elevated=true;Tick(0);
            check(Mathf.Abs(pivot[4].position.y-RadiusOf(pivot[4])-gap-.1f)<.0001f,"Elevação adicional de 10 cm sem mudar o tamanho");
        }finally{elevated=false;ground.SetActive(false);Destroy(ground);Destroy(mat);placed=tracked=false;}
    }finally{
        studio.transform.SetPositionAndRotation(Vector3.back*3,Quaternion.identity);studio.orthographic=true;lens=oldLens;real=false;hub.position=oldHub;Go("Mesa");
    }
 }
 public void NewVersion(System.Action<bool,string> check,System.Action<string> capture){
    check(System.Array.TrueForAll(program.notes,text=>!text.Contains("?")),"Laboratório sem perguntas");
    lesson=0;Lesson(0);Tick(0);capture("Estacoes");
    bool framed=true;
    for(int k=0;k<12;k++){
        step=k;Tick(0);
        var earth=cam.WorldToViewportPoint(pivot[3].position);
        framed&=earth.x>.07f&&earth.x<.93f;
    }
    check(framed,"Terra dentro do quadro nos doze passos");
    lesson=2;Lesson(0);Change(6);Tick(0);capture("Eclipse");
    Go("Mesa");paused=false;Tick(0);
    var pixel=(Vector2)studio.WorldToScreenPoint(pivot[5].position);
    ZoomOn(pixel,9,0);Tick(0);
    check(Vector2.Distance(pixel,studio.WorldToScreenPoint(pivot[5].position))<1&&paused,"Foco da pinça em Júpiter e pausa de aproximação");
    MoveScene(pixel,pixel+Vector2.left*35);Tick(0);
    check(Vector2.Distance(pixel+Vector2.left*35,studio.WorldToScreenPoint(pivot[5].position))<1,"Dois dedos deslocam a vista ampliada");
    var offset=deskOffset;Select(5);Tick(0);Pinch(99,0);Tick(0);
    check(zoom==16&&studio.WorldToViewportPoint(pivot[5].position).z-RadiusOf(pivot[5])>studio.nearClipPlane,"Detalhe a 16× sem corte frontal");
    Select(-1);Tick(0);check(zoom==9&&deskOffset==offset,"Zoom e deslocamento restaurados");
    Pinch(50,0);Tick(0);check(zoom==24&&-studio.transform.position.z>1.22f*zoom+studio.nearClipPlane,"Mesa a 24× sem corte frontal");
    ResetPose();Tick(0);
    paused=true;var middle=new Vector2(preview.width*.5f,preview.height*.5f);
    for(int i=0;i<4;i++){
        InputFrame(2,middle-Vector2.right*39,middle+Vector2.right*39);
        InputFrame(2,middle-Vector2.right*110,middle+Vector2.right*110);
        InputFrame(0,default,default);Tick(0);
    }
    check(zoom==24,"Quatro pinças chegam ao zoom máximo do sistema");
    check(Vector2.Distance(middle,studio.WorldToScreenPoint(pivot[0].position))<1,"Sol enquadrado após quatro pinças no centro");
    until=0;capture("Mesa24x");
    ResetPose();Tick(0);
    ZoomOn(new Vector2(413,1172),24,0);Tick(0);
    check(System.Array.Exists(pivot,t=>{var p=studio.WorldToViewportPoint(t.position);return p.x>=0&&p.x<=1&&p.y>.15f&&p.y<.87f;}),"Pinça entre órbitas mantém um astro à vista");
    ResetPose();Tick(0);
    var jupiterScreen=(Vector2)studio.WorldToScreenPoint(pivot[5].position);
    ZoomOn(jupiterScreen,24,0);Tick(0);
    check(Vector2.Distance(jupiterScreen,studio.WorldToScreenPoint(pivot[5].position))<1,"Júpiter permanece sob os dedos a 24×");
    MoveScene(jupiterScreen,middle);Tick(0);capture("Jupiter24x");
    ResetPose();Tick(0);check(deskOffset==Vector2.zero&&zoom==1,"Restaurar vista recentraliza a mesa");
    check(!lens.GetComponent<UnityEngine.XR.ARFoundation.AROcclusionManager>(),"Câmera sem recorte por mapa de profundidade");
    real=placed=tracked=true;clearance=2;hub.position=Vector3.zero;
    bool safe=true;
    for(int k=0;k<10;k++){
        body=k;
        foreach(float distance in new[]{.26f,.5f,1f,2f,3.8f}){
            height=Footprint.Hover(distance);zoom=3;Tick(0);
            float edge=pivot[k].position.y-pivot[k].lossyScale.x*(k==6?1.09f:k==7?.814f:.5f);
            safe&=edge>=Footprint.AirGap-.0001f;
        }
    }
    check(safe,"Dez astros e anéis a pelo menos 8 cm do apoio em cinco distâncias");
    body=-1;height=.19f;zoom=3;safe=true;
    for(int k=0;k<=180;k+=5){
        pitch=k;planeRotation=Quaternion.Euler(k,0,0);Tick(0);
        for(int j=0;j<10;j++)safe&=pivot[j].position.y-pivot[j].lossyScale.x*(j==6?1.09f:j==7?.814f:.5f)>=.0799f;
    }
    check(safe,"Folga da maquete de 0° a 180°");
    real=placed=tracked=paused=false;Go("Mesa");
 }
 public void Tests(){
 for(int i=0;i<8;i++){lesson=i;Lesson(0);for(int j=0;j<(i==2?6:1);j++)Change(1);Tick(0);if(!Get("v"+(10+i)))throw new System.Exception("Experimento");}
 if(Completed()!=5)throw new System.Exception("Missões");
 lesson=1;Lesson(0);Change(1);}
 public void Preview(int width,int height){
 canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=studio;canvas.planeDistance=.6f;
 preview=new Rect(0,0,width,height);Draw();Tick(0);Refresh();if(real&&!placed&&ready)status.text="Superfície pronta";if(real&&placed)status.text="Ancorado";}
}}
#endif