# Open in Blender 5 as a script. Source directory is the Tools folder.
import bpy, math, os, bmesh, random
from mathutils import Vector, Matrix
from math import sin,cos,pi
def showroom(source, output):
 scene=bpy.data.scenes.new("M7 • Market 24")
 scene.render.engine='CYCLES'
 scene.cycles.samples=48
 scene.render.resolution_x=1920;scene.render.resolution_y=1080
 scene.unit_settings.system='METRIC'
 world=bpy.data.worlds.new("After midnight");world.color=(.016,.031,.062);scene.world=world
 def group(title):
  c=bpy.data.collections.new(title);scene.collection.children.link(c);return c
 lib={}
 def read(name,keys=None):
  with bpy.data.libraries.load(os.path.join(source,name+".blend")) as (data,view):
   names=[n for n in data.objects if not keys or n in keys]
   view.objects=list(names)
  for key,o in zip(names,view.objects):
   if o and o.type=='MESH':lib[key.split('.')[0]]=o.data
 for n in ['Forecourt','Bypass','MarketStudio','PaymentKit','Travellers','OfficeKit','Catalog']:read(n)
 loaded={}
 def texture(path,raw=False):
  if path not in loaded:
   im=bpy.data.images.load(os.path.join(source,'..','Assets','Resources',path+'.png'),check_existing=False)
   if raw:im.colorspace_settings.name='Non-Color'
   im.pack();loaded[path]=im
  return loaded[path]
 def paint(name,color,mapping=None,emit=0):
  m=bpy.data.materials.new(name);m.use_nodes=True
  m.diffuse_color=tuple((int(color[i:i+2],16)/255)**2.2 for i in [0,2,4])+(1,)
  nodes=m.node_tree.nodes;wires=m.node_tree.links
  bs=next(n for n in nodes if n.type=='BSDF_PRINCIPLED')
  bs.inputs['Base Color'].default_value=m.diffuse_color
  if emit:
   bs.inputs['Emission Color'].default_value=m.diffuse_color;bs.inputs['Emission Strength'].default_value=emit
  if mapping:
   for j,suffix in enumerate(['','_N','_Mask'] if mapping!='Merch' else ['']):
    tex=nodes.new("ShaderNodeTexImage");tex.image=texture(('Surfaces/' if mapping!='Merch' else '')+mapping+suffix,j!=0);tex.location=(-970,350-j*365)
    if j==0:wires.new(tex.outputs['Color'],bs.inputs['Base Color'])
    if j==1:
     nor=nodes.new("ShaderNodeNormalMap");nor.location=(-490,5)
     wires.new(tex.outputs['Color'],nor.inputs['Color']);wires.new(nor.outputs['Normal'],bs.inputs['Normal'])
    if j==2:
     chan=nodes.new("ShaderNodeSeparateColor");chan.location=(-620,-429);wires.new(tex.outputs['Color'],chan.inputs[0]);wires.new(chan.outputs[0],bs.inputs['Metallic'])
     inv=nodes.new("ShaderNodeMath");inv.operation='SUBTRACT';inv.inputs[0].default_value=1;inv.location=(-420,-502)
     wires.new(tex.outputs['Alpha'],inv.inputs[1]);wires.new(inv.outputs[0],bs.inputs['Roughness'])
  return m
 cream=paint('Ivory','d9ceb2')
 ink=paint('Enamel','154044')
 rail=paint('Gunmetal','30363b')
 seal=paint('Rubber','192127')
 red=paint('Signal red','ab371e')
 teal=paint('Turquoise','2aa1a5',emit=2)
 light=paint('Warm white','fff3bb',emit=2)
 amber=paint('Neon','ff521a',emit=3)
 brick=paint('Brick','965238','Brick');tile=paint('Floor','d2cfc0','Tile')
 roof=paint('Ceiling','d9d9cf','Ceiling');asphalt=paint('Asphalt','2f323f','Road')
 printmat=paint('Labels','b84a28','Merch')
 glass=paint('Window','d9fcff')
 bs=next(n for n in glass.node_tree.nodes if n.type=='BSDF_PRINCIPLED')
 bs.inputs['Transmission Weight'].default_value=1;bs.inputs['Roughness'].default_value=.06;bs.inputs['IOR'].default_value=1.38
 def obj(key,mesh,x,z,h,turn=0,c=None):
  o=bpy.data.objects.new(key,mesh);(c if c is not None else section).objects.link(o)
  o.location=(x,z,h);o.rotation_euler.z=math.radians(turn)
  return o
 def mount(key,x,z,h=0,turn=0):return obj(key,lib[key],x,z,h,turn)
 parts={}
 def box(name,p,d,mat,bevel=.012):
  key=(d,mat)
  if key not in parts:
   mesh=bpy.data.meshes.new(name);mesh.materials.append(mat)
   bm=bmesh.new();bmesh.ops.create_cube(bm,size=1,matrix=Matrix.Diagonal((*d,1)))
   uv=bm.loops.layers.uv.new("Planar")
   bm.normal_update()
   for f in bm.faces:
    a=max(range(3),key=lambda j:abs(f.normal[j]))
    for l in f.loops:
     x,z,h=l.vert.co;l[uv].uv=((z if a==0 else x)*.5,(z if a==2 else h)*.5)
   bm.to_mesh(mesh);bm.free();parts[key]=mesh
  o=obj(name,parts[key],*p)
  if bevel:
   mod=o.modifiers.new('Edge','BEVEL');mod.width=min(bevel,min(d)*.24);mod.segments=2
  return o
 def label(s,x,z,h,size,mat):
  data=bpy.data.curves.new('Typeface','FONT');data.body=s;data.size=size;data.align_x='CENTER';data.align_y='CENTER';data.extrude=.004;data.bevel_depth=.0014
  data.materials.append(mat)
  o=obj(s,data,x,z,h);o.rotation_euler.x=pi*.5
 section=group("01   /   Architecture")
 box("Tile",(0,11.5,-.1),(20,23,.2),tile)
 box("Suspended ceiling",(0,11.5,3.913),(20.37,23.1,.226),roof)
 box("Rear wall",(0,23,1.9),(20,.2,3.8),brick)
 for s in (-1,1):
  box("End wall",(s*10,11.5,1.9),(.2,23,3.8),brick)
  box("Frieze",(s*9.88,11.5,2.85),(.04,23,.4),red)
  box("Transom",(s*5.75,0,1.8),(8.5,.034,3.6),glass)
  for i in range(5):box("Mullion",(s*(1.5+2.1*i),-.04,1.8),(.1,.16,3.6),rail)
  box("Sliding door",(s*.75,0,1.6),(1.48,.06,3.2),glass)
  for j in [0,1]:box("Rail",(s*(.035+j*1.4),-.06,1.6),(.07,.105,3.2),rail)
  box("Curb",(s*5.75,0,.22),(8.5,.24,.44),rail)
  box("Pillar",(s*9.73,-.155,1.84),(.67,.57,3.68),brick)
  box("Partition",(s*8.6,16,1.9),(2.8,.2,3.8),brick)
  box("Header",(s*6,16,3),(2.5,.3,1),ink)
  label('STAFF' if s>0 else 'STOCK',s*6,15.8,3,.29,light)
 box("Partition",(0,16,1.9),(9.6,.2,3.8),brick)
 box("Partition",(0,19.5,1.9),(.2,7,3.8),brick)
 box("Canopy",(0,-1,3.55),(21,2.4,.24),rail)
 box("Sign",(0,-2,4.27),(21,.4,1.5),seal)
 box("Strip",(0,-2.23,3.64),(21,.05,.09),amber)
 label("24/7",-2.688,-2.26,4.35,1.12,amber);label("MARKET",1.33,-2.26,4.35,1.12,light)
 label("COFFEE   /   DELI",-6.4,-2.26,4.35,.32,light)
 label("GROCERY   /   ICE",6.4,-2.26,4.35,.32,light)
 box("Open",(5.33,-.125,2.53),(1.98,.043,.79),seal);label("OPEN",5.33,-.16,2.53,.55,amber)
 for x in [-6,0,6]:
  for z in range(-1,22,5):
   for name in ['Batten','Tube']:mount(name,x,z,3.405 if z<0 else 3.72)
 section=group("02   /   Shelving")
 for i in range(19):
  cold=i>=10
  x=(i-14)*1.02 if cold else -8+(i%5)*4
  z=15.38 if cold else (7 if i<5 else 12)
  w=.98 if cold else 2.68
  box("Bay",(x,z,1),(w,.52,2),ink)
  for s in [-1,1]:box("Side",(x+s*(w/2-.03),z,1),(.06,.94,2),rail)
  for j in range(4):box("Shelf",(x,z-.2,.35+j*.52),(w,.65,.07),cream)
  box("Header",(x,z-.295,2),(w,.082,.226),ink)
  if cold:
   mount('Compressor',x,z);mount('ChillerTrim',x,z-.565,1.12)
   box("Door",(x,z-.565,1.12),(.94,.018,1.54),glass)
   label("FRESH" if i<16 else 'ICE',x,z-.58,2.035,.13,light)
  else:
   mount('BayTrim',x,z)
   label('%02d   /   '%(i+1)+['DRINKS','COFFEE','BREAKFAST','PANTRY','KITCHEN','SAUCES','CRUNCH','SNACKS','PETS','HOME'][i],x,z-.35,2,.167,cream)
 section=group("03   /   113 products")
 for i in range(113):
  code="SKU%03d"%i
  mesh=lib[code]
  mesh.materials.clear()
  for m in [cream,printmat,ink,seal]:mesh.materials.append(m)
  height=max(v.co.z for v in mesh.vertices)
  width=max(v.co.x for v in mesh.vertices)
  depth=max(v.co.y for v in mesh.vertices)
  uv=mesh.uv_layers.new(name='Print')
  neck=(i<6 or 50<=i<56 or i in [83,85,90,91,92,93])
  for poly in mesh.polygons:
   if abs(poly.normal.z)>.1 or poly.center.z>height*(.76 if neck else .93):continue
   poly.material_index=1
   for k in poly.loop_indices:
    px,py,h=mesh.vertices[mesh.loops[k].vertex_index].co
    u=.5+math.atan2(px,-py)*.388 if depth/width>.8 else .5+px/(2*width)
    v=(h/height-.035)/(.725 if neck else .915)
    uv.data[k].uv=((i%16+.048+.904*min(1,max(0,u)))/16,1-(i//16+.975-.95*min(1,max(0,v)))/8)
  if i<90:x=-8+i//9%5*4+(i%3-1)*.84;z=7 if i<45 else 12;h=.389+(i//3%3)*.52
  else:
   cold=i<105;number=i-90 if cold else i-105;count=15 if cold else 8;sections=6 if cold else 3
   rack=number*sections//count
   x=(rack+(-4 if cold else 2))*1.02;z=15.38;h=.389+(number-math.ceil(rack*count/sections))*.52
  for a in range(5):mount(code,x+(a-2)*.13,z-.363,h).scale=(.0575/width,)*3
  box("Price",(x,z-.56,h-.04),(.78,.013,.087),cream)
  label(code+"       $%.2f"%((125+i*57%915)/100),x,z-.574,h-.04,.048,ink)
 section=group("04   /   Checkout")
 box("Counter",(-5,3.55,.5),(4,.85,1),ink)
 box("Belt",(-5,3.55,1.015),(4.1,.93,.051),seal)
 mount("Scanner",-5,3.55,1.041,180)
 box("Reader",(-5,3.55,1.071),(.261,.012,.002),amber)
 for s in [-1,1]:
  box("Trim",(-5,3.55+s*.4,1.043),(4.09,.032,.022),rail)
  for j in range(21):box("Seam",(-5+s*(.324+j*.05),3.55,1.042),(.003,.693,.002),rail,0)
 mount("TillHousing",-6.326,3.71,1.043,180)
 mount("TillDrawer",-6.326,3.68,1.043,180)
 mount("ReceiptUnit",-6.796,3.749,1.043,180)
 mount("PosBase",-5.861,3.463,1.043,180)
 for i in range(12):mount('KeyCap',-5.861+(i%3-1)*.088,3.45-i//3*.076,1.117,180)
 box("Post",(-5.326,3.919,1.15),(.036,.04,.235),rail)
 box("Total",(-5.326,3.919,1.284),(.56,.074,.246),seal)
 label("CASH   01",-5.326,3.876,1.284,.087,teal)
 mount('DeskSet',-3.33,3.396,1.043)
 mount('CounterFan',-3.19,3.812,1.043,-31)
 mount('RotorFan',-3.19,3.812,1.378,-31)
 section=group("05   /   Equipment")
 mount("Espresso",4,1,0,180);mount("Cashpoint",7,1,0,180)
 mount("Bakery",6.6,3.8);mount("Vending",-9.36,2.1,0,90)
 for i in range(3):mount("Trolley",2.6+i*.52,-1.2,0,90)
 for i in range(4):mount("Vent",-9+i*5.7,9.34,3.76)
 mount("OfficeDesk",6,21,0,180)
 mount("MonitorFrame",6,21.171,1.51,180)
 mount("DeskPC",6.992,21.087,.901,180)
 mount("KeyBoardBase",5.914,20.868,.901,180)
 mount('Seating',9,19,0,-90);mount('Cupboard',2.6,22.58);mount('Dynamo',-2,21)
 for x,z in [(-9.57,15.48),(8.67,16.49),(-4.87,22.42)]:mount('Extinguisher',x,z,.15)
 section=group("06   /   Visitors")
 for ix,(x,z) in enumerate([(-4.94,4.36),(1.2,5.48),(3.3,9.61),(6.96,12.77)]):
  mount("Outerwear"+str([0,1,3,6][ix]),x,z,.944)
  mount("Portrait"+str(ix),x,z,1.626);mount("Cut"+str(ix),x,z,1.626)
  if ix>=2:mount("WireFrames",x,z,1.626)
  for s in [-1,1]:
   mount("Thigh",x+s*.094,z,.884);mount("WalkingBoot",x+s*.094,z,.474)
   mount("SleeveFold0",x+s*.211,z,1.367)
   mount("SleeveFold1",x+s*.211,z,1.072).scale.x=s
  mount("Basket",x+.225,z,.749)
 section=group("07   /   Forecourt")
 box('Lot',(0,-10,-.04),(48,20,.08),asphalt,0)
 box('Highway',(0,-25,-.04),(200,10,.08),asphalt,0)
 for j in range(-6,7):box("Marking",(j*3,-11,.004),(.092,6,.007),cream,0)
 for j in range(-24,25):box("Marking",(j*4,-25,.004),(2,.13,.007),cream,0)
 for j in range(4):mount("HVAC",-7+j*4,3.8,4.03)
 for i in range(-4,5):mount('LinePole',i*23-4,-31,0,90)
 mount("Bench",15,-18.68,0,180)
 for i,(x,z) in enumerate([(-9,-11),(9,-11),(-16,-7),(16,9),(-31,-19),(22,-43)]):
  mount('Highway'+str(i),x,z,0,180 if i==0 else 0)
  for s in [-1,1]:
   for k in [-1,1]:mount('Rim',x+s*.926,z+k*1.46,.353)
 rng=random.Random(741)
 for j in range(144):
  x,z=rng.uniform(-58,58),rng.uniform(-48,60)
  if abs(x)<25 and -32<z<32 or abs(z+25)<6:continue
  mount('Fir1',x,z,0,rng.uniform(0,360)).scale=(rng.uniform(.65,1.33),)*3
 section=group("08   /   Cameras")
 for key,at,focus,lens in [('Parking',(-6,-16,1.63),(0,0,2.1),24),('Shop',(-2,1.19,1.63),(1,8,1.33),22),('POS',(-6,2.52,1.69),(-4.83,3.54,1.08),21),('Aisle',(-8.14,5.51,1.38),(-8.48,6.6,1.146),32)]:
  data=bpy.data.cameras.new(key);data.lens=lens
  cam=obj(key,data,*at);cam.rotation_euler=(Vector(focus)-Vector(at)).to_track_quat('-Z','Y').to_euler()
  if key=='Parking':scene.camera=cam
 for key,sun,tint,power in [('Day',3.2,(1,.84,.72),90),('Night',.24,(.54,.72,1),145),('Emergency',.06,(1,.04,.009),31)]:
  section=group('Light   /   '+key)
  data=bpy.data.lights.new(key,'SUN');data.energy=sun;data.color=tint;data.angle=.133
  obj('Sky',data,0,-12,16).rotation_euler=(.96,.6,.4)
  for x in [-6,0,6]:
   for z in range(-1,22,5):
    lamp=bpy.data.lights.new('Batten','AREA');lamp.shape='RECTANGLE';lamp.size=2.3;lamp.size_y=.29
    lamp.energy=power;lamp.color=tint if key=='Emergency' else ((1,.59,.31) if z<0 or z>16 else (.8,.95,1))
    obj(key,lamp,x,z,3.16 if z<0 else 3.49)
  section.hide_render=section.hide_viewport=key!='Night'
 counts=[len(c.objects) for c in scene.collection.children]
 print('Staging',counts)
 assert counts[2]==113*7, counts
 for c in scene.collection.children:
  assert all(not ob.data is None for ob in c.objects)
 bpy.data.libraries.write(output,{scene},fake_user=True,compress=True)
 return (sum(counts),len(loaded),os.path.getsize(output))
def assemble(source,output):
 blocks=('scenes','collections','objects','materials','meshes','curves','images','lights','cameras','worlds')
 before={key:set(getattr(bpy.data,key)) for key in blocks}
 try:return showroom(source,output)
 finally:
  created=[item for key in blocks for item in getattr(bpy.data,key) if item not in before[key]]
  bpy.data.batch_remove(ids=created)
if __name__=='__main__':
 folder=os.path.dirname(os.path.abspath(__file__))
 print(assemble(folder,os.path.join(folder,"M7Market.blend")))
