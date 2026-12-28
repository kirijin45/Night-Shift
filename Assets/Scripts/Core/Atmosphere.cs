using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
public class Atmosphere:MonoBehaviour {
 public void Setup(Camera eye){
 var cam=eye.GetUniversalAdditionalCameraData();cam.renderPostProcessing=true;cam.antialiasing=AntialiasingMode.FastApproximateAntialiasing;
 var v=gameObject.AddComponent<Volume>();v.isGlobal=true;v.priority=10;
 var p=ScriptableObject.CreateInstance<VolumeProfile>();v.sharedProfile=p;
 var glow=p.Add<Bloom>();glow.intensity.Override(.294f);glow.threshold.Override(1.02f);glow.scatter.Override(.64f);
 var grade=p.Add<ColorAdjustments>();grade.contrast.Override(11);grade.saturation.Override(-9);grade.postExposure.Override(-.31f);
 var balance=p.Add<WhiteBalance>();balance.temperature.Override(-3);balance.tint.Override(2);
 var tm=p.Add<Tonemapping>();tm.mode.Override(TonemappingMode.Neutral);
 var grain=p.Add<FilmGrain>();grain.intensity.Override(.066f);
 var edge=p.Add<Vignette>();edge.intensity.Override(.286f);edge.smoothness.Override(.55f);
 }
}
