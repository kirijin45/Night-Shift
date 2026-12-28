using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public partial class GameManager {

 readonly Dictionary<int,AudioClip> noises=new();
 AudioClip HorrorClip(int id){
 if(noises.TryGetValue(id,out var clip))return clip;
 if(id==14||id==20||id==36||id==16){
 return russian.Get(id==14?"whisper":id==36?"basement":id==16?"tv":"page"+N.name);
 }
 float len=id==11?6:id==12?3.7f:id==13?2.65f:id==15?5:id==17?4:id==18?3.1f:id==19?4.8f:id==33?4.5f:2.4f;
 const int hz=22050;float[] pcm=new float[(int)(len*hz)];float phase=0,low=0,last=0;
 var rng=new System.Random(id*79);
 for(int j=0;j<pcm.Length;j++){
 float t=j/(float)hz,u=t/len,raw=(float)rng.NextDouble()*2-1;
 low+=.18f*(raw-low);
 float v=0,f=0,env=1,air=0;
 switch(id){
 case 11:f=74+43*Mathf.Exp(-35*(t%.66f));env=Mathf.Exp(-16*(t%.66f))*(.44f+u);air=.39f;break;
 case 12:f=480+123*Mathf.Sin(22*t)+69*Mathf.Sin(t*5);env=Mathf.Pow(Mathf.Max(0,Mathf.Sin(t*21)),.61f)*(.45f+.35f*Mathf.Sin(t*3));air=.2f;break;
 case 13:f=103+58*Mathf.Exp(-35*(t%.9f));env=Mathf.Exp(-12*(t%.9f));air=.56f;break;
 case 15:f=912+43*Mathf.Sin(91*t);env=t%1.85f<1?.37f:0;v=.18f*Mathf.Sin(t*7540);break;
 case 17:f=370+220*Mathf.Sin(3.14f*u)+28*Mathf.Sin(t*34);env=Mathf.Pow(Mathf.Sin(Mathf.PI*u),1.6f);air=.74f;break;
 case 18:f=73+28*Mathf.Sin(8*t)+7*Mathf.Sin(91*t);env=.33f+.45f*Mathf.Abs(Mathf.Sin(5*t));air=1.6f;break;
 case 19:case 41:case 47:f=68;air=3.3f;env=.54f*Mathf.Pow(Mathf.Abs(Mathf.Sin(t*(id==47?3.9f:2.46f))),2);break;
 case 33:case 46:f=175+60*Mathf.Sin(t*8);air=2.2f;env=Mathf.Exp(-17*(t%.31f))*(.52f+.4f*Mathf.Sin(t*6));break;
 case 42:f=246+55*Mathf.Sin(t*12);env=.23f+.2f*Mathf.Sin(t*17);break;
 case 43:f=41+Mathf.Sin(t*6)*7;air=1.2f;env=.5f;break;
 case 44:f=390;air=1.1f;env=Mathf.Exp(-27*(t%.47f));break;
 case 45:f=122+21*Mathf.Sin(7*t);env=.65f*Mathf.Exp(-8*(t%.7f));break;
 case 48: // fractured audio from the CCTV microphone
 f=54+8*Mathf.Sin(t*14)+Mathf.Floor(t*9)%3*42;
 env=Mathf.Sin(Mathf.PI*u)*(.16f+.53f*Mathf.Exp(-26*(t%.21f)));
 air=1.84f;v=.18f*Mathf.Sin(t*3940);break;
 default:f=52+id;air=1;env=.6f;break;
 }
 phase+=f*2*Mathf.PI/hz;
 v+=Mathf.Sin(phase)*.55f+Mathf.Sin(phase*2.013f)*.24f+Mathf.Sin(phase*3.1f)*.13f+air*low;
 last=pcm[j]=Mathf.Clamp(v*env*Mathf.Clamp01((len-t)*5)+last*.13f+(j>3969?pcm[j-3969]*.29f:0),-.96f,.96f);
 }
 clip=AudioClip.Create("M7 / "+id,pcm.Length,1,hz,false);clip.SetData(pcm,0);noises.Add(id,clip);return clip;
 }
 void ScareSound(int id,Vector3 p,float gain=1){
 if(id==14||id==16||id==20||id==36){
 var line=HorrorClip(id);Voice(line.name,id==14?4:id==36?1:2,p,id==14);return;
 }
 PlayAt(HorrorClip(id),p,gain,3,1,0,.91f,58);
 }

}
