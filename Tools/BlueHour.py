# Blender 5.3 / MCP. All units in metres; +Z up and -Y forward.
from pathlib import Path
src=(Path(ROOT)/'Tools/Travellers.py').read_text(encoding="utf8")
exec(src[:src.index('\n',src.index('f.smooth=True',src.index('def rod(')))])
col.name="BlueHour"
colors.update(Zinc="828983",Painted="345055",Strip="fff0c1",BrickRed="ac4131",Cast="938f82",Edge="f7b86c",Lens="d3edff",CopperOx="684934",AshGrey="393e41")
S=(-1,1)
def bolt(x,y,z,r=.012):
 rod("Zinc",(x,-y,z),(x,-y-.014,z),r)
def arc(c,x,y,z,w,h,th):
 for i in range(12):
  a=i*pi/12;b=(i+1)*pi/12
  rod(c,(x+w*cos(a),y,z+h*sin(a)),(x+w*cos(b),y,z+h*sin(b)),th)
# fluorescent shelf retrofit: folded tray, ballasts, reflector, slotted steel uprights
part("ShelfHood")
rounded("Painted",0,.419,2.088,2.655,.38,.089,.025)
for i in S:
 box("Zinc",i*1.29,.418,2.05,.036,.342,.147)
 box("Painted",i*1.272,.462,2.037,.041,.217,.112)
 for j in range(2):bolt(i*(1.284-.072*j),.608,2.124,.008)
for i in range(18):box("AshGrey",-.953+i*.112,.609,2.125,.073,.003,.012)
for z in [.816,1.336,1.856,2.065]:
 box("Zinc",0,.485,z,2.516,.074,.026)
for x in [-1.25,1.25]:
 for i in range(3):box("Zinc",x,.371,.782+.52*i,.035,.231,.06)
finish()
part("ShelfBeam")
for z in [.801,1.321,1.841,2.05]:
 rod("Strip",(-1.215,-.486,z),(1.215,-.486,z),.009)
finish()
# recessed soffit lighting under canopy
part("CanopyLamp")
rounded("Painted",0,0,-.038,.483,.34,.038,.053)
rounded("Zinc",0,0,-.056,.415,.289,.019,.042)
rounded("Strip",0,0,-.065,.357,.213,.015,.029)
for i in S:
 for j in S:disk('AshGrey',i*.187,j*.111,-.059,.009,.006,8)
finish()
part("DoorSill")
rounded("Rubber",0,0,0,2.92,1.29,.018,.056)
for j in range(24):box('AshGrey',0,-.575+j*.05,.018,2.83,.019,.007)
for s in S:box('Zinc',s*1.452,0,.013,.012,1.151,.011)
finish()
part("Drain")
rounded("Rubber",0,0,0,1.85,.218,.009,.019)
for i in S:box("Zinc",0,.099*i,.01,1.837,.02,.012)
for j in range(42):box("AshGrey",-.901+.044*j,0,.013,.025,.19,.014)
for i in S:bolt(i*.899,.107,.008,.006)
finish()
part("BumpStop")
loft("Rubber",[(0,.984,.113),(.068,.944,.114),(.115,.877,.081)],24)
for s in S:
 for j in range(3):
  x=s*(.11+.178*j)
  shape("Hazard",(x,-.034,.095),(.13,.135,.048),(.23,0,.29*s))
 disk("Zinc",s*.687,0,.095,.023,.02,8)
finish()
part("LampHead")
for s in S:
 rod('Zinc',(0,0,-.23),(s*.48,0,.048),.027)
 box("Painted",s*.464,0,.044,.27,.68,.125)
 for i in range(5):box("Zinc",s*.464,-.241+i*.12,.111,.252,.031,.019)
 box("Strip",s*.464,0,-.035,.217,.586,.041)
rounded("Painted",0,0,.084,.886,.72,.05,.035)
for i in range(4):box("Zinc",0,-.231+i*.154,-.103,.82,.014,.028)
finish()
part("LampFoot")
disk("Cast",0,0,0,.224,.328,12)
disk("Zinc",0,0,.325,.159,.048,12)
disk("Painted",0,0,.366,.12,.19,12)
for i in range(6):
 a=i*pi/3
 disk("Zinc",.139*cos(a),.139*sin(a),.372,.015,.018,6)
for i in range(3):disk("Hazard",0,0,.636+i*.2,.118,.074,12)
finish()
# a bolted metal bus shelter with profiled roof, curled supports and expanded trim
part('LayBy')
for s in S:
 x=2.013*s
 for j in [-1,1]:box('Painted',x,.889*j,1.359,.071,.089,2.712)
 for y in [-.89,0,.89]:
  box("Zinc",x,y,.083,.192,.172,.158)
  box("Painted",x,y,.225,.124,.121,.189)
 rod("Zinc",(x,.856,1.97),(x,-.18,2.679),.034)
 rod("Zinc",(x,-.835,2.09),(x,-.32,2.68),.028)
 for y in [-.897,.897]:
  for i in range(3):bolt(x,y+.044,.34+i*1.098)
 box('Painted',x,0,2.65,.112,1.946,.092)
 for z in [.19,.822,2.242]:box('Zinc',x,0,z,.069,1.798,.046)
 for x0 in [2.4,1.2,.35]:
  box("BrickRed",x0*s,.999,2.816,.135,.033,.125)
for i in range(32):box('Zinc',-2.412+i*.155,0,2.91,.042,2.036,.051)
for j in range(5):box("Zinc",0,.94-j*.45,2.688,4.87,.044,.041)
for s in S:box("Painted",0,s*1.019,2.806,5.064,.047,.245)
box("Zinc",0,1.047,2.697,5.04,.022,.024)
box("Painted",0,-.901,.242,4.11,.044,.32)
for j in range(17):box("Zinc",-1.92+j*.241,-.936,.243,.023,.015,.284)
finish()
part('LayByBin')
disk("Painted",0,0,.06,.194,.69,24)
for i in range(22):
 a=i*pi/11;x=.193*cos(a);y=.193*sin(a)
 rod("Zinc",(x,y,.115),(x,y,.681),.011)
for z in [.091,.708]:disk("AshGrey",0,0,z,.222,.047)
disk("Rubber",0,0,.755,.179,.005)
for i in S:rod("Zinc",(i*.192,0,.7),(i*.192,0,.94),.013)
disk("Painted",0,0,.923,.215,.041)
disk("Hazard",0,0,.892,.214,.032)
finish()
# compound fence and highway reflector posts
part('CrashBarrier')
for x in [-2,0,2]:
 box("Zinc",x,0,.393,.084,.114,.786)
 for h in [.538,.705]:bolt(x,.144,h,.014)
for j in range(5):
 shape("Zinc",(0,-.106-(j%2)*.012,.461+j*.078),(6.0,.021,.094),((1 if j%2 else -1)*.43,0,0))
for s in S:
 box('BrickRed',s*1.47,.157,.624,.235,.026,.097)
 box('Edge',s*1.47,.172,.624,.18,.009,.04)
finish()
part("Reflector")
rounded("Trim",0,0,0,.116,.085,1.086,.026)
rounded("AshGrey",0,0,.758,.119,.089,.221,.024)
box("Edge",0,.047,.864,.061,.008,.124)
finish()
# distant radio repeater: four tapered legs, cross braces, dishes, ladder and feed cables
part('RelayMast')
def post(j,i):
 z=1.86*i;r=1.28-i*.079;a=pi*.5*j
 return Vector((r*cos(a),r*sin(a),z))
for j in range(4):
 for i in range(14):
  p=post(j,i);q=post(j,i+1)
  c="BrickRed" if (i//2)%2==0 else "Trim"
  rod(c,p,q,.064,.061)
  rod(c,p,post(j+1,i),.033)
  rod(c,p,post(j+1,i+1),.027)
  rod(c,q,post(j+1,i),.021)
for i in range(3):
 z=10+i*7
 disk("Zinc",0,0,z,1.56,.105,16)
 for j in range(12):
  a=j*pi/6;b=(j+1)*pi/6
  p=Vector((1.51*cos(a),1.51*sin(a),z+.884))
  rod("Zinc",p,p-Vector((0,0,.88)),.018)
  rod("Zinc",p,(1.51*cos(b),1.51*sin(b),p.z),.018)
 for s in S:
  rod('Zinc',(s*.61,0,z),(s*1.655,0,z+1.92),.055)
  rod('Trim',(s*1.46,0,z+1.651),(s*1.46,-.32,z+1.71),.61,.547)
  rod('AshGrey',(s*1.46,-.31,z+1.71),(s*1.46,-.35,z+1.72),.447)
  rod("Zinc",(s*1.46,-.31,z+1.71),(s*1.46,-.74,z+1.81),.046)
for i in range(82):rod("Zinc",(-.19,.01,.3*i),(.19,.01,.3*i),.019)
for s in S:rod("Zinc",(.19*s,.01,0),(.19*s,.01,25),.027)
rod("Zinc",(0,0,24),(0,0,30),.093,.052)
for i in range(8):rod("Trim",(-.72,0,26+i*.43),(.72,0,26+i*.43),.029)
finish()
part('RelayBeacon')
for i in S:ball("Neon",(i*1.4,0,17.92),(.273,.273,.32))
ball("Neon",(0,0,30.18),(.39,.39,.45))
finish()
# Gravel shoulder, small granite outcrops and seed heads
part('Shoulder')
for j in range(24):
 x=rng.uniform(-3.3,3.3);y=rng.uniform(-.72,.72);sz=rng.uniform(.09,.49)
 ball('Gravel' if j%3 else 'Stone',(x,y,.014),(sz*1.3,sz,sz*.65),(.21,.21,x))
for j in range(39):
 x=rng.uniform(-3.3,3.3);y=rng.uniform(-.9,.9)
 for i in range(7):
  h=rng.uniform(.16,.59);a=i*2*pi/7+x
  base=Vector((x,y,-.04));tip=Vector((cos(a),sin(a),1.4))*h*.55
  w=Vector((-sin(a),cos(a),0))*.033
  pts=[base-w,base+w,base+tip*.61+w,base+tip+Vector((.075,0,0)),base+tip*.61-w]
  v=[bm.verts.new(p) for p in pts]
  tint(bm.faces.new(v),'Moss' if i%2 else 'Sage')
  tint(bm.faces.new([bm.verts.new(p+Vector((0,0,.001))) for p in reversed(pts)]),'Moss')
finish()
scene=bpy.data.scenes.new("М7 • Синий час")
scene.collection.children.link(col)
scene.unit_settings.system='METRIC'
for i,o in enumerate(col.objects):o.location=((i%4)*6,(i//4)*5,0)
bpy.context.view_layer.update()
path=str(Path(OUT)/'BlueHour')
bpy.data.libraries.write(path+'.blend',{scene},fake_user=True,compress=True)
bpy.ops.export_scene.fbx(filepath=path+'.fbx',collection=col.name,bake_space_transform=True,use_triangles=True,bake_anim=False,add_leaf_bones=False,object_types={'MESH'})
result=dict(out=path,parts={o.name:len(o.data.vertices) for o in col.objects})
bpy.context.scene.collection.children.unlink(col)
