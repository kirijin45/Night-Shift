using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public partial class GameManager {

 Transform ghost;
 int ghostSKU=-1;
 Material validGhost,invalidGhost;
 readonly Dictionary<Collider,int> rackIndex=new();
 Transform[] coolerDoor=new Transform[9];
 int targetRack=-1,targetProduct=-1,targetGap=-1;
 bool CanStock(int sku,int slot){
 return heldCase&&Parcel.open&&Parcel.count>0&&Parcel.expiry>d.night&&sku==carrying&&FreeFacing(sku,slot)&&(sku<90||Live(1));
 }
 void HideGhost(){if(ghost)ghost.gameObject.SetActive(false);}
 void ShowGhost(int id,int slot,bool valid){
 if(ghostSKU!=carrying||!ghost){
 if(ghost)Destroy(ghost.gameObject);
 ghost=Pack(carrying,Vector3.zero).transform;ghostSKU=carrying;
 if(!validGhost){validGhost=Paint("49f29a9b");invalidGhost=Paint("ff493eae");}
 }
 ghost.gameObject.SetActive(true);
 ghost.position=packs[id,slot].transform.position+(FreeFacing(id,slot)?Vector3.zero:Vector3.back*.118f);
 foreach(var r in ghost.GetComponentsInChildren<Renderer>()){
 var mats=r.sharedMaterials;
 for(int j=0;j<mats.Length;j++)mats[j]=valid?validGhost:invalidGhost;
 r.sharedMaterials=mats;r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
 }
 }
 void AimRack(){
 targetRack=targetProduct=targetGap=-1;
 if(!Physics.Raycast(eye.transform.position,eye.transform.forward,out var hit,2.38f,FreightMask))return;
 if(!rackIndex.TryGetValue(hit.collider,out var r)||hit.normal.z>-.85f)return;
 targetRack=r;targetProduct=FacingProduct(r,hit.point);targetGap=PointedSlot(targetProduct,hit.point.x);
 }
 void MoveCoolers(){
 for(int i=0;i<9;i++){
 var pivot=coolerDoor[i];
 bool open=effect==6&&N.affectedRack==i||targetRack==i+10&&carrying>=90&&Live(1);
 if(!open)foreach(var a in actors)if(a&&a.GetComponent<ShopperRig>().rack==i+10){open=true;break;}
 pivot.localRotation=Quaternion.RotateTowards(pivot.localRotation,Quaternion.Euler(0,open?96:0,0),dt*210);
 }
 }
 void FreightInput(){
 if(testing&&cutting)return;AimRack();MoveCoolers();HideGhost();hint="";
 if(k.gKey.wasPressedThisFrame){if(knife)knife.gameObject.SetActive(false);cutting=false;if(slice>0){heldCase.tape.localScale=tapeScale;heldCase.tape.localPosition=new(0,.36f,0);slice=0;}SetDown();return;}
 if(!Parcel.open){
 if(m.leftButton.isPressed){if(slice==0)tapeScale=heldCase.tape.localScale;CutTape(dt*.98f);}
 else{
 cutting=false;if(knife)knife.gameObject.SetActive(false);
 heldCase.transform.localRotation=BoxTilt;heldCase.transform.localPosition=CarryPos;
 }
 hint=slice>0?"ЛКМ   Разрезать ленту  "+(int)(slice*100)+"%":"Удерживайте ЛКМ   •   Вскрыть коробку";
 return;
 }
 if(unitHeld){
 if(k.rKey.isPressed)inspectYaw+=dt*127;
 handProduct.localPosition=Vector3.Lerp(handProduct.localPosition,m.rightButton.isPressed?new(.088f,-.133f,.396f):GripPos,dt*11);
 handProduct.localRotation=Quaternion.Euler(0,inspectYaw,0);
 }
 bool aim=targetRack>=0;
 if(aim){
 bool allowed=CanStock(targetProduct,targetGap);
 ShowGhost(targetProduct,targetGap,allowed);
 hint=targetProduct!=carrying?"Не та секция • нужна "+LocationName(carrying):carrying>=90&&!Live(1)?"Нет питания холодильника":!allowed?"Место занято • выберите свободное":unitHeld?"ЛКМ   Поставить товар":"E   Взять товар     V   Заполнить";
 if(m.leftButton.wasPressedThisFrame&&unitHeld){
 if(allowed)StartFreight(StockSequence(targetGap,false));
 else Tone(123,.19f,.32f,P);
 return;
 }
 if(k.vKey.wasPressedThisFrame&&targetProduct==carrying){
 int gap=FirstGap(carrying);
 if(CanStock(carrying,gap))StartFreight(StockSequence(gap,true));else Say(gap<0?"Секция заполнена":"Проверьте питание холодильника");
 return;
 }
 }else hint=unitHeld?"Наведитесь на "+LocationName(carrying):"E   Достать товар     G   Поставить коробку";
 if(k.eKey.wasPressedThisFrame&&!unitHeld)StartFreight(Extract());
 }
 string LocationName(int id){
 int r=Rack(id),n=id-First(r);
 return "№ "+(r+1).ToString("00")+"  /  ряд "+(1+(r<10?n/3:n))+(r<10?"  /  "+new[]{"слева","центр","справа"}[n%3]:"");
 }
 System.Collections.IEnumerator StockSequence(int slot,bool all){
 int qty=0,id=carrying;
 do{
 if(!CanStock(id,slot))break;
 if(!unitHeld)yield return Extract();
 var from=handProduct.position;var rot=handProduct.rotation;
 var end=packs[id,slot].transform.position;
 yield return Tween(all?.31f:.51f,u=>{
 var entry=end+Vector3.back*.224f;
 var p=u<.72f?Vector3.Lerp(from,entry,u/.72f):Vector3.Lerp(entry,end,(u-.72f)/.28f);
 handProduct.position=p+Vector3.up*(Mathf.Sin(Mathf.PI*u)*.068f);
 handProduct.rotation=Quaternion.Slerp(rot,Quaternion.identity,Mathf.Min(1,u*2));GripPack();
 });
 d.facingExpiry[Slot(id,slot)]=Parcel.expiry;d.orders[id]--;Parcel.count--;d.restocked++;qty++;
 Recount(id);Tone(222,.106f,.27f,end);Destroy(handProduct.gameObject);unitHeld=false;
 if(Parcel.count==0){
 var v=heldCase;d.freight.Remove(Parcel);boxes.Remove(v);
 yield return Tween(.35f,u=>{v.transform.localPosition=SidePos+Vector3.down*u*.55f;Support(-1);});
 Destroy(v.gameObject);FreeHands();break;
 }
 heldCase.Refresh(goods[id].title,Rack(id));heldCase.rb.mass=.35f+Parcel.count*goods[id].weight;
 yield return Tween(.16f,u=>{heldCase.transform.localPosition=Vector3.Lerp(SidePos,CarryPos,u);Support(1);Support(-1);});
 slot=FirstGap(id);
 }while(all&&slot>=0);
 if(qty>0){item=id;Say("Выставлено "+qty+"   •   "+goods[id].title+"   •   "+Money(d.price[id])+"    [P] Цена",5);}
 }
 void FreightHud(){
 if(heldCase){
 RectFill(22,514,412,109,"0b191bea");
 L(goods[carrying].title+"   × "+Parcel.count+"     "+Money(d.price[carrying]),39,524,390,21,"ffda87");
 L(LocationName(carrying)+"     до смены "+Parcel.expiry,39,558,390,16);
 L(unitHeld?"R поворот  •  ПКМ осмотр  •  G вернуть":Parcel.open?"V заполнить  •  G поставить  •  P цена":"ЛКМ вскрыть   •   G поставить",39,589,395,16,"88e9c7");
 if(cutting)RectFill(22,620,412*slice,4,"efb547");
 }else if(d.freight.Count>0){
 int ready=d.freight.FindAll(b=>b.Arrived&&!b.received).Count;
 var transit=d.freight.Find(b=>!b.Arrived);
 RectFill(27,128,342,36,"081315cb");
 L(ready>0?"Склад • к приёмке "+ready+" кор.":transit!=null?"Поставка через "+Mathf.CeilToInt(transit.seconds)+" с":"Разгружено • "+d.freight.Count+" кор.",43,134,321,17,"f8d78c");
 }
 }

}
