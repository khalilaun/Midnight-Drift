using UnityEngine;
using static UnityEngine.Mathf;
using static Geometry;
using V=UnityEngine.Vector3;
public partial class Midnight:MonoBehaviour{
 const int N=200;
 V[] path=new V[N+1],right=new V[N+1];
 float[] meters=new float[N+1];
 GameObject city,vehicle;
 Material neon;
 int circuit,model,paint;
 string[] routes={"Harbor Loop","Signal Heights","Sakura Divide"};
 string[] cars={"Kite S","Vector GT","Rift RS"};
 string[] colors={"FF2459","12DDF8","FFD240","B37DFF","E8F2FF","36F689"};
 int[] cost={0,1200,3600};
 void Clear(GameObject obj){if(obj){Destroy(obj.GetComponent<MeshFilter>().sharedMesh);Destroy(obj);}}
 void City(){
  Clear(city);var g=new Geometry();var rng=new System.Random(circuit*873+95);
  for(int i=0;i<=N;i++){
   float a=2*PI*i/N;
   float rad=circuit==0?106+16*Cos(3*a):circuit==1?124+22*Cos(4*a)+7*Sin(2*a):140+22*Cos(5*a)+9*Sin(3*a);
   path[i]=new V(rad*Cos(a),0,rad*Sin(a)*(circuit==0?.84f:1));
   if(i>0)meters[i]=meters[i-1]+V.Distance(path[i-1],path[i]);
  }
  for(int i=0;i<=N;i++)right[i]=V.Cross(V.up,(path[(i+1)%N]-path[(i+N-1)%N]).normalized);
  var cyan=C("31E9FF");var red=C("FF1760");
  for(int i=0;i<N;i++){
   V A(float x,float y=0)=>path[i]+right[i]*x+V.up*y;
   V B(float x,float y=0)=>path[i+1]+right[i+1]*x+V.up*y;
   g.Face(A(-9),A(9),B(9),B(-9),C("FFFFFF",.2f),18,meters[i+1]-meters[i],-9,meters[i]);
   foreach(int s in new[]{-1,1}){
    var light=s<0?red:cyan;
    g.Face(A(9*s),B(9*s),B(9*s,.81f),A(9*s,.81f),C("282442"));
    g.Face(A(9*s,.79f),B(9*s,.79f),B(9*s,.93f),A(9*s,.93f),light);
    g.Face(A(9*s,.12f),B(9*s,.12f),B(9*s,.2f),A(9*s,.2f),light);
    g.Face(A(9*s),B(9*s),B(62*s),A(62*s),C("161629"));
    if(i%5==0){
     float yaw=Atan2(-right[i].z,right[i].x)*Rad2Deg;
     g.Box(A(s*10,3.5f),.16f,7,.16f,C("261F3E"));
     g.Box(A(s*9,7),2.2f,.12f,.19f,light,yaw);
     g.Box(A(s*9.9f,5.8f),.2f,2.25f,.2f,light);
    }
    if(i%4==0 && (i%24!=0 || circuit!=0)){
     float h=rng.Next(7,circuit==1?52:29),w=rng.Next(6,12);
     V p=A(s*rng.Next(21,30));
     string tint=new[]{"B7A4FF","FA6C91","58D8FF","FFB47B"}[rng.Next(4)];
     g.Box(p+V.up*(h*.5f-1),w,h,w,C(tint,0));
     g.Box(p+V.up*(h-.96f),w+.12f,.1f,w+.12f,C(tint));
     g.Box(p+V.up*(h*.43f)+new V(w*.5f,0,w*.5f),.13f,h*.88f,.13f,light);
    }
   }
   float bend=DeltaAngle(Heading(i),Heading((i+6)%N));
   if(i%3==0&&Abs(bend)>16){
    float sign=Sign(bend);V edge=-right[i]*8.87f*sign;
    for(int j=-1;j<=1;j++){
     V q=path[i]+edge+(path[i+1]-path[i]).normalized*j*.95f;
     V f=(path[i+1]-path[i]).normalized*.92f;
     V h=right[i]*sign*.49f;
     V mid=q+V.up*1.48f;
     foreach(int s in new[]{-1,1}){
      V x=mid+s*V.up*.41f+f*.32f;
      g.Face(x,x+f*.28f-h*.12f,mid+h+f*.28f,mid+h,C("FFCB57"));
     }
    }
   }
   if(i%50==0){
    float yaw=Atan2(-right[i].z,right[i].x)*Rad2Deg;
    Color gate=i==0?C("FFF6D4"):C("BA68FF");
    for(int s=-1;s<=1;s+=2)g.Box(A(s*8.96f,3.5f),.19f,7,.23f,gate,yaw);
    g.Box(A(0,7),18,.15f,.25f,gate,yaw);g.Box(A(0,7.4f),18,.1f,.2f,gate,yaw);
   }
  }
  city=g.Make("City • "+routes[circuit],neon);
 }
}
