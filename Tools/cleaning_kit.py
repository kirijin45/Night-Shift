import bpy,bmesh,math,os
from mathutils import Matrix,Vector,Euler
from math import sin,cos,pi
col=bpy.data.collections.new("CleaningKit")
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


part("WashPole")
for z,r,h,c in [(0,.014,1.51,'Zip'),(.015,.021,.12,'Enamel'),(.145,.019,.023,'Hazard'),(.66,.021,.34,'Rubber'),(1.25,.021,.27,'Enamel'),(1.51,.024,.021,'Hazard')]:disk(c,0,0,z,r,h,16)
for j in range(13):disk('Metal',0,0,.68+j*.024,.022,.005,16)
finish()
part("FlatMop")
rounded("Enamel",0,0,.026,.441,.149,.032,.026)
rounded("White",0,0,.004,.473,.173,.024,.016)
for j in range(32):
 for k in [-1,1]:ball("Zip" if j%3==0 else "White",((j-15.5)*.0145,.081*k,.014),(.018,.049,.023))
for i in [-1,1]:
 rounded("Hazard",i*.17,0,.058,.066,.094,.012)
 box("Black",.042*i,0,.072,.014,.055,.04)
ball("Rubber",(0,0,.074),(.073,.073,.063));finish()
part("SweepHead")
rounded("Oak",0,0,.087,.338,.075,.035)
for j in range(23):
 for k in range(3):shape("Gold" if (k+j)%4 else "Crust",((j-11)*.015,(k-1)*.025,.046),(.014,.023,.089),((k-1)*.13,-(j-11)*.009,0))
disk('Red',0,0,.12,.034,.048);finish()
part("Scoop")
rounded('Enamel',0,0,.003,.302,.25,.012)
for i in [-1,1]:box('Enamel',i*.145,-.024,.039,.011,.197,.073)
box('Black',0,.12,.008,.299,.024,.009)
box('Enamel',0,-.12,.045,.30,.012,.09)
rounded('Rubber',0,-.21,.067,.042,.212,.031)
finish()
part("Scrubber")
rounded('Green',0,0,0,.168,.104,.014)
rounded('Gold',0,0,.014,.168,.105,.041,.018)
for i in range(24):disk("Crust",sin(i*4)*.068,cos(i*13)*.037,.055,.002+i%3*.001,.001,8)
finish()
part("MistBottle")
loft("White",[(0,.04,.034),(.01,.048,.04),(.129,.043,.039),(.178,.019,.023),(.211,.018,.021)])
disk("Enamel",0,0,.037,.046,.078)
disk("Hazard",0,0,.198,.023,.019)
rounded("Enamel",0,.017,.217,.047,.127,.039)
box("Red",0,.083,.237,.036,.027,.027)
shape("Red",(0,-.047,.196),(.019,.015,.066),(.32,0,0))
finish()
part("DustVac")
rounded("Rubber",0,0,.003,.32,.115,.043)
rounded("Red",0,0,.046,.28,.1,.036)
for j in range(8):box('Black',(j-3.5)*.027,.049,.061,.014,.007,.023)
for k in [-1,1]:ball("Black",(k*.102,.061,.03),(.061,.059,.059))
disk("Metal",0,0,.071,.037,.052)
finish()
part("DustMotor")
loft("Red",[(0,.041,.041),(.025,.069,.069),(.168,.065,.065),(.196,.042,.042)])
for i in range(8):disk("Rubber",0,0,.03+i*.011,.071,.004)
disk("Glow",0,0,.147,.068,.011)
finish()
part("RefuseSack")
loft("Black",[(0,.11,.11),(.046,.179,.154),(.24,.18,.166),(.349,.106,.102),(.387,.038,.038),(.455,.088,.084)],13)
disk("Hazard",0,0,.378,.046,.017)
for i in range(10):
 a=i*pi/5
 ball("Rubber",(.163*cos(a),.145*sin(a),.16),(.049,.039,.243),(.12,0,a))
finish()
part("WashPail")
loft("Hazard",[(0,.122,.122),(.012,.13,.13),(.257,.17,.17),(.266,.18,.18),(.283,.177,.177),(.284,.161,.161),(.032,.114,.114)],32)
for i in [-1,1]:
 box("Metal",.172*i,0,.32,.013,.014,.235)
 ball("Black",(.172*i,0,.224),(.022,.038,.038))
rounded("Rubber",0,0,.427,.358,.026,.027)
for j in range(5):box("Ink",0,-(.142+j*.005),.091+j*.032,.045 if j%2 else .072,.007,.006)
finish()
part("WastePaper")
for j in range(5):shape('White' if j%2 else 'Red',((j-2)*.021,0,.028),(.039,.109,.013),(.17*j,.37*sin(j*4),.15*j))
finish()
part("GlassChip")
for i in range(3):shape("Blue" if i<2 else "Zip",((i-1)*.032,.023*sin(i*3),.015),(.064,.034,.008),(.24,i*.13,i*2))
finish()
part("RottenFruit")
ball("Green",(0,0,.055),(.139,.138,.119))
for j in range(8):ball('Ink',(.053*cos(j),.053*sin(j),.061+.028*cos(j*4)),(.042,.04,.037))
box("Oak",0,0,.121,.011,.011,.058);finish()
part("UtilitySink")
rounded("Enamel",0,0,.004,1.18,.68,.827,.045)
for i in [-1,1]:
 rounded("Metal",i*.28,-.346,.08,.54,.026,.665)
 box("Zip",i*.089,-.38,.559,.03,.042,.177)
 box("White",i*.565,0,.924,.05,.694,.18)
 box("White",0,i*.321,.924,1.13,.052,.18)
rounded("Metal",0,0,.832,1.08,.61,.039)
disk("Zip",0,.244,1,.028,.53)
box("Zip",0,.102,1.514,.053,.29,.047)
disk("Zip",0,-.04,1.43,.026,.102)
for i in [-1,1]:disk("Red" if i>0 else "Blue",.17*i,.247,1,.034,.107)
finish()
out=os.path.join(bpy.app.tempdir,"CleaningKit")
try:
 for i,obj in enumerate(col.objects):obj.location=(i%4*1.55,i//4*1.35,0)
 scene=bpy.data.scenes.new("CleaningKit")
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
