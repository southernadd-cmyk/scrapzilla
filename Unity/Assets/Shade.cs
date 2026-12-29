using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;

// Sun shadows in two maps: the scenery is drawn once and kept, and only moving things are drawn every frame.
public class Shade : MonoBehaviour
{
    public Light sun;
    public Vector3 focus;
    public int tier=2;
    const float Reach=8, Back=200, Depth=320;
    readonly List<Transform> scenery=new List<Transform>();
    readonly List<MeshFilter> movers=new List<MeshFilter>();
    readonly List<MeshFilter> found=new List<MeshFilter>();
    RenderTexture far, near;
    Material cast;
    CommandBuffer cmd;
    bool stale=true;
    int built=-1;
    public void Still(Transform root){scenery.Add(root);stale=true;}
    public void Track(Transform root){root.GetComponentsInChildren(true,found);movers.AddRange(found);}
    // Call after scenery is moved, freed or destroyed.
    public void Refresh()=>stale=true;
    static RenderTexture Map(int size,string name)
        =>new RenderTexture(size,size,16,RenderTextureFormat.Shadowmap){name=name,filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};
    void Prepare()
    {
        built=tier;stale=true;
        if(far){far.Release();Destroy(far);near.Release();Destroy(near);}
        far=Map(tier>0?4096:2048,"Scenery shade");near=Map(tier>0?1024:512,"Moving shade");
        far.Create();near.Create();
        Shader.SetGlobalTexture("_FarShade",far);Shader.SetGlobalTexture("_NearShade",near);
        Shader.SetGlobalVector("_ShadeSize",new Vector4(far.width,near.width,tier>0?1:0,sun.shadowStrength));
    }
    void Aim(Vector3 at,float w,float h,RenderTexture map,string slot)
    {
        var turn=sun.transform.rotation;
        var view=Matrix4x4.Scale(new Vector3(1,1,-1))*Matrix4x4.TRS(at-turn*Vector3.forward*Back,turn,Vector3.one).inverse;
        var lens=Matrix4x4.Ortho(-w,w,-h,h,0,Depth);
        var half=Matrix4x4.TRS(Vector3.one*.5f,Quaternion.identity,Vector3.one*.5f);
        Shader.SetGlobalMatrix(slot,half*GL.GetGPUProjectionMatrix(lens,true)*view);
        cmd.Clear();
        cmd.SetRenderTarget(map);
        cmd.ClearRenderTarget(true,false,Color.clear);
        cmd.SetViewProjectionMatrices(view,lens);
        cmd.SetGlobalVector("_CastSun",-sun.transform.forward);
        cmd.SetGlobalFloat("_CastShrink",Mathf.Max(w,h)*2/map.width*1.2f);
    }
    void Draw(MeshFilter f)
    {
        var mesh=f.sharedMesh;if(!mesh)return;
        // Machines carry a last submesh that covers all of their skins at once.
        int whole=mesh.name=="machine"?mesh.subMeshCount-1:0;
        cmd.DrawMesh(mesh,f.transform.localToWorldMatrix,cast,whole);
    }
    void Scenery()
    {
        stale=false;
        // Frame the walled yard as the sun sees it.
        var turn=Quaternion.Inverse(sun.transform.rotation);
        Vector3 lo=Vector3.one*1e6f,hi=-lo;
        for(int i=0;i<8;i++)
        {
            var p=turn*new Vector3((i&1)==0?-42:42,(i&2)==0?0:26,(i&4)==0?-34:46);
            lo=Vector3.Min(lo,p);hi=Vector3.Max(hi,p);
        }
        Aim(sun.transform.rotation*((lo+hi)/2),(hi.x-lo.x)/2,(hi.y-lo.y)/2,far,"_FarMat");
        var moving=new HashSet<MeshFilter>(movers);
        foreach(var root in scenery)
        {
            if(!root)continue;
            foreach(var f in root.GetComponentsInChildren<MeshFilter>())
            {
                var r=f.GetComponent<MeshRenderer>();
                if(moving.Contains(f)||!r||r.shadowCastingMode==ShadowCastingMode.Off)continue;
                Draw(f);
            }
        }
        Graphics.ExecuteCommandBuffer(cmd);
    }
    // Runs after the coroutines have posed everything for this frame.
    void LateUpdate()
    {
        if(cast==null){cast=new Material(Site.Find("Cast"));cmd=new CommandBuffer{name="Shade"};}
        if(built!=tier||!far.IsCreated()||!near.IsCreated())Prepare();
        if(stale)Scenery();
        // Whole-texel steps stop shadow edges crawling as the frame follows the action.
        var turn=sun.transform.rotation;var p=Quaternion.Inverse(turn)*focus;float step=Reach*2/near.width;
        p.x=Mathf.Round(p.x/step)*step;p.y=Mathf.Round(p.y/step)*step;
        Aim(turn*p,Reach,Reach,near,"_NearMat");
        for(int i=movers.Count-1;i>=0;i--)
        {
            var f=movers[i];
            if(!f){movers.RemoveAt(i);continue;}
            if(f.gameObject.activeInHierarchy&&(f.transform.position-focus).sqrMagnitude<400)Draw(f);
        }
        Graphics.ExecuteCommandBuffer(cmd);
    }
}
