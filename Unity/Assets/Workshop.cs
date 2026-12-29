using UnityEngine;
using System.Collections.Generic;

public partial class Yard
{
    public Material steel;
    public Mesh boxMesh, wheelMesh;
    readonly Dictionary<int,Material> paints=new Dictionary<int,Material>();
    const int Iron=0x3A3F44, Rust=0x8E3B1E, Yellow=0xD98E1C, Mint=0x58EBCB, Brass=0xB8651E, Pipe=0x88989C, Coal=0x1B2025, Teal=0x2A5F66;
    static Color Hex(int c)=>new Color32((byte)(c>>16),(byte)(c>>8),(byte)c,255);
    Texture2D rustTex, rustBump;
    Material Coat(Color paint,float metal,float gloss,float wear)
    {
        if(!rustTex){rustTex=Resources.Load<Texture2D>("Tex/rusty_metal_02_d");rustBump=Resources.Load<Texture2D>("Tex/rusty_metal_02_n");}
        var m=new Material(Site.Find("Paint")){color=paint};
        m.SetTexture("_Rust",rustTex);m.SetTexture("_RustN",rustBump);m.SetTexture("_Grime",site.noise);
        m.SetFloat("_Metal",metal);m.SetFloat("_Gloss",gloss);m.SetFloat("_Wear",wear);
        return m;
    }
    Material Paint(int color)
    {
        if(!paints.TryGetValue(color,out var m))paints[color]=m=Coat(Hex(color),color==Pipe||color==Iron?.8f:.25f,.5f,.55f);
        return m;
    }
    // Simple moving parts: smash debris and the thrown drum bands.
    Transform Piece(Transform parent,int color,float x,float y,float z,float w,float h,float d,bool round=false)
    {
        var obj=new GameObject(round?"Drum":"Panel");
        obj.AddComponent<MeshFilter>().sharedMesh=round?wheelMesh:boxMesh;
        obj.AddComponent<MeshRenderer>().sharedMaterial=Paint(color);
        var t=obj.transform;
        t.SetParent(parent,false);
        t.localPosition=new Vector3(x,y,z);
        t.localScale=new Vector3(w,round?h/2:h,d);
        if(round)t.localEulerAngles=new Vector3(0,0,90);
        return t;
    }
    // Fallback machine for editor runs without the salvage pack.
    Transform Bot(string name)
    {
        var root=new GameObject(name).transform;
        int paint=name=="Scrapzilla"?Yellow:Rust;
        Piece(root,paint,0,1,0,1.45f,1.12f,1.1f);
        Piece(root,Iron,0,1.83f,0,.94f,.5f,.7f);
        foreach(int side in new[]{-1,1})foreach(int end in new[]{-1,1})Piece(root,Iron,side*.78f,.42f,end*.52f,.78f,.44f,.78f,true);
        var arm=new GameObject("Tool").transform;
        arm.SetParent(root,false);
        arm.localPosition=new Vector3(1,1.22f,.85f);
        Piece(arm,Iron,0,0,.2f,.88f,.67f,.45f);
        Piece(root,Iron,-1,1.22f,.5f,.4f,.4f,.9f);
        return root;
    }
}
