using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public class ShopperRig : MonoBehaviour {
 public Transform torso,face,basket,smile;
 public int kind;
 public Transform[] leg=new Transform[2],knee=new Transform[2],arm=new Transform[2],elbow=new Transform[2];
 public bool atDesk,mimic;public float copySpeed,copyPitch,copyReach;public Transform bare;
 public float paymentReach;
 float phase,pace,timeAtDesk;
 NavMeshAgent agent;
 
 public Transform picking;
 public int rack=-1;
 float pickupTime,height;
 Vector3 shelfPoint;
 public void Collect(Transform pack,int index,int section,float size){
 picking=pack;rack=section;pickupTime=0;height=size*.45f;
 shelfPoint=pack.position;pack.SetParent(transform,true);
 pack.name="Покупка "+index;
 }
 void ReachForPack(){
 pickupTime+=Time.deltaTime;
 float u=Mathf.Clamp01(pickupTime/1.26f);
 float reach=Mathf.SmoothStep(0,1,u/.3f)*(1-Mathf.SmoothStep(0,1,(u-.72f)/.28f));
 float bend=Mathf.Clamp01((1.35f-shelfPoint.y)*1.12f)*reach;
 float thigh=54*bend,shin=39*bend;
 float down=.41f*(2-Mathf.Cos(thigh*Mathf.Deg2Rad)-Mathf.Cos(shin*Mathf.Deg2Rad));
 float back=.41f*(Mathf.Sin(thigh*Mathf.Deg2Rad)-Mathf.Sin(shin*Mathf.Deg2Rad));
 torso.localPosition+=new Vector3(0,-down,-back+.046f*reach);
 torso.localRotation*=Quaternion.Euler(34*bend+8*reach,-10*reach,0);
 for(int j=0;j<2;j++){
 leg[j].localPosition+=new Vector3(0,-down,-back);
 leg[j].localRotation=Quaternion.Euler(-thigh,0,0);
 knee[j].localRotation=Quaternion.Euler(thigh+shin,0,0);
 }
 face.localRotation=Quaternion.Euler(9*bend,-12*reach,0);
 basket.position=elbow[1].TransformPoint(0,-.31f,0);
 var above=basket.position+Vector3.up*.053f;
 float move=Mathf.SmoothStep(0,1,(u-.32f)/.48f);
 var start=shelfPoint-Vector3.forward*.216f*Mathf.SmoothStep(0,1,(u-.28f)/.16f);
 var pos=Vector3.Lerp(start,above,move)+Vector3.up*(.098f*Mathf.Sin(Mathf.PI*move));
 picking.position=pos-Vector3.up*.318f*Mathf.SmoothStep(0,1,(u-.8f)/.2f);
 var upper=arm[0];var fore=elbow[0];
 var dir=pos+Vector3.up*height-transform.forward*.052f-upper.position;
 float len=Mathf.Clamp(dir.magnitude,.04f,.608f);
 var side=Vector3.ProjectOnPlane(-transform.right-Vector3.up*.8f,dir).normalized;
 var elbowPos=upper.position+dir.normalized*(len*.48f)+side*Mathf.Sqrt(Mathf.Max(0,.295f*.295f-len*len*.2304f));
 var old=upper.rotation;
 upper.rotation=Quaternion.Slerp(old,Quaternion.FromToRotation(-upper.up,elbowPos-upper.position)*old,reach);
 fore.rotation=Quaternion.Slerp(fore.rotation,Quaternion.FromToRotation(-fore.up,upper.position+dir-fore.position)*fore.rotation,reach);
 if(u>=1){
 picking.SetParent(basket,true);picking.localPosition=new(0,-.313f,(basket.childCount-2)*.114f);
 picking.localRotation=Quaternion.identity;picking=null;rack=-1;
 }
 }
 void Start(){agent=GetComponent<NavMeshAgent>();}
 void LateUpdate(){
 if(!agent||!agent.enabled)return;
 float dt=Time.deltaTime;
 pace=Mathf.MoveTowards(pace,Mathf.Clamp01((mimic?copySpeed:agent.velocity.magnitude)*.65f),dt*6);
 phase+=dt*(4+5*pace);float stride=Mathf.Sin(phase)*pace;
 timeAtDesk=atDesk?timeAtDesk+dt:0;
 float reach=atDesk?Mathf.Sin(Mathf.Clamp01(timeAtDesk/1.28f)*Mathf.PI):0;
 reach=Mathf.Max(reach,paymentReach);
 for(int j=0;j<2;j++){
 float step=stride*(j==0?1:-1);
 leg[j].localPosition=new((j*2-1)*.094f,.884f,0);
 leg[j].localRotation=Quaternion.Euler(step*26,0,0);
 knee[j].localRotation=Quaternion.Euler(Mathf.Max(0,step)*34,0,0);
 arm[j].localRotation=Quaternion.Euler(-step*(j==0?20:5)-reach*(j==0?57:8),0,j==0?-6:9);
 elbow[j].localRotation=Quaternion.Euler(-12-reach*(j==0?17:6),0,0);
 }
 torso.localPosition=new(paymentReach*.255f,.944f+.021f*Mathf.Abs(stride)+.004f*Mathf.Sin(Time.time*2),0);
 torso.localRotation=Quaternion.Euler((kind==5?8:3)+12*paymentReach,stride*5+17*paymentReach,0);
 face.localRotation=Quaternion.Euler(reach*16,Mathf.Sin(Time.time*1.35f)*(atDesk?4:14),kind==8?12:0);
 basket.localPosition=transform.InverseTransformPoint(elbow[1].TransformPoint(0,-.31f,0));
 basket.localRotation=Quaternion.Euler(stride*8,0,0);
 if(mimic){
 face.localRotation=Quaternion.Euler(copyPitch,0,0);
 arm[1].localRotation=Quaternion.Euler(-33-44*copyReach,0,8);
 elbow[1].localRotation=Quaternion.Euler(-37,0,0);
 }
 if(atDesk&&!mimic&&timeAtDesk<2.1f)face.localRotation*=Quaternion.Euler(Mathf.Sin(timeAtDesk*7)*4,0,Mathf.Sin(timeAtDesk*4)*3);
 if(picking)ReachForPack();
 if(atDesk)for(int n=0;n<basket.childCount;n++)basket.GetChild(n).gameObject.SetActive(false);
 if(smile)smile.localScale=new(.31f+.78f*Mathf.Clamp01(timeAtDesk/10),.78f+.28f*Mathf.Clamp01(timeAtDesk/10),1);
 }
}
