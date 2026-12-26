import bpy,bmesh,math,os
from mathutils import Matrix,Vector,Euler
from math import sin,cos,pi
col=bpy.data.collections.new("PaymentKit")
bpy.context.scene.collection.children.link(col)
materials={}
colors={'Skin':'cf926c','Lip':'924a40','Hair':'372526','Coat':'287068','Zip':'9aabad','Denim':'283a52','Boot':'221e25','White':'fff1d2','Eye':'281e1b','Black':'122129','Red':'bd4233','Gold':'dd973d','Blue':'2c7d91','Glass':'102732','Glow':'63f5c2','Rubber':'2c3539','Sleeve':'204649','Trim':'c4c6ac','Nail':'edbb98','Oak':'a36742','Crust':'e2a958','Bread':'c87e31','Green':'668849','Metal':'58676d'}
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
part('TillHousing')
rounded('Rubber',0,0,0,.62,.365,.019)
rounded('Metal',0,0,.093,.62,.366,.032)
for s in [-1,1]:
 box('Rubber',s*.301,0,.058,.018,.35,.093)
 for i in range(12):box('Black',s*.267,.142-i*.012,.126,.041,.005,.002)
rounded('Black',0,.056,.125,.451,.183,.022)
rounded('Glass',0,.056,.147,.418,.15,.006)
box('Black',0,-.116,.126,.32,.034,.005)
box('Gold',0,-.134,.129,.312,.003,.004)
for s in [-1,1]:disk('Metal',s*.228,-.127,.125,.009,.004)
finish()
part('TillDrawer')
rounded('Black',0,0,0,.569,.302,.026)
for s in [-1,1]:
 box('Metal',s*.279,0,.038,.012,.303,.063)
 box('Rubber',0,s*.148,.038,.561,.012,.063)
for j in range(7):box('Metal',-.27+j*.09,.065,.044,.005,.164,.043)
for j in range(5):box('Metal',-.27+j*.135,-.079,.044,.005,.119,.043)
box('Metal',0,-.018,.046,.541,.006,.048)
for j in range(6):
 x=-.225+j*.09
 box('Skin',x,.067,.029,.074,.139,.007)
 for k in range(4):box('White',x,.064,.033+k*.002,.074,.138,.0015)
 box('Metal',x,.13,.055,.029,.019,.016)
for j in range(4):
 x=-.2025+j*.135
 for side in [-1,1]:
  for k in range(4):disk(['Oak','Trim','Zip','Gold'][j],x+.028*side,-.071,.026+.004*k,[.019,.022,.018,.024][j],.004,24)
rounded('Rubber',0,-.157,.005,.586,.028,.084)
box('Zip',0,-.174,.047,.236,.014,.014)
finish()
part('PosBase')
rounded('Rubber',0,0,0,.244,.403,.038,.025)
rounded('Metal',0,0,.038,.24,.396,.023,.023)
rounded('Black',0,0,.061,.23,.391,.019,.02)
rounded('Glass',0,.073,.08,.203,.121,.005)
rounded('Rubber',0,.158,.08,.185,.049,.007)
for j in range(4):
 disk('Glow',-.032+j*.021,.159,.087,.004,.002)
for s in [-1,1]:
 box('Zip',s*.106,-.08,.085,.006,.193,.011)
 for j in range(8):box('Black',s*.12,-.125+j*.014,.049,.005,.007,.01)
box('Black',0,-.202,.033,.162,.005,.014)
finish()
part('KeyCap');rounded('Coat',0,0,0,.056,.04,.016,.008);finish()
part('ReceiptUnit')
rounded('Rubber',0,0,0,.236,.223,.122,.019)
rounded('Metal',0,.048,.122,.23,.117,.028,.015)
rounded('Black',0,-.053,.121,.23,.088,.017)
box('Glass',0,-.011,.141,.174,.017,.007)
for j in range(33):box('Zip',-.08+.005*j,-.018,.143,.003,.004,.003)
for j in range(3):disk('Glow',-.09+j*.014,.087,.15,.003,.003)
finish()
part('PayTray')
rounded('Black',0,0,0,.247,.202,.013,.024)
rounded('Coat',0,0,.013,.234,.186,.007,.015)
for s in [-1,1]:
 box('Metal',s*.117,0,.02,.009,.182,.019)
 box('Metal',0,s*.096,.02,.224,.009,.019)
finish()
part('DebitCard')
rounded('Coat',0,0,0,.153,.096,.005,.008)
for j in range(4):box('Blue',0,.037-j*.004,.0052,.137,.001,.0004)
box('Gold',-.046,.004,.0055,.027,.02,.001)
for i in [-1,1]:
 box('Oak',-.046+i*.005,.004,.0061,.0009,.019,.0003)
 box('Oak',-.046,.004+i*.004,.0061,.026,.0008,.0003)
disk('Red',.042,-.028,.005,.012,.001);disk('Gold',.056,-.028,.006,.012,.001)
finish()
part('TenderNote')
box('White',0,0,.0007,.147,.073,.0014)
box('Coat',0,0,.0015,.141,.067,.0004)
box('White',0,0,.0018,.136,.061,.0004)
for s in [-1,1]:
 for j in range(3):box('Coat',0,s*(.024+j*.003),.0022,.13,.001,.0003)
 disk('Coat',s*.052,0,.002,.013,.0007,16)
for j in range(8):box('Coat',-.031+j*.009,0,.0021,.001,.037,.0003)
disk('White',0,0,.0023,.022,.0006)
finish()
for i,c in enumerate(['Oak','Trim','Zip','Gold']):
 part('Coin'+str(i));r=[.019,.022,.018,.024][i]
 disk(c,0,0,0,r,.005)
 disk('Coat',0,0,.005,r*.83,.001)
 for j in range(20):
  a=j*pi/10;disk(c,r*.89*cos(a),r*.89*sin(a),.005,.0008,.0006,8)
 finish()
part('PaperRoll')
loft('White',[(0,.047,.047),(.139,.047,.047)],32);disk('Oak',0,0,.139,.023,.003);disk('Black',0,0,.142,.017,.001);finish()
out=os.path.join(bpy.app.tempdir,"PaymentKit")
try:
 for i,obj in enumerate(col.objects):obj.location=(i%4*.76,i//4*.55,0)
 scene=bpy.data.scenes.new("PaymentKit")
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
