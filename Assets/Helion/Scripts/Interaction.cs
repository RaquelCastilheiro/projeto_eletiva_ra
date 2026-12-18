using UnityEngine;
namespace Helion{
public partial class Observatory {
    Vector2 start,last,pair,mid,originMid;
    int count,button=-1,gesture,swipe;
    bool crossed,blocked,saved,scrub;
    float pairLength,pairTwist,scrubFrom;
    Vector3 poseMemory;
    Quaternion globe=Quaternion.identity;
    float tiltHeading,oldHeading;
    float Width=>preview.width>0?preview.width:Screen.width;
    public void InputFrame(int n,Vector2 p,Vector2 b){
        if(n==0){
            bool tap=count==1&&!crossed&&!blocked;
            int id=button,cycle=swipe;
            volumeSlider=-1;count=0;blocked=crossed=holding=scrub=false;swipe=gesture=0;button=-1;
            highlight=-1;
            if(cycle!=0&&CanTouch){if(page=="Início")HomeCycle(cycle);else Cycle(cycle);return;}
            if(!tap)return;
            if(id<0&&grid){Back();return;}
            if(id<0&&immersive){immersive=false;Draw();return;}
            if(id<0&&page=="Início"){if(UI(last).y>128&&UI(last).y<H-234)Go("Atlas",body);return;}
            if(id>=0){
                if(real&&placed&&!tracked&&!menu&&!recovery&&UI(last).y>80)return;
                if(id<actions.Count&&actions[id].rect.Contains(UI(last))){
                    sound.PlayOneShot(click,volume);actions[id].call();
                }
            }else if(real&&!placed&&!menu)AimAt(last);
            else if(Free&&CanTouch&&!info&&!menu){
                if(Time.unscaledTime-lastTap<.32f&&Vector2.Distance(last,tapAt)<Width*.065f){
                    DoubleZoom(last);
                    lastTap=-10;
                }else{lastTap=Time.unscaledTime;tapAt=last;}
            }
            else if(exhibit&&system&&!menu&&!info&&CanTouch)Pick(last);
            return;
        }
        if(blocked)return;
        if(n>2||count==2&&n==1){swipe=0;blocked=true;coast=0;return;}
        if(n!=count){
            if(count==0){
                holdSent=false;pressTime=Time.unscaledTime;gestureAxes=Quaternion.Inverse(hub.rotation)*cam.transform.rotation;
                button=HitIndex(p);
                if(real&&!placed&&ready&&!menu)holding=true;
                if(button<0&&exhibit&&system&&!menu&&!info&&!immersive&&CanTouch)highlight=RayPick(p);
                Vector2 pt=UI(p);
                if(page=="Ajustes"&&!confirm&&pt.x>=182&&pt.x<=375&&pt.y>=148&&pt.y<250){volumeSlider=pt.y<199?0:1;AdjustVolume(pt.x);button=-1;}
                scrub=expanded&&system&&!immersive&&exhibit&&(!real||placed)&&!menu&&!info&&pt.y>H-68&&pt.y<H-12&&pt.x>=128&&pt.x<298;
                if(scrub){scrubFrom=Mathf.Floor(days/365.26f)*365.26f;Scrub(pt.x);crossed=true;}
            }
            if(n==2){
                if(spot&&button==spotIndex)button=-1;
                int second=HitIndex(b);
                if(scrub||button>=0||second>=0&&!(spot&&second==spotIndex)){blocked=true;return;}
                gesture=0;crossed=true;pair=b-p;pairLength=pair.magnitude;pairTwist=0;mid=originMid=(b+p)*.5f;
            }
            count=n;last=start=p;coast=0;return;
        }
        Vector2 travel=p-start;
        bool first=!crossed;
        if(travel.magnitude>Width*.012f){crossed=true;highlight=-1;}
        if(!crossed||menu||info||grid||real&&placed&&!tracked)return;
        if(spot&&button==spotIndex)button=-1;
        if(page=="Início"){
            if(button>=0){var pt=UI(start);if(n==1&&pt.y>H-305&&pt.y<H-254&&pt.x>82&&pt.x<318&&Mathf.Abs(travel.x)>Mathf.Max(.12f*Width,1.5f*Mathf.Abs(travel.y)))swipe=travel.x<0?1:-1;}
            else if(n==1){Turn((p-last)/Width,Time.unscaledDeltaTime);last=p;}
            return;
        }
        if(volumeSlider>=0&&n==1){AdjustVolume(UI(p).x);return;}
        if(n==1&&scrub){
            Scrub(UI(p).x);return;
        }
        if(button>=0){
            var pt=UI(start);
            if(n==1&&exhibit&&(!real||placed)&&pt.y>H-(expanded?176:128)&&pt.y<H-(expanded?116:66)&&pt.x<314&&Mathf.Abs(travel.x)>.12f*Width)
                swipe=travel.x<0?1:-1;
            return;
        }
        if(real&&!placed){
            if(!candidate&&n==1){AimAt(p);}return;
        }
        if(!CanTouch||!(exhibit||page=="Atlas"||lab||duo))return;
        if(gestureHint&&!walking){gestureHint.gameObject.SetActive(false);gestureHint=null;SaveBool(real?"hintAR":"hint3D",true);}
        if(n==2){
            var d=b-p;var center=(p+b)*.5f;
            if(d.magnitude>Width*.04f&&pair.magnitude>Width*.04f){
                float angle=Vector2.SignedAngle(pair,d);
                if(Mathf.Abs(angle)>60){pair=d;mid=originMid=center;pairLength=d.magnitude;pairTwist=0;gesture=0;return;}
                pairTwist+=angle;
                bool scale=Mathf.Abs(d.magnitude-pairLength)>Width*((gesture&1)==0?.016f:.0025f);
                bool twist=Mathf.Abs(pairTwist)>((gesture&2)==0?5:.75f);
                bool pan=(real&&!locked&&!walking||DeskSystem&&zoom>1.02f)&&Vector2.Distance(originMid,center)>Width*((gesture&4)==0?.023f:.003f);
                if(pan){MoveScene(originMid,center);originMid=center;gesture|=4;}
                if(scale||twist)ZoomOn(center,scale?d.magnitude/pairLength:1,twist?pairTwist:0);
                if(twist){gesture|=2;pairTwist=0;}
                if(scale){gesture|=1;pairLength=d.magnitude;}
            }else{pairLength=d.magnitude;pairTwist=0;}
            mid=center;pair=d;
        }else Turn((first?travel:p-last)/Width,Time.unscaledDeltaTime);
        last=p;
    }
    void Pick(Vector2 p){
        int pick=RayPick(p);
        if(pick>=0&&ambiguous>=0){choiceA=pick;choiceB=ambiguous;menu=true;sheet=6;Draw();return;}
        if(pick>=0)Select(pick);
    }
    void Select(int i){
        if(compareAR)compareAR=false;
        lastTap=-10;
        if(system&&i>=0){savedFollow=following;savedAt=followAt;savedAuto=autoPaused;StartFocus(i,false);savedOffset=deskOffset;savedRotation=planeRotation;poseMemory=new Vector3(yaw,pitch,zoom);oldHeading=tiltHeading;saved=true;}
        bool restore=i==-1&&!system&&saved;
        if(restore)StartFocus(body,true);
        body=i;info=menu=expanded=grid=false;sheet=0;ResetPose();
        if(restore){following=savedFollow;followAt=savedAt;if(savedAuto&&!paused){paused=autoPaused=true;}deskOffset=savedOffset;planeRotation=savedRotation;yaw=poseMemory.x;pitch=poseMemory.y;zoom=poseMemory.z;tiltHeading=oldHeading;manual=1.4f;}
        Apply();if(i>=0&&(!real||placed))Visit(i);Draw();
    }
    bool Free=>!system&&!lab&&!duo&&page!="Início";
    void ResetPose(){
        if(autoPaused){paused=autoPaused=false;}
        following=-1;zoomReturn=-1;deskOffset=Vector2.zero;handStop=false;pitch=system?(real?5:56):body==6?(real?-12:21):0;
        if(walking&&system)pitch=0;
        yaw=coast=spin=tiltHeading=0;manual=-1;planeRotation=Quaternion.Euler(0,0,0);
        if(real&&system)planeRotation=Quaternion.AngleAxis(pitch,Vector3.right);
        zoom=walking&&system?Mathf.Min(walkLimit,1):Fit();
        globe=Quaternion.AngleAxis(pitch,Vector3.right);
    }
    public void Turn(Vector2 d,float dt){
        manual=2.8f;zoomReturn=-1;
        if(page=="Mesa")d/=Mathf.Max(1,zoom*(Focused?.91f:.66f));
        if(Focused){
            if(!handStop&&exhibit){handStop=true;Draw();blocked=false;}handStop=true;
            var local=count>0?gestureAxes:Quaternion.Inverse(hub.rotation)*cam.transform.rotation;
            globe=local*Quaternion.Euler(d.y*210,-d.x*210,0)*Quaternion.Inverse(local)*globe;
            return;
        }
        float angle=-d.x*210;
        if(walking)return;
        if(real&&system){
            if(!reduced&&!paused)coast=Mathf.Lerp(coast,Mathf.Clamp(angle/Mathf.Max(.01f,dt),-75,75)*inertia,.35f);
            planeRotation=gestureAxes*Quaternion.Euler(d.y*155,angle,0)*Quaternion.Inverse(gestureAxes)*planeRotation;
            pitch=Vector3.Angle(planeRotation*Vector3.up,Vector3.up);
        }else{
            yaw+=angle;pitch=Mathf.Clamp(pitch+d.y*155,system?-90:-180,system?90:180);
            if(!reduced&&!paused&&system)coast=Mathf.Lerp(coast,Mathf.Clamp(angle/Mathf.Max(.01f,dt),-105,105)*inertia,.5f);
        }
        if(system)roll=false;
    }
    public void Pinch(float factor,float degrees){
        float previous=zoom;
        previous=Vertical(previous);
        float wanted=Mathf.Clamp(previous*factor,.24f,ZoomCap);
        zoom=real&&placed&&!walking?Mathf.Min(wanted,Mathf.Max(previous,Bound(wanted))):Bound(wanted);
        if(real&&placed&&factor>1&&zoom+.001f<wanted)
            Message(Vertical(wanted)<wanted&&!elevated?"Limite de altura. Eleve 10 cm nas opções.":"Limite da área. Amplie na Mesa 3D.");
        if(Free&&zoom>previous&&previous<=Fit()*1.02f){zoomReturn=previous;globeReturn=globe;}
        if(DeskSystem){
            deskOffset*=zoom/Mathf.Max(previous,.001f);
            if(zoom>4&&previous<=4&&!paused){
                autoPaused=paused=true;Draw();blocked=false;
                Message("Órbitas pausadas para observar de perto.");
            }
        }
        if(autoPaused&&zoom<=4&&previous>4){autoPaused=paused=false;Draw();blocked=false;Message("Órbitas retomadas.");}
        if(Mathf.Abs(degrees)<.0001f)return;
        zoomReturn=-1;
        if(Free&&!handStop){handStop=true;if(exhibit){Draw();blocked=false;}}
        if(Free)globe=Quaternion.AngleAxis(degrees,hub.InverseTransformDirection(cam.transform.forward))*globe;
        else if(!walking){if(real&&system)planeRotation=Quaternion.AngleAxis(degrees,hub.InverseTransformDirection(cam.transform.forward))*planeRotation;else yaw-=degrees;if(system)roll=false;pitch=real&&system?Vector3.Angle(planeRotation*Vector3.up,Vector3.up):pitch;}
        manual=2.8f;coast=0;
    }
}}