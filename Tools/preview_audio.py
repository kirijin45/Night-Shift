from pathlib import Path
import struct,numpy as np,wave,json
r=22050
root=Path("Assets/Resources")
bank={}
for name in ['Soundtrack','DialogueRU']:
 with (root/(name+'.bytes')).open('rb') as f:
  while a:=f.read(1):
   k=f.read(a[0]).decode()
   n=struct.unpack('<i',f.read(4))[0]
   x=np.frombuffer(f.read(n*2),dtype='<i2').astype(float)/32768
   assert n==len(x) and n>.1*r and np.abs(x).max()<.99 and np.std(x)>.002 and not k in bank,k
   bank[k]=x
manifest=json.loads(Path('Tools/Voices.json').read_text(encoding="utf-8"))
assert len(manifest)==235 and all(i['key'] in bank for i in manifest)
print('Validated', len(bank),'clips')
print('Voice duration',sum(len(bank[i['key']]) for i in manifest)/r)
dest=Path('Audio');dest.mkdir(exist_ok=True)
def write(name,data):
 data=data/np.abs(data).max()*.88
 with wave.open(str(dest/(name+'.wav')),'wb') as w:
  w.setparams((2,2,r,0,'NONE','NONE'))
  w.writeframes((data*32767).astype('<i2').tobytes())
def track(name,start,gain,pan=0,length=None,fade=.025,phone=False):
 i=int(start*r);samples=bank[name];n=min(len(buf)-i,int(length*r) if length else len(samples))
 x=np.resize(samples,n)
 if phone:
  freqs=np.fft.rfftfreq(n,1/r);x=np.fft.irfft(np.fft.rfft(x)*(1-1/(1+(freqs/195)**4))/(1+(freqs/4580)**6),n)
 a=np.arange(n)/r
 x*=np.minimum(1,np.minimum(a,a[-1]-a)/fade)*gain
 buf[i:i+n]+=x[:,None]*np.sqrt([1-pan,1+pan])
 return start+n/r
buf=np.zeros((r*33,2))
track('rain',0,.17,.21,33,1);track('cool',0,.065,-.5,23,1.3);track('mist',0,.175,0,33,1)
track('slide',.6,.27,.54);track('bell',.84,.17,.56)
track('npc0',2.2,.72,-.23);track('foil',3.9,.26,-.1);track('drawer',4.5,.39);track('coin',4.88,.28,-.35)
t=track('c0_0',6,.98,.04,phone=True)
t=track('c0_1i',t+.32,.78,-.13)
t=track('c0_3',t+.4,.96,.04,phone=True)
track('glass',t-2,.36,.19,34-t,1.05);track('thunder',t,.49,-.29)
track('whisper',t+1.6,.64,-.66);track('pulse',t+2,.49,0,30-t,1.9)
write('NightShift-RU',buf)
buf=np.zeros((r*60,2))
for name,start,gain,pan,duration,fade in [('mist',0,.5,-.22,46,3),('glass',7,.38,.21,36,4),('pulse',16,.55,.04,27,3),('hunt',24,.67,-.03,18,3),('sun',39,.74,.1,21,3.8)]:track(name,start,gain,pan,duration,fade)
write('NightShift-Score',buf)

# Phone preview, with a stereo approximation of the in-game bell.
buf=np.zeros((r*15,2))
track('rain',0,.085,.33,15,1)
a=np.arange(int(.47*r))/r
rng=np.random.default_rng(35)
for j in range(20):
 i=int(r*(.55+(j//10)*.76+j%10*.048))
 x=2*np.pi*(812 if j%2==0 else 1074)*a
 pulse=.24*np.exp(-16*a)*(np.sin(x)+.43*np.sin(2.061*x)+.24*np.sin(3.43*x))+.065*np.exp(-148*a)*rng.uniform(-.5,.5,len(x))
 buf[i:i+len(a)]+=pulse[:,None]*[.28,.45]
track('drawer',2.45,.17,.35,length=.31)
t=track('nightline0',3.08,.88,.15,phone=True)
track('drawer',t+.37,.19,.34,length=.31)
track('feet',t+.87,.46,-.43)
write('NightShift-Call',buf)
