using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public partial class GameManager {

 GameObject[] fittings=new GameObject[15];
 Vector3 extraEye=new(-8,3,14);
 void Fixtures(){
 for(int i=0;i<15;i++){
 
 Vector3 p=new[]{new Vector3(-2,1.3f,17),new(-2.2f,1.3f,17),new(-2.5f,1.3f,17),new(-5,1.046f,3.858f),extraEye,new(0,3.1f,.14f),new(-6,1.15f,3.69f),new(9.38f,1,14),new(0,3.36f,.25f),new(-3.7f,.5f,21),new(-1.7f,2.1f,.13f),new(1.7f,2,.12f),new(-9,.8f,21),new(9,.68f,3),new(-3.6f,1.12f,3.54f)}[i];
 var size=new[]{new Vector3(.1f,.18f,.1f),new(.12f,.25f,.12f),new(.11f,.2f,.11f),new(.41f,.1f,.34f),new(.28f,.22f,.45f),new(.31f,.18f,.12f),new(.31f,.22f,.23f),new(1,2,1.5f),new(3,.23f,.25f),new(1,1,1),new(.22f,.24f,.2f),new(.2f,2.7f,.2f),new(1.5f,1.6f,2),new(1.3f,1.36f,2),new(.22f,.15f,.12f)}[i];
 fittings[i]=Block(upgrades[i],p,size,i==7?"8aaeb7":i==9||i==12||i==13?"bf7536":"+66e9af");
 fittings[i].SetActive(false);
 }
 for(int j=0;j<5;j++){
 Model("Basket",null,new(2,.35f+j*.124f,1),90).localScale=new(1.37f,1,1.44f);

 }
 Label("СЕТЬ",new(-9.18f,1.71f,18),.2f,"fff5c3",-90);
 for(int j=0;j<3;j++){
 float x=9.51f;
 var freezer=Prop("Морозильник",x,.53f,4+4.5f*j,.72f,1.06f,1.45f,"9abac1",()=>{item=105;Show("Цены");});
 
 Block("Крышка",new(x,1.08f,4+4.5f*j),new(.71f,.05f,1.4f),"345865");
 }
 }
 void ApplyUpgrades(){
 if(lenses[10])lenses[10].transform.GetChild(0).gameObject.SetActive(d.upgrades[4]);
 for(int i=0;i<fittings.Length;i++)fittings[i].SetActive(d.upgrades[i]);
 }

}
