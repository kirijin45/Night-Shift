using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public partial class GameManager {

 Dictionary<string,Transform> studio=new();
 Dictionary<string,string> finishes=new(){{"Skin","cf926c"},{"Lip","924a40"},{"Hair","372526"},{"Coat","287068"},{"Zip","9aabad"},{"Denim","283a52"},{"Boot","221e25"},{"White","fff1d2"},{"Eye","281e1b"},{"Black","122129"},{"Red","bd4233"},{"Gold","dd973d"},{"Blue","2c7d91"},{"Glass","102732"},{"Glow","63f5c2"},{"Rubber","2c3539"},{"Sleeve","204649"},{"Trim","c4c6ac"},{"Nail","edbb98"},{"Oak","a36742"},{"Crust","e2a958"},{"Bread","c87e31"},{"Green","668849"},{"Metal","58676d"}};
 void LoadStudio(){
 foreach(string library in new[]{"BlueHour","DeadSignal","LandlineKit","NightWorks","Forecourt","Bypass","Travellers","Cashier"})
 foreach(var r in Resources.Load<GameObject>(library).GetComponentsInChildren<MeshRenderer>())studio.Add(r.name,r.transform);
 foreach(string value in "Zinc:828983 Painted:345055 Strip:+fff0c1 BrickRed:ac4131 Cast:938f82 Edge:+f7b86c Lens:+d3edff CopperOx:684934 AshGrey:393e41 Pearl:f3e8b7 Wax:e7cab2 Hazard:f3a738 Copper:bf8143 Pine:152c25 Moss:294735 Spruce:1f392f Gravel:68625c Sage:93a99a Stripe:e3562a Lamp:+d8ffff Rust:723422 Brow:44302c Cheek:b68065 Shirt:e6dfc9 Headlight:efbd72 NightBlue:1a2942 Leather:472d25 Tire:191a20 INOX:b3c0bd PineTip:47583c Neon:+ff3832 Lichen:718054 Stone:676464".Split(' ')){
 var pair=value.Split(':');finishes[pair[0]]=pair[1];}
 finishes["Lip"]="914e43";
 foreach(var r in Resources.Load<GameObject>("NightAir").GetComponentsInChildren<MeshRenderer>())studio.Add(r.name,r.transform);
 foreach(var r in Resources.Load<GameObject>("LastRoute").GetComponentsInChildren<MeshRenderer>())studio.Add(r.name,r.transform);
 foreach(var r in Resources.Load<GameObject>("CleaningKit").GetComponentsInChildren<MeshRenderer>())studio.Add(r.name,r.transform);
 foreach(var r in Resources.Load<GameObject>("OfficeKit").GetComponentsInChildren<MeshRenderer>())studio.Add(r.name,r.transform);
 foreach(var r in Resources.Load<GameObject>("AfterHours").GetComponentsInChildren<MeshRenderer>())studio.Add(r.name,r.transform);
 foreach(var kv in "Soot:131018 Tendon:78443d Hide:bdb09b Oil:28282e Iris:+dee9ce Vein:66554d Film:354044 Void:13121b Wax:ccba98 Ash:93867f Bark:392f32 Copper:a57648 Pearl:+f3e8b7 Porcelain:e2d4b8 Ember:+ff794d".Split(' ')){
 var fields=kv.Split(':');finishes[fields[0]]=fields[1];}
 var freight=Resources.Load<GameObject>("FreightKit");
 foreach(var r in freight.GetComponentsInChildren<MeshRenderer>())studio.Add(r.name,r.transform);
 foreach(var key in "Kraft:be874e PaperEdge:ebc38a Crease:785331 Tape:daa85e Ink:433124 Hazard:ed9932 Enamel:227372".Split(' ')){
 var pair=key.Split(':');finishes[pair[0]]=pair[1];}
 var file=Resources.Load<GameObject>("MarketStudio");
 foreach(var r in file.GetComponentsInChildren<MeshRenderer>())studio.Add(r.name,r.transform);
 var kit=Resources.Load<GameObject>("PaymentKit");
 foreach(var r in kit.GetComponentsInChildren<MeshRenderer>())studio.Add(r.name,r.transform);
 Debug.Log("Studio parts "+studio.Count);
 }
 Transform Model(string key,Transform parent,Vector3 position,float yaw=0,string coat=null,string skin=null,string hair=null){
 var t=Instantiate(studio[key],parent,false);t.name=key;t.localPosition=position;
 t.localRotation=Quaternion.Euler(0,yaw,0)*t.localRotation;
 var r=t.GetComponent<MeshRenderer>();var list=r.sharedMaterials;
 for(int i=0;i<list.Length;i++){
 var id=list[i].name.Replace("NS_","").Split('.')[0];
 var hex=id=="Coat"&&coat!=null?coat:id=="Skin"&&skin!=null?skin:id=="Hair"&&hair!=null?hair:id=="Glow"?"+4aefae":finishes.GetValueOrDefault(id,"58676d");
 if(id=="Lamp"&&key=="Compressor")list[i]=CircuitFace("c7ecff",1,2.4f);
 else if(id=="Strip"&&(key=="CanopyLamp"||key=="LampHead"))list[i]=CircuitFace("ffdfaa",4,2.2f);
 else list[i]=ModelFinish(id,hex,t.GetComponent<MeshFilter>().sharedMesh.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.TexCoord0));
 }
 if(key is "ShelfBeam" or "ShelfHood" or "Shoulder" or "Reflector" or "RelayMast" or "RelayBeacon" or "Drain" or "CanopyLamp" or "LampHead" or "ParcelStack" or "CrateStack" or "TeaShelf" or "NoticeRail" or "ClockSteel" or "BreakLamp" or "HandTruck" or "SwitchBank" or "FuseTools")
 r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
 r.sharedMaterials=list;return t;
 }
 Transform Person(int kind,Vector3 p,int profile=0){
 var root=Group("Посетитель "+kind,p);GroundShade(Vector3.zero, .84f,.56f,root);
 int ix=profile>0?profile-1:Mathf.Clamp(kind,0,9);
 string coat=new[]{"85402d","864154","62664e","5c4054","71482a","23324b","373d4f","585248","2d2b37","286271","677483","212427"}[ix];
 string skin=new[]{"bd8258","d99d7d","b08968","cf9577","985d44","d0a288","995e42","b27b61","c68162","83503c","d9a080","bf9a81"}[ix];
 string hair=new[]{"422c28","31272a","94918a","9c9284","7b402b","332828","201719","543934","201619","262328","ab774f","232121"}[ix];
 int costume=new[]{0,1,0,6,2,4,3,5,3,2,5,5}[ix];
 int shape=new[]{0,1,2,3,0,0,0,2,0,0,1,0}[ix];
 var rig=root.gameObject.AddComponent<ShopperRig>();rig.kind=kind;
 var torso=rig.torso=Group("Плечи",new(0,.944f,0),root);
 Model("Outerwear"+costume,torso,Vector3.zero,0,coat,skin);
 var face=rig.face=Group("Голова",new(0,.682f,0),torso);
 Model("Portrait"+shape,face,Vector3.zero,0,coat,skin,hair);
 Model("Cut"+(ix==1||ix==10?1:ix==2||ix==3?2:ix==8?3:0),face,Vector3.zero,0,coat,skin,hair);
 if(ix==5)Model("UniformCap",face,Vector3.zero);
 if(ix==9||ix==4)Model("Hat",face,Vector3.zero,0,coat,skin,hair);
 if(ix==2||ix==3||ix==6||ix==8)Model("WireFrames",face,Vector3.zero);
 if(ix==4||ix==7)Model("Beard",face,new(0,.006f,0),0,coat,skin,hair).localScale=new(.87f,.88f,.94f);
 face.localScale=new(ix==4?1.13f:ix==8?.96f:1.04f,ix==3?.94f:1.03f,1);
 if(kind==9&&profile==0){foreach(Transform child in face)child.gameObject.SetActive(false);Model("NightFace0",face,Vector3.zero);}
 for(int j=0;j<2;j++){
 int s=j*2-1;
 var hip=rig.leg[j]=Group("Бедро",new(s*.094f,.884f,0),root);
 Model("Thigh",hip,Vector3.zero);
 var knee=rig.knee[j]=Group("Колено",new(0,-.41f,0),hip);
 Model("WalkingBoot",knee,Vector3.zero);
 var arm=rig.arm[j]=Group("Плечо",new(s*.211f,.423f,0),torso);
 Model("SleeveFold0",arm,Vector3.zero,0,coat,skin);
 var elbow=rig.elbow[j]=Group("Локоть",new(0,-.295f,0),arm);
 Model("SleeveFold1",elbow,Vector3.zero,0,coat,skin).localScale=new(s,1,1);
 }
 rig.basket=Model("Basket",root,new(.341f,.735f,.1f));
 root.localScale=new Vector3(ix==4?1.14f:ix==1?.88f:ix==3?1.08f:1,ix==3?.918f:ix==1?.967f:ix==8?1.046f:1,1);
 root.gameObject.AddComponent<Animator>().runtimeAnimatorController=walk;
 return root;
 }
 void ShopDecor(){
 Model("Bakery",null,new(6.6f,0,3.8f),180);
 var b=Prop("Выпечка • заказать",6.6f,.87f,3.8f,1.81f,1.74f,.95f,"443225",()=>{item=79;Show("Цены");});
 b.GetComponent<Renderer>().enabled=false;
 Label("ПЕКАРНЯ     •     СВЕЖИЙ ХЛЕБ",new(6.6f,1.707f,3.31f),.108f,"ffe4af");
 Model("Vending",null,new(-9.36f,0,2.1f),90);
 var machine=Prop("Автомат • напиток за $2",-9.36f,1.04f,2.1f,1,2.08f,1.26f,"283544",Tea);
 machine.GetComponent<Renderer>().enabled=false;
 for(int j=0;j<3;j++)Model("Trolley",null,new(2.6f+j*.52f,0,-1.2f),90);
 for(int j=0;j<4;j++)Model("Vent",null,new(-9+j*5.7f,3.763f,9.34f));
 for(int j=0;j<11;j++)Block("Потолочный профиль",new(-10+j*2,3.788f,8),new(.021f,.017f,16),"344749");
 for(int j=0;j<9;j++)Block("Потолочный профиль",new(0,3.786f,j*2),new(20,.017f,.021f),"344749");
 for(int j=0;j<3;j++){
 float x=-6+6*j;
 foreach(float off in new[]{-.89f,.89f})Block("Трос",new(x+off,3.46f,5.25f),new(.012f,.63f,.012f),"343739");
 Block("Указатель",new(x,2.97f,5.25f),new(2.5f,.44f,.083f),"123436");
 Block("Полоса",new(x,2.77f,5.202f),new(2.5f,.032f,.012f),"+ff993e");

 }
 for(int j=0;j<8;j++){
 float x=-8.8f+2.5f*j;
 if(Mathf.Abs(x)<1.6f)continue;
 Block("Лента витрины",new(x,1.08f,-.076f),new(2.49f,.11f,.018f),"b7422f");
 Label("М7     /     24 ЧАСА",new(x,1.08f,-.09f),.093f,"fff5df");
 }
 for(int s=-1;s<=1;s+=2){
 var board=Group("Реклама",new(s*9.85f,1.81f,9.5f));board.localEulerAngles=new(0,90*s,0);
 Block("Рамка",Vector3.zero,new(2.06f,1.76f,.05f),"213433",false,board);
 Block("Постер",new(0,0,-.03f),new(1.95f,1.65f,.012f),s>0?"d08031":"b63527",false,board);
 Label(s>0?"КОФЕ":"2 + 1",new(0,.25f,-.05f),.59f,"ffefc5",0,board);
 Label(s>0?"С СОБОЙ    /    $2":"НАПИТКИ    •    24 / 7",new(0,-.39f,-.05f),.195f,"ffeecc",0,board);
 }
 for(int j=0;j<9;j++){
 var p=shelves[10+j];Block("Световая панель",p+new Vector3(0,2.04f,-.32f),new(.99f,.29f,.42f),"225767");
 Label((11+j)+(j<6?"   ХОЛОД":"   ЛЁД"),p+new Vector3(0,2.045f,-.55f),.129f,"e6fff6");
 var hinge=coolerDoor[j]=Group("Петля",p+new Vector3(-.47f,1.12f,-.565f));
 Block("Стеклянная дверца",new(.47f,0,0),new(.94f,1.54f,.018f),"8acde126",false,hinge);
 Block("Ручка",new(.852f,-.01f,-.04f),new(.032f,.55f,.054f),"25333e",false,hinge);
 }
 }

}
