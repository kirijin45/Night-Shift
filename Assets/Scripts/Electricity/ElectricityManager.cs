using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public partial class GameManager {

 string[] circuits={"Зал","Холод","Касса","Склад","Улица","Камеры","Подвал","Двери"};
 bool Live(int i)=>!d.blackout&&d.zones[i];
 float adaptation;
 void Power(){if(d.fuel<5){if(d.bank<5000){Say("Нет топлива");return;}d.bank-=5000;d.fuel=100;}Fx("crackle",new(-2,1,21),.34f);d.fuel-=5;d.blackout=false;Solve(2);d.awards[4]=true;Say("Питание восстановлено");}
 void UpdateLights(){
 if(d.blackout&&d.upgrades[9]&&d.fuel>=5)Power();
 ClimateTick();
 flash.intensity=d.upgrades[1]?115:55;
 if(display&&display.gameObject.activeSelf!=Live(3))display.gameObject.SetActive(Live(3));
 bool open=!N.slam&&!d.locked&&Live(7)&&(d.monster==4||(Mathf.Abs(P.z)<3||actors.Exists(a=>a&&Mathf.Abs(a.transform.position.z)<3)));
 DoorAudio(open);for(int i=0;i<2;i++){var t=doors[i];t.position=Vector3.MoveTowards(t.position,new((i*2-1)*(open?2.16f:.75f),1.6f,0),Time.unscaledDeltaTime*4);t.GetComponent<Collider>().enabled=!open;}

 }
 void Tea(){if(d.wallet>=200){d.wallet-=200;d.fear=Mathf.Max(0,d.fear-28);Fx("steam",new(4,1,1));Say("Горячий кофе");}else Say("Нужно $2");}
 void Radio(){d.radio=!d.radio;if(!d.radio)Solve(10);}
 void Desktop(){OpenOffice();}

}
