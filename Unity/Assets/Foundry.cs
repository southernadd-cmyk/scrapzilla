using UnityEngine;
using System.IO;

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
        for(int i=0;i<20;i++)
        {
            sockets[i]=new Vector3(-bin.ReadSingle(),bin.ReadSingle(),bin.ReadSingle());
            var part=cache[i]=new GameObject("Salvage module "+i);
            part.SetActive(false);
            for(int n=bin.ReadInt32();n>0;n--)
            {
                var m=new Material(steel);
                m.color=new Color(bin.ReadSingle(),bin.ReadSingle(),bin.ReadSingle()).gamma;
                m.SetFloat("_Glossiness",.25f);
                int len=bin.ReadInt32();
                if(len>0)
                {
                    var texture=new Texture2D(2,2);
                    texture.LoadImage(bin.ReadBytes(len),true);
                    m.mainTexture=texture;
                }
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
                mesh.vertices=vs;mesh.uv=uv;mesh.triangles=ix;
                mesh.RecalculateNormals();
                var child=new GameObject("Scrap");
                child.transform.SetParent(part.transform,false);
                child.AddComponent<MeshFilter>().sharedMesh=mesh;
                child.AddComponent<MeshRenderer>().sharedMaterial=m;
            }
        }
        modules=cache;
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
        root.localScale=Vector3.one*.82f;
        return root;
    }
}
