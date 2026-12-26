import bpy,bmesh,os
from mathutils import Matrix
bpy.ops.wm.read_factory_settings(use_empty=True)
mesh=bpy.data.meshes.new("Register")
ob=bpy.data.objects.new("Register",mesh)
bpy.context.collection.objects.link(ob)
bm=bmesh.new()
for c in ["Shell","Keys","LED","Screen","Steel","Paper"]:mesh.materials.append(bpy.data.materials.new(c))
def box(x,y,z,w,d,h,i):
    a=bmesh.ops.create_cube(bm,size=1,matrix=Matrix.Translation((x,y,z))@Matrix.Diagonal((w,d,h,1)))
    for v in a['verts']:
        for f in v.link_faces:f.material_index=i
box(0,0,.06,.65,.56,.12,0)
box(0,-.282,.06,.57,.01,.078,4)
box(0,-.3,.07,.17,.025,.02,0)
box(0,.15,.23,.09,.08,.23,4)
box(0,.15,.43,.63,.075,.36,0)
box(0,.109,.43,.58,.012,.31,3)
for j in range(6):
    box(-.12,.1,.54-j*.04,.25+j%3*.037,.01,.009,2)
    box(.19,.1,.54-j*.04,.1,.01,.009,2)
for i in range(8):
    for j in range(5):box(-.27+i*.049,-.224+j*.055,.14,.044,.047,.03,2 if i==7 else 1)
box(.21,-.1,.17,.18,.26,.1,0)
box(.21,-.12,.221,.14,.12,.005,3)
box(.21,-.12,.225,.13,.01,.006,2)
box(.21,.02,.25,.12,.01,.1,5)
bm.to_mesh(mesh);bm.free()
mod=ob.modifiers.new("Round","BEVEL");mod.width=.003;mod.segments=2
bpy.ops.export_scene.fbx(filepath=os.path.abspath('Assets/Models/Register.fbx'),bake_space_transform=True,bake_anim=False)
