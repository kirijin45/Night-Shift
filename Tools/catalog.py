import bpy, math, os
bpy.ops.wm.read_factory_settings(use_empty=True)
mats=[bpy.data.materials.new(x) for x in ('Paper','Ink','Gold','Cap')]
for i in range(113):
    v=[]; f=[]; slots=[]
    n=24 if i<6 or 10<=i<18 or 40<=i<56 or i in (83,85,90,91,92,93) else 4
    bottle=n>4 and (i<6 or 50<=i<56 or i>=83)
    h=.18+.024*(i%5)
    w=.047+.005*(i%4)
    profile=[(0,.88,0),(.035,1,3),(.18,1,0),(.22,1,2),(.48,1,1),(.54,1,0),(.61,1,2),(.76,1,1)]
    profile+= [(.86,.43,0),(.93,.43,0),(.94,.5,3),(1,.5,3)] if bottle else [(.95,1,0),(1,.93,3)]
    for j,(z,r,s) in enumerate(profile):
        for k in range(n):
            a=math.tau*(k+.5)/n
            v.append((w*r*math.cos(a)*(1.55 if n==4 else 1),w*r*math.sin(a),z*h))
            if j:
                p=j*n+k;q=j*n+(k+1)%n
                f.append((p-n,q-n,q,p));slots.append(s)
    f.extend([tuple(reversed(range(n))),tuple(range(len(v)-n,len(v)))]);slots.extend([3,3])
    name='SKU%03d'%i
    mesh=bpy.data.meshes.new(name);mesh.from_pydata(v,[],f)
    for m in mats:mesh.materials.append(m)
    for p,s in zip(mesh.polygons,slots):p.material_index=s
    ob=bpy.data.objects.new(name,mesh);bpy.context.collection.objects.link(ob)
    ob.location=(i%12*.2,i//12*.2,0)
    mod=ob.modifiers.new('Edges','BEVEL');mod.width=.002;mod.segments=2
bpy.ops.wm.save_as_mainfile(filepath=os.path.abspath('Tools/Catalog.blend'))
bpy.ops.export_scene.fbx(filepath=os.path.abspath('Assets/Models/Products/Catalog.fbx'),use_mesh_modifiers=True,bake_anim=False,bake_space_transform=True)
