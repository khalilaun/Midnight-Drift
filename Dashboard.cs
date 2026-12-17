using UnityEngine;
using static UnityEngine.Mathf;
using static Geometry;
public partial class Midnight{
 Color white=Color.white,pink=C("FF2361"),blue=C("61F7FF"),ink=C("100E24"),panel=C("100E24",.91f);
 void Box(float x,float y,float w,float h,Color c,float r=8){GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,c,0,r);}
 void Label(float x,float y,float w,float h,string s,int size,Color color,bool center=false){
  var st=new GUIStyle(GUI.skin.label){fontSize=size,alignment=center?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft,fontStyle=FontStyle.Bold};
  st.normal.textColor=color;GUI.Label(new Rect(x,y,w,h),s,st);
 }
 bool Button(float x,float y,float w,string s,bool primary=false,float h=49){
  Rect rect=new Rect(x,y,w,h);bool over=rect.Contains(Event.current.mousePosition);
  Box(x,y,w,h,over?blue:primary?pink:panel);
  Label(x,y,w,h,s,18,over?ink:white,true);
  return GUI.Button(rect,"",GUIStyle.none);
 }
 string TimeLabel(float time)=>FloorToInt(time/60).ToString("00")+":"+(time%60).ToString("00.00");
 void Map(){
  Box(37,116,185,176,panel,19);
  Vector2 P(int k)=>new Vector2(130+path[k].x*.46f,203-path[k].z*.46f);
  for(int i=0;i<N;i++){var p=P(i);Box(p.x-2,p.y-2,5,5,i<=seg?blue:C("827993"),2);}
  var start=P(0);Box(start.x-4,start.y-4,8,8,white);
  var car=P(seg);Box(car.x-7,car.y-7,14,14,pink,7);
 }
 void OnGUI(){
  if(cam==null)return;
  float sc=Min(Screen.width/1280f,Screen.height/720f);
  GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-sc*1280)/2,(Screen.height-sc*720)/2),Quaternion.identity,Vector3.one*sc);
  if(state==State.Menu||state==State.Garage){
   if(Button(1079,34,151,muted?"Sound off":"Sound on")){muted=!muted;Save();}
   if(state==State.Menu){
    Box(54,60,477,586,C("0E0922",.81f),22);
    GUI.DrawTexture(new Rect(83,96,419,155),title,ScaleMode.ScaleToFit);
    Label(92,263,380,38,"N I G H T   S E R I E S     /     2   L A P S",15,blue);
    if(Button(90,318,351,routes[circuit]+"   •   "+(circuit+1)+" / 3")){circuit=(circuit+1)%3;City();Save();}
    if(Button(449,318,49,"+",true)){circuit=(circuit+1)%3;City();Save();}
    float best=PlayerPrefs.GetFloat("time"+circuit);
    Label(93,376,410,34,best==0?"Choose a circuit   /   Tap + to switch":"Best time   "+TimeLabel(best),17,white);
    if(Button(90,432,408,"START RACE",true,62))Begin();
    if(Button(90,508,258,"Garage    /    "+bank+" XP"))state=State.Garage;
    if(Button(361,508,137,"Quit"))Application.Quit();
    Label(92,580,420,40,"Hold Space while steering to drift.",18,white);
    Box(592,625,637,48,panel);
    Label(592,625,637,48,"W  Gas     S  Brake     A / D  Steer     Space  Drift     R  Reset     Esc  Pause",16,white,true);
   }else{
    Box(53,56,453,611,panel,21);
    Label(89,88,380,62,"GARAGE",47,white);
    Label(91,161,350,35,bank+" XP    /    Earn XP by drifting",17,blue);
    for(int i=0;i<3;i++){
     bool open=bank>=cost[i];
     if(Button(89,220+i*62,378,cars[i]+(open?i==model?"    •    Equipped":"":"    /    "+cost[i]+" XP"),i==model)&&open){model=i;Car();Save();}
    }
    Label(90,422,350,39,"BODY PAINT",17,white);
    for(int i=0;i<colors.Length;i++){
     int x=91+i*64;
     if(i==paint)Box(x-4,469,57,57,white);
     Box(x,473,49,49,C(colors[i]));
     if(GUI.Button(new Rect(x,473,49,49),"",GUIStyle.none)){paint=i;Car();Save();}
    }
    if(Button(89,572,378,"Back to menu",true))Home();
   }
   return;
  }
  Box(37,37,290,65,panel);Label(55,37,280,65,"Lap "+Clamp(lap+1,1,2)+" / 2    "+routes[circuit],19,white);
  Map();
  Box(506,37,268,65,panel);Label(506,37,268,65,TimeLabel(elapsed),32,white,true);
  Box(955,37,283,65,panel);Label(955,37,283,65,RoundToInt(points)+" DRIFT XP",25,blue,true);
  Box(986,581,252,98,panel);Label(986,581,252,98,RoundToInt(speed*3.6f)+" km/h",36,white,true);
  if(state==State.Race){
   if(speed<1)Label(345,580,590,55,"Hold W or Up to accelerate",25,white,true);
   if(sliding||impact>0){Box(488,153,304,56,panel);Label(488,153,304,56,impact>0?"Barrier contact":"DRIFT    x"+(1+combo*.38f).ToString("0.0"),24,impact>0?pink:blue,true);}
   if(lap<0||Abs(DeltaAngle(travel,Heading(seg)))>105)Label(403,250,474,48,"Wrong way   /   Press R",26,white,true);
   return;
  }
  if(state==State.Ready){Label(490,174,300,153,CeilToInt(count).ToString(),104,white,true);return;}
  Box(375,155,530,408,panel,22);
  bool end=state==State.Finish;
  Label(375,185,530,79,end?"FINISH":"PAUSED",51,white,true);
  Label(375,262,530,45,end?TimeLabel(elapsed)+"     +"+(600+RoundToInt(points))+" XP":"Space to drift    /    R to recover",21,blue,true);
  if(Button(457,335,366,end?"Race again":"Resume",true)){if(end)Begin();else state=paused;}
  if(Button(457,401,366,"Garage"))state=State.Garage;
  if(Button(457,467,366,"Main menu"))Home();
 }
}
