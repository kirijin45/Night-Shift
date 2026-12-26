# Run in Blender 5, ROOT = project path
from pathlib import Path
src=Path(ROOT)/'Tools'
exec((src/'Forecourt.py').read_text(encoding='utf8').split('part("BayTrim")')[0].replace('new("Forecourt")','new("NightWorks")'))
def mug(x,y,z,c):
 disk(c,x,y,z,.046,.11);disk('Ink',x,y,z+.109,.039,.002)
 hoop(c,x+.05,y,z+.061,.028,.007)
part('TeaShelf')
rounded('Oak',0,0,0,1.9,.45,.042)
for x in [-.78,.78]:
 box('Metal',x,-.19,-.15,.036,.035,.3)
 rod('Metal',(x,.19,-.29),(x,-.173,0),.012)
# ribbed thermos and coffee mug
for h,r,t,c in [(0,.083,.045,'Black'),(.04,.078,.31,'INOX'),(.34,.076,.061,'Black'),(.395,.074,.054,'Red')]:
 disk(c,-.73,.014,.042+h,r,t)
for i in range(7):disk('Metal',-.73,.014,.13+i*.026,.079,.004)
mug(-.5,.1,.043,'Pearl');mug(-.31,-.01,.043,'Blue')
for j in range(3):rounded(['Red','Shirt','Oak'][j],.66,.018,.042+.041*j,.34,.23,.041)
rounded('Porcelain',.12,0,.043,.55,.368,.325,.025)
rounded('Black',.075,.184,.073,.403,.016,.258,.006)
box('Glass',.066,.194,.204,.33,.008,.18)
for h in [.14,.27]:rod('Metal',(.337,-.19,h),(.337,-.226,h),.043)
box('INOX',.241,.22,.202,.019,.036,.18)
finish()
part('SwitchBank')
rounded('Metal',0,0,0,1.65,.21,1.12)
for i in range(3):
 x=(i-1)*.52
 rounded('Sage',x,.115,.035,.49,.055,1.05)
 box('Black',x,.15,.78,.35,.018,.32)
 for j in range(6):
  box('INOX',x,.17,.67+.04*j,.308,.038,.016)
 for j in [-1,0,1]:
  rod(['Glow','Ember','Red'][j+1],(x+j*.106,-.15,.51),(x+j*.106,-.187,.51),.031)
  box('Ink',x+j*.11,.15,.291,.083,.048,.155)
  box('Red',x+j*.11,.19,.3,.061,.064,.073)
  curve(['Metal','Copper','Black'][j+1],[(x+.12*j,0,1.08),(x+.12*j,0,1.35+j*.055),(x+.12*j+.15,0,1.49+j*.055),(x+.12*j+.15,0,2.1)],.024)
 for sx in [-1,1]:
  for h in [.086,1.033]:rod('Metal',(x+.204*sx,-.14,h),(x+.204*sx,-.16,h),.012)
finish()
part('ParcelStack')
for h in range(3):
 for k in range(4):
  x=(k%2-.5)*.57;d=(k//2-.5)*.484;z=.153+h*.36
  rounded(['Kraft','Crust','Bread','Kraft'][(h+k)%4],x,d,z,.558,.476,.353,.009)
  for s in [-1,1]:
   box('Tape',x,d+.239*s,z+.177,.059,.004,.35)
   box('PaperEdge',x+.145,d+s*.24,z+.167,.156,.005,.093)
   for i in range(12):box('Ink',x+.09+i*.0098,d+s*.244,z+.169,.002+i%3*.002,.002,.058)
   for i in [-1,1]:
    box('Ink',x-.15+i*.035,d+.241*s,z+.18,.01,.004,.077)
    for a in [-1,1]:rod('Ink',(x-.15+i*.035,-d-.242*s,z+.22),(x-.15+i*.035+a*.02,-d-.242*s,z+.19),.006)
  box('Tape',x,d,z+.354,.058,.475,.002)
finish()
part('CrateStack')
for h in range(2):
 for k in range(2):
  x=(k-.5)*.57;z=h*.36
  c=['Enamel','Red'][(h+k)%2]
  for i in range(3):
   rounded(c,x,0,z+.147*i,.55,.92,.058)
  for s in [-1,1]:
   for i in range(10):box(c,x-.246+i*.055,.446*s,z+.18,.02,.025,.34)
   for i in range(14):box(c,x+.26*s,-.42+i*.064,z+.18,.022,.03,.34)
  for i in range(12):
   xx=x-.18+i%3*.18;dd=-.32+i//3*.21
   disk('Spruce',xx,dd,z+.046,.071,.26,12);disk('Spruce',xx,dd,z+.306,.031,.048,12);disk('Hazard',xx,dd,z+.35,.032,.01,12)
finish()
part('BreakLamp')
disk('Metal',0,0,0,.18,.04);disk('Gold',0,0,.04,.021,1.28)
loft('Crust',[(1.28,.27,.27),(1.3,.275,.275),(1.66,.15,.15)],32)
disk('Pearl',0,0,1.278,.262,.015)
for j in range(24):
 a=j*pi/12;rod('Bread',(.276*cos(a),.276*sin(a),1.3),(.152*cos(a),.152*sin(a),1.66),.004)
finish()
part('NoticeRail')
for h in [0,.38,.76]:rounded('Oak',0,0,h,1.48,.3,.035)
for x in [-.702,.702]:box('Ink',x,0,.39,.042,.3,.803)
for i in range(9):
 x=-.592+i*.102
 rounded(['Enamel','Ink','Rust','Sage'][i%4],x,0,.036,.099,.24,.307)
 box('Shirt',x,.126,.24,.068,.008,.121)
 for j in range(3):box('Ink',x,.131,.26-j*.018,.047,.003,.006)
 rod('Black',(x,-.12,.1),(x,-.131,.1),.018)
for i in range(2):
 rounded('Kraft',-.36+i*.682,0,.416,.644,.256,.297)
 box('PaperEdge',-.36+i*.682,.13,.55,.26,.008,.101)
 box('Ink',-.36+i*.682,.135,.65,.13,.009,.038)
finish()
part('HandTruck')
for x in [-.233,.233]:
 rod('Red',(x,0,.14),(x,0,1.24),.03)
 rod('Black',(x,0,1.24),(x,.18,1.24),.036)
 rod('Rubber',(x-.052,.066,.136),(x+.052,.066,.136),.137)
 rod('Metal',(x-.055,.066,.136),(x+.055,.066,.136),.074)
for i in range(5):rod('Red',(-.23,0,.24+i*.21),(.23,0,.24+i*.21),.024)
box('Metal',0,.19,.034,.56,.45,.05)
finish()
part('FuseTools')
rounded('Red',0,0,0,.41,.224,.183)
box('Black',0,0,.124,.418,.23,.016)
for x in [-.125,.125]:box('INOX',x,.119,.122,.034,.013,.067)
curve('Ink',[(-.088,0,.18),(-.088,0,.225),(.088,0,.225),(.088,0,.18)],.013)
for j in range(4):rounded('Shirt',.353,.016,j*.015,.223,.28,.014)
rod('Red',(.27,-.093,.068),(.424,.065,.068),.007)
finish()
part('ClockSteel')
for d,c,r in [(0,'Metal',.326),(.057,'Ink',.312),(.074,'Porcelain',.286)]:
 rod(c,(0,0,0),(0,-d-.012,0),r)
for i in range(12):
 a=i*pi/6;rod('Ink',(.224*sin(a),-.09,.224*cos(a)),(.263*sin(a),-.09,.263*cos(a)),.009)
finish()
scene=bpy.data.scenes.new("Ночная смена • подсобные помещения")
scene.collection.children.link(col)
scene.unit_settings.system="METRIC"
for i,o in enumerate(col.objects):o.location=((i%3)*2.5,(i//3)*2,0)
bpy.context.view_layer.update()
bpy.data.libraries.write(str(src/'NightWorks.blend'),{scene},fake_user=True,compress=True)
bpy.ops.export_scene.fbx(filepath=str(src.parent/'Assets/Resources/NightWorks.fbx'),collection=col.name,bake_space_transform=True,use_triangles=True,bake_anim=False,add_leaf_bones=False,object_types={'MESH'})
result=dict(parts=[o.name for o in col.objects],faces=sum(len(o.data.polygons) for o in col.objects))
bpy.context.scene.collection.children.unlink(col)
