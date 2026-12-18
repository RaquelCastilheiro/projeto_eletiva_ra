using UnityEngine;
using System.Linq;
using System.Globalization;
namespace Helion{
public partial class Observatory{
    string N(float n)=>n.ToString("#,0.##",CultureInfo.GetCultureInfo("pt-BR"));
    string Value(int i,int row){
        switch(row){
            case 0:return N(data.diameter[i])+" km";
            case 1:
                string[] parts=data.mass[i].Split('E');
                string power=string.Concat(parts[1].Select(c=>"⁰¹²³⁴⁵⁶⁷⁸⁹"[c-'0']));
                return parts[0]+" × 10"+power+" kg";
            case 2:return N(data.gravity[i])+" m/s²";
            case 3:return "≈ "+N(data.temp[i])+" °C";
            case 4:return N(data.hours[i])+" h";
            case 5:return i==0?"—":N(data.period[i])+" dias";
            default:return i==0?"—":N(data.distance[i])+" mi km";
        }
    }
    string[] facts={"Diâmetro","Massa","Gravidade","Temperatura","Rotação","Órbita","Distância ao Sol"};
    void AtlasCard(){
        B("Grade",211,20,83,()=>OpenGrid(-1),3,44);
        Key(fullAtlas?"close":"expand",353,42,()=>{fullAtlas=!fullAtlas;Draw();});
        if(fullAtlas){Landmark();return;}
        Key("left",41,110,()=>Select((body+9)%10));
        Key("right",359,110,()=>Select((body+1)%10));
        T(data.names[body],77,83,246,52,27,paper,1,true);
        var part=data.detail[body].Split('\n');
        float y=H-386;
        Plate(17,y,366,227,sage,21);
        T(part[0].Replace("   /   "," · "),33,y+9,334,26,14,sand,1);
        T(part[1],33,y+35,334,42,15,paper);
        Fill(33,y+81,334,1,border);
        for(int i=0;i<6;i++){
            float x=33+i%3*114,top=y+87+Mathf.Floor(i/3)*48;
            T(i==5&&body==9?"Volta à Terra":i==5&&body==0?"Camada":facts[i],x,top,109,19,12,muted);
            T(i==5&&body==0?"Fotosfera":Value(body,i),x,top+18,108,24,14,paper,1);
        }
        Fill(33,y+183,334,1,border);
        T(body==0?"Valores aproximados":facts[6]+"   "+N(data.distance[body])+" milhões de km",33,y+186,260,38,13,muted);
        T("NASA ↗",302,y+186,66,38,13,sand,1,true);
        Hit(290,y+184,90,43,()=>Application.OpenURL("https://science.nasa.gov/solar-system/"));
        B("Comparar",17,H-148,143,()=>Go("Comparar",body),3,48);
        B("Ver em RA",169,H-148,214,()=>Launch(body),2,48);
    }
    void CompareCard(){
        float y=H-408;
        if(!lab){
            B("Tamanho relativo",18,y-52,178,()=>{normalizePair=false;Draw();},normalizePair?3:2,44);
            B("Mesmo tamanho",204,y-52,178,()=>{normalizePair=true;Draw();},normalizePair?2:3,44);
            B("Ver em RA",243,20,139,()=>Launch(body,true),3,44);
        }
        for(int k=0;k<2;k++){
            bool left=k==0;int id=left?body:other;
            B(data.names[id]+"   ›",18+186*k,y,178,()=>OpenGrid(left?0:1),3,44);
        }
        for(int j=0;j<8;j++){
            float top=y+50+j*23;
            T(j<7?facts[j]:"Peso",134,top,132,23,13,j==7?sand:muted,0,true);
            for(int k=0;k<2;k++){
                int i=k==0?body:other;
                string val=j<7?Value(i,j):N(kg*data.gravity[i])+" N";
                T(val,17+232*k,top,134,23,14,j==7?sand:paper,1,true);
            }
        }
        B("−",18,H-165,52,()=>Change(-1),3,44);
        B("Massa   "+kg+" kg",80,H-165,240,()=>{kg=70;body=3;other=5;ResetPose();Draw();},0,44);
        B("+",330,H-165,52,()=>Change(1),3,44);
        T(lab?program.notes[lesson]:DiameterRatio(),15,H-120,370,26,12,muted,0,true);
    }
    string DiameterRatio(){
        int max=data.diameter[body]>data.diameter[other]?body:other;
        int min=max==body?other:body;
        return "Diâmetro de "+data.names[max]+" ≈ "+N((float)data.diameter[max]/data.diameter[min])+" × o de "+data.names[min];
    }
    void Notebook(){
        string[] captions={"Astros","Expedições","Experimentos"};
        int[] totals={10,5,8};
        int[] hits={Enumerable.Range(0,10).Count(i=>Get("v"+i)),Completed(),Enumerable.Range(10,8).Count(i=>Get("v"+i))};
        Plate(18,95,364,105,sage,21);
        for(int i=0;i<3;i++){
            float x=24+118*i;
            T(hits[i]+" / "+totals[i],x,109,116,38,23,paper,1,true);
            T(captions[i],x,148,116,26,13,muted,0,true);
            Plate(x+14,182,88,3,border,1.5f);
            if(hits[i]>0)Plate(x+14,182,88f*hits[i]/totals[i],3,orange,1.5f);
        }
        var entries=History();
        if(logPage*6>=entries.Count)logPage=0;
        T("Atividade recente",22,218,240,44,20,paper,1);
        if(entries.Count>6)B("Mais   ›",290,218,88,()=>{logPage++;Draw();},3,44);
        if(entries.Count==0)T("Abra um astro no atlas para registrá-lo aqui.",23,278,350,57,16,muted);
        int line=0;string previous="";
        foreach(var item in entries.Skip(logPage*6).Take(6)){
            float y=266+line++*42;
            string date=item.date.Length==16?item.date.Substring(8,2)+"/"+item.date.Substring(5,2)+"/"+item.date.Substring(0,4):item.date.Substring(0,5);
            if(previous!=date)T(date,23,y,91,40,12,sand,2);
            previous=date;T(item.date.Substring(item.date.Length-5),116,y,53,40,12,muted,2);
            T(item.title,173,y,205,40,15,paper,1);
            Fill(23,y+40,354,1,border);
            if(item.id>=0)Hit(20,y,360,41,()=>Revisit(item.id));
            else if(!string.IsNullOrEmpty(item.photo))Hit(20,y,360,41,()=>Album(new[]{System.IO.Path.Combine(Application.persistentDataPath,System.IO.Path.GetFileName(item.photo))},0));
        }
        var missing=Enumerable.Range(0,10).Where(i=>!Get("v"+i)).ToArray();
        float bottom=H-218;
        if(missing.Length>0){
            B("A descobrir   ·   "+missing.Length,18,bottom,214,()=>OpenGrid(-2),3,46);
            B("Expedições",240,bottom,142,()=>Go("Expedições"),3,46);
        }else B("Expedições",18,bottom,364,()=>Go("Expedições"),3,46);
        var files=System.IO.Directory.GetFiles(Application.persistentDataPath,"Helion*.png").OrderByDescending(s=>s).ToArray();
        B("Fotos   ·   "+files.Length,18,H-157,files.Length>0?167:364,()=>{if(files.Length>0)Album(files,0);else Message("Toque na câmera durante a exploração.");},1,49);
        for(int k=0;k<Mathf.Min(3,files.Length);k++){
            int index=k;float x=200+k*62;
            var mini=Thumbnail(files[k],k);
            if(mini)Fill(x,H-158,52,52,Color.white,mini).uvRect=new Rect(0,.25f,1,.5f);
            Hit(x,H-158,52,52,()=>Album(files,index));
        }
    }
    readonly string[] lastPhotos=new string[3];
    readonly Texture2D[] thumbs=new Texture2D[3];
    Texture2D Thumbnail(string file,int k){
        if(lastPhotos[k]==file)return thumbs[k];
        string cache=CachePath(file);
        if(System.IO.File.Exists(cache)){
            try{
                if(!thumbs[k])thumbs[k]=new Texture2D(80,160,TextureFormat.RGB24,false);
                if(thumbs[k].LoadImage(System.IO.File.ReadAllBytes(cache))){lastPhotos[k]=file;return thumbs[k];}
            }catch(System.IO.IOException){}
        }
        var src=new Texture2D(2,2,TextureFormat.RGB24,false);
        var old=RenderTexture.active;var rt=RenderTexture.GetTemporary(80,160);
        try{
            if(!src.LoadImage(System.IO.File.ReadAllBytes(file),true))return null;
            Graphics.Blit(src,rt);RenderTexture.active=rt;
            if(!thumbs[k])thumbs[k]=new Texture2D(80,160,TextureFormat.RGB24,false);
            thumbs[k].ReadPixels(new Rect(0,0,80,160),0,0);thumbs[k].Apply();lastPhotos[k]=file;
            try{WriteMini(file,thumbs[k].EncodeToPNG());}catch(System.IO.IOException){}
            return thumbs[k];
        }catch(System.Exception){return null;}
        finally{Destroy(src);RenderTexture.active=old;RenderTexture.ReleaseTemporary(rt);}
    }
    Color[] lunarPixels;
    readonly Color32[] diskPixels=new Color32[96*96];
    Texture2D moonPhase;
    void ReadLunarMap(){
        var prior=RenderTexture.active;var target=RenderTexture.GetTemporary(384,192);
        var tex=new Texture2D(384,192,TextureFormat.RGB24,false);
        try{
            Graphics.Blit(maps[9],target);RenderTexture.active=target;
            tex.ReadPixels(new Rect(0,0,384,192),0,0,false);lunarPixels=tex.GetPixels();
        }finally{RenderTexture.active=prior;RenderTexture.ReleaseTemporary(target);Destroy(tex);}
    }
    void LunarDisk(int n,float x,float y){
        if(!moonPhase)moonPhase=new Texture2D(96,96,TextureFormat.RGBA32,false);
        if(lunarPixels==null)ReadLunarMap();
        float a=n*Mathf.PI/6;
        for(int j=0;j<96;j++)for(int i=0;i<96;i++){
            Vector2 v=new Vector2(i-47.5f,j-47.5f)/47;
            float z=1-v.sqrMagnitude;
            float light=-v.x*Mathf.Sin(a)+Mathf.Sqrt(Mathf.Max(0,z))*Mathf.Cos(a);
            int u=Mathf.RoundToInt(192+Mathf.Atan2(v.x,Mathf.Sqrt(Mathf.Max(0,z)))*61);
            int vRow=Mathf.Clamp(Mathf.RoundToInt(96+Mathf.Asin(Mathf.Clamp(v.y,-1,1))*61),0,191);
            var rock=lunarPixels[vRow*384+u];
            diskPixels[j*96+i]=z<0?Color.clear:Color.Lerp(new Color(.1f,.15f,.24f),new Color(rock.r,rock.g,rock.b,1)*1.55f,Mathf.SmoothStep(0,1,light*12)*(.74f+.26f*light));
        }
        moonPhase.SetPixels32(diskPixels);moonPhase.Apply();Fill(x,y,56,56,Color.white,moonPhase);
        T("Lua vista da Terra",x-41,y+56,136,22,11,sand,1,true);
    }
}}