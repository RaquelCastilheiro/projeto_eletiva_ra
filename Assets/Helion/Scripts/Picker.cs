using UnityEngine;
using UnityEngine.UI;
namespace Helion{
public partial class Observatory{
    int pickSide,volumeSlider=-1;
    RawImage[] dots=new RawImage[2];
    void AdjustVolume(float x){
        float v=Mathf.Clamp01((x-196)/162);
        if(volumeSlider==0){music.volume=ambience=v;PlayerPrefs.SetFloat("som",v);}
        else{volume=v;PlayerPrefs.SetFloat("volume",v);}
        var dot=dots[volumeSlider].rectTransform;dot.anchoredPosition=new Vector2(187+162*v,dot.anchoredPosition.y);
    }
    void Mixer(int id,string label,float v){
        float y=173+51*id;
        T(label,34,y-23,142,46,15,paper,1);
        Plate(196,y-2,162,4,border,2);
        dots[id]=Plate(187+162*v,y-9,18,18,orange,9);
    }
    void Thumb(int id,float x,float y,float w){
        var img=Plate(x,y,w,w,Color.white,w/2);img.texture=maps[id];img.SetVerticesDirty();
    }
    void OpenGrid(int side){pickSide=side;grid=true;Draw();}
    void GridView(){
        if(pickSide>=10){Stages(pickSide-10);return;}
        actions.Clear();spot=null;Fill(-80,-100,560,H+200,coal);
        Key("left",41,42,Back);
        T(pickSide==-2?"A descobrir":"Escolher astro",83,13,285,56,24,paper,1);
        float h=Mathf.Min(135,(H-118)/5);
        int slot=0;
        for(int k=0;k<10;k++){
            if(pickSide==-2&&Get("v"+k))continue;
            int i=k;float x=18+slot%2*186,y=92+slot/2*h;slot++;
            Plate(x,y,177,h-10,sage,17);
            Thumb(i,x+13,y+(h-65)/2,55);
            T(data.names[i],x+77,y,94,h-10,16,paper,1);
            Hit(x,y,177,h-10,()=>{
                if(pickSide==-2){Revisit(i);return;}
                if(pickSide<0){grid=false;Select(i);return;}
                if(i==(pickSide==0?other:body)){Message("Escolha dois astros diferentes.");return;}
                if(pickSide==0)body=i;else other=i;
                grid=false;ResetPose();Apply();
                if(lab){SaveBool("v"+(10+lesson),true);Log(program.topics[lesson]);}
                Draw();
            });
        }
    }
}}