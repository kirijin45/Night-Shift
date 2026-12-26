from pathlib import Path
import numpy as np, wave, json, struct,sys
R=22050
pi=np.pi
rng=np.random.default_rng(312)
def tsec(seconds):return np.arange(round(seconds*R))/R
def tone(t,h):return np.sin(2*pi*h*t)
def norm(x):return x/max(1e-8,np.abs(x).max())
def noise(t,f=5000,width=0):
 a=np.fft.rfftfreq(len(t),1/R)
 q=1/(1+(a/f)**4)
 if width:q*=1-1/(1+(a/width)**4)
 return norm(np.fft.irfft(np.fft.rfft(rng.normal(size=len(t)))*q,n=len(t)))
def ramp(t,d=.012):return np.clip(np.minimum(t,t[-1]-t)/d,0,1)
def once(x,seconds):return np.exp(-x/seconds)
class Bank:
 def __init__(self,name):
  self.out=open('Assets/Resources/'+name+'.bytes','wb')
  self.count=self.sec=0
 def push(self,key,x,peak=.8):
  assert np.isfinite(x).all() and np.max(np.abs(x))>.0001,key
  pcm=(norm(x)*peak*32760).astype('<i2')
  self.out.write(struct.pack('<B',len(key))+key.encode()+struct.pack('<i',len(pcm))+pcm.tobytes())
  self.count+=1
  self.sec+=len(x)/R
 def done(self):
  self.out.close();print(self.count,round(self.sec,2))
def voices(root):
 b=Bank('DialogueRU')
 for row in json.loads(Path('Tools/Voices.json').read_text(encoding='utf8')):
  k=row['key']
  with wave.open(str(root/(k+'.wav'))) as w:
   assert w.getframerate()==R and w.getnchannels()==1 and w.getsampwidth()==2
   x=np.frombuffer(w.readframes(w.getnframes()),dtype='<i2').astype(float)/32768
  v=np.flatnonzero(abs(x)>.003)
  x=x[max(0,v[0]-780):v[-1]+2200]
  p=row['pitch']
  x=np.interp(np.arange(0,len(x),p),np.arange(len(x)),x)
  x=np.tanh(x*min(8,.168/np.std(x)))
  t=np.arange(len(x))/R
  if k=='tape':
   x=np.interp(t+.00054*tone(t,3.8)+.0001*tone(t,22),t,x)+.019*noise(t)
  if k in ('whisper','doll','vent','faceless','forest','smile'):
   x=x*.6+noise(t,8000,1600)*np.abs(x)*2.1
   for ms in (.051,.113):x[round(ms*R):]+=.32*x[:-round(ms*R)]
  b.push(k,x*ramp(t,.008),.91)
 b.done()
def music(b):
 # Common clock, 12 bars at 90 BPM. Wrap all instrument tails into the next cycle.
 for track in ('mist','glass','pulse','hunt','sun','station0','station1','station2'):
  radio=track.startswith('station')
  beats=64 if radio else 48
  bpm={'station0':96,'station1':120,'station2':80}.get(track,90)
  beat=60/bpm
  buf=tsec(beat*beats)*0
  def hit(at,midi,kind,amp,d=1):
   t=tsec(d*beat);f=440*2**((midi-69)/12)
   if kind=='keys':
    x=(tone(t,f)+.27*tone(t,f*2.002)+.14*tone(t,f*3)+.09*tone(t,f*5.013))*once(t,d*.138)*ramp(t,.009)
   if kind=='pad':
    x=(tone(t,f-.29)+tone(t,f+.29)+.32*tone(t,f*2)+.18*tone(t,f*3+.4))*np.sin(pi*t/(d*beat))**1.8
   if kind=='bass':
    x=np.tanh(1.7*tone(t,f)+.46*tone(t,f*2))*ramp(t,.05)*once(t,d*.35)
   if kind=='kick':x=tone(t,47+77*once(t,.032))*once(t,.112)*ramp(t,.005)
   if kind=='hat':x=noise(t,9400,4900)*once(t,.04)*ramp(t,.004)
   if kind=='snare':x=(noise(t,5200,740)+.33*tone(t,185))*once(t,.094)*ramp(t,.002)
   buf[(round(at*beat*R)+np.arange(len(t)))%len(buf)]+=amp*x
  roots={'station0':[50,46,53,48],'station1':[45,48,50,43],'station2':[53,48,50,46],'sun':[53,48,46,53]}.get(track,[50,46,43,45])
  for bar in range(beats//4):
   a=bar*4;r=roots[bar%4];major=r%12 in (0,5,10)
   chord=[0,4 if major else 3,7,11 if major else 10,14]
   if track=='mist':
    for n in (0,7,14):hit(a-.5,r+n-12,'pad',.22,5.75)
    if bar%3!=1:hit(a+1.5,r+12+chord[bar%4],'keys',.37,5)
   if track=='glass':
    hit(a,r+12,'pad',.26,6);hit(a+.25,r+13,'pad',.19,5)
    for n in range(3):hit(a+[.5,2.25,3][n],r+[19,26,13][n],'keys',.2,3)
   if track=='pulse':
    for n in (0,.75,2,2.75,3.5):hit(a+n,r-12,'bass',.47 if n%2==0 else .22,.74)
    hit(a,0,'kick',.47);hit(a+2,0,'kick',.37)
   if track=='hunt':
    for n in range(8):
     hit(a+n*.5,r+[0,7,12,13,7,0,1,7][n],'bass',.42,.51)
     hit(a+n*.5+.25,0,'hat',.26,.24)
    for n in (0,1.5,2.5,3):hit(a+n,0,'kick',.68)
    hit(a+3,0,'snare',.49)
   if track=='sun' or radio:
    for n in chord[:4]:hit(a-.24,r+n,'pad',.102,4.7)
    for j in range(4):
     if j==3 and bar%2:continue
     n=chord[(bar+j*2+(1 if track=='station2' else 0))%5]
     hit(a+j+(.25 if j==1 else 0),r+12+n,'keys',.34 if j==0 else .21,3.5)
    if radio:
     for n in [0,2,3.5]:
      hit(a+n,r-12+(7 if n==3.5 else 0),'bass',.29,1.2)
      hit(a+n,0,'kick',.32)
     for n in (1,3):hit(a+n,0,'snare',.23)
     for j in range(8):hit(a+j*.5,0,'hat',.23 if j%2 else .12,.25)
  buf+=np.roll(buf,round(R*beat*.75))*.17+np.roll(buf,round(R*beat*1.5))*.09
  b.push(track,np.tanh(buf),.8)
def room(b):
 t=tsec(8);slow=tone(t,.125)
 for key,x in {
  'cool':tone(t,52)+.31*tone(t,104)+.13*tone(t,163)+noise(t,545)*.62,
  'buzz':tone(t,100)+.5*tone(t,200)+.23*tone(t,300)+.21*noise(t,4800),
  'draft':noise(t,433,78)*(.76+.3*slow)+.14*noise(t,2630,790),
  'rain':noise(t,5400,340)*(.71+.1*slow)+.25*noise(t,431),
  'ventfan':noise(t,610,166)*(.74+.24*tone(t,7))+.13*tone(t,144),
  'pipe':noise(t,155,33)+.11*tone(t,81)+.059*tone(t,212),
  'static':noise(t,6800)*(.63+.25*tone(t,5))}.items():b.push(key,x,.66)
 def fx(key,d,fn):
  u=tsec(d);b.push(key,fn(u)*ramp(u,.007))
 fx('thunder',6,lambda u: (noise(u,138)+.21*noise(u,2300)*once(u,.4))*once(u,2.44)*(.8+.24*tone(u,3.4)))
 fx('pass',5,lambda u:(noise(u,2350)+.34*tone(u,93-u*3.1))*np.exp(-(u-2.6)**2*.81))
 fx('steam',2.8,lambda u: (noise(u,6900,1110)*(.61+.23*tone(u,11))+.19*tone(u,92)+noise(u,277))*ramp(u,.34))
 fx('slide',1.18,lambda u:(noise(u,1400)+.17*tone(u,234+4*tone(u,3)))*ramp(u,.32)+.33*tone(u,90)*np.exp(-((u-.97)/.04)**2))
 fx('creak',1.65,lambda u:(tone(u,321+5*tone(u,.72))+.32*tone(u,651)+noise(u,625))*(.4+.22*tone(u,11))*ramp(u,.4))
 fx('print',.65,lambda u: (noise(u,2900)+.29*tone(u,389)+.25*tone(u,845))*(.75+.23*tone(u,41)))
 fx('foil',.51,lambda u:noise(u,7500,1210)*abs(noise(u,27))*ramp(u,.11))
 fx('coin',.63,lambda u:sum(tone(u,h) for h in (1567,2144,3322,4673))*once(u,.109)+noise(u,7400)*once(u,.043))
 fx('drawer',.56,lambda u:(noise(u,2240)+.29*tone(u,87))*(once(u,.09)+np.exp(-((u-.38)/.05)**2))+.4*noise(u,536))
 fx('crackle',.87,lambda u:noise(u,7300)*np.maximum(0,noise(u,52))**3)
 fx('knock',1.46,lambda u:(tone(u,478)+.37*tone(u,604)+noise(u,2400))*once(u%.47,.058))
 fx('feet',.38,lambda u:(noise(u,730)+.5*tone(u,91))*once(u,.073)+noise(u,2200)*np.exp(-((u-.12)/.04)**2)*.34)
 fx('beat',.6,lambda u:(tone(u,62)+.24*noise(u,125))*(once(u,.089)+.64*np.exp(-((u-.205)/.06)**2)))
 fx('drip',1,lambda u:tone(u,606+288*u)*once(u,.082))
 fx('bell',1.27,lambda u:tone(u,988)*once(u,.28)+tone(u,784)*np.exp(-np.maximum(0,u-.22)/.32)*(u>.22))
if __name__=='__main__':
 voices(Path(sys.argv[1]))
 b=Bank('Soundtrack');music(b);room(b);b.done()
