using UnityEngine;
using System.Collections.Generic;

// The breaker's yard: a dead concrete works, low sun, twenty years of scrap.
public partial class Yard
{
    Site site;
    Lens lens;
    Shade shade;
    Material concrete, wall, dirty, cracked, sheet, rustplate, plate, beam, yellow, dark, glowWarm, glowRed, frame;
    Material[] cans;
    static readonly Vector3 HeroMark=new Vector3(-2.1f,0,20.7f), FoeMark=new Vector3(1.45f,0,26.3f);

    void BuildYard()
    {
        site=new Site();
        site.LoadProps();
        var cam=new GameObject("View").AddComponent<Camera>();
        cam.tag="MainCamera";
        eye=cam.transform;
        cam.clearFlags=CameraClearFlags.Skybox;
        cam.nearClipPlane=.12f;cam.farClipPlane=420;cam.fieldOfView=38;
        lens=cam.gameObject.AddComponent<Lens>();

        var sun=new GameObject("Low sun").AddComponent<Light>();
        sun.type=LightType.Directional;
        sun.transform.eulerAngles=new Vector3(27,-79,0);
        sun.color=new Color(1,.86f,.69f);sun.intensity=2.9f;
        sun.shadows=LightShadows.None;sun.shadowStrength=.97f;
        shade=cam.gameObject.AddComponent<Shade>();shade.sun=sun;lens.shade=shade;lens.sun=-sun.transform.forward;
        RenderSettings.sun=sun;
        RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor=new Color(.60f,.70f,.82f);
        RenderSettings.ambientEquatorColor=new Color(.44f,.42f,.40f);
        RenderSettings.ambientGroundColor=new Color(.25f,.19f,.14f);
        RenderSettings.fog=false;
        var sky=new Material(Site.Find("Sky"));
        sky.SetTexture("_Sky",Resources.Load<Cubemap>("Sky/freight"));
        sky.SetFloat("_Turn",0);sky.SetFloat("_Gain",.95f);
        RenderSettings.skybox=sky;
        RenderSettings.defaultReflectionMode=UnityEngine.Rendering.DefaultReflectionMode.Custom;
        RenderSettings.customReflectionTexture=Resources.Load<Cubemap>("Sky/freight_spec");
        RenderSettings.reflectionIntensity=.85f;

        concrete=site.Scan("concrete","concrete_wall_008",new Color(.45f,.45f,.44f),.35f,1.3f,.9f,0,1.3f);
        wall=site.Scan("scarred wall","dirty_concrete",new Color(.62f,.61f,.59f),0,.9f,.9f,0,1.5f);
        cracked=site.Scan("cracked","cracked_concrete_wall",new Color(.44f,.44f,.43f),.3f,1.2f,.8f,0,1.4f);
        dirty=site.Scan("slab","damaged_concrete_floor",new Color(1.5f,1.42f,1.35f),.3f,.5f,1,0,1.2f);
        sheet=site.Scan("sheet","worn_corrugated_iron",new Color(.60f,.62f,.62f),0,1.1f,1,.8f,1.3f);
        rustplate=site.Scan("rust","rusty_metal_sheet",new Color(.62f,.40f,.27f),.2f,.5f,.9f,.5f,1.4f);
        plate=site.Scan("plate","metal_plate_02",new Color(.85f,.85f,.88f),.1f,.4f,1,.7f,1.3f);
        beam=site.Scan("beam","rusty_painted_metal",new Color(.60f,.42f,.36f),.25f,.7f,.9f,.35f);
        yellow=site.Scan("hazard steel","green_metal_rust",new Color(1.15f,.68f,.12f),1,.8f,1,.15f);
        dark=site.Scan("dark steel","green_metal_rust",new Color(.17f,.18f,.20f),1,.4f,1.1f,.6f);
        frame=site.Scan("can frame","green_metal_rust",new Color(.24f,.20f,.18f),1,.8f,.8f,.4f);
        cans=new[]{
            site.Scan("can red","rusty_painted_metal",new Color(.95f,.72f,.66f),0,1.1f,1,.2f),
            site.Scan("can blue","green_metal_rust",new Color(.19f,.40f,.50f),1,1.1f,1,.2f,1.5f),
            site.Scan("can bone","green_metal_rust",new Color(.86f,.80f,.68f),1,1.3f,1,.15f,1.5f),
            site.Scan("can orange","green_metal_rust",new Color(1.05f,.36f,.10f),1,1.1f,1,.15f,1.5f)};
        glowWarm=site.Scan("warm lamp","metal_plate_02",Color.black,0,0,1,0);glowWarm.SetColor("_Glow",new Color(9,5.6f,2.6f));
        glowRed=site.Scan("red lamp","metal_plate_02",Color.black,0,0,1,0);glowRed.SetColor("_Glow",new Color(7,.5f,.25f));

        var set=new GameObject("Yard").transform;
        Floor(set);
        Hall();ScarWall();ArenaDressing();Perimeter();AssemblyShed();Horizon();Greenery();
        site.Finish(set);
        shade.Still(set);
        Wrecks();
        StartAir();
    }
    void Floor(Transform root)
    {
        var g=new GameObject("Floor");g.transform.SetParent(root,false);
        var m=new Mesh();const float S=130;
        m.vertices=new[]{new Vector3(-S,0,-S),new Vector3(-S,0,S),new Vector3(S,0,S),new Vector3(S,0,-S)};
        m.normals=new[]{Vector3.up,Vector3.up,Vector3.up,Vector3.up};
        m.tangents=new[]{new Vector4(1,0,0,-1),new Vector4(1,0,0,-1),new Vector4(1,0,0,-1),new Vector4(1,0,0,-1)};
        m.triangles=new[]{0,1,2,0,2,3};
        g.AddComponent<MeshFilter>().sharedMesh=m;
        var mat=new Material(Site.Find("Ground"));
        void T(string slot,string n)=>mat.SetTexture(slot,Resources.Load<Texture2D>("Tex/"+n));
        T("_MainTex","asphalt_04_d");T("_BumpMap","asphalt_04_n");T("_Mask","asphalt_04_m");T("_Rub","concrete_debris_d");T("_RubN","concrete_debris_n");
        mat.SetTexture("_Grime",site.noise);
        g.AddComponent<MeshRenderer>().sharedMaterial=mat;
        g.GetComponent<MeshRenderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        var c=g.AddComponent<BoxCollider>();c.center=new Vector3(0,-.5f,0);c.size=new Vector3(2*S,1,2*S);
    }
    void Hall()
    {
        // Back wall sits in shadow; everything in front of it is deep relief.
        site.Box(concrete,0,12,44,104,24,4,0,.1f,.2f);
        string[] tag={"st_B7","st_A4","st_C2"};
        for(int i=-6;i<=6;i++)
        {
            float x=i*8;
            site.Box(cracked,x,12,40.4f,1.7f,24,3.6f,0,.12f,.25f);
            site.Box(concrete,x,.8f,39.6f,2.5f,1.6f,4.6f,0,.14f,.3f);
            if(i==6)break;
            float m=x+4;
            site.Box(concrete,m,6.6f,41,6.6f,1.1f,3.4f,0,.08f,.25f);
            site.Box(concrete,m,16.2f,41,6.6f,.9f,3.6f,0,.08f,.25f);
            if((i&1)==0)
            {
                // roller doors under a steel canopy
                for(int k=-2;k<=2;k++)site.Place(k==0&&i==0?"shutterTag":"shutter",new Vector3(m+k*1.24f,.1f,41.8f),Quaternion.Euler(0,180,0),new Vector3(1.15f,2.25f,1.2f));
                site.Box(plate,new Vector3(m,6.05f,38.6f),new Vector3(6.4f,.1f,2.6f),Quaternion.Euler(-9,0,0),.02f);
                foreach(int s in new[]{-1,1})site.Tube(dark,new Vector3(m+s*2.9f,6.2f,37.5f),new Vector3(m+s*2.9f,8.3f,40.6f),.045f,6);
            }
            else for(int k=-1;k<=1;k++)
            {
                site.Place("windowTall",m+k*2.05f,2.6f,41.9f,180,1.05f);
                site.Box(concrete,m+k*2.05f,2.35f,41.6f,2.1f,.35f,.9f,0,.05f);
            }
            // plant pods bolted to the upper storey
            float py=10+((i*7)&3)*.7f,pw=site.R(3.4f,5.2f);
            site.Box((i&3)==1?sheet:concrete,m,py,39.4f,pw,3.6f,3.4f,0,.12f,.3f);
            site.Box(dark,m,py+.2f,37.66f,pw-1.1f,1.9f,.12f);
            for(int k=0;k<6;k++)site.Box(plate,new Vector3(m,py-.55f+k*.3f,37.56f),new Vector3(pw-1.3f,.05f,.26f),Quaternion.Euler(32,0,0),.01f);
            foreach(int s in new[]{-1,1})
            {
                site.Tube(beam,new Vector3(m+s*pw*.42f,py-1.7f,38.2f),new Vector3(m+s*pw*.42f,py-4.1f,40.8f),.14f,8);
                site.Box(dark,m+s*pw*.36f,py+2.5f,40.2f,.5f,1.6f,.9f);
            }
            site.Quad(site.Mark(tag[(i+9)%3],new Color(.8f,.78f,.72f,.8f)),new Vector3(m-2.2f,8.35f,41.95f),Vector3.right*1.5f,Vector3.up*1.5f,Vector2.one);
            for(int k=0;k<3;k++)site.Place("windowWide",m+(k-1)*2.15f,18.4f,41.95f,180,.95f);
            site.Quad(site.Mark("ruststain",new Color(.7f,.6f,.5f,.75f)),new Vector3(m+site.R(-2,2),14,41.95f),Vector3.right*3.4f,Vector3.up*5,Vector2.one);
        }
        for(int i=0;i<4;i++)
        {
            float y=7.6f+i*.38f+(i>1?6.4f:0),r=i==2?.24f:.15f;
            site.Tube(i%2==0?rustplate:plate,new Vector3(-50,y,38.3f+i*.1f),new Vector3(46,y,38.3f+i*.1f),r,10);
            for(int x=-48;x<46;x+=4)site.Tube(dark,new Vector3(x,y,38.3f+i*.1f),new Vector3(x+.16f,y,38.3f+i*.1f),r*1.35f,10);
        }
        // dead overhead crane over the ring
        foreach(int s in new[]{-1,1})
        {
            float x=s*8.6f+1;
            site.Box(yellow,x,4.3f,34.2f,.16f,8.6f,.62f,0,.02f);
            foreach(int k in new[]{-1,1}){site.Box(yellow,x+k*.24f,4.3f,34.2f,.08f,8.6f,.62f,0,.02f);site.Box(concrete,x,.45f,34.2f,1.5f,.9f,1.5f,0,.07f);}
            site.Box(beam,x,8.8f,35.5f,.5f,.6f,9,0,.02f);
        }
        site.Place("crane",new Vector3(1,5.4f,34.6f),Quaternion.identity,new Vector3(1.42f,1.05f,1.3f));
        site.Box(yellow,1,9.25f,34.2f,18.4f,.55f,.5f,0,.02f);
    }
    void ScarWall()
    {
        // The long retaining wall that closes the left of every fight shot.
        float[] dy={0,-.12f,.05f,-.45f,.02f};
        for(int i=0;i<5;i++)
        {
            float z=19.4f+i*4.55f,h=4.1f+dy[i];
            site.Box(i==3?cracked:wall,new Vector3(-9.4f,h/2-.05f,z),new Vector3(1.05f,h,4.5f),Quaternion.Euler(0,site.R(-.8f,.8f),site.R(-.7f,1.2f)),.09f,.23f);
            site.Box(concrete,new Vector3(-9.35f,.28f,z),new Vector3(1.7f,.56f,4.5f),Quaternion.identity,.1f,.3f);
            for(int k=0;k<3;k++)site.Tube(rustplate,new Vector3(-9.4f+site.R(-.3f,.3f),h-.2f,z-1.6f+k*1.5f),new Vector3(-9.4f+site.R(-.4f,.4f),h+site.R(.2f,.6f),z-1.6f+k*1.5f+site.R(-.2f,.2f)),.017f,5);
            site.Quad(site.Mark(i%2==0?"ruststain":"scorch",new Color(.7f,.65f,.6f,.7f)),new Vector3(-8.862f,h*.55f,z+site.R(-1,1)),Vector3.forward*3,Vector3.up*3.2f,Vector2.one);
        }
        site.Quad(site.Mark("st_A4",new Color(.82f,.8f,.74f,.85f)),new Vector3(-8.85f,2.9f,23.4f),Vector3.forward*1.25f,Vector3.up*1.25f,Vector2.one);
        site.Quad(site.Mark("st_name",new Color(.85f,.42f,.12f,.9f)),new Vector3(-8.845f,2.35f,29.6f),Vector3.forward*6.4f,Vector3.up*1.6f,Vector2.one);
        site.Box(dark,-8.75f,3.7f,20.2f,.34f,.42f,.8f);site.Box(glowRed,-8.57f,3.76f,20.2f,.03f,.07f,.62f,0,.005f);
        // toppled slabs, rebar and drums along the foot
        site.Box(wall,new Vector3(-7.5f,.72f,28.4f),new Vector3(.5f,2.7f,1.9f),Quaternion.Euler(8,24,-58),.06f,.3f);
        site.Box(cracked,new Vector3(-7.9f,.4f,24.6f),new Vector3(1.5f,.5f,1.1f),Quaternion.Euler(9,-31,14),.06f,.3f);
        for(int i=0;i<34;i++)
        {
            float s=site.R(.07f,.34f);
            site.Box(i%3==0?wall:concrete,new Vector3(-8.3f+site.R(0,1)*site.R(0,2.2f),s*.3f,site.R(17,40)),new Vector3(s,s*.7f,s*1.2f),Quaternion.Euler(site.R(0,40),site.R(0,360),site.R(0,40)),.02f,.6f);
        }
        site.Place("drumA",-7.9f,0,21.8f,40,1.1f);site.Place("drumB",-7.2f,0,22.5f,10,1.1f);
        site.Place("drumA",new Vector3(-6.6f,.31f,30.6f),Quaternion.Euler(90,0,64),Vector3.one*1.1f);
        TyreStack(-7.6f,31.8f,4);TyreStack(-6.7f,32.4f,2);
    }
    void TyreStack(float x,float z,int n)
    {
        for(int i=0;i<n;i++)
            site.Place("tyre",new Vector3(x+site.R(-.07f,.07f),.13f+i*.235f,z+site.R(-.07f,.07f)),TyreFlat*Quaternion.Euler(0,0,site.R(0,360)),Vector3.one*1.45f);
    }
    // The scanned tyre stands upright; this lays it flat.
    static readonly Quaternion TyreFlat=Quaternion.Euler(90,0,0);
    void ArenaDressing()
    {
        var hz=site.Mark("hazard",new Color(1,.95f,.9f,.85f));
        foreach(int s in new[]{-1,1})
        {
            site.Floor(hz,s*6.2f-.2f,24,12,.5f,90,8,1);
            site.Floor(hz,-.2f,24+s*6.2f,12,.5f,0,8,1);
        }
        site.Floor(site.Mark("st_bay",new Color(1,1,1,.85f)),-.2f,19,6.4f,1.6f,0);
        site.Floor(site.Mark("scorch",Color.white,.1f),.4f,24.2f,6,6,40);
        site.Floor(site.Mark("scorch",Color.white,.1f),-3.4f,27.5f,3.6f,3.6f,140);
        site.Floor(site.Mark("oil",Color.white,.88f),2.7f,21.6f,3,2.6f,20);
        site.Floor(site.Mark("oil",Color.white,.88f),-3.9f,22.9f,2,1.6f,120);
        var skid=site.Mark("skid",new Color(1,1,1,.8f));
        site.Floor(skid,-1.5f,16.6f,1.7f,9,4,1,1,.008f);site.Floor(skid,1.6f,28.4f,1.7f,7,-14,1,1,.008f);site.Floor(skid,3.1f,18.4f,1.7f,8,38,1,1,.008f);
        for(int i=0;i<5;i++)site.Place("barrier",9.3f+site.R(-.15f,.15f),0,20.6f+i*2.35f,90+site.R(-5,5),1.35f);
        site.Place("barrier",new Vector3(-5.2f,0,31.4f),Quaternion.Euler(0,-14,0),Vector3.one*1.35f);
        site.Place("barrier",new Vector3(-3,.26f,32),Quaternion.Euler(78,12,0),Vector3.one*1.35f);
        site.Place("barrier",3.3f,0,31.8f,9,1.35f);
        foreach(var p in new[]{new Vector3(-4.7f,0,33),new Vector3(6.4f,0,32.6f)})
        {
            float yaw=Mathf.Atan2(-p.x,24-p.z)*Mathf.Rad2Deg;
            site.Place("flood",p,Quaternion.Euler(0,yaw,0),Vector3.one*1.75f);
            Lamp(lampSpots.Count,p+new Vector3(0,3.1f,-.7f),11,new Color(1,.70f,.40f)*2.6f);
            lampSpots.Add(p+Vector3.up*2.95f+(new Vector3(0,3,24)-p).normalized*.35f);
        }
        site.Place("generator",-6.1f,0,34.2f,35,1.7f);
        site.Place("compressor",9.4f,0,30.6f,20,1.5f);
        CarPile(12.5f,33.4f,3,78);CarPile(-13.6f,34.2f,3,96);CarPile(15.6f,28.6f,2,8);
    }
    readonly Vector4[] lampAt=new Vector4[5], lampTone=new Vector4[5];
    // Slots 0-3 are fixtures; 4 is whatever just blew up.
    void Lamp(int slot,Vector3 at,float range,Color tone)
    {
        lampAt[slot]=new Vector4(at.x,at.y,at.z,1/(range*range));lampTone[slot]=tone;
        Shader.SetGlobalVectorArray("_LampAt",lampAt);Shader.SetGlobalVectorArray("_LampTone",lampTone);
    }
    readonly List<Vector3> lampSpots=new List<Vector3>();
    Material[] hulks;
    Material Hulk()
    {
        if(hulks==null)hulks=new[]{site.PropMat("covered_car"),
            site.Scan("hulk rust","covered_car",new Color(.95f,.56f,.36f),.3f,.6f),site.Scan("hulk blue","covered_car",new Color(.40f,.60f,.70f),.3f,.6f),
            site.Scan("hulk ash","covered_car",new Color(.50f,.48f,.46f),.5f,.6f)};
        return hulks[site.dice.Next(hulks.Length)];
    }
    void CarPile(float x,float z,int high,float yaw)
    {
        float y=0;
        for(int i=0;i<high;i++)
        {
            float squash=site.R(.62f,.82f);
            site.Place("car",new Vector3(x+site.R(-.25f,.25f),y,z+site.R(-.25f,.25f)),Quaternion.Euler(site.R(-4,4),yaw+site.R(-9,9),site.R(-4,4)),new Vector3(1.12f,squash,1.08f),Hulk());
            y+=1.36f*squash;
        }
    }
    void Heap(float x,float z,float rx,float rz,float high,int count)
    {
        for(int i=0;i<count;i++)
        {
            float a=site.R(0,6.283f),r=Mathf.Sqrt(site.R(0,1));
            float top=high*Mathf.Pow(1-r,.8f);
            var p=new Vector3(x+Mathf.Cos(a)*r*rx,Mathf.Max(.12f,top*site.R(.55f,1.02f)),z+Mathf.Sin(a)*r*rz);
            var q=Quaternion.Euler(site.R(-60,60),site.R(0,360),site.R(-60,60));
            int kind=site.dice.Next(13);
            if(kind<4)site.Box(new[]{rustplate,sheet,plate,cans[site.dice.Next(4)]}[kind],p,new Vector3(site.R(.7f,2.3f),site.R(.04f,.1f),site.R(.6f,1.7f)),q,.02f);
            else if(kind<7)site.Tube(kind==4?dark:rustplate,p-q*Vector3.forward*site.R(.5f,1.6f),p+q*Vector3.forward*site.R(.5f,1.6f),site.R(.04f,.13f),8);
            else if(kind<9)site.Box(kind==7?beam:dark,p,new Vector3(site.R(.15f,.5f),site.R(.15f,.5f),site.R(.9f,2.8f)),q,.03f);
            else if(kind<11)site.Place("tyre",p,q,Vector3.one*site.R(1.1f,1.7f));
            else if(kind==11)site.Place("rim",p,q,Vector3.one*1.6f);
            else site.Place(site.R(0,1)<.5f?"drumA":"drumB",p,q,Vector3.one*1.15f);
        }
        // a dark core hides the gaps
        site.Tube(rustplate,new Vector3(x,-.3f,z),new Vector3(x,high*.72f,z),Mathf.Min(rx,rz)*.78f,9,.4f,.15f);
    }
    void Perimeter()
    {
        for(int i=0;i<9;i++)
        {
            float z=-28+i*6.6f;
            foreach(int s in new[]{-1,1})
            {
                site.Container(cans[site.dice.Next(4)],frame,s*34.2f,0,z,site.R(-1.6f,1.6f)+(s>0?180:0),6.1f,site.R(0,1)<.5f);
                if(site.R(0,1)<.78f)site.Container(cans[site.dice.Next(4)],frame,s*34.2f+site.R(-.2f,.2f),2.62f,z+site.R(-.4f,.4f),site.R(-3,3)+(s>0?180:0),6.1f,true);
                if(site.R(0,1)<.36f)site.Container(cans[site.dice.Next(4)],frame,s*34.2f,5.24f,z,site.R(-7,7),6.1f,true);
                site.Box(cracked,s*39.5f,4.5f,z,1.4f,9,6.7f,0,.12f,.2f);
            }
        }
        site.Container(cans[3],frame,14.6f,0,24.4f,94,6.1f,true);
        site.Container(cans[1],frame,14.9f,2.62f,24.2f,88,6.1f,true);
        site.Container(cans[2],frame,-15.4f,0,25.8f,4,6.1f,true);
        site.Container(cans[0],frame,-15.2f,2.62f,25.4f,-3,6.1f,true);
        site.Container(cans[1],frame,-17.8f,0,-31,90,6.1f,true);site.Container(cans[3],frame,17.8f,0,-31,90,6.1f,true);
        Heap(-23,33,7,4.6f,6.2f,150);Heap(24,33.4f,8,4.6f,7,160);
        Heap(29,-30,5,4.5f,5,95);Heap(-29,-30,5,4.5f,4.6f,95);Heap(29.5f,3,2.6f,6,3.4f,80);Heap(-29.4f,8,2.6f,7,3.6f,80);
        CarPile(29.2f,14,3,4);CarPile(-29,-4,3,-6);CarPile(-29,20,2,3);CarPile(29,-12,3,-3);
    }
    void AssemblyShed()
    {
        // Behind the build stand: an open-fronted shed catching the full sun.
        for(int i=-5;i<=5;i++)
        {
            float x=i*2.5f;
            site.Quad(sheet,new Vector3(x,3.5f,-31.2f),Vector3.left*2.5f,Vector3.up*7,new Vector2(1.05f,2.9f));
            if(i<5){site.Box(beam,x+1.25f,3.6f,-31,.2f,7.2f,.3f,0,.02f);site.Tube(dark,new Vector3(x,7.1f,-31),new Vector3(x+1.25f,6.1f,-31),.05f,6);}
        }
        site.Box(beam,0,7.1f,-30.8f,27.8f,.34f,.4f,0,.03f);site.Box(beam,0,3.35f,-31,27.8f,.22f,.24f,0,.03f);
        site.Box(concrete,0,.35f,-30.9f,27.6f,.7f,.7f,0,.06f,.3f);
        site.Box(plate,new Vector3(0,7.7f,-29.6f),new Vector3(28,.09f,3.4f),Quaternion.Euler(8,0,0),.02f);
        for(int k=-1;k<=1;k++)
        {
            site.Place(k==0?"shutterTag":"shutter",new Vector3(-4.4f+k*1.1f,.02f,-30.86f),Quaternion.identity,new Vector3(1.03f,1.28f,1));
            site.Box(dark,k*5+1.4f,5.2f,-30.7f,1.9f,.16f,.26f);site.Box(glowWarm,k*5+1.4f,5.1f,-30.66f,1.7f,.05f,.14f,0,.01f);
        }
        site.Quad(site.Mark("st_name",new Color(.9f,.87f,.8f,.85f)),new Vector3(3.5f,4.35f,-31.14f),Vector3.left*7,Vector3.up*1.7f,Vector2.one);
        for(int i=0;i<3;i++)site.Tube(i==1?rustplate:plate,new Vector3(-13,5.9f+i*.32f,-30.5f),new Vector3(13,5.9f+i*.32f,-30.5f),.1f,8);
        site.Tube(dark,new Vector3(0,0,-24),new Vector3(0,.16f,-24),2.75f,40);
        site.Tube(plate,new Vector3(0,.15f,-24),new Vector3(0,.225f,-24),2.5f,40);
        for(int i=0;i<24;i++)
        {
            float a=i*Mathf.PI/12;
            site.Tube(dark,new Vector3(2.32f*Mathf.Sin(a),.2f,-24+2.32f*Mathf.Cos(a)),new Vector3(2.32f*Mathf.Sin(a),.25f,-24+2.32f*Mathf.Cos(a)),.05f,6);
            if(i%2==0)site.Box(yellow,new Vector3(2.64f*Mathf.Sin(a),.165f,-24+2.64f*Mathf.Cos(a)),new Vector3(.36f,.02f,.12f),Quaternion.Euler(0,i*15,0),.004f);
        }
        site.Place("compressor",-4.6f,0,-26.8f,64,1.5f);site.Place("generator",4.7f,0,-27.6f,-24,1.7f);
        site.Place("flood",new Vector3(-6.4f,0,-24.4f),Quaternion.Euler(0,80,0),Vector3.one*1.7f);lampSpots.Add(new Vector3(-6,2.85f,-24.4f));
        float[] dx={-2.4f,-1.7f,-2.1f,2.2f,2.9f,6.1f,6.8f};
        for(int i=0;i<dx.Length;i++)site.Place(i%2==0?"drumA":"drumB",dx[i],0,-29.2f+(i%3)*.55f,i*61,1.12f);
        TyreStack(-7.2f,-28.6f,5);TyreStack(-8.2f,-28,3);TyreStack(7.6f,-26.6f,4);
        site.Box(dark,1.2f,.5f,-29.5f,1.7f,.95f,.8f,3,.03f);site.Box(cans[3],1.2f,1.02f,-29.5f,1.76f,.09f,.86f,3,.02f);
        for(int i=0;i<4;i++)site.Tube(rustplate,new Vector3(4+i*.2f,.05f,-30.3f),new Vector3(4.5f+i*.26f,3.1f,-30.75f),.05f,7);
        Lamp(2,new Vector3(1.4f,4.4f,-27.8f),12,new Color(1,.66f,.38f)*2.2f);Lamp(3,new Vector3(-5.6f,2.9f,-23.6f),8,new Color(1,.70f,.42f)*1.6f);
        site.Floor(site.Mark("oil",Color.white,.88f),-2.9f,-21.4f,2.6f,2.2f,50);site.Floor(site.Mark("skid",new Color(1,1,1,.7f)),.2f,-17.4f,1.8f,8,3);
        site.Floor(site.Mark("st_bay",new Color(1,1,1,.7f)),0,-20,5,1.25f,180);
    }
    void Horizon()
    {
        // Shapes that only exist to be swallowed by the haze.
        for(int i=0;i<26;i++)
        {
            float a=(i*13.85f+site.R(-3,3))*Mathf.Deg2Rad,d=site.R(78,150),h=site.R(9,30);
            var p=new Vector3(Mathf.Sin(a)*d,h/2,Mathf.Cos(a)*d);
            if(Mathf.Abs(a-Mathf.PI/2)<.5f)continue; // leave the sun a gap
            site.Box(i%4==0?sheet:concrete,p,new Vector3(site.R(8,24),h,site.R(8,18)),Quaternion.Euler(0,site.R(0,90),0),.2f,.12f);
            if(i%5==0)site.Tube(cracked,new Vector3(p.x+9,0,p.z),new Vector3(p.x+9,h+site.R(12,26),p.z),2.2f,14,.12f,.72f);
        }
        foreach(float x in new[]{-64f,66f})
        {
            for(int s=0;s<2;s++)foreach(int k in new[]{-1,1})site.Box(beam,x+k*3,15,-18+s*46,1.1f,30,1.1f);
            site.Box(yellow,x,30.4f,5,2.6f,2.6f,72);site.Box(dark,x,27.4f,16,3,3,4);
            for(int i=-7;i<=7;i++)site.Tube(dark,new Vector3(x,31.4f,i*4.8f),new Vector3(x,34.6f,i*4.8f+2.4f),.16f,5);
        }
    }
    void Greenery()
    {
        var m=new Material(Site.Find("Grass")){name="grass"};
        void Along(Vector3 a,Vector3 b,int n,float wide,float tall)
        {
            for(int i=0;i<n;i++)
            {
                float t=site.R(0,1);if(Mathf.PerlinNoise(t*9+a.x,a.z)<.36f)continue;
                site.Blades(m,Vector3.Lerp(a,b,t)+new Vector3(site.R(-wide,wide),0,site.R(-wide,wide)),site.dice.Next(9,22),site.R(.08f,.26f),tall*site.R(.5f,1.25f));
            }
        }
        Along(new Vector3(-8.15f,0,16.6f),new Vector3(-8.15f,0,40),230,.42f,.85f);
        Along(new Vector3(10,0,19),new Vector3(10,0,31),70,.35f,.6f);
        Along(new Vector3(-20,0,37),new Vector3(26,0,37),150,.7f,.95f);
        Along(new Vector3(32.4f,0,-28),new Vector3(32.4f,0,28),130,.35f,.8f);Along(new Vector3(-32.4f,0,-28),new Vector3(-32.4f,0,28),130,.35f,.8f);
        Along(new Vector3(-13,0,-30.2f),new Vector3(13,0,-30.2f),80,.25f,.6f);
        for(int i=0;i<36;i++){var p=new Vector3(site.R(-28,28),0,site.R(-20,17));Along(p,p+new Vector3(site.R(-1.6f,1.6f),0,site.R(-1.6f,1.6f)),7,.3f,.5f);}
    }
    void Wrecks()
    {
        for(int i=0;i<30;i++)
        {
            if((data.cleared&(1<<i))!=0)continue;
            var p=new GameObject("Salvage "+i).transform;
            junk[i]=p;shade.Still(p);
            p.position=new Vector3((i%6-2.5f)*10+Mathf.Sin(i*7)*1.7f,0,(i/6-2)*10+Mathf.Cos(i*4)*1.6f);
            if(i==27)p.position=new Vector3(12.4f,0,16.6f); // keep the ring's camera side clear
            p.localEulerAngles=new Vector3(0,i*47,0);
            if(i%3==0)
            {
                // seized plant
                site.Loose(i%2==0?"compressor":"generator",p,Vector3.zero,Quaternion.identity,i%2==0?1.75f:3f);
                site.Loose("drumB",p,new Vector3(1.6f,0,.6f),Quaternion.Euler(0,40,0),1.15f);
                site.Loose("valve",p,new Vector3(-1.35f,0,.9f),Quaternion.Euler(0,70,0),2.2f);
            }
            else if(i%3==1)
            {
                site.Loose("car",p,Vector3.zero,Quaternion.Euler(0,0,site.R(-3,3)),1.12f,Hulk());
                site.Loose("rim",p,new Vector3(1.6f,.1f,1.3f),Quaternion.Euler(78,0,20),1.5f);
            }
            else
            {
                for(int n=0;n<5;n++)site.Loose("tyre",p,new Vector3(site.R(-.08f,.08f),.16f+n*.29f,site.R(-.08f,.08f)),TyreFlat*Quaternion.Euler(0,0,n*70),1.85f);
                for(int n=0;n<3;n++)site.Loose("tyre",p,new Vector3(1.18f,.16f+n*.27f,.5f),TyreFlat*Quaternion.Euler(0,0,n*50),1.7f);
                site.Loose("tyre",p,new Vector3(-1,.53f,.5f),Quaternion.Euler(-16,66,0),1.8f);
                site.Loose("rim",p,new Vector3(-.95f,.17f,-.7f),Quaternion.Euler(90,0,0),1.7f);
            }
        }
    }
}
