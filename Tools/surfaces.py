from pathlib import Path
import zlib,struct
import numpy as np
dest=Path("Assets/Resources/Surfaces");dest.mkdir(parents=True,exist_ok=True)
rng=np.random.default_rng(312)
def png(key,planes):
 a=np.stack([np.broadcast_to(z,(n,n)) for z in planes],axis=-1).clip(0,255).astype('uint8')
 def c(t,v):
  return struct.pack('>I',len(v))+t+v+struct.pack('>I',zlib.crc32(t+v))
 b=b'\x89PNG\r\n\x1a\n'+c(b'IHDR',struct.pack('>2I5B',n,n,8,2 if len(planes)==3 else 6,0,0,0))
 raw=np.pad(a.reshape(n,-1),((0,0),(1,0))).tobytes()
 (dest/(key+'.png')).write_bytes(b+c(b'IDAT',zlib.compress(raw,3))+c(b'IEND',b''))
def noise(s,h=None):
 h=h or s
 grid=rng.standard_normal((h,s)).astype('f')
 a=x*s;b=y*h
 i=a.astype(int);j=b.astype(int);u=a-i;v=b-j
 u=u*u*(3-2*u);v=v*v*(3-2*v)
 return ((1-v)*((1-u)*grid[j,i]+u*grid[j,(i+1)%s])+v*((1-u)*grid[(j+1)%h,i]+u*grid[(j+1)%h,(i+1)%s])).astype('f')
def edge(a,w):
 return np.clip((w-abs((a+.5)%1-.5))*60+.5,0,1)
def surface(k):
 global x,y,n
 n=2048 if k=='Counter' else 1024 if k in ('Road','Stone','Brick','Tile','Ceiling','Wood','Soil') else 512
 x=np.arange(n,dtype='f')[None,:]/n;y=x.T
 fine=rng.standard_normal((n,n)).astype('f')
 gr=noise(n//5);cloud=noise(6)*.6+noise(17)*.28+noise(56)*.18
 wear=np.clip(cloud-.39,0,1)
 a=cloud*12+fine*4+gr*4
 h=a*.4;ao=250-wear*25;m=0;s=83+a
 color=(175,168,152)
 if k=='Tile':
  gap=np.maximum(edge(x*4,.014),edge(y*4,.014))
  chips=np.clip(gr-1.6,0,2)*16
  patch=rng.uniform(-8,8,(4,4))[(y*4).astype(int),(x*4).astype(int)]
  a=a*.43+patch-gap*53-chips+np.clip(fine-1.3,0,2)*9
  color=(178,173,157);s=161-wear*54-gap*90+fine*5;h=a*.18-gap*22;ao-=gap*61
 if k=='Brick':
  ty=16*y+gr*.014
  tx=x*6+(np.floor(ty)%2)*.5+gr*.009
  gap=np.maximum(edge(tx,.022),edge(ty,.055))
  tint=rng.uniform(-18,20,(16,6))[np.floor(ty).astype(int)%16,np.floor(tx).astype(int)%6]
  a=a*1.35+tint+gap*27;h=h*.94-gap*32;ao-=gap*39;s=58+a*.24;color=(139-gap*14,71+gap*33,54+gap*38)
 if k=='Road':
  ripple=noise(18)*.006+noise(91)*.0011
  fiss=np.clip((.0025-abs(x-.56-.095*np.sin(y*np.pi*2)-.024*noise(4)-ripple))*510,0,1)
  a=a*1.52-43*fiss+np.clip(fine-1.44,0,3)*31
  color=(64,67,72);h=a*.39-11*fiss;ao-=fiss*89;s=63+cloud*22
 if k=='Stone':
  joint=np.maximum(edge(x*2,.005),edge(y*2,.005))
  a+=noise(130,5)*4-29*joint;h=a*.42;ao-=joint*25;color=(145,143,134)
 if k=='Soil':
  a+=noise(90)*12;color=(57,65,41);h=a;s=40
 if k=='Ceiling':
  gap=np.maximum(edge(x*3,.015),edge(y*3,.015))
  a=.32*a-gap*62-44*np.clip((gr-1.18)*1.5,0,1)
  h=.38*a;color=(192,193,183);s=47
 if k=='Wood':
  grain=noise(8,156)*6+np.sin((y*98+cloud*.84+noise(2)*2)*6.283)*4
  a+=grain-29*edge(y*6,.013);h=a*.35;color=(137,88,54);s=90+grain
 if k in ('Metal','Counter'):
  brushed=noise(5,n//2)*7
  cut=np.maximum(0,(noise(7,n//3)-1.9))*14
  a=a*.48+brushed+cut;h=brushed*.35-cut*.67;s=162+brushed-54*wear;m=188 if k=='Metal' else 24;color=(218,220,218)
 if k=='Cloth':
  g=9*np.sin((x+y)*2*np.pi*111)+7*np.cos((x-y)*2*np.pi*91)
  a=a*.64+g;h=g*.65;color=(232,232,230);s=47
 if k=='Skin':
  a=fine*2+cloud*5+gr*2;h=gr*2;color=(250,235,225);s=69+cloud*8
 if k=='Rubber':
  color=(215,214,220);a+=gr*7;s=95-wear*49
 if k=='Pane':
  a=cloud*9;h=a*.1;s=211
  for i in range(830):
   px,py=rng.integers(10,n-11,2);r=rng.uniform(1,4)
   dy,dx=np.mgrid[-9:10,-9:10]
   dab=np.sqrt(np.clip(1-((dx/r)**2+(dy/(r*1.56))**2),0,1))
   h[py-9:py+10,px-9:px+10]+=dab*32
   a[py-9:py+10,px-9:px+10]+=dab*67
  color=(178,190,195)
 png(k,[ch+a for ch in color])
 png(k+'_Mask',[m,ao,0,s])
 dx=(np.roll(h,1,1)-np.roll(h,-1,1))/68;dy=(np.roll(h,-1,0)-np.roll(h,1,0))/68
 d=127/np.sqrt(1+dx*dx+dy*dy)
 png(k+'_N',[128+dx*d,128+dy*d,128+d])
for k in 'Tile Brick Road Stone Soil Ceiling Wood Metal Counter Cloth Skin Rubber Pane'.split():surface(k)
