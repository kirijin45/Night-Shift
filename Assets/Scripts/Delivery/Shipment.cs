using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
[System.Serializable]
public class Shipment {
 public int number,sku,count=6,cost,expiry,berth=-1;
 public float seconds;
 public bool received,open,held;
 public Vector3 position;
 public float yaw;
 public bool Arrived=>seconds<=0;
}
