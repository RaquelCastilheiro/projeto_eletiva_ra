using UnityEngine;
using UnityEngine.UI;
namespace Helion {
 public class PanelInk : RawImage {
    public float radius;
    protected override void OnPopulateMesh(VertexHelper v){
        var rect=rectTransform.rect;
        float r=Mathf.Min(radius,Mathf.Min(rect.width,rect.height)*.5f);
        if(r<1){base.OnPopulateMesh(v);return;}
        v.Clear();
        Color32 ink=color,edge=ink;edge.a=0;
        v.AddVert(rect.center,ink,Vector2.one*.5f);
        int n=12;
        for(int j=0;j<4;j++){
            var c=new Vector2(j==0||j==3?rect.xMax-r:rect.xMin+r,j<2?rect.yMax-r:rect.yMin+r);
            for(int k=0;k<=n;k++){
                var a=(j+k/(float)n)*Mathf.PI*.5f;
                var d=new Vector2(Mathf.Cos(a),Mathf.Sin(a));
                v.AddVert(c+d*(r-.32f),ink,Vector2.one*.5f+Vector2.Scale(d,new Vector2(.24f,.47f)));
                v.AddVert(c+d*(r+.32f),edge,Vector2.one*.5f+Vector2.Scale(d,new Vector2(.24f,.47f)));
            }
        }
        for(int i=1;i<v.currentVertCount;i+=2){
            int next=i+2<v.currentVertCount?i+2:1;
            v.AddTriangle(0,i,next);v.AddTriangle(i,i+1,next);v.AddTriangle(next,i+1,next+1);
        }
    }
 }
}