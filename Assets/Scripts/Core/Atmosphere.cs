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
 var glow=p.Add<Bloom>();glow.intensity.Override(.33f);glow.threshold.Override(.87f);glow.scatter.Override(.59f);
 var grade=p.Add<ColorAdjustments>();grade.contrast.Override(13);grade.saturation.Override(-14);grade.postExposure.Override(-.34f);
 var tm=p.Add<Tonemapping>();tm.mode.Override(TonemappingMode.Neutral);
 var grain=p.Add<FilmGrain>();grain.intensity.Override(.105f);
 var edge=p.Add<Vignette>();edge.intensity.Override(.334f);edge.smoothness.Override(.55f);
 }
}
