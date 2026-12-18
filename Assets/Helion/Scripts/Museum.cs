using UnityEngine;
using System.Collections;
using System.IO;
using System.Linq;
namespace Helion{
public partial class Observatory{
 void Visit(int i){int prior=Completed();
 #if UNITY_ANDROID
 if(haptic&&Application.isMobilePlatform)Handheld.Vibrate();
 #endif
 SaveBool("v"+i,true);Log(data.names[i]);if(Completed()>prior)Message("Expedição concluída");}
 int Progress(int i)=>program.missions[i].visits.Count(n=>Get("v"+n));
 int Completed()=>Enumerable.Range(0,5).Count(i=>Progress(i)==program.missions[i].visits.Length);
 int logPage;
 bool confirm;
 void Panels(){
 
 if(page=="Atlas")AtlasCard();
 else if(duo||lab){
 if(lab)LabTitle();
 if(duo)CompareCard();
 else LabControls();
 }else if(page=="Expedições"){
 for(int j=0;j<5;j++){
 int i=j;float top=92+i*109;
 int done=Progress(i);var next=program.missions[i].visits.FirstOrDefault(n=>!Get("v"+n));
 if(done==program.missions[i].visits.Length)next=program.missions[i].visits[0];
 bool completed=done==program.missions[i].visits.Length;
 Plate(18,top,364,99,sage,17);
 Thumb(next<10?next:next==11||next==12||next==13?9:3,30,top+16,58);
 T(program.missions[i].title,102,top+6,217,36,17,paper,1);T(done+" / "+program.missions[i].visits.Length,317,top+6,62,36,14,sand,2);
 string stage=next<10?data.names[next]:program.topics[next-10];
 T(completed?"Concluída   ·   Rever":(next<10?"Observar ":"Abrir ")+stage,102,top+39,260,38,14,completed?sand:paper);
 Plate(33,top+87,334,3,border,1.5f);if(done>0)Plate(33,top+87,334f*done/program.missions[i].visits.Length,3,orange,1.5f);
  Hit(18,top,364,99,()=>{if(completed)OpenGrid(10+i);else Revisit(next);});}}
 else if(page=="Diário")Notebook();
 else if(page=="Ajustes"){
 int j=0;Plate(16,87,368,586,sage,20);
 void Option(string s,System.Action a){
 var parts=s.Split('/');RowItem(parts[0].Trim(),parts.Length==1?"":parts[1].Trim(),97+j*51,()=>{a();Draw();},j==9);j++;}
 string On(bool b)=>b?"Sim":"Não";
 for(int p=0;p<3;p++){int k=p;B(new[]{"Econômica","Equilibrada","Alta"}[p],23+p*119,97,115,()=>{PlayerPrefs.SetInt("perfil",quality=k);Apply();Draw();},p==quality?2:0,44);}
 Mixer(0,"Som ambiente",ambience);Mixer(1,"Efeitos",volume);j=3;
  Option("Vibração    /    "+On(haptic),()=>SaveBool("vibrar",haptic=!haptic));
 Option("Reduzir movimento    /    "+On(reduced),()=>{playOverride=false;SaveBool("reduzir",reduced=!reduced); });
 Option("Velocidade    /    "+rates[speed]+"×",()=>PlayerPrefs.SetInt("tempo",speed=(speed+1)%rates.Length));
 Option("Nomes    /    "+On(names),()=>SaveBool("nomes",names=!names));
 Option("Órbitas    /    "+On(lines),()=>SaveBool("linhas",lines=!lines));
 Option("Texto maior    /    "+On(largeText),()=>SaveBool("largeText",largeText=!largeText));
 Option("Créditos e licenças",()=>page="Créditos");
 Option("Reiniciar progresso",()=>confirm=true);
 T("Qualidade em uso   ·   "+Effective,22,675,356,38,13,muted,1,true);
 if(confirm){actions.Clear();Plate(15,230,370,194,coal,24);T("Apagar visitas e expedições? Suas fotos serão mantidas.",32,239,336,92,18,paper,1);
 B("Cancelar",32,345,160,()=>{confirm=false;Draw();},3);B("Apagar",201,345,164,()=>{for(int i=0;i<18;i++)PlayerPrefs.DeleteKey("v"+i);PlayerPrefs.DeleteKey("log");PlayerPrefs.DeleteKey(JournalKey);journal=null;PlayerPrefs.Save();confirm=false;Draw();},2);}}
  else T("Mapas de Solar System Scope / INOVE\nCC BY 4.0   •   solarsystemscope.com/textures\nConversão e compressão para Android.\ncreativecommons.org/licenses/by/4.0/\n\nModelos e ambiente do acervo original.\nCliques de Kenney   /   CC0\nManrope, Inter e IBM Plex Mono   /   OFL\n\nDados arredondados da NASA. Distâncias, tamanhos e velocidades são ilustrativos. Você pode parar o giro da mesa sem pausar as órbitas. A temperatura varia com altitude, região e horário.",26,98,348,469,16);}
 void Lesson(int dir){labZoom=false;lesson=(lesson+dir+8)%8;step=0;body=lesson>=5?3:-1;other=5;ResetPose();pitch=lesson<5?40:0;if(lesson==3)step=11;animatedStep=step;if(lesson==2)yaw=55;if(lesson==3)yaw=45;Draw();}
 void LabTitle(){
    Key("left",40,105,()=>Lesson(-1));
    Key("right",360,105,()=>Lesson(1));
    T(program.topics[lesson],70,80,260,50,21,paper,1,true);
 }
 string Reading(){
    if(lesson==0)return step==3||step==9?"Luz igual nos dois hemisférios":step<3||step>9?"Hemisfério Norte":"Hemisfério Sul";
    if(lesson==1)return step==0?"Lua cheia":step==3?"Quarto minguante":step==6?"Lua nova":step==9?"Quarto crescente":step<6?"Lua minguante":"Lua crescente";
    if(lesson==2||lesson==3)return step==(lesson==2?6:0)?lesson==2?"Sombra na Terra":"Lua na sombra":"Fora do alinhamento";
    if(lesson==7)return "Eixo a "+(step*15)+"°";
    return "Dia "+Mathf.RoundToInt(step*365.26f/12);
 }
 void LabControls(){
    bool eclipse=lesson==2||lesson==3;
    int target=lesson==2?6:0;
    float y=H-352;
    string caption=lesson==0?step==3||step==9?"EQUINÓCIO":"MAIS LUZ DIRETA":lesson==1?Mathf.RoundToInt((1+Mathf.Cos(step*Mathf.PI/6))*50)+"% DA FACE VISÍVEL ILUMINADA":eclipse?"POSIÇÃO DA LUA":lesson==7?"INCLINAÇÃO SIMULADA":"ÓRBITA DA TERRA";
    Fill(24,y,352,1,border);
    T(caption,25,y+14,lesson==1?254:350,22,12,orange,2);
    T(Reading(),24,y+34,lesson==1?245:352,43,24,paper,1);
    if(lesson==1)LunarDisk(step,302,y+3);
    T(program.notes[lesson],25,y+80,350,61,16,paper);
    int n=lesson==7?24:12;
    for(int i=0;i<n;i++){
        float x=25+i*350f/n;
        Plate(x,y+151,350f/n-3,i==step?5:3,i==step?orange:border,1);
        int mark=i;Hit(x,y+135,350f/n,40,()=>Change(mark-step));
    }
    float b=H-172;
    Key("left",43,b+26,()=>Change(-1));
    Key("right",357,b+26,()=>Change(1));
    string label=eclipse?(step==target?"Sair do eclipse":"Ver eclipse"):lesson==1?"Próxima fase":lesson==7?"Inclinar 15°":"Avançar um mês";
    if(eclipse&&step==target)B(labZoom?"Ver órbitas":"Ampliar sombra",78,b,244,()=>{labZoom=!labZoom;zoom=labZoom?(lesson==2?4:6):1;Draw();},2,52);
    else B(label,78,b,244,()=>Change(eclipse?target-step:1),2,52);
 }
  void Change(int dir){if(labZoom){zoom=1;labZoom=false;}if(duo)kg=Mathf.Clamp(kg+dir*5,5,300);else{int n=lesson==7?24:12;step=(step+n+dir)%n;}
 if(lab && (lesson!=2||step==6)&&(lesson!=3||step==0)){int old=Completed();SaveBool("v"+(10+lesson),true);Log(data.labs[lesson]);if(Completed()>old)Message("Expedição concluída");}Draw();}
 static void StorePicture(Texture2D source,string file){
    byte[] bytes=source.EncodeToPNG();
    if(bytes==null||bytes.Length==0)throw new IOException();
    File.WriteAllBytes(file,bytes);
 }
 static string CachePath(string f)=>Path.Combine(Path.GetDirectoryName(f),"mini",Path.GetFileName(f));
 static void WriteMini(string f,byte[] bytes){
    Directory.CreateDirectory(Path.GetDirectoryName(CachePath(f)));
    File.WriteAllBytes(CachePath(f),bytes);
 }
 static void SaveCapture(string f,byte[] rgb,int w,int h){
    var format=UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8_UNorm;
    var encoded=ImageConversion.EncodeArrayToPNG(rgb,format,(uint)w,(uint)h);
    if(encoded==null||encoded.Length==0)throw new IOException();
    File.WriteAllBytes(f+".tmp",encoded);File.Move(f+".tmp",f);
    byte[] mini=new byte[80*160*3];
    for(int y=0;y<160;y++)for(int x=0;x<80;x++){
        int src=(y*h/160*w+x*w/80)*3,dst=(y*80+x)*3;
        mini[dst]=rgb[src];mini[dst+1]=rgb[src+1];mini[dst+2]=rgb[src+2];
    }
    try{WriteMini(f,ImageConversion.EncodeArrayToPNG(mini,format,80,160));}catch(IOException){}
 }
 bool saving;
 IEnumerator Photo(){
    if(saving){Message("Salvando a foto anterior…");yield break;}
    busy=true;canvas.enabled=false;yield return new WaitForEndOfFrame();canvas.enabled=true;busy=false;
    var origin=root;int w=Screen.width,h=Screen.height;
    Texture2D tex=null;System.Threading.Tasks.Task task=null;
    string f=Path.Combine(Application.persistentDataPath,"Helion"+System.DateTime.Now.ToString("yyyyMMddHHmmssfff")+".png");
    try{
        tex=new Texture2D(w,h,TextureFormat.RGB24,false);
        tex.ReadPixels(new Rect(0,0,w,h),0,0,false);tex.Apply(false,false);
        var rgb=tex.GetRawTextureData();tex.Apply(false,true);
        task=System.Threading.Tasks.Task.Run(()=>SaveCapture(f,rgb,w,h));
    }catch(System.Exception){if(tex)Destroy(tex);Message("Falha na captura.");}
    if(task==null)yield break;
    saving=true;while(!task.IsCompleted)yield return null;saving=false;
    if(task.IsFaulted||task.IsCanceled){_=task.Exception;Destroy(tex);Message("Não foi possível salvar a fotografia.");yield break;}
    Log("Fotografia",Path.GetFileName(f));
    if(origin&&root==origin&&!menu&&!photo)Album(new[]{f},0,tex);
    else {Destroy(tex);Message("Foto salva no Diário.");}
 }
 Texture2D photo;
 void CloseAlbum(){if(photo)Destroy(photo);photo=null;menu=false;Draw();}
 void Album(string[] files,int index,Texture2D captured=null){
 if(photo)Destroy(photo);photo=captured?captured:new Texture2D(2,2,TextureFormat.RGB24,false);
 try{
 if(!captured&&!photo.LoadImage(File.ReadAllBytes(files[index]),true))throw new IOException();}
 catch(System.Exception){CloseAlbum();Message("Falha ao carregar a foto.");return;}
 if(menu)Draw();
 menu=true;actions.Clear();Fill(0,0,400,H,coal);float w=Mathf.Min(380,(H-170)*photo.width/photo.height);Fill((400-w)/2,15,w,w*photo.height/photo.width,Color.white,photo);
 if(files.Length>1){
 B("‹",15,H-144,52,()=>Album(files,(index+files.Length-1)%files.Length),3);
 T((index+1)+" / "+files.Length,137,H-144,126,46,15,paper,2,true);}
 B("Voltar",12,H-84,110,CloseAlbum,3);
 B("Enviar",130,H-84,138,()=>Share(files[index]),1);
 B("Próxima",276,H-84,112,()=>Album(files,(index+1)%files.Length),3);}
 void Share(string file){
 #if UNITY_ANDROID && !UNITY_EDITOR
 using var unity=new AndroidJavaClass("com.unity3d.player.UnityPlayer");
 using var activity=unity.GetStatic<AndroidJavaObject>("currentActivity");
 using var api=new AndroidJavaClass("com.helionar.Share");
 api.CallStatic("send",activity,file);
 #else
 Message(file);
 #endif
 }
}}