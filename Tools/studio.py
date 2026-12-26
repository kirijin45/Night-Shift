import bpy,bmesh,math,os
from mathutils import Matrix,Vector,Euler
from math import sin,cos,pi
col=bpy.data.collections.new("MarketStudio")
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
part('Jacket')
loft('Coat',[(-.06,.166,.126),(-.035,.188,.14),(.01,.195,.134),(.09,.177,.126),(.25,.189,.139),(.395,.214,.149),(.466,.225,.129),(.51,.168,.104),(.53,.095,.082)])
loft('Denim',[(-.135,.145,.096),(-.086,.171,.118),(-.055,.168,.12)])
loft('Skin',[(.47,.063,.071),(.62,.066,.072)])
loft('Coat',[(.45,.124,.119),(.53,.144,.123),(.58,.111,.095)])
for s in [-1,1]:
 shape('Zip',(s*.009,-.142,.214),(.004,.012,.443))
 shape('Rubber',(s*.121,-.106,.102),(.103,.016,.018),(0,s*.68,-s*.43))
shape('Gold',(0,-.154,.419),(.014,.009,.038))
shape('White',(.113,-.128,.345),(.064,.008,.024),(0,0,.32))
finish()
part('Face')
loft('Skin',[(-.132,.038,.045,0,-.043),(-.112,.074,.075,0,-.025),(-.062,.096,.091,0,-.012),(.007,.109,.106),(.086,.107,.099),(.127,.083,.086),(.15,.037,.042)],24)
for s in [-1,1]:
 ball('Skin',(s*.109,.003,-.012),(.039,.039,.08));ball('Lip',(s*.12,-.008,-.012),(.013,.019,.042))
finish()
part('Features')
for s in [-1,1]:
 ball('White',(s*.043,-.098,.004),(.048,.014,.019))
 ball('Eye',(s*.043,-.105,.004),(.016,.006,.017))
 ball('White',(s*.045,-.108,.008),(.004,.002,.004))
 ball('Hair',(s*.043,-.101,.029),(.061,.009,.011),(0,s*.1,s*.31))
ball('Skin',(0,-.108,-.018),(.033,.035,.064),(-.26,0,0))
ball('Lip',(0,-.102,-.072),(.066,.008,.009))
finish()
part('Crop')
loft('Hair',[(.057,.115,.11),(.089,.12,.115),(.138,.097,.097),(.165,.042,.044)])
for s in [-1,1]:ball('Hair',(s*.097,.009,.052),(.037,.135,.126))
for j in range(7):ball('Hair',((j-3)*.025,-.082,.091+.018*sin(j)),(.058,.058,.099),(0,-.49,0))
finish()
part('Bob')
ball('Hair',(0,.058,.006),(.264,.187,.342))
for s in [-1,1]:ball('Hair',(s*.108,-.013,-.009),(.066,.163,.294),(0,-s*.1,0))
ball('Hair',(0,-.066,.104),(.239,.124,.114),(0,.31,0));finish()
part('Hat')
loft('Coat',[(.043,.121,.121),(.101,.123,.119),(.148,.105,.101),(.175,.05,.056)])
loft('Rubber',[(.042,.125,.125),(.083,.127,.123)])
ball('Coat',(0,-.117,.05),(.242,.159,.024),(.1,0,0));finish()
part('Glasses')
for s in [-1,1]:
 for j in range(16):
  a=j*pi/8
  shape('Boot',(s*.045+.038*cos(a),-.116,.005+.029*sin(a)),(.016,.006,.004),(0,-a-pi/2,0))
 shape('Boot',(s*.09,-.058,.01),(.005,.124,.005),(0,0,s*-.18))
shape('Boot',(0,-.116,.01),(.02,.005,.005));finish()
part('Beard')
loft('Hair',[(-.152,.045,.048,0,-.048),(-.113,.083,.09,0,-.022),(-.083,.095,.095,0,-.012)])
ball('Hair',(0,-.105,-.057),(.09,.014,.019));finish()
for name,rows,key in [('Thigh',[(-.447,.066,.071),(-.382,.078,.084),(-.292,.074,.091),(-.102,.089,.111),(0,.083,.088)],'Denim'),('Calf',[(-.382,.068,.071),(-.335,.056,.064),(-.17,.071,.082),(0,.069,.074),(.044,.064,.067)],'Denim'),('Upper',[(-.324,.063,.072),(-.24,.073,.079),(-.088,.08,.092),(-.01,.084,.085),(.048,.064,.063),(.067,.029,.03)],'Coat'),('Lower',[(-.264,.048,.048),(-.23,.049,.048),(-.187,.063,.063),(-.11,.062,.067),(-.035,.074,.076),(.037,.061,.063)],'Coat')]:
 part(name);loft(key,rows)
 if name=='Lower':
  loft('Rubber',[(-.266,.048,.05),(-.231,.052,.054)])
  ball('Skin',(0,0,-.32),(.086,.109,.156))
 if name=='Calf':
  ball('Boot',(0,-.05,-.412),(.152,.291,.122));shape('Trim',(0,-.051,-.455),(.138,.249,.025))
  for j in range(3):shape('Zip',(0,-.09-j*.019,-.365-j*.006),(.074,.006,.006))
 finish()
part('Basket')
shape('Red',(0,0,-.33),(.253,.383,.017))
for s in [-1,1]:
 for j in range(5):
  shape('Red',(s*.131,0,-.33+j*.042),(.012,.403,.016))
  shape('Red',(0,s*.196,-.33+j*.042),(.276,.013,.016))
 for j in range(8):shape('Red',(s*.13,-.19+.054*j,-.247),(.013,.016,.169))
 for j in range(6):shape('Red',(-.13+.052*j,s*.195,-.247),(.014,.014,.17))
 shape('Metal',(0,s*.107,-.097),(.014,.014,.224),(s*.71,0,0))
shape('Rubber',(0,0,-.025),(.021,.088,.021));finish()

part('Cuff')
loft('Sleeve',[(-.53,.092,.084),(-.39,.084,.08),(-.24,.081,.077),(-.22,.076,.074),(-.17,.071,.066),(-.15,.077,.07),(-.122,.069,.061),(-.063,.059,.054),(-.047,.064,.057),(-.037,.058,.052),(-.028,.051,.041)])
loft('Rubber',[(-.046,.058,.05),(-.016,.052,.04)])
loft('Gold',[(-.069,.063,.056),(-.061,.062,.055)])
loft('Skin',[(-.02,.042,.032),(.027,.04,.031),(.068,.048,.03),(.108,.047,.024),(.121,.039,.018)])
ball('Skin',(-.036,-.006,.052),(.044,.045,.072),(0,-.36,0))
for j in range(4):ball('Skin',((j-1.5)*.021,.001,.109),(.028,.043,.039))
finish()
for end in [0,1]:
 part('Tip' if end else 'Knuckle')
 loft('Skin',[(-.009,.006,.006),(-.005,.011,.011),(.005,.012,.011),(.022,.0105,.0105),(.029,.009,.009),(.033,.005,.006)],12)
 if end:ball('Nail',(0,.009,.019),(.014,.004,.017))
 finish()
part('Watch')
loft('Boot',[(-.116,.079,.072),(-.08,.071,.066)])
shape('Metal',(0,.067,-.098),(.081,.022,.052))
shape('Black',(0,.08,-.098),(.073,.008,.043))
for s in [-1,1]:shape('Gold',(s*.04,.07,-.098),(.008,.01,.015))
finish()
part('Scanner')
for i,c in enumerate(['Black','Metal','Rubber','Glass']):
 shape(c,(0,0,i*.006),(.38-i*.034,.315-i*.03,.009))
for s in [-1,1]:
 shape('Zip',(s*.172,0,.017),(.016,.274,.007))
 for j in range(8):shape('Black',(s*.171,-.105+j*.03,.022),(.012,.006,.003))
shape('Red',(0,0,.024),(.26,.008,.004));finish()
part('Bakery')
shape('Oak',(0,0,.41),(1.72,.8,.82))
for j in range(15):shape('Crust',(-.81+j*.115,-.408,.42),(.017,.018,.78))
for j in range(3):
 z=.83+j*.276
 shape('Oak',(0,0,z),(1.8,.89,.036))
 shape('Trim',(0,-.45,z), (1.81,.026,.057))
 for i in range(6):
  for k in range(2):
   x=-.707+.28*i;y=-.201+.39*k
   ball('Bread',(x,y,z+.089),(.243,.315,.14),(0,0,.22))
   for l in range(3):ball('Crust',(x,y-.061+l*.061,z+.149-.006*abs(l-1)),(.165,.022,.02),(0,0,-.32))
for s in [-1,1]:
 for t in [-1,1]:shape('Black',(s*.855,t*.405,1.25),(.038,.038,.87))
shape('Black',(0,0,1.69),(1.84,.93,.12));shape('Gold',(0,-.469,1.655),(1.84,.008,.021));finish()
part('Trolley')
for s in [-1,1]:
 for j in range(8):shape('Zip',(s*.272,0,.49+j*.056),(.013,.827,.012))
 for j in range(13):shape('Metal',(s*.272,-.4+j*.066,.691),(.011,.013,.41))
 for j in [-1,1]:
  shape('Metal',(s*.25,j*.336,.295),(.033,.033,.458))
  ball('Rubber',(s*.25,j*.336,.069),(.068,.135,.135))
  for k in range(8):shape('Metal',(0,j*.411,.49+k*.056),(.56,.013,.013))
 shape('Metal',(s*.256,.45,.731),(.028,.03,.617),(-.3,0,0))
shape('Red',(0,.532,1.02),(.58,.05,.05))
for j in range(11):shape('Metal',(-.25+j*.05,0,.49),(.012,.84,.012))
finish()
part('Vending')
shape('Red',(0,0,1.05),(1.27,.85,2.1));shape('Black',(-.146,-.431,1.22),(.914,.05,1.55))
for j in range(5):
 for i in range(5):
  x=-.487+i*.169;z=.54+j*.284
  loft(['Gold','Green','Red','Blue','Crust'][(j*3+i)%5],[(z,.063,.063,x,-.487),(z+.182,.063,.063,x,-.487)])
  loft('White',[(z+.064,.064,.064,x,-.487),(z+.11,.064,.064,x,-.487)])
 shape('Metal',(-.146,-.493,.51+j*.284),(.905,.151,.032))
shape('Black',(.47,-.44,1.27),(.263,.045,.57));shape('Glow',(.47,-.466,1.47),(.19,.012,.089))
for i in range(12):shape('Zip',(.403+i%3*.065,-.475,1.35-i//3*.078),(.053,.018,.05))
shape('Rubber',(-.147,-.44,.25),(.861,.06,.22));finish()
part('Vent')
shape('Metal',(0,0,0),(.62,.54,.04))
for i in range(14):shape('Black',(0,-.221+.033*i,-.023),(.53,.016,.009))
finish()
out=os.path.join(bpy.app.tempdir,"MarketStudio")
try:
 for i,obj in enumerate(col.objects):obj.location=(i%6*2.15,i//6*2.15,0)
 bpy.data.libraries.write(out+'.blend',{col},fake_user=True,compress=True)
 bpy.ops.export_scene.fbx(filepath=out+'.fbx',collection=col.name,bake_space_transform=True,bake_anim=False,add_leaf_bones=False,object_types={'MESH'})
 result={'path':out,'models':len(col.objects),'faces':sum(len(o.data.polygons) for o in col.objects)}
finally:
 for ob in list(col.objects):
  mesh=ob.data;bpy.data.objects.remove(ob,do_unlink=True);bpy.data.meshes.remove(mesh)
 bpy.data.collections.remove(col)
 for mat in materials.values():
  if mat.users==0:bpy.data.materials.remove(mat)
