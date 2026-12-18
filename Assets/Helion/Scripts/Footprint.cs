using UnityEngine;
using UnityEngine.XR.ARFoundation;
using Unity.Collections;
namespace Helion {
public static class Footprint {
    // Clearance of an inscribed disk, including concave plane boundaries.
    public static float Radius(NativeArray<Vector2> edges,Vector2 pt){
        if(!edges.IsCreated || edges.Length<3)return 0;
        float d=float.MaxValue;bool inside=false;
        for(int i=0;i<edges.Length;i++){
            Vector2 a=edges[i],b=edges[(i+1)%edges.Length],ab=b-a;
            if((a.y>pt.y)!=(b.y>pt.y)&&pt.x<a.x+(pt.y-a.y)*ab.x/ab.y)inside=!inside;
            var closest=a+Mathf.Clamp01(Vector2.Dot(pt-a,ab)/Mathf.Max(1e-10f,ab.sqrMagnitude))*ab;
            d=Mathf.Min(d,(pt-closest).sqrMagnitude);
        }
        return inside?Mathf.Max(0,Mathf.Sqrt(d)-.012f):0;
    }
    public static float Radius(ARPlane plane,Vector3 point){
        if(!plane)return 0;
        var p=plane.transform.InverseTransformPoint(point);
        return Radius(plane.boundary,new Vector2(p.x,p.z));
    }
    public static float Visibility(float lost)=>1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.24f,.77f,lost));
    public const float AirGap=.08f;
    public static float Hover(float distance)=>Mathf.Clamp(.285f*distance,.19f,.42f);
    public static float Limit(float height,float tilt){
        float slope=Mathf.Abs(Mathf.Sin(tilt*Mathf.Deg2Rad));
        // Bound the outer orbits separately from the inner rings and inclined comet.
        float envelope=Mathf.Max(.10f+.84f*slope,1.19f*slope+.051f);
        return (height-AirGap)/(.36f*envelope);
    }
}
public partial class Observatory{
    float lost,clearance,proposal,searchStart,stabilize,shadowFade=1;
    float height=.22f;
    bool elevated;
    float Lift=>elevated?.10f:0;
    readonly SupportFilter support=new();
    float FloorRise=>real&&placed?support.rise:0;
    float Vertical(float value){
        if(!real)return value;
        if(walking&&system)return Mathf.Min(value,.9f);
        float ceiling=system?Footprint.Limit(height+Lift,pitch):(height+Lift-Footprint.AirGap)/Extent;
        return Mathf.Min(value,Mathf.Max(.01f,ceiling));
    }
    bool Outside=>real&&placed&&!walking&&Extent*Vertical(zoom)>clearance+.005f;
    bool previewing,largeCorrection;
    Vector3 pending;
    Quaternion moveOrientation;
    LineRenderer originRing,outline;
    float Extent=>system?.445f:compareAR?.45f:body==6?.24f:body==7?.285f:.174f;
    float Bound(float value){
        if(!real)return value;
        if(walking&&system)return Mathf.Min(value,.90f);
        return Vertical(Mathf.Min(value,Mathf.Max(.01f,clearance/Extent)));
    }
    void AimAt(Vector2 pos){
        if(candidate)return;
        ready=holding=previewing=false;window.Clear();aim=pos;
        searchStart=Time.unscaledTime;
    }
    LineRenderer Guide(Color color){
        var mat=Ink(color);mat.SetFloat("_Guide",1);var line=Line(null,96,.0024f,mat);line.loop=true;
        for(int i=0;i<96;i++)line.SetPosition(i,Ephemeris.Orbit(i/96f,1,0));
        return line;
    }
    void PreviewArea(){
        if(!outline)outline=Guide(new Color(.6f,.89f,1,.6f));
        outline.gameObject.SetActive(floor!=null);
        if(floor){
            var edge=floor.boundary;
            outline.positionCount=edge.Length;
            for(int i=0;i<edge.Length;i++)outline.SetPosition(i,floor.transform.TransformPoint(new Vector3(edge[i].x,.002f,edge[i].y)));
        }
        if(!sight)sight=Guide(new Color(.24f,.67f,1,.9f)).transform;
        if(originRing){
            originRing.gameObject.SetActive(moving&&anchor&&anchor.trackingState==UnityEngine.XR.ARSubsystems.TrackingState.Tracking);
            if(moving&&anchor)originRing.transform.position=anchor.transform.TransformPoint(localOffset)+Vector3.up*(support.rise+.004f);
        }
        sight.gameObject.SetActive(floor!=null);
        previewing=false;
        if(!floor){
            if(Time.unscaledTime-searchStart>9)status.text="Busque mais luz ou use a Mesa 3D";
            return;
        }
        clearance=Footprint.Radius(floor,window.Point);
        float zone=clearance/Extent;
        if(!moving)height=Footprint.Hover(Vector3.Distance(lens.transform.position,window.Point));
        float desired=moving?zoom:AutoFit(window.Point);
        proposal=Bound(desired);
        ready&=zone>=.24f;
        sight.position=window.Point+Vector3.up*.003f;
        sight.localScale=Vector3.one*Mathf.Max(.045f,Extent*proposal);
        sight.GetComponent<LineRenderer>().sharedMaterial.color=ready?new Color(.4f,.98f,.77f,.95f):orange;
        if(zone<.24f){status.text="Afaste a mira da borda";return;}
        
        if(ready&&proposal<desired*.95f)status.text="Prévia ajustada ao espaço";
        previewing=!menu;
        hub.SetPositionAndRotation(window.Point,moving?moveOrientation:Facing());
    }
    float AutoFit(Vector3 pos){
        var center=pos+Vector3.up*(height+Lift);
        float width=2*Mathf.Max(.22f,Vector3.Dot(center-lens.transform.position,lens.transform.forward))*Mathf.Tan(lens.fieldOfView*Mathf.Deg2Rad/2)*lens.aspect;
        return Mathf.Clamp(width*(system?.89f:.72f)/(Extent*2),.24f,system?1.6f:1.8f);
    }
    Quaternion pendingAngle;
    bool ValidateJump(Vector3 target,float dt,Quaternion? rotation=null){
        var rot=rotation??hub.rotation;
        if(!largeCorrection&&Vector3.Distance(hub.position,target)<.16f&&Quaternion.Angle(hub.rotation,rot)<12)return true;
        if(!largeCorrection||Vector3.Distance(target,pending)>.025f||Quaternion.Angle(pendingAngle,rot)>3){pendingAngle=rot;largeCorrection=true;pending=target;stabilize=0;}
        stabilize+=dt;
        if(stabilize<.28f){tracked=false;lost+=dt;status.text=Quaternion.Angle(hub.rotation,rot)>=12?"Conferindo a orientação":"Conferindo a posição";return false;}
        largeCorrection=false;havePose=false;shadowFade=0;return true;
    }
    void UpdateArea(){
        if(basePlane&&basePlane.subsumedBy){basePlane=basePlane.subsumedBy;support.Restart();}
        if(!Usable(basePlane)){
            if(walking&&system){walking=false;ResetPose();Draw();Message("Piso fora de vista. Caminhada interrompida.");}
            return;
        }
        var normal=basePlane.transform.up;
        float rise=Vector3.Dot(normal,basePlane.transform.position-hub.position)/Mathf.Max(.9f,normal.y);
        float r=Footprint.Radius(basePlane,hub.position);
        support.Sample(r,rise,Mathf.Min(.05f,Time.unscaledDeltaTime),ref clearance);
        if(walking&&system){
            if(Time.frameCount%16==0)CheckRoute();
            return;
        }
        if(Outside)status.text="Borda próxima · ajuste nas opções";
    }
}}