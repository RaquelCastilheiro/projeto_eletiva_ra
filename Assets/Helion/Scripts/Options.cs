using UnityEngine;
namespace Helion{
public partial class Observatory{
    void Explorer(){
        Console();
        if(!menu)return;
        void Open(int id){sheet=id;Draw();}
        void Close(){menu=false;sheet=0;Draw();}
        void Mode(int id){
            savedAuto=autoPaused=false;roll=id==0;paused=id==2;handStop=Free&&id==1;
            playOverride=id!=2;manual=-1;coast=0;Close();
        }
        bool available=!real||placed&&tracked;
        if(!available)sheet=0;
        int rows=sheet switch{1=>hasView&&customReal==real?6:5,2=>5,3=>3,4=>4,5=>3,6=>1,7=>4,
            _=>!available?3:real?6:4};
        float y=H-96-rows*54;
        Plate(12,y,376,H-y-12,border,25);Plate(13,y+1,374,H-y-14,veil,24);
        Plate(180,y+9,40,3,border,1);
        if(sheet>0)Key("left",44,y+36,()=>Open(0),false);
        string heading=sheet switch{1=>"Enquadramento",2=>"Exibição",3=>"Velocidade",4=>"Como observar",5=>"Caminhada no piso",6=>"Qual astro observar",7=>"Mais opções",_=>real?"Realidade aumentada":"Observação"};
        T(heading,sheet>0?69:32,y+14,260,44,20,paper,1);
        Key("close",355,y+36,Close,false);
        y+=61;
        void Row(string text,System.Action run,string value=""){RowItem(text,value,y,run,false,52);y+=54;}
        void Pair(string a,System.Action left,string b,System.Action right,int active=-1){
            B(a,26,y,170,left,active==0?2:3,46);B(b,204,y,170,right,active==1?2:3,46);y+=54;
        }
        if(sheet==6){Pair(data.names[choiceA],()=>Select(choiceA),data.names[choiceB],()=>Select(choiceB));return;}
        if(sheet==5){
            T("Use apenas no piso. A câmera estima a largura, mas não detecta obstáculos. Confira o caminho antes de andar.",32,y,336,96,16,muted);
            y+=108;Pair("Ficar parado",Close,"Estou no piso",Walk,1);return;
        }
        if(sheet==4){
            T("Arraste para girar. Abra dois dedos para ampliar e gire os dedos para inclinar. Deslize os dois juntos para mover.\n\nA mira restaura a vista. Toque no nome para escolher um astro. No modo individual, dois toques alternam o zoom.",33,y,334,199,16,paper);return;
        }
        if(sheet==1){
            Pair("De cima",()=>Preset(90),"De lado",()=>Preset(0));
            Pair("Inclinada",()=>Preset(56),"Restaurar",()=>{ResetPose();Close();});
            Row("Giro da maquete",()=>{roll=!roll;coast=0;manual=-1;Draw();},roll?"Sim":"Não");
            Row("Guardar vista",()=>{custom=TablePose;customZoom=zoom;customOffset=deskOffset;customAngles=new Vector2(pitch,yaw);customReal=real;hasView=true;Draw();});
            if(hasView&&customReal==real)Row("Minha vista",()=>{following=-1;planeRotation=custom;pitch=customAngles.x;yaw=real?0:customAngles.y;zoom=Bound(customZoom);deskOffset=customOffset;roll=false;Close();});
            Pair("−",()=>{Pinch(.84f,0);Close();},"+",()=>{Pinch(1.19f,0);Close();});return;
        }
        if(sheet==2){
            Row("Órbitas",()=>{SaveBool("linhas",lines=!lines);Draw();},lines?"Sim":"Não");
            Row("Nomes",()=>{SaveBool("nomes",names=!names);Draw();},names?"Sim":"Não");
            Row("Luzes da Terra",()=>{SaveBool("noite",nightLights=!nightLights);Draw();},nightLights?"Sim":"Não");
            Row("Inércia",()=>{inertia=inertia==0?.55f:inertia<1?1:0;PlayerPrefs.SetFloat("inercia",inertia);Draw();},inertia==0?"Desligada":inertia<1?"Suave":"Forte");
            Row("Texto maior",ToggleText,largeText?"Sim":"Não");return;
        }
        if(sheet==3){
            for(int i=0;i<rates.Length;i++){int k=i;B(N(rates[k])+"×",26+117*(i%3),y+54*(i/3),112,()=>{PlayerPrefs.SetInt("tempo",speed=k);Close();},i==speed?2:3);}
            return;
        }
        if(sheet==7){
            Pair("Exibição",()=>Open(2),"Velocidade",()=>Open(3));
            Pair("Tela cheia",()=>{immersive=true;Close();Message("Toque para voltar.");},"Como usar",()=>Open(4));
            if(real)Pair(walking?"Parar caminhada":"Caminhada",Walk,"Mesa 3D",()=>Go("Mesa",body));
            else Pair("Girar 15°",()=>{Pinch(1,15);Close();},"Reiniciar tempo",()=>{days=phase=0;Close();});
            Pair("−",()=>{Pinch(.84f,0);Close();},"+",()=>{Pinch(1.19f,0);Close();});return;
        }
        if(!available){
            if(moving)Row("Cancelar mudança",CancelMove);
            else if(placed)Row("Tentar novamente",()=>{Close();Recover(true);});
            else Row("Refazer busca",()=>{Close();Recover(true);});
            Row("Mesa 3D",()=>Go("Mesa",body));Row("Início",()=>Go("Início",6));return;
        }
        int mode=paused||reduced&&!playOverride?2:Free?handStop?1:0:roll?0:1;
        B("Automático",26,y,126,()=>Mode(0),mode==0?2:3);
        B("Livre",157,y,87,()=>Mode(1),mode==1?2:3);
        B("Inspeção",249,y,125,()=>Mode(2),mode==2?2:3);y+=54;
        if(real){
            if(walking)Row("Parar caminhada",Walk);
            else if(locked)Row("Destravar posição",()=>{locked=false;Draw();});
            else Pair("Reposicionar",Relocate,"Travar posição",()=>{locked=true;Draw();});
            if(!walking)Row("Altura",()=>{zoom=Vertical(zoom);elevated=!elevated;zoom=Vertical(zoom);Close();},elevated?"+10 cm":"Normal");
            else Row("Como usar",()=>Open(4));
            if(Outside&&clearance>=Extent*.24f)Row("Ajustar à área",()=>{zoom=Bound(zoom);Close();});
            else Row("Mesa 3D",()=>Go("Mesa",body));
        }else Row("Abrir em RA",()=>Launch(body,compareAR));
        if(DeskSystem&&zoom>4)Row(following>=0?"Soltar "+data.names[following]:"Acompanhar astro",()=>{FollowNearest();Close();});
        else if(system&&!walking)Row("Vistas",()=>Open(1));
        else Row("Velocidade",()=>Open(3),N(rates[speed])+"×");
        Pair("Início",()=>Go("Início",6),"Mais opções",()=>Open(7));
    }
    void ToggleText(){SaveBool("largeText",largeText=!largeText);Draw();}
}
}