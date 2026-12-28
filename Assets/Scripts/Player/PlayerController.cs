using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public partial class GameManager {

 CharacterController body;Camera eye;Light flash;
 float sensitivity,fov,bob,stamina=100,vertical,nextStep,swing;
 Vector3 velocity;Transform hands;TextMesh watch;
 int selected;string hint="";
 string[] toolsNames={"Руки","Швабра","Губка","Веник","Совок","Спрей","Пакет","Пылесос","Ведро"};
 void CreatePlayer(){
 body=Group("Кассир",new(0,.1f,0)).gameObject.AddComponent<CharacterController>();body.gameObject.layer=3;body.radius=.29f;body.height=1.8f;body.center=Vector3.up*.9f;
 eye=Group("Камера",Vector3.zero,body.transform).gameObject.AddComponent<Camera>();eye.tag="MainCamera";eye.nearClipPlane=.035f;eye.clearFlags=CameraClearFlags.Skybox;eye.backgroundColor=Hue("142334");eye.gameObject.AddComponent<AudioListener>();
 flash=Group("Фонарь",Vector3.zero,eye.transform).gameObject.AddComponent<Light>();flash.type=LightType.Spot;flash.spotAngle=52;flash.range=22;flash.intensity=55;flash.enabled=false;flash.innerSpotAngle=24;flash.shadows=LightShadows.Soft;flash.shadowNearPlane=.19f;flash.shadowBias=.05f;flash.shadowNormalBias=.25f;
 hands=Group("Руки",Vector3.zero,eye.transform);
 MakeHands();FogScreen();
 cargo=Group("Груз",Vector3.zero,hands);
 }
 void TitleView(){
 body.enabled=false;body.transform.SetPositionAndRotation(new Vector3(-5,1.58f,-14),Quaternion.identity);
 eye.transform.localPosition=Vector3.zero;eye.transform.LookAt(new Vector3(-3.2f,2.4f,0));eye.fieldOfView=55;hands.gameObject.SetActive(false);
 sign.gameObject.SetActive(Mathf.Sin(Time.unscaledTime*13)>-.95f);
 skyGhost.gameObject.SetActive(Time.unscaledTime%18>15);UpdateLights();
 }
 void Teleport(Vector3 p){
 ResetShelter(p);
 body.enabled=false;body.transform.position=p;body.enabled=true;hands.gameObject.SetActive(true);skyGhost.gameObject.SetActive(false);sign.gameObject.SetActive(true);vertical=0;velocity=Vector3.zero;
 }
 void MovePlayer(){
 if(d.hidden){ShelterView();return;}
 var delta=testing?Vector2.zero:m.delta.ReadValue()*sensitivity;d.yaw+=delta.x;d.pitch=Mathf.Clamp(d.pitch-delta.y,-84,84);
 body.transform.rotation=Quaternion.Euler(0,d.yaw,0);
 bool low=k.leftCtrlKey.isPressed;
 body.height=Mathf.MoveTowards(body.height,low?1:1.8f,dt*4);body.center=Vector3.up*body.height*.5f;
 var dir=new Vector3(k.dKey.ReadValue()-k.aKey.ReadValue(),0,k.wKey.ReadValue()-k.sKey.ReadValue()).normalized;
 bool run=carrying<0&&k.leftShiftKey.isPressed&&!low&&stamina>1&&dir.sqrMagnitude>0;
 stamina=Mathf.Clamp(stamina+dt*(run?-13:8),0,100);
 velocity=Vector3.MoveTowards(velocity,body.transform.TransformDirection(dir)*(low?1.7f:run?5.8f:heldCase?Mathf.Max(1.97f,3.2f-heldCase.rb.mass*.18f):3.2f),dt*16);
 if(body.isGrounded)vertical=k.spaceKey.wasPressedThisFrame&&!low?5:-2;vertical-=dt*16;
 body.Move((velocity+Vector3.up*vertical)*dt);
 if(Mathf.Abs(P.x)>98||Mathf.Abs(P.z)>98||P.y< -12)Teleport(new(-5,.1f,2));
 swing+=velocity.magnitude*dt*3;
 if(velocity.magnitude>1&&(nextStep-=dt)<0){Fx("feet",P,.34f,3,run?1.13f:P.z<0?.84f:.97f);nextStep=run?.29f:.49f;}
 float lean=(k.cKey.ReadValue()-k.zKey.ReadValue());
 eye.transform.localPosition=new(lean*.22f,body.height-.16f+Mathf.Sin(swing)*.022f*bob,0);
 eye.transform.localRotation=Quaternion.Euler(d.pitch,0,-lean*8);
 eye.fieldOfView=fov+(d.fear>80?Mathf.Sin(Time.time*4)*6:0);
 hands.localPosition=new Vector3(0,Mathf.Sin(swing)*.009f-(carrying>=0?.035f:.083f),0)+Random.insideUnitSphere*Mathf.Max(0,d.fear-40)*.00016f;
 watch.text=Clock;
 if(k.fKey.wasPressedThisFrame)flash.enabled=!flash.enabled;
 if(flash.enabled){d.battery=Mathf.Max(0,d.battery-dt*(d.difficulty+1)*.08f);if(d.battery<=0)flash.enabled=false;}
 d.position=P;
 }
 void Joy(){
 cargo.gameObject.SetActive(!heldCase);
 foreach(Transform t in cargo){t.gameObject.SetActive(false);Destroy(t.gameObject);}
 EquipCleaning();
 }
 void Interact(){
 if(d.hidden){hint="E   Выйти из укрытия";if(k.eKey.wasPressedThisFrame)Hide();return;}
 if(Story&&k.jKey.wasPressedThisFrame){Show("Задания");return;}if(k.qKey.wasPressedThisFrame){Advance(1);Show("Правила");}if(k.mKey.wasPressedThisFrame)Show("Карта");if(k.tKey.wasPressedThisFrame){Phone();return;}if(k.tabKey.wasPressedThisFrame)Show("Инвентарь");
 if(screen!="")return;
 if(k.pKey.wasPressedThisFrame){if(heldCase)item=carrying;Show("Цены");return;}
 if(heldCase){FreightInput();return;}
 if(TillKeys())return;
 AimRack();MoveCoolers();
 int old=selected;
 for(int i=0;i<9;i++)if(k[(Key)((int)Key.Digit1+i)].wasPressedThisFrame)selected=i;
 if(m.scroll.y.ReadValue()!=0)selected=(selected+9+(m.scroll.y.ReadValue()>0?1:8))%9;
 if(old!=selected){Joy();toolUntil=Time.time+1.55f;}
 if(k.xKey.wasPressedThisFrame)cargo.gameObject.SetActive(!cargo.gameObject.activeSelf);
 focus=null;touching=false;working=false;
 if(Tool==1&&k.rKey.wasPressedThisFrame){Rinse();return;}
 hint="";
 if(Physics.Raycast(eye.transform.position,eye.transform.forward,out var hit,3.2f,FreightMask)){
 // A shelf behind a pursuing creature should not take focus through its body.
 if(HasThreat&&hit.collider.name=="Стеллаж"&&Vector3.Distance(P,beast.transform.position)<hit.distance&&
    Vector3.Dot(body.transform.forward,(beast.transform.position-P).normalized)>.89f)return;
 var action=hit.collider.GetComponent<IInteractable>();
 if(action!=null){hint="E   "+action.Hint();if(k.eKey.wasPressedThisFrame){gesture=1;action.Use();if(d.hidden||freightBusy||screen!="")return;Joy();Tone(570,.05f,.12f,P);}}
 if(screen=="")Clean(hit);
 }
 if(k.bKey.wasPressedThisFrame&&(focus||guide))SuggestTool(focus?focus:guide);
 }

}
