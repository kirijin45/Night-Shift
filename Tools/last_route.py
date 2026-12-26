import bpy,bmesh,math,os
from mathutils import Matrix,Vector,Euler
from math import sin,cos,pi
col=bpy.data.collections.new("LastRoute")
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
part("DutyBook")
for i in [-1,1]:
 box("Sleeve",0,0,i*.029,.415,.276,.012)
box("PaperEdge",0,0,0,.4,.269,.048)
for i in range(6):box("Copper",0,-.135,-.018+i*.006,.38,.002,.001)
box("Enamel",-.185,0,0,.043,.276,.072)
box("Wax",.014,.016,.036,.275,.173,.005)
for i in range(5):box("Ink",.004,.065-i*.021,.04,.194-i*.018,.006,.003)
for i in range(9):box("Gold",-.185,-.11+.027*i,.038,.045,.009,.006)
disk("Red",.121,-.055,.04,.034,.007)
disk("Gold",.121,-.055,.047,.021,.002)
finish()
part("RelayKey")
for i in range(28):
 a,b=i*pi/14,(i+1)*pi/14
 rod("Gold",(-.11+.06*cos(a),.06*sin(a),0),(-.11+.06*cos(b),.06*sin(b),0),.009)
rod("Gold",(-.058,0,0),(.173,0,0),.014)
for i,t in enumerate([.043,.056,.038,.06]):box("Gold",.104+i*.019,t/2,0,.013,t,.019)
for x in [-.042,-.032,.073,.08]:rod("Copper",(x,0,0),(x+.006,0,0),.021)
box("Hazard",-.11,0,0,.081,.039,.008)
finish()
part("VoiceDeck")
rounded("Metal",0,0,0,.49,.33,.109,.024)
rounded("Rubber",0,0,.106,.47,.312,.013,.022)
rounded("Ash",-.064,.032,.119,.292,.195,.012)
rounded("Glass",-.064,.032,.131,.271,.129,.006)
for x in [-.134,.006]:
 disk("Copper",x,.032,.137,.055,.005)
 disk("Wax",x,.032,.142,.037,.005)
 disk("Void",x,.032,.147,.014,.005)
 for j in range(6):
  a=j*pi/3
  disk("Black",x+.025*cos(a),.032+.025*sin(a),.148,.007,.002)
for i in range(6):rounded("Red" if i==0 else "Trim",-.177+i*.048,-.111,.12,.04,.054,.021,.007)
for i in range(13):box("Metal",.155,.112-i*.012,.121,.092,.005,.005)
disk("Black",.155,-.093,.12,.045,.029)
disk("Gold",.155,-.093,.149,.032,.003)
finish()
part("RelayPanel")
box("Metal",0,0,0,.92,.16,1.31)
box("Ink",0,.081,0,.856,.016,1.23)
for x in [-.376,.376]:
 for z in [-.56,.56]:rod("Trim",(x,-.09,z),(x,-.117,z),.023)
for i in range(3):
 x=(i-1)*.243
 box("PaperEdge",x,.108,.352,.183,.034,.31)
 for j in range(9):box("Copper",x,.154,.257+j*.023,.113,.048,.013)
 rod("Red",(x,-.12,.22),(x*.4,-.14,-.121),.012)
 box("Black",x,.098,-.276,.14,.037,.305)
 rod("Metal",(x,-.123,-.28),(x,-.23,-.163),.015)
 rod("Hazard",(x-.054,-.23,-.163),(x+.054,-.23,-.163),.026)
for i in range(17):box("Gold",-.32+i*.04,.102,-.519,.024,.024,.034)
finish()
out=os.path.join(bpy.app.tempdir,"LastRoute")
try:
 for i,obj in enumerate(col.objects):obj.location=(i%4*1.1,i//4*1.1,0)
 scene=bpy.data.scenes.new("LastRoute")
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
