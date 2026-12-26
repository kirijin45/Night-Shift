# ROOT is the Unity project. OUT is a writable export folder.
from pathlib import Path
src=Path(ROOT)/'Tools'
exec((src/'Forecourt.py').read_text(encoding="utf8").split('part("BayTrim")')[0].replace('new("Forecourt")','new("LandlineKit")'))
part("PhoneCradle")
rounded("Ink",0,0,-.067,.4,.32,.115,.035)
rounded("Rubber",0,0,.04,.382,.299,.019,.034)
for i in range(12):
 x=(i%3-1)*.056
 rounded("Hazard" if i==11 else "Wax",x,.105-i//3*.044,.059,.046,.037,.018,.007)
 box("Ink",x,.105-i//3*.044,.079,.014,.006,.002)
for s in [-1,1]:
 for j in [-1,1]:
  rounded("Black",.15*s,-.091+j*.052,.056,.059,.021,.051,.009)
 disk("Metal",.15*s,-.09,.059,.021,.012)
for i in range(5):box("Metal",-.133,.01+i*.019,.062,.047,.006,.0018)
rounded("Shirt",.135,.059,.06,.076,.064,.005)
for i in range(4):box("Ink",.135,.042+i*.011,.066,.059,.002,.001)
finish()
part("HandsetM7")
rounded("Sleeve",0,0,-.022,.377,.058,.044,.024)
rounded("Black",0,0,-.003,.379,.059,.004,.024)
for s in [-1,1]:
 x=.148*s
 loft("Sleeve",[(z,r,r,x,0) for z,r in [(-.081,.047),(-.076,.054),(-.055,.052),(-.012,.045),(.015,.043),(.022,.031)]],32)
 disk("Black",x,0,-.078,.054,.009)
 disk("Metal",x,0,-.082,.041,.002)
 for j in range(15):
  a=j*2*pi/15
  disk("Black",x+.032*cos(a),.032*sin(a),-.084,.003,.003,8)
 for j in range(7):
  a=j*2*pi/7
  disk("Black",x+.017*cos(a),.017*sin(a),-.084,.003,.003,8)
 disk("Black",x,0,-.084,.003,.003,8)
finish().location.z=.15
scene=bpy.data.scenes.new("М7 • Телефон")
scene.collection.children.link(col)
scene.unit_settings.system='METRIC'
bpy.context.view_layer.update()
path=str(Path(OUT)/'LandlineKit')
bpy.data.libraries.write(path+'.blend',{scene},fake_user=True,compress=True)
bpy.ops.export_scene.fbx(filepath=path+'.fbx',collection=col.name,bake_space_transform=True,use_triangles=True,bake_anim=False,add_leaf_bones=False,object_types={'MESH'})
result=dict(out=path,parts=[o.name for o in col.objects])
bpy.context.scene.collection.children.unlink(col)
