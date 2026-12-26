using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public partial class GameManager {

 OfficeData OS=>d.office;
 bool stationed,closeScreen;
 float monitorZoom;
 Transform mouseUnit,buttonL,buttonR;
 readonly List<Transform> keycaps=new();
 readonly List<Vector3> keyRest=new();
 Vector3 mouseRest=new(6.41f,.913f,20.866f);
 Vector3 panelOrigin=new(6,1.51f,21.16f);
 Vector3 startEye,saveLocal;
 Quaternion startLook,saveLook;
 float saveField,enterTime,pressMouse,pressKey;
 int keyNum;
 bool secondary;
 Vector2 pointer;
 void BuildDesk(){
 var table=Prop("Компьютер",6,.45f,21,3,.9f,1.14f,"65422a",Desktop);
 table.GetComponent<Renderer>().enabled=false;Model("OfficeDesk",null,new(6,0,21));
 var panel=Prop("Рабочий стол",6,1.51f,21.224f,1.41f,.84f,.12f,"1c2727",Desktop);
 panel.GetComponent<Renderer>().enabled=false;
 Model("MonitorFrame",null,panelOrigin+Vector3.forward*.011f);
 Model("DeskPC",null,new(6.992f,.901f,21.087f));
 Model("DeskSpeaker",null,new(5.186f,.9f,21.119f));
 Model("DeskSpeaker",null,new(6.784f,.9f,21.119f));
 var kb=new Vector3(5.914f,.901f,20.868f);
 Model("KeyBoardBase",null,kb);
 string[] rows={"1234567890-=","QWERTYUIOP[]","ASDFGHJKL;'↵","ZXCVBNM,./↑?"};
 for(int row=0;row<5;row++)for(int col=0;col<15;col++){
 if(row==4&&col>=4&&col<=8)continue;
 var p=kb+new Vector3((col-7)*.036f,.034f,(2-row)*.037f);
 bool space=row==4&&col==3;if(space)p.x+=.09f;
 var key=Model("OfficeKey",null,p);if(space)key.localScale=new(6.04f,1,1);
 keycaps.Add(key);keyRest.Add(p);
 var letter=space?"ПРОБЕЛ":row<4&&col<12?rows[row][col].ToString():col==14?"•":"—";
 var l=Label(letter,new(0,.0159f,0),.014f,col==14?"ffc164":"c9dbdf",0,key);
 l.transform.localEulerAngles=new(90,0,0);if(space)l.transform.localScale=new(.167f,1,1);
 }
 Model("MousePad",null,new(6.416f,.901f,20.866f));
 mouseUnit=Model("PointerBase",null,mouseRest);
 buttonL=Model("ClickPlate",mouseUnit,new(-.019f,.044f,.032f));
 buttonR=Model("ClickPlate",mouseUnit,new(.019f,.044f,.032f));
 BuildDisplay();
 }
 void OpenOffice(){
 if(!Live(3)){Say("Нет питания • проверьте щиток");return;}
 if(heldCase||stationed)return;
 startEye=eye.transform.position;startLook=eye.transform.rotation;saveLocal=eye.transform.localPosition;saveLook=eye.transform.localRotation;saveField=eye.fieldOfView;
 velocity=Vector3.zero;stationed=true;closeScreen=false;monitorZoom=0;enterTime=0;pressMouse=pressKey=0;hint="";notice=0;
 cargo.gameObject.SetActive(false);hands.localPosition=Vector3.zero;
 Cursor.lockState=CursorLockMode.None;Cursor.visible=true;
 cam=0;nightVision=false;zoomLevel=0;Navigate(0);Tone(483,.07f,.18f,P);
 }
 void LeaveOffice(){
 if(!stationed)return;
 if(reading)Silence();stationed=false;StopFeed();eye.transform.localPosition=saveLocal;eye.transform.localRotation=saveLook;eye.fieldOfView=saveField;
 mouseUnit.position=mouseRest;buttonL.localPosition=new(-.019f,.044f,.032f);buttonR.localPosition=new(.019f,.044f,.032f);
 keycaps[keyNum].position=keyRest[keyNum];RestPose();Joy();
 Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;Standby();
 }
 void DeskPose(){
 enterTime+=dt;
 float a=Mathf.SmoothStep(0,1,enterTime/.55f);
 monitorZoom=Mathf.MoveTowards(monitorZoom,closeScreen?1:0,dt*4);
 float magnify=Mathf.SmoothStep(0,1,monitorZoom);
 eye.transform.SetPositionAndRotation(Vector3.Lerp(startEye,new(6,1.39f,19.83f),a),Quaternion.Slerp(startLook,Quaternion.Euler(Mathf.Lerp(3.9f,-5.1f,magnify),0,0),a));
 float view=Mathf.Lerp(53,34,magnify);
 eye.fieldOfView=Mathf.Lerp(saveField,Mathf.Max(view,2*Mathf.Atan(.72f/(1.33f*eye.aspect))*Mathf.Rad2Deg+1),a);
 hands.localPosition=Vector3.zero;hands.localRotation=Quaternion.identity;
 pressMouse=Mathf.Max(pressMouse>.5f?.5f:0,pressMouse-dt*5.7f);pressKey=Mathf.Max(pressKey>.5f?.5f:0,pressKey-dt*4.2f);
 float click=Mathf.Sin(pressMouse*Mathf.PI),tap=Mathf.Sin(pressKey*Mathf.PI);
 Vector3 pos=mouseRest+new Vector3(Mathf.Clamp(pointer.x/1440-.5f,-.5f,.5f)*.219f,0,Mathf.Clamp(.5f-pointer.y/810,-.5f,.5f)*.124f);
 mouseUnit.position=Vector3.Lerp(mouseUnit.position,pos,1-Mathf.Exp(-dt*21));
 buttonL.localPosition=new(-.019f,.044f-(secondary?0:.006f*click),.032f);
 buttonR.localPosition=new(.019f,.044f-(secondary?.006f*click:0),.032f);
 keycaps[keyNum].position=keyRest[keyNum]-Vector3.up*(tap*.009f);
 float travel=Mathf.SmoothStep(0,1,Mathf.Min(1,Mathf.Min(pressKey,1-pressKey)*3.6f));
 var keyPoint=Vector3.Lerp(keyRest[34],keycaps[keyNum].position,travel);
 for(int h=0;h<2;h++){
 int side=h*2-1;
 Vector3 tip=h==0?keyPoint+Vector3.up*(.026f+.009f*(1-tap)):buttonL.position+Vector3.up*.015f;
 var rot=Quaternion.Euler(88,-side*3,side*2);
 Pose(h,hands.InverseTransformPoint(tip+Vector3.up*.048f-Vector3.forward*.18f),Quaternion.Inverse(hands.rotation)*rot,.42f,dt);
 for(int j=0;j<4;j++){
 float push=h==0?(j==0?tap:0):j==(secondary?1:0)?click:0;
 for(int bone=0;bone<3;bone++){
 float angle=bone==0?15+push*10:bone==1?21+push*4:12;
 knuckles[h,j,bone].localRotation=Quaternion.Euler(angle,0,bone==0?(1.5f-j)*3:0);
 }
 }
 var thumb=knuckles[h,4,0];
 thumb.localRotation=Quaternion.Euler(h==0?25:32,0,h==0?43:32);
 knuckles[h,4,1].localRotation=Quaternion.Euler(12,0,-18);
 knuckles[h,4,2].localRotation=Quaternion.Euler(6,0,-12);
 var padPoint=knuckles[h,0,2].TransformPoint(0,.023f,0);
 wrists[h].position+=(tip-padPoint)*a;
 }
 }
 void KeyFeedback(int n){
 keycaps[keyNum].position=keyRest[keyNum];keyNum=Mathf.Clamp(n,0,keycaps.Count-1);pressKey=1;Tone(253,.065f,.13f,P);
 }
 void OfficeTick(){
 if(!Live(3)||Vector3.Distance(P,new(6,0,20))>4.4f){LeaveOffice();Say("Сеанс прерван");return;}
 if(!testing&&k.escapeKey.wasPressedThisFrame){LeaveOffice();return;}
 DeskPose();
 if(enterTime<.55f)return;
 if(!testing){
 if(RectTransformUtility.ScreenPointToLocalPointInRectangle(display,m.position.ReadValue(),eye,out var point))pointer=new(point.x+720,405-point.y);
 if(k.fKey.wasPressedThisFrame){closeScreen=!closeScreen;KeyFeedback(33);}
 if(k.backspaceKey.wasPressedThisFrame){KeyFeedback(14);Navigate(0);}
 for(int i=0;i<10;i++)if(k[i==9?Key.Digit0:(Key)((int)Key.Digit1+i)].wasPressedThisFrame){
 KeyFeedback(i);if(app==5)Tune(i);else Navigate(i+1);
 }
 if(k.f12Key.wasPressedThisFrame){KeyFeedback(11);Navigate(11);}
 if(k.leftArrowKey.wasPressedThisFrame||k.rightArrowKey.wasPressedThisFrame||m.scroll.y.ReadValue()!=0){
 int offset=k.leftArrowKey.wasPressedThisFrame||m.scroll.y.ReadValue()>0?-1:1;
 KeyFeedback(offset>0?59:57);PageBy(offset);
 }
 if(k.spaceKey.wasPressedThisFrame){KeyFeedback(63);if(app==5)Snap();else if(app==11)Radio();}
 if(m.leftButton.wasPressedThisFrame||m.rightButton.wasPressedThisFrame){
 secondary=m.rightButton.wasPressedThisFrame;pressMouse=1;Tone(392,.048f,.126f,P);
 if(secondary)Navigate(0);else ClickDisplay(pointer);
 }
 }
 if(!stationed)return;
 CameraTick();
 if(Time.time>=paintAt||pointer!=lastPointer)PaintOffice();
 }

}
