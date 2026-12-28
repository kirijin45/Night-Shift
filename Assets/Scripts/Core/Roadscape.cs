using UnityEngine;
using System.Collections.Generic;
public partial class GameManager {

 readonly List<Transform> crowns=new();
 void Fir(float x,float z,float h,int n){
 var root=Group("Ель",new(x,0,z));root.localScale=Vector3.one*h/12;root.localEulerAngles=new(0,Random.Range(0,360),0);
 var group=root.gameObject.AddComponent<LODGroup>();
 var set=new LOD[3];
 for(int j=0;j<3;j++){
 var t=Model("Fir"+j,root,Vector3.zero);var r=t.GetComponent<MeshRenderer>();
 if(j==2)r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
 set[j]=new LOD(j==0?.45f:j==1?.2f:.04f,new Renderer[]{r});}
 group.SetLODs(set);group.RecalculateBounds();
 if(Mathf.Abs(x)<46&&Mathf.Abs(z)<54)crowns.Add(root);
 if(n%3==0)DressModel("Verge",new(x+.35f,0,z-.53f),n);
 }
 void Beam(string name,Vector3 a,Vector3 b,float w,string color){
 var t=Block(name,(a+b)*.5f,new(w,w,(b-a).magnitude),color);t.transform.forward=(b-a).normalized;
 }
 Transform Motor(int kind,Vector3 p,float yaw){
 var root=Group("Машина "+kind,p);root.localEulerAngles=new(0,yaw,0);
 GroundShade(Vector3.zero,3.65f,6.21f,root);
 Model("Highway"+kind,root,Vector3.zero,0,kind==0?"622e29":"33505b");
 foreach(int s in new[]{-1,1}){
 foreach(int q in new[]{-1,1})Model("Rim",root,new(.926f*s,.353f,1.46f*q));
 Label("M7  "+(143+kind*39),new(0,.52f,2.399f*s),.077f,"202d32",s==1?180:0,root);
 }
 return root;
 }
 void HighwayStop(){
 // The two story exhibits remain accessible along the original path.
 Block("Профиль",new(15,2.553f,-17.07f),new(4.92f,.37f,.14f),"1b353b");
 Label("ТРАССА  М7     •     НА ВОСТОК     /     14",new(15,2.562f,-16.971f),.209f,"fbd9a3",180);
 Block("Светильник",new(15,2.638f,-17.62f),new(2.34f,.074f,.134f),"+f6ab5f");
 Lamp(new(15,2.324f,-17.53f),"ffb879",5.2f,5.4f,4);
 for(int j=0;j<3;j++){
 float x=13.664f+1.336f*j;
 Block("Витрина",new(x,1.482f,-18.96f),new(1.31f,2.287f,.023f),"80b7cc32");
 Block("Профиль",new(x-.661f,1.43f,-18.96f),new(.057f,2.7f,.06f),"36514c");
 Block("Лента витрины",new(x,.986f,-18.923f),new(1.29f,.08f,.041f),"d69942");
 }
 Block("Профиль",new(17,1.43f,-18.96f),new(.062f,2.7f,.063f),"315251");
 Block("Стойка",new(18,1.543f,-17.64f),new(.078f,3.126f,.079f),"8e917a");
 Block("Маршрут",new(18,2.86f,-17.567f),new(.738f,.648f,.092f),"b24927");
 Label("14",new(18,2.873f,-17.505f),.45f,"ffedc5",180);
 Block("Расписание",new(18,1.681f,-17.58f),new(.55f,.793f,.066f),"dccdae");
 for(int n=0;n<6;n++)Label(new[]{"М7  /  ГОРОД","20    15   45","21    15   45","22    15   45","23    15   45","00    14   --"}[n],new(18,1.95f-.107f*n,-17.538f),.062f,"211f1e",180);
 for(int s=-1;s<2;s+=2){
 float x=16+s*2.016f;
 Block("Сруб",new(x,1.5f,-41.043f),new(2.05f,3,.22f),"714c36",true);
 for(int j=0;j<14;j++)Block("Шов",new(x,.19f+j*.212f,-40.917f),new(2.046f,.024f,.041f),"45352d");
 Block("Окно",new(x,1.71f,-40.894f),new(1.16f,1.21f,.042f),s>0?"563524":"151c27");
 for(int j=-1;j<2;j++){
 Block("Наличник",new(x+j*.556f,1.71f,-40.85f),new(.051f,1.23f,.053f),"875444");
 Block("Наличник",new(x,1.71f+j*.589f,-40.844f),new(1.2f,.062f,.073f),"875444");
 }
 if(s<0)for(int j=0;j<2;j++)Block("Доска",new(x,1.61f+.26f*j,-40.772f),new(1.46f,.168f,.051f),"543b28").transform.localEulerAngles=new(0,0,j==0?22:-11);
 Block("Наличник",new(16+s*.985f,1.36f,-40.922f),new(.195f,2.73f,.274f),"684351");
 Block("Наличник",new(16+s*1.828f,3.616f,-44),new(3.96f,.176f,7.42f),"524539").transform.localEulerAngles=new(0,0,-s*16.1f);
 Beam("Профиль",new(16,4.14f,-40.252f),new(16+s*3.77f,3.06f,-40.252f),.15f,"754535");
 }
 for(int j=0;j<8;j++)Block("Доска",new(16,3.144f+j*.121f,-40.733f),new(6.6f-j*.81f,.127f,.154f),"472f28");
 Block("Сруб",new(16,2.831f,-41),new(2.12f,.405f,.23f),"774f3c");
 Block("Светильник",new(16,2.663f,-40.803f),new(.356f,.184f,.183f),"+f0a055");
 for(int j=0;j<4;j++)Block("Решётка",new(15.85f+.1f*j,2.663f,-40.709f),new(.018f,.212f,.031f),"251e15");
 Lamp(new(16,2.43f,-40.19f),"ff8b3d",4.22f,5.8f,4);
 Lamp(new(16,2.43f,-44),"ff7d43",2.5f,4.9f,4);
 Block("Стена",new(18,3.97f,-44.49f),new(.561f,1.88f,.637f),"784237");
 Block("Бетон",new(18,4.91f,-44.49f),new(.671f,.21f,.73f),"554e47");
 for(int j=0;j<9;j++)DressModel("Verge",new(13.089f+(j>4?5.8f:0),-.039f,-39+j*.86f),j*61);
 }
 void StreetScene(){
 HighwayStop();
 for(int i=0;i<6;i++){
 Vector3 p=i switch{0=>new(-9,0,-11),1=>new(9,0,-11),2=>new(-16,0,-7),3=>new(16,0,9),4=>new(-31,0,-19),_=>new(22,0,-43)};
 Motor(i,p,i==0?180:0);
 Block("Шасси",p+new Vector3(0,.68f,0),new(1.9f,1.22f,4.42f),"111111",true).GetComponent<Renderer>().enabled=false;
 }
 for(int i=-4;i<=4;i++){
 float x=i*23-4;
 DressModel("LinePole",new(x,0,-31),90);
 if(i==4)continue;
 foreach(int s in new[]{1,-1})for(int j=0;j<9;j++){
 Vector3 Pt(float u)=>new(x+23*u,8.225f-3.85f*u*(1-u),-31+1.56f*s);
 Beam("Кабель",Pt(j/9f),Pt((j+1)/9f),.032f,"191a20");
 }
 }
 DressModel("Bench",new(15,0,-18.68f),0);
 for(int j=0;j<4;j++)DressModel("HVAC",new(-7+j*4,4.04f,3.8f));
 for(int s=-1;s<2;s+=2){
 float x=s*9.73f;
 Block("Стена",new(x,1.84f,-.155f),new(.67f,3.68f,.57f),"8d5741",true);
 Block("Водосток",new(s*10.24f,1.8f,-.27f),new(.145f,1.84f,.145f),"495a60",false,null,PrimitiveType.Cylinder);
 for(int j=0;j<6;j++)Block("Хомут",new(s*10.24f,.39f+j*.52f,-.27f),new(.166f,.031f,.166f),"c1c6be",false,null,PrimitiveType.Cylinder);
 for(int j=0;j<4;j++)Block("Профиль",new(s*5.73f,3.125f+j*.081f,-.098f),new(8.42f,.069f,.072f),"627476");
 for(int j=0;j<2;j++){
 float sx=s*(2.62f+j*4.29f);
 Block("Стопор",new(sx,.49f,-2.05f),new(.143f,.492f,.143f),"eaa430",true,null,PrimitiveType.Cylinder);
 for(int k=0;k<2;k++)Block("Кольцо",new(sx,.68f+k*.14f,-2.05f),new(.15f,.031f,.15f),"242c32",false,null,PrimitiveType.Cylinder);
 }
 }
 DressModel("FireLadder",new(10.43f,0,12.4f),90);
 for(int i=0;i<85;i++)Block("Ребро",new(-10.43f+.248f*i,4.3f,-2.209f),new(.021f,1.365f,.018f),"273c43");
 Block("Профиль",new(0,4.99f,-2.26f),new(21,.053f,.095f),"b7ada4");
 Block("Профиль",new(0,3.723f,-2.26f),new(21,.043f,.095f),"b7ada4");
 for(int j=0;j<3;j++){
 Block("Световод",new(0,3.56f+j*.047f,-2.268f),new(21,.025f,.03f),j==1?"+ff8b38":"+ce3025");
 }
 for(int s=-1;s<=1;s+=2){
 Block("Меню",new(6.96f*s,4.361f,-2.245f),new(4.21f,.568f,.062f),"142b2e");

 }
 Block("OPEN",new(5.33f,2.53f,-.12f),new(1.98f,.79f,.04f),"131d26");
 Block("Входная группа",new(0,3.238f,-.148f),new(3.47f,.352f,.187f),"1e3038");
 Label("ДОБРО ПОЖАЛОВАТЬ",new(0,3.23f,-.253f),.152f,"f5e6bf");
 for(int j=0;j<2;j++){
 Transform panel=doors[j];int side=j==0?1:-1;
 for(int s=-1;s<=1;s+=2){
 Block("Профиль",new(.483f*s,0,0),new(.035f,1,1.26f),"7c8784",false,panel);
 Block("Профиль",new(0,s*.479f,0),new(1,.042f,1.31f),"627276",false,panel);
 }
 Block("Разметка",new(0,-.153f,0),new(.95f,.032f,1.145f),"d68528",false,panel);
 }
 for(int i=0;i<26;i++){
 float x=26+i*2.7f;
 Block("Стойка",new(x,.84f,-16),new(.09f,1.68f,.09f),"505863");
 for(int k=0;k<3;k++)Block("Ограждение",new(x+1.34f,.43f+.56f*k,-16),new(2.7f,.08f,.067f),"535c60");
 }
 for(int j=0;j<22;j++)DressModel("Verge",new(-5+j*1.35f,0,-31.1f),j*27);
 for(int j=0;j<2;j++){
 float x=j==0?-17:23;Block("Знак",new(x,1.42f,-19),new(.077f,2.84f,.077f),"666c74");
 Block("Знак",new(x,2.57f,-19),new(1.11f,1.39f,.104f),"ddd6bd");
 Label(j==0?"ЛИМИТ\n  60":"М 7\nВОСТОК",new(x,2.56f,-19.071f),.27f,"222938");
 }
 }

}
