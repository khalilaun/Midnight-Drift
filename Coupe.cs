using UnityEngine;
using static UnityEngine.Mathf;
using static Geometry;
using V=UnityEngine.Vector3;
public partial class Midnight {
 void Car(){
  Clear(vehicle);var g=new Geometry();
  Color coat=C(colors[paint],.4f),dark=C("101023",.6f),rubber=C("090A17"),glass=C("111937",.4f),silver=C("939ABF",.4f);
  Color led=C("FF123D"),head=C("D9FFFF"),accent=C(colors[paint]);
  void Box(float x,float y,float z,float w,float h,float d,Color c)=>g.Box(new V(x,y,z),w,h,d,c);
  float rear=model==1?-2.4f:-2.18f,top=model==2?1.55f:model==1?1.23f:1.36f;
  V[] section=null;
  void Hull(float z,float w,float h){
   var next=new[]{new V(-w*.9f,.22f,z),new V(-w,.38f,z),new V(-w,h-.13f,z),new V(-w*.84f,h,z),new V(w*.84f,h,z),new V(w,h-.13f,z),new V(w,.38f,z),new V(w*.9f,.22f,z)};
   if(section!=null)for(int i=0;i<8;i++)g.Face(section[i],next[i],next[(i+1)%8],section[(i+1)%8],i==7?dark:coat);
   else for(int i=0;i<4;i++)g.Face(next[i],next[i+1],next[6-i],next[7-i],coat);
   section=next;
  }
  Hull(rear,1.005f,.89f);Hull(-1.42f,1.09f,.94f);Hull(.16f,1,.82f);Hull(1.41f,1.075f,.84f);Hull(2.17f,.96f,.63f);
  Box(0,.429f,2.166f,1.83f,.36f,.04f,coat);Box(0,.38f,2.2f,.86f,.2f,.04f,rubber);
  float back=model==2?-1.65f:-1.36f,roof=model==2?-1.39f:-.78f;
  V L(float x,float y,float z)=>new V(x,y,z);
  g.Face(L(-.89f,.91f,back),L(.89f,.91f,back),L(.69f,top,roof),L(-.69f,top,roof),glass);
  g.Face(L(-.87f,.8f,1.12f),L(.87f,.8f,1.12f),L(.69f,top,.19f),L(-.69f,top,.19f),glass);
  Box(0,top,(roof+.19f)/2,1.42f,.062f,.19f-roof,coat);
  for(int j=1;j<5;j++){
   float t=j*.18f;
   Box(0,Lerp(.91f,top,t)+.015f,Lerp(back,roof,t)-.018f,1.74f-.4f*t,.025f,.035f,dark);
  }
  Box(0,.64f,rear-.02f,1.99f,.32f,.065f,dark);
  Box(0,.25f,rear,2.06f,.135f,.16f,rubber);
  Box(0,.47f,rear-.066f,.47f,.176f,.026f,C("FFEBC0"));
  Box(0,.47f,rear-.081f,.34f,.062f,.01f,dark);
  Box(0,.71f,rear-.062f,1.86f,.035f,.02f,led);
  foreach(int s in new[]{-1,1}){
   g.Face(L(.89f*s,.91f,back),L(.9f*s,.8f,1.12f),L(.69f*s,top,.19f),L(.69f*s,top,roof),glass);
   g.Face(L(.89f*s,.91f,back),L(.897f*s,.9f,back+.23f),L(.71f*s,top,roof+.1f),L(.7f*s,top,roof),coat);
   g.Face(L(.91f*s,.81f,1.12f),L(.91f*s,.81f,1.04f),L(.703f*s,top,.12f),L(.703f*s,top,.19f),coat);
   Box(s*1.06f,.92f,.46f,.235f,.114f,.2f,coat);
   Box(s*.69f,.59f,2.196f,.49f,.095f,.05f,head);
   Box(s*.69f,.325f,rear-.09f,.29f,.105f,.075f,silver);
   Box(s*.69f,.325f,rear-.136f,.225f,.073f,.026f,rubber);
   for(int j=0;j<3;j++){
    Box(s*(.47f+j*.177f),.625f,rear-.08f,.14f,.11f,.03f,led);
    Box(s*(.47f+j*.177f),.63f,rear-.102f,.11f,.032f,.01f,C("FFB2BB"));
   }
   foreach(float z in new[]{-1.39f,1.38f}){
    g.Wheel(new V(s*1.025f,.375f,z),.385f,.245f,rubber);
    g.Wheel(new V(s*1.154f,.375f,z),.28f,.024f,silver);
    g.Wheel(new V(s*1.171f,.375f,z),.237f,.021f,dark);
    for(int j=0;j<6;j++){
     float a=j*PI/3;
     Box(s*1.187f,.375f+.16f*Cos(a),z+.16f*Sin(a),.014f,.083f,.081f,accent);
    }
   }
   Box(s*1.01f,.19f,0,.1f,.08f,2.03f,accent);
  }
  if(model!=2){
   float wing=model==1?1.26f:1.035f;
   foreach(int s in new[]{-1,1})Box(s*.71f,(wing+.86f)/2,rear+.22f,.08f,wing-.86f,.15f,rubber);
   Box(0,wing,rear+.22f,2.19f,.075f,.236f,model==1?dark:coat);
  }else for(int i=-1;i<=1;i+=2)Box(i*.52f,top+.05f,-.64f,.09f,.08f,1.5f,dark);
  vehicle=g.Make(cars[model],neon);
  foreach(int s in new[]{-1,1}){
   var obj=new GameObject("Tire mist");obj.transform.SetParent(vehicle.transform,false);obj.transform.localPosition=new V(.88f*s,.09f,-1.5f);
   var trail=obj.AddComponent<TrailRenderer>();trail.time=.52f;trail.startWidth=.19f;trail.endWidth=.64f;
   trail.sharedMaterial=mist;trail.startColor=new Color(.79f,.72f,1,.56f);trail.endColor=new Color(.7f,.47f,.9f,0);trail.emitting=false;
   trails[(s+1)/2]=trail;
  }
 }
}
