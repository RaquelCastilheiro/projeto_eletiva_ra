using UnityEngine;
using UnityEngine.UI;
namespace Helion {
 [RequireComponent(typeof(CanvasRenderer))] public class Glyph : Image {
    public string shape;
    protected override void OnPopulateMesh(VertexHelper v){
        v.Clear();
        float scale=rectTransform.rect.width/24;
        void Line(float x,float y,float a,float b,float weight=1.65f){
            var p=new Vector2(x,-y)*scale+rectTransform.rect.center;
            var q=new Vector2(a,-b)*scale+rectTransform.rect.center;
            var unit=(q-p).normalized;
            var d=new Vector2(-unit.y,unit.x);
            p-=unit*.32f;q+=unit*.32f;
            Color32 c=color,clear=c;clear.a=0;
            float w=weight*scale*.5f;
            int i=v.currentVertCount;
            void Pair(float f,Color32 col){v.AddVert(p+d*f,col,Vector2.zero);v.AddVert(q+d*f,col,Vector2.zero);}
            Pair(-w-.32f,clear);Pair(-w+.32f,c);Pair(w-.32f,c);Pair(w+.32f,clear);
            for(int k=i;k<i+6;k+=2){v.AddTriangle(k,k+1,k+2);v.AddTriangle(k+2,k+1,k+3);}
        }
        void Circle(float x,float y,float radius,float weight=1.6f){
            int n=32;
            for(int i=0;i<n;i++){
                float a=i*2*Mathf.PI/n,b=(i+1)*2*Mathf.PI/n;
                Line(x+radius*Mathf.Cos(a),y+radius*Mathf.Sin(a),x+radius*Mathf.Cos(b),y+radius*Mathf.Sin(b),weight);
            }
        }
        switch(shape){
         case "expand":for(int a=-1;a<=1;a+=2)for(int b=-1;b<=1;b+=2){Line(a*9,b*9,a*3,b*9);Line(a*9,b*9,a*9,b*3);}break;
         case "spark":
           for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2){Line(0,10*j,2*i,2*j,1.5f);Line(2*i,2*j,9*i,0,1.5f);}
           break;
         case "layers":Line(-10,-4,0,-9);Line(0,-9,10,-4);Line(10,-4,0,1);Line(0,1,-10,-4);Line(-10,1,0,6);Line(0,6,10,1);Line(-10,6,0,11);Line(0,11,10,6);break;
         case "time":Circle(0,0,9);Line(0,-5,0,0);Line(0,0,4,2);break;
         case "home": Line(-10,-1,0,-10);Line(0,-10,10,-1);Line(-8,-2,-8,8);Line(-8,8,8,8);Line(8,8,8,-2);Line(-2,8,-2,2);Line(-2,2,2,2);Line(2,2,2,8);break;
         case "atlas":Circle(0,0,8);Line(-11,5,11,-5);Line(-11,5,-8,1);Line(11,-5,8,-1);break;
         case "lab":Circle(0,0,3);Circle(-7,-6,2);Circle(7,-6,2);Circle(0,9,2);Line(-5,-5,-2,-2);Line(5,-5,2,-2);Line(0,3,0,7);break;
         case "diary":Line(-8,-9,8,-9);Line(8,-9,8,9);Line(8,9,-8,9);Line(-8,9,-8,-9);Line(-4,9,-4,-9);Line(-1,-4,5,-4);Line(-1,0,4,0);break;
         case "expedition":Circle(0,0,10);Line(-5,5,-2,-2);Line(-2,-2,5,-5);Line(5,-5,2,2);Line(2,2,-5,5);break;
         case "photo":Line(-10,8,10,8);Line(-10,8,-10,-5);Line(10,8,10,-5);Line(-10,-5,-5,-5);Line(-5,-5,-3,-8);Line(-3,-8,3,-8);Line(3,-8,5,-5);Line(5,-5,10,-5);Circle(0,1,4);break;
         case "ar":case "center":
           for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2){Line(i*10,j*5,i*10,j*10);Line(i*10,j*10,i*5,j*10);}
           if(shape=="center"){Circle(0,0,4);break;}
           Line(0,-6,6,-3);Line(6,-3,6,3);Line(6,3,0,6);Line(0,6,-6,3);Line(-6,3,-6,-3);Line(-6,-3,0,-6);Line(-6,-3,0,0);Line(6,-3,0,0);Line(0,0,0,6);break;
         case "adjust":for(int i=-1;i<=1;i++){float x=i==0?4:-4;Line(-10,i*7,x-2,i*7);Line(x+2,i*7,10,i*7);Circle(x,i*7,2.25f);}break;
         case "left":Line(3,-7,-4,0,2);Line(-4,0,3,7,2);break;
         case "right":Line(-3,-7,4,0,2);Line(4,0,-3,7,2);break;
         case "close":Line(-6,-6,6,6);Line(-6,6,6,-6);break;
         case "down":Line(-5,-2,0,3);Line(0,3,5,-2);break;
         case "pause":Line(-3.5f,-7,-3.5f,7,3.5f);Line(3.5f,-7,3.5f,7,3.5f);break;
         case "play":Line(-5,-7,-5,7,2);Line(-5,7,7,0,2);Line(7,0,-5,-7,2);break;
         case "plus":Line(-7,0,7,0);Line(0,-7,0,7);break;
         case "minus":Line(-7,0,7,0);break;
        }
    }
 }
}