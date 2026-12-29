using UnityEngine;
using System.IO;
using System.Collections.Generic;

public partial class Yard
{
    GameObject[] modules;
    Vector3[] sockets=new Vector3[20];
    void LoadParts()
    {
        var pack=Resources.Load<TextAsset>("Salvage");
        if(!pack)return;
        var cache=new GameObject[20];
        using(var bin=new BinaryReader(new MemoryStream(pack.bytes)))
        {
        var liveries=new Texture2D[bin.ReadInt32()];
        for(int i=0;i<liveries.Length;i++)
        {
            var t=new Texture2D(2,2,TextureFormat.RGBA32,true);
            t.LoadImage(bin.ReadBytes(bin.ReadInt32()),false);
            if(t.width%4==0&&t.height%4==0)t.Compress(false);
            t.Apply(false,true);t.anisoLevel=6;
            liveries[i]=t;
        }
        for(int i=0;i<20;i++)
        {
            sockets[i]=new Vector3(-bin.ReadSingle(),bin.ReadSingle(),bin.ReadSingle());
            var part=cache[i]=new GameObject("Salvage module "+i);
            part.SetActive(false);
            for(int n=bin.ReadInt32();n>0;n--)
            {
                var tint=new Color(bin.ReadSingle(),bin.ReadSingle(),bin.ReadSingle()).gamma;
                float metal=bin.ReadSingle(),rough=bin.ReadSingle();
                int skin=bin.ReadInt32();
                var m=Coat(tint,Mathf.Clamp(metal,.12f,.92f),Mathf.Clamp(1-rough*.62f,.34f,.8f),skin<0?.38f:.52f);
                if(skin>=0)m.mainTexture=liveries[skin];
                int count=bin.ReadInt32();
                var vs=new Vector3[count];
                var uv=new Vector2[count];
                for(int v=0;v<count;v++)
                {
                    vs[v]=new Vector3(bin.ReadSingle(),bin.ReadSingle(),bin.ReadSingle());
                    uv[v]=new Vector2(bin.ReadSingle(),bin.ReadSingle());
                }
                var ix=new int[bin.ReadInt32()];
                for(int j=0;j<ix.Length;j++)ix[j]=bin.ReadInt32();
                var mesh=new Mesh();
                mesh.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
                Forge(mesh,vs,uv,ix);m.SetFloat("_Edges",1);
                var child=new GameObject("Scrap");
                child.transform.SetParent(part.transform,false);
                child.AddComponent<MeshFilter>().sharedMesh=mesh;
                child.AddComponent<MeshRenderer>().sharedMaterial=m;
            }
        }
        }
        modules=cache;
    }
    // Rounds shallow angles, keeps hard ones crisp, and records how far each point is from a hard edge.
    static void Forge(Mesh mesh,Vector3[] vs,Vector2[] uv,int[] ix)
    {
        int n=ix.Length;
        var id=new int[vs.Length];var seen=new Dictionary<Vector3Int,int>();
        for(int i=0;i<vs.Length;i++)
        {
            var key=Vector3Int.RoundToInt(vs[i]*2000);
            if(!seen.TryGetValue(key,out id[i]))seen[key]=id[i]=seen.Count;
        }
        var face=new Vector3[n/3];var around=new List<int>[seen.Count];
        var edges=new Dictionary<long,int>();var hard=new HashSet<long>();
        long Edge(int a,int b)=>a<b?((long)a<<32)|(uint)b:((long)b<<32)|(uint)a;
        for(int t=0;t<n/3;t++)
        {
            face[t]=Vector3.Cross(vs[ix[t*3+1]]-vs[ix[t*3]],vs[ix[t*3+2]]-vs[ix[t*3]]);
            for(int c=0;c<3;c++)
            {
                int v=id[ix[t*3+c]];(around[v]??(around[v]=new List<int>())).Add(t);
                long e=Edge(v,id[ix[t*3+(c+1)%3]]);
                if(!edges.TryGetValue(e,out int other)){edges[e]=t;hard.Add(e);}
                else if(Vector3.Dot(face[t].normalized,face[other].normalized)>.80f)hard.Remove(e);
            }
        }
        var P=new Vector3[n];var N=new Vector3[n];var U=new Vector2[n];var D=new Vector3[n];var I=new int[n];
        for(int t=0;t<n/3;t++)
        {
            var flat=face[t].normalized;float twice=face[t].magnitude;
            for(int c=0;c<3;c++)
            {
                int k=t*3+c;var sum=Vector3.zero;
                foreach(int f in around[id[ix[k]]])if(Vector3.Dot(face[f].normalized,flat)>.72f)sum+=face[f];
                P[k]=vs[ix[k]];U[k]=uv[ix[k]];N[k]=sum.sqrMagnitude>0?sum.normalized:Vector3.up;I[k]=k;
            }
            for(int c=0;c<3;c++)
            {
                int a=ix[t*3+(c+1)%3],b=ix[t*3+(c+2)%3];
                bool sharp=hard.Contains(Edge(id[a],id[b]));float far=sharp?0:9;
                D[t*3][c]=D[t*3+1][c]=D[t*3+2][c]=far;
                if(sharp)D[t*3+c][c]=twice/Mathf.Max(1e-5f,(vs[a]-vs[b]).magnitude);
            }
        }
        mesh.vertices=P;mesh.normals=N;mesh.uv=U;mesh.SetUVs(1,new List<Vector3>(D));mesh.triangles=I;mesh.RecalculateBounds();
    }
    Transform Assemble(int[] kit,bool boss)
    {
        if(modules==null)return Bot(kit,boss);
        int Family(int slot,int a,int b,int c)=>kit[slot]<0?3:new[]{a,b,c}[kit[slot]%10/3];
        int drive=Family(2,2,0,1);
        int[] parts={drive,Family(1,0,1,4),Family(0,0,4,1),boss?4:0};
        var root=new GameObject(boss?"Compactor":"Crusher").transform;
        for(int i=0;i<4;i++)
        {
            var obj=Instantiate(modules[parts[i]*4+i],root,false);
            obj.transform.localPosition=sockets[drive*4+i];
            if(i==2)obj.name="Tool";
            obj.SetActive(true);
        }
        root.localScale=Vector3.one*(boss?.92f:.86f);
        return root;
    }
}
