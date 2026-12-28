using UnityEngine;
using System.Collections.Generic;
public partial class GameManager {

 bool stillView;
 System.Collections.IEnumerator Picture(string name,Vector3 position,Vector3 aim,float lens=56){
 Teleport(position-Vector3.up*1.6f);body.enabled=false;hands.gameObject.SetActive(false);
 eye.transform.position=position;eye.transform.LookAt(aim);eye.fieldOfView=lens;mirrorNext=0;
 for(int f=0;f<10;f++){if(name=="Weather2"&&f==9)flashTime=Time.unscaledTime;ClimateTick();yield return null;}
 ScreenCapture.CaptureScreenshot(name+".png");Debug.Log("PLATE "+name);yield return new WaitForSecondsRealtime(.32f);
 }
 System.Collections.IEnumerator VisualChecks(){
 testing=true;Begin(false);Show("");stillView=true;d.weather=1;wet=1;storm=1;
 Require(studio.ContainsKey("Portrait3")&&studio.ContainsKey("Highway5")&&studio.ContainsKey("Dynamo"),"art packs loaded");
 Require(!damp.shader.name.Contains("Error")&&puddleRT.IsCreated()&&puddleCam,"reflection target");
 Require(finishLib.Count>10&&tubes.Count==16&&crowns.Count>2,"PBR lights trees");
 for(int hand=0;hand<2;hand++){
 var w=wrists[hand];int side=hand*2-1;
 Pose(hand,new(side*.209f,-.12f,.428f),Quaternion.Euler(78,-side*15,0)*Quaternion.AngleAxis(-side*26,Vector3.up),.76f,1);
 var fingertip=w.InverseTransformPoint(knuckles[hand,0,2].TransformPoint(0,.024f,0));
 Require(fingertip.z>.043f&&fingertip.x<0,"inward grip "+hand);
 Require(Vector3.Dot(w.TransformDirection(Vector3.forward),Vector3.left*side)>0,"palm orientation "+hand);
 }
 Require(wraps.Count==113&&labelStock.GetTexture("_BaseMap").width>=2048,"113 labels");
 Teleport(new(-5,.014f,2.41f));body.enabled=false;
 eye.transform.position=new(-5,1.64f,2.41f);eye.transform.LookAt(new Vector3(-5,1.12f,3.92f));eye.fieldOfView=65;
 hands.localPosition=new(0,-.018f,0);RestPose();
 hands.gameObject.SetActive(true);
 for(int j=0;j<8;j++){ClimateTick();yield return null;}
 ScreenCapture.CaptureScreenshot("Hands.png");Debug.Log("PLATE Hands");yield return new WaitForSecondsRealtime(.32f);
 flash.enabled=true;
 for(int k=0;k<14;k++){ClimateTick();yield return null;}
 Require(patrolLight.gameObject.activeInHierarchy&&Vector3.Dot(flash.transform.forward,eye.transform.forward)>.97f&&Vector3.Dot(patrolLight.up,flash.transform.forward)>.999f&&Vector3.Distance(flash.transform.position,patrolLight.TransformPoint(0,.132f,0))<.009f,"flashlight held");
 ScreenCapture.CaptureScreenshot("Flashlight.png");Debug.Log("PLATE Flashlight");yield return new WaitForSecondsRealtime(.32f);
 flash.enabled=false;torchLift=0;RestPose();hands.localPosition=Vector3.zero;
 yield return Picture("MarketRain",new(-6,1.63f,-16),new(0,2.1f,0),55);
 Require(films[0].enabled&&films[1].enabled&&puddleRT.width==512&&damp.shader.isSupported,"wet asphalt and highway");
 Require(cloudBank.width==128&&waterSky.shader.isSupported&&drops!=flakes&&drift&&splashes.main.gravityModifier.constant>0,"clouds wind and precipitation");
 Require(studio.ContainsKey("LampHead")&&studio.ContainsKey("LayBy")&&mastBeacon&&shelfStrips.Count==10,"BlueHour Blender library");
 Require(flickeringTube&&weakBallast&&flickeringTube.gameObject.activeSelf==weakBallast.enabled,"linked ballast");
 Require(flash.shadows==LightShadows.Soft&&RenderSettings.ambientMode==UnityEngine.Rendering.AmbientMode.Trilight,"shadow lighting and ambient");
 Require(pane.shader.isSupported&&coldGlass.GetFloat("_Chilled")==1,"wet and cold glazing");
 yield return Picture("RainWalk",new(-3.9f,.94f,-9.6f),new(-.33f,1.57f,-.2f),62);
 yield return Picture("RainWindow",new(-2.44f,1.58f,1.17f),new(-7,1.02f,-8.4f),66);
 yield return Picture("Threshold",new(6,.99f,-8.6f),new(1.7f,2.2f,0),68);
 d.weather=0;storm=0;wet=0;
 Require(studio.ContainsKey("CrateStack")&&studio.ContainsKey("ClockSteel")&&titleArt&&windowSign.shader.isSupported,"NightWorks assets");
 d.locked=true;SignsTick();Require(windowSign.mainTexture==closedArt,"locked neon");d.locked=false;SignsTick();Require(windowSign.mainTexture==openArt,"open neon");
 yield return Picture("Dispatch",new(-5.84f,1.62f,17.2f),new(-8.14f,1.49f,21.69f),76);
 yield return Picture("Telephone",new(-3.55f,1.58f,2.59f),phonePoint,58);
 yield return Picture("Annex",new(-10.16f,1.56f,21.45f),new(-13.58f,1.14f,19.75f),75);
 yield return Picture("Hall",new(-2,1.63f,1.19f),new(1,1.33f,8),65);
 Require(films[2].enabled&&terrazzoFilm.GetTexture("_Finish")&&shelfStrips.TrueForAll(t=>t.activeSelf),"polished floor and shelf strips");
 d.zones[0]=false;ClimateTick();
 Require(shelfStrips.TrueForAll(t=>!t.activeSelf)&&weakBallast&&!weakBallast.enabled&&!flickeringTube.gameObject.activeSelf,"shelf lighting follows breaker");
 yield return Picture("Emergency",new(-2,1.63f,1.19f),new(1,1.33f,8),65);
 d.zones[0]=true;d.zones[1]=false;ClimateTick();
 Require(litSurfaces.TrueForAll(q=>q.zone!=1||q.material.GetColor("_EmissionColor").maxColorComponent<.001f),"unpowered coolers go dark");
 d.zones[1]=true;
 yield return Picture("LowAisle",new(-1.3f,.93f,4.35f),new(3.83f,1.36f,7),61);
 yield return Picture("Brands",new(-8.29f,.953f,5.44f),new(-8.35f,.83f,6.66f),54);
 yield return Picture("Cold",new(-3.64f,1.55f,13.07f),new(.01f,1.28f,15.2f));
 yield return Picture("Register",new(-6,1.69f,2.52f),new(-4.83f,1.08f,3.54f),62);
 yield return Picture("Coffee",new(2.1f,1.59f,3.7f),new(4.34f,1.25f,1));
 var cast=new List<Transform>();
 for(int j=0;j<12;j++){
 var actor=Person(j%8,new((j%6-2.5f)*.96f,0,j<6?5.7f:9),j+1);actor.forward=Vector3.back;cast.Add(actor);
 }
 yield return Picture("Crew",new(0,1.45f,.73f),new(0,1.25f,5.7f),42);
 yield return Picture("Portrait",new(-.95f,1.583f,4.553f),new(-1.44f,1.523f,5.7f),35);
 foreach(var a in cast){a.gameObject.SetActive(false);Destroy(a.gameObject);}
 yield return Picture("BreakRoom",new(4.1f,1.64f,17.2f),new(6.6f,1.38f,20.56f),64);
 yield return Picture("PowerRoom",new(-5,1.66f,18.3f),new(-2,1.12f,21));
 d.inside=true;yield return Picture("Cellar",new(1,-8.42f,8),new(4,-8.71f,13),67);
 d.inside=false;
 yield return Picture("RoadHouse",new(13.71f,1.53f,-35.25f),new(16,1.65f,-42),57);
 for(int i=0;i<6;i++){
 if(i==2)flashTime=Time.unscaledTime;
 snowCover=i==5?1:0;d.weather=i;storm=i==1||i==2?1:0;wet=storm;snowfall=i==5?1:0;fogLevel=i==3?1:0;wind=i==4?1:.24f;
 ClimateTick();rain.Clear();rain.Simulate(i==5?4.7f:1.83f);rain.Play();
 yield return Picture("Weather"+i,new(12,1.65f,-9),new(14,2.72f,-30),56);
 float emission=rain.emission.rateOverTime.constant;
 Require(rain.isPlaying&&(i==1||i==2||i==5?emission>100:emission==0),"weather "+i);
 if(i==3)Require(fogSheet.enabled&&haze.shader.isSupported&&haze.GetVector("_FogState").x>.95f,"fog visibility");
 if(i==5)Require(flurries.TrueForAll(f=>f.enabled)&&frost.shader.isSupported,"snow on ground");
 }
 snowCover=0;d.weather=0;snowfall=0;flakes.Clear();d.elapsed=1434;wet=.53f;
 yield return Picture("FirstLight",new(9.2f,1.38f,-6.76f),new(16,3.8f,-26),63);
 Require(moon.intensity>.96f&&moon.color.r>moon.color.b,"dawn colour and luminance");
 d.weather=1;stillView=false;Begin(true);Show("");Debug.Log("VISUAL TEST FINISHED");
 }

}
