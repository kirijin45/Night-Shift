import bpy,bmesh,math,os
from mathutils import Matrix,Vector,Euler
from math import sin,cos,pi
col=bpy.data.collections.new("OfficeKit")
bpy.context.scene.collection.children.link(col)
materials={}
colors={'Kraft':'be874e','PaperEdge':'ebc38a','Crease':'785331','Tape':'daa85e','Ink':'433124','Hazard':'ed9932','Enamel':'227372','Skin':'cf926c','Lip':'924a40','Hair':'372526','Coat':'287068','Zip':'9aabad','Denim':'283a52','Boot':'221e25','White':'fff1d2','Eye':'281e1b','Black':'122129','Red':'bd4233','Gold':'dd973d','Blue':'2c7d91','Glass':'102732','Glow':'63f5c2','Rubber':'2c3539','Sleeve':'204649','Trim':'c4c6ac','Nail':'edbb98','Oak':'a36742','Crust':'e2a958','Bread':'c87e31','Green':'668849','Metal':'58676d'}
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


part("OfficeDesk")
rounded("Oak",0,0,.848,3,1.14,.051,.035)
rounded("Ink",0,0,.823,2.95,1.1,.024)
for side in [-1,1]:
 for j in [-1,1]:
  box("Rubber",side*1.38,j*.43,.421,.084,.085,.827)
  box("Metal",side*1.38,j*.43,.054,.099,.098,.089)
 box("Metal",side*1.38,0,.198,.066,.89,.074)
box("Rubber",0,.43,.667,2.77,.093,.306)
for j in range(3):
 box("Metal",1.046,0,.192+j*.236,.52,.853,.214)
 box("Rubber",1.046,-.434,.192+j*.236,.197,.025,.039)
finish()
part("MonitorFrame")
box("Black",0,.048,0,1.41,.091,.82)
box("Metal",0,.108,0,.68,.035,.43)
for sign in [-1,1]:
 box("Rubber",sign*.693,0,0,.027,.014,.818)
 box("Rubber",0,0,sign*.398,1.387,.014,.031)
box("Black",0,0,-.418,1.396,.019,.027)
box("Glow",-.641,-.012,-.416,.032,.006,.007)
for j in range(6):box("Metal",-.56+j*.026,-.012,-.416,.016,.005,.006)
box("Metal",0,.109,-.433,.103,.071,.32)
rounded("Black",0,.032,-.61,.488,.313,.031,.053)
rounded("Metal",0,.032,-.58,.29,.198,.01,.024)
finish()
part("DeskPC")
rounded("Black",0,0,0,.292,.462,.592,.023)
box("Rubber",0,-.227,.312,.27,.016,.533)
for j in range(17):box("Metal",0,-.239,.084+j*.014,.215,.008,.006)
box("Zip",0,-.24,.51,.22,.006,.007)
for j in range(2):box("Black",.075-j*.052,-.241,.397,.032,.008,.014)
ball("Glow",(-.076,.244,.395),(.039,.01,.039))
finish()
part("KeyBoardBase")
rounded("Rubber",0,0,0,.571,.214,.027,.019)
rounded("Black",0,0,.026,.555,.192,.008)
for j in range(3):disk("Glow",.253-j*.015,.096,.033,.003,.003,8)
finish()
part("OfficeKey")
rounded("Metal",0,0,0,.032,.033,.012,.005)
rounded("Rubber",0,0,.011,.029,.03,.004,.004)
finish()
part("PointerBase")
ball("Black",(0,0,.025),(.084,.143,.05))
ball("Enamel",(0,.013,.028),(.082,.11,.053))
ball("Rubber",(0,-.034,.051),(.012,.026,.013))
for k in [-1,1]:ball("Rubber",(k*.038,0,.02),(.01,.075,.025))
finish()
part("ClickPlate")
ball("Metal",(0,0,0),(.035,.07,.012),(-.21,0,0))
finish()
part("MousePad")
rounded("Black",0,0,0,.424,.315,.005,.029)
rounded("Sleeve",0,0,.005,.414,.305,.004,.028)
for j in range(4):box("Hazard",.16-j*.013,.127,.009,.006,.021,.001)
finish()
part("Surveillance")
box("White",0,0,0,.182,.316,.145)
box("Rubber",0,.163,0,.169,.031,.127)
for s in [-1,1]:
 box("Metal",s*.096,.02,.042,.012,.365,.071)
 for j in range(6):box("Black",s*.103,-.113+j*.016,.035,.003,.007,.036)
box("White",0,.024,.084,.215,.38,.015)
for j in range(12):
 a=pi*j/6
 ball("Red",(.051*cos(a),-.182,.051*sin(a)),(.011,.005,.011))
ball("Black",(0,-.178,0),(.084,.039,.084))
ball("Glass",(0,-.19,0),(.051,.024,.051))
ball("Glow",(.065,-.183,.041),(.009,.005,.009))
disk("Metal",0,-.09,.075,.022,.235)
disk("White",0,-.09,.305,.079,.03)
finish()
part("DeskSpeaker")
rounded("Black",0,0,0,.144,.146,.271)
for z,r in [(.161,.105),(.058,.04)]:
 ball("Metal",(0,.072,z),(r,.02,r))
 ball("Rubber",(0,.082,z),(.78*r,.011,.78*r))
 ball("Black",(0,.086,z),(.38*r,.012,.38*r))
finish()
out=os.path.join(bpy.app.tempdir,"OfficeKit")
try:
 for i,obj in enumerate(col.objects):obj.location=(i%4*2.3,i//4*1.6,0)
 scene=bpy.data.scenes.new("OfficeKit")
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
