using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
[System.Serializable] public class NightState {
 public int ringing,darkCalls;public float ringEnd,nextRing;public bool notified;
 public bool sighted,waiting,crossed;
 public bool warnedHide;public int patrolCount;public float patrolAt=173;
 public int name,active,last,older,forecast,step,fall=-1,affectedRack,trail,visits;
 public float start,end,echoAt,phase,noise,hiddenTime;
 public bool[] found=new bool[41];
 public bool verified,call,asked,slam,working,warning;
 public Vector3 source,noiseAt;
 public List<int> history=new();
}
