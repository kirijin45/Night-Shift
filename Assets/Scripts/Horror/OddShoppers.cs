using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public partial class GameManager {

 void AnomalousVisitor(int id){
 int type=id==21?9:id==22?8:id==23?4:id==25?2:id==30?7:3;
 int sku=Pick();if(sku<0)sku=0;
 var c=new CustomerData{anomaly=id,type=type,budget=12000,goal=sku,pos=new(0,0,-3.3f),patience=170,card=id==29,oddTime=0};
 if(id==26)c.pos=new(1.95f,0,9.3f);
 if(id==30)c.pos=new(1.2f,0,5);
 if(id==23){c.repeats=2;c.stage=3;c.pos=new(0,0,3);}
 d.people.Add(c);Spawn(c);
 }
 void MaskShopper(CustomerData c,NavMeshAgent a){
 var r=a.GetComponent<ShopperRig>();
 if(c.anomaly==25)LayerTree(a.transform,26);
 if(c.type==9)r.bare=Model("NightFace0",r.face,Vector3.zero);
 if(c.type==8){
 foreach(Transform t in r.face)t.gameObject.SetActive(false);
 r.smile=null;
 Model("NightFace"+(c.type==8?1:0),r.face,Vector3.zero);
 if(c.type==8)r.smile=Model("Rictus",r.face,Vector3.zero);
 }
 if(c.anomaly==24||c.anomaly==30)a.updateRotation=false;
 }
 bool OddTick(CustomerData c,NavMeshAgent a,ShopperRig rig){
 c.oddTime+=dt;
 if(c.anomaly==24&&a.velocity.sqrMagnitude>.015f)a.transform.forward=-a.velocity.normalized;
 if(c.anomaly==26&&c.oddTime<35){FacePlayer(a.transform);return true;}
 if(c.anomaly==30&&c.oddTime<39){
 a.transform.rotation=body.transform.rotation;
 if(a.isOnNavMesh)a.Move(velocity*dt);
 rig.mimic=true;rig.copyPitch=d.pitch;rig.copySpeed=velocity.magnitude;rig.copyReach=m.leftButton.isPressed||flash.enabled?1:0;rig.basket.gameObject.SetActive(false);
 a.transform.localScale=new(1,body.height/1.8f,1);
 return true;
 }
 if(c.anomaly==30&&rig.mimic){rig.mimic=false;rig.basket.gameObject.SetActive(true);a.updateRotation=true;a.transform.localScale=Vector3.one;}
 if(c.anomaly==23&&c.repeats>0){
 if(c.stage==3&&c.pos.z< -2){c.stage=0;c.repeats--;ScareSound(45,c.pos,.36f);}
 else if(c.stage==0&&c.pos.z>2.7f&&c.repeats>0)c.stage=3;
 }
 if(c.type==9){
 a.speed=.89f;
 foreach(Transform child in rig.face)child.gameObject.SetActive((child==rig.bare)==(c.stage!=0));
 }
 if(c.type==8&&c.stage<2){
 FacePlayer(a.transform);
 if(Watching(c.pos+Vector3.up*1.52f)&&c.oddTime<13){if(a.isOnNavMesh)a.isStopped=true;return true;}
 }
 if(c.stage==2&&c.anomaly==28&&!c.requested){c.requested=true;Voice("lost",0,c.pos+Vector3.up*1.52f,true);Say("«Продайте мне вчерашнюю смену. Она в чёрной упаковке»",7);}
 return false;
 }
 string CustomerClue(CustomerData c){
 if(c==null)return "";
 if(c.type==9)return "Лицо словно стёрто. Можно отказать.";
 if(c.type==8&&c.wait>=10)return "Улыбка не исчезает больше десяти секунд.";
 if(c.anomaly==25)return "Зеркало у кассы пусто.";
 if(c.anomaly==27)return "На купюре дата выпуска 2049.";
 if(c.anomaly==28)return "«Сколько стоит вчерашняя смена?»";
 return "";
 }
 void Vanish(CustomerData c){
 int i=d.people.IndexOf(c);if(i<0)return;
 var a=actors[i];Show("");a.gameObject.SetActive(false);Destroy(a.gameObject);actors.RemoveAt(i);d.people.RemoveAt(i);
 RefundStock(c);d.events++;d.fear+=7;RefillBelt();ScareSound(19,P);Say("Лоток пуст. Покупатель исчез.");
 }

}
