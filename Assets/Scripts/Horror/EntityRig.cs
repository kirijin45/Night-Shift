using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public class EntityRig:MonoBehaviour {
 public Transform torso,face,smile;
 public Transform[] arms=new Transform[2],fore=new Transform[2],legs=new Transform[2],knees=new Transform[2];
 public int kind;
 public bool still,work,climbing;
 public float aggression,inspect,lunge;
 public Vector3 target;
 float phase,breath;
 public NavMeshAgent agent;
 void LateUpdate(){
 if(still)return;
 float speed=agent&&agent.isOnNavMesh?agent.velocity.magnitude:0;
 float pace=climbing?1:Mathf.Clamp01(speed*.89f);
 float dt=Time.deltaTime;phase+=dt*(kind==5?11:3.4f+speed*3.2f);breath+=dt;
 // Stop on the planted foot, settle into a crouch at an occupied locker.
 float reach=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.25f,.9f,lunge));
 float load=Mathf.Sin(lunge*Mathf.PI);
 float inhale=Mathf.Sin(breath*2.7f),step=Mathf.Sin(phase)*pace;
 bool crawl=kind==5;
 float twitch=Mathf.Pow(Mathf.Max(0,Mathf.Cos(breath*3.1f)),24)*Mathf.Sin(breath*42);
 float tilt=kind==6?-19+13*twitch+inhale*5:kind==1?19+Mathf.Sin(breath)*8:kind==2?-9:kind==0?7:kind==4?Mathf.Sin(phase)*3:0;
 float bend=.105f*inspect+.057f*load;
 torso.localPosition=new(step*.022f,crawl?.53f+.05f*step:.91f+.027f*Mathf.Abs(step)+.009f*inhale-bend,.068f*reach-.031f*load);
 torso.localRotation=Quaternion.Euler(crawl?68:kind==0?12+aggression*15:kind==6?9+aggression*13:work?26:5,step*8,kind==2?inhale*3:0);
 torso.localRotation*=Quaternion.Euler(17*inspect+13*reach-9*load,inspect*11*inhale,7*inspect);
 var dir=crawl?transform.InverseTransformDirection(target-face.position):torso.InverseTransformDirection(target-face.position);
 float yaw=Mathf.Clamp(Mathf.Atan2(dir.x,dir.z)*Mathf.Rad2Deg,-56,56);
 face.localRotation=Quaternion.Slerp(face.localRotation,Quaternion.Euler(crawl?-59:-Mathf.Atan2(dir.y,Mathf.Max(.2f,new Vector2(dir.x,dir.z).magnitude))*Mathf.Rad2Deg-6,yaw,tilt),dt*6);
 if(smile){smile.localScale=new(.86f+.18f*aggression,.94f+.16f*aggression+.032f*inhale,1);smile.localPosition=new(0,.006f*inhale,.003f);}
 for(int j=0;j<2;j++){
 float sign=2*j-1,v=sign*step;
 legs[j].localPosition=new(sign*.094f+.022f*step,crawl?.48f:.878f-bend,0);
 legs[j].localRotation=Quaternion.Euler(crawl?-51+v*34:v*31-bend*248,0,sign*(crawl?27:4));
 knees[j].localRotation=Quaternion.Euler(crawl?119+v*26:Mathf.Max(0,v)*42+bend*496,0,0);
 float swing=work?-63+26*Mathf.Sin(phase*2+sign):kind==1?-67*aggression:kind==2?5:kind==4?-24:kind==6?-23-sign*18-aggression*43+9*twitch:kind==0?-55*aggression:-15;
 if(!crawl){
  swing=Mathf.Lerp(swing,j==1?-86+Mathf.Sin(breath*6)*8:-34,inspect);
  swing=Mathf.Lerp(swing,-109,reach);
 }
 arms[j].localRotation=Quaternion.Euler(crawl?-42+v*43:swing-23*v+inhale*3,0,sign*(crawl?32:8+aggression*7));
 fore[j].localRotation=Quaternion.Euler(crawl?-35-v*19:kind==6?-24+sign*13+inhale*8:work?-43:-13+inhale*5,sign*7,0);
 if(j==1&&!crawl)fore[j].localRotation*=Quaternion.Euler(-inspect*(29+21*Mathf.Sin(10*breath)),0,0);
 }
 }
}
