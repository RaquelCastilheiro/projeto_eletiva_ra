using UnityEngine;
using UnityEngine.UI;
namespace Helion{
 [RequireComponent(typeof(CanvasRenderer))]
 public class Shade:MaskableGraphic{
    public bool top;
    protected override void OnPopulateMesh(VertexHelper v){
        v.Clear();
        var r=rectTransform.rect;
        for(int i=0;i<=8;i++){
            float k=i/8f;
            Color tone=color;tone.a*=Mathf.SmoothStep(0,1,Mathf.Clamp01((top?k:1-k)*1.62f));
            float y=Mathf.Lerp(r.yMin,r.yMax,k);
            v.AddVert(new Vector2(r.xMin,y),tone,Vector2.zero);
            v.AddVert(new Vector2(r.xMax,y),tone,Vector2.zero);
            if(i>0){int j=i*2;v.AddTriangle(j-2,j,j-1);v.AddTriangle(j,j+1,j-1);}
        }
    }
 }
}