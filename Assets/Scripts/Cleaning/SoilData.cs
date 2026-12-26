using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
[System.Serializable] public class SoilData {
 public int kind;
 public Vector3 point;
 public string mask;
 public bool swept;
 public float soap;
}
[System.Serializable] public class JanitorData {
 public List<SoilData> stains=new();
 public float water=10,wet=1,next=73;
 public int waste,removed;
}
public class SoilView : MonoBehaviour {
 public const int N=96;
 public SoilData data;
 public byte[] pixels;
 public Color32[] rgba;
 public int full,left;
 public RenderTexture surface;
 Texture2D upload;
 Material paint;
 public bool Loose=>data.kind==2||data.kind==4||data.kind==5;
 public bool Wall=>data.kind==6||data.kind==7;
 public float Fraction=>Loose?1:left/(float)Mathf.Max(1,full);
 public Vector3 Local(Vector3 p)=>transform.InverseTransformPoint(p);
 public void Build(string color){
 if(Loose)return;
 var q=GameObject.CreatePrimitive(PrimitiveType.Quad);q.GetComponent<Collider>().enabled=false;
 q.transform.SetParent(transform,false);
 var rend=q.GetComponent<Renderer>();rend.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
 paint=new Material(Resources.Load<Shader>("Soil"));rend.sharedMaterial=paint;
 ColorUtility.TryParseHtmlString("#"+color,out var tint);paint.SetColor("_Tint",tint);
 surface=new RenderTexture(N,N,0,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Linear);
 surface.wrapMode=TextureWrapMode.Clamp;surface.Create();paint.mainTexture=surface;
 upload=new Texture2D(N,N,TextureFormat.RGBA32,false,true);
 pixels=new byte[N*N*2];rgba=new Color32[N*N];
 for(int j=0;j<N*N;j++){
 float x=(j%N+.5f)/N-.5f,y=(j/N+.5f)/N-.5f;
 float r=Mathf.Sqrt(x*x+y*y),a=Mathf.Atan2(y,x);
 float noise=Mathf.PerlinNoise(x*13+3,y*13+9);
 float k=Mathf.Clamp01((.317f+noise*.135f+.034f*Mathf.Sin(7*a)-r)*22);
 switch(data.kind){
 case 0:
 float u=x-(y<0?-.121f:.121f)+y*.098f,v=y-(y<0?-.19f:.19f);
 k=u*u*125+v*v*31<1&&Mathf.Abs(v+.054f)>.018f&&Mathf.Sin(v*145+Mathf.Abs(u)*29)>-.62f?.97f:0;break;
 case 3:k*=noise;break;
 case 6:k*=.43f+noise*.54f+.12f*Mathf.Sin(98*x);break;
 case 7:k*=Mathf.Abs(Mathf.Sin(a*6))<.013f/(.02f+r)||Mathf.Cos(93*r*(1+.07f*Mathf.Cos(12*a)))>.79f?1:0;break;
 case 8:k*=Mathf.Clamp01((noise-.27f)*3);break;
 }
 pixels[2*j]=(byte)Mathf.Clamp(k*255,0,255);full+=pixels[2*j];
 rgba[j]=new(0,0,(byte)(118+noise*137),255);
 }
 if(!string.IsNullOrEmpty(data.mask))pixels=System.Convert.FromBase64String(data.mask);
 UpdateSurface();
 }
 public void UpdateSurface(){
 left=0;
 for(int i=0;i<rgba.Length;i++){rgba[i].r=pixels[i*2];rgba[i].g=pixels[i*2+1];left+=pixels[i*2];}
 upload.SetPixels32(rgba);upload.Apply(false);
 var previous=RenderTexture.active;
 try{Graphics.Blit(upload,surface);}finally{RenderTexture.active=previous;}
 }
 public bool Stroke(Vector3 point,Vector3 right,float width,float depth,int strength,bool spray){
 var p=Local(point);var axis=transform.InverseTransformDirection(right);bool changed=false;
 float a=axis.x,b=axis.y;
 int cx=(int)((p.x+.5f)*N),cy=(int)((p.y+.5f)*N);
 int radius=Mathf.CeilToInt(Mathf.Max(width,depth)*N)+2;
 for(int y=Mathf.Max(0,cy-radius);y<=Mathf.Min(N-1,cy+radius);y++)
 for(int x=Mathf.Max(0,cx-radius);x<=Mathf.Min(N-1,cx+radius);x++){
 float dx=(x+.5f)/N-.5f-p.x,dy=(y+.5f)/N-.5f-p.y;
 float u=(dx*a+dy*b)/width,v=(dy*a-dx*b)/depth;
 float w=Mathf.Clamp01((1-u*u-v*v)*3);int n=2*(x+y*N);
 if(w<=0||pixels[n]==0)continue;
 if(spray){pixels[n+1]=(byte)Mathf.Max(pixels[n+1],w*255);changed=true;continue;}
 int delta=Mathf.CeilToInt(strength*w);
 if(data.kind==6||data.kind==8)delta=Mathf.Min(delta,pixels[n+1]*2);
 if(delta<=0)continue;
 pixels[n]=(byte)Mathf.Max(0,pixels[n]-delta);
 pixels[n+1]=(byte)(pixels[n]==0?0:Mathf.Max(0,pixels[n+1]-delta/2));
 changed=true;
 }
 if(changed)UpdateSurface();return changed;
 }
 void OnDestroy(){
 if(surface){if(RenderTexture.active==surface)RenderTexture.active=null;surface.Release();Destroy(surface);}if(upload)Destroy(upload);if(paint)Destroy(paint);
 }
}
