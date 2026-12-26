using UnityEngine;
using System.Collections.Generic;
public partial class GameManager {

 System.Collections.IEnumerator SoundChecks(){
 testing=true;Begin(false);Show("");spawnIn=8000;d.nextEvent=9000;
 var levels=(float[])vol.Clone();for(int i=0;i<4;i++)vol[i]=.7f;
 Require(studio.ContainsKey("NightTuner")&&studio.ContainsKey("CeilingPA")&&studio.ContainsKey("DeskPhone"),"3 Blender emitters");
 Require(russian.Count==235&&score.Count==30,"voice and score banks");
 for(int n=0;n<14;n++){
 bool ok=russian.Has("mid"+n);
 for(int j=0;j<5;j++){
 string key="c"+n+"_"+j;
 ok&=j==1||j==2?russian.Has(key+"p")&&russian.Has(key+"i"):russian.Has(key);
 }
 Require(ok,"Russian dialogue "+(n+1));
 }
 for(int i=0;i<10;i++)Require(russian.Has("npc"+i)&&russian.Has("bye"+i)&&russian.Has("cash"+i)&&russian.Has("card"+i),"voiced customer "+i);
 for(int i=0;i<5;i++)Require(russian.Has("end"+i)&&russian.Has("mail"+i),"epilogue and mail "+i);
 bool synced=true;
 foreach(string id in new[]{"mist","glass","pulse","hunt","sun"})synced&=beds[id].clip.samples==705600;
 Require(synced,"32 second aligned stems");
 yield return new WaitForSecondsRealtime(.42f);
 eye.transform.LookAt(phonePoint);Require(AimingPhone(),"phone in reach at checkout");d.yaw=52;d.pitch=12;
 Phone();while(lifting)yield return null;Require(onPhone&&CallLine()==0,"call starts with manager");
 ScreenCapture.CaptureScreenshot("PhoneChoices.png");yield return new WaitForSecondsRealtime(.32f);Reply(1);
 yield return new WaitForSecondsRealtime(.58f);
 Require(talk.clip.name=="c0_0"&&speech.Count==2&&Time.timeScale==0,"phone queue while time paused");
 Debug.Log("M7 SOUND  "+AudioSettings.outputSampleRate+" Hz, DSP "+AudioSettings.dspTime+" voice "+talk.timeSamples);
 ScreenCapture.CaptureScreenshot("VoiceCall.png");
 yield return new WaitForSecondsRealtime(.39f);
 if(AudioSettings.dspTime>0&&talk.isPlaying){
 Require(talk.timeSamples>0&&duck<.45f,"voice advances and ducks score");
 var buffer=new float[1024];float peak=0;
 for(int f=0;f<18;f++){AudioListener.GetOutputData(buffer,0);foreach(float x in buffer)peak=Mathf.Max(peak,Mathf.Abs(x));yield return null;}
 Debug.Log("M7 SOUND peak "+peak);Require(peak>.0001f,"nonzero listener signal");
 }
 vol[2]=0;VoiceTick();Require(talk.volume==0,"dialogue mute");vol[2]=.7f;
 talk.Stop();wordDelay=0;VoiceTick();Require(talk.clip.name=="c0_1p"&&CallLine()==1,"cashier reply");
 talk.Stop();wordDelay=0;VoiceTick();Require(talk.clip.name=="c0_3"&&CallLine()==3,"manager response");
 Show("");while(lifting)yield return null;Require(!Speaking&&!onPhone&&Vector3.Distance(receiver.position,hook)<.001f,"end conversation");N.name=1;ConnectPhone();talk.Stop();wordDelay=0;VoiceTick();
 Require(talk.clip.name=="c0_1i","alternate cashier");Show("");
 for(int i=0;i<3;i++){OS.track=i;d.radio=true;MixTick();Require(tuner.clip.name=="station"+i,"radio channel "+i);}
 d.rule=10;MixTick();var a=new float[256];var b=new float[256];var song=score.Get("station2");
 song.GetData(a,song.samples-256);tuner.clip.GetData(b,0);System.Array.Reverse(a);
 Require(tuner.clip==rewind&&System.Array.TrueForAll(a,x=>!float.IsNaN(x))&&Mathf.Abs(a[110]-b[110])<.00001f,"reversed radio PCM");
 Radio();Require(!d.radio&&d.rule<0,"radio off resolves rule");
 Require(BehindWall(new Vector3(3,1,20))&&cellarVerb&&hallVerb,"wall test and reverb zones");
 Silence();Hunt(0,new(1,0,6));yield return new WaitForSecondsRealtime(.48f);
 Require(beds["hunt"].volume>0,"pursuit layer active");Clear();
 Show("Настройки");yield return null;ScreenCapture.CaptureScreenshot("SoundSettings.png");yield return new WaitForSecondsRealtime(.26f);
 vol=levels;Show("");Debug.Log("AUDIO TEST FINISHED");
 }

}
