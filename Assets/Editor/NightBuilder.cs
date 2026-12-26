using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEditor.Animations;
using System.Linq;
using System.IO;
using UnityEditor.Build.Reporting;
[InitializeOnLoad]
public static class NightBuilder {
 static string[] paths={"Assets/Scenes/MainMenu.unity","Assets/Scenes/Game.unity","Assets/Scenes/Ending.unity"};
 static NightBuilder(){EditorApplication.update+=Check;}
 static Material Mat(string name,Color c,bool hot=false){
 var m=new Material(Shader.Find("Universal Render Pipeline/Lit"));m.color=c;m.enableInstancing=true;
 if(hot){m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",c*2);}
 AssetDatabase.CreateAsset(m,"Assets/Materials/"+name+".mat");return m;
 }
 [MenuItem("Night Shift/Prepare")]
 public static void Prepare(){
 foreach(string folder in new[]{"Materials","Prefabs","Animations","ScriptableObjects","Textures","Audio","Fonts","Shaders"})Directory.CreateDirectory("Assets/"+folder);
 AssetDatabase.Refresh();
 var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
 var gm=new GameObject("Night Shift").AddComponent<GameManager>();
 gm.surface=Mat("Base",Color.white);gm.glow=Mat("Neon",Color.white,true);
 gm.glass=Mat("Glass",new Color(.6f,.87f,.95f,.25f));
 var g=gm.glass;g.SetFloat("_Surface",1);g.SetFloat("_SrcBlend",5);g.SetFloat("_DstBlend",10);g.SetFloat("_ZWrite",0);g.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");g.renderQueue=3000;g.SetShaderPassEnabled("ShadowCaster",false);
 var white=Mat("Paper",new Color(.96f,.9f,.75f));var cap=Mat("Top",new Color(.22f,.28f,.3f));var gold=Mat("Gold",new Color(1,.68f,.13f));
 var catalog=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Models/Products/Catalog.fbx");
 var models=catalog.GetComponentsInChildren<MeshRenderer>();
 Debug.Log("Models "+models.Length+" "+models[0].name+" "+models[0].bounds.size);
 gm.goods=new ProductData[113];
 for(int i=0;i<113;i++){
 string code="SKU"+i.ToString("000");
 var r=models.First(x=>x.name==code);
 var o=Object.Instantiate(r.gameObject);o.name=code;o.transform.position=Vector3.zero;
 var render=o.GetComponent<MeshRenderer>();var ink=Mat(code,Color.HSVToRGB(i*.618034f%1,.78f,.84f));
 render.sharedMaterials=r.sharedMaterials.Select(m=>m.name=="Paper"?white:m.name=="Ink"?ink:m.name=="Gold"?gold:cap).ToArray();
 var root=new GameObject(code);o.transform.SetParent(root.transform,true);
 root.transform.localScale=Vector3.one*(.115f/render.bounds.size.x);
 o.transform.position-=new Vector3(render.bounds.center.x,render.bounds.min.y,render.bounds.center.z);
 var data=ScriptableObject.CreateInstance<ProductData>();data.id=i;data.title=ProductData.Names[i];data.category=i<18?"Напитки":i<40?"Бакалея":i<60?"Консервы":i<80?"Снеки":i<90?"Для дома":i<105?"Холод":"Заморозка";
 data.storage=i<90?"Сухая полка":i<105?"+4 °C":"−18 °C";data.description=data.category+" • "+data.title+" • "+data.storage;
 data.barcode=(4607000000000L+i).ToString();data.price=125+i*57%915;data.cost=data.price*6/10;data.demand=.42f+i%7*.09f;data.weight=.13f+.09f*(i%10);data.life=i<90?18:i<105?3:7;
 data.size=render.bounds.size;data.model=PrefabUtility.SaveAsPrefabAsset(root,"Assets/Prefabs/"+code+".prefab");
 Object.DestroyImmediate(root);AssetDatabase.CreateAsset(data,"Assets/ScriptableObjects/"+code+".asset");gm.goods[i]=data;
 }
 var pos=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Models/Register.fbx"));
 foreach(var r in pos.GetComponentsInChildren<MeshRenderer>())r.sharedMaterials=r.sharedMaterials.Select(m=>m.name=="Paper"?white:m.name=="Keys"?gold:m.name=="LED"?gm.glow:m.name=="Steel"?cap:m.name=="Screen"?gm.goods[1].model.GetComponentInChildren<Renderer>().sharedMaterials[0]:cap).ToArray();
 gm.register=PrefabUtility.SaveAsPrefabAsset(pos,"Assets/Prefabs/Register.prefab");Object.DestroyImmediate(pos);
 var anim=AnimatorController.CreateAnimatorControllerAtPath("Assets/Animations/Visitor.controller");
 var clip=new AnimationClip();clip.SetCurve("Корзина",typeof(Transform),"localPosition.y",new AnimationCurve(new Keyframe(0,.68f),new Keyframe(.45f,.71f),new Keyframe(.9f,.68f)));
 var settings=AnimationUtility.GetAnimationClipSettings(clip);settings.loopTime=true;AnimationUtility.SetAnimationClipSettings(clip,settings);
 AssetDatabase.CreateAsset(clip,"Assets/Animations/Carry.anim");anim.AddMotion(clip);gm.walk=anim;
 PrefabUtility.SaveAsPrefabAsset(gm.gameObject,"Assets/Prefabs/Market.prefab");
 foreach(var path in paths)EditorSceneManager.SaveScene(scene,path);
 EditorBuildSettings.scenes=paths.Select(p=>new EditorBuildSettingsScene(p,true)).ToArray();
 PlayerSettings.companyName="Market 24";PlayerSettings.productName="Night Shift";PlayerSettings.fullScreenMode=FullScreenMode.Windowed;PlayerSettings.defaultScreenWidth=1280;PlayerSettings.defaultScreenHeight=720;
 AssetDatabase.SaveAssets();EditorSceneManager.OpenScene(paths[0]);Debug.Log("PREPARED");
 }
 public static void Test(){Prepare();SessionState.SetInt("nightTest",1);EditorApplication.EnterPlaymode();}
 static void Check(){
 int n=SessionState.GetInt("nightTest",0);if(n==0)return;
 if(n==3&&!EditorApplication.isPlayingOrWillChangePlaymode){SessionState.SetInt("nightTest",0);EditorApplication.Exit(0);return;}
 if(!EditorApplication.isPlaying||!GameManager.Main)return;
 if(n==1){SessionState.SetInt("nightTest",2);GameManager.Main.Smoke();}
 else if(n==2&&Time.time>3){Debug.Log("PLAY PASS");SessionState.SetInt("nightTest",3);EditorApplication.ExitPlaymode();}
 }
 public static void Build(){
 var report=BuildPipeline.BuildPlayer(paths,"Windows/Night Shift.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
 if(report.summary.result!=BuildResult.Succeeded)throw new System.Exception("Build failed");
 }
}
