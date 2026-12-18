using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Collections;
namespace Helion{
public partial class Observatory{
 Canvas canvas;RectTransform root;
 Rect safe,preview,rawSafe;float u,H;
 Font title,regular,mono;
 TMPro.TMP_FontAsset header;
 void Heading(string text,float x,float y,float width,float height,int size){
    if(!header)header=TMPro.TMP_FontAsset.CreateFontAsset(title);
    var t=Box("Título",x,y,width,height).gameObject.AddComponent<TMPro.TextMeshProUGUI>();
    t.font=header;t.text=text;t.fontSize=size;t.alignment=TMPro.TextAlignmentOptions.MidlineLeft;
    t.color=paper;t.enableAutoSizing=true;t.fontSizeMax=size;t.fontSizeMin=size*.7f;
    Hit(x,y,width,height,RouteHelp);
 }
 Color paper=new Color32(240,248,255,255),coal=new Color32(3,6,22,255),orange=new Color32(113,234,255,255),sage=new Color32(23,38,84,255),sand=new Color32(160,198,255,255);
 List<(Rect rect,System.Action call)> actions=new();
 Text toast,status,marker,clock;
 Text[] tags=new Text[10];
 bool busy;
 void InitUI(){
 canvas=new GameObject("Galeria",typeof(Canvas)).GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;
 title=Resources.Load<Font>("Fonts/manrope");regular=Resources.Load<Font>("Fonts/inter");mono=Resources.Load<Font>("Fonts/ibmplexmono");}
 Vector2 UI(Vector2 p)=>new Vector2((p.x-safe.xMin)/u,(safe.yMax-p.y)/u);
 RectTransform Box(string id,float x,float y,float w,float h){
 var t=new GameObject(id,typeof(RectTransform)).GetComponent<RectTransform>();t.SetParent(root,false);
 t.anchorMin=t.anchorMax=t.pivot=new Vector2(0,1);t.anchoredPosition=new Vector2(x,-y);t.sizeDelta=new Vector2(w,h);return t;}
 RawImage Fill(float x,float y,float w,float h,Color c,Texture tex=null){
 RawImage r;
 if(pool.Count>0){
    r=pool.Pop();var t=r.rectTransform;t.SetParent(root,false);t.localRotation=Quaternion.identity;
    t.anchoredPosition=new Vector2(x,-y);t.sizeDelta=new Vector2(w,h);
    r.enabled=true;r.uvRect=new Rect(0,0,1,1);r.gameObject.SetActive(true);
 }else r=Box("Campo",x,y,w,h).gameObject.AddComponent<PanelInk>();((PanelInk)r).radius=0;r.SetVerticesDirty();r.texture=tex;r.color=c;return r;}
 Text T(string s,float x,float y,float w,float h,int px=15,Color? c=null,int font=0,bool center=false){
 int scale=3;if(largeText&&px<21)px+=2;px*=scale;var t=Borrow(textPool,"Texto",x,y,w*scale,h*scale);t.rectTransform.localScale=Vector3.one/scale;t.font=font==1?title:font==2?mono:regular;t.fontSize=px;
 t.alignment=center?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft;t.color=c??paper;t.text=s;t.resizeTextForBestFit=true;t.resizeTextMinSize=27;t.resizeTextMaxSize=px;return t;}
 void Hit(float x,float y,float w,float h,System.Action a)=>actions.Add((new Rect(x,y,w,h),a));
 void B(string s,float x,float y,float w,System.Action a,int style=0,float h=46){
 var bg=style==1?paper:style==2?orange:style==3?sage:coal;
 Plate(x,y,w,h,bg,style==2?h/2:11);
 if(s=="‹"||s=="›"||s=="−"||s=="+")Icon(s=="‹"?"left":s=="›"?"right":s=="+"?"plus":"minus",x+w/2,y+h/2,20,paper);
 else T(s,x+5,y,w-10,h,style==1||style==2?17:15,style==1||style==2?coal:paper,1,true);Hit(x,y,w,h,a);}
 IEnumerator Splash(){
 busy=true;var bg=Fill(-100,-100,600,H+200,coal);var logo=Fill(134,H/2-100,132,132,Color.white,Resources.Load<Texture>("light"));
 var word=T("H E L I O N    /    A R",0,H/2+48,400,40,18,paper,1,true);
 for(float f=0;f<1;f+=Time.unscaledDeltaTime){logo.transform.localRotation=Quaternion.Euler(0,0,-64*Mathf.Pow(1-f,3));yield return null;}
 busy=false;Draw();}
 void Back(){
 if(photo){CloseAlbum();return;}
 if(grid||immersive||confirm||fullAtlas){if(grid)grid=false;else immersive=fullAtlas=confirm=false;Draw();return;}
 if(menu&&sheet!=0){sheet=0;Draw();return;}
 if(compareAR&&!menu&&!info&&!moving){Go("Comparar",body);return;}
 if(page=="Comparar"){Go("Atlas",comparisonOrigin);return;}
 if(page=="Créditos"){Go("Ajustes");return;}
 if(moving&&!menu){CancelMove();return;}
 if(menu||info){menu=info=false;sheet=0;Draw();return;}
 if(exhibit&&!system&&(!real||placed)){Select(-1);return;}
 Go("Início",6);}
 void Cycle(int dir){Select((body+dir+12)%11-1);}
 readonly Stack<RawImage> pool=new();
 readonly Stack<Text> textPool=new();
 readonly Stack<Glyph> glyphPool=new();
 readonly Stack<Shade> shadePool=new();
 G Borrow<G>(Stack<G> cache,string label,float x,float y,float w,float h) where G:Graphic{
    if(cache.Count==0)return Box(label,x,y,w,h).gameObject.AddComponent<G>();
    G item=cache.Pop();var t=item.rectTransform;
    t.SetParent(root,false);t.anchoredPosition=new Vector2(x,-y);t.sizeDelta=new Vector2(w,h);
    item.enabled=true;item.gameObject.SetActive(true);return item;
 }
 void ShadowFor(Text t){
    if(!t.TryGetComponent<Shadow>(out var s))s=t.gameObject.AddComponent<Shadow>();
    s.enabled=true;s.effectColor=new Color(0,.01f,.06f,.88f);s.effectDistance=new Vector2(1.55f,-1.55f);
 }
 string lastPage;
 bool lastPanel;
 IEnumerator Transition(RectTransform panel,bool sheet){
    Vector2 target=panel.anchoredPosition;
    var fade=panel.gameObject.AddComponent<CanvasGroup>();
    for(float time=0;time<.18f&&panel&&panel==root;time+=Time.unscaledDeltaTime){
        float f=Mathf.Pow(1-time/.18f,3);
        fade.alpha=1-.68f*f;
        panel.anchoredPosition=target-Vector2.up*f*(sheet?14:6)*u;
        yield return null;
    }
    if(panel){panel.anchoredPosition=target;fade.alpha=1;}
 }
 void Draw(){
 if(root){
    for(int j=root.childCount-1;j>=0;j--){
        var child=root.GetChild(j);
        if(child.TryGetComponent<RawImage>(out var image)){image.texture=null;pool.Push(image);}
        else if(child.TryGetComponent<Text>(out var tx)){
            if(tx.TryGetComponent<Shadow>(out var shade))shade.enabled=false;
            textPool.Push(tx);
        }
        else if(child.TryGetComponent<Glyph>(out var glyph))glyphPool.Push(glyph);
        else if(child.TryGetComponent<Shade>(out var fade))shadePool.Push(fade);
        else continue;
        child.gameObject.SetActive(false);child.SetParent(canvas.transform,false);
    }
 }
 
 if(root){root.gameObject.SetActive(false);Destroy(root.gameObject);}
 rawSafe=Screen.safeArea;safe=preview.width>0?preview:Screen.safeArea;u=Mathf.Min(safe.width/400,safe.height/750);H=safe.height/u;safe.x+=(safe.width-u*400)/2;
 root=new GameObject(page,typeof(RectTransform)).GetComponent<RectTransform>();root.SetParent(canvas.transform,false);
 root.anchorMin=root.anchorMax=root.pivot=new Vector2(0,1);root.anchoredPosition=new Vector2(safe.x,safe.yMax-(preview.width>0?preview.height:Screen.height));root.localScale=Vector3.one*u;
 if(root&&count>0)blocked=true;zoomMeter=null;lastMeter=-1;placePanel=null;spot=null;actions.Clear();System.Array.Clear(tags,0,10);clock=null;status=marker=null;
 studio.backgroundColor=coal;
 cursor=null;gestureHint=null;
 if(page=="Início")Home();
 else if(exhibit)Explorer();
 else{
    Key("left",41,42,Back);Heading(page,79,15,270,52,25);
    if(lab)T((lesson+1).ToString("00")+" / 08",290,22,88,40,14,orange,2,true);
    Panels();
 }
 if(!exhibit&&!fullAtlas)Nav();
 if(grid)GridView();
 toast=T("",16,89,368,48,15,paper,1,true);var bg=Plate(16,89,368,48,sage);bg.transform.SetAsLastSibling();toast.transform.SetAsLastSibling();toastBg=bg;pressGlow=Plate(0,0,1,1,Color.clear,16);Refresh();
 if(!reduced&&preview.width==0&&!Application.isBatchMode&&(lastPage!=page||lastPanel!=(menu||info)))StartCoroutine(Transition(root,menu||info));
 lastPage=page;lastPanel=menu||info;
 }
 RawImage toastBg,cursor,pressGlow;
 void Refresh(){
 toastBg.enabled=toast.enabled=Time.time<until;toast.text=notice;
 if(clock&&cursor)cursor.rectTransform.anchoredPosition=new Vector2(135+146*Mathf.Repeat(days/365.26f,1),45-H);
 if(clock&&(clock.text.Length==0||clockDay!=Mathf.FloorToInt(days))){
    clockDay=Mathf.FloorToInt(days);
    clock.text="Ano "+(1+Mathf.FloorToInt(days/365.26f))+" · "+(1+Mathf.Min(364,Mathf.FloorToInt(Mathf.Repeat(days,365.26f))))+" d";
 }
 if(photo)return;
 if(pressGlow){
    pressGlow.enabled=button>=0&&button<actions.Count&&!crossed&&!blocked&&count==1&&!reduced;
    if(pressGlow.enabled){
        Rect r=actions[button].rect;
        pressGlow.rectTransform.anchoredPosition=new Vector2(r.x,-r.y);
        pressGlow.rectTransform.sizeDelta=r.size;
        pressGlow.color=new Color(.38f,.84f,1,.085f+.04f*Mathf.Sin((Time.unscaledTime-pressTime)*14));
    }
 }
 if(zoomMeter&&page=="Mesa"&&!immersive){
    zoomMeter.enabled=zoom>1.025f&&!menu&&!info;
    if(zoomMeter.enabled&&Mathf.Abs(lastMeter-zoom)>.006f){lastMeter=zoom;zoomMeter.text=N(Mathf.Round(zoom*10)/10)+"×";}
 }
 if(placePanel)placePanel.color=ready&&!candidate?orange:muted;
 TrackSpot();if(!exhibit||!system||!names||menu||info||real&&(!placed||!tracked)){if(real&&!tracked)for(int j=0;j<10;j++)if(tags[j])tags[j].enabled=tagLines[j].enabled=tagFields[j].enabled=false;return;}
 for(int i=0;i<10;i++){
    Vector3 p=cam.WorldToScreenPoint(pivot[i].position);
    centers[i]=UI(p);
    radiiUI[i]=p.z<=0?-1:Mathf.Abs(cam.WorldToScreenPoint(pivot[i].position+cam.transform.up*pivot[i].lossyScale.x*.5f).y-p.y)/u;
 }
 int primary=highlight>=0?highlight:following;
 for(int pass=0;pass<10;pass++){
    int i=primary<0?pass:pass==0?primary:pass<=primary?pass-1:pass;
    var t=tags[i];if(!t)continue;
    bool was=t.enabled,shown=false;
    if(radiiUI[i]<0||centers[i].x<0||centers[i].x>400||centers[i].y<0||centers[i].y>H){t.enabled=tagLines[i].enabled=false;if(real)tagFields[i].enabled=false;continue;}
    for(int step=0;step<6;step++){
        if(step>0&&was&&Time.unscaledTime<sideUntil[i]&&primary!=i)break;
        int side=(tagSide[i]+step)%4;
        Vector2 pt=centers[i]+(step>=4?Vector2.right*(step==4?48:-48):Vector2.zero)+(side<2?(side==0?Vector2.up:Vector2.down)*(radiiUI[i]+16):(side==2?Vector2.left:Vector2.right)*(radiiUI[i]+36));
        bool show=pt.x>38&&pt.x<362&&pt.y>85&&pt.y<H-(expanded?191:145);
        for(int k=0;k<10&&show;k++)if(k!=i&&radiiUI[k]>=0){
            var diff=pt-centers[k];if(Mathf.Abs(diff.x)<radiiUI[k]+26&&Mathf.Abs(diff.y)<radiiUI[k]+10)show=false;
        }
        for(int j=0;j<10&&show;j++)if((j==primary||i!=primary&&j<i)&&j!=i&&tags[j]&&tags[j].enabled){var a=tags[j].rectTransform.anchoredPosition;show=Mathf.Abs(a.x+35-pt.x)>61||Mathf.Abs(10-a.y-pt.y)>19;}
        if(!show)continue;
        var at=new Vector2(pt.x-35,10-pt.y);
        shown=true;if(!was||Vector2.Distance(at,t.rectTransform.anchoredPosition)>.7f)t.rectTransform.anchoredPosition=at;
        if(tagSide[i]!=side)sideUntil[i]=Time.unscaledTime+.24f;
        tagSide[i]=side;
        if(real&&exposure>1.015f)tagFields[i].rectTransform.anchoredPosition=at;
        if(step>=4)Leader(i,pt);else tagLines[i].enabled=false;
        break;
    }
    t.enabled=shown;if(!shown)tagLines[i].enabled=false;
    if(real)tagFields[i].enabled=shown&&exposure>1.015f;
 }}
 readonly RawImage[] tagLines=new RawImage[10],tagFields=new RawImage[10];
 readonly float[] sideUntil=new float[10];
 void Leader(int i,Vector2 pt){
    Vector2 dir=(pt-centers[i]).normalized;
    var a=centers[i]+dir*(radiiUI[i]+2);var line=tagLines[i];
    float length=(pt-a).magnitude-21;
    if(length<10){line.enabled=false;return;}
    line.enabled=true;line.rectTransform.anchoredPosition=new Vector2(a.x,-a.y);
    line.rectTransform.sizeDelta=new Vector2(length,.75f);
    line.rectTransform.localRotation=Quaternion.Euler(0,0,-Mathf.Atan2(dir.y,dir.x)*Mathf.Rad2Deg);
 }
 readonly int[] tagSide=new int[10];
 readonly Vector2[] centers=new Vector2[10];
 readonly float[] radiiUI=new float[10];
 int clockDay;
 Quaternion custom;float customZoom;Vector2 customAngles;bool hasView,customReal;
}}