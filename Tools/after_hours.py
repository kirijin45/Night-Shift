import bpy,bmesh,math,os
from mathutils import Matrix,Vector,Euler
from math import sin,cos,pi
col=bpy.data.collections.new("AfterHours")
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
def skull(c):
 loft(c,[(-.142,.045,.055,0,-.038),(-.116,.075,.088,0,-.023),(-.066,.093,.106,0,-.014),(.002,.109,.119),(.068,.107,.116),(.103,.089,.092),(.13,.05,.052),(.138,.019,.02)],24)
def eye(x,z=0):
 ball('Void',(x,-.11,z),(.062,.026,.057))
 ball('Pearl',(x,-.123,z),(.018,.009,.021))
for k in range(6):
 part('NightFace'+str(k))
 if k==0:
  skull('Wax')
  for i in range(7):
   x=(i-3)*.016
   rod('Ash',(x,-.116+.55*x*x,-.076),(x*.8,-.109,.054),.0014,.0005)
  for s in [-1,1]:
   ball('Ink',(s*.103,0,0),(.012,.036,.059))
   for i in range(4):rod('Copper',(s*.099,-.016,.031-i*.017),(s*.09,-.064,.032-i*.017),.0017)
 elif k==1:
  skull('Ash')
  for s in [-1,1]:
   eye(s*.044,.014)
   for i in range(5):rod('Void',(s*.044,-.118,.029),(s*(.035+i*.006),-.111,.056+.005*i),.0013)
  ball('Void',(0,-.027,.089),(.218,.176,.119))
  for j in range(9):rod('Void',((j-4)*.023,-.081,.11),((j-4)*.019,-.117,.067+.016*sin(j*5)),.018,.004)
 elif k==2:
  loft('Void',[(-.21,.097,.083),(-.066,.145,.143),(.076,.127,.147),(.165,.079,.084),(.196,.032,.044)])
  for s in [-1,1]:
   eye(s*.045)
   ball("Pearl",(s*.043,-.139,.018),(.009,.009,.044))
   for i in range(4):
    x=s*(.088+i*.022)
    rod('Bark',(x,0,.052+i*.053),(x+s*.033,.008,.105+i*.053),.019-.003*i,.015-.003*i)
    rod('Bark',(x,0,.052+i*.053),(x+s*(.097-i*.011),.02,.099+i*.063),.009,.001)
   for i in range(5):rod('Bark',(s*(.04+i*.018),-.134,-.037),(s*(.019+i*.019),-.119,-.237+.05*sin(i*7)),.014,.002)
 elif k==3:
  skull('Porcelain')
  for s in [-1,1]:
   ball('Copper',(s*.105,0,0),(.023,.055,.055));ball('Void',(s*.113,0,0),(.016,.022,.022))
   ball('Ink',(s*.041,-.111,.014),(.041,.009,.009))
  for p,q in [((0,-.122,-.096),(.02,-.122,-.064)),((.02,-.122,-.064),(.009,-.12,-.043)),((.009,-.12,-.043),(.074,-.092,.048)),((.053,-.103,.018),(.037,-.107,.057))]:rod('Ink',p,q,.0024)
 elif k==4:
  skull('Skin')
  for s in [-1,1]:eye(s*.043,.0)
  ball('Sleeve',(0,0,.084),(.235,.258,.137))
  ball('Sleeve',(0,-.11,.062),(.225,.179,.023))
  box('Gold',0,.128,.09,.078,.007,.021)
  rod("Ink",(-.031,-.117,-.063),(.028,-.117,-.067),.003)
 else:
  ball('Bark',(0,0,0),(.271,.291,.205))
  for s in [-1,1]:
   for i in range(3):
    x=s*(.032+i*.033)
    ball('Void',(x,-.128+i*.013,.025),(.048,.046,.048))
    ball('Ember',(x,-.151+i*.013,.027),(.023,.012,.021))
   rod('Ash',(s*.108,-.07,-.04),(s*.15,-.158,-.124),.027,.014)
   rod('Wax',(s*.15,-.158,-.124),(s*.069,-.188,-.171),.014,.001)
 finish()
part('Rictus')
for j in range(-10,11):
 x=j*.0087;z=-.078+.051*(j/10)**2;y=-.119+x*x*5.2
 ball('Void',(x,y,z),(.027,.018,.041))
 for side in [-1,1]:box('Wax',x,-y+.01,z+side*.007,.0077,.006,.009+.003*cos(5*j))
finish()
for k,c in enumerate(['Void','Bark','Void','Porcelain','Sleeve','Bark']):
 part('NightCoat'+str(k))
 loft(c,[(-.086,.164,.124),(.009,.167,.119),(.155,.121,.092),(.287,.182,.128),(.408,.21,.122),(.452,.189,.096),(.51,.092,.084),(.565,.052,.059)])
 if k==2:
  loft('Void',[(-.59,.281,.185),(-.23,.186,.137),(.192,.145,.115),(.473,.23,.118)])
  for i in range(22):
   a=i*pi/11
   rod('Bark',(.18*cos(a),.13*sin(a),.406),(.27*cos(a),.19*sin(a),-.56-.18*sin(14*a)),.026,.007)
 elif k in [3,5]:
  for j in range(7):
   for s in [-1,1]:
    rod('Copper' if k==3 else 'Ash',(0,-.123,.421-j*.039),(s*(.177-j*.008),-.067,.356-j*.041),.007,.004)
  disk('Copper',0,0,.51,.069,.056)
 else:
  for s in [-1,1]:rod('Trim',(s*.109,-.077,.477),(0,-.133,.312),.016)
  for j in range(5):disk('Copper',0,.127,.11+.052*j,.006,.012,9)
  if k==4:
   box('Trim',-.087,.121,.339,.099,.009,.057)
   box('Enamel',-.087,.127,.353,.094,.003,.018)
   for j in range(5):box('Ink',-.113+j*.012,.127,.326,.007,.003,.017)
  if k==1:
   for j in range(13):rod('Ink',((j-6)*.023,-.11,.026),((j-6)*.021,-.11,-.149-.06*sin(4*j)),.017,.003)
 finish()
for name,c in [('Ceramic','Porcelain'),('Chitin','Bark'),('Shadow','Void')]:
 for upper in [True,False]:
  part(name+('A' if upper else 'B'))
  loft(c,[(-.323,.039,.037),(-.266,.044,.043),(-.13,.061,.059),(-.033,.067,.067),(.012,.06,.062)])
  ball('Copper' if c=='Porcelain' else 'Void',(0,0,.009),(.112,.107,.108))
  if c=='Bark':
   for j in range(6):rod('Ash',(0,.043,-.035-j*.041),(0,.121,-.09-j*.042),.012,.001)
  if not upper:
   ball(c,(0,0,-.353),(.095,.069,.138))
   for j in range(5):
    x=(j-2)*.018
    rod(c,(x,0,-.38),(x*1.53,-.006,-.475+.009*abs(j-2)),.012,.008)
    rod('Wax' if c!='Porcelain' else 'Copper',(x*1.53,-.006,-.475+.009*abs(j-2)),(x*1.29,-.042,-.508),.008,.001)
  finish()
part('Grate')
box('Void',0,0,0,.803,.743,.032)
for j in range(14):box('Metal',0,j*.05-.325,-.023,.759,.021,.029)
for s in [-1,1]:
 box('Zip',s*.407,0,-.009,.036,.78,.062)
 box('Zip',0,s*.381,-.009,.838,.029,.064)
finish()
part("BlackSedan")
rounded("Void",0,0,.27,1.86,4.52,.62,.18)
rounded("Bark",0,0,.9,1.79,4.14,.137,.16)
rounded("Glass",0,-.2,1.024,1.57,2.38,.542,.26)
rounded("Void",0,-.2,1.53,1.63,2.23,.09,.24)
for s in [-1,1]:
 box("Pearl",s*.648,2.257,.702,.439,.052,.135)
 box("Red",s*.635,-2.262,.74,.512,.04,.109)
 for j in [-1,1]:
  rod("Rubber",(s*.815,1.441*j,.36),(s*.977,1.441*j,.36),.358)
  rod("Metal",(s*.978,1.441*j,.36),(s*.989,1.441*j,.36),.221)
 for j in range(7):box("Metal",0,2.262,.491+.039*j,.716,.03,.021)
finish()
out=os.path.join(bpy.app.tempdir,"AfterHours")
try:
 for i,obj in enumerate(col.objects):obj.location=(i%4*4.2,i//4*3.1,0)
 scene=bpy.data.scenes.new("AfterHours")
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
