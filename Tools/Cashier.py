import bpy,bmesh,math,os
from mathutils import Matrix,Vector,Euler
from math import sin,cos,pi
col=bpy.data.collections.new("Cashier")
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

# +Z is the finger axis, +Y the dorsal surface. The left hand is reflected once in Unity.
from math import exp,sqrt
part("CashierArm")
rows=[(-.82,.094,.084),(-.56,.091,.081),(-.46,.085,.079),(-.388,.083,.073),(-.341,.081,.072),(-.293,.077,.068),(-.266,.073,.064),(-.24,.081,.069),(-.229,.075,.066),(-.21,.078,.068),(-.19,.07,.061),(-.163,.075,.065),(-.14,.064,.057),(-.134,.069,.061),(-.119,.067,.06),(-.114,.061,.053),(-.095,.055,.049),(-.069,.053,.045),(-.048,.052,.044),(-.044,.054,.045),(-.04,.052,.044),(-.037,.048,.041)]
loft("Sleeve",rows,44)
for v in bm.verts:
 x,y,z=v.co
 a=math.atan2(y,x)
 if z<-.11:
  k=.035*sin(a*7-z*5)+.026*sin(z*53+4*a)
  v.co.x*=1+k;v.co.y*=1+k
  v.co.z+=.006*sin(a*2+z*28)
 elif z>-.109:v.co.y*=1+.019*cos(a*22)
loft('Rubber',[(-.045,.054,.046),(-.04,.054,.046),(-.034,.052,.044),(-.032,.05,.043)],36)
loft('Stripe',[(-.056,.054,.047),(-.052,.054,.047)],36)
for i in range(32):
 a=i*pi/16
 rod("Zip",(.054*cos(a),.046*sin(a),-.063),(.054*cos(a+.087),.046*sin(a+.087),-.063),.00054)
# Hand with knuckle arch, dorsal tendons and thenar pad in one continuous surface
def bulge(x,z,h,k,a,b):return exp(-((x-h)/a)**2-((z-k)/b)**2)
levels=[(-.056,.043,.033),(-.019,.038,.026),(-.004,.037,.024),(.01,.038,.024),(.028,.042,.024),(.047,.045,.023),(.071,.044,.022),(.085,.044,.021),(.095,.043,.019),(.103,.042,.018),(.113,.041,.013),(.117,.038,.004)]
last=None
for i in range(len(levels)-1):
 for m in range(4):
  z,w,r=[a+(b-a)*m/4 for a,b in zip(levels[i],levels[i+1])]
  row=[]
  for t in range(80):
   a=t*pi/40;c=cos(a);s=sin(a)
   x=w*c;h=z
   y=r*math.copysign(abs(s)**.66,s)
   if s>0:
    for j in range(4):
     knot=(j-1.5)*.021
     y+=.0047*bulge(x,z,knot,.104,.009,.012)+.0017*bulge(x,z,knot*(.43+.58*z/.105),.069,.004,.042)
    y+=.0045*bulge(x,z,.029,.004,.009,.012)
   else:
    y-=.012*bulge(x,z,-.022,.043,.021,.033)+.005*bulge(x,z,.026,.067,.012,.042)
    y+=.004*bulge(x,z,.004,.073,.019,.018)
   h-=.011*max(0,c)**2*max(0,z/.116)**4
   row.append(bm.verts.new((x,y,h)))
  if last:
   for j in range(80):
    f=bm.faces.new((last[j-1],last[j],row[j],row[j-1]));tint(f,"Skin");f.smooth=True
  else:tint(bm.faces.new(row[::-1]),"Skin")
  last=row
tint(bm.faces.new(last),"Skin")
ball("Skin",(-.032,-.011,.052),(.039,.042,.065),(0,-.44,0))
for j in range(4):
 x=(j-1.5)*.021
 ball("Skin",(x,.0005,.104-(.008 if j==3 else 0)),(.022,.031,.023))
finish()
for n,z,r in [('FirstJoint',.035,.0109),('MiddleJoint',.024,.0097),('Fingertip',.023,.0092)]:
 part(n)
 end=n=='Fingertip'
 rows=[(-.009,.42,.49),(-.007,.74,.78),(-.003,1.02,.99),(.0001,1.06,1.03),(.004,1.03,1),(.007,.94,.96),(.012,.93,.97)] 
 if end:rows+=[(.016,.925,.94),(.02,.81,.83),(.023,.66,.68),(.025,.43,.45),(.026,.12,.17)]
 else:rows+=[(z-.006,.91,.94),(z-.003,.963,.955),(z,.99,.94),(z+.004,.86,.81),(z+.007,.58,.54),(z+.008,.31,.32)]
 loft("Skin",[(h,w*r,d*r) for h,w,d in rows],22)
 if end:
  ball("Nail",(0,.0078,.0157),(.0125,.0039,.0144),(.065,0,0))
  ball("Wax",(0,.00718,.0212),(.01,.0026,.0023),(.22,0,0))
  ball("Skin",(0,-.0056,.0145),(.015,.009,.018))
 else:
  for t in range(2):
   curve("Cheek",[(x,r*sqrt(max(.1,1-(x/r)**2))*.999,.001+t*.0015-.0009*cos(x*240+t)) for x in [i*.001 for i in range(-6,7)]],.00021)
 finish()
part('FieldWatch')
loft('Boot',[(-.109,.064,.056),(-.105,.065,.057),(-.077,.06,.054),(-.074,.059,.053)],36)
for j in range(10):
 for s in [-1,1]:
  a=.73+j*.206
  rod("Rubber",(s*.065*sin(a),.057*cos(a),-.106),(s*.061*sin(a),.054*cos(a),-.077),.0014)
for key,y,w,d,h in [("Metal",.054,.064,.017,.045),("Rubber",.063,.06,.01,.041),("Black",.069,.052,.004,.031)]:
 shape(key,(0,y,-.091),(w,d,h))
for s in [-1,1]:
 for j in range(2):ball('INOX',(.032*s,.055,-.102+j*.021),(.009,.009,.011))
 for q in [-1,1]:ball("INOX",(s*.027,.068,-.091+q*.017),(.002,.0016,.002))
shape('Stripe',(0,.071,-.078),(.024,.001,.001))
finish()


part("PatrolLight")
loft("Rubber",[(-.128,.02,.02),(-.126,.027,.027),(-.122,.027,.027),(-.116,.026,.026),(-.111,.025,.025),(.041,.024,.024),(.062,.025,.025),(.09,.039,.039),(.116,.038,.038)],44)
for j in range(26):
 a=j*2*pi/26
 rod("Metal",(.0247*cos(a),.0247*sin(a),-.096),(.0247*cos(a),.0247*sin(a),.047),.0014)
for h,r in [(-.117,.027),(-.108,.028),(.052,.026),(.086,.038),(.096,.039),(.101,.039),(.106,.039),(.112,.039)]:
 disk("Metal",0,0,h,r,.003,40)
disk("Hazard",0,0,.061,.028,.006,44)
disk("Rubber",0,0,.115,.041,.009,44)
disk("Trim",0,0,.124,.036,.003,44)
disk("Lamp",0,0,.127,.032,.002,44)
for j in range(6):
 a=j*pi/3
 disk("Pearl",.019*sin(a),.019*cos(a),.129,.006,.003,16)
disk("Black",0,0,-.129,.017,.002)
disk("Stripe",0,0,-.13,.011,.002)
ball("Rubber",(0,.026,.039),(.026,.015,.037))
ball("Stripe",(0,.032,.04),(.017,.006,.024))
finish()
out=os.path.join(bpy.app.tempdir,"Cashier")
try:
 for i,obj in enumerate(col.objects):obj.location=(i%5*5.2,i//5*5.6,0)
 scene=bpy.data.scenes.new("Cashier")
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


