using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public partial class GameManager {

 float brushDelay;
 readonly Dictionary<int,AudioClip> rubs=new();
 void Rub(int n,Vector3 p){
 if(!rubs.TryGetValue(n,out var sound)){
 var samples=new float[6615];float filtered=0;var rng=new System.Random(n);
 for(int j=0;j<samples.Length;j++){
 float t=j/22050f;
 float r=(float)rng.NextDouble()*2-1;
 filtered=Mathf.Lerp(filtered,r,n==5?.92f:n==3?.48f:.19f);
 samples[j]=Mathf.Sin(t*10.47f)*(filtered+(n==7?.22f*Mathf.Sin(1550*t):0));
 }
 sound=AudioClip.Create("Трение "+n,samples.Length,1,22050,false);sound.SetData(samples,0);rubs.Add(n,sound);
 }
 var src=Group("Уборка",p).gameObject.AddComponent<AudioSource>();src.clip=sound;src.spatialBlend=.78f;src.volume=.48f*vol[3];src.minDistance=2;src.Play();Destroy(src.gameObject,.35f);
 }
 void Splash(Vector3 p,bool foam){
 var mark=Block(foam?"Пена":"Влажный след",p+normal*.007f,foam?new(.102f,.031f,.095f):new(.39f,.005f,.146f),foam?"cbeff3ad":"51a4bf49",false,null,PrimitiveType.Sphere);
 mark.transform.rotation=Quaternion.LookRotation(Vector3.Cross(toolRight,normal),normal);
 StartCoroutine(Dry(mark,foam?2:6));
 for(int i=0;i<4;i++){
 var nozzle=Tool==5?head.TransformPoint(0,.234f,.09f):p+normal*.036f;
 var droplet=Block("Капля",nozzle,Vector3.one*Random.Range(.01f,.025f),"96d8eaaf",false,null,PrimitiveType.Sphere);
 StartCoroutine(Droplet(droplet,(Tool==5?(p-nozzle)*7+Vector3.up*.71f:normal*.76f)+Random.insideUnitSphere*.82f,Tool==5?.143f:.32f));
 }}
 System.Collections.IEnumerator Dry(GameObject o,float life){
 var scale=o.transform.localScale;
 while(o&&life>0){life-=dt;o.transform.localScale=scale*Mathf.Clamp01(life);yield return null;}if(o)Destroy(o);
 }
 System.Collections.IEnumerator Droplet(GameObject o,Vector3 speed,float span){
 for(float life=0;o&&life<span;life+=dt){
 speed+=Physics.gravity*dt;o.transform.position+=speed*dt;if(o.transform.position.y<.014f)break;yield return null;
 }if(o)Destroy(o);
 }
 void Clean(RaycastHit hit){
 if(Tool==8&&m.leftButton.wasPressedThisFrame){Rinse();return;}
 if(hit.collider.name!="Плитка"&&hit.collider.name!="Витрина")return;
 AimSoil(hit,m.leftButton.isPressed||testing&&testPress);
 }
 void AimSoil(RaycastHit hit,bool press){
 bool wall=hit.collider.name=="Витрина";if(wall&&hit.normal.z<.9f)return;
 float planar=Vector3.ProjectOnPlane(hit.point-P,Vector3.up).magnitude;
 if(planar>2.36f)return;
 float best=float.MaxValue;
 foreach(var s in dirt){
 if(wall!=s.Wall)continue;
 float distance=(s.transform.position-hit.point).sqrMagnitude;
 if(distance<best&&distance<.39f){focus=s;best=distance;}
 }
 if(Tool==0){if(focus)hint="B   Выбрать инструмент";return;}
 if(planar>(pole?1.64f:Tool==5?2.16f:1.16f)){if(focus)hint="Подойдите ближе";return;}
 if(wall&&Tool!=2&&Tool!=5&&Tool!=7){if(focus)hint="B   Выбрать инструмент";return;}
 normal=hit.normal;toolRight=wall?Vector3.left:body.transform.right;
 touching=Tool!=6&&Tool!=8;
 brushPoint=hit.point+normal*(wall?.014f:.013f);
 if(Tool==1&&Wash.wet<=0){hint=water>0?"R   Промыть швабру":"E   Сменить воду у мойки на складе";return;}
 if(focus){
 int knd=focus.data.kind;
 bool allowed=Tool==need[knd]||Tool==5&&(knd==6||knd==8)||Tool==4&&focus.data.swept||Tool==3&&knd==2||Tool==2&&knd==1;
 if(!allowed||Tool==3&&focus.data.swept){hint="B   Подобрать инструмент";return;}
 if(focus.Loose&&Wash.waste>=6&&Tool!=3){hint="Пакет полон • к контейнеру снаружи";return;}
 hint=Tool==5?"ЛКМ   Распылить • B сменить инструмент":Tool==3?"ЛКМ   Смести в кучку":Tool==6||Tool==4?"ЛКМ   Собрать в пакет":"ЛКМ   Ведите по поверхности";
 if((knd==6||knd==8)&&Tool!=5&&focus.data.soap<=0){hint="Сначала нанесите спрей • B";return;}
 }
 if(!press||draw<.7f)return;
 working=true;brushTime+=dt;
 if(focus&&focus.Loose){
 if(best<.19f)StartFreight(Tidy(focus,Tool));else hint="Наведитесь ближе к центру";
 return;
 }
 if(Tool!=1&&Tool!=2&&Tool!=5&&Tool!=7)return;
 brushPoint+=toolRight*((Tool==5?.02f:.048f)*Mathf.Sin(brushTime*15));
 if(Time.time>=brushDelay){Rub(Tool,brushPoint);brushDelay=Time.time+.235f;}
 if(Tool!=7&&Time.time>=fxTime){Splash(brushPoint,Tool!=1);fxTime=Time.time+.105f;}
 if(Tool==1)Wash.wet=Mathf.Max(0,Wash.wet-dt*(d.upgrades[2]?.051f:.083f));
 if(!focus)return;
 Brush(focus,Tool,brushPoint,toolRight,dt);
 }
 void Brush(SoilView s,int n,Vector3 p,Vector3 right,float elapsed){
 float w=n==1?(d.upgrades[2]?.318f:.239f):n==2?.098f:n==5?.244f:.168f;
 float h=n==1?(d.upgrades[2]?.137f:.106f):n==2?.076f:n==5?.244f:.092f;
 int strength=Mathf.CeilToInt((n==2?1220:n==7?1850:1460)*elapsed);
 if(!s.Stroke(p,right,w,h,strength,n==5))return;
 if(n==5){s.data.soap+=elapsed;return;}
 if(s.Fraction<=.035f)CompleteClean(s);
 else if(s.data.kind==6||s.data.kind==8){
 int foam=0;for(int i=1;i<s.pixels.Length;i+=2)foam+=s.pixels[i];
 if(foam<70){s.data.soap=0;hint="B   Снова нанести спрей";}
 }
 }
 System.Collections.IEnumerator Tidy(SoilView s,int n){
 Rub(n,s.transform.position);
 var pieces=new List<Transform>();var from=new List<Vector3>();
 foreach(Transform t in s.transform){pieces.Add(t);from.Add(t.position);}
 var center=s.transform.position;var start=head.position;
 var sack=n==3?null:Model("RefuseSack",eye.transform,new(-.23f,-.591f,.65f));
 if(sack)sack.localScale=Vector3.one*(.68f+Wash.waste*.052f);
 if(n==6)head.gameObject.SetActive(false);
 yield return Tween(n==3?1.16f:.91f,u=>{
 float a=Mathf.SmoothStep(0,1,Mathf.Min(1,u*2.15f));
 if(n==3){
 head.position=center+toolRight*(Mathf.Sin(u*Mathf.PI*4)*.26f*(1-u));
 pole.position=head.position+Vector3.up*.116f;
 Grasp(1,pole.TransformPoint(0,1.22f,0));Grasp(-1,pole.TransformPoint(0,.82f,0));
 }else{
 float lift=Mathf.SmoothStep(0,1,(u-.36f)/.46f);
 head.position=Vector3.Lerp(Vector3.Lerp(start,center,a),sack.position+Vector3.up*.416f,lift);
 head.rotation=body.transform.rotation*Quaternion.Euler(0,0,Mathf.Clamp01((u-.72f)*4)*85);
 Grasp(-1,sack.TransformPoint(0,.386f,0));Grasp(1,n==6?head.position:head.TransformPoint(0,.08f,-.24f));
 }
 for(int i=0;i<pieces.Count;i++){
 Vector3 offset=(from[i]-center)*(n==3?.18f:.63f);
 var end=n==3?center+offset:head.position+offset+Vector3.up*.019f;
 if(n!=3)end=Vector3.Lerp(end,sack.position+Vector3.up*.18f,Mathf.Clamp01((u-.74f)/.26f));
 pieces[i].position=Vector3.Lerp(from[i],end,n==3?u:a);
 }
 });
 if(n==3){s.data.swept=true;Say("Собрано в кучку • B взять совок",2);}
 else{Destroy(sack.gameObject);Wash.waste++;CompleteClean(s);Joy();}
 }

}
