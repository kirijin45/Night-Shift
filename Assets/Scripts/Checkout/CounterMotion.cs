using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public partial class GameManager {


 void LateUpdate(){
 FlashlightPose();
 if(fastSale||scanning||screen!=""||owner==null)return;
 var index=d.people.IndexOf(owner);if(index<0||index>=actors.Count)return;
 var rig=actors[index].GetComponent<ShopperRig>();
 foreach(var x in belt){
 if(x.read||owner.wait>1.6f)continue;
 float t=Mathf.Clamp01((owner.wait-.12f*x.slot)/.97f);
 var origin=rig.elbow[0].TransformPoint(0,-.335f,0);
 origin.y=Mathf.Max(origin.y,1.14f);
 x.transform.position=Vector3.Lerp(origin,x.start,Mathf.SmoothStep(0,1,t))+Vector3.up*(Mathf.Sin(t*Mathf.PI)*.17f);
 }
 }

}
