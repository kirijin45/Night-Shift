using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public partial class GameManager {

 Transform van,shutter,knife;
 TextMesh dockText;
 readonly Vector3 conveyor=new(-6,0,21.94f);
 readonly Vector3 bench=new(-2.51f,0,18.89f);
 void ReceivingBay(){
 Block("Задняя стена",new(-8.95f,1.9f,23),new(2.1f,3.8f,.2f),"71928f",true);
 Block("Задняя стена",new(2.95f,1.9f,23),new(14.1f,3.8f,.2f),"71928f",true);
 Block("Перемычка",new(-6,3.39f,23),new(3.8f,.82f,.2f),"26434a",true);
 var barrier=Block("Пандус",new(-6,.54f,23),new(3.8f,1.08f,.1f),"394046",true);barrier.GetComponent<Renderer>().enabled=false;
 shutter=Model("BayShutter",null,new(-6,0,22.94f));
 van=Model("CourierVan",null,new(-6,0,24.53f));
 Model("WoodSkid",van,new(0,.66f,-.46f));
 for(int j=0;j<4;j++){
 var t=Group("Транзит",new(j%2*.55f-.275f,.80f+.363f*(j/2),-.47f),van);
 Model("CaseShell",t,Vector3.zero);Block("Крышка",new(0,.353f,0),new(.46f,.006f,.33f),"bc8749",false,t);
 Model("ParcelTape",t,new(0,.358f,0));
 }
 van.gameObject.SetActive(false);
 Model("RollerBed",null,conveyor);
 var support=Prop("Реестр поставок",-6,.386f,21.94f,2.77f,.772f,.669f,"172b31",Manifest);
 support.GetComponent<Renderer>().enabled=false;
 Model("DepotDesk",null,bench);
 var desk=Prop("Упаковочный стол",-2.51f,.455f,18.89f,1.82f,.91f,.81f,"273737",Manifest);
 desk.GetComponent<Renderer>().enabled=false;
 Label("РАЗБОРКА",bench+new Vector3(0,.786f,-.379f),.108f,"f2d89a");
 Model("WoodSkid",null,new(-8.62f,0,22.18f));
 for(int i=0;i<2;i++){
 float x=-6+(i*2-1)*1.71f;
 Block("Отбойник",new(x,.54f,22.58f),new(.14f,1.08f,.14f),"eaa342",true);
 for(int j=0;j<3;j++)Block("Метка",new(x,.32f+j*.269f,22.58f),new(.144f,.112f,.144f),"242b30");
 }
 Prop("Накладные • поставки",-7.89f,.55f,21.35f,.48f,1.1f,.45f,"264045",Manifest);
 var pad=Model("ReceivingPad",null,new(-7.89f,1.16f,21.35f));pad.localRotation=Quaternion.Euler(-33,0,0)*pad.localRotation;
 dockText=Label("ПРИЁМКА",new(-7.89f,1.225f,21.31f),.035f,"7affc9");dockText.transform.localEulerAngles=new(57,0,0);
 var terminal=Prop("Проверить накладные",-7.89f,1.19f,21.35f,.463f,.26f,.39f,"183431",Manifest);terminal.GetComponent<Renderer>().enabled=false;
 for(int j=0;j<9;j++)Block("Разметка",new(-7.42f+.357f*j,.008f,21.06f),new(.22f,.01f,.069f),"e3ae47");
 }
 Carton MakeCarton(Shipment b){
 var t=Group("Партия "+b.number,b.position);
 var obj=t.gameObject;var v=obj.AddComponent<Carton>();v.data=b;
 Model("CaseShell",t,Vector3.zero);
 for(int j=0;j<4;j++){
 var p=new[]{new Vector3(0,.356f,-.16f),new Vector3(-.225f,.349f,0),new Vector3(0,.356f,.16f),new Vector3(.225f,.349f,0)}[j];
 var axis=v.lid[j]=Group("Клапан",p,t);
 Model(j%2==0?"MainFlap":"SideFlap",axis,Vector3.zero);
 }
 v.tape=Model("ParcelTape",t,new(0,.36f,0));
 Block("Маркировка",new(.012f,.177f,-.166f),new(.297f,.191f,.002f),"f6efdb",false,t);
 Block("Код партии",new(.012f,.244f,-.168f),new(.295f,.05f,.001f),b.sku>=90?"237f99":"1e5150",false,t);
 Label("М 7     /     "+b.number.ToString("0000"),new(.012f,.244f,-.169f),.035f,"ffefcb",0,t);
 v.nameTag=Label("",new(.012f,.172f,-.17f),.029f,"132f33",0,t);
 Block("Штрихкод",new(.011f,.105f,-.169f),new(.224f,.036f,.001f),"ffffff",false,t).GetComponent<Renderer>().sharedMaterial=Stripe(b.sku);
 for(int i=0;i<6;i++){
 var p=Pack(b.sku,Vector3.zero);Dress(p,b.sku);
 p.transform.SetParent(t,false);p.transform.localPosition=new((i%3-1)*.15f,.011f,(i/3==0?.076f:-.076f));v.contents[i]=p.transform;
 }
 v.shell=obj.AddComponent<BoxCollider>();v.shell.center=Vector3.up*.181f;v.shell.size=new(.464f,.362f,.335f);
 v.rb=obj.AddComponent<Rigidbody>();v.rb.constraints=RigidbodyConstraints.FreezeRotation;v.rb.collisionDetectionMode=CollisionDetectionMode.ContinuousSpeculative;
 t.localEulerAngles=new(0,b.yaw,0);
 Bind(obj,()=>b.received?"Взять • "+goods[b.sku].title+" × "+b.count:"Принять • № "+b.number+"  "+goods[b.sku].title+" × "+b.count,()=>{if(!b.received)Accept(b);else TakeCase(v);});
 v.Refresh(goods[b.sku].title,Rack(b.sku));v.rb.mass=.35f+b.count*goods[b.sku].weight;
 v.PhysicsMode(!b.held&&b.berth<0);boxes.Add(v);return v;
 }

}
