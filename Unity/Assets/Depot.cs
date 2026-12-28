using UnityEngine;
using System.Collections.Generic;

public partial class Yard
{
    const int Brass=0xE68525, Pipe=0x88989C, Coal=0x161E25, Teal=0x245766;
    Transform Drum(Transform root,int paint,float x,float y,float z,float diameter,float height)
    {
        Transform t=Piece(root,paint,x,y,z,diameter,height,diameter,true);
        t.localRotation=Quaternion.identity;
        return t;
    }
    void Depot()
    {
        var root=new GameObject("South gantry").transform;
        var tex=new Texture2D(256,256,TextureFormat.RGB24,true);
        var pixels=new Color32[256*256];
        for(int i=0;i<pixels.Length;i++)
        {
            int x=i%256,y=i/256;
            float stain=Mathf.PerlinNoise(x*.024f,y*.024f);
            byte v=(byte)(x<2||y<2?72:125+stain*88+Random.Range(0,39));
            pixels[i]=new Color32(v,v,v,255);
        }
        tex.SetPixels32(pixels);tex.Apply();
        var floor=Piece(root,0x776353,0,-.25f,0,70,.5f,70);
        var fm=floor.GetComponent<Renderer>().material;
        fm.mainTexture=tex;fm.mainTextureScale=Vector2.one*19;
        floor.gameObject.AddComponent<BoxCollider>();
        for(int i=-14;i<=14;i++)
        {
            float x=i*.67f;
            Piece(root,i%2==0?Teal:0x19404C,x,3,-30,.66f,6,.33f);
            Piece(root,Iron,x+.32f,3,-29.8f,.065f,6,.18f);
            if(i%5==0)
            {
                Piece(root,Coal,x,3,-29.54f,.32f,6,.4f);
                for(int k=0;k<5;k++)
                    Piece(root,Brass,x,.4f+k*.45f,-29.3f,.36f,.2f,.06f).localEulerAngles=new Vector3(0,0,20);
            }
        }
        for(int i=0;i<3;i++)
        {
            float y=3.7f+i*.36f;
            Piece(root,i==1?Rust:Pipe,0,y,-29, .27f,19,.27f,true);
            for(int k=-4;k<=4;k++)Piece(root,Coal,k*2,y,-29,.38f,.12f,.38f,true);
        }
        for(int i=-2;i<=2;i++)
        {
            float x=i*3.35f+1.65f;
            Piece(root,Coal,x,3,-29.3f,2.95f,.38f,.35f);
            Piece(root,0xBEFFFF,x,3,-29.1f,2.65f,.14f,.06f);
            for(int k=0;k<7;k++)Piece(root,Iron,x,1.05f+k*.16f,-29.5f,2.4f,.09f,.22f);
        }
        foreach(int side in new[]{-1,1})
        {
            for(int i=0;i<4;i++)
            {
                float x=side*(4+i*.86f);
                Drum(root,i%2==0?Rust:Teal,x,.62f,-27,.82f,1.24f);
                for(int k=0;k<3;k++)Drum(root,k==1?Brass:Coal,x,.12f+k*.5f,-27,.86f,.09f);
            }
            for(int i=0;i<7;i++)
                Piece(root,Brass,side*2.85f,.14f,-26.4f+i*.78f,.56f,.035f,.4f).localEulerAngles=new Vector3(0,side*28,0);
            for(int i=0;i<4;i++)
            {
                float z=-20+i*11;
                Piece(root,i%2==0?Teal:Rust,side*31,1.75f,z,4,3.5f,10);
                for(int n=-6;n<=6;n++)
                    Piece(root,Iron,side*28.96f,1.75f,z+n*.73f,.12f,3.44f,.14f);
            }
        }
        Drum(root,Coal,0,.09f,-24,5,.16f);
        Drum(root,Brass,0,.18f,-24,4.76f,.045f);
        Drum(root,Iron,0,.21f,-24,4.55f,.06f);
        for(int i=0;i<24;i++)
        {
            float a=i*Mathf.PI/12;
            Drum(root,Pipe,2.12f*Mathf.Sin(a),.25f,-24+2.12f*Mathf.Cos(a),.11f,.04f);
        }
        foreach(int c in new[]{0xBEFFFF,Brass})
        {
            var m=paints[c];
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor",m.color*(c==0xBEFFFF?1.5f:.35f));
        }
        // Merge the static runs by material, leaving salvage pieces independent.
        var groups=new Dictionary<Material,List<CombineInstance>>();
        foreach(var f in root.GetComponentsInChildren<MeshFilter>())
        {
            if(f.transform==floor)continue;
            var renderer=f.GetComponent<MeshRenderer>();
            Material m=renderer.sharedMaterial;
            if(!groups.ContainsKey(m))groups[m]=new List<CombineInstance>();
            groups[m].Add(new CombineInstance{mesh=f.sharedMesh,transform=f.transform.localToWorldMatrix});
            f.gameObject.SetActive(false);
        }
        foreach(var pair in groups)
        {
            var batch=new GameObject("Gantry");
            var mesh=new Mesh();
            mesh.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
            mesh.CombineMeshes(pair.Value.ToArray());
            batch.AddComponent<MeshFilter>().sharedMesh=mesh;
            batch.AddComponent<MeshRenderer>().sharedMaterial=pair.Key;
        }
        var lamp=new GameObject("Welding light").AddComponent<Light>();
        lamp.type=LightType.Point;lamp.range=10;lamp.intensity=3;
        lamp.color=new Color(.35f,.87f,1);lamp.transform.position=new Vector3(-3,3,-26);
    }

    void Dress(Transform p,int kind)
    {
        if(kind==0)
        {
            Piece(p,Coal,.24f,2,.4f,.54f,1.95f,.54f,true);
            Piece(p,Brass,.99f,2,.4f,.29f,.53f,.29f,true);
            for(int j=0;j<8;j++)Piece(p,Pipe,0,2,.4f,.12f,.16f,1.79f).localEulerAngles=new Vector3(j*22.5f,0,0);
            for(int j=0;j<4;j++)Piece(p,Iron,-.91f,.72f,-.56f+j*.35f,1.32f,.1f,.1f,true);
        }
        else if(kind==1)
        {
            Piece(p,Teal,.1f,1.51f,0,1.89f,.54f,1.63f);
            Piece(p,Rust,.1f,1.86f,0,2,.12f,1.69f);
            foreach(int k in new[]{-1,1})Piece(p,0xBEFFFF,-1.52f,.91f,k*.54f,.11f,.23f,.38f);
        }
        else
        {
            for(int j=0;j<3;j++)Drum(p,Pipe,0,1.72f+j*.44f,0,.84f,.045f);
        }
        for(int i=0;i<5;i++)Piece(p,Coal,-1.52f,.49f+i*.1f,0,.08f,.05f,.71f);
        for(int j=0;j<2;j++)Piece(p,Iron,j*2.64f-1.32f,.63f,0,.1f,1.2f,1.86f);
    }
}
