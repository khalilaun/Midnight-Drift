using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
public class Geometry{
 List<V> pts=new List<V>();List<Color> colors=new List<Color>();List<Vector2> uv=new List<Vector2>();List<int> tris=new List<int>();
 public static Color C(string hex,float mode=1){ColorUtility.TryParseHtmlString("#"+hex,out var c);c.a=mode;return c;}
 public void Face(V a,V b,V c,V d,Color col,float w=1,float h=1,float u=0,float v=0){
  int n=pts.Count;pts.AddRange(new[]{a,b,c,d});tris.AddRange(new[]{n,n+1,n+2,n,n+2,n+3});
  for(int j=0;j<4;j++)colors.Add(col);
  uv.AddRange(new[]{new Vector2(u,v),new Vector2(u+w,v),new Vector2(u+w,v+h),new Vector2(u,v+h)});
 }
 public void Box(V p,float w,float h,float l,Color c,float yaw=0){
  V r=Quaternion.Euler(0,yaw,0)*V.right*w*.5f,f=Quaternion.Euler(0,yaw,0)*V.forward*l*.5f,t=V.up*h;
  V a=p-r-f-t*.5f,b=a+2*r,d=a+2*f,e=b+2*f;
  Face(a,b,b+t,a+t,c,w,h);Face(d,e,e+t,d+t,c,w,h);Face(a,d,d+t,a+t,c,l,h);Face(b,e,e+t,b+t,c,l,h);
  Face(a+t,b+t,e+t,d+t,c);Face(a,b,e,d,c);
 }
 public void Wheel(V p,float r,float width,Color c){
  V off=V.right*width*.5f;
  V Edge(int i)=>p+r*new V(0,Cos(i*PI/12),Sin(i*PI/12));
  for(int j=0;j<24;j++){
   V a=Edge(j),b=Edge(j+1);
   Face(a-off,b-off,b+off,a+off,c);
   foreach(int s in new[]{-1,1})Face(p+s*off,a+s*off,b+s*off,p+s*off,c);
  }
 }
 public GameObject Make(string name,Material mat){
  var obj=new GameObject(name);var m=new Mesh{name=name,indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
  m.SetVertices(pts);m.SetColors(colors);m.SetUVs(0,uv);m.SetTriangles(tris,0);m.RecalculateBounds();
  obj.AddComponent<MeshFilter>().sharedMesh=m;obj.AddComponent<MeshRenderer>().sharedMaterial=mat;return obj;
 }
}
