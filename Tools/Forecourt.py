import bpy,bmesh,math,os
from mathutils import Matrix,Vector,Euler
from math import sin,cos,pi
col=bpy.data.collections.new("Forecourt")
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

part("BayTrim")
for s in [-1,1]:
 x=1.31*s
 for j in range(34):
  box("Ink",x,.475,.148+j*.053,.019,.017,.031)
 box("INOX",x,.462,1.05,.053,.019,1.89)
 box("Enamel",x,.476,.152,.073,.02,.22)
for j in range(4):
 z=.35+j*.52
 box("Metal",0,.529,z,2.669,.011,.068)
 box("Trim",0,.539,z+.032,2.67,.022,.009)
 box("Ink",0,.539,z-.032,2.67,.023,.009)
 for s in [-1,1]:box("Trim",s*.42,.418,z+.063,.014,.206,.078)
 for k in range(3):box("Stripe",(k-1)*.84+.329,.542,z,.061,.008,.092)
box("Rubber",0,.381,.13,2.665,.18,.26)
box("Metal",0,.478,.217,2.668,.02,.039)
box("Stripe",0,.31,1.884,2.68,.016,.026)
for j in range(21):box("Metal",0,-.262,.12+j*.086,2.574,.01,.012)
finish()
part("Compressor")
rounded("Metal",0,.08,.008,.972,.916,.278,.026)
for i in range(8):box("Ink",-.071,.548,.051+.025*i,.711,.024,.014)
box("Glass",.37,.551,.176,.141,.032,.066)
for s in [-1,1]:
 box("Lamp",.424*s,.435,1.104,.026,.032,1.55)
 box("Rubber",.454*s,.444,1.104,.017,.088,1.555)
finish()
part("ChillerTrim")
for s in [-1,1]:
 box("Rubber",s*.447,0,0,.032,.035,1.54)
 box("INOX",s*.418,0,0,.022,.03,1.54)
 box("Metal",0,0,s*.752,.908,.034,.042)
 rod('Trim',(.365,0,s*.293),(.365,-.1,s*.293),.022)
rod('Metal',(.365,-.103,-.301),(.365,-.103,.301),.024)
finish()
part("Batten")
rounded('INOX',0,0,-.048,2.694,.346,.092,.03)
for i in [-1,1]:
 for j in [-1,1]:box("Rubber",1.24*i,.074*j,-.079,.054,.084,.085)
for j in range(13):box("Trim",-.99+j*.165,0,-.066,.01,.311,.043)
finish()
part("Tube")
for j in [-1,1]:rod("Lamp",(-1.22,.074*j,-.092),(1.22,.074*j,-.092),.027)
finish()
part("Espresso")
rounded('Metal',0,0,0,.85,.67,.91,.044)
rounded('Rubber',0,0,.87,.789,.597,.095,.044)
rounded('Enamel',0,-.158,.902,.736,.315,.949,.035)
rounded('Metal',0,.02,1.526,.82,.657,.32,.053)
box('Glass',0,.354,1.683,.728,.023,.222)
for j in range(16):box('Metal',-.343+j*.046,.178,.984,.019,.261,.033)
for i in [-1,1]:
 x=.176*i
 disk('Bark',x,0,1.846,.138,.169)
 disk('Black',x,0,2.012,.151,.02)
 for j in range(3):rod(['Red','Gold','Glow'][j],(x+j*.066-.066,-.373,1.662),(x+j*.066-.066,-.394,1.662),.025)
 disk('Rubber',x,.207,1.424,.091,.114)
 disk('INOX',x,.207,1.359,.026,.066)
 loft("Shirt",[(1.005,.046,.046,x,-.21),(1.153,.069,.069,x,-.21)])
 disk('Copper',x,.21,1.155,.072,.013)
 for j in range(6):box("Rubber",x,.345,.216+j*.072,.266,.019,.023)
finish()
part("Cashpoint")
rounded("Metal",0,0,0,.895,.732,1.89,.06)
box("NightBlue",0,.372,1.414,.81,.107,.817)
box("Rubber",0,.436,1.53,.61,.039,.423)
box("Enamel",0,.461,1.531,.521,.027,.342)
rounded("INOX",0,.414,.924,.835,.511,.088)
for j in range(12):rounded("Rubber",-.114+j%3*.081,.376+j//3*.067,1.019,.072,.055,.024,.008)
for s in [-1,1]:
 for j in range(4):box("Trim",s*.36,.441,1.4+j*.087,.072,.018,.036)
box("Ink",0,.389,.72,.585,.05,.156)
box("Trim",0,.421,.719,.49,.015,.029)
box("Glow",.262,.442,1.184,.149,.032,.021)
finish()
part("DeskSet")
disk("Shirt",-.185,0,.001,.064,.149)
disk("Bark",-.185,0,.15,.058,.002)
hoop("Shirt",-.245,0,.08,.041,.009)
for i in range(4):disk("Stripe",-.185,0,.032+i*.009,.065,.003)
rounded("Red",.085,0,.001,.21,.289,.02,.012)
box("Wax",.085,0,.028,.204,.281,.017)
for i in range(14):
 box("Ash",.085,.106-.016*i,.0369,.168,.002,.001)
 rod("Ink",(-.018,-.119+.017*i,.032),(.001,-.119+.017*i,.044),.0014)
rod('NightBlue',(.016,-.097,.045),(.163,.035,.045),.006)
rod('Metal',(.163,.035,.045),(.18,.051,.045),.006,.001)
finish()
part("CounterFan")
disk("Metal",0,0,0,.137,.037);rod("Metal",(0,0,.028),(0,0,.32),.036)
for d in [-.043,.061]:
 for r in [.169,.098]:hoop("INOX",0,d,.335,r,.003,24)
 for j in range(16):
  a=j*pi/8
  rod("Metal",(0,-d,.335),(.169*cos(a),-d,.335+.169*sin(a)),.002)
rod("Metal",(0,-.076,.335),(0,.121,.335),.034)
finish()
part("RotorFan")
for i in range(3):
 a=i*pi*2/3
 ball("Enamel",(.081*cos(a),0,.081*sin(a)),(.145,.019,.069),(.18,-a,.14))
finish()
part("RackEnd")
for j in range(3):
 box('Metal',0,.023,.49+j*.36,.935,.28,.044)
 for i in range(5):
  x=(i-2)*.178;z=.66+j*.36
  box('PaperEdge',x,0,z,.165,.135,.29)
  box(['Red','Enamel','Blue','Gold','Bark'][(j+i)%5],x,.072,z,.164,.015,.29)
  box('Wax',x,.081,z+.095,.144,.012,.033)
  ball('PaperEdge',(x,-.089,z-.018),(.081,.012,.092))
  box('Ink',x,.083,z-.095,.111,.013,.008)
 rod('Trim',(-.49,-.13,.584+j*.36),(.49,-.13,.584+j*.36),.009)
for s in [-1,1]:box('Ink',s*.483,0,.81,.033,.247,1.62)
finish()
part("Seating")
rounded('Leather',0,0,.1,2.152,.855,.291,.071)
for s in [-1,1]:
 rounded('Leather',s*.985,0,.186,.244,.92,.527,.082)
 for j in [-1,1]:disk('Black',s*.89,j*.266,0,.062,.109)
for j in [-1,0,1]:
 ball('Leather',(j*.579,0,.414),(.661,.927,.227))
 ball('Bark',(j*.579,.326,.702),(.726,.289,.906),(-.13,0,0))
 for s in [-1,1]:ball("Copper",(j*.579+s*.142,.19,.724),(.032,.032,.032))
finish()
part("Cupboard")
for j in range(3):
 x=(j-1)*.458
 rounded("Ink",x,0,.02,.464,.486,1.97,.018)
 rounded("Sage",x,.234,.071,.433,.039,1.87,.016)
 for s in [-1,1]:
  for i in range(5):box("Metal",x,.256,1+.67*s+.033*i,.217,.015,.015)
 box("PaperEdge",x,.262,1.435,.193,.015,.073)
 box("Metal",x+.15,.282,1,.04,.055,.178)
finish()
part("Dynamo")
rounded("Hazard",0,0,.14,1.855,1.15,1.105,.078)
for j in range(17):box("Ink",-.462,.582,.31+j*.045,.624,.038,.03)
for j in range(3):
 x=.17+j*.235
 rod("Ink",(x,-.581,.958),(x,-.632,.958),.093)
 rod("Shirt",(x,-.621,.958),(x,-.639,.958),.079)
 rod("Red",(x,-.651,.958),(x+.037,-.651,1.005),.007)
for j in range(6):box('Rubber',.142+j*.097,.613,.568,.058,.067,.138)
for s in [-1,1]:
 for q in [-1,1]:rod('Metal',(s*.953,q*.598,.045),(s*.953,q*.598,1.346),.045)
 for z in [.055,1.32]:rod('Rubber',(-.953,s*.594,z),(.953,s*.594,z),.045)
rod('Ink',(-.64,0,1.2),(-.64,0,1.51),.056)
finish()
part("StopValve")
rod("Metal",(0,0,0),(0,-.33,0),.044)
hoop("Red",0,.35,0,.16,.016)
for j in range(6):rod('Red',(0,-.35,0),(.16*cos(j*pi/3),-.35,.16*sin(j*pi/3)),.011)
finish()
part("Extinguisher")
loft("Red",[(0,.098,.098),(.03,.113,.113),(.49,.113,.113),(.546,.074,.074),(.57,.042,.042)])
disk('Ink',0,0,.558,.034,.078)
disk("Wax",0,0,.164,.115,.204)
for j in range(5):box("Red",0,.116,.193+j*.026,.126,.009,.009)
box('Ink',.052,0,.624,.209,.049,.024)
curve('Rubber',[(0,0,.59),(-.146,0,.544),(-.134,0,.15)],.014)
finish()

out=os.path.join(bpy.app.tempdir,"Forecourt")
try:
 for i,obj in enumerate(col.objects):obj.location=(i%5*5.2,i//5*5.6,0)
 scene=bpy.data.scenes.new("Forecourt")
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
