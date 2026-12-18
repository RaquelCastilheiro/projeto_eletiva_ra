#if UNITY_EDITOR
using UnityEngine;
using System.IO;
namespace Helion{
public partial class Observatory{
 public void Validate15(System.Action<bool,string> check,System.Action<string> capture){
    var filter=new SupportFilter();float edge=.5f;
    for(int i=0;i<4;i++)filter.Sample(.11f,.03f,.04f,ref edge);
    check(edge==.5f&&filter.rise>.025f&&filter.rise<=.03f,"Apoio • borda transitória e correção de 3 cm");
    filter.Restart();var hold=filter.rise;
    for(int i=0;i<12;i++)filter.Sample(.11f,.03f,.04f,ref edge);
    check(edge==.11f&&filter.rise>=hold,"Apoio • nova área persistente e altura retida");
    check(!CloseHit(Vector3.zero,Vector3.forward*.04f)&&!CloseHit(Vector3.zero,Vector3.up*.02f)&&CloseHit(Vector3.zero,Vector3.forward*.01f),"Confirmação com desvio horizontal e vertical");
    using(var narrow=new Unity.Collections.NativeArray<Vector2>(new[]{Vector2.zero,new Vector2(.42f,0),new Vector2(.42f,3),new Vector2(0,3)},Unity.Collections.Allocator.Temp))
        check(Corridor(narrow,new Vector2(.21f,.4f),Vector2.up)==0,"Mesa estreita não permite caminhada");
    using(var wide=new Unity.Collections.NativeArray<Vector2>(new[]{Vector2.zero,new Vector2(2,0),new Vector2(2,3),new Vector2(0,3)},Unity.Collections.Allocator.Temp))
        check(Corridor(wide,new Vector2(1,.4f),Vector2.up)>2,"Piso largo permite confirmação");
    Go("Mesa",4);Tick(0);
    real=placed=tracked=true;height=.20f;clearance=1;zoom=1;
    Pinch(2,0);float capped=zoom;elevated=true;Tick(0);
    check(zoom==capped,"Elevar sem mudar o diâmetro");Pinch(1.45f,0);
    check(zoom>capped,"Elevação libera pinça posterior");
    clearance=.04f;Tick(0);check(Outside&&visibleScale==zoom,"Borda não encolhe o astro");
    check(!ValidateJump(hub.position,.03f,Quaternion.Euler(0,36,0))&&!tracked,"Salto angular sem translação pede confirmação");
    lost=2.2f;CheckLoss();check(recovery,"Recuperação após perda persistente");
    real=placed=tracked=elevated=recovery=false;
    Go("Mesa",4);Tick(0);Turn(new Vector2(.14f,.3f),.03f);Tick(0);
    var center=new Vector2(360,750);DoubleZoom(center);Tick(0);var face=globe;DoubleZoom(center);Tick(.6f);
    check(Mathf.Abs(zoom-1)<.001f&&Quaternion.Angle(globe,face)<.05f&&handStop,"Desfazer zoom preserva a face e a pausa");
    var pt=new Vector2(300,680);
    spot.enabled=true;actions[spotIndex]=(new Rect(UI(pt)-Vector2.one*10,Vector2.one*20),actions[spotIndex].call);
    InputFrame(1,pt,default);InputFrame(2,pt,pt+Vector2.right*100);InputFrame(2,pt,pt+Vector2.right*175);InputFrame(0,pt,default);
    check(!info&&zoom>1.5f,"Pinça iniciada no marcador de superfície");
    Go("Mesa");paused=false;roll=true;Tick(0);
    Pinch(2,0);check(roll&&!paused,"Pinça simples preserva o giro");
    TouchPair(1,2,pt,pt+Vector2.right*100);TouchPair(1,2,pt+Vector2.up*35,pt+new Vector2(100,35));
    TouchPair(1,2,pt+Vector2.up*35,pt+new Vector2(160,77));
    check(gesture==7&&!roll&&zoom>3,"Mover, ampliar e torcer no mesmo contato");
    float held=zoom;TouchPair(2,3,center,center+Vector2.right*50);
    check(held==zoom&&gesture==0,"Troca de dedo reinicia a referência");InputFrame(0,pt,default);
    ResetPose();Pinch(6,0);check(autoPaused&&paused,"Pausa de aproximação");Pinch(.5f,0);check(!paused,"Retomada da pausa automática");
    paused=true;Pinch(2,0);Pinch(.5f,0);check(paused&&!autoPaused,"Pausa manual preservada");
    Scrub(140);float first=days;Scrub(286);check(days-first>365.25f,"Extremos do calendário");Scrub(213);check(Mathf.Abs(days-first-182.63f)<.01f,"Toque no meio da barra");
    foreach(int i in new[]{3,5,8}){
        Go("Mesa");zoom=24;following=i;followAt=Vector2.zero;paused=false;Tick(.1f);Turn(new Vector2(.12f,.2f),.04f);Tick(1);
        check(((Vector2)pivot[i].position).magnitude<.001f&&!paths[3].gameObject.activeSelf&&!rocks.gameObject.activeSelf,"Acompanhamento 24× • "+data.names[i]);
    }
    Go("Início",6);InputFrame(1,center,default);InputFrame(1,center+Vector2.right*250,default);InputFrame(0,pt,default);
    check(body==6&&handStop,"Arrastar Saturno mantém a seleção");
    Go("Atlas",4);Go("Comparar",4);body=1;other=8;normalizePair=true;compareAR=true;page="Mesa";Back();
    check(page=="Comparar"&&body==1&&other==8&&normalizePair,"Retorno de RA preserva a dupla");Back();check(page=="Atlas"&&body==4,"Origem da comparação preservada");normalizePair=false;
    var converted=Migrate("31/12   23:59   Marte\n01/01   10:00   Olympus Mons");
    check(converted.entries.Count==2&&converted.entries[0].id==4&&converted.entries[1].id==4,"Migração de registros antigos sem inventar ano");
    var f=Path.Combine(Application.temporaryCachePath,"Helion-"+System.Guid.NewGuid()+".png");
    try{
        var bytes=new byte[180*240*3];bytes[0]=240;
        System.Threading.Tasks.Task.Run(()=>SaveCapture(f,bytes,180,240)).GetAwaiter().GetResult();
        check(File.Exists(f)&&File.Exists(CachePath(f))&&Thumbnail(f,1).width==80,"PNG assíncrono e miniatura persistente");
    }finally{if(File.Exists(f))File.Delete(f);if(File.Exists(CachePath(f)))File.Delete(CachePath(f));}
    Go("Mesa");Budget(7,true,false);check(loadLevel==1,"Primeiro corte só nos efeitos");
    Budget(7,true,true);check(loadLevel==2,"Pressão sustentada reduz resolução");
    Budget(31,false,false);check(loadLevel==1,"Retomada parcial");Budget(31,false,false);check(loadLevel==0,"Retomada completa");
    int old=quality;
    foreach(int id in new[]{3,4,9}){
        Go("Mesa",id);
        foreach(int mode in new[]{0,1,2}){
            quality=mode;Apply();bool valid=true;
            foreach(int z in new[]{1,4,8,16}){zoom=z;Tick(0);valid&=visibleScale==z&&mats[id].mainTexture&&studio.WorldToViewportPoint(pivot[id].position).z>RadiusOf(pivot[id])+studio.nearClipPlane;}
            check(valid,"Níveis 1× a 16× • "+data.names[id]+" • "+mode);
        }
    }
    quality=old;largeText=true;Go("Mesa");expanded=true;menu=true;capture("PainelGrande");
    largeText=false;lesson=1;Go("Laboratório");step=9;capture("LuaVista");
    Lesson(1);step=6;labZoom=true;zoom=4;capture("Sombra");
    Go("Mesa");days=0;paused=false;roll=true;
 }
}}
#endif