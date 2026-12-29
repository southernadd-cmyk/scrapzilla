using UnityEngine;
using System.IO;
using System.Collections.Generic;

public partial class Yard
{
    GameObject[] modules;
    Vector3[] sockets;
    Texture2D[] liveries;
    int[] offsets;
    BinaryReader pack;
    static readonly string[] Families={"Crusher","Ripper","Magnetron","Firestorm","Titan","Spin Cycle","Dead Air","Whistle","Haywire","Deep Six","Lunchbox","Roadkill","Cold Snap","Blackout","Dust Devil"};
    void LoadParts()
    {
        var file=Resources.Load<TextAsset>("Salvage");
        if(!file)return;
        pack=new BinaryReader(new MemoryStream(file.bytes));
        Resources.UnloadAsset(file);
        int count=pack.ReadInt32(),images=pack.ReadInt32();
        offsets=new int[count+images];
        for(int i=0;i<offsets.Length;i++)offsets[i]=pack.ReadInt32();
        liveries=new Texture2D[images];sockets=new Vector3[count];
        for(int i=0;i<count;i++){pack.BaseStream.Position=offsets[i];sockets[i]=new Vector3(-pack.ReadSingle(),pack.ReadSingle(),pack.ReadSingle());}
        modules=new GameObject[count];
    }
    Texture2D Livery(int i)
    {
        if(liveries[i])return liveries[i];
        pack.BaseStream.Position=offsets[modules.Length+i];
        var t=new Texture2D(2,2,TextureFormat.RGBA32,true);
        t.LoadImage(pack.ReadBytes(pack.ReadInt32()),false);
        if(t.width%4==0&&t.height%4==0)t.Compress(false);
        t.Apply(false,true);t.anisoLevel=6;
        return liveries[i]=t;
    }
    GameObject Module(int i)
    {
        if(modules[i])return modules[i];
        pack.BaseStream.Position=offsets[i]+12;
        var part=new GameObject("Salvage module "+i);
        part.SetActive(false);
        var skins=new SortedDictionary<int,Shell>();
        for(int n=pack.ReadInt32();n>0;n--)
        {
            var tint=new Color(pack.ReadSingle(),pack.ReadSingle(),pack.ReadSingle());
            float metal=pack.ReadSingle(),rough=pack.ReadSingle();
            int skin=pack.ReadInt32();
            if(!skins.TryGetValue(skin,out var shell))skins[skin]=shell=new Shell();
            int count=pack.ReadInt32();
            float far=pack.ReadSingle()/32767,wide=pack.ReadSingle()/32767;
            var vs=new Vector3[count];var uv=new Vector2[count];
            for(int v=0;v<count;v++)vs[v]=new Vector3(pack.ReadInt16()*far,pack.ReadInt16()*far,pack.ReadInt16()*far);
            for(int v=0;v<count;v++)uv[v]=new Vector2(pack.ReadInt16()*wide,pack.ReadInt16()*wide);
            var ix=new int[pack.ReadInt32()];
            for(int j=0;j<ix.Length;j++)ix[j]=pack.ReadUInt16();
            Forge(shell,vs,uv,ix,new Vector4(tint.r,tint.g,tint.b,Mathf.Clamp(1-rough*.62f,.34f,.8f)),Mathf.Clamp(metal,.12f,.92f),skin<0?.38f:.52f);
        }
        Weld(part,skins);
        return modules[i]=part;
    }
    class Shell
    {
        public readonly List<Vector3> p=new List<Vector3>(), n=new List<Vector3>(), uv=new List<Vector3>();
        public readonly List<Vector4> edge=new List<Vector4>(), tint=new List<Vector4>();
    }
    // One mesh per moving part, one submesh per livery, and a last one spanning them all for the shadow.
    void Weld(GameObject part,SortedDictionary<int,Shell> skins)
    {
        var all=new Shell();var coats=new List<Material>();var spans=new List<Vector2Int>();
        foreach(var pair in skins)
        {
            var s=pair.Value;spans.Add(new Vector2Int(all.p.Count,s.p.Count));
            all.p.AddRange(s.p);all.n.AddRange(s.n);all.uv.AddRange(s.uv);all.edge.AddRange(s.edge);all.tint.AddRange(s.tint);
            var m=Coat(Color.white,.3f,.55f,.5f);m.SetFloat("_Edges",1);
            if(pair.Key>=0)m.mainTexture=Livery(pair.Key);
            coats.Add(m);
        }
        spans.Add(new Vector2Int(0,all.p.Count));
        var mesh=new Mesh{name="machine",indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
        mesh.SetVertices(all.p);mesh.SetNormals(all.n);mesh.SetUVs(0,all.uv);mesh.SetUVs(1,all.edge);mesh.SetUVs(2,all.tint);
        mesh.subMeshCount=spans.Count;
        for(int i=0;i<spans.Count;i++)
        {
            var ix=new int[spans[i].y];for(int k=0;k<ix.Length;k++)ix[k]=spans[i].x+k;
            mesh.SetTriangles(ix,i);
        }
        mesh.RecalculateBounds();mesh.UploadMeshData(true);
        part.AddComponent<MeshFilter>().sharedMesh=mesh;
        part.AddComponent<MeshRenderer>().sharedMaterials=coats.ToArray();
    }
    // Rounds shallow angles, keeps hard ones crisp, and records how far each point is from a hard edge.
    static void Forge(Shell shell,Vector3[] vs,Vector2[] uv,int[] ix,Vector4 tint,float metal,float wear)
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
        var P=new Vector3[n];var N=new Vector3[n];var U=new Vector2[n];var D=new Vector3[n];
        for(int t=0;t<n/3;t++)
        {
            var flat=face[t].normalized;float twice=face[t].magnitude;
            for(int c=0;c<3;c++)
            {
                int k=t*3+c;var sum=Vector3.zero;
                foreach(int f in around[id[ix[k]]])if(Vector3.Dot(face[f].normalized,flat)>.72f)sum+=face[f];
                P[k]=vs[ix[k]];U[k]=uv[ix[k]];N[k]=sum.sqrMagnitude>0?sum.normalized:Vector3.up;
            }
            for(int c=0;c<3;c++)
            {
                int a=ix[t*3+(c+1)%3],b=ix[t*3+(c+2)%3];
                bool sharp=hard.Contains(Edge(id[a],id[b]));float far=sharp?0:9;
                D[t*3][c]=D[t*3+1][c]=D[t*3+2][c]=far;
                if(sharp)D[t*3+c][c]=twice/Mathf.Max(1e-5f,(vs[a]-vs[b]).magnitude);
            }
        }
        shell.p.AddRange(P);shell.n.AddRange(N);
        for(int k=0;k<n;k++)
        {
            shell.uv.Add(new Vector3(U[k].x,U[k].y,wear));shell.edge.Add(new Vector4(D[k].x,D[k].y,D[k].z,metal));shell.tint.Add(tint);
        }
    }
    static int Family(int part)=>System.Array.IndexOf(Families,Brawl.Parts[part].from);
    int heroDrive;
    // Your robot: every fitted part is the part you see.
    Transform Rig(int[] kit,float size)
    {
        heroDrive=Family(kit[2]);
        return Assemble("Scrapzilla",heroDrive,Family(kit[1]),Family(kit[0]),Family(kit[1])==4?0:Family(kit[1]),size);
    }
    // A rival: its own body, wearing the part you could win from it.
    Transform Rival(string kind,int part)
    {
        int own=System.Array.IndexOf(Families,Brawl.Kinds[kind].from),slot=Brawl.Parts[part].slot,worn=Family(part);
        return Assemble(Brawl.Kinds[kind].name,slot==2?worn:own,slot==1?worn:own,slot==0?worn:own,own,kind=="K"?1.02f:kind=="B"?.88f:kind=="X"?.64f:.76f);
    }
    Transform Assemble(string name,int drive,int hull,int tool,int arm,float size)
    {
        if(modules==null)return Bot(name);
        var root=new GameObject(name).transform;
        int[] from={drive,hull,tool,arm};
        for(int i=0;i<4;i++)
        {
            var obj=Instantiate(Module(from[i]*4+i),root,false);
            obj.transform.localPosition=sockets[drive*4+i];
            if(i==2)obj.name="Tool";
            obj.SetActive(true);
        }
        root.localScale=Vector3.one*size;
        return root;
    }
}
