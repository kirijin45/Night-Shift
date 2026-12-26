import bpy,bmesh,math,os
from mathutils import Matrix,Vector,Euler
from math import sin,cos,pi
col=bpy.data.collections.new("Travellers")
bpy.context.scene.collection.children.link(col)
materials={}
colors={'Kraft':'be874e','PaperEdge':'ebc38a','Crease':'785331','Tape':'daa85e','Ink':'433124','Hazard':'ed9932','Enamel':'227372','Skin':'cf926c','Lip':'924a40','Hair':'372526','Coat':'287068','Zip':'9aabad','Denim':'283a52','Boot':'221e25','White':'fff1d2','Eye':'281e1b','Black':'122129','Red':'bd4233','Gold':'dd973d','Blue':'2c7d91','Glass':'102732','Glow':'63f5c2','Rubber':'2c3539','Sleeve':'204649','Trim':'c4c6ac','Nail':'edbb98','Oak':'a36742','Crust':'e2a958','Bread':'c87e31','Green':'668849','Metal':'58676d'}
colors.update(Void='13121b',Wax='ccba98',Ash='93867f',Bark='392f32',Copper='a57648',Pearl='f3e8b7',Porcelain='e2d4b8',Ember='ff794d')
import random
rng=random.Random(37)
colors.update(Pine="1d3932",Moss="35503a",Spruce="213d38",Gravel="68625c",Sage="93a99a",Stripe="e3562a",Lamp="edfff4",Rust="723422",Lip="874a41",Brow="44302c",Cheek="b68065",Shirt="e6dfc9",Headlight="ffcc72",NightBlue="1a2942",Leather="472d25",Tire="191a20",INOX="b3c0bd",PineTip="47583c",Neon="ff3832",Lichen="718054",Stone="676464")
def part(name):
 global bm,n,slots
 n=name;bm=bmesh.new();slots=[]
def tint(f,key):
 if key not in slots:slots.append(key)
 f.material_index=slots.index(key)
def finish():
 mesh=bpy.data.meshes.new(n)
 for key in slots:
  if key not in materials:
   mat=bpy.data.materials.new('NS_'+key)
   mat.diffuse_color=tuple((int(colors[key][i:i+2],16)/255)**2.2 for i in [0,2,4])+(1,)
   materials[key]=mat
  mesh.materials.append(materials[key])
 bmesh.ops.recalc_face_normals(bm,faces=list(bm.faces))
 uv=bm.loops.layers.uv.new("Surface")
 for f in bm.faces:
  axis=max(range(3),key=lambda j:abs(f.normal[j]))
  for lp in f.loops:
   p=lp.vert.co
   lp[uv].uv=(p[1] if axis==0 else p[0],p[1] if axis==2 else p[2])
 bm.to_mesh(mesh);bm.free()
 mesh.validate();mesh.update()
 o=bpy.data.objects.new(n,mesh);col.objects.link(o)
 return o
def loft(key,rows,steps=16):
 last=None
 for z,rx,ry,*offset in rows:
  x,y=offset or [0,0]
  loop=[bm.verts.new((x+rx*cos(i*2*pi/steps),y+ry*sin(i*2*pi/steps),z)) for i in range(steps)]
  if last:
   for j in range(steps):
    f=bm.faces.new((last[j-1],last[j],loop[j],loop[j-1]));tint(f,key);f.smooth=True
  else:tint(bm.faces.new(loop[::-1]),key)
  last=loop
 tint(bm.faces.new(last),key)
def shape(key,p,d,rot=(0,0,0),round=False):
 mat=Matrix.Translation(p)@Euler(rot).to_matrix().to_4x4()@Matrix.Diagonal((*d,1))
 data=bmesh.ops.create_uvsphere(bm,u_segments=12,v_segments=8,radius=.5,matrix=mat) if round else bmesh.ops.create_cube(bm,size=1,matrix=mat)
 for v in data['verts']:
  for f in v.link_faces:tint(f,key);f.smooth=round
def ball(c,p,d,r=(0,0,0)):shape(c,p,d,r,True)

# local x right, Blender -Y toward customer (Unity +Z)
def box(c,x,d,h,w,l,t):shape(c,(x,-d,h),(w,l,t))
def disk(c,x,d,h,r,t,N=32):
 loft(c,[(h,r*.96,r*.96,x,-d),(h+t*.18,r,r,x,-d),(h+t*.82,r,r,x,-d),(h+t,r*.96,r*.96,x,-d)],N)
def rounded(c,x,d,h,w,l,t,r=.01):
 last=None
 for z,k in [(h,.003),(h+.002,0),(h+t-.002,0),(h+t,.002)]:
  loop=[]
  for j in range(4):
   for i in range(5):
    a=pi*.5*(j+i/4)
    loop.append(bm.verts.new((x+(1 if j in [0,3] else -1)*(w/2-r)+(r-k)*cos(a),-d+(1 if j<2 else -1)*(l/2-r)+(r-k)*sin(a),z)))
  if last:
   for j in range(len(loop)):tint(bm.faces.new((last[j-1],last[j],loop[j],loop[j-1])),c)
  else:tint(bm.faces.new(loop[::-1]),c)
  last=loop
 tint(bm.faces.new(last),c)


def rod(c,a,b,r,t=None):
 v=Vector(b)-Vector(a)
 t=t if t!=None else r
 mat=Matrix.Translation((Vector(a)+Vector(b))*.5)@v.to_track_quat('Z','Y').to_matrix().to_4x4()
 data=bmesh.ops.create_cone(bm,cap_ends=True,segments=9,radius1=r,radius2=t,depth=v.length,matrix=mat)
 for u in data['verts']:
  for f in u.link_faces:tint(f,c);f.smooth=True

def hoop(c,x,d,h,r,t=.007,N=24):
 for i in range(N):
  a,b=i*pi*2/N,(i+1)*pi*2/N
  rod(c,(x+r*cos(a),-d,h+r*sin(a)),(x+r*cos(b),-d,h+r*sin(b)),t)
def curve(c,pts,r=.008):
 for a,b in zip(pts,pts[1:]):rod(c,a,b,r)
def plank(c,p,q,w,h):
 a,b=Vector(p),Vector(q);v=b-a
 shape(c,(a+b)*.5,(w,h,v.length),v.to_track_quat('Z','Y').to_euler())

from math import exp,sqrt
def g(x,z,dx,dz,w,h):return exp(-((x-dx)/w)**2-((z-dz)/h)**2)
def facefront(x,z,female,old):
 a=abs(x)
 return (.006*g(a,z,.042,.023,.049,.015)-.008*g(a,z,.039,.001,.025,.014)
 +.012*g(a,z,.048,-.028,.034,.022)+.009*g(a,z,0,-.071,.043,.025)
 +.012*g(a,z,0,-.102,.035,.021)+(.020 if female else .026)*g(a,z,0,-.026,.012,.038)
 +.009*g(a,z,0,-.04,.016,.009)-.003*g(a,z,.035,-.069,.004,.014))
for j in range(4):
 female=j in (1,3);old=j>1
 part("Portrait"+str(j))
 rows=[(-.119,.016,.02,.055),(-.109,.034,.042,.033),(-.093,.052,.059,.02),(-.072,.066,.079,.011),(-.046,.075,.09,.005),(-.02,.081,.099,0),(.002,.081,.1,-.002),(.04,.083,.101,-.004),(.072,.081,.098,-.008),(.1,.073,.086,-.013),(.124,.052,.063,-.015),(.138,.024,.031,-.015),(.141,.004,.005,-.015)]
 rings=[]
 for k in range(len(rows)-1):
  for m in range(4):
   z,w,r,off=[a+(b-a)*m/4 for a,b in zip(rows[k],rows[k+1])]
   loop=[]
   for i in range(64):
    a=pi*i/32
    x=sin(a)*w*(.959 if female else 1);y=off+cos(a)*r
    y+=max(0,cos(a))*facefront(x,z,female,old)
    loop.append(bm.verts.new((x,-y,z)))
   if rings:
    for i in range(64):
     f=bm.faces.new((rings[-1][i-1],rings[-1][i],loop[i],loop[i-1]));tint(f,"Skin");f.smooth=True
   rings.append(loop)
 tint(bm.faces.new(rings[0]),"Skin");tint(bm.faces.new(rings[-1]),"Skin")
 for s in [-1,1]:
  ball("Skin",(s*.081,.005,-.017),(.03,.033,.063),(0,-s*.134,0))
  ball("Cheek",(s*.089,-.007,-.014),(.011,.013,.037))
  ball("Skin",(s*.010,-.109,-.041),(.017,.015,.013))
  ball("Brow",(s*.0088,-.115,-.044),(.006,.004,.0025))
  if female:ball('Gold',(s*.085,-.004,-.046),(.008,.01,.016))
  x=.034*s
  ball("White",(x,-.088,-.002),(.032,.014,.013),(0,0,s*.32))
  ball("Eye",(x,-.094,-.002),(.012,.006,.012))
  ball("Black",(x,-.097,-.002),(.0056,.002,.0067))
  ball("White",(x-.0016,-.0983,.0006),(.002,.001,.002))
  for q in [-1,1]:
   pts=[]
   for i in range(9):
    u=i/4-1
    pts.append((x+s*.015*u,-.091+.0048*u-.004*(1-u*u),-.001+q*.0055*(1-u*u)+u*.001))
   curve("Hair" if q==1 else "Skin",pts,.0012 if q==1 else .00145)
  for i in range(9):
   t=i/8
   ball("Hair",(s*(.014+.046*t),-.104+.03*t*t,.013+.006*sin(t*pi)+.002*t),(.012,.006,.004 if female else .006),(0,-.08*s,.27*s))
  if old:
   for q in range(2):curve('Cheek',[(.02*s,-.095,-.014-q*.003),(.034*s,-.093,-.017-q*.003),(.048*s,-.085,-.013-q*.003)],.00055)
  for q in [-1,1]:
   points=[]
   for t in range(13):
    u=t/12;x=s*.024*u
    z=-.068+.002*u**3+q*(.0038 if female else .0027)*(1-u**1.8)*(.74+.26*sin(u*pi*2))
    k=next(k for k in range(len(rows)-1) if rows[k][0]<=z<rows[k+1][0])
    z0,w,r,off=[a+(b-a)*(z-rows[k][0])/(rows[k+1][0]-rows[k][0]) for a,b in zip(rows[k],rows[k+1])]
    y=off+sqrt(1-(x/(w*(.959 if female else 1)))**2)*(r+facefront(x,z,female,old))
    points.append((x,-y-.001,z))
   curve("Lip",points,.0026 if female else .0021)
   if q==1:curve('Brow',[(x,y-.00045,-.068+.002*(x/.024)**2) for x,y,z in points],.00086)
 finish()
for j in range(4):
 part("Cut"+str(j))
 long=j==1;old=j==2
 loft("Hair",[(.067,.087,.106,0,.009),(.094,.088,.106,0,.011),(.126,.072,.089,0,.012),(.15,.036,.044,0,.014),(.154,.005,.009,0,.01)],24)
 for i in range(41):
  a=i*2*pi/41;u=cos(a)
  base=.011+u*.068
  if long and u<.73:base=-.172
  p=(.086*sin(a),.011-.102*cos(a),.071)
  q=(.081*sin(a),.012-.097*cos(a),base)
  if base<.064:rod("Hair",p,q,.015,.014 if long else .006)
  if long and u<.73:rod('Hair',q,(q[0]*1.17,q[1]+.01,base-rng.uniform(.012,.085)),.021,.001)
 for i in range(24):
  x=(i-11.5)/153;h=.094+rng.uniform(-.004,.012)+(.026 if old else 0)
  ball("Hair",(x,-.069+.041*(x/.08)**2,h),(.024,.068,.084 if j==3 else .061),(.48,-.64,.08))
 finish()
part('UniformCap')
loft('NightBlue',[(.032,.094,.113),(.055,.107,.116),(.103,.111,.126),(.12,.081,.097)])
ball('Leather',(0,-.113,.036),(.194,.131,.017))
ball('Gold',(0,-.119,.083),(.034,.009,.047));finish()
part("WireFrames")
for s in [-1,1]:
 hoop("Copper",s*.035,.11,-.002,.027,.0015,16)
 rod('Metal',(.062*s,-.108,-.002),(.084*s,.005,0),.002)
rod('Metal',(-.009,-.11,.003),(.009,-.11,.003),.0017)
finish()
for j in range(7):
 part("Outerwear"+str(j))
 suit=j==3;rain=j==5
 loft("Skin",[(.436,.069,.061),(.632,.053,.058)])
 loft("Denim",[(-.135,.145,.096),(-.086,.171,.118),(-.055,.168,.12)])
 low=-.175 if rain else -.058
 loft("Coat",[(low,.187,.134),(low+.014,.188,.139),(.019,.18,.13),(.048,.185,.134),(.078,.173,.125),(.097,.181,.126),(.128,.173,.123),(.24,.184,.131),(.316,.196,.137),(.381,.202,.135),(.444,.217,.122),(.467,.204,.113),(.512,.125,.09),(.525,.072,.071)],28)
 for v in bm.verts:
  x,y,z=v.co
  if .014<z<.26 and abs(y)>.068:v.co.y+=.004*sin(z*82+x*19)+.003*cos(x*33+z*48)
 loft("Coat",[(.473,.094,.099),(.541,.099,.098),(.559,.088,.087)])
 if j==1:
  ball('Coat',(0,.087,.44),(.371,.21,.252))
  for s in [-1,1]:curve('Wax',[(s*.055,-.099,.528),(s*.047,-.144,.406),(s*.063,-.15,.3)],.004)
 if not j==1:
  for s in [-1,1]:
   plank('Coat',(s*.103,-.097,.495),(s*.017,-.142,.336 if not suit else .22),.051,.019)
   shape("Coat",(s*.102,-.115,.137),(.091,.022,.111),(0,s*.08,s*.34))
   shape("Rubber",(s*.102,-.128,.175),(.091,.009,.013),(0,s*.08,s*.34))
   ball('INOX',(s*.104,-.137,.169),(.009,.005,.009))
  for i in range(6):ball("Metal",(0,-.144,.017+i*.059),(.013,.01,.013))
 else:box('Zip',0,.141,.205,.005,.008,.469)
 if j==2:
  for s in [-1,1]:
   shape('Hazard',(s*.102,-.126,.31),(.061,.014,.353),(0,s*.11,s*.32))
   shape('Trim',(s*.102,-.136,.31),(.031,.014,.342),(0,s*.11,s*.32))
  loft('Gold',[(.09,.186,.139),(.124,.189,.137)])
 if j==3:
  ball("Shirt",(0,-.122,.435),(.132,.043,.164))
  plank("Red",(0,-.144,.486),(0,-.154,.285),.038,.017)
 if j==4:
  ball('Gold',(-.112,-.127,.356),(.045,.018,.058))
  box('Black',.104,.126,.366,.083,.014,.031)
  loft('Leather',[(0,.191,.14),(.046,.195,.141)])
 if j==5:
  loft('Red',[(.474,.096,.105),(.529,.121,.126),(.565,.116,.122),(.58,.09,.094)])
  shape("Red",(.053,-.143,.374),(.071,.021,.292),(0,-.15,0))
 if j==6:
  plank('Leather',(-.167,-.11,.47),(.164,-.119,-.048),.043,.05)
  rounded("Leather",.171,.121,-.188,.192,.102,.181,.02)
 finish()
for j in [0,1]:
 part("SleeveFold"+str(j))
 loft('Coat',[(-.302,.045,.045),(-.27,.052,.05),(-.246,.061,.064),(-.216,.056,.054),(-.199,.064,.064),(-.168,.059,.065),(-.116,.064,.071),(-.076,.071,.074),(-.018,.075,.073),(.026,.066,.071),(.066,.028,.032)],18)
 if j:
  loft('Rubber',[(-.276,.053,.054),(-.248,.053,.056)])
  ball('Skin',(0,0,-.302),(.065,.092,.111))
  for i in range(4):
   d=(i-1.5)*.019;length=[.057,.072,.076,.065][i]
   rod('Skin',(0,d,-.328),(-.013,d,-.328-length*.57),.011,.009)
   rod('Skin',(-.013,d,-.328-length*.57),(-.03,d,-.328-length),.009,.007)
  ball('Skin',(-.013,-.042,-.314),(.039,.032,.072),(0,.44,0))
 finish()

part("WalkingBoot")
loft("Denim",[(-.388,.069,.076),(-.363,.073,.08),(-.349,.067,.077),(-.337,.07,.078),(-.299,.058,.068),(-.175,.068,.078),(-.112,.073,.084),(-.056,.066,.073),(-.033,.074,.077),(-.017,.067,.07),(.045,.065,.067)],24)
loft("Boot",[(-.465,.074,.139,0,-.051),(-.438,.077,.146,0,-.051),(-.397,.073,.135,0,-.048),(-.387,.072,.118,0,-.032),(-.377,.067,.085,0,-.019),(-.355,.068,.074)],28)
loft("Rubber",[(-.474,.075,.144,0,-.051),(-.47,.079,.148,0,-.051),(-.453,.079,.148,0,-.051),(-.451,.075,.144,0,-.051)],28)
for i in range(4):box("Leather",0,.101+i*.013,-.378-i*.003,.077,.006,.005)
finish()
out=os.path.join(bpy.app.tempdir,"Travellers")
try:
 for i,obj in enumerate(col.objects):obj.location=(i%5*5.2,i//5*5.6,0)
 scene=bpy.data.scenes.new("Travellers")
 scene.collection.children.link(col)
 for title,energy,lcol in [("Day",2.4,(1,.91,.74)),("Night",.31,(.39,.59,1)),("Emergency",.5,(1,.056,.016))]:
  lc=bpy.data.collections.new(title);scene.collection.children.link(lc)
  for i in range(3):
   light=bpy.data.lights.new(title,'SUN' if i==0 else 'AREA')
   light.energy=energy if not i else 940 if title!='Emergency' else 380
   light.color=lcol if i!=1 or title=='Emergency' else (.83,1,.92)
   if i:light.shape='DISK';light.size=6
   lamp=bpy.data.objects.new(title,light);lc.objects.link(lamp);lamp.location=(i*8,6,9)
   if not i:lamp.rotation_euler=(.44,-.7,.3)
  lc.hide_render=lc.hide_viewport=title!='Night'
 bpy.data.libraries.write(out+'.blend',{scene},fake_user=True,compress=True)
 for lc in list(scene.collection.children):
  if lc==col:continue
  for light in list(lc.objects):
   data=light.data;bpy.data.objects.remove(light,do_unlink=True);bpy.data.lights.remove(data)
  bpy.data.collections.remove(lc)
 bpy.data.scenes.remove(scene)
 bpy.ops.export_scene.fbx(filepath=out+'.fbx',collection=col.name,bake_space_transform=True,bake_anim=False,add_leaf_bones=False,object_types={'MESH'})
 result={'path':out,'models':len(col.objects),'faces':sum(len(o.data.polygons) for o in col.objects)}
finally:
 for ob in list(col.objects):
  mesh=ob.data;bpy.data.objects.remove(ob,do_unlink=True);bpy.data.meshes.remove(mesh)
 bpy.data.collections.remove(col)
 for mat in materials.values():
  if mat.users==0:bpy.data.materials.remove(mat)


