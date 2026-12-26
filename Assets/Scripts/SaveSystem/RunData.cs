using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
[System.Serializable] public class RunData {
 public GameManager.StoryData story=new();
 public int[] facingExpiry;
 public List<Shipment> freight=new();
 public int shipmentId,deliveryVersion,delivered;
 public bool unitSelected;
 public int night=1, difficulty=1,bank=180000,wallet,served,sales,revenue,cost,errors,broken,events,rep=75,total,cleaned,restocked,xp,weather=1,ending=-1;
 public float weatherAt=310;
 public float elapsed,battery=100,fear,fuel=100,yaw,pitch;
 public bool calm,endless,radio,inside,hidden,locked,blackout,alarm,midnight,phone,key,source;
 public Vector3 position=new Vector3(-5,0.12f,2);
 public int[] stock=new int[113],price=new int[113],expires=new int[113],orders=new int[113],bag=new int[17];
 public bool[] upgrades=new bool[15],docs=new bool[6],zones={true,true,true,true,true,true,true,true},awards=new bool[30];
 public NightState horror=new();
 public OfficeData office=new();
 public JanitorData janitor;
 public List<Vector3> spills=new();
 public float nextEvent=90,deadline,attack;
 public int monster=-1,rule=-1;
 public Vector3 lastMonster;
 public List<CustomerData> people=new();
}
