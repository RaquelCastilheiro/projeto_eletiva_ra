using UnityEngine;
namespace Helion{
public partial class Observatory{
    int following=-1,savedFollow=-1,ambiguous=-1,choiceA,choiceB,touchA,touchB,comparisonOrigin;
    Vector2 followAt,savedAt;
    Quaternion globeReturn;
    float zoomReturn=-1;
    bool autoPaused,savedAuto,labZoom,largeText;
    int HitIndex(Vector2 point){
        var at=UI(point);
        for(int i=actions.Count-1;i>=0;i--)if(actions[i].rect.Contains(at))return i;
        return -1;
    }
    void Scrub(float x){
        days=scrubFrom+Mathf.Clamp01((x-140)/146)*365.259f;manual=.45f;
    }
    void DoubleZoom(Vector2 at){
        if(zoom>Fit()*1.25f){if(zoomReturn>0)globe=globeReturn;zoom=Vertical(zoomReturn>0?zoomReturn:Fit());zoomReturn=-1;}
        else ZoomOn(at,1.75f,0);
    }
    void FollowNearest(){
        if(following>=0){following=-1;return;}
        float score=float.PositiveInfinity;
        for(int i=0;i<10;i++){
            float d=((Vector2)pivot[i].position).sqrMagnitude;
            if(d<score){score=d;following=i;}
        }
        followAt=Vector2.zero;
    }
    void PositionView(){
        if(DeskSystem&&following>=0){
            Vector2 delta=followAt-(Vector2)pivot[following].position;
            deskOffset+=delta;hub.position+=(Vector3)delta;
        }
        if(lab&&labZoom){
            Vector3 target=pivot[lesson==2?3:9].position;
            hub.position+=new Vector3(-target.x,studio.orthographicSize*.24f-target.y,0);
        }
    }
    bool LabelHit(int i,Vector2 p){
        Vector2 at=tags[i].rectTransform.anchoredPosition;
        var d=UI(p)-new Vector2(at.x+35,10-at.y);
        return Mathf.Abs(d.x)<Mathf.Min(35,data.names[i].Length*4.2f+5)&&Mathf.Abs(d.y)<10;
    }
    void TouchPair(int a,int b,Vector2 first,Vector2 second){
        if(count==2&&(a!=touchA||b!=touchB)){
            pair=second-first;pairLength=pair.magnitude;pairTwist=0;gesture=0;
            mid=originMid=(first+second)*.5f;touchA=a;touchB=b;return;
        }
        touchA=a;touchB=b;InputFrame(2,first,second);
    }
}
}