using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public partial class GameManager {

 readonly Transform[] lids=new Transform[3];
 int usedBin;
 void Bin(int n){
 var p=new Vector3(12,0,5+n*2);
 var trigger=Prop("Контейнер • утилизация",p.x,.72f,p.z,1.52f,1.44f,1.52f,"25574a",()=>{usedBin=n;DisposeWaste();});
 trigger.GetComponent<Renderer>().enabled=false;
 var t=Group("Контейнер",p);
 Block("Дно",new(0,.23f,0),new(1.48f,.12f,1.48f),"102e2d",false,t);
 foreach(int side in new[]{-1,1}){
 Block("Стенка",new(.72f*side,.802f,0),new(.062f,1.026f,1.46f),"286059",false,t);
 Block("Стенка",new(0,.802f,.715f*side),new(1.48f,1.026f,.073f),"24534a",false,t);
 for(int j=-2;j<=2;j++){
 Block("Ребро",new(side*.751f,.76f,.238f*j),new(.055f,.924f,.069f),"214d44",false,t);
 Block("Ребро",new(j*.238f,.76f,.752f*side),new(.071f,.924f,.058f),"214d44",false,t);
 }
 foreach(int sign in new[]{-1,1})Block("Ролик",new(.594f*side,.12f,.58f*sign),new(.236f,.066f,.236f),"181e21",false,t,PrimitiveType.Cylinder).transform.localEulerAngles=new(0,0,90);
 }
 Block("Наклейка",new(0,.888f,-.788f),new(.96f,.344f,.012f),"efbb55",false,t);
 Label("ОТХОДЫ   /   0"+(n+1),new(0,.9f,-.802f),.121f,"152323",0,t);
 var lid=lids[n]=Group("Петля крышки",new(0,1.34f,.758f),t);
 Block("Крышка",new(0,0,-.766f),new(1.575f,.107f,1.58f),"162f31",false,lid);
 for(int j=-3;j<=3;j++)Block("Усилитель",new(j*.198f,.063f,-.788f),new(.091f,.035f,1.26f),"234342",false,lid);
 }

}
