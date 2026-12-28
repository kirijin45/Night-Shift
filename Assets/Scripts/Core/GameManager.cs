using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public partial class GameManager:MonoBehaviour {
 public ProductData[] goods;
 public RuntimeAnimatorController walk;
 public Material surface,glow,glass;
 public static GameManager Main;
 RunData d=new();
 public string screen="Ночная смена";
 string message="",back=""; float notice;
 public int slot=1;
 public bool testing;
 float dt=>Time.deltaTime;
 Keyboard k=>Keyboard.current;
 Mouse m=>Mouse.current;
 Vector3 P=>body.transform.position;
 string Clock {get{int n=(1320+(int)((effect==9?2*N.start-d.elapsed:d.elapsed)/3))%1440;return $"{n/60:00}:{n%60:00}";}}
 string Money(int cents)=>"$"+(cents*.01f).ToString("F2");
 void Say(string s,float duration=4){message=s;notice=duration;}
 void Show(string name){if(onPhone&&name!="На линии"&&name!="Телефон"){StartCoroutine(HangUp(name));return;}PageSound(name);if(name=="Финал")StageDawn();else if(finale)RemoveDawn();if(stationed)LeaveOffice();if(paying&&name!="Касса")LeavePayment();if(scanning&&name!="Сканер")LeaveLane();screen=name;bool play=name=="";Cursor.lockState=play?CursorLockMode.Locked:CursorLockMode.None;Cursor.visible=!play;Time.timeScale=play?1:0;foreach(var a in actors)if(a&&a.isOnNavMesh)a.isStopped=!play;}
 void Awake(){
 Main=this;express=PlayerPrefs.GetInt("quick",1)==1;softScare=PlayerPrefs.GetInt("soft",0)==1;Application.targetFrameRate=60;LoadStudio();
 LoadOptions();Build();CreatePlayer();gameObject.AddComponent<Atmosphere>().Setup(eye);SoundSetup();SetupCams();InitEffects();MakeMirror();Show(screen);
 }
 public void Begin(bool peaceful,bool load=false){
 notice=0;d=load?Read():new RunData{calm=peaceful,difficulty=level,endless=free};
 if(!load){
 for(int i=0;i<113;i++){d.stock[i]=4;d.price[i]=goods[i].price;d.expires[i]=1+goods[i].life;}
 for(int j=0;j<8;j++)d.bag[j<4?j:j+1]=j+1;
 d.janitor=new();
 foreach(int kind in new[]{0,1,2,6})Wash.stains.Add(new SoilData{kind=kind,point=spillSites[kind]});
 }
 ResetWorld();RememberStart();proposed=-1;Show(load?(S.final?"Финал":S.settled?"Выбор":""):"Инструктаж");
 }
 void ResetWorld(){
 dayOrder.Clear();requestStock=false;dayCost=0;
 DockPhone();EndJump();stamina=100;flashUntil=0;SoundReset();ResetTerminal();hint="";ResetStory();ResetNight();ApplyUpgrades();
 foreach(var a in actors)if(a)Destroy(a.gameObject);actors.Clear();
 foreach(var person in d.people)Spawn(person);
 if(beast)Destroy(beast.gameObject);beast=null;hunter=null;if(d.monster>=0){float age=N.phase,remain=d.attack;int step=N.step;Hunt(d.monster,d.lastMonster);N.phase=age;N.step=step;d.attack=remain;}
 InitFacings();RefreshDirt();Teleport(d.position);spawnIn=2;nextStep=0;selected=4;carrying=-1;flash.enabled=false;Joy();RestoreDeliveries();RefillBelt();UpdateLights();
 }
 void OnDestroy(){if(puddleRT)puddleRT.Release();if(cloudBank)Destroy(cloudBank);if(damp)Destroy(damp);if(terrazzoFilm)Destroy(terrazzoFilm);if(storeFilm)Destroy(storeFilm);foreach(var glow in litSurfaces)if(glow.material)Destroy(glow.material);if(reflection)reflection.Release();if(mirrorMat)Destroy(mirrorMat);if(raw)raw.Release();if(rt)rt.Release();if(filterCam)Destroy(filterCam);if(photoTex)Destroy(photoTex);if(shotTex)Destroy(shotTex);Time.timeScale=1;NavMesh.RemoveAllNavMeshData();}
 void Update(){
 if(runningRoute){RouteFrame();return;}if(stillView)return;PaceKeys();JumpTick();MixTick();BellTick();if(puddleCam)puddleCam.enabled=false;if(lifting||fastSale)return;
 if(mirrorEye)mirrorEye.enabled=false;
 if(screen=="Финал"){DawnView();return;}
 if(freightBusy)return;
 if(screen=="Ночная смена"){TitleView();return;}
 if(k==null||m==null)return;
 if(stationed){
 notice-=dt;d.elapsed+=dt*ClockSpeed;Incoming();DeliveryTick(dt);CleaningTick();OfficeTick();
 if(screen!="")return;
 Traffic();Haunt();RefillBelt();UpdateLights();AudioTick();
 if(d.elapsed>=1440&&screen=="")Finish();return;
 }
 if(paying){if(k.escapeKey.wasPressedThisFrame)ClosePayment();else PayTick();return;}
 if(k.escapeKey.wasPressedThisFrame&&screen=="Повтор смены"){Show("Итоги");return;}
 if(k.escapeKey.wasPressedThisFrame&&screen!="Итоги"&&screen!="Финал"&&screen!="Выбор"){Show(screen==""?"Пауза":screen=="Настройки"||screen=="Авторы"||screen=="Достижения"?back:"");return;}
 if(screen!=""){CallKeys();if(scanning)ScanTick();return;}
 notice-=dt;d.elapsed+=dt*ClockSpeed;
 Incoming();DeliveryTick(dt);CleaningTick();MovePlayer();Interact();if(screen!=""||freightBusy||stationed||fastSale)return;AnimateHands();Traffic();Haunt();RefillBelt();UpdateLights();AudioTick();
 if(d.elapsed>=1440&&screen=="")Finish();
 }
}
