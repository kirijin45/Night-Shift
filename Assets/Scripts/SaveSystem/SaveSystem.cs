using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public partial class GameManager {

 string PathName=>System.IO.Path.Combine(Application.persistentDataPath,"night"+slot+".json");
 bool Exists=>System.IO.File.Exists(PathName)||System.IO.File.Exists(PathName+".bak");
 void Save(){
 if(testing)return;RememberBoxes();RememberDirt();
 string p=PathName;System.IO.File.WriteAllText(p+".tmp",JsonUtility.ToJson(d,true));
 if(System.IO.File.Exists(p))System.IO.File.Replace(p+".tmp",p,p+".bak");else{System.IO.File.Move(p+".tmp",p);System.IO.File.Copy(p,p+".bak");}Say("Сохранено • слот "+slot);
 }
 RunData Read(){
 foreach(string p in new[]{PathName,PathName+".bak"})try{var r=JsonUtility.FromJson<RunData>(System.IO.File.ReadAllText(p));if(r.stock.Length==113&&r.night>0)return r;}catch(System.Exception ex){Debug.LogWarning(ex.Message);}
 throw new System.IO.InvalidDataException("Слот повреждён");
 }
 void LoadOptions(){
 sensitivity=PlayerPrefs.GetFloat("mouse",.12f);bob=PlayerPrefs.GetFloat("bob",1);fov=PlayerPrefs.GetFloat("fov",73);
 for(int i=0;i<4;i++)vol[i]=PlayerPrefs.GetFloat("vol"+i,.65f);
 }
 void OptionsSave(){
 PlayerPrefs.SetFloat("mouse",sensitivity);PlayerPrefs.SetFloat("bob",bob);PlayerPrefs.SetFloat("fov",fov);
 for(int i=0;i<4;i++)PlayerPrefs.SetFloat("vol"+i,vol[i]);PlayerPrefs.Save();
 }

}
