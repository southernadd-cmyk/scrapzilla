using UnityEngine;
using System.Collections.Generic;
using System.IO;

// Gathers static scenery into one mesh per material and ground cell.
public class Site
{
    class Batch
    {
        public List<Vector3> v=new List<Vector3>(), n=new List<Vector3>();
        public List<Vector2> uv=new List<Vector2>();
        public List<int> ix=new List<int>();
    }
    public class Prop { public string[] mats; public Mesh[] meshes; }
    readonly Dictionary<(Material,int,int),Batch> batches=new Dictionary<(Material,int,int),Batch>();
    readonly Dictionary<string,Material> mats=new Dictionary<string,Material>();
    public readonly Dictionary<string,Prop> props=new Dictionary<string,Prop>();
    public readonly System.Random dice=new System.Random(41);
    public readonly Texture2D noise=Resources.Load<Texture2D>("Fx/noise");
    const float Cell=24;

    public float R(float a,float b)=>a+(b-a)*(float)dice.NextDouble();
    public static Shader Find(string file)
    {
        var s=Resources.Load<Shader>("Shaders/"+file);
        if(!s)Debug.LogError("Shader missing: "+file);
        return s;
    }
    static Texture2D Tex(string n)
    {
        var t=Resources.Load<Texture2D>("Tex/"+n);
        if(!t)Debug.LogError("Texture missing: "+n);
        return t;
    }
    public Material Scan(string id,string tex,Color tint,float desat=0,float dirt=.6f,float gloss=1,float metal=1,float bump=1)
    {
        if(mats.TryGetValue(id,out var m))return m;
        m=new Material(Find("Surface")){name=id};
        m.mainTexture=Tex(tex+"_d");
        m.SetTexture("_BumpMap",Tex(tex+"_n"));m.SetTexture("_Mask",Tex(tex+"_m"));m.SetTexture("_Grime",noise);
        m.color=tint;m.SetFloat("_Desat",desat);m.SetFloat("_Dirt",dirt);m.SetFloat("_Gloss",gloss);m.SetFloat("_Metal",metal);m.SetFloat("_Bump",bump);
        return mats[id]=m;
    }
    public Material Mark(string sprite,Color tint,float gloss=.2f)
    {
        string id="mark "+sprite+tint;
        if(mats.TryGetValue(id,out var m))return m;
        m=new Material(Find("Decal")){name=id,color=tint};
        m.mainTexture=Resources.Load<Texture2D>("Fx/"+sprite);m.SetFloat("_Gloss",gloss);
        return mats[id]=m;
    }
    public void LoadProps()
    {
        using(var bin=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("Props").bytes)))
        {
            string Word()=>System.Text.Encoding.UTF8.GetString(bin.ReadBytes(bin.ReadInt32()));
            for(int k=bin.ReadInt32();k>0;k--)
            {
                string name=Word();
                int n=bin.ReadInt32();
                var p=new Prop{mats=new string[n],meshes=new Mesh[n]};
                for(int i=0;i<n;i++)
                {
                    p.mats[i]=Word();
                    int c=bin.ReadInt32();
                    var v=new Vector3[c];var nn=new Vector3[c];var uv=new Vector2[c];
                    for(int j=0;j<c;j++)
                    {
                        v[j]=new Vector3(bin.ReadSingle(),bin.ReadSingle(),bin.ReadSingle());
                        nn[j]=new Vector3(bin.ReadSingle(),bin.ReadSingle(),bin.ReadSingle());
                        uv[j]=new Vector2(bin.ReadSingle(),bin.ReadSingle());
                    }
                    // Round things spin about their hub, not their foot.
                    if(name=="tyre"||name=="rim")for(int j=0;j<c;j++)v[j].y-=name=="tyre"?.3f:.2f;
                    var ix=new int[bin.ReadInt32()];
                    for(int j=0;j<ix.Length;j++)ix[j]=bin.ReadInt32();
                    var mesh=new Mesh{name=name,indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
                    mesh.vertices=v;mesh.normals=nn;mesh.uv=uv;mesh.triangles=ix;mesh.RecalculateTangents();
                    p.meshes[i]=mesh;
                }
                props[name]=p;
            }
        }
    }
    Batch At(Material m,Vector3 p)
    {
        var key=(m,Mathf.FloorToInt(p.x/Cell),Mathf.FloorToInt(p.z/Cell));
        if(!batches.TryGetValue(key,out var b))batches[key]=b=new Batch();
        return b;
    }
    // A bevelled box: the narrow edges catch the sun, which is what makes it read as solid.
    public void Box(Material m,Vector3 at,Vector3 size,Quaternion rot,float bevel=.035f,float tile=.42f)
    {
        var b=At(m,at);
        var h=size*.5f;
        bevel=Mathf.Min(bevel,Mathf.Min(h.x,Mathf.Min(h.y,h.z))*.45f);
        var shift=new Vector2(R(0,1),R(0,1));
        int start=b.v.Count;
        for(int axis=0;axis<3;axis++)for(int s=-1;s<=1;s+=2)for(int c=0;c<4;c++)
        {
            int u=(axis+1)%3,w=(axis+2)%3;
            var p=Vector3.zero;var n=Vector3.zero;
            p[axis]=s*h[axis];n[axis]=s;
            p[u]=((c&1)==0?-1:1)*(h[u]-bevel);p[w]=((c&2)==0?-1:1)*(h[w]-bevel);
            b.v.Add(at+rot*p);b.n.Add(rot*n);
            b.uv.Add((axis==0?new Vector2(p.z,p.y):axis==1?new Vector2(p.x,p.z):new Vector2(p.x,p.y))*tile+shift);
        }
        // Vertex on the face (axis,sign) nearest the corner (x,y,z).
        int V(int axis,int sx,int sy,int sz)
        {
            var q=new[]{sx,sy,sz};
            return start+axis*8+(q[axis]>0?4:0)+(q[(axis+1)%3]>0?1:0)+(q[(axis+2)%3]>0?2:0);
        }
        void Tri(int i,int j,int k)
        {
            var g=Vector3.Cross(b.v[j]-b.v[i],b.v[k]-b.v[i]);
            if(Vector3.Dot(g,b.n[i]+b.n[j]+b.n[k])<0){int t=j;j=k;k=t;}
            b.ix.Add(i);b.ix.Add(j);b.ix.Add(k);
        }
        for(int f=0;f<6;f++){int o=start+f*4;Tri(o,o+1,o+2);Tri(o+1,o+3,o+2);}
        for(int s=-1;s<=1;s+=2)for(int t=-1;t<=1;t+=2)
        {
            Tri(V(0,s,t,-1),V(1,s,t,-1),V(0,s,t,1));Tri(V(1,s,t,-1),V(1,s,t,1),V(0,s,t,1));
            Tri(V(1,-1,s,t),V(2,-1,s,t),V(1,1,s,t));Tri(V(2,-1,s,t),V(2,1,s,t),V(1,1,s,t));
            Tri(V(0,s,-1,t),V(2,s,-1,t),V(0,s,1,t));Tri(V(2,s,-1,t),V(2,s,1,t),V(0,s,1,t));
            for(int r=-1;r<=1;r+=2)Tri(V(0,s,t,r),V(1,s,t,r),V(2,s,t,r));
        }
    }
    public void Box(Material m,float x,float y,float z,float w,float h,float d,float yaw=0,float bevel=.035f,float tile=.42f)
        =>Box(m,new Vector3(x,y,z),new Vector3(w,h,d),Quaternion.Euler(0,yaw,0),bevel,tile);
    public void Quad(Material m,Vector3 at,Vector3 right,Vector3 up,Vector2 tiles)
    {
        var b=At(m,at);int o=b.v.Count;var n=Vector3.Cross(up,right).normalized;
        for(int i=0;i<4;i++)
        {
            float x=(i&1)-.5f,y=(i>>1)-.5f;
            b.v.Add(at+right*x+up*y);b.n.Add(n);b.uv.Add(new Vector2((x+.5f)*tiles.x,(y+.5f)*tiles.y));
        }
        b.ix.AddRange(new[]{o,o+2,o+1,o+1,o+2,o+3});
    }
    // Flat on the ground, turned by yaw.
    public void Floor(Material m,float x,float z,float w,float d,float yaw,float tx=1,float ty=1,float y=.006f)
    {
        var q=Quaternion.Euler(0,yaw,0);
        Quad(m,new Vector3(x,y,z),q*Vector3.right*w,q*Vector3.forward*d,new Vector2(tx,ty));
    }
    public void Tube(Material m,Vector3 a,Vector3 c,float radius,int sides=12,float tile=.42f,float taper=1)
    {
        var b=At(m,(a+c)/2);
        var dir=(c-a).normalized;
        var u=Vector3.Cross(dir,Mathf.Abs(dir.y)>.9f?Vector3.right:Vector3.up).normalized;
        var w=Vector3.Cross(dir,u);
        float len=(c-a).magnitude;int o=b.v.Count;
        for(int i=0;i<=sides;i++)
        {
            float t=i*Mathf.PI*2/sides;var n=u*Mathf.Cos(t)+w*Mathf.Sin(t);
            for(int e=0;e<2;e++)
            {
                b.v.Add((e==0?a:c)+n*radius*(e==0?1:taper));b.n.Add(n);
                b.uv.Add(new Vector2(i*Mathf.Max(1,Mathf.Round(radius*6.28f*tile))/sides,e*len*tile));
            }
        }
        for(int i=0;i<sides;i++){int q=o+i*2;b.ix.AddRange(new[]{q,q+2,q+1,q+1,q+2,q+3});}
        for(int e=0;e<2;e++)
        {
            int k=b.v.Count;var p=e==0?a:c;var n=e==0?-dir:dir;float r=radius*(e==0?1:taper);
            b.v.Add(p);b.n.Add(n);b.uv.Add(Vector2.zero);
            for(int i=0;i<=sides;i++)
            {
                float t=i*Mathf.PI*2/sides;var s=u*Mathf.Cos(t)+w*Mathf.Sin(t);
                b.v.Add(p+s*r);b.n.Add(n);b.uv.Add(new Vector2(Mathf.Cos(t),Mathf.Sin(t))*r*tile);
            }
            for(int i=0;i<sides;i++)b.ix.AddRange(e==0?new[]{k,k+2+i,k+1+i}:new[]{k,k+1+i,k+2+i});
        }
    }
    public Material PropMat(string key)
        =>Scan(key,key,Color.white,0,key=="covered_car"?.5f:.32f);
    public void Place(string name,Vector3 at,Quaternion rot,Vector3 scale,Material swap=null)
    {
        var p=props[name];
        for(int i=0;i<p.meshes.Length;i++)
        {
            var b=At(swap?swap:PropMat(p.mats[i]),at);
            int o=b.v.Count;var mesh=p.meshes[i];
            var inv=new Vector3(1/scale.x,1/scale.y,1/scale.z);
            foreach(var v in mesh.vertices)b.v.Add(at+rot*Vector3.Scale(v,scale));
            foreach(var n in mesh.normals)b.n.Add((rot*Vector3.Scale(n,inv)).normalized);
            b.uv.AddRange(mesh.uv);
            foreach(int k in mesh.triangles)b.ix.Add(o+k);
        }
    }
    public void Place(string name,float x,float y,float z,float yaw,float scale=1,Material swap=null)
        =>Place(name,new Vector3(x,y,z),Quaternion.Euler(0,yaw,0),Vector3.one*scale,swap);
    // A loose copy that can be moved or smashed.
    public Transform Loose(string name,Transform parent,Vector3 at,Quaternion rot,float scale,Material swap=null)
    {
        var p=props[name];
        var root=new GameObject(name).transform;
        root.SetParent(parent,false);root.localPosition=at;root.localRotation=rot;root.localScale=Vector3.one*scale;
        for(int i=0;i<p.meshes.Length;i++)
        {
            var g=i==0?root.gameObject:new GameObject(name+" trim");
            if(i>0)g.transform.SetParent(root,false);
            g.AddComponent<MeshFilter>().sharedMesh=p.meshes[i];
            g.AddComponent<MeshRenderer>().sharedMaterial=swap?swap:PropMat(p.mats[i]);
        }
        return root;
    }
    public void Container(Material m,Material frame,float x,float y,float z,float yaw,float length,bool doors)
    {
        const float W=2.44f,H=2.6f;
        var q=Quaternion.Euler(0,yaw,0);var at=new Vector3(x,y,z);
        var b=At(m,at);
        void Wall(Vector3 from,Vector3 along,Vector3 outward,float len)
        {
            float[] step={.1f,.035f,.1f,.035f};
            float s=.08f,depth=.045f;int k=0;
            var pts=new List<Vector2>{new Vector2(s,0)};
            while(s<len-.16f){s+=step[k%4];pts.Add(new Vector2(s,k%4==1||k%4==2?-depth:0));k++;}
            for(int i=0;i+1<pts.Count;i++)
            {
                var a=from+along*pts[i].x+outward*pts[i].y;var c=from+along*pts[i+1].x+outward*pts[i+1].y;
                var n=Vector3.Cross(Vector3.up,c-a).normalized;if(Vector3.Dot(n,outward)<0)n=-n;
                int o=b.v.Count;
                foreach(var p in new[]{a,c})for(int e=0;e<2;e++)
                {
                    b.v.Add(at+q*(p+Vector3.up*(e==0?.12f:H-.1f)));b.n.Add(q*n);
                    b.uv.Add(new Vector2((p==a?pts[i].x:pts[i+1].x)*.4f,e*H*.4f)+new Vector2(x*.13f,z*.07f+y));
                }
                var g=Vector3.Cross(b.v[o+1]-b.v[o],b.v[o+2]-b.v[o]);
                b.ix.AddRange(Vector3.Dot(g,b.n[o])>0?new[]{o,o+1,o+2,o+2,o+1,o+3}:new[]{o,o+2,o+1,o+1,o+2,o+3});
            }
        }
        float L=length/2;
        Wall(new Vector3(W/2-.03f,0,-L),Vector3.forward,Vector3.right,length);
        Wall(new Vector3(-W/2+.03f,0,-L),Vector3.forward,Vector3.left,length);
        Wall(new Vector3(-W/2,0,-L+.03f),Vector3.right,Vector3.back,W);
        if(!doors)Wall(new Vector3(-W/2,0,L-.03f),Vector3.right,Vector3.forward,W);
        void Bar(Material k,float bx,float by,float bz,float w,float h,float d)=>Box(k,at+q*new Vector3(bx,by,bz),new Vector3(w,h,d),q,.018f);
        foreach(int i in new[]{-1,1})
        {
            foreach(int j in new[]{-1,1}){Bar(frame,i*(W/2-.05f),H/2,j*(L-.05f),.13f,H,.13f);Bar(frame,0,j>0?H-.06f:.07f,i*(L-.05f),W,.13f,.12f);}
            foreach(int j in new[]{0,1})Bar(frame,i*(W/2-.05f),j==0?.07f:H-.05f,0,.11f,.13f,length);
        }
        Bar(m,0,H-.04f,0,W-.1f,.05f,length-.1f);
        if(doors)foreach(int i in new[]{-1,1})
        {
            Bar(m,i*.58f,H/2,L-.06f,1.1f,H-.26f,.06f);
            foreach(float k in new[]{.3f,.86f}){Bar(frame,i*k,H/2,L,.045f,H-.3f,.045f);Bar(frame,i*(k+.08f),1.05f,L+.03f,.24f,.05f,.04f);}
        }
    }
    public void Blades(Material m,Vector3 at,int count,float spread,float height)
    {
        var b=At(m,at);
        for(int i=0;i<count;i++)
        {
            float a=R(0,6.28f),r=R(0,1)*spread,t=R(0,6.28f),h=height*R(.45f,1.15f),bend=R(.1f,.65f)*h,w=R(.008f,.017f);
            var p=at+new Vector3(Mathf.Cos(a)*r,0,Mathf.Sin(a)*r);
            var f=new Vector3(Mathf.Cos(t),0,Mathf.Sin(t));var s=new Vector3(-f.z,0,f.x)*w;
            float hue=R(0,1)<.25f?R(.5f,1):R(0,.3f);int o=b.v.Count;
            for(int k=0;k<3;k++)
            {
                float y=k*.5f;var c=p+Vector3.up*h*y*(1-.18f*y)+f*bend*y*y;var n=(f*.8f+Vector3.up*(.5f+y*.4f)).normalized;
                b.v.Add(c-s*(1-y*.9f));b.v.Add(c+s*(1-y*.9f));b.n.Add(n);b.n.Add(n);
                b.uv.Add(new Vector2(hue,y));b.uv.Add(new Vector2(hue,y));
            }
            b.ix.AddRange(new[]{o,o+2,o+1,o+1,o+2,o+3,o+2,o+4,o+3,o+3,o+4,o+5});
        }
    }
    public void Finish(Transform root)
    {
        foreach(var pair in batches)
        {
            var b=pair.Value;
            var mesh=new Mesh{indexFormat=b.v.Count>65000?UnityEngine.Rendering.IndexFormat.UInt32:UnityEngine.Rendering.IndexFormat.UInt16};
            mesh.SetVertices(b.v);mesh.SetNormals(b.n);mesh.SetUVs(0,b.uv);mesh.SetTriangles(b.ix,0);
            mesh.RecalculateTangents();mesh.UploadMeshData(true);
            var g=new GameObject(pair.Key.Item1.name);g.transform.SetParent(root,false);
            g.AddComponent<MeshFilter>().sharedMesh=mesh;
            var r=g.AddComponent<MeshRenderer>();r.sharedMaterial=pair.Key.Item1;
            if(pair.Key.Item1.shader.name=="Scrap/Decal")r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        }
        batches.Clear();
    }
}
