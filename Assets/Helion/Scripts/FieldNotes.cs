using UnityEngine;
using UnityEngine.UI;
namespace Helion{
public partial class Observatory{
 Text spot;
 int spotIndex;
 string[] features={"Granulação","Crateras","Nuvens","Regiões polares","Olympus Mons","Grande Mancha Vermelha","Anéis de gelo","Eixo de rotação","Faixas atmosféricas","Região polar"};
 float[] latitude={0,12,22,87,18.65f,-22,0,85,-26,-86};
 Vector3[] pointDirs;
 void Calibrate(){
    var vs=near.vertices;var uv=near.uv;
    pointDirs=new Vector3[10];
    float[] mapX={.51f,.56f,.44f,.51f,.129f,.367f,.25f,.44f,.43f,.50f};
    var tri=near.triangles;
    for(int i=0;i<10;i++){
        var target=new Vector2(mapX[i],.5f+latitude[i]/180);
        float best=float.MaxValue;

        for(int j=0;j<tri.Length;j+=3){
            int a=tri[j],b=tri[j+1],c=tri[j+2];
            var x=uv[b]-uv[a];var y=uv[c]-uv[a];var d=target-uv[a];
            float det=x.x*y.y-x.y*y.x;if(Mathf.Abs(det)<1e-9f)continue;
            float u=(d.x*y.y-d.y*y.x)/det,v=(x.x*d.y-x.y*d.x)/det;
            float outside=Mathf.Max(0,-u)+Mathf.Max(0,-v)+Mathf.Max(0,u+v-1);
            if(outside>=best)continue;
            best=outside;pointDirs[i]=(vs[a]+u*(vs[b]-vs[a])+v*(vs[c]-vs[a])).normalized;
            if(best==0)break;
        }
    }
 }
 void Landmark(){
 spot=T("• "+features[body],0,0,145,42,13,sand,1,true);ShadowFor(spot);spotIndex=actions.Count;
 Hit(0,0,0,0,()=>{Log(features[body]);if(fullAtlas){Message(data.detail[body].Split('\n')[1]);return;}info=true;Draw();});}
 void TrackSpot(){
 if(!spot||system||!exhibit&&!fullAtlas||real&&!placed)return;
 var t=surface[body];var dir=t.TransformDirection(pointDirs[body]);
 if(body==6)dir=pivot[6].right;
 var point=t.position+dir*pivot[body].lossyScale.x*(body==6?.9f:.505f);
 var p=cam.WorldToScreenPoint(point);var pt=UI(p);
 spot.enabled=(!real||tracked)&&p.z>0&&pt.y>102&&pt.x>0&&pt.x<400&&pt.y<H-(fullAtlas?32:165)&&(body==6||Vector3.Dot(dir,-cam.transform.forward)>0);
 var center=UI(cam.WorldToScreenPoint(t.position));
 float radius=Mathf.Abs(UI(cam.WorldToScreenPoint(t.position+cam.transform.up*RadiusOf(pivot[body]))).y-center.y);
 float edge=center.y+(pt.y>center.y?1:-1)*(radius+18);
 if(edge>100&&edge<H-(fullAtlas?32:172))pt.y=edge;
 pt.x=Mathf.Clamp(pt.x,78,322);spot.rectTransform.anchoredPosition=new Vector2(pt.x-72,21-pt.y);
 actions[spotIndex]=(spot.enabled?new Rect(pt.x-62,pt.y-16,124,32):default,actions[spotIndex].call);}
}}