using UnityEngine;
using System.Collections.Generic;

public partial class Yard
{
    public Material steel;
    public Mesh boxMesh, wheelMesh;
    readonly Dictionary<int,Material> paints = new Dictionary<int,Material>();
    const int Iron=0x293038, Rust=0xA44623, Yellow=0xFFB324, Mint=0x58EBCB;
    Transform Piece(Transform parent,int color,float x,float y,float z,float w,float h,float d,bool round=false)
    {
        var obj=new GameObject(round?"Drum":"Panel");
        obj.AddComponent<MeshFilter>().sharedMesh=round?wheelMesh:boxMesh;
        obj.AddComponent<MeshRenderer>();
        var t=obj.transform;
        t.SetParent(parent,false);
        t.localPosition=new Vector3(x,y,z);
        t.localScale=new Vector3(w,round?h/2:h,d);
        if(round)t.localEulerAngles=new Vector3(0,0,90);
        if(!paints.ContainsKey(color))
        {
            var m=new Material(steel);
            m.color=new Color32((byte)(color>>16),(byte)(color>>8),(byte)color,255);
            m.SetFloat("_Glossiness",.26f);
            paints[color]=m;
        }
        obj.GetComponent<Renderer>().sharedMaterial=paints[color];
        return t;
    }

    Transform Bot(int[] kit,bool boss)
    {
        var root=new GameObject(boss?"Compactor":"Crusher").transform;
        int paint=boss?Rust:Yellow;
        int shell=kit[1]<0?Iron:kit[1]%10==4?0x75828A:kit[1]%10==7?0x427674:paint;
        Piece(root,shell,0,1,0,1.45f,1.12f,1.1f);
        Piece(root,Iron,0,1.83f,0,.94f,.5f,.7f);
        Piece(root,boss?0xFF4627:Mint,0,1.84f,.36f,.75f,.16f,.08f);
        Piece(root,Iron,-.49f,1.84f,-.4f,.16f,1,.17f);
        for(int j=-2;j<=2;j++)Piece(root,Iron,j*.21f,1,.56f,.11f,.61f,.06f);
        foreach(int side in new[]{-1,1})
        {
            if(kit[2]>=0 && kit[2]%10==5) Piece(root,Iron,side*.73f,.42f,0,.5f,.75f,1.94f);
            float size=kit[2]>=0 && kit[2]%10==8?1:.78f;
            foreach(int end in new[]{-1,1})
            {
                Piece(root,Iron,side*.78f,.42f,end*.52f,size,.44f,size,true);
                Piece(root,paint,side*1.02f,.42f,end*.52f,.37f,.07f,.37f,true);
            }
            Piece(root,paint,side*.95f,1.32f,0,.42f,.52f,.52f);
            Piece(root,0x849197,side,1.23f,.42f,.22f,.25f,.86f);
        }
        Piece(root,shell,-1,1.2f,.9f,.69f,.9f,.28f);
        var arm=new GameObject("Tool").transform;
        arm.SetParent(root,false);
        arm.localPosition=new Vector3(1,1.22f,.85f);
        if(kit[0]>=0 && kit[0]%10==6)
        {
            Piece(arm,0xBCC9C7,0,0,.24f,1,.18f,1,true);
            for(int i=0;i<6;i++)Piece(arm,Iron,0,0,.24f,.14f,.12f,1.18f).localEulerAngles=new Vector3(30*i,0,0);
        }
        else if(kit[0]>=0 && kit[0]%10==3)
            foreach(int s in new[]{-1,1})Piece(arm,Yellow,s*.23f,0,.23f,.15f,.42f,.8f).localEulerAngles=new Vector3(0,-s*18,0);
        else Piece(arm,Iron,0,0,.2f,.88f,.67f,.45f);
        return root;
    }

    void BuildYard()
    {
        var cam=new GameObject("View").AddComponent<Camera>();
        eye=cam.transform;
        cam.clearFlags=CameraClearFlags.SolidColor;
        cam.backgroundColor=new Color32(214,172,129,255);
        cam.fieldOfView=49;
        RenderSettings.ambientLight=new Color(.56f,.55f,.57f);
        var sun=new GameObject("Late shift").AddComponent<Light>();
        sun.type=LightType.Directional;
        sun.transform.eulerAngles=new Vector3(58,-36,0);
        sun.shadows=LightShadows.Soft;
        Depot();
        sun.color=new Color(1,.84f,.65f);sun.intensity=1.35f;
        RenderSettings.fog=true;
        RenderSettings.fogMode=FogMode.Linear;
        RenderSettings.fogStartDistance=12;
        RenderSettings.fogEndDistance=49;
        RenderSettings.fogColor=new Color32(204,165,118,255);
        Piece(null,Iron,0,.035f,-24,7,.07f,7);
        for(int k=-3;k<=3;k++)
        {
            Piece(null,0x475259,k,.08f,-24,.955f,.06f,6.8f);
            Piece(null,Yellow,k,.13f,-21,.54f,.03f,.42f).localEulerAngles=new Vector3(0,25,0);
        }
        for(int i=-30;i<=30;i+=6)
        {
            float height=7+Mathf.Abs(i%13);
            Piece(null,0x483F39,i,height/2,-33,5.94f,height,3);
            for(int n=-2;n<=2;n++)
                Piece(null,n==1?Yellow:0x796351,i+n,height*.64f,-31.46f,.78f,1.1f,.11f);
            Piece(null,Iron,i,height,-33,1.2f,8,1.2f,true).localEulerAngles=Vector3.zero;
            Piece(null,Rust,i,height+2,-33,1.26f,.7f,1.26f,true).localEulerAngles=Vector3.zero;
        }
        foreach(int side in new[]{-1,1})
        {
            Piece(null,0x233035,side*6,4,-29,.65f,8,.65f);
            for(int k=0;k<8;k++)Piece(null,Yellow,side*6,k+.3f,-28.64f,.64f,.37f,.08f);
            Piece(null,Yellow,side*14,6,13,1,12,1);
            Piece(null,Yellow,side*14,12,13,17,.86f,.92f);
            Piece(null,Iron,side*8,9,13,.1f,6,.1f);
            Piece(null,Rust,side*8,6,13,2,.78f,2,true).localEulerAngles=Vector3.zero;
        }
        Piece(null,Yellow,0,7.8f,-29,13,.8f,.75f);
        for(int i=-32;i<=32;i+=4)
        {
            Piece(null,Iron,i,2,34,3.95f,4,.4f);
            Piece(null,i%8==0?Rust:Iron,-34,2,i,.4f,4,3.95f);
            Piece(null,Iron,34,2,i,.4f,4,3.95f);
            Piece(null,Yellow,0,.02f,i,.17f,.04f,2);
        }
        for(int i=0;i<30;i++)
        {
            if((data.cleared&(1<<i))!=0)continue;
            var p=new GameObject("Salvage "+i).transform;
            junk[i]=p;
            p.position=new Vector3((i%6-2.5f)*10+Mathf.Sin(i*7)*1.7f,0,(i/6-2)*10+Mathf.Cos(i*4)*1.6f);
            p.localEulerAngles=new Vector3(0,i*47,0);
            int paint=new[]{Rust,0x478783,0xE2CCA2}[i%3];
            Piece(p,paint,0,.68f,0,3,1.15f,1.8f);
            if(i%3==2)
            {
                for(int n=0;n<3;n++)Piece(p,Iron,0,1.5f+n*.44f,0,1.7f,.41f,1.7f,true).localEulerAngles=Vector3.zero;
            }
            else Piece(p,Iron,.18f,1.48f,0,1.66f,.65f,1.58f);
            if(i%3==0)Piece(p,0xABC0BB,0,2,.4f,1.52f,.28f,1.52f,true);
            if(i%3==1)foreach(int x in new[]{-1,1})foreach(int z in new[]{-1,1})
                Piece(p,Iron,x,.42f,z*.83f,.92f,.34f,.92f,true).localEulerAngles=new Vector3(90,0,0);
            Dress(p,i%3);
            for(int j=-1;j<=1;j++)Piece(p,Yellow,j*.48f,.74f,.92f,.24f,.3f,.08f);
        }
        Piece(null,Iron,0,.03f,26,15,.06f,12);
        for(int i=0;i<4;i++)Piece(null,Yellow,i%2==0?-7:7,1,i<2?21:31,.35f,2,.35f);
    }
}
