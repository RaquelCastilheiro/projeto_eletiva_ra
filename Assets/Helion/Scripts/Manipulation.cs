using UnityEngine;
namespace Helion {
public partial class Observatory{
    Quaternion planeRotation=Quaternion.identity,savedRotation,gestureAxes;
    bool handStop,immersive,expanded,compareAR,normalizePair,fullAtlas,grid;
    float lastTap=-10,pressTime,inertia=.55f;
    Vector2 tapAt;
    bool holdSent;
    int sheet;
    float startTween;
    Vector3 focusFrom,focusUV;
    float focusWidth;
    int focusBody=-1;
    bool focusBack;
    bool Focused=>Free||page=="Início";
    Quaternion TablePose=>real&&!walking&&system?planeRotation*Quaternion.AngleAxis(yaw,Vector3.up):Quaternion.AngleAxis(pitch,Vector3.right)*Quaternion.AngleAxis(yaw,Vector3.up);
    static float RadiusOf(Transform t)=>t.lossyScale.x*.5f;
    public static float Sphere(Ray ray,Vector3 center,float radius){
        Vector3 off=ray.origin-center;
        float b=Vector3.Dot(off,ray.direction),h=b*b-off.sqrMagnitude+radius*radius;
        if(h<0)return float.PositiveInfinity;
        float s=Mathf.Sqrt(h);
        return -b-s>0?-b-s:-b+s>0?-b+s:float.PositiveInfinity;
    }
    int RayPick(Vector2 p){
        var ray=cam.ScreenPointToRay(p);
        ambiguous=-1;
        int pick=-1,fallback=-1,runner=-1;float runnerScore=float.PositiveInfinity;float nearest=float.PositiveInfinity,score=float.PositiveInfinity;
        for(int i=0;i<10;i++){
            var t=pivot[i];var screen=cam.WorldToScreenPoint(t.position);
            if(screen.z<=cam.nearClipPlane||!t.gameObject.activeInHierarchy)continue;
            float r=RadiusOf(t),z=Sphere(ray,t.position,r);
            if((i==6||i==7)&&new Plane(t.up,t.position).Raycast(ray,out float depth)){
                float ring=(ray.GetPoint(depth)-t.position).magnitude/r;
                if(i==6?ring>=1.23f&&ring<=2.18f:Mathf.Abs(ring-1.62f)<.045f)z=Mathf.Min(z,depth);
            }
            if(z<nearest){nearest=z;pick=i;}
            float d=Vector2.Distance(p,screen);
            if(tags[i]&&tags[i].enabled&&LabelHit(i,p))return i;
            if(d<Width*.052f){
                if(d<score){runner=fallback;runnerScore=score;fallback=i;score=d;}
                else if(d<runnerScore){runner=i;runnerScore=d;}
            }
        }
        if(pick<0&&runner>=0&&runnerScore-score<Width*.032f)ambiguous=runner;
        return pick>=0?pick:fallback;
    }
    Vector2 deskOffset,savedOffset,customOffset;
    bool DeskSystem=>page=="Mesa"&&system;
    float ZoomCap=>real?3:page=="Mesa"?(system?24:16):4;
    Vector2 DeskPoint(Vector2 screen){
        var p=studio.ScreenToWorldPoint(new Vector3(screen.x,screen.y,3));
        return new Vector2(p.x,p.y);
    }
    // Keep the nearest body in reach when a pinch lands in the gap between orbits.
    void KeepSubject(float ratio,Vector2 oldOffset){
        if(!DeskSystem||zoom<1.01f||ratio<=1)return;
        float best=float.PositiveInfinity;
        Vector2 closest=default;
        float halfX=studio.orthographicSize*studio.aspect*.89f,halfY=studio.orthographicSize*.64f;
        for(int i=0;i<pivot.Length;i++){
            var point=((Vector2)pivot[i].position-oldOffset)*ratio+deskOffset;
            float r=RadiusOf(pivot[i])*ratio;
            if(Mathf.Abs(point.x)<halfX+r*.45f&&Mathf.Abs(point.y)<halfY+r*.45f)return;
            float d=point.sqrMagnitude;
            if(d<best){best=d;closest=point;}
        }
        deskOffset-=closest-new Vector2(Mathf.Clamp(closest.x,-halfX*.75f,halfX*.75f),Mathf.Clamp(closest.y,-halfY*.75f,halfY*.75f));
    }
    void MoveScene(Vector2 a,Vector2 b){
        if(DeskSystem){following=-1;deskOffset=Vector2.ClampMagnitude(deskOffset+DeskPoint(b)-DeskPoint(a),1.22f*zoom);}
        else Slide(a,b);
    }
    void ZoomOn(Vector2 screen,float factor,float angle){
        if(DeskSystem){
            var at=DeskPoint(screen);var offset=deskOffset;float old=zoom;
            int target=old<=4&&old*factor>4?RayPick(screen):-1;
            Pinch(factor,angle);
            if(zoom<=4)following=-1;
            if(target>=0&&zoom>4){following=target;followAt=at+((Vector2)pivot[target].position-at)*(zoom/old);}
            deskOffset=Vector2.ClampMagnitude(at+(offset-at)*(zoom/old),1.22f*zoom);
            KeepSubject(zoom/old,offset);
            return;
        }
        if(!Free){Pinch(factor,angle);return;}
        var t=pivot[body];var ray=cam.ScreenPointToRay(screen);
        float radius=RadiusOf(t),a=Sphere(ray,t.position,radius),previous=zoom;
        Pinch(factor,angle);
        float b=Sphere(ray,t.position,radius*zoom/Mathf.Max(previous,.001f));
        if(float.IsInfinity(a)||float.IsInfinity(b))return;
        var from=hub.InverseTransformDirection(ray.GetPoint(a)-t.position);
        var to=hub.InverseTransformDirection(ray.GetPoint(b)-t.position);
        globe=Quaternion.FromToRotation(from,to)*globe;
    }
    void Preset(float degrees){
        if(walking)return;
        following=-1;
        if(!system)Select(-1);
        roll=false;coast=0;manual=0;
        var target=real?Quaternion.Inverse(hub.rotation)*lens.transform.rotation*Quaternion.AngleAxis(degrees,Vector3.right):Quaternion.Euler(degrees,0,0);
        deskOffset=Vector2.zero;yaw=0;
        menu=false;sheet=0;Draw();
        StartCoroutine(BlendView(target,degrees));
    }
    System.Collections.IEnumerator BlendView(Quaternion target,float degrees){
        var before=planeRotation;float from=pitch;
        for(float t=0;t<1;t+=Time.unscaledDeltaTime*3.4f){
            if(!system||count>0||!exhibit||!CanTouch)yield break;
            float k=reduced?1:Mathf.SmoothStep(0,1,t);
            planeRotation=Quaternion.Slerp(before,target,k);
            pitch=real?Vector3.Angle(planeRotation*Vector3.up,Vector3.up):Mathf.Lerp(from,degrees,k);
            if(reduced)break;
            yield return null;
        }
        planeRotation=target;pitch=real?Vector3.Angle(target*Vector3.up,Vector3.up):degrees;
    }
    void StartFocus(int id,bool returning){
        if(reduced||Application.isBatchMode||!exhibit||walking||!CanTouch||id<0)return;
        focusBody=id;focusBack=returning;startTween=Time.unscaledTime;
        focusFrom=pivot[id].position;
        focusUV=cam.WorldToViewportPoint(focusFrom);
        focusWidth=pivot[id].lossyScale.x/Mathf.Max(.001f,cam.orthographicSize);
    }
    void AnimateFocus(){
        if(focusBody<0)return;
        float t=(Time.unscaledTime-startTween)/.34f;
        if(t>=1||!exhibit||count>0||reduced){focusBody=-1;return;}
        var node=pivot[focusBody];float k=Mathf.SmoothStep(0,1,t);
        if(real){
            var delta=focusFrom-node.position;
            if(delta.magnitude>.75f){focusBody=-1;return;}
            node.position=Vector3.Lerp(focusFrom,node.position,k);
            float extent=focusBody==6?1.09f:focusBody==7?.815f:.5f;
            float available=node.position.y-hub.position.y-FloorRise-Footprint.AirGap;
            float ratio=sizes[focusBody]/(focusBody==6?.219f:.348f);
            float size=node.localScale.x*Mathf.Lerp(focusBack?Mathf.Min(2,1/ratio):ratio,1,k);
            node.localScale=Vector3.one*Mathf.Clamp(size,0,Mathf.Max(0,available)/(extent*visibleScale));
        }else{
            if(focusUV.x<0||focusUV.x>1||focusUV.y<0||focusUV.y>1){focusBody=-1;return;}
            focusUV.z=cam.WorldToViewportPoint(node.position).z;
            node.position=Vector3.Lerp(cam.ViewportToWorldPoint(focusUV),node.position,k);
            node.localScale=Vector3.one*Mathf.Lerp(Mathf.Min(focusWidth,1.5f)*cam.orthographicSize/visibleScale,node.localScale.x,k);
        }
    }
    public static int Intent(float spread,float twist,float slide,bool canSlide){
        float change=Mathf.Max(Mathf.Abs(spread)/.018f,Mathf.Abs(twist)/5);
        float travel=canSlide?slide/.022f:0;
        if(travel>=1&&travel>change*1.12f)return 2;
        if(change>=1&&change>travel*.86f)return 1;
        return 0;
    }
    void LongPress(){
        if(scrub||count!=1||button>=0||crossed||blocked||menu||info||grid||!exhibit||!CanTouch||holdSent)return;
        if(Time.unscaledTime-pressTime<.56f)return;
        holdSent=blocked=true;immersive=false;menu=true;sheet=0;Draw();
    }
    void HomeCycle(int dir){body=(body+dir+10)%10;ResetPose();Apply();Draw();}
}}