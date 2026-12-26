using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public class Carton:MonoBehaviour {
 public Shipment data;
 public Transform[] lid=new Transform[4],contents=new Transform[6];
 public Transform tape;
 public Rigidbody rb;
 public BoxCollider shell;
 public TextMesh nameTag;
 public void Fold(float angle){
 for(int i=0;i<4;i++){
 float a=Mathf.Clamp01(i%2==0?angle/.53f:(angle-.53f)/.47f);
 lid[i].localRotation=Quaternion.Euler(0,i*90,0)*Quaternion.Euler(-Mathf.SmoothStep(0,251,a),0,0);
 }
 }
 public void Refresh(string title,int rack){
 nameTag.text=title+"\n"+data.count+" шт.    /    № "+(rack+1).ToString("00");
 for(int i=0;i<6;i++)contents[i].gameObject.SetActive(i<data.count);
 tape.gameObject.SetActive(!data.open);Fold(data.open?1:0);
 rb.mass=.35f+data.count*.5f;
 }
 public void PhysicsMode(bool dynamic){
 if(!rb.isKinematic){rb.linearVelocity=Vector3.zero;rb.angularVelocity=Vector3.zero;}
 rb.isKinematic=!dynamic;rb.useGravity=dynamic;shell.enabled=!data.held;
 }
}
