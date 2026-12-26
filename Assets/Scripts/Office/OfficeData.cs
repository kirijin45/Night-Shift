using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
[System.Serializable] public class OfficeData {
 public int[] counts=new int[113],hourly=new int[8];
 public int cash,card,track,read,announced;
 public float volume=.55f;
 public bool sensor=true;
 public string photo;
 public List<string> shots=new();
 public List<string> log=new();
}
