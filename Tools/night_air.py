import bpy,bmesh,math,os
from mathutils import Matrix,Vector,Euler
from math import sin,cos,pi
col=bpy.data.collections.new("NightAir")
bpy.context.scene.collection.children.link(col)
materials={}
colors={'Kraft':'be874e','PaperEdge':'ebc38a','Crease':'785331','Tape':'daa85e','Ink':'433124','Hazard':'ed9932','Enamel':'227372','Skin':'cf926c','Lip':'924a40','Hair':'372526','Coat':'287068','Zip':'9aabad','Denim':'283a52','Boot':'221e25','White':'fff1d2','Eye':'281e1b','Black':'122129','Red':'bd4233','Gold':'dd973d','Blue':'2c7d91','Glass':'102732','Glow':'63f5c2','Rubber':'2c3539','Sleeve':'204649','Trim':'c4c6ac','Nail':'edbb98','Oak':'a36742','Crust':'e2a958','Bread':'c87e31','Green':'668849','Metal':'58676d'}
colors.update(Void='13121b',Wax='ccba98',Ash='93867f',Bark='392f32',Copper='a57648',Pearl='f3e8b7',Porcelain='e2d4b8',Ember='ff794d')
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
 bm.to_mesh(mesh);bm.free()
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
part("NightTuner")
rounded("Oak",0,0,-.17,.632,.229,.34,.031)
box("Ink",0,.117,0,.599,.013,.299)
for i in range(19):
 box("Crease",-.157,.127,-.124+i*.0137,.245,.01,.006)
for x in [-.282,-.032]:
 box("Gold",x,.128,0,.006,.008,.263)
box("Glass",.135,.128,.071,.272,.016,.096)
for i in range(26):
 box("Glow",.017+.0093*i,.139,.081,.002,.003,.035 if i%5==0 else .015)
box("Red",.162,.142,.074,.005,.006,.084)
for i in range(4):
 x=.052+i*.059
 rod("Rubber",(x,-.118,-.046),(x,-.163,-.046),.026)
 rod("Trim",(x,-.163,-.046),(x,-.168,-.046),.021)
 box("Ink",x,.17,-.036,.003,.003,.016)
for i in range(6):box("Wax",.023+i*.043,.139,-.112,.035,.038,.024)
rod("Metal",(.182,.056,.17),(.392,.056,.506),.006)
ball("Gold",(.392,.056,.506),(.019,.019,.019))
finish()
part("CeilingPA")
disk("Metal",0,0,0,.251,.089)
disk("Ink",0,0,-.009,.231,.011)
for i in range(-16,17):
 box("Trim",0,.013*i,-.012,2*(.22**2-(.013*i)**2)**.5,.006,.006)
for i in range(8):
 a=pi*i/4
 disk("Black",.24*cos(a),.24*sin(a),-.004,.006,.005)
disk("Ember",.188,0,-.023,.011,.009)
finish()
part("DeskPhone")
rounded("Ink",0,0,-.067,.4,.32,.115,.035)
rounded("Rubber",0,0,.04,.382,.299,.019,.034)
for i in range(12):
 x=(i%3-1)*.056
 rounded("Hazard" if i==11 else "Wax",x,.105-i//3*.044,.059,.046,.037,.018,.007)
 box("Ink",x,.105-i//3*.044,.079,.014,.006,.002)
for s in [-1,1]:
 disk("Black",s*.151,-.091,.066,.059,.069)
 disk("Metal",s*.151,-.091,.133,.05,.009)
rounded("Sleeve",0,-.093,.138,.407,.106,.056,.043)
for i in range(65):
 def curl(j):return (-.191-.026*sin(j*.056),.077-.004*j+.012*cos(j*1.04),.081+.012*sin(j*1.04))
 rod("Rubber",curl(i),curl(i+1),.004)
finish()
out=os.path.join(bpy.app.tempdir,"NightAir")
try:
 for i,obj in enumerate(col.objects):obj.location=(i%4*1.1,i//4*1.1,0)
 scene=bpy.data.scenes.new("NightAir")
 scene.collection.children.link(col)
 bpy.data.libraries.write(out+'.blend',{scene},fake_user=True,compress=True)
 bpy.data.scenes.remove(scene)
 bpy.ops.export_scene.fbx(filepath=out+'.fbx',collection=col.name,bake_space_transform=True,bake_anim=False,add_leaf_bones=False,object_types={'MESH'})
 result={'path':out,'models':len(col.objects),'faces':sum(len(o.data.polygons) for o in col.objects)}
finally:
 for ob in list(col.objects):
  mesh=ob.data;bpy.data.objects.remove(ob,do_unlink=True);bpy.data.meshes.remove(mesh)
 bpy.data.collections.remove(col)
 for mat in materials.values():
  if mat.users==0:bpy.data.materials.remove(mat)
