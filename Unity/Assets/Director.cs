using UnityEngine;
using System.Collections;
using System.Collections.Generic;

// Camera work, blow-by-blow staging and impact feedback.
public partial class Yard
{
    enum Shot { Bay, Rival, Drive, Wreck, Ring, Clash }
    Shot shot=(Shot)(-1);
    Vector3 lookAt;
    float heading, trauma, lean;
    bool closeUp;
    MaterialPropertyBlock heat;
    class Popup { public Vector3 at; public string text; public Color color; public float born; }
    readonly List<Popup> popups=new List<Popup>();

    void Follow()
    {
        Shot want=briefing?Shot.Rival:bay?Shot.Bay:fight||choosing?(closeUp?Shot.Clash:Shot.Ring):ready?Shot.Wreck:Shot.Drive;
        Vector3 pos,aim;float fov=38,pace=5,push=0,ap=.0052f;
        if(want==Shot.Bay||want==Shot.Rival)
        {
            Transform actor=briefing?foe:hero;
            if(!briefing){hero.rotation=Quaternion.identity;hero.position=home+Vector3.up*.225f;}
            else {foe.position=FoeMark;foe.rotation=Quaternion.Euler(0,180,0);}
            aim=actor.position+Vector3.up*1.22f;
            pos=aim+Quaternion.Euler(0,briefing?200:turn+27,0)*new Vector3(0,.42f,6.1f);
            var side=Vector3.Cross(Vector3.up,(aim-pos).normalized);
            pos+=side*1.12f;aim+=side*1.12f;
            pace=4;ap=.011f;push=-side.magnitude*0;
            lens.focus=Vector3.Distance(pos,actor.position+Vector3.up*1.2f)-.5f;
        }
        else if(want==Shot.Ring)
        {
            pos=new Vector3(.75f,2.25f,12.9f);aim=new Vector3(-.15f,1.18f,25);
            lens.focus=11.2f;pace=4.5f;
        }
        else if(want==Shot.Clash)
        {
            var mid=(hero.position+foe.position)/2;
            pos=mid+new Vector3(6.7f,.95f,-.5f+lean*.8f);aim=mid+Vector3.up*.92f;fov=39;pace=7;
            lens.focus=7;ap=.0075f;
        }
        else if(want==Shot.Wreck&&target>=0&&junk[target])
        {
            var mid=(hero.position+junk[target].position)/2;
            pos=mid+hero.right*6f+Vector3.up*1.7f-hero.forward*3.1f;aim=mid+Vector3.up*.75f;lens.focus=6.4f;pace=3.2f;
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
        bool cut=shot<0||(want<Shot.Drive)!=(shot<Shot.Drive)||want==Shot.Rival!=(shot==Shot.Rival)||(want==Shot.Ring&&shot!=Shot.Clash&&shot!=Shot.Ring);
        if(cut)lens.fade=0;
        float k=cut?1:1-Mathf.Exp(-Time.deltaTime*pace);
        var cam=eye.GetComponent<Camera>();
        if(cut){lookAt=aim;eye.position=pos;cam.fieldOfView=fov;steady=pos;}
        shot=want;
        shade.focus=want==Shot.Ring||want==Shot.Clash?(hero.position+foe.position)/2:want==Shot.Rival?foe.position:hero.position;
        steady=Vector3.Lerp(steady,pos,k);lookAt=Vector3.Lerp(lookAt,aim,k);
        cam.fieldOfView=Mathf.Lerp(cam.fieldOfView,fov,k);
        trauma=Mathf.MoveTowards(trauma,0,Time.deltaTime*1.9f);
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
        popups.Add(new Popup{at=at+Vector3.up*.55f,text="-"+amount,color=victim==hero?Alarm:Amber,born=Time.time});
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

    IEnumerator Exchange(Move move)
    {
        resolving=true;
        bool evade=move.name.StartsWith("Dodge"), toss=move.name=="Throw oil drum", heavy=move.damage>=37;
        bool lethal=move.damage>=enemyHp;
        int hurt=move.safe||lethal?0:Incoming;
        note=move.name;
        var a=hero.position;var b=foe.position;
        var dir=(b-a).normalized;var side=Vector3.Cross(Vector3.up,dir);
        float reach=Vector3.Distance(a,b)-2.25f;
        Transform drum=null;
        if(toss)
        {
            drum=new GameObject("Thrown drum").transform;
            site.Loose("drumA",drum,Vector3.down*.55f,Quaternion.identity,1.25f);shade.Track(drum);
        }
        var hand=modules!=null&&(toss||move.gain<0)?hero.GetChild(3):hero.Find("Tool");
        var claw=foe.Find("Tool");
        closeUp=true;lean=-1;
        // A dodge lets the rival commit first, so its two beats swap places.
        const float beat=1.05f;
        for(int act=0;act<2;act++)
        {
            bool ours_=evade?act==1:act==0;
            if(ours_&&move.damage==0)continue;
            if(!ours_&&lethal)continue;
            bool landed=false;float start=Time.time,freeze=0;
            while(true)
            {
                float t=(Time.time-start-freeze)/beat;if(t>=1)break;
                float push=Thrust(t),arc=t<.30f?-Ease(t/.30f)*64:Mathf.Lerp(-64,58,Ease(Span(t,.30f,.43f)))*(1-Ease(Span(t,.6f,1)));
                float jolt=landed?Mathf.Exp(-7*(t-.42f))*Mathf.Sin((t-.42f)*26):0;
                lean=ours_?-1+t*1.4f:1-t*1.2f;
                if(ours_)
                {
                    hero.position=a+dir*(toss?Mathf.Max(-.3f,push*.35f):push*reach);
                    hero.rotation=Quaternion.LookRotation(dir)*Quaternion.Euler(push*(push<0?26:7),0,0);
                    hand.localRotation=Quaternion.Euler(arc,0,0);
                    foe.position=b+dir*(landed?.42f*Mathf.Exp(-3*(t-.42f)):0);
                    foe.rotation=Quaternion.LookRotation(-dir)*Quaternion.Euler(-13*jolt,8*jolt,6*jolt);
                    if(drum)
                    {
                        float f=Span(t,.24f,.42f);
                        drum.position=Vector3.Lerp(a+dir*1.2f+Vector3.up*1.9f,b-dir*.7f+Vector3.up*1.2f,f)+Vector3.up*Mathf.Sin(f*Mathf.PI)*.8f;
                        drum.rotation=Quaternion.LookRotation(side)*Quaternion.Euler(0,0,f*400);
                    }
                }
                else
                {
                    foe.position=b-dir*push*(evade||hurt==0?reach*.8f:reach);
                    foe.rotation=Quaternion.LookRotation(-dir)*Quaternion.Euler(push*(push<0?26:7),0,0);
                    claw.localRotation=Quaternion.Euler(arc,0,0);
                    float slip=evade?Ease(Span(t,.26f,.40f))*(1-Ease(Span(t,.62f,1))):0;
                    hero.position=a-side*1.9f*slip-dir*(landed&&hurt>0?.5f*Mathf.Exp(-3*(t-.42f)):0);
                    hero.rotation=Quaternion.LookRotation(dir)*Quaternion.Euler(hurt>0?-12*jolt:0,slip*24,slip*13+(hurt>0?7*jolt:0));
                }
                Heat(ours_?foe:hero,landed&&(ours_||hurt>0)?(.42f)*Mathf.Exp(-7*(t-.42f)):0);
                if(t>=.42f&&!landed)
                {
                    landed=true;
                    if(ours_)
                    {
                        Strike(foe,b-dir*.95f+Vector3.up*1.3f,dir,move.damage,heavy);
                        shownRival=Mathf.Max(0,enemyHp-move.damage);
                        if(drum){Kickup(b,10,2);Destroy(drum.gameObject);drum=null;}
                        note=move.damage+" dealt";
                    }
                    else if(hurt>0){Strike(hero,a+dir*.95f+Vector3.up*1.3f,-dir,hurt,Threat==2);shownHero=Mathf.Max(0,hp-hurt);note+="   /   "+hurt+" taken";}
                    else
                    {
                        Kickup(foe.position,9,1.5f);trauma=Mathf.Max(trauma,.35f);
                        popups.Add(new Popup{at=a+Vector3.up*2.3f,text=evade?"EVADED":"BLOCKED",color=Ice,born=Time.time});
                        if(!evade)Burst(a+dir*1.1f+Vector3.up*1.3f,-dir,30,.6f);
                    }
                    // a few frames of stillness sells the weight
                    float hold=ours_||hurt>0?(heavy?.10f:.07f):0;
                    float until=Time.time+hold;while(Time.time<until){Follow();freeze+=Time.deltaTime;yield return null;}
                }
                Breathe();Follow();
                yield return null;
            }
            hero.position=a;foe.position=b;
            hand.localRotation=claw.localRotation=Quaternion.identity;
        }
        if(drum)Destroy(drum.gameObject);
        Heat(hero,0);Heat(foe,0);
        hero.rotation=Quaternion.LookRotation(dir);foe.rotation=Quaternion.LookRotation(-dir);
        if(lethal)
        {
            // The rival's machine gives out.
            note="Compactor is finished";
            float start=Time.time;float next_=0;
            while(Time.time-start<1.5f)
            {
                float t=(Time.time-start)/1.5f;
                foe.rotation=Quaternion.LookRotation(-dir)*Quaternion.Euler(-9*Ease(t*2),0,17*Ease(t*1.6f));
                foe.position=b+Vector3.down*.16f*Ease(t);
                if(Time.time>next_){next_=Time.time+.22f;Burst(b+Vector3.up*Random.Range(.6f,1.9f)-dir*.6f,-dir+Random.insideUnitSphere,26,.7f);for(int i=0;i<3;i++)Puff(smoke,b+Vector3.up*1.6f+Random.insideUnitSphere*.5f,Vector3.up*1.6f,1.6f,2.8f,SootTone,.6f);trauma=Mathf.Max(trauma,.4f);}
                Heat(foe,.4f*(1-t));lean=t;Follow();yield return null;
            }
        }
        closeUp=false;
        hp=Mathf.Max(0,hp-hurt);enemyHp=Mathf.Max(0,enemyHp-move.damage);
        charge=Mathf.Clamp(charge+move.gain,0,3);spent|=toss;recovering=evade;round++;
        resolving=false;cursor=0;next=Time.time+Delay;spoken="";
        if(enemyHp==0)
        {
            data.wins++;fight=false;choosing=data.rival.Count>0;
            note=choosing?"Victory! Choose one part.":"Victory! Only spare parts left.";
            if(!choosing){bay=true;ResetBots();}
        }
        else if(hp==0)
        {
            data.losses++;bay=true;
            int id=data.Pick();
            note=data.Claim(false,id)?"Compactor took "+Label(id):"Defeat. Spares are safe.";
            ResetBots();
        }
        else note=move.damage+" dealt / "+hurt+" taken. "+(recovering?"Dodge recharges next round.":"Choose when ready.");
    }
}
