using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public class Target:MonoBehaviour,IInteractable {
 public System.Func<string> label;
 public System.Action action;
 public string Hint()=>label();
 public void Use()=>action();
}
