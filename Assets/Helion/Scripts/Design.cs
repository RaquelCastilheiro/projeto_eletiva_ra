using UnityEngine;
using UnityEngine.UI;
namespace Helion {
public partial class Observatory {
    Color ink=new Color32(3,6,22,255), border=new Color32(48,70,120,255), muted=new Color32(176,198,236,255);
    Color veil=new Color32(6,14,42,247);
    RawImage Plate(float x,float y,float w,float h,Color c,float r=15){
        var plate=(PanelInk)Fill(x,y,w,h,c);
        plate.radius=r;plate.SetVerticesDirty();
        return plate;
    }
    void Icon(string shape,float x,float y,float size,Color color){
        var g=Borrow(glyphPool,shape,x-size/2,y-size/2,size,size);
        g.shape=shape;g.color=color;g.SetAllDirty();
    }
    void Key(string icon,float x,float y,System.Action run,bool solid=true){
        if(solid){
            Plate(x-22,y-22,44,44,new Color32(82,121,198,146),14);
            Plate(x-21,y-21,42,42,new Color32(9,22,55,236),13);
        }
        Icon(icon,x,y,22,paper);
        Hit(x-23,y-23,46,46,run);
    }
    void RowItem(string label,string value,float y,System.Action run,bool warning=false,float h=51){
        Fill(34,y+h-1,332,1,border);
        T(label,34,y,219,h,15,warning?orange:paper,1);
        if(value=="Sim"||value=="Não"){
            bool on=value=="Sim";
            Plate(325,y+h/2-11,41,22,on?orange:border,11);
            Plate(on?345:328,y+h/2-8,16,16,on?coal:paper,8);
        }else{
            var t=T(value,246,y,99,h,14,sand,0);t.alignment=TextAnchor.MiddleRight;
            Icon("right",360,y+h/2,14,muted);
        }
        Hit(20,y,360,h,run);
    }
    void ShadeEdge(float y,float h,bool top=false){
        var fade=Borrow(shadePool,"Luz",-160,y,720,h);
        fade.top=top;fade.color=new Color32(3,7,26,(byte)(real?227:245));fade.SetAllDirty();
    }
    void Home(){
        Fill(19,15,52,52,Color.white,Resources.Load<Texture>("light"));
        T("H E L I O N",80,13,157,53,21,paper,1);
        T("AR",208,15,44,50,13,orange,2);
        Key("adjust",355,41,()=>Go("Ajustes"));
        T("S I S T E M A   S O L A R",51,94,298,36,13,sand,2,true);
        float top=H-229;
        float name=top-68;
        Key("left",60,name+21,()=>HomeCycle(-1),false);
        Key("right",340,name+21,()=>HomeCycle(1),false);
        T(data.names[body],82,name-6,236,47,26,paper,1,true);
        Hit(84,name-7,232,49,()=>Go("Atlas",body));
        for(int i=0;i<10;i++)Plate(135+i*14,name+47,i==body?10:4,4,i==body?orange:border,2);
        Plate(22,top+6,356,59,orange,30);
        Icon("ar",62,top+35,26,coal);
        T("Explorar em RA",93,top+5,207,59,19,coal,1,true);
        Icon("right",342,top+35,20,coal);
        Hit(22,top+6,356,59,()=>Launch(-1));
        Icon("layers",64,top+99,21,orange);
        T("Mesa 3D",87,top+74,104,52,16,paper,1);
        Hit(22,top+74,171,52,()=>Go("Mesa"));
        Fill(199,top+88,1,23,border);
        Icon("expedition",233,top+99,22,orange);
        T("Expedições",255,top+74,124,52,16,paper,1);
        Hit(205,top+74,171,52,()=>Go("Expedições"));
    }
    void Nav(){
        Plate(13,H-85,374,74,border,26);
        Plate(14,H-84,372,72,veil,25);
        string[] nav={"Início","Atlas","Laboratório","Diário"};
        string[] glyph={"spark","atlas","lab","diary"};
        for(int j=0;j<4;j++){
            int n=j;float x=62+j*92;
            bool active=page==nav[n]||(page=="Comparar"&&n==1);
            if(active)Plate(x-41,H-79,82,62,sage,21);
            Icon(glyph[n],x,H-58,22,active?orange:muted);
            T(nav[n],x-44,H-46,88,28,13,active?orange:muted,1,true);
            Hit(x-45,H-82,90,69,()=>Go(nav[n],n==0?6:n==1?3:-1));
        }
    }
    Text gestureHint,zoomMeter;
    float lastMeter;
    void Console(){
        if(immersive){
            if(walking){Plate(18,17,364,53,veil);T("Observe os obstáculos",28,18,224,51,14,paper,1);B("Parar",264,21,110,()=>{immersive=false;Walk();},3);}
            status=T("",84,19,232,44,14,paper,1,true);status.enabled=false;
            return;
        }
        if(system&&names&&!info&&!menu&&(!real||placed))for(int i=0;i<10;i++){
            tagLines[i]=Fill(0,0,1,1,new Color(.65f,.83f,1,.55f));
            if(real)tagFields[i]=Plate(0,0,70,20,new Color32(4,13,39,180),9);
            tags[i]=T(data.names[i],0,0,70,20,13,paper,1,true);ShadowFor(tags[i]);
        }
        ShadeEdge(-48,153,true);
        Key("left",41,41,Back,false);
        if(!menu)Key("adjust",359,41,()=>{menu=true;info=false;sheet=0;Draw();});
        if(real){
            Plate(72,38,7,7,orange,4);
            status=T(placed?"Ancorado":"Buscando superfície",81,19,238,44,14,paper,1,true);
            if(recovery&&!menu){RecoverButtons();return;}
        }else{
            T("H E L I O N",78,13,164,22,11,orange,2);
            status=T("Mesa 3D",77,30,209,36,21,paper,1);
            zoomMeter=T("",242,22,77,39,15,orange,2,true);
            Hit(71,12,220,58,RouteHelp);
        }
        if(menu)return;
        if(real&&!placed){
            marker=T("+",158,H/2-42,84,84,42,paper,1,true);
            Plate(62,H-160,276,41,veil,20);
            T("Arraste a mira para escolher o ponto.",68,H-160,264,41,14,paper,1,true);
            if(moving)B("Cancelar",16,H-103,116,CancelMove,3,56);
            placeStart=root.childCount;
            B(moving?"Fixar aqui":"Posicionar",moving?142:55,H-103,moving?242:290,Place,2,56);
            placePanel=root.GetChild(placeStart).GetComponent<RawImage>();
            return;
        }
        float top=H-(expanded?177:128)-(largeText?18:0);
        ShadeEdge(top-60,H-top+70);
        if(!menu&&!info&&(walking||!Get(real?"hintAR":"hint3D"))){
            gestureHint=T(walking?"Observe o piso e os obstáculos.":real&&!locked?"Mova com dois dedos.":"Arraste para girar.",15,H-(expanded?220:171),370,34,14,real?paper:muted,0,true);
            if(real)ShadowFor(gestureHint);
        }
        Key("left",67,top+27,()=>Cycle(-1),false);
        Key("right",333,top+27,()=>Cycle(1),false);
        if(compareAR)T(normalizePair?"Mesmo tamanho":"Tamanho relativo",25,68,350,29,14,paper,1,true);
        string label=system?"Sistema Solar":compareAR?"Comparação":data.names[body];
        T(label,92,top+1,197,50,21,paper,1,true);
        Icon(info?"close":"down",282,top+27,17,orange);
        Hit(91,top+2,217,48,()=>{info=!info;menu=false;Draw();});
        bool stopped=paused||handStop||reduced&&!playOverride;
        float row=top+85;
        Key("photo",43,row,()=>StartCoroutine(Photo()),false);
        Plate(175,row-25,50,50,orange,25);
        Icon(stopped?"play":"pause",200,row,22,coal);
        Hit(174,row-26,52,52,()=>{autoPaused=savedAuto=false;if(stopped){playOverride=true;paused=handStop=false;}else paused=true;coast=0;Draw();});
        if(system){
            Key(expanded?"close":"time",119,row,()=>{expanded=!expanded;Draw();},false);
            Key("layers",281,row,()=>{menu=true;sheet=walking?0:1;Draw();},false);
        }else{
            T("Sistema",76,row-23,88,46,15,orange,1,true);Hit(79,row-24,82,48,()=>Select(-1));
            Icon("plus",281,row,22,paper);Hit(257,row-24,48,48,()=>Pinch(1.35f,0));
        }
        Key("center",357,row,()=>{ResetPose();Draw();},false);
        if(expanded&&system){
            clock=T("",31,H-62,109,44,13,sand,2);
            Plate(135,H-41,156,3,border,1.5f);cursor=Plate(135,H-45,10,10,orange,5);
            T("+30 dias",299,H-62,78,44,13,paper,1,true);Hit(303,H-63,74,46,()=>days+=30);
        }
        if(!system&&!menu&&!info&&!compareAR)Landmark();
        if(largeText&&!info){
            T("Foto",12,row+23,62,18,10,paper,1,true);
            if(system)T("Tempo",83,row+23,72,18,10,paper,1,true);
            T(stopped?"Retomar":"Pausar",163,row+25,74,18,10,paper,1,true);
            T(system?"Vistas":"Ampliar",244,row+23,74,18,10,paper,1,true);
            T("Restaurar",315,row+23,84,18,10,paper,1,true);
        }
        if(!info)return;
        actions.RemoveAll(a=>a.rect.y>80);
        float y=top-199;
        Plate(15,y,370,189,veil,23);
        T(system?"Escalas ilustrativas":compareAR?data.names[body]+" e "+data.names[other]:features[body],33,y+8,334,36,18,sand,1);
        T(system?"Tamanhos e distâncias são ilustrativos. Toque no relógio para mudar o dia ou segure a tela para abrir as opções.":compareAR?"Diferença de diâmetro de "+N(Mathf.Abs(data.diameter[body]-data.diameter[other]))+" km.":data.detail[body].Replace("   /   "," · ")+"\nDiâmetro de "+Value(body,0),33,y+43,334,77,15,paper);
        B("Escolher astro",29,y+127,212,()=>OpenGrid(-1),3);
        B("Fechar",249,y+127,122,()=>{info=false;Draw();},2);
    }
    RawImage placePanel;
    int placeStart;
}}