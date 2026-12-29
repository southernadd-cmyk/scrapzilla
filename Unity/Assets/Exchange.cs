using UnityEngine;
using System.Collections;
using System.Collections.Generic;

// Stages each exchange as a short run of beats, and lets the rival's body show what it is planning.
public partial class Yard
{
    class Beat
    {
        public bool mine, dodge, block, heavy, coil, vent, burn, arm;
        public int deal;
        public string word;
    }
    Bout rules=new Bout();
    Bout.State st;
    int[] tell={7,3,0};
    int mood, round, act=-1;
    Vector3 pose;float poseArm, poseStep;

    void Read(){tell=Bout.Tell(mood,Random.value);round++;poseClock=Time.time;}
    float poseClock;
    // Leans back with its arm high for a smash, crouches and revs for a rush, twists and coils to wind up.
    void Pose()
    {
        // it spends longest in the pose it is likeliest to follow through
        float at=Mathf.Repeat(Time.time-poseClock,5)*2;int likely=0;
        for(int i=1;i<3;i++)if(tell[i]>tell[likely])likely=i;
        int show=at<tell[likely]?likely:0;
        if(show!=likely)for(int i=0;i<3;i++)if(i!=likely&&tell[i]>0)show=i;
        if(at>=tell[likely]&&likely==0)for(int i=1;i<3;i++)if(tell[i]>0)show=i;
        float buzz=Mathf.Sin(Time.time*38);
        var turn=show==Bout.Smash?new Vector3(-11,0,0):show==Bout.Rush?new Vector3(9+buzz*.5f,0,0):new Vector3(3,17,-4+buzz*.3f);
        float arm=show==Bout.Smash?-72:show==Bout.Rush?14:48,step=show==Bout.Smash?-.18f:show==Bout.Rush?.34f:0;
        float k=1-Mathf.Exp(-Time.deltaTime*4.5f);
        pose=Vector3.Lerp(pose,turn,k);poseArm=Mathf.Lerp(poseArm,arm,k);poseStep=Mathf.Lerp(poseStep,step,k);
        var dir=(HeroMark-FoeMark).normalized;
        foe.position=FoeMark+dir*poseStep;
        foe.rotation=Quaternion.LookRotation(dir)*Quaternion.Euler(pose);
        foe.Find("Tool").localRotation=Quaternion.Euler(poseArm,0,0);
    }
    float strain;
    // Broken joints smoke, a coiled rival steams, and a hot hero glows.
    void Strain()
    {
        if(Time.time<strain)return;
        strain=Time.time+.16f;
        if(st.arm==0)Puff(smoke,foe.TransformPoint(new Vector3(1,1.5f,.4f)),Vector3.up*1.1f+Random.insideUnitSphere*.3f,.6f,1.5f,SootTone,.5f);
        if(st.leg==0)Puff(smoke,foe.TransformPoint(new Vector3(-.6f,.5f,.3f)),Vector3.up*.8f+Random.insideUnitSphere*.3f,.6f,1.4f,SootTone,.45f);
        if(st.up>0)Puff(smoke,foe.position+Vector3.up*2+Random.insideUnitSphere*.5f,Vector3.up*1.7f,.7f,1.1f,SteamTone,.4f);
        if(st.heat>=2)Puff(smoke,hero.TransformPoint(new Vector3(Random.Range(-.5f,.5f),2,-.5f)),Vector3.up*1.5f,.35f*st.heat,.9f,SteamTone,.3f);
        Heat(hero,st.heat>=2?.035f*st.heat:0);
    }
    List<Beat> Script(int m,int r,Bout.State n)
    {
        var list=new List<Beat>();
        int took=n.took-(n.burnt&&n.e>0?Bout.Burn:0);
        var own=new Beat{mine=true,deal=n.hit,heavy=n.read,arm=m==Bout.Strike};
        var his=new Beat{deal=took,heavy=r==Bout.Smash||st.up>0,dodge=m==Bout.Slip&&r==Bout.Smash,block=m==Bout.Brace};
        var coil=new Beat{coil=true,word="WINDING UP"};
        if(his.dodge)his.word="DODGED";
        else if(his.block)his.word=took==0?"BLOCKED":"BRACED";
        if(m==Bout.Vent)list.Add(new Beat{mine=true,vent=true,word="COOLED"});
        if(m==Bout.Strike){if(r==Bout.Wind)own.word="INTERRUPTED";list.Add(own);if(r!=Bout.Wind)list.Add(his);}
        else if(r==Bout.Wind){if(n.hit>0)list.Add(own);list.Add(coil);}
        else{list.Add(his);if(n.hit>0)list.Add(own);}
        if(n.burnt&&n.e>0)list.Add(new Beat{mine=true,burn=true,deal=Bout.Burn,word="OVERHEATED"});
        return list;
    }
    void Say(Vector3 at,string text,Color tone)=>popups.Add(new Popup{at=at,text=text,color=tone,born=Time.time});
    static string Did(int r)=>new[]{"It smashed","It rushed","It wound up"}[r];

    IEnumerator Exchange(int m)
    {
        resolving=true;
        var was=st;int r=act=Bout.Act(tell,Random.value);
        var n=rules.Clash(st,m,r);
        note=Bout.Moves[m]+" against "+Bout.Acts[r].ToLower();
        var a=HeroMark;var b=FoeMark;
        var dir=(b-a).normalized;var side=Vector3.Cross(Vector3.up,dir);
        float reach=Vector3.Distance(a,b)-2.25f;
        var claw=foe.Find("Tool");
        closeUp=true;lean=-1;Heat(hero,0);
        int leftHero=st.h,leftFoe=st.e;
        foreach(var beat in Script(m,r,n))
        {
            if(beat.vent||beat.coil||beat.burn)
            {
                // a breath, a coil or a boil-over: no blow is thrown
                float from=Time.time,last=0;bool said=false;var who=beat.coil?foe:hero;
                float len=beat.coil?1f:.8f;
                while(Time.time-from<len)
                {
                    float t=(Time.time-from)/len,e=Ease(Mathf.Min(1,t*2));
                    if(beat.coil)
                    {
                        foe.position=b;foe.rotation=Quaternion.LookRotation(-dir)*Quaternion.Euler(4*e,30*e,-7*e+Mathf.Sin(Time.time*40)*.8f*e);
                        claw.localRotation=Quaternion.Euler(-105*e,0,0);
                    }
                    else hero.rotation=Quaternion.LookRotation(dir)*Quaternion.Euler((beat.burn?-8:6)*Mathf.Sin(t*Mathf.PI),0,beat.burn?Mathf.Sin(Time.time*45)*2:0);
                    if(!said&&t>.2f)
                    {
                        said=true;
                        if(beat.burn)
                        {
                            leftHero=Mathf.Max(0,leftHero-beat.deal);shownHero=leftHero;
                            Strike(hero,a+Vector3.up*1.7f,Vector3.up,beat.deal,true);
                            Say(a+Vector3.up*2.9f,beat.word,Alarm);
                        }
                        else Say(who.position+Vector3.up*2.7f,beat.word,beat.coil?Alarm:Ice);
                        trauma=Mathf.Max(trauma,.2f);
                    }
                    if(Time.time>last)
                    {
                        last=Time.time+.05f;
                        Puff(smoke,who.position+Vector3.up*Random.Range(1,2.1f)+Random.insideUnitSphere*.5f,Vector3.up*2+Random.insideUnitSphere,.8f,1.2f,beat.burn?SootTone:SteamTone,.5f);
                    }
                    if(beat.burn)Heat(hero,.35f*(1-t));
                    lean=beat.coil?.5f:-.5f;
                    Breathe();Follow();yield return null;
                }
                Heat(hero,0);
                hero.rotation=Quaternion.LookRotation(dir);foe.rotation=Quaternion.LookRotation(-dir);claw.localRotation=Quaternion.identity;
                continue;
            }
            // Strikes swing the drum arm; counters use the fitted weapon.
            var hand=modules!=null&&beat.arm?hero.GetChild(3):hero.Find("Tool");
            bool hits=beat.deal>0,landed=false;
            float start=Time.time,freeze=0,length=beat.heavy?1.08f:.96f;
            while(true)
            {
                float t=(Time.time-start-freeze)/length;if(t>=1)break;
                float push=Thrust(t),arc=t<.30f?-Ease(t/.30f)*(beat.heavy?84:64):Mathf.Lerp(beat.heavy?-84:-64,58,Ease(Span(t,.30f,.43f)))*(1-Ease(Span(t,.6f,1)));
                float jolt=landed?Mathf.Exp(-7*(t-.42f))*Mathf.Sin((t-.42f)*26):0;
                lean=beat.mine?-1+t*1.4f:1-t*1.2f;
                if(beat.mine)
                {
                    hero.position=a+dir*push*reach;
                    hero.rotation=Quaternion.LookRotation(dir)*Quaternion.Euler(push*(push<0?26:7),0,0);
                    hand.localRotation=Quaternion.Euler(arc,0,0);
                    foe.position=b+dir*(landed?(beat.heavy?.62f:.3f)*Mathf.Exp(-3*(t-.42f)):0);
                    foe.rotation=Quaternion.LookRotation(-dir)*Quaternion.Euler(-13*jolt,8*jolt,6*jolt);
                }
                else
                {
                    foe.position=b-dir*push*(beat.dodge||beat.block?reach*.86f:reach);
                    foe.rotation=Quaternion.LookRotation(-dir)*Quaternion.Euler(push*(push<0?26:7),0,0);
                    claw.localRotation=Quaternion.Euler(r==Bout.Rush?arc*.45f:arc,0,0);
                    float slip=beat.dodge?Ease(Span(t,.26f,.40f))*(1-Ease(Span(t,.62f,1))):0,dig=beat.block?Ease(Span(t,.12f,.34f))*(1-Ease(Span(t,.7f,1))):0;
                    hero.position=a-side*1.9f*slip+dir*.22f*dig-dir*(landed&&hits?.5f*Mathf.Exp(-3*(t-.42f)):0);
                    hero.rotation=Quaternion.LookRotation(dir)*Quaternion.Euler(9*dig-(hits?12*jolt:0),slip*24,slip*13+(hits?7*jolt:0));
                }
                Heat(beat.mine?foe:hero,landed&&hits?.42f*Mathf.Exp(-7*(t-.42f)):0);
                if(t>=.42f&&!landed)
                {
                    landed=true;
                    if(beat.mine)
                    {
                        leftFoe=Mathf.Max(0,leftFoe-beat.deal);shownRival=leftFoe;
                        Strike(foe,b-dir*.95f+Vector3.up*1.3f,dir,beat.deal,beat.heavy);
                        if(beat.word!=null)Say(b+Vector3.up*2.9f,beat.word,Ice);
                        bool arm=was.arm>0&&n.arm==0,leg=was.leg>0&&n.leg==0;
                        if(arm||leg)
                        {
                            Say(b+Vector3.up*3.1f,arm?"WEAPON BROKEN":"DRIVE BROKEN",Amber);
                            Burst(b+Vector3.up*(arm?1.5f:.6f),dir,90,1.1f);
                        }
                        note=beat.deal+" dealt";
                    }
                    else if(hits)
                    {
                        leftHero=Mathf.Max(0,leftHero-beat.deal);shownHero=leftHero;
                        Strike(hero,a+dir*.95f+Vector3.up*1.3f,-dir,beat.deal,beat.heavy&&!beat.block);
                        if(beat.word!=null)Say(a+Vector3.up*2.9f,beat.word,Ice);
                        note=beat.deal+" taken";
                    }
                    else
                    {
                        Kickup(foe.position,9,1.5f);trauma=Mathf.Max(trauma,.35f);
                        Say(a+Vector3.up*2.3f,beat.word??"MISSED",Ice);
                        if(beat.block)Burst(a+dir*1.1f+Vector3.up*1.3f,-dir,30,.6f);
                    }
                    // a few frames of stillness sells the weight
                    float until=Time.time+(hits?(beat.heavy?.12f:.06f):0);
                    while(Time.time<until){Follow();freeze+=Time.deltaTime;yield return null;}
                }
                Breathe();Follow();yield return null;
            }
            hero.position=a;foe.position=b;
            hand.localRotation=claw.localRotation=Quaternion.identity;
        }
        Heat(hero,0);Heat(foe,0);
        hero.rotation=Quaternion.LookRotation(dir);foe.rotation=Quaternion.LookRotation(-dir);
        if(n.e==0)
        {
            // The rival's machine gives out.
            note="Compactor is finished";
            float start=Time.time,next_=0;
            while(Time.time-start<1.5f)
            {
                float t=(Time.time-start)/1.5f;
                foe.rotation=Quaternion.LookRotation(-dir)*Quaternion.Euler(-9*Ease(t*2),0,17*Ease(t*1.6f));
                foe.position=b+Vector3.down*.16f*Ease(t);
                if(Time.time>next_){next_=Time.time+.22f;Burst(b+Vector3.up*Random.Range(.6f,1.9f)-dir*.6f,-dir+Random.insideUnitSphere,26,.7f);for(int i=0;i<3;i++)Puff(smoke,b+Vector3.up*1.6f+Random.insideUnitSphere*.5f,Vector3.up*1.6f,1.6f,2.8f,SootTone,.6f);trauma=Mathf.Max(trauma,.4f);}
                Heat(foe,.4f*(1-t));lean=t;Follow();yield return null;
            }
        }
        st=n;shownHero=n.h;shownRival=n.e;
        closeUp=false;resolving=false;cursor=0;next=Time.time+Delay;spoken="";
        pose=Vector3.zero;poseArm=poseStep=0;
        if(n.e==0)
        {
            data.wins++;fight=false;choosing=Prizes().Count>0;page=0;
            note=choosing?(n.arm==0||n.leg==0?"Victory! Take a part you did not break.":"Victory! Choose one part."):"Victory! Nothing left worth taking.";
            if(!choosing){string keep=note;bay=true;ResetBots();note=keep;}
        }
        else if(n.h==0)
        {
            data.losses++;bay=true;
            int id=data.Pick();
            note=data.Claim(false,id)?"Compactor took "+Label(id):"Defeat. Spares are safe.";
            ResetBots();
        }
        else
        {
            note=Did(r)+(n.read?". You read it! ":". ")+n.hit+" dealt, "+n.took+" taken."+(n.burnt?" You overheated.":"")+(was.arm>0&&n.arm==0?" Its weapon broke.":"")+(was.leg>0&&n.leg==0?" Its drive broke.":"")+(n.up>0?" Its next hit is boosted.":"");
            Read();
        }
    }
    // What you smash, you can't keep.
    List<int> Prizes()
    {
        var list=new List<int>();
        foreach(int id in data.rival)if(!(id==theirs[0]&&st.arm==0)&&!(id==theirs[2]&&st.leg==0))list.Add(id);
        return list;
    }
}
