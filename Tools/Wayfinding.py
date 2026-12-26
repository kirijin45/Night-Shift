from PIL import Image,ImageFont,ImageDraw,ImageFilter
from pathlib import Path
import math,random
r=random.Random(37)
dest=Path("Assets/Resources/Wayfinding")
dest.mkdir(exist_ok=True)
iv='#fff0c8';a='#ff6739';b='#5ddbce';bg='#0c2127';dark='#0b151a'
def start(w,h,c=bg):
 global I,D
 I=Image.new("RGBA",(w,h),c);D=ImageDraw.Draw(I)
def rect(x,y,w,h,c,rad=0):
 D.rounded_rectangle((x,y,x+w,y+h),radius=rad,fill=c)
def typeface(t,x,y,w,h,c=iv,font="impact"):
 f=ImageFont.truetype("C:/Windows/Fonts/"+font+".ttf",max(100,h*2))
 u,v,e,g=f.getbbox(t);mask=Image.new("L",(e-u,g-v))
 ImageDraw.Draw(mask).text((-u,-v),t,font=f,fill=255)
 I.paste(c,(x,y,x+w,y+h),mask.resize((w,h),Image.Resampling.LANCZOS))
def save(name,glow=0):
 if glow:
  from PIL import ImageChops
  glowmap=I.convert('RGB').point(lambda k:max(0,k-100))
  I.paste(ImageChops.add(I.convert('RGB'),glowmap.filter(ImageFilter.GaussianBlur(glow))))
 I.save(dest/(name+'.png'))
def sun(x,y,s):
 for j in range(10):
  dy=(j-4.5)/5
  w=int((1-dy*dy)**.5*s)
  rect(x-w,y+dy*s,w*2,s*.142,['#ffdb85','#ffcb67','#ffa656','#ff8d48','#ff7242','#ff563b','#f34534','#e03630','#c82a33','#a22636'][j],2)
 for k in [-1,0,1]:
  u=x+s*k*.49;v=y+s*(.06 if k==0 else .34)
  for j in range(4):
   h=s*(.12+j*.066)
   D.polygon([(u-h,v+s*j*.145+h),(u,v+s*j*.145-h*.6),(u+h,v+s*j*.145+h)],bg)
  rect(u-.04*s,v+.3*s,.08*s,s*.7,bg)
start(2048,320)
for y in [13,299]:rect(0,y,2048,5,b)
sun(192,148,125)
typeface("ТРАССА",371,55,930,205)
rect(1352,49,287,219,a,24);typeface("М7",1388,77,212,162,iv,"arialbd")
typeface("24",1714,52,232,140,b,"arialbd");typeface("ЧАСА",1717,219,228,41,b,"arialbd")
save("Mile",12)
for side,word in enumerate(["КОФЕ","ВЫПЕЧКА"]):
 start(928,184)
 for x in [30,870]:
  for j in range(3):rect(x,54+j*32,36,13,a,4)
 typeface(word,160,40,608,102,iv,'ARIALNB');save('Side'+str(side),11)
for n,word in enumerate(['НАПИТКИ','ПРОДУКТЫ','ПЕКАРНЯ','СКЛАД','ПЕРСОНАЛ','ПРИЁМКА']):
 start(1024,196)
 accent=[b,'#ffb74f','#ff7350','#fab848',b,'#ffb74f'][n]
 rect(0,0,192,196,accent)
 typeface(['01','02','03','А','Б','02'][n],34,41,122,110,bg)
 typeface(word,248,53,570,90,iv,'ARIALNB')
 for k in range(2):
  x=892+k*42
  D.line([(x,75),(x+31,105),(x+62,75)],fill=accent,width=13)
 rect(190,189,840,7,accent)
 save('Bay'+str(n))
for i,w in enumerate(['ОТКРЫТО','ЗАКРЫТО']):
 start(700,232,dark)
 D.rounded_rectangle((9,9,690,222),98,outline=b if not i else a,width=9)
 typeface(w,70,62,555,104,'#ff6243' if not i else iv,'ARIALNB');save('Open'+str(i),12)
start(900,260,dark);typeface("ОПАСНО",51,35,800,102,'#ffc450',"ARIALNB")
typeface("ВЫСОКОЕ НАПРЯЖЕНИЕ",64,167,773,58,iv,"ARIALNB");save("Danger")
start(680,920,'#e7cc91')
rect(25,25,630,870,'#134146')
sun(335,309,247)
for j in range(25):
 x=j*26+25;h=r.randint(70,260)
 D.polygon([(x,590),(x+16,590-h),(x+30,590)],bg)
rect(25,555,630,339,bg)
D.polygon([(290,555),(352,555),(539,706),(139,706)],'#e37b49')
for j in range(4):rect(318,564+35*j,10+j*3,20,iv)
typeface('СЕВЕР',94,739,496,75,iv,'arialbd')
typeface("ДОРОГА К МОРЮ",151,838,376,25,'#fab454','arialbd')
save("North")
start(900,1024,(0,0,0,0))
typeface("НОЧНАЯ",32,160,820,341,'#ffefce')
typeface("СМЕНА",32,535,820,373,'#f66036')
for j in range(4400):
 x=r.randrange(900);y=r.randrange(910)
 if I.getpixel((x,y))[3]:rect(x,y,r.randrange(1,6),r.randrange(1,4),(24,17,14,r.randrange(50,213)))
rect(33,67,86,13,a);rect(33,95,86,13,a)
typeface('ТРАССА   М7',149,60,277,49,'#ffcb94','ARIALNB')
rect(457,88,395,3,'#ecad77')
save("TitleInk")
start(560,128,bg)
typeface('М7',27,22,90,80,a,'arialbd')
typeface('ПРИДОРОЖНЫЙ МАРКЕТ',149,44,381,42,iv,'ARIALNB')
save("Brand")
