using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public partial class GameManager {

 void StorageWing(){
 Block("Плитка",new(-12.5f,-.1f,19.5f),new(5,.2f,7),"bec6b8",true);
 Block("Потолок",new(-12.65f,3.913f,19.5f),new(4.93f,.226f,7.1f),"f2efdd");
 Block("Стена",new(-15,1.9f,19.5f),new(.2f,3.8f,7),"6a8987",true);
 foreach(int z in new[]{16,23})Block("Стена",new(-12.5f,1.9f,z),new(5,3.8f,.2f),"6a8987",true);
 Block("Стена",new(-10,1.9f,22.8f),new(.2f,3.8f,.4f),"6a8987",true);
 Block("Стена",new(-10,3.26f,21.4f),new(.2f,1.08f,2.4f),"6a8987",true);
 Vector3 p=new(-12.45f,3.72f,19);
 DressModel("Batten",p);tubes.Add((DressModel("Tube",p),3));
 Lamp(new(-12.5f,3.14f,19),"ffad68",2.4f,5.6f,3);
 for(int i=0;i<4;i++){
 float x=i<2?-14.13f:-10.98f,z=17.1f+i%2*1.72f;
 Model("WoodSkid",null,new(x,0,z));
 int rows=i==1?3:5;
 Block("Груз",new(x,.08f+rows*.18f,z),new(1.17f,.16f+rows*.36f,1.03f),"845334",true).GetComponent<Renderer>().enabled=false;
 DressModel("ParcelStack",new(x,0,z),0);
 if(rows==5)DressModel("CrateStack",new(x,1.235f,z),90);
 GroundShade(new(x,0,z),1.7f,1.5f);
 }
 Prop("Спрятаться в шкафу",-14.34f,1.13f,21.49f,.95f,2.26f,1.47f,"263d41",Hide);
 foreach(float z in new[]{21.13f,21.85f}){
 Block("Дверца",new(-13.85f,1.14f,z),new(.035f,2.17f,.7f),"425756");
 for(int j=0;j<6;j++)Block("Жалюзи",new(-13.828f,1.72f+j*.043f,z),new(.017f,.021f,.41f),"101c20");
 Block("Ручка",new(-13.802f,1.07f,z-.21f),new(.06f,.21f,.04f),"b7ada0");
 }
 }
 Dictionary<string,Material> palette=new();
 List<NavMeshBuildSource> sources=new();
 List<Light> lights=new();
 Transform[] doors=new Transform[2];Transform sign,skyGhost;
 Light moon;ParticleSystem rain;
 Color Hue(string hex){ColorUtility.TryParseHtmlString("#"+hex,out var c);return c;}
 Material Paint(string color){
 if(palette.TryGetValue(color,out var mat))return mat;
 bool hot=color.StartsWith("+");var c=Hue(color.TrimStart('+'));
 mat=new Material(color.Length==8?glass:hot?Resources.Load<Material>("M7Neon"):surface);mat.color=c;
 if(hot){mat.EnableKeyword("_EMISSION");mat.SetColor("_EmissionColor",c*2.15f);}
 else if(color.Length==6)mat.SetFloat("_Smoothness",.27f);
 palette[color]=mat;return mat;
 }
 GameObject Block(string name,Vector3 p,Vector3 size,string color,bool solid=false,Transform parent=null,PrimitiveType shape=PrimitiveType.Cube){
 var o=GameObject.CreatePrimitive(shape);o.name=name;var t=o.transform;t.SetParent(parent,false);t.localPosition=p;t.localScale=size;
 if(name is "Лесная почва" or "М7" or "Асфальт" or "Плитка" or "Разметка" or "Стоянка")o.layer=24;
 var paint=name is "Витрина" or "Вход"?pane:name=="Стеклянная дверца"?coldGlass:BuildingFinish(name,color,size);
 o.GetComponent<Renderer>().sharedMaterial=paint;
 if(name is "Витрина" or "Вход" or "Стеклянная дверца")o.GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
 if(name is "Кофе • $2" or "Банкомат" or "Генератор" or "Отдохнуть")o.GetComponent<Renderer>().enabled=false;
 o.GetComponent<Collider>().enabled=solid;
 if(solid)sources.Add(new NavMeshBuildSource{shape=NavMeshBuildSourceShape.Box,transform=Matrix4x4.TRS(p,Quaternion.identity,Vector3.one),size=size,area=0});
 return o;
 }
 Target Bind(GameObject o,System.Func<string> hint,System.Action act){
 o.GetComponent<Collider>().enabled=true;
 var a=o.AddComponent<Target>();a.label=hint;a.action=act;return a;
 }
 GameObject Prop(string label,float x,float y,float z,float w,float h,float depth,string col,System.Action act){
 var o=Block(label,new(x,y,z),new(w,h,depth),col,true);Bind(o,()=>label,act);return o;
 }
 Transform Group(string name,Vector3 p,Transform parent=null){
 var t=new GameObject(name).transform;t.SetParent(parent,false);t.localPosition=p;return t;
 }
 Material letters;
 TextMesh Label(string s,Vector3 p,float scale,string hex,float angle=0,Transform parent=null){
 var t=Group(s,p,parent);t.localEulerAngles=new(0,angle,0);var l=t.gameObject.AddComponent<TextMesh>();l.text=s;l.anchor=TextAnchor.MiddleCenter;l.fontSize=64;l.characterSize=scale/6.4f;l.color=Hue(hex);
 var render=l.GetComponent<Renderer>();if(!letters){letters=new Material(Resources.Load<Shader>("WorldText"));letters.mainTexture=render.sharedMaterial.mainTexture;}
 render.sharedMaterial=letters;return l;
 }
 Light Lamp(Vector3 p,string color,float strength,float range,int circuit){
 var l=Group("Свет",p).gameObject.AddComponent<Light>();l.color=Hue(color);l.intensity=strength;l.range=range;l.name=circuit.ToString();lights.Add(l);return l;
 }
 void Build(){
 pane=NewGlass(0);coldGlass=NewGlass(.27f);
 RenderSettings.skybox=null;RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;
 RenderSettings.fog=true;RenderSettings.fogMode=FogMode.ExponentialSquared;RenderSettings.fogColor=Hue("142334");
 moon=Lamp(Vector3.zero,"a5c9ff",.24f,1,8);moon.type=LightType.Directional;moon.transform.rotation=Quaternion.Euler(51,26,0);moon.shadows=LightShadows.Soft;
 Block("Лесная почва",new(0,-.25f,0),new(200,.4f,200),"192822",true);
 Block("Асфальт",new(0,-.04f,-10),new(48,.08f,20),"28313b",true);
 Block("М7",new(0,-.04f,-25),new(200,.08f,10),"24242a",true);
 for(int i=-24;i<=24;i++)Block("Разметка",new(i*4,.01f,-25),new(2,.01f,.13f),"ddd6ad");
 for(int i=-6;i<=6;i++)Block("Стоянка",new(i*3,.01f,-11),new(.09f,.01f,6),"dfba6d");
 Random.InitState(777);
 for(int i=0;i<460;i++){
 float x=Random.Range(-97,97),z=Random.Range(-94,96);if((Mathf.Abs(x)<25&&z<32&&z>-32)||Mathf.Abs(z+25)<6||Mathf.Abs(x-16)<2||(Mathf.Abs(x-16)<5&&Mathf.Abs(z+44)<5))continue;
 float h=Random.Range(6.7f,15.2f);Fir(x,z,h,i);
 Block("Сосна",new(x,h*.3f,z),new(.36f,h*.65f,.36f),"302827",true).GetComponent<Renderer>().enabled=false;
 }
 foreach(int x in new[]{-14,14}){
 Block("Столб",new(x,3,-8),new(.16f,6,.16f),"344452",true);
 Block("Фонарь",new(x,6,-8),new(.8f,.17f,.6f),"+ffbe65");Lamp(new(x,5.6f,-8),"ffa45b",20,12,4);
 }
 Block("Потолок",new(0,3.913f,11.5f),new(20.37f,.226f,23.1f),"f2efdd");
 Block("Плитка",new(0,-.1f,11.5f),new(20,.2f,23),"bec6b8",true);
 foreach(int side in new[]{-1,1}){
 float len=side<0?20.2f:23;
 Block("Стена",new(side*10,1.9f,len/2),new(.2f,3.8f,len),"6a8987",true);
 Block("Полоса",new(side*9.88f,2.85f,len/2),new(.04f,.4f,len),"ca4937");
 Block("Витрина",new(side*5.75f,1.8f,0),new(8.5f,3.6f,.06f),"80b7cc32",true);
 for(int j=0;j<5;j++)Block("Рама",new(side*(1.5f+j*2.1f),1.8f,-.04f),new(.1f,3.6f,.16f),"25343c");
 doors[(side+1)/2]=Block("Вход",new(side*.75f,1.6f,0),new(1.48f,3.2f,.09f),"91c8db55").transform;
 Block("Цоколь",new(side*5.75f,.22f,0),new(8.5f,.44f,.24f),"364247");
 Block("Перегородка",new(side*8.6f,1.9f,16),new(2.8f,3.8f,.2f),"aeb5a5",true);
 Block("Фриз",new(side*6,3,16),new(2.5f,1,.3f),"215154",true);
 }
 Block("Служебная стена",new(0,1.9f,16),new(9.6f,3.8f,.2f),"aeb5a5",true);
 ReceivingBay();StorageWing();
 Block("Стена",new(0,1.9f,19.5f),new(.2f,3.8f,7),"557670",true);
 Block("Козырёк",new(0,3.55f,-1),new(21,.24f,2.4f),"293849",true);
 Block("Вывеска",new(0,4.27f,-2),new(21,1.5f,.4f),"102433");
 sign=Block("Неон",new(0,3.64f,-2.23f),new(21,.09f,.05f),"+fc4927").transform;
 for(int x=-6;x<=6;x+=6)for(int z=-1;z<=21;z+=5){
 int circuit=z<0?4:z>=16?3:0;
 Vector3 p=new(x,z<0?3.405f:3.72f,z);
 DressModel("Batten",p);tubes.Add((DressModel("Tube",p),circuit));
 Lamp(new(x,2.96f,z),z<0?"ffa976":z>16?"ffc487":"d8f6f5",z<0?9:z>16?3.4f:2.55f,7.3f,circuit);
 }
 Fittings();Fixtures();ShopDecor();Counter();Outside();Cellar();UpgradeProps();StreetScene();RoomDetails();SetLights();
 var set=NavMesh.GetSettingsByIndex(0);set.agentRadius=.29f;set.agentHeight=1.8f;
 var map=NavMeshBuilder.BuildNavMeshData(set,sources,new Bounds(Vector3.zero,new(202,40,202)),Vector3.zero,Quaternion.identity);
 NavMesh.AddNavMeshData(map);Weather();
 }

}
