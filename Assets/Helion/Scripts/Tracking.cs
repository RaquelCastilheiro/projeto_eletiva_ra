using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
namespace Helion {
public sealed class SurfaceWindow {
    Vector3 first,filtered,normal;
    float age;
    int samples;
    public Vector3 Point=>filtered;
    public bool Valid=>samples>=7 && age>=.30f;
    public void Clear(){samples=0;age=0;}
    public void Sample(Vector3 p,float dt,float distance=1,Vector3 up=default){
        float limit=Mathf.Clamp(.018f+.010f*distance,.019f,.042f);
        if(samples==0 || (first-p).sqrMagnitude>limit*limit||Vector3.Angle(normal,up)>2.2f || Mathf.Abs(p.y-first.y)>.012f){
            normal=up;first=filtered=p;samples=1;age=0;return;
        }
        samples++;age+=Mathf.Min(dt,.05f);
        filtered=Vector3.Lerp(filtered,p,1-Mathf.Exp(-dt*13));
    }
    public static Vector3 Follow(Vector3 now,Vector3 target,float dt){
        float error=Vector3.Distance(now,target);
        if(error<.0015f)return now;
        if(error>.16f)return target;
        return Vector3.Lerp(now,target,1-Mathf.Exp(-dt*Mathf.Lerp(9,36,error/.06f)));
    }
}
public partial class Observatory {
    readonly SurfaceWindow window=new();
    ARAnchor candidate;
    ARPlane basePlane;
    Transform sight;
    float acquired,timeout,trackingTime,storedClearance;
    bool moving,holding,tracked,havePose;
    Vector3 localOffset;
    Quaternion orientation;
    Vector2 aim;
    bool CanTouch=>!real || placed && tracked && !candidate;
    bool Usable(ARPlane p)=>p && !p.subsumedBy && p.trackingState==TrackingState.Tracking && p.alignment==PlaneAlignment.HorizontalUp;
    Vector2 AimCenter=>new Vector2(Screen.width*.5f,Screen.height*.5f);
    void Forget(){
        alternate=null;alternateAge=0;window.Clear();ready=holding=previewing=false;
        if(outline)outline.gameObject.SetActive(false);
        if(originRing)originRing.gameObject.SetActive(false);floor=null;aim=AimCenter;
        if(sight)sight.gameObject.SetActive(false);
    }
    void AbortCandidate(){
        if(candidate)Destroy(candidate.gameObject);
        candidate=null;acquired=0;Forget();
    }
    void Relocate(){
        if(locked||!placed)return;
        if(walking){walking=false;ResetPose();}
        storedClearance=clearance;moveOrientation=hub.rotation;searchStart=Time.unscaledTime;
        if(!originRing)originRing=Guide(new Color(.8f,.85f,1,.75f));
        originRing.transform.position=hub.position+Vector3.up*.004f;originRing.transform.localScale=Vector3.one*.06f;
        moving=true;placed=menu=info=immersive=expanded=false;Forget();Draw();
    }
    void CancelMove(){
        AbortCandidate();moving=false;placed=anchor&&anchor.trackingState==TrackingState.Tracking;menu=false;havePose=false;tracked=false;trackingTime=0;
        if(!placed&&anchor){Destroy(anchor.gameObject);anchor=null;}
        if(placed){clearance=storedClearance;hub.SetPositionAndRotation(anchor.transform.TransformPoint(localOffset),Quaternion.Euler(0,(anchor.transform.rotation*orientation).eulerAngles.y,0));UpdateArea();}
        else Message("O ponto anterior perdeu a referência. Escolha outro.");
        Draw();
    }
    void TrackingLost(){
        lost+=Mathf.Min(.1f,Time.unscaledDeltaTime);tracked=false;trackingTime=0;Forget();coast=0;if(marker)marker.color=paper;
        if(count!=0&&button<0){blocked=true;swipe=0;}
        if(candidate)AbortCandidate();CheckLoss();
    }
    void OnApplicationPause(bool pause){
        if(!pause||!hub)return;
        count=0;coast=0;highlight=-1;swipe=0;button=-1;blocked=true;holding=false;PlayerPrefs.Save();
        if(real)TrackingLost();
    }
    void Scan(){
        if(ARSession.state==ARSessionState.Unsupported){Go("Mesa",body);Message("Este aparelho não é compatível com o ARCore.");return;}
        if(photo)return;
        if((immersive||placed&&menu)&&ARSession.state!=ARSessionState.SessionTracking){immersive=menu=false;Draw();}
        if(ARSession.state!=ARSessionState.SessionTracking){
            TrackingLost();
            status.text=ARSession.notTrackingReason switch{
              NotTrackingReason.CameraUnavailable=>"Câmera ocupada. Feche outros apps",
              NotTrackingReason.InsufficientLight=>"Ilumine a superfície",
              NotTrackingReason.ExcessiveMotion=>"Mova o celular mais devagar",
              NotTrackingReason.InsufficientFeatures=>"Procure uma superfície com detalhes",
              _=>placed?lost>3?"Volte à origem ou reposicione":"Volte ao ponto onde posicionou":"Mova o celular devagar"};
            return;
        }
        float dt=Mathf.Min(Time.unscaledDeltaTime,.05f);
        if(placed&&!anchor){
            immersive=false;
            recovery=placed=locked=havePose=false;Forget();Draw();Message("Escolha um novo ponto de apoio.");return;
        }
        if(placed){
            if(anchor.trackingState!=TrackingState.Tracking){
                if(immersive||menu){immersive=menu=false;Draw();}TrackingLost();status.text="Volte ao ponto de origem";return;
            }
            trackingTime+=dt;
            tracked=trackingTime>=.16f;
            status.text=!tracked?"Recuperando posição":locked?"Posição bloqueada":"Ancorado";
            if(!tracked)return;
            Vector3 target=anchor.transform.TransformPoint(localOffset);
            Quaternion q=Quaternion.Euler(0,(anchor.transform.rotation*orientation).eulerAngles.y,0);
            if(havePose&&!ValidateJump(target,dt,q)){CheckLoss();return;}
            if(recovery){recovery=false;Draw();status.text=locked?"Posição bloqueada":"Ancorado";}
            lost=0;
            if(!havePose){hub.SetPositionAndRotation(target,q);havePose=true;}
            else {
                hub.position=SurfaceWindow.Follow(hub.position,target,dt);
                if(Quaternion.Angle(hub.rotation,q)>.15f)hub.rotation=Quaternion.Slerp(hub.rotation,q,1-Mathf.Exp(-13*dt));
            }
            UpdateArea();
            if(tracked&&!immersive&&!menu&&!Outside)Direction();
            return;
        }
        if(candidate){
            if(!Usable(floor)){AbortCandidate();Message("A superfície mudou. Escolha outro ponto.");return;}
            status.text="Confirmando posição…";
            acquired=candidate.trackingState==TrackingState.Tracking?acquired+dt:0;
            if(acquired>=.14f){
                if(!Usable(floor)||!CloseHit(candidate.transform.position,window.Point)||Footprint.Radius(floor,candidate.transform.position)+.002f<Extent*proposal){
                    AbortCandidate();Message("Área alterada. Escolha outro ponto.");return;
                }
                var basis=moving?moveOrientation:Facing();
                var previous=anchor;anchor=candidate;candidate=null;
                if(previous)Destroy(previous.gameObject);
                orientation=Quaternion.Inverse(anchor.transform.rotation)*basis;
                localOffset=Vector3.zero;basePlane=floor;support.Reset();
                placed=tracked=havePose=true;trackingTime=.2f;
                hub.SetPositionAndRotation(anchor.transform.position,basis);
                lost=0;largeCorrection=false;zoom=proposal;shadowFade=0;
                if(!moving&&body>=0){Visit(body);if(compareAR)Visit(other);}
                moving=false;Forget();Draw();
            }else if(Time.unscaledTime>timeout){AbortCandidate();Message("Falha ao fixar. Tente outro ponto.");}
            return;
        }
        if(menu){Forget();return;}
        if(!holding){
            ARPlane next=null;
            if(rays.Raycast(aim,hits,TrackableType.PlaneWithinPolygon))
                for(int i=-1;i<hits.Count;i++){
                    if(i<0&&(!floor||!hits.Exists(MatchFloor)))continue;
                    var hit=i<0?hits.Find(MatchFloor):hits[i];
                    var plane=hit.trackable as ARPlane;
                    if(!Usable(plane)||hit.distance<.23f||hit.distance>4||Mathf.Min(plane.size.x,plane.size.y)<.15f)continue;
                    if(i<0&&hits.Count>0&&hits[0].distance+.08f<hit.distance&&Usable(hits[0].trackable as ARPlane))continue;
                    next=plane;
                    if(!StablePlane(next,dt)){
                        window.Clear();ready=previewing=false;marker.color=paper;
                        if(sight)sight.gameObject.SetActive(false);
                        if(outline)outline.gameObject.SetActive(false);
                        status.text="Conferindo a superfície";return;
                    }
                    if(floor!=next)window.Clear();
                    window.Sample(hit.pose.position,dt,hit.distance,plane.transform.up);
                    break;
                }
            if(!next){window.Clear();alternate=null;}
            floor=next;ready=window.Valid&&Usable(floor);
        }
        marker.color=ready?orange:paper;
        marker.rectTransform.anchoredPosition=new Vector2(UI(aim).x-42,42-UI(aim).y);
        status.text=ready?"Superfície pronta":floor?"Segure por um instante":"Aponte para uma mesa ou piso com detalhes";
        PreviewArea();marker.color=ready?orange:paper;
    }
    bool MatchFloor(ARRaycastHit h)=>h.trackable==floor;
    Quaternion Facing(){
        Vector3 r=Vector3.ProjectOnPlane(lens.transform.right,Vector3.up);
        return r.sqrMagnitude<.001f?Quaternion.identity:Quaternion.LookRotation(Vector3.Cross(r.normalized,Vector3.up));
    }
    float Fit(){
        if(!real||!placed)return 1;
        return Bound(AutoFit(hub.position));
    }
    float walkLimit;
    void UpdateWalkway(bool walk){
        if(!walk)return;
        if(walkLimit>0)zoom=Mathf.Min(zoom,walkLimit);
    }
    void Walk(){
        if(walking){walking=false;saved=false;Select(-1);ResetPose();return;}
        if(!CanTouch||!Usable(basePlane)){Message("Localize o piso antes de caminhar.");return;}
        float span=Runway();
        if(span<1.05f){Message("Pouco espaço. Use a mesa ou procure um piso maior.");return;}
        if(sheet!=5){sheet=5;menu=true;Draw();return;}
        walking=true;saved=false;Select(-1);walkLimit=Mathf.Min(.90f,(span-.12f)/(8*lap+.10f));zoom=Mathf.Min(1,walkLimit);
        Message("Confira o piso e os obstáculos ao redor.");
    }
    void CheckRoute(){
        float span=Runway();
        if(span<1.05f){walking=false;ResetPose();Draw();Message("Área insuficiente. Voltamos à mesa.");return;}
        walkLimit=Mathf.Min(.90f,(span-.12f)/(8*lap+.10f));
    }
    float Runway(){
        var local=basePlane.transform.InverseTransformPoint(hub.position);
        var dir=basePlane.transform.InverseTransformDirection(hub.forward);
        return Corridor(basePlane.boundary,new Vector2(local.x,local.z),new Vector2(dir.x,dir.z).normalized);
    }
    static float Corridor(Unity.Collections.NativeArray<Vector2> edges,Vector2 start,Vector2 direction){
        // Inscribed disks every 6 cm overlap along the route, including concave corners.
        for(int i=0;i<=67;i++){
            float distance=i*.06f;
            if(Footprint.Radius(edges,start+distance*direction)<.28f)return Mathf.Max(0,distance-.06f);
        }
        return 4;
    }
    void Place(){
        holding=false;
        if(candidate||placed||locked||menu)return;
        if(!previewing||Footprint.Radius(floor,window.Point)<Extent*proposal-.001f||!anchors.isActiveAndEnabled||anchors.subsystem==null||!ready||!Usable(floor)||ARSession.state!=ARSessionState.SessionTracking){
            Message("Espere o indicador estabilizar.");return;
        }
        if(!ConfirmRay()){var location=aim;Forget();AimAt(location);Message("A mira se moveu. Confirme o ponto novamente.");return;}
        candidate=anchors.AttachAnchor(floor,new Pose(window.Point,Facing()));
        if(!candidate){Forget();Message("Tente um ponto mais próximo.");return;}
        acquired=0;timeout=Time.unscaledTime+2.5f;
    }
    void Slide(Vector2 previous,Vector2 current){
        if(walking||!real||locked||!CanTouch||!anchor)return;
        if(basePlane&&basePlane.subsumedBy)basePlane=basePlane.subsumedBy;
        if(!Usable(basePlane)){status.text="Localize a superfície para mover";return;}
        var plane=new Plane(Vector3.up,hub.position+Vector3.up*FloorRise);
        Ray a=lens.ScreenPointToRay(previous), b=lens.ScreenPointToRay(current);
        if(!plane.Raycast(a,out float da)||!plane.Raycast(b,out float db)||da>4||db>4)return;
        Vector3 delta=b.GetPoint(db)-a.GetPoint(da);
        Vector3 next=anchor.transform.TransformPoint(localOffset)+Vector3.ClampMagnitude(delta,.07f);
        if((next-anchor.transform.position).sqrMagnitude>1.44f)return;
        if(Footprint.Radius(basePlane,next)<Extent*Vertical(zoom)){status.text="Limite da superfície";return;}
        if(rays.Raycast(lens.WorldToScreenPoint(next),hits,TrackableType.PlaneWithinPolygon))
            foreach(var hit in hits)if(hit.trackable==basePlane){localOffset=anchor.transform.InverseTransformPoint(next);hub.position=next;break;}
    }
}}