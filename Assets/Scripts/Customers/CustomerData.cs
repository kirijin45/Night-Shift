using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
[System.Serializable] public class CustomerData {
 public int look;
 public int anomaly,repeats;public float oddTime;public bool requested;
 public int type,stage,goal,budget,paid,change,scanned,phase,trouble;
 public bool card;[System.NonSerialized] public float footAt;
 public int lockedPrice;
 public int[] linePrices;
 public string printedAt;
 public int[] pieces=new int[10];
 public float patience,wait;
 public List<int> lotDates=new();
 public List<int> basket=new();
 public Vector3 pos;
 public string digits="";
}
