using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public partial class GameManager {

 readonly Vector3 lens=new(-5,1.057f,3.55f);
 List<BeltProduct> belt=new();
 CustomerData owner;
 BeltProduct picked,hover;
 Vector3 storedEye;Quaternion storedRot;
 float storedFov,readTime,beepUntil;
 int turns;
 bool scanning;
 Transform beam;
 TextMesh totalScreen;
 Dictionary<int,Material> barcodeMaterials=new();
 Material Stripe(int id){
 if(barcodeMaterials.TryGetValue(id,out var cached))return cached;
 string[] codes={"nnnwwnwnn","wnnwnnnnw","nnwwnnnnw","wnwwnnnnn","nnnwwnnnw","wnnwwnnnn","nnwwwnnnn","nnnwnnwnw","wnnwnnwnn","nnwwnnwnn","nwnnwnwnn"};
 List<Color> px=new();
 for(int j=0;j<12;j++)px.Add(Color.white);
 foreach(char ch in "*"+goods[id].barcode+"*"){
 string code=codes[ch=='*'?10:ch-'0'];
 for(int j=0;j<9;j++)for(int n=0;n<(code[j]=='w'?3:1);n++)px.Add(j%2==0?Color.black:Color.white);
 px.Add(Color.white);
 }
 for(int j=0;j<12;j++)px.Add(Color.white);
 var tex=new Texture2D(px.Count,1,TextureFormat.RGBA32,false){filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};tex.SetPixels(px.ToArray());tex.Apply();
 var mat=new Material(surface);mat.SetTexture("_BaseMap",tex);mat.color=Color.white;barcodeMaterials.Add(id,mat);return mat;
 }
 void Counter(){
 Model("Scanner",null,lens-Vector3.up*.026f);
 beam=Block("Лазер",lens,new(.266f,.002f,.011f),"+fa2313").transform;
 for(int s=-1;s<=1;s+=2){
 Block("Роликовая лента",new(-5+s*.826f,1.032f,3.55f),new(1.05f,.012f,.703f),"273233");
 for(int j=0;j<21;j++)Block("Шов",new(-5+s*(.324f+.05f*j),1.039f,3.55f),new(.003f,.002f,.695f),"121b21");
 Block("Профиль",new(-5,1.04f,3.55f+s*.4f),new(4.09f,.022f,.032f),"8a928b");
 }
 Block("Дисплей",new(-5.326f,1.284f,3.919f),new(.56f,.246f,.074f),"0b171b");
 Block("Кронштейн",new(-5.326f,1.15f,3.919f),new(.036f,.23f,.04f),"2e3938");
 totalScreen=Label("КАССА   01",new(-5.326f,1.284f,3.877f),.084f,"70ffbf");
 var pad=Block("Сканер",lens,new(.39f,.045f,.32f),"162c31");
 pad.GetComponent<Renderer>().enabled=false;Bind(pad,()=>"Сканер • обслужить",Checkout);
 }
 void RefillBelt(){
 if(owner==Front)return;
 foreach(var x in belt)Destroy(x.gameObject);belt.Clear();picked=null;hover=null;owner=Front;
 totalScreen.text="КАССА   01";
 if(owner==null)return;
 for(int j=0;j<owner.basket.Count;j++){
 int id=owner.basket[j];var size=goods[id].size;
 var t=Group(goods[id].title,Vector3.zero);var obj=t.gameObject;obj.layer=2;
 var x=obj.AddComponent<BeltProduct>();belt.Add(x);x.slot=j;x.product=id;
 x.start=new(-4.64f+.201f*j,1.042f+size.y*.5f,3.55f);
 x.packed=new(-5.293f-.147f*j,x.start.y,3.48f);
 x.read=j<owner.scanned;t.position=x.read?x.packed:x.start;
 var itemModel=Pack(id,Vector3.zero).transform;itemModel.SetParent(t,false);itemModel.localPosition=Vector3.down*size.y*.5f;Dress(itemModel.gameObject,id);itemModel.localRotation=Quaternion.Euler(0,180,0);
 var box=obj.AddComponent<BoxCollider>();box.size=size+new Vector3(.018f,.012f,.016f);
 var rb=obj.AddComponent<Rigidbody>();rb.isKinematic=true;rb.mass=goods[id].weight;
 x.barcode=Group("Код "+goods[id].barcode,Vector3.back*(size.z*.5f+.003f),t);
 x.barcode.localRotation=Quaternion.Euler(0,180,0);
 Block("Этикетка",new(0,0,.001f),new(.098f,.067f,.002f),"fffcef",false,x.barcode);
 var label=Block("Code 39",new(0,.005f,.003f),new(.093f,.043f,.001f),"ffffff",false,x.barcode);
 label.GetComponent<Renderer>().sharedMaterial=Stripe(id);
 Label(goods[id].barcode,new(0,-.022f,.005f),.008f,"131516",180,x.barcode);
 Label(goods[id].title,new(0,size.y*.211f,-size.z*.5f-.004f),.013f,"fff7ec",0,t);
 }
 Physics.SyncTransforms();RefreshDisplay();
 }
 int Subtotal(){int v=0;foreach(var x in belt)if(x.read)v+=d.price[x.product];return v;}
 void RefreshDisplay(){totalScreen.text=owner.scanned+" / "+belt.Count+"    "+Money(Subtotal());}
 void OpenLane(){
 RefillBelt();foreach(var x in belt)if(!x.read)x.transform.position=x.start;Physics.SyncTransforms();Show("Сканер");scanning=true;
 storedEye=eye.transform.localPosition;storedRot=eye.transform.localRotation;storedFov=eye.fieldOfView;
 eye.transform.SetPositionAndRotation(new(-5,1.794f,2.52f),Quaternion.Euler(27,0,0));eye.fieldOfView=61;
 cargo.gameObject.SetActive(false);hands.localPosition=Vector3.zero;
 }
 void LeaveLane(){
 scanning=false;Release();eye.transform.localPosition=storedEye;eye.transform.localRotation=storedRot;eye.fieldOfView=storedFov;
 cargo.gameObject.SetActive(true);hands.localPosition=new(0,-.083f,0);RestPose();
 }
 void PickUp(BeltProduct x){if(!x||x.read||picked)return;picked=x;turns=0;readTime=0;Fx("foil",lens,.38f);}
 void Release(){
 if(picked){picked.transform.SetPositionAndRotation(picked.start,Quaternion.identity);picked=null;}
 readTime=0;turns=0;
 }
 void TestRead(float seconds){
 if(!picked||picked.read||owner==null||owner.phase!=0||owner.trouble==1||owner.trouble==2||!Live(2))return;
 if(!picked.Aligned(lens)){readTime=0;return;}
 readTime+=seconds;
 if(readTime<(d.upgrades[3]?.045f:.155f))return;
 int idx=picked.slot,n=owner.scanned;
 (owner.basket[n],owner.basket[idx])=(owner.basket[idx],owner.basket[n]);
 if(owner.lotDates!=null&&owner.lotDates.Count==belt.Count)(owner.lotDates[n],owner.lotDates[idx])=(owner.lotDates[idx],owner.lotDates[n]);
 var other=belt.Find(x=>x.slot==n);other.slot=idx;picked.slot=n;
 picked.read=true;owner.scanned++;picked=null;readTime=0;beepUntil=Time.unscaledTime+.39f;
 Tone(1270,.109f,.55f,lens);RefreshDisplay();
 if(owner.scanned==belt.Count)owner.phase=1;
 }
 BeltProduct ItemAt(Ray ray){
 return Physics.Raycast(ray,out var hit,4,1<<2)?hit.collider.GetComponent<BeltProduct>():null;
 }
 Vector3 DragPoint(Ray ray){
 var plane=new Plane(Vector3.up,lens);
 if(!plane.Raycast(ray,out float dist))return picked.transform.position;
 var p=ray.GetPoint(dist);
 return new Vector3(Mathf.Clamp(p.x,-5.24f,-4.05f),1.214f,Mathf.Clamp(p.z,3.32f,3.78f));
 }
 void ScanTick(){
 if(Front!=owner||owner==null){Show("");return;}
 float step=Mathf.Min(Time.unscaledDeltaTime,.07f);
 var ray=eye.ScreenPointToRay(m.position.ReadValue());hover=ItemAt(ray);
 if(owner.phase==0){
 if(!picked&&m.leftButton.wasPressedThisFrame&&hover)PickUp(hover);
 if(picked){
 if(k.rKey.wasPressedThisFrame||m.rightButton.wasPressedThisFrame)turns=(turns+1)%4;
 {
 var target=DragPoint(ray);
 var t=picked.transform;t.position=Vector3.MoveTowards(t.position,target,step*(3.25f-.62f*goods[picked.product].weight));
 t.rotation=Quaternion.RotateTowards(t.rotation,Quaternion.Euler(-90*turns,0,0),step*460);
 }
 TestRead(step);
 if(m.leftButton.wasReleasedThisFrame||k.gKey.wasPressedThisFrame)Release();
 }
 }
 foreach(var x in belt)if(x.read){
 x.transform.position=Vector3.MoveTowards(x.transform.position,x.packed,step*2.2f);
 x.transform.rotation=Quaternion.RotateTowards(x.transform.rotation,Quaternion.identity,step*395);
 }
 beam.GetComponent<Renderer>().sharedMaterial=Paint(Time.unscaledTime<beepUntil?"+48fbb3":"+fc2013");
 ScanPose(step);
 if(owner.phase!=0&&Time.unscaledTime>beepUntil)OpenPayment();
 }
 void ScanHud(){
 RectFill(22,22,319,56+34*belt.Count,"071718ed");
 L("КАССА  01     /     "+Money(Subtotal()),39,34,298,22,"77efba");
 int i=0;foreach(var x in belt)L((x.read?"✓  ":"•  ")+goods[x.product].title+"    "+Money(d.price[x.product]),39,73+i++*33,290,17,x.read?"7ee4ae":"fff4df");
 RectFill(211,635,861,61,"09171af0");
 string tip=owner.phase>0?"Считано   •   Переходим к оплате":!picked?"Удерживайте ЛКМ на товаре справа и перенесите его к сканеру":turns!=1?"R или ПКМ   •   Поверните штрихкодом вниз":"Держите товар над красной полосой сканера";
 L(tip,233,652,830,20,"ffdf99");
 if(owner.trouble==1||owner.trouble==2){if(B(owner.trouble==1?"Перезапустить кассу":"Протереть штрихкод",459,528,362))owner.trouble=0;}
 if(CustomerClue(owner)!="")L(CustomerClue(owner),348,53,710,20,"ffad82");
 if(B("Отказать",1090,24,167))Refuse(owner);
 if(B("Выйти  /  Esc",1090,79,167))Show("");
 }
 void Refuse(CustomerData c){
 Voice("refuse"+Hero);
 if(c.type==8&&c.wait>=10)CompleteArc(4);
 if(c.type>=8||c.anomaly==25||c.anomaly==28){d.events++;RefundStock(c);if(d.monster==1&&c.type==8)Clear();}else{d.rep--;RefundStock(c);}
 c.stage=3;Show("");RefillBelt();
 }

}
