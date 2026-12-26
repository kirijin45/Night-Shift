using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public partial class GameManager {

 void Cellar(){
 Block("Подвал",new(0,-10.1f,10),new(12,.2f,20),"453f3b",true);
 Block("Свод",new(0,-7,10),new(12,.3f,20),"353739",true);
 foreach(int s in new[]{-1,1}){
 Block("Бетон",new(s*6,-8.5f,10),new(.2f,3,20),"564d43",true);
 Block("Бетон",new(0,-8.5f,10+s*10),new(12,3,.2f),"564d43",true);
 for(int j=0;j<3;j++)Block("Труба",new(s*5,-7.55f-j*.4f,10),new(.36f,10,.36f),"954b33",false,null,PrimitiveType.Cylinder).transform.localEulerAngles=new(90,0,0);
 Block("Коридор",new(s*2,-8.5f,10+s*4),new(8,3,.4f),"494241",true);
 Lamp(new(0,-7.7f,10+s*7),"ff5933",6,8,6);
 }
 Prop("Подняться",0,-9,1,2,2,.33f,"a07546",()=>{if(N.slam){Say("Дверь заперта");return;}d.inside=false;Teleport(new(-4,.12f,19));});
 Note(4,new(0,-9,10));Note(5,new(3,-9,18));
 Cabinet();
 }
 void Outside(){
 for(int i=0;i<3;i++)Bin(i);
 foreach(int s in new[]{-1,1}){
 Block("Опора",new(15+s*2,1.4f,-18),new(.13f,2.8f,.14f),"869192",true);
 Block("Сруб",new(16+s*3,1.5f,-44),new(.4f,3,6),"543932",true);
 }
 Block("Остановка",new(15,2.8f,-18),new(5,.18f,2),"325052",true);
 Block("Крыша",new(16,3,-44),new(7,.25f,7),"372522",true);
 Block("Сруб",new(16,1.5f,-47),new(6,3,.3f),"543932",true);
 Exhibit("RelayKey","Медный ключ",new(16,1,-45),()=>{d.key=true;keyPiece.gameObject.SetActive(false);Say("Ключ от щита в подвале");});
 Note(2,new(15,1,-18));Note(3,new(17,1,-44));
 skyGhost=Person(9,new(4,0,-6));skyGhost.gameObject.SetActive(false);
 }

}
