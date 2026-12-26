using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public partial class GameManager {

 // Zero means an empty facing. Non-zero values are exclusive expiry nights.
 int Slot(int id,int slot)=>id*6+slot;
 bool FreeFacing(int id,int slot)=>slot>=0&&slot<6&&d.facingExpiry[Slot(id,slot)]==0;
 int FirstGap(int id){for(int j=0;j<6;j++)if(FreeFacing(id,j))return j;return -1;}
 void Recount(int id){
 int first=int.MaxValue,qty=0;
 for(int j=0;j<6;j++){
 int expiry=d.facingExpiry[Slot(id,j)];bool present=expiry>0;
 if(present){qty++;first=Mathf.Min(first,expiry);}
 packs[id,j].SetActive(present);
 }
 d.stock[id]=qty;d.expires[id]=qty==0?0:first;
 tags[id].text=goods[id].title+"  "+Money(d.price[id]);
 }
 void InitFacings(){
 if(d.facingExpiry==null||d.facingExpiry.Length!=678){
 d.facingExpiry=new int[678];
 for(int i=0;i<113;i++)for(int j=0;j<Mathf.Min(6,d.stock[i]);j++)d.facingExpiry[Slot(i,j)]=Mathf.Max(d.night+1,d.expires[i]);
 }
 RefreshStock();
 }
 int Oldest(int id){
 int expiry=int.MaxValue,chosen=-1;
 for(int j=0;j<6;j++){
 int value=d.facingExpiry[Slot(id,j)];
 if(value>0&&value<expiry){chosen=j;expiry=value;}
 }
 return chosen;
 }
 int RemoveOldest(int id){
 int chosen=Oldest(id);
 if(chosen<0)return 0;
 int expiry=d.facingExpiry[Slot(id,chosen)];
 d.facingExpiry[Slot(id,chosen)]=0;Recount(id);return expiry;
 }
 void EmptyShelf(int id){System.Array.Clear(d.facingExpiry,Slot(id,0),6);Recount(id);}
 void RefundStock(CustomerData c){
 for(int i=0;i<c.basket.Count;i++){
 int id=c.basket[i],gap=FirstGap(id);
 int date=c.lotDates!=null&&c.lotDates.Count>i?c.lotDates[i]:d.night+goods[id].life;
 if(gap>=0){d.facingExpiry[Slot(id,gap)]=date;Recount(id);}
 else AddShipment(id,1,0,0,date);
 }
 }
 void RotateStock(){
 int lost=0;
 for(int i=0;i<678;i++){
 if(d.facingExpiry[i]==0)continue;
 if(i/6>=90&&!Live(1))d.facingExpiry[i]--;
 if(d.facingExpiry[i]<=d.night){d.facingExpiry[i]=0;lost++;}
 }
 foreach(var b in d.freight){
 if(b.Arrived&&b.sku>=90&&!Live(1))b.expiry--;
 if(b.Arrived&&b.expiry<=d.night){lost+=b.count;d.orders[b.sku]-=b.count;b.count=0;}
 }
 d.freight.RemoveAll(b=>b.count==0);
 if(lost>0)Say("Списано по сроку годности • "+lost+" шт.",7);
 }
 int FacingProduct(int r,Vector3 position){
 var v=position-shelves[r];
 int row=Mathf.Clamp(Mathf.FloorToInt((v.y-.32f)/.52f),0,2);
 int col=Mathf.Clamp(Mathf.RoundToInt(v.x/.84f)+1,0,2);
 return Mathf.Min(First(r+1)-1,First(r)+(r<10?row*3+col:row));
 }
 int PointedSlot(int id,float x)=>Mathf.Clamp(Mathf.RoundToInt((x-packs[id,0].transform.position.x)/.13f),0,5);

}
