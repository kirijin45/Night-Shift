using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public partial class GameManager {

 List<NavMeshAgent> actors=new();float spawnIn;
 string[] lines={"Добрый вечер.","Можно побыстрее?","Я вас раньше здесь не видел.","Что за цены?!","Кажется, что-то забыл…","Мелочь найдётся?","Сдачи не нужно.","Как всегда, спасибо.","Улыбнитесь мне.","Где моё отражение?"};
 NavMeshAgent Agent(int type,Vector3 p,int look=0){
 if(NavMesh.SamplePosition(p,out var hit,4,NavMesh.AllAreas))p=hit.position;
 var a=Person(type,p,look).gameObject.AddComponent<NavMeshAgent>();a.radius=.27f;a.speed=type==1?2.45f:type==5?1:1.65f;a.angularSpeed=420;a.stoppingDistance=.18f;return a;
 }
 void Spawn(CustomerData c){
 if(c.lotDates==null)c.lotDates=new();
 while(c.lotDates.Count<c.basket.Count)c.lotDates.Add(d.night+goods[c.basket[c.lotDates.Count]].life);
 if(c.look<=0)c.look=c.type switch{0=>Random.value<.5f?1:5,1=>2,2=>3,3=>Random.value<.5f?6:9,4=>Random.value<.5f?4:11,5=>8,6=>10,7=>7,_=>12};
 var a=Agent(c.type==9?3:c.type,c.pos,c.look);actors.Add(a);MaskShopper(c,a);
 if(c.stage>=2)return;
 var basket=a.GetComponent<ShopperRig>().basket;
 for(int i=0;i<c.basket.Count;i++){
 var p=Pack(c.basket[i],Vector3.zero);Dress(p,c.basket[i]);p.transform.SetParent(basket,true);
 p.transform.localPosition=new(0,-.313f,(i-1)*.114f);p.transform.localRotation=Quaternion.identity;
 }
 }
 Vector3 ShelfApproach(int id){
 int n=Oldest(id);
 var p=packs[id,Mathf.Max(0,n)].transform.position;
 return new Vector3(p.x+.19f,0,p.z-.59f);
 }
 void Walk(NavMeshAgent a,Vector3 dest){
 if(!a.isOnNavMesh)return;
 if((a.destination-dest).sqrMagnitude>.04f||!a.hasPath&&!a.pathPending)a.SetDestination(dest);
 }
 int Pick(){
 for(int j=0;j<120;j++){int i=Random.Range(0,113);if(d.stock[i]>0&&Random.value<goods[i].demand)return i;}return -1;
 }
 CustomerData Front=>d.people.Find(c=>c.stage==2);
 void Traffic(){
 if((spawnIn-=dt)<0&&!d.locked&&actors.Count<6){
 spawnIn=Random.Range(13,21);
 int type=!d.calm&&(d.endless||d.night>=5)&&Random.value<Mathf.Lerp(.06f,.23f,Pressure)?Random.Range(8,10):Random.Range(0,8);
 var c=new CustomerData{type=type,budget=Random.Range(1700,4200),goal=Pick(),pos=new(0,0,-6),patience=(155-d.difficulty*30)*(type==1?.7f:1),card=Random.value<.5f,trouble=Random.value<.15f?Random.Range(1,6):0};
 if(c.goal>=0){d.people.Add(c);Spawn(c);if(d.upgrades[5])Say("Датчик • посетитель у входа");}
 }
 int q=0;
 for(int i=0;i<actors.Count;i++){
 var c=d.people[i];var a=actors[i];c.pos=a.transform.position;
 var rig=a.GetComponent<ShopperRig>();
 if(d.elapsed>=c.footAt&&a.velocity.sqrMagnitude>.16f&&(P-c.pos).sqrMagnitude<144){c.footAt=d.elapsed+ClockSpeed*Mathf.Clamp(.65f/a.velocity.magnitude,.26f,.61f);Fx("feet",c.pos,.33f,1,.87f+c.type*.032f);}
 if(effect==5)foreach(var part in a.GetComponentsInChildren<Renderer>())part.enabled=false;
 if(OddTick(c,a,rig))continue;
 if(rig.picking){a.isStopped=true;a.transform.rotation=Quaternion.RotateTowards(a.transform.rotation,Quaternion.identity,dt*480);continue;}
 if(a.isOnNavMesh&&a.isStopped)a.isStopped=false;
 var dest=c.stage==0?ShelfApproach(c.goal):c.stage==3?new Vector3(0,0,-7):new Vector3(-5+q++*.84f,0,4.36f);
 a.GetComponent<ShopperRig>().atDesk=c.stage==2;Walk(a,dest);
 if(c.stage==2){a.transform.forward=Vector3.back;c.wait+=dt;if(c.phase<=1&&(c.patience-=dt)<0){c.stage=3;d.rep--;Say("Посетитель устал ждать");}continue;}
 if(Vector3.Distance(c.pos,dest)>(c.stage==0?.34f:.59f))continue;
 if(c.stage==3){Destroy(a.gameObject);actors.RemoveAt(i);d.people.RemoveAt(i--);continue;}
 if(c.stage==1){if(q==1&&Front==null){c.stage=2;SpeakShopper(c,"hello");Say("Покупатель у кассы");Tone(880,.21f,.4f,c.pos);}continue;}
 int id=c.goal;
 if(d.stock[id]>0&&d.price[id]<=c.budget&&d.price[id]<goods[id].price*1.66f){
 var pick=Pack(id,packs[id,Oldest(id)].transform.position);Dress(pick,id);
 rig.Collect(pick.transform,c.basket.Count,Rack(id),goods[id].size.y);
 c.budget-=d.price[id];c.lotDates.Add(RemoveOldest(id));c.basket.Add(id);
 }else{Say("Покупатель отказался от товара");d.rep--;}
 if(c.basket.Count<3&&Random.value<.58f&&(c.goal=Pick())>=0)continue;
 bool waitingSmile=StoryNight(4)&&c.anomaly==22&&!S.closed[Ch];
 c.stage=c.basket.Count==0&&!waitingSmile?3:1;
 if(c.type==6&&Random.value<.3f&&!d.upgrades[10]){c.stage=3;Say("Кража у выхода!");}
 if(Random.value<.32f)Spill(c.pos);
 }
 }

}
