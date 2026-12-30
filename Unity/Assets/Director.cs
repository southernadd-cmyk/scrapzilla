using UnityEngine;
using System.Collections;
using System.Collections.Generic;

// Camera work, blow-by-blow staging and impact feedback.
public partial class Yard
{
    enum Shot { Bay, Drive, Ring, Clash }
    Shot shot=(Shot)(-1);
    Vector3 lookAt;
    float heading, trauma;
    MaterialPropertyBlock heat;
    class Popup { public Vector3 at; public string text; public Color color; public float born; public int size=58; }
    readonly List<Popup> popups=new List<Popup>();

    void Follow()
    {
        Shot want=stage==Stage.Drive?Shot.Drive:stage==Stage.Fight?(resolving&&!own.reducedMotion?Shot.Clash:Shot.Ring):Shot.Bay;
        var cam=eye.GetComponent<Camera>();
        Vector3 pos,aim;float fov=38,pace=5,ap=.0052f;
        // narrower screens open the lens so the whole lane still fits
        float wide=Mathf.Clamp(2*Mathf.Atan(Mathf.Tan(19*Mathf.Deg2Rad)*1.778f/Mathf.Max(.5f,cam.aspect))*Mathf.Rad2Deg,38,64);
        if(want==Shot.Bay)
        {
            hero.rotation=Quaternion.identity;hero.position=home+Vector3.up*.225f;
            aim=hero.position+Vector3.up*1.22f;
            pos=aim+Quaternion.Euler(0,turn+27,0)*new Vector3(0,.42f,6.1f);
            var side=Vector3.Cross(Vector3.up,(aim-pos).normalized);
            pos+=side*1.12f;aim+=side*1.12f;
            pace=4;ap=.011f;
            lens.focus=Vector3.Distance(pos,hero.position+Vector3.up*1.2f)-.5f;
        }
        else if(want==Shot.Ring)
        {
            pos=new Vector3(Lane.x,4.5f,7.1f);aim=new Vector3(Lane.x,1.75f,Lane.z);fov=wide-1;
            lens.focus=17.6f;ap=.0035f;pace=3.6f;
        }
        else if(want==Shot.Clash)
        {
            float x=Mathf.Clamp(Spot(action).x,Lane.x-4.2f,Lane.x+4.2f);
            pos=new Vector3(x+1.1f,2.5f,13.2f);aim=new Vector3(x,1.5f,Lane.z);fov=wide;
            lens.focus=11.4f;ap=.0055f;pace=3.2f;
        }
        else
        {
            heading=Mathf.LerpAngle(heading,hero.eulerAngles.y,1-Mathf.Exp(-Time.deltaTime*1.7f));
            var q=Quaternion.Euler(0,heading,0);
            pos=hero.position+q*new Vector3(.9f,2.75f,-6.3f);aim=hero.position+q*new Vector3(.25f,1.25f,4);
            pos.x=Mathf.Clamp(pos.x,-32.4f,32.4f);pos.z=Mathf.Clamp(pos.z,-30.2f,36);
            fov=46;lens.focus=7;pace=6;
        }
        lens.aperture=ap;
        bool cut=shot<0||(want==Shot.Bay)!=(shot==Shot.Bay)||(want>=Shot.Ring)!=(shot>=Shot.Ring);
        if(cut)lens.fade=0;
        float k=cut?1:1-Mathf.Exp(-Time.deltaTime*pace);
        if(cut){lookAt=aim;eye.position=pos;cam.fieldOfView=fov;steady=pos;}
        shot=want;
        shade.focus=want==Shot.Ring?Lane:want==Shot.Clash?new Vector3(aim.x,0,Lane.z):hero.position;
        steady=Vector3.Lerp(steady,pos,k);lookAt=Vector3.Lerp(lookAt,aim,k);
        cam.fieldOfView=Mathf.Lerp(cam.fieldOfView,fov,k);
        trauma=Mathf.MoveTowards(trauma,0,Time.deltaTime*1.9f);
        // Reduced motion: the camera holds still and never shakes.
        if(own.reducedMotion){eye.position=steady;eye.LookAt(lookAt);return;}
        float t=Time.time,shake=trauma*trauma;
        float N(float s,float f)=>Mathf.PerlinNoise(s,t*f)-.5f;
        // operator's hands: slow drift, plus the jolt of a hit
        var drift=new Vector3(N(1,.35f),N(5,.3f),0)*.10f+new Vector3(N(9,19),N(13,21),N(17,17))*shake*.55f;
        eye.position=steady+eye.rotation*drift;
        eye.LookAt(lookAt+new Vector3(N(21,.4f),N(25,.4f),N(29,.4f))*.07f);
        eye.rotation*=Quaternion.Euler(0,0,N(33,.3f)*.7f+N(37,18)*shake*5);
    }
    Vector3 steady;

    void Heat(Transform bot,float amount)
    {
        if(heat==null)heat=new MaterialPropertyBlock();
        heat.SetColor("_Hot",new Color(1,.34f,.10f)*amount);
        foreach(var r in bot.GetComponentsInChildren<MeshRenderer>())r.SetPropertyBlock(heat);
    }
    void Strike(Transform victim,Vector3 at,Vector3 dir,int amount,bool heavy)
    {
        trauma=Mathf.Min(1,trauma+(heavy?.95f:.7f));
        lens.flash=new Color(1,.6f,.3f)*(heavy?.10f:.06f);
        Burst(at,dir,heavy?130:80,heavy?1.2f:1);
        Kickup(victim.position,heavy?12:7,1.4f);
        popups.Add(new Popup{at=at+Vector3.up*.55f,text="-"+amount,color=victim==hero?Alarm:Color.white,born=Time.time});
        StartCoroutine(Shed(at,dir,heavy?9:5));
        StartCoroutine(Glare(at));
    }
    IEnumerator Glare(Vector3 at)
    {
        // one soft bloom of light, well under strobe rates
        for(float t=0;t<.45f;t+=Time.deltaTime){Lamp(4,at+Vector3.right*.6f,7,new Color(1,.56f,.24f)*(6*Mathf.Exp(-9*t)));yield return null;}
        Lamp(4,at,1,Color.clear);
    }
    // Plates and bolts knocked loose, left to clatter on the slab.
    IEnumerator Shed(Vector3 at,Vector3 dir,int count)
    {
        var bits=new List<GameObject>();
        for(int i=0;i<count;i++)
        {
            bool bolt=i%2==0;float s=Random.Range(.12f,.36f);
            var p=bolt?Piece(null,Pipe,at.x,at.y,at.z,.06f,.16f,.06f,true):Piece(null,i%3==0?Yellow:Rust,at.x,at.y,at.z,s,.025f,s*.7f);
            p.rotation=Random.rotation;
            p.gameObject.AddComponent<BoxCollider>();
            var rb=p.gameObject.AddComponent<Rigidbody>();rb.mass=.4f;
            rb.linearVelocity=dir*Random.Range(1f,4f)+Random.insideUnitSphere*2.4f+Vector3.up*Random.Range(2f,4.6f);
            rb.angularVelocity=Random.insideUnitSphere*18;
            bits.Add(p.gameObject);shade.Track(p);
        }
        yield return new WaitForSeconds(5);
        foreach(var b in bits)if(b)Destroy(b);
    }
    static float Ease(float x){x=Mathf.Clamp01(x);return x*x*(3-2*x);}
    static float Span(float t,float a,float b)=>Mathf.Clamp01((t-a)/(b-a));
    // Wind up, snap forward, hold on contact, settle back.
    static float Thrust(float t)=>t<.30f?-.16f*Ease(t/.30f):t<.42f?Mathf.Lerp(-.16f,1,Mathf.Pow(Span(t,.30f,.42f),2.2f)):t<.54f?1:1-Ease(Span(t,.54f,1));
}
