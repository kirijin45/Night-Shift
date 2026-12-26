# Blender 5 • editable pose reference for the segmented runtime rig
import bpy, math, os
from mathutils import Vector, Matrix, Euler
def animate(folder,output):
 sc=bpy.data.scenes.new("Cashier  •  Grip study")
 sc.render.fps=30;sc.frame_start=1;sc.frame_end=120
 sc.unit_settings.system='METRIC'
 with bpy.data.libraries.load(os.path.join(folder,"Cashier.blend")) as (data,view):
  keys=['CashierArm','FieldWatch','FirstJoint','MiddleJoint','Fingertip']
  view.objects=list(keys)
 parts=dict(zip(keys,view.objects))
 arm=bpy.data.armatures.new('Cashier')
 rig=bpy.data.objects.new('Hand controls',arm)
 original=bpy.context.view_layer.objects.active
 assert bpy.context.mode=='OBJECT'
 # Only the temporary armature is active while creating edit bones.
 bpy.context.scene.collection.objects.link(rig)
 bpy.context.view_layer.objects.active=rig
 rig.show_in_front=False;arm.display_type='STICK'
 rig.select_set(True)
 pieces=[];controls={}
 try:
  bpy.ops.object.mode_set(mode='EDIT')
  def joint(name,x,y,parent=None):
   b=arm.edit_bones.new(name);b.head=x;b.tail=y
   if parent:b.parent=parent
   b.align_roll(Vector((0,-1,0)))
   return b
  for s in (-1,1):
   suffix='.R' if s==1 else '.L'
   off=Vector((s*.115,0,0))
   fore=joint('Forearm'+suffix,off+Vector((0,0,-.52)),off)
   hand=joint('Wrist'+suffix,off,off+Vector((0,0,.089)),fore)
   pieces.append(('CashierArm',off,(s,1,1),hand.name,fore.name))
   if s==-1:pieces.append(('FieldWatch',off,(s,1,1),fore.name,None))
   for j,name in enumerate(['Index','Middle','Ring','Little','Thumb']):
    p=off+Vector((s*(-.038 if j==4 else (j-1.5)*.021),-.015 if j==4 else -.001,[.106,.11,.106,.097,.049][j]))
    sx,sz=[(1,.964),(1,1.06),(.95,1.012),(.815,.793),(1.25,.957)][j]
    prev=hand
    for a,key in enumerate(['FirstJoint','MiddleJoint','Fingertip']):
     nxt=p+Vector((0,0,[.035,.024,.026][a]*sz))
     b=joint(name+'.'+str(a+1)+suffix,p,nxt,prev)
     controls[b.name]=(j,a,s)
     pieces.append((key,p,(s*sx,sx,sz),b.name,None))
     prev=b;p=nxt
 finally:
  if rig.mode!='OBJECT':bpy.ops.object.mode_set(mode='OBJECT')
  rig.select_set(False);bpy.context.view_layer.objects.active=original
  sc.collection.objects.link(rig);bpy.context.scene.collection.objects.unlink(rig)
 for key,p,scale,bone,other in pieces:
  mesh=parts[key].data.copy()
  mesh.transform(Matrix.Translation(p)@Matrix.Diagonal((*scale,1)))
  if scale[0]<0:mesh.flip_normals()
  mesh.update()
  obj=bpy.data.objects.new(key+'  /  '+bone,mesh);sc.collection.objects.link(obj)
  primary=obj.vertex_groups.new(name=bone)
  if other:
   fore=obj.vertex_groups.new(name=other)
   for v in mesh.vertices:
    factor=min(1,max(0,(v.co.z+.032)/.055))
    if factor>0:primary.add([v.index],factor,'REPLACE')
    if factor<1:fore.add([v.index],1-factor,'REPLACE')
  else:primary.add(list(range(len(mesh.vertices))),1,'REPLACE')
  deformation=obj.modifiers.new('Fingers','ARMATURE');deformation.object=rig;deformation.use_deform_preserve_volume=True
 for frame,label,c in [(1,'Rest',.16),(17,'Open',0),(33,'Bottle',.55),(48,'Grip',.88),(66,'Release',.25),(82,'Press key',.64),(99,'Carry',.52),(120,'Rest',.16)]:
  sc.timeline_markers.new(label,frame=frame)
  for bone,(j,a,s) in controls.items():
   bend=0 if frame==82 and j==0 else c
   if j==4:
    x,y,z=(12+28*c,17+33*c,44-29*c) if a==0 else (6+9*c,0,-18-35*c if a==1 else -7-26*c)
   else:
    x=[4+bend*(51+3*j)+j*2,5+bend*(74+j*3)+j,3+42*bend+j][a]
    y=0;z=(1.5-j)*(4-bend*3) if a==0 else 0
   pb=rig.pose.bones[bone]
   pb.rotation_quaternion=Euler(tuple(math.radians(v) for v in (x,s*y,s*z)),'ZXY').to_quaternion()
   pb.keyframe_insert(data_path='rotation_quaternion',frame=frame)
 rig.animation_data.action.name='Cashier • 01 Relax / 33 Bottle / 48 Hold / 82 Point'
 for i,(p,color) in enumerate([((.5,.4,.7),(1,.81,.65)),((-.5,-.4,.51),(.46,.79,1))]):
  data=bpy.data.lights.new('Softbox','AREA');data.color=color;data.size=.7;data.energy=11
  light=bpy.data.objects.new('Key '+str(i),data);sc.collection.objects.link(light);light.location=p;light.rotation_euler=(-Vector(p)).to_track_quat('-Z','Y').to_euler()
 cam=bpy.data.objects.new('Hands',bpy.data.cameras.new('Hands'));sc.collection.objects.link(cam);sc.camera=cam
 cam.location=(.05,.82,.39);cam.rotation_euler=(Vector((0,0,.004))-cam.location).to_track_quat('-Z','Y').to_euler();cam.data.lens=40
 sc.frame_set(33)
 assert len(arm.bones)==34 and len(pieces)==33
 bpy.data.libraries.write(output,{sc},compress=True,fake_user=True)
 return len(arm.bones),len(pieces),os.path.getsize(output)
def make(folder,out):
 blocks=('scenes','collections','objects','materials','meshes','armatures','lights','cameras','actions','worlds')
 before={key:set(getattr(bpy.data,key)) for key in blocks}
 try:return animate(folder,out)
 finally:
  created=[item for key in blocks for item in getattr(bpy.data,key) if item not in before[key]]
  bpy.data.batch_remove(ids=created)
if __name__=='__main__':
 folder=os.path.dirname(os.path.abspath(__file__))
 print(make(folder,os.path.join(folder,'HandsRig.blend')))
