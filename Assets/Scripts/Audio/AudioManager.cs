using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public partial class GameManager {

 float[] vol=new float[4];
 Dictionary<int,AudioClip> clips=new();
 AudioClip Wave(int hz,float duration){
 int key=hz*10000+(int)(duration*1000);if(clips.TryGetValue(key,out var clip))return clip;
 int count=(int)(22050*duration);float[] data=new float[count];for(int i=0;i<count;i++){
 float t=i/22050f;data[i]=(Mathf.Sin(t*hz*6.283185f)+.23f*Mathf.Sin(t*hz*12.56637f)+Random.Range(-.045f,.045f))*Mathf.Clamp01((duration-t)*7)*Mathf.Clamp01(t*65);
 }
 clip=AudioClip.Create("Market "+hz,count,1,22050,false);clip.SetData(data,0);clips[key]=clip;return clip;
 }
 void Tone(int hz,float duration,float gain,Vector3 pos,float delay=0,int channel=3){
 PlayAt(Wave(hz,duration),pos,gain,channel,1,delay,.84f);
 }

}
