using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public class BeltProduct:MonoBehaviour {
 public int slot,product;
 public Transform barcode;
 public Vector3 start,packed;
 public bool read;
 public bool Aligned(Vector3 lens){
 Vector3 v=barcode.position-lens;
 return Mathf.Abs(v.x)<.124f&&Mathf.Abs(v.z)<.114f&&v.y>.012f&&v.y<.205f&&Vector3.Dot(barcode.forward,Vector3.down)>.96f;
 }
}
