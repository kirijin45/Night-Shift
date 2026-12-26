import hashlib,sys,os,struct,json,re
from pathlib import Path
sys.path.insert(0,sys.argv[1])
import numpy as np
from piper_tts import PiperVoice, SynthesisConfig
models={}
rows=json.loads(Path('Tools/Voices.json').read_text(encoding="utf-8-sig"))
out=Path(sys.argv[1])/'takes14b'
out.mkdir(exist_ok=True)
bank=bytearray()
for i,row in enumerate(rows):
 key=row['key']
 name='irina' if row['sex']=='i' else 'denis' if key.startswith(('npc','cash','card','bye','thanks','double')) or key.endswith('p') else 'dmitri'
 if name not in models:
  models[name]=PiperVoice.load(str(Path(sys.argv[1])/('ru_RU-'+name+'-medium.onnx')))
 v=models[name]
 target=out/(key+hashlib.sha1(str(row).encode()).hexdigest()[:10]+'.pcm')
 if not target.exists():
  line=row['text'].replace('CAM','камера').replace('М7','эм семь').replace('24/7','двадцать четыре на семь')
  haunt=key.startswith('nightline')
  guest=key.startswith(('npc','cash','card','bye'))
  line=line.replace('Илья… Он','Илья. Он').replace('Выкиньте её.','Выбросьте её.').replace('…','.')
  parts=[]
  phrases=re.split(r'(?<=[.!?…]) +',line)
  if len(phrases)>1 and len(phrases[0])<9:phrases[:2]=[' '.join(phrases[:2])]
  for j,phrase in enumerate(phrases):
   if not phrase:continue
   pace=(1.08 if haunt else .983 if guest else 1.012)-row['rate']*.026
   pace+=.035 if phrase.endswith('…') else -.042 if phrase.endswith(('?','!')) else .014*(j%2)
   conf=SynthesisConfig(length_scale=pace,noise_scale=.51 if name=='dmitri' else .61,noise_w_scale=.64)
   y=np.concatenate([a.audio_float_array for a in v.synthesize(phrase,syn_config=conf)])
   ix=np.flatnonzero(abs(y)>.004)
   y=y[max(0,ix[0]-840):ix[-1]+1470]
   shift=1+(row['pitch']-1)*(.5 if guest else .33)
   if haunt:shift*=.925 if i%2 else .96
   ratio=(v.config.sample_rate/22050)*np.clip(shift,.88,1.1)
   y=np.interp(np.arange(0,len(y)-1,ratio),np.arange(len(y)),y)
   y-=np.mean(y)
   y*=.116/max(.001,np.sqrt(np.mean(y*y)))
   y=.93*np.tanh(y*1.14)
   y[:125]*=np.linspace(0,1,125);y[-235:]*=np.linspace(1,0,235)
   parts.append(y)
   if j and haunt:parts[-1]*=.83
   pause=.48 if phrase.endswith('…') else .32 if haunt else .188 if phrase.endswith('?') else .142
   parts.append(np.zeros(int(pause*22050)))
  y=np.concatenate(parts[:-1])
  if haunt:
   rng=np.random.default_rng(i)
   hiss=rng.normal(size=len(y))
   y=y*.95+np.roll(y,2431)*.085+.0014*(hiss-np.roll(hiss,1))
   y=np.clip(y,-.96,.96)
  target.write_bytes((y*32767).astype('<i2').tobytes())
 b=target.read_bytes()
 bank+=bytes([len(key)])+key.encode()+struct.pack('<i',len(b)//2)+b
 if i%20==0:print(i,key,flush=True)
assert len(rows)==235
Path('Assets/Resources/DialogueRU.bytes').write_bytes(bank)
print('COMPLETE',len(bank))
