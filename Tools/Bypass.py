import bpy,bmesh,math,os
from mathutils import Matrix,Vector,Euler
from math import sin,cos,pi
col=bpy.data.collections.new("Bypass")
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

def frond(p,q,r,color):
 p=Vector(p);q=Vector(q);v=(q-p).normalized();side=Vector((v.y,-v.x,0)).normalized()
 for s in [-1,1]:
  a=p+side*r*s*.38;b=p.lerp(q,.55)+side*r*s+Vector((0,0,-r*.55))
  vs=[bm.verts.new(x) for x in (p,a,b,q,p.lerp(q,.51)+Vector((0,0,r*.31)))]
  for i in range(4):
   f=bm.faces.new((vs[i],vs[(i+1)%4],vs[4]));tint(f,color)
  tint(bm.faces.new(vs[:4][::-1]),color)
for lod in range(3):
 part('Fir'+str(lod))
 rod('Bark',(0,0,0),(0,0,11.9),.217,.022)
 for j in range([115,69,34][lod]):
  u=j/[115,69,34][lod];z=1.45+u*10.4
  a=2.399*j+rng.uniform(-.24,.24);d=Vector((cos(a),sin(a),0))
  r=(.18+2.25*(1-u)**.69)*rng.uniform(.67,1.1)
  p=Vector((0,0,z));q=p+d*r+Vector((0,0,-.52*r+.32))
  if lod==0:rod('Bark',p,q,.032,.008)
  frond(p,q,r*.24+.053,rng.choice(['Pine','Spruce','Moss']))
  if lod<2:
   for s in [-1,1]:
    for k in range(3 if not lod else 1):
     v=.13+k*.22
     x=p.lerp(q,v)
     y=x+d*r*.44+Vector((-d.y,d.x,0))*s*(.22+.11*r)+Vector((0,0,rng.uniform(-.49,.14)))
     frond(x,y,r*.115+.047,rng.choice(['Spruce','PineTip','Moss','Pine']))
 finish()
part("Verge")
for i in range(145):
 x,y=rng.uniform(-1.2,1.2),rng.uniform(-.58,.58);h=rng.uniform(.09,.47)
 frond((x,y,0),(x+rng.uniform(-.28,.28),y+.033,h),rng.uniform(.014,.04),rng.choice(['Moss','Lichen','PineTip']))
for i in range(6):ball('Stone',(rng.uniform(-1,1),rng.uniform(-.4,.4),.017),(rng.uniform(.14,.43),.19,.13))
finish()
part("LinePole")
rod('Bark',(0,0,0),(0,0,8.6),.21,.145)
for h in (7.12,8):
 box("Oak",0,0,h,3.8,.22,.185)
 for s in [-1,1]:
  rod("Metal",(0,0,h-.68),(s*1.1,0,h),.034)
  for j in range(3):disk("Glass",s*1.56,0,h+.094+j*.058,.095,.044)
disk("Metal",.5,0,5.75,.338,1.08);disk("Trim",.5,0,6.82,.375,.069)
for i in range(4):disk("Rubber",0,0,.45+i*.29,.22,.094)
finish()
part("HVAC")
rounded("Metal",0,0,0,2.4,1.45,1.02,.051)
for j in range(21):box("Ink",0,.732,.13+j*.037,2.15,.016,.018)
for x in [-.54,.54]:
 disk('Ink',x,0,1.021,.45,.023)
 for j in range(-9,10):box('Trim',x,.043*j,1.058,.88*math.sqrt(1-(j*.1)**2),.012,.013)
 disk('Metal',x,0,1.06,.094,.034)
finish()
part("FireLadder")
for s in [-1,1]:
 rod("Metal",(s*.377,0,.21),(s*.377,0,5),.041)
 for i in range(4):rod("Metal",(s*.377,0,i+.69),(s*.377,.31,i+.69),.035)
for i in range(16):rod("Trim",(-.38,0,.34+i*.29),(.38,0,.34+i*.29),.023)
finish()
part("Bench")
for j in range(5):box("Oak",0,j*.094-.19,.49,1.89,.086,.049)
for j in range(4):box("Oak",0,-.225,.64+j*.093,1.89,.054,.084)
for s in [-1,1]:
 for j in [-1,1]:rod("Metal",(s*.76,j*.18,0),(s*.76,j*.18,.49),.035)
 rod("Metal",(s*.76,.226,.44),(s*.76,.226,.97),.038)
finish()
part('Rim')
for i,(c,x,r) in enumerate([('Tire',.116,.349),('Rubber',.12,.286),('INOX',.127,.224),('Ink',.13,.192),('Metal',.14,.082)]):
 for s in [-1,1]:
  a=Vector((0,0,0));v=Vector((s*x,0,0))
  data=bmesh.ops.create_cone(bm,cap_ends=True,segments=32,radius1=r,radius2=r,depth=x,matrix=Matrix.Translation(v*.5)@Matrix.Rotation(pi/2,4,'Y'))
  for f in set(f for v in data['verts'] for f in v.link_faces):tint(f,c);f.smooth=len(f.verts)==4
for s in [-1,1]:
 for i in range(10):
  a=i*pi/5;rod("Trim",(s*.135,.065*cos(a),.065*sin(a)),(s*.135,.2*cos(a+.18),.2*sin(a+.18)),.019,.032)
finish()
for variant in range(6):
 part("Highway"+str(variant))
 paint=['Coat','Enamel','Stripe','Shirt','NightBlue','Rust'][variant]
 long=variant in (1,3)
 pickup=variant==2
 van=variant==3
 height=2.15 if van else 1.53
 rear=2.09 if long else .2 if pickup else 1.26
 rounded(paint,0,0,.31,1.93,4.59,.546,.156)
 rounded(paint,0,0,.782,1.884,4.51,.155,.137)
 for s in [-1,1]:
  box("Rubber",0,s*2.28,.485,1.913,.14,.164)
  box("Metal",0,s*2.36,.511,1.8,.019,.04)
  box("PaperEdge",0,s*2.375,.519,.487,.024,.153)
  box("Rubber",s*.96,0,.589,.044,4.19,.046)
  for j in [-1,1]:
   rounded("Leather",s*.384,j*.476,.82,.59,.56,.47,.11)
   if pickup or van:break
  box("Glass",s*.824,(.916-rear)*.5,1.134,.034,.916+rear,.472)
  for q in [.905,-rear,-.115]:
   box(paint,s*.843,q,1.155,.044,.058,.51)
  for q in [-.816,.325]:
   if pickup and q<0:continue
   box("INOX",s*.974,q,.785,.036,.18,.032)
  rod("Metal",(s*.82,-.89,1),(s*1.02,-.94,1.08),.038)
  ball(paint,(s*1.077,-.94,1.09),(.218,.269,.145))
  box("Headlight",s*.649,2.26,.732,.491,.072,.169)
  box("Red",s*.634,-2.281,.73,.542,.062,.157)
  for q in [-1.46,1.46]:
   for i in range(15):
    a=pi*i/15
    rod("Tire",(s*.97,q+.391*cos(a),.35+.391*sin(a)),(s*.97,q+.391*cos(a+.213),.35+.391*sin(a+.213)),.029)
 for j in range(5):box("Metal",0,2.31,.642+.04*j,.723,.033,.016)
 for j in [-1,1]:
  start=1.45 if j==1 else -min(2.18,rear+.54)
  end=.92 if j==1 else -rear
  a=Vector((0,-start,.926));b=Vector((0,-end,height-.074))
  plank('Glass',a,b,1.68,.04)
  for s in [-1,1]:rod(paint,a+Vector((s*.845,0,0)),b+Vector((s*.845,0,0)),.049)
 rounded(paint,0,(.91-rear)*.5,height-.091,1.766,.996+rear,.112,.072)
 if van:box(paint,0,-.795,1.466,1.762,2.61,1.157)
 if pickup:
  box("Ink",0,-1.476,.942,1.725,1.36,.06)
  for s in [-1,1]:box(paint,.89*s,-1.459,1.018,.107,1.425,.189)
 if variant==4:
  for s in [-1,1]:
   box("White",.96*s,.016,.711,.024,2,.334)
   box("Red" if s<0 else "Blue",.34*s,.12,1.614,.673,.208,.119)
 if variant==5:
  for j in range(38):ball("Copper",(rng.choice([-1,1])*.96,rng.uniform(-1.9,1.9),rng.uniform(.46,.79)),(.041,.172,.074))
 finish()

out=os.path.join(bpy.app.tempdir,"Bypass")
try:
 for i,obj in enumerate(col.objects):obj.location=(i%5*5.2,i//5*5.6,0)
 scene=bpy.data.scenes.new("Bypass")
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
