import bpy,bmesh,math,os
from mathutils import Matrix,Vector,Euler
from math import sin,cos,pi
col=bpy.data.collections.new("FreightKit")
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

part('CaseShell')
box('Kraft',0,0,.005,.458,.327,.01)
for side in [-1,1]:
 box('Kraft',0,side*.159,.176,.46,.009,.352)
 box('Kraft',side*.225,0,.176,.01,.309,.352)
 box('Crease',0,side*.164,.012,.458,.001,.005)
 for x in [-.218,.218]:box('PaperEdge',x,side*.164,.18,.002,.001,.341)
 for j in range(52):box('Crease',-.22+j*.0086,side*.159,.352,.003,.006,.001)
 for j in range(36):box('Crease',side*.224,-.15+j*.0085,.352,.006,.003,.001)
 for x in [-.197,-.167]:
  box('Ink',x,side*.164,.244,.005,.002,.048)
  for q in [-1,1]:shape('Ink',(x+q*.005,-side*.164,.265),(.004,.002,.016),(0,-q*.74,0))
 box('Ink',-.182,side*.164,.217,.048,.002,.005)
 box('Tape',side*.231,0,.307,.001,.052,.086)
 box('Ink',side*.231,0,.218,.001,.111,.022)
 box('Crease',side*.231,0,.224,.002,.101,.005)
for x in [-.075,.075]:box('PaperEdge',x,0,.111,.004,.31,.21)
box('PaperEdge',0,0,.111,.432,.004,.21)
finish()
for n,w,d in [('MainFlap',.458,.16),('SideFlap',.302,.115)]:
 part(n)
 box('Kraft',0,d*.5,0,w,d,.005)
 box('Crease',0,.003,.0027,w,.004,.001)
 box('PaperEdge',0,d,.0001,w,.002,.004)
 for j in range(29):box('Crease',-w*.48+j*w*.034,d+.001,.0001,.003,.001,.003)
 finish()
part('ParcelTape')
box('Tape',0,0,.002,.458,.052,.003)
for y in [-.021,0,.021]:box('PaperEdge' if y else 'Crease',0,y,.0038,.456,.002,.0005)
for j in range(10):box('Crease',-.202+.045*j,.012,.004,.018,.002,.001)
finish()
part('SafetyKnife')
rounded('Hazard',0,0,0,.173,.033,.026,.008)
rounded('Rubber',.012,0,.024,.122,.021,.005,.006)
for j in range(8):box('Metal',.018+j*.007,0,.03,.003,.018,.003)
rounded('Black',-.018,0,.027,.037,.026,.009,.005)
box('Zip',-.097,0,.011,.036,.019,.002)
box('Metal',-.083,0,.012,.018,.028,.008)
finish()
part('WoodSkid')
for x in [-.51,0,.51]:
 box('Oak',x,0,.012,.162,.804,.024)
 for z in [-.32,0,.32]:box('Kraft',x,z,.065,.147,.147,.083)
for j in range(6):
 z=-.34+j*.136
 box('Crust',0,z,.121,1.21,.117,.03)
 for x in [-.51,0,.51]:disk('Metal',x,z,.136,.006,.001,8)
finish()
part('RollerBed')
for s in [-1,1]:
 box('Metal',0,s*.305,.706,2.77,.066,.132)
 box('Hazard',0,s*.34,.732,2.77,.005,.028)
 for j in [-1,0,1]:
  box('Metal',j*1.29,s*.266,.338,.076,.076,.676)
  box('Black',j*1.29,s*.266,.033,.11,.11,.065)
 box('Black',0,s*.262,.205,2.65,.029,.045)
for j in range(40):
 x=-1.324+j*.068
 ring=bmesh.ops.create_cone(bm,cap_ends=True,cap_tris=False,segments=12,radius1=.031,radius2=.031,depth=.546,matrix=Matrix.Translation((x,0,.741))@Matrix.Rotation(pi/2,4,'X'))
 for v in ring['verts']:
  for f in v.link_faces:tint(f,'Zip')
finish()
part('DepotDesk')
box('Oak',0,0,.877,1.82,.81,.065)
box('Metal',0,0,.836,1.796,.78,.024)
for s in [-1,1]:
 for t in [-1,1]:box('Enamel',s*.819,t*.32,.412,.068,.066,.824)
 box('Rubber',0,s*.348,.791,1.697,.047,.097)
box('Enamel',0,0,.187,1.69,.67,.031)
finish()
part('ReceivingPad')
rounded('Black',0,0,0,.358,.244,.03,.017)
rounded('Enamel',0,0,.03,.358,.244,.015,.017)
rounded('Glass',-.018,0,.045,.287,.208,.006)
for j in range(3):disk(['Glow','Gold','Red'][j],.152,.06-.06*j,.045,.012,.006)
finish()
part('BayShutter')
for j in range(15):
 box('Metal',0,0,.095+j*.196,3.8,.064,.192)
 box('Zip',0,-.041,.014+j*.196,3.8,.024,.028)
box('Rubber',0,0,.029,3.8,.109,.058)
finish()
part('CourierVan')
box('Rubber',0,0,.407,2.29,4.63,.297)
box('White',0,.64,.558,2.42,3.38,.12)
box('Metal',0,.64,.636,2.34,3.36,.038)
for s in [-1,1]:
 box('White',s*1.17,.64,1.63,.092,3.38,2.18)
 box('Enamel',1.22*s,.64,1.8,.014,3.31,.45)
 box('Zip',1.11*s,.646,1.13,.027,3.31,.046)
 box('Red',s*1.153,-1.067,.936,.072,.036,.32)
 box('Hazard',s*1.153,-1.067,1.135,.072,.036,.06)
 for z in [-.29,1.87]:
  for key,rad in [('Rubber',.36),('Metal',.19)]:
   ring=bmesh.ops.create_cone(bm,cap_ends=True,cap_tris=False,segments=20,radius1=rad,radius2=rad,depth=.24,matrix=Matrix.Translation((s*(1.076 if key=='Rubber' else 1.09),-z,.376))@Matrix.Rotation(pi/2,4,'Y'))
   for v in ring['verts']:
    for f in v.link_faces:tint(f,key)
box('White',0,2.31,1.64,2.32,.08,2.16)
box('White',0,.64,2.711,2.45,3.41,.079)
box('Enamel',0,3.08,.973,2.27,1.51,.849)
box('Glass',0,2.92,1.826,2.22,1.146,.951)
box('Enamel',0,2.92,2.325,2.32,1.191,.096)
box('Black',0,-1.116,.482,2.49,.18,.142)
box('Glow',0,-.857,2.654,1.47,.114,.035)
finish()
out=os.path.join(bpy.app.tempdir,"FreightKit")
try:
 for i,obj in enumerate(col.objects):obj.location=(i%4*4.2,i//4*3.1,0)
 scene=bpy.data.scenes.new("FreightKit")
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
