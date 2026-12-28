# Blender 5.3. ROOT = Unity project, OUT = export directory. Uses the shared mesh/UV tools.
from pathlib import Path
src=(Path(ROOT)/'Tools/Travellers.py').read_text(encoding="utf8")
exec(src[:src.index('\n',src.index('f.smooth=True',src.index('def rod(')))])
col.name='DeadSignal'
colors.update(Soot='18181d',Tendon='714943',Hide='a69982',Oil='303134',Iris='e8ebd3',Vein='54463f',Film='343c3d')
S=(-1,1)
def line(c,p,r):
 for i,(a,b) in enumerate(zip(p,p[1:])):rod(c,a,b,r[i],r[i+1])
def rim(c,x,y,z,w,h,r,depth=0,steps=22):
 p=[(x+w*cos(a),y+depth*cos(a)**2,z+h*sin(a)) for a in (2*pi*i/steps for i in range(steps+1))]
 line(c,p,[r]*len(p))
# Cross sections of the cranium. Sculpt paired orbital cavities, brows and
# cheekbones directly into the continuous surface, retaining the UV projection.
def sculpt():
 rows=[(-.153,.024,.035,-.047),(-.144,.049,.051,-.043),(-.119,.076,.083,-.024),(-.079,.088,.098,-.016),(-.04,.092,.11,-.008),(.004,.107,.116,0),(.045,.109,.118,0),(.083,.103,.112,0),(.121,.08,.094,0),(.145,.043,.063,0),(.153,.018,.032,0)]
 steps=88
 def bell(x,z,cx,cz,w,h):return math.exp(-((x-cx)/w)**2-((z-cz)/h)**2)
 for j in range(81):
  k=min(9,j//8);u=j/8-k
  z,w,d,o=[a+(b-a)*u for a,b in zip(rows[k],rows[k+1])]
  ring=[]
  for i in range(steps):
   a=2*pi*i/steps;x=w*cos(a);y=o+d*sin(a)
   if sin(a)<0:
    t=abs(x);h=z+.002*sin(x*69)
    r=math.sqrt(((t-.045)/.036)**2+((h-.011)/.029)**2)
    q=.024*bell(t,h,.045,.011,.029,.026)-.005*math.exp(-((r-1.11)/.17)**2)
    q-=.014*bell(t,h,.047,.049+.12*(t-.046),.042,.016)
    q-=.013*bell(t,h,.066,-.028,.027,.02)
    q-=.028*bell(t,h,0,-.013,.013,.046)+.016*bell(t,h,0,-.029,.023,.012)
    q+=.011*bell(t,h,.048,-.061,.012,.021)
    q+=.008*bell(t,h,.09,.04,.019,.036)
    q+=.003*sin(300*h+cos(t*51))*bell(t,h,.03,.072,.062,.025)
    y+=q*min(1,-2*sin(a))
   y+=.00085*sin(301*x+z*48)*sin(z*218+y*68)
   ring.append(bm.verts.new((x,y,z)))
  if j==0:tint(bm.faces.new(ring[::-1]),"Hide")
  else:
   for i in range(steps):
    f=bm.faces.new((prev[i-1],prev[i],ring[i],ring[i-1]));f.smooth=True;tint(f,"Hide")
  prev=ring
 tint(bm.faces.new(prev),"Hide")
 for s in S:
  x=s*.045
  ball("Soot",(x,-.099,.011),(.066,.042,.053))
  ball("Iris",(x,-.12,.01),(.011,.005,.012))
  ball("Soot",(x,-.123,.01),(.003,.003,.008))
  ball("Soot",(s*.009,-.14,-.034),(.01,.008,.01))
  for j in range(4):
   a=.038+j*.006
   line('Vein',[(a*s,-.119,-.011),((a-.003)*s,-.118,-.022),((a+.004)*s,-.114,-.037-.004*j)],[.0017,.001,.0002])
def head(c):
 loft(c,[(-.153,.024,.035,0,-.047),(-.144,.049,.051,0,-.043),(-.119,.076,.083,0,-.024),(-.079,.088,.098,0,-.016),(-.04,.092,.11,0,-.008),(.004,.107,.116),(.045,.109,.118),(.083,.103,.112),(.121,.08,.094),(.145,.043,.063),(.153,.018,.032)],32)
for k in (0,1,6):
 part('StrayHead'+str(k))
 if k==1:sculpt()
 else:head('Hide' if k!=6 else 'Oil')
 for s in S:
  ball('Vein',(s*.103,.002,-.018),(.032,.051,.089))
  ball('Soot',(s*.115,-.009,-.017),(.016,.03,.052))
 if k==0:
  # stretched burial cloth, folds converge on the stitched seam
  for i in range(-9,10):
   u=i/10
   line('Vein' if i%4==0 else 'Ash',[(u*.085,-.077+.035*u*u,-.132),(u*.07,-.114+.04*u*u,-.068),(u*.091,-.118+.05*u*u,.006),(u*.088,-.109+.04*u*u,.084),(u*.053,-.073+.028*u*u,.128)],[.001,.002,.0012,.0016,.0001])
  for j in range(15):
   z=-.115+j*.016
   x=.013*sin(z*31);y=-.12+max(0,abs(z)-.072)*.39
   rod('Soot',(x-.012,y,z),(x+.012,y,z+.008),.002)
   rod('Copper',(x+.009,y-.003,z-.002),(x-.009,y-.003,z+.009),.0014)
 elif k==1:
  for s in S:
   for j in range(15):
    a=j*.115
    line("Soot",[(s*.038,.015,.138),(s*.102*cos(a),.106*sin(a),.1),(s*.108*cos(a),.117*sin(a),-.02),(s*.119*cos(a),.125*sin(a),-.23+rng.random()*.16)],[.014,.016,.01,.001])
 else:
  # a recessed glass objective inside a segmented ceramic mask
  for s in S:
   for i in range(5):
    x=s*(.092-i*.016)
    line("Hide",[(x,-.062,.103+i*.006),(x*.95,-.111+i*-.002,.048),(x*.8,-.123,-.036),(x*.65,-.1,-.112)],[.009,.013,.012,.003])
  for y,r,c in [(-.115,.094,"Soot"),(-.138,.086,"Metal"),(-.149,.08,"Rubber"),(-.16,.068,"Copper"),(-.166,.06,"Soot")]:
   rod(c,(0,y+.031,.023),(0,y,.023),r,r)
  for i in range(24):
   a=pi*i/12
   rod("Trim",(.071*cos(a),-.161,.023+.071*sin(a)),(.079*cos(a),-.161,.023+.079*sin(a)),.0016)
  rim("Iris",0,-.168,.023,.039,.039,.0026)
  ball("Pearl",(0,-.171,.023),(.024,.012,.024))
  ball("Iris",(-.021,-.17,.041),(.012,.006,.012))
  for i in range(-3,4):
   x=i*.012
   line("Rubber",[(x,-.122,-.067),(x,-.135,-.155),(x*1.6,-.096,-.225+.008*i),(x*2,-.04,-.218)],[.005,.005,.004,.004])
 finish()
part('IvoryJaw')
loft('Soot',[(z,w,d,0,o) for z,w,d,o in [(-.139,.018,.019,-.098),(-.119,.058,.033,-.092),(-.087,.077,.036,-.089),(-.068,.068,.025,-.103),(-.049,.011,.014,-.107)]],32)
for j in range(-12,13):
 u=j/12;x=u*.084;z=-.09+.055*u*u;y=-.12+.05*u*u
 ball("Soot",(x,y,z),(.018,.021,.081*(1-.82*u*u)))
 for s in S:
  a=z+s*.036*(1-.84*u*u)
  rod("Tendon",(x,y-.009,a),(x+.007,y-.009,a+.009*u),.005)
  t=(.013+.015*rng.random())*(1-.51*u*u)
  # uneven enamel with tapered ends and sockets
  loft('Wax',[(a-s*t*v,w,w*.96,x*(1-.08*v),y-.014-.0015*sin(v*pi)) for v,w in [(0,.002),(.25,.0039),(.73,.0031),(1,.00085)]],9)
finish()
for k in (0,1,5,6):
 part('StrayBody'+str(k))
 c='Film' if k==6 else 'Oil' if k==0 else 'Tendon' if k==5 else 'Vein'
 loft(c,[(-.12,.166,.11),(-.035,.172,.12),(.08,.13,.09),(.16,.104,.083),(.25,.135,.11),(.34,.178,.13),(.414,.218,.117),(.451,.201,.106),(.49,.117,.091),(.525,.064,.071),(.644,.046,.054)],28)
 for s in S:
  line("Hide",[(s*.012,-.124,.381),(s*.088,-.114,.43),(s*.192,-.064,.447),(s*.214,.02,.4)],[.008,.012,.016,.007])
  line('Ash',[(s*.02,-.107,.419),(s*.055,-.059,.516),(s*.051,.015,.632)],[.009,.012,.005])
  for i in range(8):
   z=.373-.031*i;w=.181-.01*i;d=.131-i*.007
   line('Hide' if k in (1,5) else 'Metal' if k==6 else 'Vein',[(s*.013,-d,z),(s*w*.49,-d*.9,z-.021),(s*w*.88,-d*.54,z-.034),(s*w,0,z-.019),(s*w*.76,d*.63,z+.015)],[.004,.008,.01,.007,.002])
  for j in range(6):
   x=s*(.019+j*.016)
   line(c,[(x,-.074,.159),(x*1.5,-.102,.021),(x*1.7,-.08,-.118),(x*1.79,-.08,-.125-rng.random()*.21)],[.014,.018,.017,.001])
  if k==6:
   for j in range(6):
    x=s*(.101+j*.013)
    line('Rubber',[(s*.03,.08,.543),(x,.132,.585+j*.022),(x*1.5,.081,.423),(x*1.3,-.069,.237-j*.024),(x,-.11,.321)],[.006]*5)
   for i in range(3):
    x=s*(.115+i*.035)
    box('Metal',x,.067,.464,.036,.052,.025)
 for i in range(14):
  ball('Vein',(0,.124-.038*abs(sin(i*.23)),.419-i*.034),(.064,.061,.037))
 finish()
part('StrayArm')
loft('Oil',[(-.34,.039,.04),(-.298,.052,.05),(-.253,.041,.044),(-.15,.048,.053),(-.09,.064,.065),(-.018,.072,.077),(.032,.061,.066),(.058,.032,.036)])
for i in range(6):
 a=i*pi/3
 rod('Vein',(.069*cos(a),.067*sin(a),-.035),(.043*cos(a+.35),.043*sin(a+.35),-.295),.007,.002)
finish()
for s in S:
 part('StrayClaw'+str((s+1)//2))
 loft("Vein",[(-.36,.031,.051),(-.31,.04,.055),(-.257,.024,.028),(-.19,.033,.038),(-.104,.046,.056),(-.062,.05,.058),(.012,.035,.038)])
 for i in range(4):
  y=(i-1.5)*.023
  z=-.48+.017*abs(i-1)
  rod("Hide",(.046*s,y,-.066),(.027*s,y*.56,-.298),.006,.002)
  points=[(.023*s,y,-.304),(.027*s,y*1.2,-.377),(.014*s,y*1.57,z+.02),(-.019*s,y*1.65,z),(-.042*s,y*1.59,z-.014)]
  line("Hide",points,[.013,.011,.009,.007,.003])
  for pt in points[1:4]:ball("Ash",pt,(.023,.022,.021))
  rod("Soot",points[-1],(-.067*s,y*1.45,z+.019),.006,.0002)
 line("Hide",[(0,-.033,-.287),(-.016*s,-.075,-.323),(-.044*s,-.083,-.355),(-.059*s,-.069,-.368)],[.021,.015,.01,.002])
 finish()
scene=bpy.data.scenes.new("М7 • Мёртвый канал")
scene.collection.children.link(col)
scene.unit_settings.system='METRIC'
for i,o in enumerate(col.objects):o.location=((i%4)*.84,0,2.4-(i//4)*.88)
bpy.context.view_layer.update()
path=str(Path(OUT)/'DeadSignal')
bpy.data.libraries.write(path+'.blend',{scene},fake_user=True,compress=True)
bpy.ops.export_scene.fbx(filepath=path+'.fbx',collection=col.name,bake_space_transform=True,use_triangles=True,bake_anim=False,add_leaf_bones=False,object_types={'MESH'})
result=dict(out=path,parts={o.name:len(o.data.vertices) for o in col.objects})
bpy.context.scene.collection.children.unlink(col)
