using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
public partial class Midnight {
 enum State{Menu,Garage,Ready,Race,Pause,Finish}
 State state;
 Camera cam;Material mist;
 TrailRenderer[] trails=new TrailRenderer[2];
 AudioSource song,engine,skid;
 float speed,angle,travel,turn,elapsed,count,points,combo,impact,clock,camAngle,side,along;
 int seg,lap,bank;
 bool sliding,muted;
 V pos;
 Texture2D title;
 AudioSource Tone(bool noise){
  var src=gameObject.AddComponent<AudioSource>();
  var clip=AudioClip.Create(noise?"Tire":"Motor",24000,1,24000,false);float[] data=new float[24000];
  for(int i=0;i<data.Length;i++){
   float a=PI*2*48*i/24000;
   data[i]=noise?Random.Range(-.36f,.36f):.39f*Sin(a)+.21f*Sin(2*a)+.11f*Sin(4*a)+.07f*Sin(7*a);
  }
  clip.SetData(data,0);src.clip=clip;src.loop=true;src.volume=0;src.Play();return src;
 }
 void Start(){
  cam=GetComponent<Camera>();cam.clearFlags=CameraClearFlags.SolidColor;cam.nearClipPlane=.08f;cam.farClipPlane=235;
  Application.targetFrameRate=90;
  neon=new Material(Resources.Load<Shader>("Neon"));mist=Resources.Load<Material>("Smoke");
  title=Resources.Load<Texture2D>("Title");
  song=gameObject.AddComponent<AudioSource>();song.clip=Resources.Load<AudioClip>("Night");song.loop=true;song.volume=.61f;song.Play();
  engine=Tone(false);skid=Tone(true);
  bank=PlayerPrefs.GetInt("xp");paint=PlayerPrefs.GetInt("paint");model=PlayerPrefs.GetInt("car");circuit=PlayerPrefs.GetInt("track");muted=PlayerPrefs.GetInt("mute")==1;
  City();Car();Home();
 }
 void Save(){
  PlayerPrefs.SetInt("xp",bank);PlayerPrefs.SetInt("paint",paint);PlayerPrefs.SetInt("car",model);PlayerPrefs.SetInt("track",circuit);PlayerPrefs.SetInt("mute",muted?1:0);PlayerPrefs.Save();
 }
 void Home(){state=State.Menu;sliding=false;Save();}
 void Begin(){
  Save();seg=lap=0;speed=turn=combo=elapsed=points=impact=along=side=0;count=2.5f;
  ResetCar();state=State.Ready;
 }
 float Heading(int i){V d=path[i+1]-path[i];return Atan2(d.x,d.z)*Rad2Deg;}
 void ResetCar(){
  pos=path[seg];angle=travel=camAngle=Heading(seg);speed=turn=combo=0;sliding=false;
  foreach(var t in trails){t.emitting=false;t.Clear();}
 }
 void Finish(){
  state=State.Finish;bank+=RoundToInt(points)+600;sliding=false;
  float best=PlayerPrefs.GetFloat("time"+circuit,99999);
  if(elapsed<best)PlayerPrefs.SetFloat("time"+circuit,elapsed);
  Save();
 }
 void Drive(float dt,float input,bool gas,bool brake,bool hand){
  elapsed+=dt;impact=Max(0,impact-dt);
  turn=MoveTowards(turn,input,dt*4.5f);
  speed=Clamp(speed+dt*((gas?15.5f+model:0)-(brake?29:0)-2.3f-speed*speed*.0046f-(hand?6:0)),0,52);
  if(input==0&&!hand&&Abs(DeltaAngle(angle,Heading(seg)))<24)
   angle=MoveTowardsAngle(angle,Heading(seg),dt*11);
  float yaw=(82-speed*.66f+model*2)*(hand?1.45f:1)*Clamp01(speed/6);
  angle+=turn*yaw*dt;
  float slip=DeltaAngle(travel,angle);
  travel+=dt*slip*(hand?2.1f:7.7f);
  angle=travel+Clamp(DeltaAngle(travel,angle),-48,48);
  pos+=Quaternion.Euler(0,travel,0)*V.forward*speed*dt;
  float best=float.MaxValue;int closest=seg;V anchor=pos;float u=0;
  for(int j=-3;j<=3;j++){
   int k=(seg+j+N)%N;V delta=path[k+1]-path[k];
   float f=Clamp01(V.Dot(pos-path[k],delta)/delta.sqrMagnitude);
   V near=path[k]+delta*f;float dist=(near-pos).sqrMagnitude;
   if(dist<best){best=dist;anchor=near;closest=k;u=f;}
  }
  if(seg>N-5&&closest<5)lap++;
  if(seg<5&&closest>N-5)lap--;
  seg=closest;
  along=Lerp(meters[seg],meters[seg+1],u);
  V normal=V.Lerp(right[seg],right[seg+1],u).normalized;
  side=V.Dot(pos-anchor,normal);
  if(Abs(side)>7.65f){
   pos=anchor+normal*Sign(side)*7.5f;
   if(impact<=0)speed*=.68f;
   impact=.42f;combo=0;
   angle=travel=Heading(seg)-Sign(side)*14;
  }
  sliding=Abs(slip)>(hand?4f:10f)&&speed>10&&impact<=0;
  combo=sliding?Min(combo+dt,5):Max(0,combo-dt*3);
  if(sliding)points+=dt*(1+.38f*combo)*Abs(slip)*speed*.34f;
  if(lap>=2)Finish();
 }
 void OnApplicationFocus(bool active){if(!active&&(state==State.Race||state==State.Ready)){paused=state;state=State.Pause;}}
 State paused;
 bool Down(KeyCode k)=>Input.GetKeyDown(k);
 bool Held(KeyCode k)=>Input.GetKey(k);
 void Update(){
  float dt=Min(.055f,Time.deltaTime);clock+=dt;
  if(Down(KeyCode.Escape)){
   if(state==State.Pause)state=paused;
   else if(state==State.Race||state==State.Ready){paused=state;state=State.Pause;}
   else Home();
  }
  if(Down(KeyCode.Return)&&state==State.Menu)Begin();
  if(state==State.Ready){count-=dt;if(count<=0)state=State.Race;}
  if(state==State.Race){
   if(Down(KeyCode.R))ResetCar();
   int input=(Held(KeyCode.D)||Held(KeyCode.RightArrow)?1:0)-(Held(KeyCode.A)||Held(KeyCode.LeftArrow)?1:0);
   int steps=CeilToInt(dt*100);
   for(int i=0;i<steps&&state==State.Race;i++)Drive(dt/steps,input,Held(KeyCode.W)||Held(KeyCode.UpArrow),Held(KeyCode.S)||Held(KeyCode.DownArrow),Held(KeyCode.Space));
  }
  AudioListener.volume=muted?0:1;
  bool run=state==State.Race;
  engine.pitch=.85f+speed*.058f;engine.volume=run?.16f:0;skid.volume=run&&sliding?.2f:0;
  foreach(var t in trails)t.emitting=run&&sliding;
  if(state==State.Menu||state==State.Garage){
   vehicle.transform.SetPositionAndRotation(path[0],Quaternion.Euler(0,Heading(0),0));
   var car=vehicle.transform;bool garage=state==State.Garage;
   float orbit=garage?clock*.45f:2.33f+.13f*Sin(clock*.38f);
   V target=car.position+V.up*.69f;
   cam.transform.position=target+car.rotation*new V(8.55f*Sin(orbit),1.06f,8.55f*Cos(orbit));
   cam.fieldOfView=36;cam.transform.LookAt(target);
   cam.transform.Rotate(-2,garage?-12:-13,0,Space.Self);
  }else{
   vehicle.transform.SetPositionAndRotation(pos,Quaternion.Euler(0,angle,-turn*1.95f));
   camAngle=LerpAngle(camAngle,travel,1-Exp(-8*dt));
   cam.fieldOfView=59+speed*.23f;
   cam.transform.position=pos+Quaternion.Euler(0,camAngle,0)*new V(0,3.1f,-6.4f);
   cam.transform.rotation=Quaternion.Euler(12,camAngle,0);
  }
 }
}
