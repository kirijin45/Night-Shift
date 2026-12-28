using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public partial class GameManager {
 // Asphalt, the highway and both shop floors are coplanar. Share one reflection
 // texture, including when looking through the glass from the entrance.
 readonly Renderer[] films=new Renderer[4];
 Material terrazzoFilm,storeFilm;
 bool capturedPower;
 void BuildWetSurfaces(){
  puddleRT=new RenderTexture(512,288,16,RenderTextureFormat.DefaultHDR){
   name="М7 / Отражение",filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp
  };
  puddleRT.Create();
  puddleCam=Group("Отражение",Vector3.zero).gameObject.AddComponent<Camera>();
  puddleCam.enabled=false;
  puddleCam.depth=-6;
  puddleCam.targetTexture=puddleRT;
  puddleCam.clearFlags=CameraClearFlags.Skybox;
  puddleCam.cullingMask&=~((1<<24)|(1<<26)|(1<<27)|(1<<28)|(1<<29));
  puddleCam.nearClipPlane=.1f;
  puddleCam.allowHDR=true;
  puddleCam.allowMSAA=false;
  var pipeline=puddleCam.GetUniversalAdditionalCameraData();
  pipeline.renderShadows=false;
  pipeline.renderPostProcessing=false;
  pipeline.requiresDepthTexture=false;
  pipeline.requiresColorTexture=false;
  var shader=Resources.Load<Shader>("Puddle");
  Material Film(string finish,float repeat){
   var mat=new Material(shader){name="Блики / "+finish};
   mat.SetTexture("_Map",puddleRT);
   mat.SetTexture("_Noise",Resources.Load<Texture2D>("Surfaces/Road_Mask"));
   mat.SetTexture("_Finish",Resources.Load<Texture2D>("Surfaces/"+finish+"_Mask"));
   mat.SetFloat("_TileScale",repeat);
   return mat;
  }
  damp=Film("Road",0);
  terrazzoFilm=Film("Terrazzo",.4f);
  storeFilm=Film("Tile",.5f);
  void FilmPlane(int i,string title,Vector3 position,Vector2 extent,Material material){
   // Use cube top UVs so the joints line up with the underlying tiled floor.
   var q=GameObject.CreatePrimitive(PrimitiveType.Cube);
   q.name=title;q.layer=24;q.GetComponent<Collider>().enabled=false;
   q.transform.position=position;q.transform.localScale=new(extent.x,.002f,extent.y);
   var r=films[i]=q.GetComponent<Renderer>();
   r.sharedMaterial=material;r.shadowCastingMode=ShadowCastingMode.Off;
   r.receiveShadows=false;
  }
  FilmPlane(0,"Мокрая стоянка",new(0,.002f,-10),new(48,20),damp);
  FilmPlane(1,"Мокрая трасса",new(0,.002f,-25),new(200,10),damp);
  FilmPlane(2,"Полировка",new(0,.001f,11.5f),new(20,23),terrazzoFilm);
  FilmPlane(3,"Склад",new(-12.5f,.001f,19.5f),new(5,7),storeFilm);
 }
 void ReflectionPass(){
  puddleCam.enabled=false;
  Vector3 pos=eye.transform.position;
  bool active=!runningRoute&&pos.y>.08f&&!stationed&&eye.transform.forward.y<.76f;
  float moisture=Mathf.Clamp01(wet*(1-snowCover*1.35f));
  bool outside=active&&moisture>.025f&&pos.z<6&&pos.z>-48;
  bool inside=active&&pos.z> -4&&pos.z<25&&pos.x> -16&&pos.x<12;
  films[0].enabled=films[1].enabled=outside;
  films[2].enabled=films[3].enabled=inside;
  if(!inside&&!outside){mirrorNext=0;return;}
  var state=new Vector4(moisture,storm,Time.unscaledTime%1024,wind);
  bool power=Live(0);
  bool capture=Time.unscaledTime>=mirrorNext||power!=capturedPower;
  if(capture){
   capturedPower=power;
   bool outdoorView=pos.z<1;
   mirrorNext=Time.unscaledTime+(screen=="Ночная смена"?.21f:outdoorView?.122f:.19f);
   var forward=eye.transform.forward;
   forward.y*=-1;
   puddleCam.transform.SetPositionAndRotation(new(pos.x,-pos.y,pos.z),Quaternion.LookRotation(forward,Vector3.up));
   puddleCam.fieldOfView=Mathf.Min(115,eye.fieldOfView+16);
   puddleCam.aspect=eye.aspect;
   puddleCam.farClipPlane=outdoorView?55:22;
   puddleCam.enabled=true;
  }
  // Store the view that actually rendered the texture. Projection in world
  // space keeps the highlights attached to the floor between camera updates.
  void UpdateFilm(Material m){
   m.SetVector("_Weather",state);
   m.SetVector("_Observer",pos);
   if(capture)m.SetMatrix("_WetVP",puddleCam.projectionMatrix*puddleCam.worldToCameraMatrix);
  }
  if(outside)UpdateFilm(damp);
  if(inside){UpdateFilm(terrazzoFilm);UpdateFilm(storeFilm);}
 }
}
