using UnityEngine;
using System.Collections.Generic;
public partial class GameManager {

 readonly Dictionary<string,Material> finishLib=new();
 Material Daylight(string map,string color,float u=1,float v=1){
 string id=map+color+u+"/"+v;
 if(finishLib.TryGetValue(id,out var m))return m;
 m=new Material(Resources.Load<Material>("M7Surface"));m.name=map+" / "+color;m.enableInstancing=true;
 m.color=Hue(color);
 string path="Surfaces/"+map;
 m.SetTexture("_BaseMap",Resources.Load<Texture2D>(path));
 m.SetTextureScale("_BaseMap",new(Mathf.Max(.12f,u),Mathf.Max(.12f,v)));
 var mask=Resources.Load<Texture2D>(path+"_Mask");
 m.SetTexture("_MetallicGlossMap",mask);m.SetTexture("_OcclusionMap",mask);
 m.SetTexture("_BumpMap",Resources.Load<Texture2D>(path+"_N"));
 m.SetFloat("_Smoothness",.91f);m.SetFloat("_BumpScale",map=="Skin"?.31f:map=="Road"?1.17f:.75f);
 m.EnableKeyword("_NORMALMAP");m.EnableKeyword("_METALLICSPECGLOSSMAP");m.EnableKeyword("_OCCLUSIONMAP");
 finishLib.Add(id,m);return m;
 }
 Material BuildingFinish(string name,string col,Vector3 s){
 float w=Mathf.Max(s.x,s.z),h=s.y;
 switch(name){
 case "Плитка":return Daylight("Tile","fffcf6",s.x*.5f,s.z*.5f);
 case "М7":case "Асфальт":return Daylight("Road","e6e9f2",s.x/4,s.z/4);
 case "Лесная почва":return Daylight("Soil","d8e1de",37,37);
 case "Стена":case "Служебная стена":case "Перегородка":return Daylight("Brick","f6edda",w/2.1f,h/2);
 case "Потолок":return Daylight("Ceiling","eeefe9",s.x*.5f,s.z*.5f);
 case "Подвал":case "Свод":return Daylight("Stone","878687",5,8);
 case "Цоколь":case "Бетон":case "Коридор":return Daylight("Stone","c0bec3",w*.45f,h*.45f);
 case "Каркас":case "Столешница":case "Лента":case "Касса":case "Стеллаж":case "Полка":case "Отдел":case "Козырёк":case "Вывеска":case "Полотно":return Daylight("Counter",col,w/2,h/2);
 case "Наличник":case "Сруб":case "Опора":case "Доска":case "Паллет":return Daylight("Wood","e8d3c4",w/2,h/2);
 case "Роликовая лента":case "Шина":return Daylight("Rubber",col,w,1);
 case "Труба":case "Профиль":case "Жалюзи":case "Рама":case "Стойка":case "Трос":case "Столб":return Daylight("Metal",col,w,h);
 default:return Paint(col);
 }
 }
 Material ModelFinish(string part,string col,bool uv){
 if(col.StartsWith("+"))return Paint(col);
 string texture=part switch{
 "Skin" or "Cheek" or "Lip"=>"Skin","Tire" or "Rubber" or "Boot"=>"Rubber","Metal" or "Trim" or "Gold" or "Copper" or "INOX" or "Zip"=>"Metal",
 "Shirt" or "Coat" or "Denim" or "Sleeve" or "Leather"=>"Cloth","Oak"=>"Wood",_=>""};
 if(uv&&texture!="")return Daylight(texture,texture=="Wood"?"ead7c6":col,texture=="Skin"||texture=="Cloth"?3:1,texture=="Skin"||texture=="Cloth"?3:1);
 return Paint(col);
 }
 Transform DressModel(string key,Vector3 p,float yaw=180)=>Model(key,null,p,yaw);
 Material footprint;
 void GroundShade(Vector3 p,float w,float h,Transform parent=null){
 if(!footprint)footprint=new Material(Resources.Load<Shader>("Contact"));
 var contact=GameObject.CreatePrimitive(PrimitiveType.Quad);contact.name="Контактная тень";
 contact.GetComponent<Collider>().enabled=false;var r=contact.GetComponent<Renderer>();
 r.sharedMaterial=footprint;r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
 var t=contact.transform;t.SetParent(parent,false);t.localPosition=p+Vector3.up*.005f;
 t.localEulerAngles=new(90,0,0);t.localScale=new(w,h,1);
 }
 void UpgradeProps(){
 GroundShade(new(-5,0,3.52f),5.6f,1.93f);
 foreach(float a in new[]{4,7})GroundShade(new(a,0,1),1.69f,1.77f);
 GroundShade(new(6.6f,0,3.8f),2.69f,1.66f);GroundShade(new(9,0,19),2.23f,4.27f);
 for(int j=0;j<shelves.Length;j++)GroundShade(shelves[j]+Vector3.back*.083f,j<10?4.1f:1.55f,1.52f);
 for(int i=0;i<10;i++){
 var p=shelves[i];DressModel("BayTrim",p);
 if(i==0||i==4||i==5||i==9)DressModel("RackEnd",p+new Vector3(i%5==0?-1.395f:1.395f,0,0),i%5==0?-90:90);
 }
 for(int j=0;j<9;j++){
 var p=shelves[10+j];DressModel("Compressor",p);
 Model("ChillerTrim",coolerDoor[j],new(.47f,0,0),180);
 Label(j<6?"+04°":"−18°",p+new Vector3(-.368f,.178f,-.574f),.048f,"95ffcc");
 }
 DressModel("Cashpoint",new(7,0,1),0);
 Label("ATM",new(7,1.535f,1.49f),.117f,"bcffce",180);
 DressModel("Espresso",new(4,0,1),0);
 Label("DARK MOUNTAIN",new(4,1.746f,1.379f),.059f,"ffe4c2",180);
 DressModel("Seating",new(9,0,19),-90);
 DressModel("Cupboard",new(2.6f,0,22.58f));
 DressModel("Dynamo",new(-2,0,21));
 DressModel("DeskSet",new(-3.33f,1.043f,3.396f),14);
 DressModel("CounterFan",new(-3.19f,1.043f,3.812f),211);
 rotor=DressModel("RotorFan",new(-3.19f,1.378f,3.812f),211);
 for(int i=0;i<3;i++)DressModel("Extinguisher",i==0?new(-9.57f,.189f,15.48f):i==1?new(8.67f,.18f,16.49f):new(-4.87f,.11f,22.42f));
 for(int j=0;j<7;j++){
 float z=1.5f+j*2.7f;
 for(int k=0;k<3;k++){
 var flange=Block("Хомут",new(5,-7.55f-k*.4f,z),new(.428f,.06f,.428f),"474242",false,null,PrimitiveType.Cylinder);
 flange.transform.eulerAngles=new(90,0,0);}
 if(j%2==0)DressModel("StopValve",new(4.81f,-8.35f,z),-90);
 }
 Block("Доска",new(4.37f,1.94f,22.79f),new(1.86f,1.21f,.054f),"bc956a");
 for(int i=0;i<7;i++){
 var q=new Vector3(3.75f+i%4*.393f,1.73f+i/4*.49f,22.74f);
 Block("Записка",q,new(.314f,.39f,.014f),i==0?"dcb573":"e3ddbd").transform.localEulerAngles=new(0,0,Mathf.Sin(i)*6);
 Block("Кнопка",q+new Vector3(0,.15f,-.035f),Vector3.one*.029f,"a3322b",false,null,PrimitiveType.Sphere);
 for(int j=0;j<5;j++)Block("Строка",q+new Vector3(0,.068f-.034f*j,-.015f),new(.215f,.006f,.002f),"756563");
 }
 }
 Transform rotor;
 void SetLights(){
 for(int j=0;j<3;j++){
 float x=j*6-6;
 var spot=Lamp(new(x,3.55f,j==0?3.9f:8),"d3ebff",j==0?5.7f:5.1f,9,0);
 spot.type=LightType.Spot;spot.spotAngle=114;spot.innerSpotAngle=68;spot.transform.eulerAngles=new(90,0,0);
 spot.shadows=LightShadows.Soft;spot.shadowStrength=.87f;spot.shadowNormalBias=.3f;spot.shadowBias=.065f;
 }
 Lamp(new(-5.84f,2.35f,3.1f),"ffbc86",1.94f,3.1f,2);
 for(int j=0;j<3;j++)Lamp(new(-3+3*j,1.85f,14.55f),"90d7ff",1.58f,3.6f,1);
 Lamp(new(6,2.25f,20.36f),"ffc085",6,4.4f,3);
 Lamp(new(5.4f,2.53f,-.41f),"ff3925",4.4f,3.83f,4);
 Lamp(new(-3,4,-3.04f),"74fff1",6.3f,5,4);
 Lamp(new(0,3,-2.14f),"ffc794",12,6,4);
 foreach(var l in lights)lightDefaults[l]=l.color;
 }
 Dictionary<Light,Color> lightDefaults=new();

}
