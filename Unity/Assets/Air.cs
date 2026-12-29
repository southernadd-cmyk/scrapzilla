using UnityEngine;

// Sparks, dust, steam and the drifting grit that makes the light visible.
public partial class Yard
{
    ParticleSystem sparks, embers, dust, smoke, motes;
    ParticleSystem Emitter(string name,string sprite,float add,float gain,float soft,int max,float gravity,float drag,ParticleSystemRenderMode mode)
    {
        var g=new GameObject(name);
        var p=g.AddComponent<ParticleSystem>();
        p.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
        var main=p.main;main.loop=true;main.playOnAwake=false;main.maxParticles=max;main.simulationSpace=ParticleSystemSimulationSpace.World;main.gravityModifier=gravity;
        var e=p.emission;e.enabled=false;var s=p.shape;s.enabled=false;
        var lim=p.limitVelocityOverLifetime;lim.enabled=drag>0;lim.drag=drag;lim.dampen=0;lim.limit=1000;
        var r=g.GetComponent<ParticleSystemRenderer>();
        var m=new Material(Site.Find("Fx"));
        m.mainTexture=Resources.Load<Texture2D>("Fx/"+sprite);m.SetFloat("_Add",add);m.SetFloat("_Gain",gain);m.SetFloat("_Soft",soft);
        r.sharedMaterial=m;r.renderMode=mode;r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        if(mode==ParticleSystemRenderMode.Stretch){r.velocityScale=.035f;r.lengthScale=1.6f;}
        var c=p.colorOverLifetime;c.enabled=true;
        var k=new Gradient();
        k.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(add>0?new Color(1,.45f,.16f):Color.white,1)},
            add>0?new[]{new GradientAlphaKey(1,0),new GradientAlphaKey(.9f,.6f),new GradientAlphaKey(0,1)}:new[]{new GradientAlphaKey(0,0),new GradientAlphaKey(1,.12f),new GradientAlphaKey(.55f,.5f),new GradientAlphaKey(0,1)});
        c.color=k;
        if(sprite=="smoke")
        {
            var t=p.textureSheetAnimation;t.enabled=true;t.numTilesX=t.numTilesY=2;t.animation=ParticleSystemAnimationType.WholeSheet;
            t.frameOverTime=new ParticleSystem.MinMaxCurve(0);t.startFrame=new ParticleSystem.MinMaxCurve(0,.99f);
            var z=p.sizeOverLifetime;z.enabled=true;z.size=new ParticleSystem.MinMaxCurve(1,AnimationCurve.EaseInOut(0,.45f,1,1.6f));
            var ro=p.rotationOverLifetime;ro.enabled=true;ro.z=new ParticleSystem.MinMaxCurve(-.3f,.3f);
        }
        p.Play();
        return p;
    }
    void StartAir()
    {
        sparks=Emitter("Sparks","glow",1,16,.1f,600,1.5f,.4f,ParticleSystemRenderMode.Stretch);
        embers=Emitter("Embers","glow",1,9,.1f,300,.35f,1.2f,ParticleSystemRenderMode.Billboard);
        dust=Emitter("Dust","smoke",0,1,1.4f,120,-.01f,2.2f,ParticleSystemRenderMode.Billboard);
        smoke=Emitter("Steam","smoke",0,1,1.6f,90,-.035f,.5f,ParticleSystemRenderMode.Billboard);
        motes=Emitter("Motes","glow",1,2.2f,.4f,160,.002f,0,ParticleSystemRenderMode.Billboard);
        // steady halos on the working lamps
        foreach(var at in lampSpots)
        {
            var p=Emitter("Halo","glow",1,2.6f,.6f,2,0,0,ParticleSystemRenderMode.Billboard);
            var main=p.main;main.loop=true;var c=p.colorOverLifetime;c.enabled=false;
            Puff(p,at,Vector3.zero,1.5f,1e6f,new Color(1,.66f,.36f),.5f);
            Puff(p,at,Vector3.zero,.34f,1e6f,new Color(1,.86f,.66f),1);
        }
    }
    static readonly Color DustTone=new Color(.44f,.35f,.26f), SteamTone=new Color(.46f,.45f,.43f), SootTone=new Color(.05f,.045f,.04f);
    void Puff(ParticleSystem p,Vector3 at,Vector3 v,float size,float life,Color c,float alpha)
    {
        c.a=alpha;
        p.Emit(new ParticleSystem.EmitParams{position=at,velocity=v,startSize=size,startLifetime=life,startColor=c,rotation=Random.Range(0,360f)},1);
    }
    void Burst(Vector3 at,Vector3 dir,int count,float power=1)
    {
        for(int i=0;i<count;i++)
        {
            var v=(dir*Random.Range(.2f,1.3f)+Random.insideUnitSphere*1.05f+Vector3.up*.35f)*Random.Range(2.5f,9.5f)*power;
            Puff(sparks,at,v,Random.Range(.02f,.055f),Random.Range(.25f,.95f),new Color(1,.72f,.36f),1);
        }
        for(int i=0;i<count/4;i++)Puff(embers,at,(dir+Random.insideUnitSphere*1.5f+Vector3.up)*Random.Range(.8f,3f),Random.Range(.02f,.05f),Random.Range(.7f,1.8f),new Color(1,.5f,.2f),1);
        Puff(embers,at,Vector3.zero,1.9f*power,.11f,new Color(1,.62f,.3f),.55f);
        for(int i=0;i<5;i++)Puff(dust,at+Random.insideUnitSphere*.3f,dir*Random.Range(.4f,1.6f)+Random.insideUnitSphere*.8f,Random.Range(.7f,1.5f),Random.Range(.6f,1.3f),Color.Lerp(DustTone,SootTone,.55f),.5f);
    }
    void Kickup(Vector3 at,int count,float size)
    {
        for(int i=0;i<count;i++)
        {
            var d=Quaternion.Euler(0,Random.Range(0,360f),0)*Vector3.forward;
            Puff(dust,at+d*.4f+Vector3.up*.15f,d*Random.Range(.6f,2.4f)+Vector3.up*Random.Range(.1f,.7f),size*Random.Range(.6f,1.3f),Random.Range(.9f,2f),DustTone,.42f);
        }
    }
    static readonly Vector3[] Vents={new Vector3(-20,8.5f,38),new Vector3(5,13.6f,37.5f),new Vector3(12,7.8f,37.8f),new Vector3(-7,5.7f,-30.2f),new Vector3(9,5.9f,-30.2f)};
    float airClock,moteClock,treadClock;
    void Breathe()
    {
        if(lens.tier==0)return;
        if(Time.time>airClock)
        {
            airClock=Time.time+.16f;
            var v=Vents[Random.Range(0,Vents.Length)];
            Puff(smoke,v+Random.insideUnitSphere*.2f,new Vector3(-.5f,1.2f,-.35f),Random.Range(1.2f,2.4f),Random.Range(2.5f,4.5f),SteamTone,.22f);
            // low dust crawling across the slab, lit from the right
            if(Random.value<.3f)
            {
                var p=eye.position+Quaternion.Euler(0,eye.eulerAngles.y,0)*new Vector3(Random.Range(-9f,11f),0,Random.Range(9f,22f));p.y=.7f;
                Puff(smoke,p,new Vector3(-.7f,.03f,.1f),Random.Range(3f,5.5f),6,new Color(.62f,.45f,.29f),.085f);
            }
        }
        if(Time.time>moteClock)
        {
            moteClock=Time.time+.07f;
            Puff(motes,eye.position+eye.forward*Random.Range(1.5f,9f)+eye.right*Random.Range(-4f,4f)+eye.up*Random.Range(-2f,2f),new Vector3(-.25f,.03f,.05f)+Random.insideUnitSphere*.12f,Random.Range(.008f,.024f),4,new Color(1,.76f,.48f),.5f);
        }
        // exhaust
        if(Time.time>treadClock)
        {
            treadClock=Time.time+.13f;
            foreach(var bot in new[]{hero,foe})if(bot&&(bot.position-eye.position).sqrMagnitude<500)
                Puff(smoke,bot.TransformPoint(new Vector3(.45f,2.15f,-.5f)),new Vector3(-.4f,1.1f,-.1f)+Random.insideUnitSphere*.15f,Random.Range(.25f,.5f),1.2f,SootTone*2.4f,.3f);
        }
    }
}
