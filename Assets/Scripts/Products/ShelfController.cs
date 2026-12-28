using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public partial class GameManager {

 Vector3[] shelves=new Vector3[19];
 GameObject[,] packs=new GameObject[113,6];
 TextMesh[] tags=new TextMesh[113];
 int carrying=-1,item;
 Transform cargo;
 int Rack(int i)=>i<90?i/9:i<105?10+(i-90)*6/15:16+(i-105)*3/8;
 int First(int r)=>r<10?r*9:r<16?90+Mathf.CeilToInt((r-10)*15/6f):105+Mathf.CeilToInt((r-16)*8/3f);
 void Fittings(){
 for(int r=0;r<19;r++){
 int n=r;bool cold=r>=10;
 var p=shelves[r]=cold?new((r-14)*1.02f,0,15.38f):new(-8+r%5*4,0,r<5?7:12);
 float w=cold?.98f:2.68f;
 var rack=Block("Стеллаж",p+new Vector3(0,1,0),new(w,2,.52f),cold?"203343":"406564",true);
 var col=rack.GetComponent<BoxCollider>();col.center=new(0,0,-.24f);col.size=new(1,1,1.47f);rackIndex.Add(col,r);
 Bind(rack,()=>"Полка "+(n+1)+" • цены и запас",()=>Shelf(n));
 for(int side=-1;side<=1;side+=2)Block("Стойка",p+new Vector3(side*(w*.5f-.03f),1,0),new(.06f,2,.94f),"253d42");
 for(int j=0;j<4;j++)Block("Полка",p+new Vector3(0,.35f+j*.52f,-.2f),new(w,.07f,.65f),cold?"+bfecee":"e1d7bc");
 if(!cold){
  Block("Отдел",p+new Vector3(0,2.025f,-.616f),new(w-.055f,.19f,.021f),"1b3d42");
  Block("Кант",p+new Vector3(0,1.928f,-.619f),new(w-.055f,.009f,.023f),"bf8a51");
  Block("Ценник",p+new Vector3(-1.168f,2.025f,-.628f),new(.25f,.19f,.009f),"d4985d");
  Label((r+1).ToString("00"),p+new Vector3(-1.168f,2.024f,-.639f),.116f,"152a2c");
  Label(goods[9*r].category,p+new Vector3(.057f,2.024f,-.638f),.121f,"fff5df");
 }
 }
 for(int i=0;i<113;i++){
 int r=Rack(i),j=i-First(r);
 Vector3 p=shelves[r]+new Vector3(r<10?(j%3-1)*.84f:0,.39f+(r<10?j/3:j)*.52f,-.36f);
 tags[i]=Label("",p+new Vector3(0,-.04f,-.203f),.056f,"102022");
 Block("Ценник",p+new Vector3(0,-.04f,-.196f),new(.79f,.087f,.011f),"ffdb79");
 for(int a=0;a<6;a++){packs[i,a]=Pack(i,p+new Vector3((a-2.5f)*.13f,0,0));Dress(packs[i,a],i);}
 }
 Prop("Касса",-5,.5f,3.55f,4,1,.85f,"264e54",Checkout).GetComponent<Renderer>().enabled=false;
 Block("Лента",new(-5,1.01f,3.55f),new(4.1f,.04f,.93f),"17252b");
 AssemblePOS();
 var target=Prop("Касса • обслуживание",-6.31f,1.14f,3.54f,1.31f,.22f,.81f,"142533",Checkout);
 target.GetComponent<Renderer>().enabled=false;
 BuildTillCover();
 Prop("Замок входа",-1.7f,1.32f,.21f,.31f,.42f,.22f,"d55b34",LockDoor);
 Prop("Кофе • $2",4,1,1,1,2,1,"57352e",Tea);
 Prop("Банкомат",7,1,1,1,2,1,"28514a",()=>Show("Финансы"));
 Prop("Щиток",-9.5f,1.4f,18,.6f,1.4f,1,"ac4231",()=>Show("Электросеть"));
 Prop("Генератор",-2,.7f,21,2,1.4f,1.3f,"d5952c",Power);
 WashStation();
 BuildDesk();
 Prop("Радио",4.9f,1.1f,21,.63f,.38f,.36f,"263745",Radio).GetComponent<Renderer>().enabled=false;
 Model("NightTuner",null,new(4.9f,1.1f,21),180);
 Block("Полка радио",new(4.9f,.89f,21),new(.72f,.08f,.48f),"384548",true);
 foreach(int z in new[]{3,7,12})Model("CeilingPA",null,new(0,3.686f,z));
 Prop("Отдохнуть",9,.41f,19,1.3f,.82f,3,"855042",()=>{d.fear=0;d.elapsed+=15;});
 BuildLocker(1);
 Exhibit("VoiceDeck","Кассета 14 / Б",new(3.1f,1.1f,20.8f),Tape);
 Note(0,new(7.65f,1.1f,20));Note(1,new(-8,1,20));
 Prop("Спуск в подвал",-1.8f,1.2f,22.72f,1.5f,2.4f,.22f,"08080b",Descend);
 }
 GameObject Pack(int i,Vector3 pos){
 var o=Instantiate(goods[i].model);o.transform.position=pos;return o;
 }
 void RefreshStock(){for(int i=0;i<113;i++)Recount(i);}
 void Shelf(int rack){
 item=targetRack==rack?targetProduct:First(rack);Show("Цены");
 }

}
