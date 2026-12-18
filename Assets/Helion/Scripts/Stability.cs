using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
namespace Helion {
public sealed class SupportFilter {
    public float rise {get;private set;}
    float age,last;
    public void Restart(){age=0;}
    public void Reset(){Restart();rise=0;}
    public void Sample(float radius,float level,float dt,ref float clearance){
        float h=Mathf.Max(0,level);
        // Faster upward correction. Retain the last estimate if the plane disappears.
        if(Mathf.Abs(h-rise)>.001f)rise=Mathf.Lerp(rise,h,1-Mathf.Exp(-dt*(h>rise?22:6)));
        if(Mathf.Abs(radius-clearance)<.005f){age=0;return;}
        if(age==0||Mathf.Abs(radius-last)>.018f){age=0;last=radius;}
        age+=dt;
        if(age>=.38f){clearance=radius;age=0;}
    }
}
public partial class Observatory {
    ARPlane alternate;
    float alternateAge;
    bool recovery;
    bool StablePlane(ARPlane next,float dt){
        if(!next||next==floor||!floor){alternate=null;alternateAge=0;return true;}
        if(next!=alternate){alternate=next;alternateAge=0;}
        alternateAge+=dt;
        return alternateAge>=.22f;
    }
    bool ConfirmRay(){
        if(!rays.Raycast(aim,hits,TrackableType.PlaneWithinPolygon))return false;
        foreach(var h in hits){
            if(!Usable(h.trackable as ARPlane)||h.distance<.23f||h.distance>4)continue;
            return h.trackable==floor&&CloseHit(h.pose.position,window.Point);
        }
        return false;
    }
    static bool CloseHit(Vector3 a,Vector3 b)=>Mathf.Abs(a.y-b.y)<.012f&&(a-b).sqrMagnitude<.0009f;
    void Recover(bool restart){
        recovery=locked=walking=placed=havePose=tracked=largeCorrection=false;
        lost=trackingTime=0;AbortCandidate();
        if(anchor)Destroy(anchor.gameObject);
        anchor=null;basePlane=null;support.Reset();moving=false;
        searchStart=Time.unscaledTime;
        if(restart)session.Reset();
        Draw();
    }
    void CheckLoss(){
        if(placed&&lost>=2&&!recovery){recovery=true;menu=info=immersive=false;Draw();}
    }
    void RecoverButtons(){
        Plate(15,H-170,370,151,veil,24);
        T("Referência perdida",28,H-160,344,43,20,paper,1,true);
        T("Volte à origem ou inicie uma nova busca.",24,H-122,352,31,14,sand,0,true);
        B("Tentar novamente",24,H-82,165,()=>Recover(true),3,48);
        B("Escolher outro ponto",195,H-82,181,()=>Recover(false),2,48);
    }
    void Direction(){
        var point=system?(highlight>=0?pivot[highlight].position:table.position):pivot[body].position;
        var v=lens.WorldToViewportPoint(point);
        if(v.z>0&&v.x>=0&&v.x<=1&&v.y>=0&&v.y<=1)return;
        var d=new Vector2(v.x-.5f,v.y-.5f)*(v.z<0?-1:1);
        status.text=v.z<0?(d.x<0?"← Vire à esquerda":"Vire à direita →"):
            Mathf.Abs(d.x)>Mathf.Abs(d.y)?(d.x<0?"← À esquerda":"À direita →"):d.y>0?"↑ Olhe para cima":"↓ Olhe para baixo";
    }
}
}