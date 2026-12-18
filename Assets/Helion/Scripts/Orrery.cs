using UnityEngine;
namespace Helion {
public partial class Observatory {
 Transform hub,table,rocks,comet;
 Transform[] pivot=new Transform[10],surface=new Transform[10];
 Material[] mats=new Material[10];
 LineRenderer[] paths=new LineRenderer[10];
 Mesh near,far;
 float animatedStep;
 void LabFrame(float dt){
    if(!lab)return;
    int limit=lesson==7?24:12;
    var delta=Mathf.Repeat(step-animatedStep+limit*.5f,limit)-limit*.5f;
    animatedStep=dt==0||reduced?step:Mathf.Repeat(animatedStep+delta*(1-Mathf.Exp(-dt*18)),limit);
 }
 float[] sizes={.136f,.04f,.048f,.058f,.046f,.098f,.078f,.061f,.06f,.016f};
 float[] radii={0,.119f,.196f,.29f,.415f,.56f,.78f,1.012f,1.17f,.043f};
 Texture[] maps=new Texture[10];
 MeshFilter[] meshes=new MeshFilter[10];
 Transform shadow;
 LineRenderer dust,axis,alignmentLine;
 int highlight=-1;
 public float yaw,pitch,zoom=1,days,phase;
 float coast,manual,spin,lap;
 public bool paused,roll=true;
 bool playOverride;
 float visibleScale=1;
 int speed=2;
 float[] rates={.25f,.5f,1,2,5,10,25,50,100};
 bool system=>body<0;
 bool exhibit=>page=="Mesa"||page=="RA";
 bool lab=>page=="Laboratório";
 bool duo=>compareAR||page=="Comparar"||lab&&(lesson==5||lesson==6);
 bool alignment=>lab&&lesson<5;
 Transform Node(string id,Transform parent){
 var t=new GameObject(id).transform;t.SetParent(parent,false);return t;}
 Material Ink(Color c){var m=new Material(Resources.Load<Shader>("Ink"));m.color=c;return m;}
 Mesh Shape(string id)=>Resources.Load<GameObject>("Models/"+id).GetComponentInChildren<MeshFilter>().sharedMesh;
 Transform Solid(Transform parent,Mesh mesh,Material mat){
 var t=Node(mesh.name,parent);t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=mat;return t;}
 LineRenderer Line(Transform parent,int count,float width,Material mat){
 var l=Node("Traço",parent).gameObject.AddComponent<LineRenderer>();l.useWorldSpace=false;l.sharedMaterial=mat;l.widthMultiplier=width;l.positionCount=count;return l;}
 Transform sky,halo;
 void Make(){
 hub=Node("Observatório",null);table=Node("Eclíptica",hub);near=Shape("PlanetNear");Calibrate();far=Shape("PlanetFar");
 var ink=Ink(new Color(.41f,.74f,1,.46f));
 for(int i=0;i<10;i++){
 var t=pivot[i]=Node(data.names[i],table);
 var m=mats[i]=new Material(Resources.Load<Shader>("Surface"));
 m.mainTexture=maps[i];m.SetFloat("_Kind",i);
 m.SetColor("_Tint",i==3||i==7||i==8?new Color(.15f,.52f,1):new Color(.73f,.39f,.17f));
 if(i==3){m.SetTexture("_Night",Resources.Load<Texture>("Textures/earth_nightmap"));m.SetTexture("_Cloud",Resources.Load<Texture>("Textures/earth_clouds"));}
 surface[i]=Instantiate(modelPrefab,t).transform;
 meshes[i]=surface[i].GetComponent<MeshFilter>();meshes[i].sharedMesh=near;surface[i].GetComponent<MeshRenderer>().sharedMaterial=m;surface[i].localScale=Vector3.one/near.bounds.size.x;
 if(i==6)Ring(t);
 if(i==7){var faint=Line(t,96,.006f,Ink(new Color(.65f,.92f,1,.41f)));faint.loop=true;for(int k=0;k<96;k++)faint.SetPosition(k,Ephemeris.Orbit(k/96f,.81f,0));}
 if(i>0){var l=paths[i]=Line(table,128,i==9?.0009f:.0032f,ink);l.loop=true;
 for(int k=0;k<128;k++)l.SetPosition(k,Ephemeris.Orbit(k/128f,radii[i],data.ecc[i]));}
 }
 var quad=new Mesh();quad.vertices=new[]{new Vector3(-.5f,-.5f),new Vector3(.5f,-.5f),new Vector3(.5f,.5f),new Vector3(-.5f,.5f)};quad.triangles=new[]{0,1,2,0,2,3};
 var haze=new Material(Resources.Load<Shader>("Halo"));halo=Solid(pivot[0],quad,haze);halo.localScale=Vector3.one*4;
 var contact=new Material(Resources.Load<Shader>("Contact"));shadow=Solid(hub,quad,contact);shadow.localRotation=Quaternion.Euler(90,0,0);
 axis=Line(pivot[3],2,.005f,Ink(new Color(.35f,.95f,1)));axis.SetPosition(0,Vector3.down*.83f);axis.SetPosition(1,Vector3.up*.83f);
 alignmentLine=Line(table,3,.0024f,ink);
 var night=new Material(haze);night.SetFloat("_Sky",1);sky=Solid(studio.transform,quad,night);sky.localPosition=Vector3.forward*10;
 rocks=Node("Cinturão",table);
 var rock=Shape("Rock");var clay=new Material(Resources.Load<Shader>("Regolith"));clay.SetColor("_BaseColor",new Color(.81f,.75f,.63f,1));clay.SetTexture("_BaseMap",mats[9].mainTexture);
 var combine=new CombineInstance[155];
 for(int j=0;j<combine.Length;j++){
 float a=j*137.508f;
 combine[j].mesh=rock;combine[j].transform=Matrix4x4.TRS(Ephemeris.Orbit(a,.485f+.012f*Mathf.Sin(j*18),.01f)+Vector3.up*.011f*Mathf.Sin(j),Quaternion.Euler(a,j,0),new Vector3(.004f,.003f,.006f)*(1+.60f*Mathf.Sin(j*21))/rock.bounds.size.x);}
 var belt=new Mesh();belt.CombineMeshes(combine);Solid(rocks,belt,clay);
 comet=Solid(table,rock,Ink(Color.white));comet.localScale=Vector3.one*.014f/rock.bounds.size.x;
 dust=Line(table,3,.019f,Ink(new Color(1,.72f,.46f,.46f)));dust.endWidth=0;dust.endColor=Color.clear;
 tail=Line(table,2,.013f,Ink(new Color(.67f,.88f,1,.68f)));tail.endWidth=0;tail.endColor=Color.clear;
 }
 LineRenderer tail;
 void Ring(Transform t){
 int[] pattern={0,1,2,1,3,2};var r=new Mesh();var p=new Vector3[258];var uv=new Vector2[258];var idx=new int[768];
 for(int j=0;j<=128;j++){
 var v=Quaternion.Euler(0,j*360/128f,0)*Vector3.right;
 p[j*2]=v*.615f;p[j*2+1]=v*1.09f;uv[j*2]=new Vector2(1,.5f);uv[j*2+1]=new Vector2(0,.5f);
 if(j<128)for(int k=0;k<6;k++)idx[j*6+k]=2*j+pattern[k];}
 r.vertices=p;r.uv=uv;r.triangles=idx;r.RecalculateBounds();
 var m=Ink(new Color(1,.93f,.8f,.95f));m.mainTexture=Resources.Load<Texture>("Textures/saturn_ring_alpha");Solid(t,r,m);}
 public void Tick(float dt){
 LabFrame(dt);
 bool home=page=="Início";
 bool walk=page=="RA"&&walking&&system;
 bool all=system&&!alignment&&!duo;
 bool ornaments=all&&!walk&&(!DeskSystem||zoom<6)&&!throttled;
 bool active=home||exhibit||page=="Atlas"||lab||duo;
 sky.gameObject.SetActive(!real);
 if(!real&&(!active||grid)){studio.orthographicSize=.45f/studio.aspect;sky.localScale=new Vector3(.95f,studio.orthographicSize*2,1);sky.localPosition=Vector3.forward*10;}
 float amount=!real?1:previewing?(ready?.69f:.37f):placed?Footprint.Visibility(lost):0;
 shadowFade=real&&placed?Mathf.Min(amount,shadowFade+dt*4):amount;
 Shader.SetGlobalFloat("_HelionPresence",shadowFade);
 Shader.SetGlobalFloat("_HelionLight",real?exposure:1);
 Shader.SetGlobalFloat("_HelionWarmth",real?warmth:0);
 hub.gameObject.SetActive(active&&!grid&&amount>0);
 if(!real&&home)sky.localPosition=new Vector3(Mathf.Sin(Time.time*.14f)*(reduced?0:.009f),0,10);else sky.localPosition=Vector3.forward*10;
 if(!hub.gameObject.activeSelf){visibleScale=.1f;return;}
 UpdateWalkway(walk);
 if(!grid&&(home||!paused)&&(!reduced||playOverride&&!home)&&!lab&&(!real||placed&&tracked)&&!(Focused&&handStop)&&count==0&&!menu&&!info&&(manual<=0||system)){
 phase+=dt*rates[speed];if(all)days+=dt*2*rates[speed];
 
 }
 if(roll&&all&&!walk&&manual<=0&&count==0&&CanTouch&&!info&&!menu&&!paused&&(!reduced||playOverride))yaw+=dt*program.autoTurn*Mathf.Clamp01(-manual*2);
 if(count==0&&CanTouch&&!info&&!menu){manual-=dt;yaw+=coast*dt;}coast*=Mathf.Exp(-5*dt);
 float goal=real?(previewing?proposal:Vertical(zoom))*(all&&!walk?.36f:1):zoom;

 visibleScale=dt<=0||reduced||count>0?goal:Mathf.Lerp(visibleScale,goal,1-Mathf.Exp(-dt*22));
 if(real||page=="Mesa")visibleScale=goal;
 hub.localScale=Vector3.one*visibleScale;
 table.localRotation=lab&&labZoom?Quaternion.Euler(12,-60,0):Focused?globe:TablePose;
 float rise=FloorRise;
 table.localPosition=real?Vector3.up*((rise+(walk?.24f:height+Lift))/Mathf.Max(.001f,visibleScale)):Vector3.zero;
 shadow.gameObject.SetActive(real&&!walk);
 shadow.localPosition=Vector3.up*((rise+.003f)/visibleScale);float spread=(walk?0:height+Lift)/Mathf.Max(.05f,visibleScale);
 shadow.localScale=Vector3.one*((all?1.35f:duo?.9f:body==6?.42f:.47f)+spread*.46f);
 Shader.SetGlobalFloat("_ContactStrength",Mathf.Lerp(.39f,.085f,Mathf.InverseLerp(.1f,1.05f,spread)));
 if(!real){
 float width=home?.64f:all?2.54f:fullAtlas?.54f:alignment?1.07f:duo?.95f:page=="Atlas"?Mathf.Max(.52f,.348f*400/Mathf.Max(200,H-550)):.52f;
 if(home&&!reduced&&!Application.isBatchMode)width*=Mathf.Lerp(1.14f,1,Mathf.SmoothStep(0,1,(Time.unscaledTime-searchStart)/1.8f));
 // With orthographic projection depth doesn't affect magnification. Keep the entire
 // enlarged model between the near plane and the background at every pitch.
 float depth=page=="Mesa"?Mathf.Max(3,visibleScale*(all?1.35f:.36f)+1):3;
 studio.transform.position=Vector3.back*depth;
 sky.localPosition=new Vector3(sky.localPosition.x,0,depth*2+4);
 cam.orthographicSize=width*.5f/cam.aspect;
 sky.localScale=new Vector3(width*1.05f,cam.orthographicSize*2,1);
 hub.position=new Vector3(home?0f:0,(home?.099f:duo?.19f:lab?.118f:page=="Atlas"&&!fullAtlas?123f/H:0)*cam.orthographicSize*2,0);
 if(DeskSystem)hub.position+=new Vector3(deskOffset.x,deskOffset.y,0);
 hub.rotation=Quaternion.identity;}
 rocks.gameObject.SetActive(ornaments&&!previewing&&shadowFade>.9f&&quality>0);rocks.localRotation=Quaternion.Euler(0,days*.5f,0);
 comet.gameObject.SetActive(ornaments);tail.gameObject.SetActive(ornaments);
 comet.localPosition=Ephemeris.Orbit(days/90,.46f,.72f)+Vector3.up*.088f;
 dust.gameObject.SetActive(ornaments);dust.SetPosition(0,comet.localPosition);dust.SetPosition(1,comet.localPosition+comet.localPosition.normalized*.063f);dust.SetPosition(2,comet.localPosition+Quaternion.Euler(0,14,0)*comet.localPosition.normalized*.15f);
 tail.SetPosition(0,comet.localPosition);tail.SetPosition(1,comet.localPosition+comet.localPosition.normalized*.18f);
 for(int i=0;i<10;i++){
 bool show=all||(alignment?(i==0||i==3||i==9&&lesson!=0&&lesson!=4):i==body||duo&&i==other);
 if(i>0){
    paths[i].gameObject.SetActive(all&&lines&&!walk&&(!DeskSystem||zoom<8));
    if(all)paths[i].widthMultiplier=(i==9?.0018f:.0034f)*(real?Mathf.Clamp(visibleScale*1.65f,.24f,1):1);
 }
 var t=pivot[i];t.gameObject.SetActive(show&&(!labZoom||!lab||i==(lesson==2?3:9)));if(!show)continue;
 float size=all?sizes[i]:home?(i==6?.286f:.33f):i==6?.219f:.348f;
 Vector3 p=Vector3.zero;
 if(all){
 p=Ephemeris.Orbit(days/data.period[i]+i*.382f,radii[i],data.ecc[i]);
 if(walk&&i<9){p=new Vector3(0,0,i*lap);size*=2.6f;}
 if(i==9){if(walk){p*=3;size*=2.6f;}paths[i].transform.localPosition=pivot[3].localPosition;p+=pivot[3].localPosition;}
 }else if(duo){size=(body==6||other==6?.209f:.285f)*(normalizePair&&!lab?1:data.diameter[i]/Mathf.Max(data.diameter[body],data.diameter[other]));p.x=i==body?-.213f:.213f;}
 else if(alignment){
 size=i==0?.20f:i==3?.137f:.079f;
 p=lesson==0||lesson==4
    ?(i==0?Vector3.zero:Ephemeris.Orbit(animatedStep/12f,.338f,0))
    :i==0?Vector3.left*.34f:i==3?Vector3.right*.14f:pivot[3].localPosition+Ephemeris.Orbit(animatedStep/12f,.213f,0);
 }
 t.localPosition=p;t.localScale=Vector3.one*size;
 t.localRotation=Quaternion.Euler(0,0,lab&&lesson==7?animatedStep*15:data.axis[i]);
 if(i==0)halo.rotation=cam.transform.rotation;
 float turn=all?(i==9?(days/data.period[9]+9*.382f)*360:days*360*24/data.hours[i]):alignment?(lesson==4?365.26f*animatedStep*30:animatedStep*30):spin+phase*8;
 surface[i].localRotation=Quaternion.Euler(0,turn,0);
 var m=mats[i];m.SetFloat("_Picked",highlight==i?1:0);if(i==3)m.SetFloat("_Lights",nightLights?1:0);m.SetFloat("_Phase",all?days*.5f:phase);
 if(i==3||i==4||i==9)m.SetFloat("_DetailBias",!Economical&&zoom>=2&&!home?-.42f:0);
 if(Time.frameCount%12==i&&dt>0){
 float px=cam.orthographic?t.lossyScale.x*cam.pixelHeight/(2*cam.orthographicSize):t.lossyScale.x*cam.pixelHeight/(2*Mathf.Max(.01f,Vector3.Distance(t.position,cam.transform.position))*Mathf.Tan(cam.fieldOfView*Mathf.Deg2Rad*.5f));
 Mesh lod=px<(Economical?140:68)?far:near;
 if(meshes[i].sharedMesh!=lod){meshes[i].sharedMesh=lod;surface[i].localScale=Vector3.one/lod.bounds.size.x;}
 }
 m.SetVector("_LightDir",(all||alignment)&&i!=0?pivot[0].position-t.position:cam.transform.TransformDirection(new Vector3(-.85f,.46f,-.48f)));
 m.SetVector("_Blocker",Vector4.zero);
 }
 PositionView();AnimateFocus();
 axis.gameObject.SetActive(lab&&(lesson==7||lesson==0||lesson==4));
 alignmentLine.gameObject.SetActive(alignment&&!labZoom&&lesson>=1&&lesson<=3);
 if(alignmentLine.gameObject.activeSelf){alignmentLine.SetPosition(0,pivot[0].localPosition);alignmentLine.SetPosition(1,pivot[3].localPosition);alignmentLine.SetPosition(2,pivot[9].localPosition);}
 if(alignment&&(lesson==2||lesson==3)){
    int target=lesson==2?3:9,block=target==3?9:3;
    Vector3 center=pivot[block].position;
    mats[target].SetFloat("_SourceRadius",.09f*visibleScale);
    mats[target].SetVector("_Sun",pivot[0].position);
    mats[target].SetVector("_Blocker",new Vector4(center.x,center.y,center.z,pivot[block].lossyScale.x*.5f));
 }
 }
}}