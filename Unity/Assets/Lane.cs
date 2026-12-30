using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

// The fighting lane: nine spaces, whatever the yard has lying about, and everybody standing on it.
public partial class Yard
{
    const float Step=1.85f;
    static readonly Vector3 Lane=new Vector3(1.2f,0,24);
    static Vector3 Spot(float i)=>Lane+Vector3.right*((i-4)*Step);
    Brawl.State st;
    List<Brawl.Option> options=new List<Brawl.Option>();
    Brawl.Option last;
    // A robot on the lane. Moves only change these numbers; Idle turns them into a pose every frame.
    class Actor
    {
        public Transform t,tool; public string k; public int part=-1,hp,dir=1,wait,moveId,swingId; public bool aim,bare;
        public float x,lunge,lift,pitch,roll,arm,jolt,kick,face=108;
    }
    readonly Dictionary<int,Actor> cast=new Dictionary<int,Actor>();
    Actor Self=>cast[Brawl.Me];
    Transform lane, props, ram, arrows;
    readonly Mesh[] rim=new Mesh[Brawl.N], fill=new Mesh[Brawl.N];
    readonly int[] danger=new int[Brawl.N];
    float action, ramY, sparkAt;
    const float RamUp=4.15f;

    IEnumerable<Transform> Engines()
    {
        if(stage!=Stage.Fight){yield return hero;yield break;}
        foreach(var a in cast.Values)if(a.k!="D")yield return a.t;
    }
    // A flat mark that can be moved, tinted or removed.
    Mesh Flat(Transform parent,Material m,Vector3 at,float w,float d,float yaw)
    {
        var g=new GameObject("Mark");g.transform.SetParent(parent,false);g.transform.position=at;g.transform.rotation=Quaternion.Euler(0,yaw,0);
        var mesh=new Mesh{vertices=new[]{new Vector3(-w/2,0,-d/2),new Vector3(w/2,0,-d/2),new Vector3(-w/2,0,d/2),new Vector3(w/2,0,d/2)},
            normals=new[]{Vector3.up,Vector3.up,Vector3.up,Vector3.up},uv=new[]{Vector2.zero,Vector2.right,Vector2.up,Vector2.one},triangles=new[]{0,2,1,1,2,3},
            tangents=new[]{new Vector4(1,0,0,-1),new Vector4(1,0,0,-1),new Vector4(1,0,0,-1),new Vector4(1,0,0,-1)}};
        g.AddComponent<MeshFilter>().sharedMesh=mesh;
        var r=g.AddComponent<MeshRenderer>();r.sharedMaterial=m;r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        return mesh;
    }
    Material Beam(string sprite,float gain)
    {
        var m=new Material(Site.Find("Fx"));m.mainTexture=Resources.Load<Texture2D>("Fx/"+sprite);
        m.SetFloat("_Add",1);m.SetFloat("_Gain",gain);m.SetFloat("_Soft",.04f);return m;
    }
    void BuildLane()
    {
        lane=new GameObject("Lane").transform;
        var edge=Beam("hud_edge",1.7f);var glow=Beam("hud_fill",.9f);glow.SetFloat("_Add",.35f);
        for(int i=0;i<Brawl.N;i++)
        {
            rim[i]=Flat(lane,edge,Spot(i)+Vector3.up*.03f,Step*1.0f,2.5f,0);
            fill[i]=Flat(lane,glow,Spot(i)+Vector3.up*.024f,Step*1.0f,2.5f,0);
        }
        lane.gameObject.SetActive(false);
    }
    // The move under the highlight, if it is on one.
    Brawl.Option Aimed=>!settings&&cursor>=0&&cursor<options.Count?options[cursor]:null;
    static void Tone(Mesh m,Color c){m.colors=new[]{c,c,c,c};}
    // Lights the spaces: where the highlighted choice goes, and which spaces are then about to be hit.
    void Light()
    {
        System.Array.Clear(danger,0,danger.Length);
        var path=new bool[Brawl.N];
        if(!resolving)
        {
            var then=Aimed==null?st:Brawl.Act(st,Aimed,run.kit,Marks,true);
            foreach(var f in then.foes)
            {
                if(f.aim<0||f.wait>0)continue;
                foreach(int y in Brawl.Cells(then,f))
                {
                    if(y>=0&&y<Brawl.N)danger[y]+=Brawl.Kinds[f.k].bite;
                    if("RTPH".Contains(f.k)||Brawl.Angry(f))for(int i=f.x+f.dir;i!=y&&i>=0&&i<Brawl.N;i+=f.dir)path[i]=true;
                }
            }
            if(then.press>=0&&then.slam<=1)danger[then.press]+=Brawl.Crush;
        }
        for(int i=0;i<Brawl.N;i++)
        {
            bool open=!resolving&&options.Any(o=>o.x==i),hot=!resolving&&Aimed!=null&&Aimed.x==i;
            bool hold=st.goal=="hold"&&st.spot==i;
            Tone(rim[i],hot?Hot:open?new Color(.36f,1,.72f,.65f):hold?new Color(1,.8f,.25f,.9f):new Color(.7f,.8f,.8f,.13f));
            Tone(fill[i],danger[i]>0?new Color(1,.10f,.04f,.95f):path[i]?new Color(1,.12f,.04f,.34f):hot?Fade(Hot,.5f):hold?new Color(1,.8f,.25f,.34f):Color.clear);
        }
    }
    void BuildProps(Brawl.Yard y)
    {
        props=new GameObject("Yard pieces").transform;ram=arrows=null;
        if(y.oil>=0)Flat(props,site.Mark("oil",new Color(.35f,.35f,.42f,1),.95f),Spot(y.oil)+Vector3.up*.010f,2.7f,3.3f,15);
        if(y.pit)foreach(int i in new[]{-1,Brawl.N})
        {
            Flat(props,site.Mark("hud_fill",new Color(.004f,.004f,.005f,1),0),Spot(i)+Vector3.up*.012f,2.1f,3.4f,0);
            Flat(props,site.Mark("hazard",new Color(1,.95f,.9f,.95f)),Spot(i+(i<0?.46f:-.46f))+Vector3.up*.015f,2.9f,.22f,90);
        }
        if(y.wire>=0)
        {
            var at=Spot(y.wire);
            Flat(props,site.Mark("scorch",Color.white,.1f),at+Vector3.up*.011f,2.2f,2.6f,30);
            foreach(int s in new[]{-1,1})
            {
                Piece(props,Coal,at.x,.45f,at.z+s*1.35f,.16f,.9f,.16f);
                Piece(props,Yellow,at.x,.95f,at.z+s*1.35f,.24f,.14f,.24f);
            }
            for(int i=0;i<5;i++)Piece(props,Brass,at.x+(i%2-.5f)*.34f,.035f,at.z-1+i*.5f,.05f,.05f,.62f).localRotation=Quaternion.Euler(0,i%2==0?34:-34,0);
        }
        if(y.belt!=0)
        {
            Flat(props,site.Mark("hud_fill",new Color(.035f,.035f,.04f,.96f)),Lane+Vector3.up*.009f,Step*9.1f,1.9f,0);
            arrows=new GameObject("Belt").transform;arrows.SetParent(props,false);
            for(int i=0;i<9;i++)Flat(arrows,site.Mark("hud_arrow",new Color(1,.72f,.10f,1)),Spot(i)+Vector3.up*.013f,1.25f,1.25f,y.belt>0?-90:90);
        }
        boxes.Clear();
        foreach(int i in y.crates)
        {
            var box=boxes[i]=new GameObject("Crate").transform;box.SetParent(props,false);box.position=Spot(i)+Vector3.forward*1.35f;
            Piece(box,Brass,0,.42f,0,.95f,.8f,.8f);
            foreach(int s in new[]{-1,1}){Piece(box,Yellow,s*.4f,.42f,0,.12f,.86f,.86f);Piece(box,Yellow,0,.42f+s*.36f,0,1,.1f,.86f);}
            box.rotation=Quaternion.Euler(0,i*9-30,0);
        }
        if(y.press>=0)
        {
            var at=Spot(y.press);
            foreach(int s in new[]{-1,1})Piece(props,Yellow,at.x+s*.98f,2.7f,at.z+1.75f,.2f,5.4f,.34f);
            Piece(props,Yellow,at.x,5.4f,at.z+.9f,2.3f,.36f,2.1f);
            Piece(props,Pipe,at.x,5.05f,at.z,.34f,1.2f,.34f,true).localRotation=Quaternion.identity;
            ram=new GameObject("Crusher").transform;ram.SetParent(props,false);ram.position=at;
            Piece(ram,Iron,0,.55f,0,1.66f,.9f,1.9f);Piece(ram,Yellow,0,.16f,0,1.74f,.16f,1.98f);
            Piece(ram,Coal,0,.02f,0,1.6f,.14f,1.84f);Piece(ram,Pipe,0,1.6f,0,.26f,1.4f,.26f,true).localRotation=Quaternion.identity;
            foreach(int s in new[]{-1,1})Piece(ram,Rust,s*.5f,1.08f,0,.3f,.2f,1.5f);
            ramY=RamUp;
        }
        shade.Track(props);
    }
    Actor Join(int id,string k,int part,int x,int hp,int dir)
    {
        var a=new Actor{k=k,part=part,x=x,hp=hp,dir=dir,face=dir>0?108:-108};
        if(k=="D"){a.t=new GameObject("Fuel drum").transform;site.Loose("drumA",a.t,Vector3.zero,Quaternion.identity,1.35f,Barrel);}
        else a.t=Rival(k,part);
        a.tool=a.t.Find("Tool");
        shade.Track(a.t);
        return cast[id]=a;
    }
    readonly Dictionary<int,Transform> boxes=new Dictionary<int,Transform>();
    Material barrel;
    Material Barrel=>barrel?barrel:barrel=site.Scan("fuel drum","rusty_painted_metal",new Color(1.25f,.24f,.12f),.1f,.6f,1,.2f);
    void Enter()
    {
        st=Brawl.Begin(run.yard,run.kit,Marks,run.mom);
        stage=Stage.Fight;last=null;
        BuildProps(run.yard);
        cast.Clear();
        cast[Brawl.Me]=new Actor{t=hero,tool=hero.Find("Tool"),k="",x=st.x,hp=st.hp};
        foreach(var f in st.foes)Join(f.id,f.k,f.part,f.x,f.hp,f.dir);
        // Unpack everyone still to come now, while the view is dark.
        if(modules!=null)for(int i=0;i<run.yard.next.Count;i++)Destroy(Rival(run.yard.next[i],run.yard.loot[i+run.yard.kinds.Count]).gameObject);
        lane.gameObject.SetActive(true);
        note="Yard "+run.n+". "+Brawl.Goals[run.yard.goal]+".";
        Ready();Idle();shade.Refresh();
    }
    void ClearLane()
    {
        foreach(var p in cast)if(p.Key!=Brawl.Me&&p.Value.t)Destroy(p.Value.t.gameObject);
        cast.Clear();
        if(props)Destroy(props.gameObject);
        lane.gameObject.SetActive(false);popups.Clear();ram=arrows=null;
    }
    void Ready()
    {
        options=Brawl.Options(st,run.kit,Marks);
        foreach(var f in st.foes)if(cast.TryGetValue(f.id,out var a)){a.x=f.x;a.hp=f.hp;a.dir=f.dir;a.aim=f.aim>=0;a.wait=f.wait;a.bare=f.bare>0;}
        Self.x=st.x;Self.hp=st.hp;
        Rewind();
    }
    void Idle()
    {
        if(!props)return;
        float dt=Time.deltaTime,now=Time.time;
        foreach(var p in cast)
        {
            var a=p.Value;if(!a.t)continue;
            a.jolt=Mathf.MoveTowards(a.jolt,0,dt*2.2f);
            float seed=p.Key*1.7f,j=a.jolt*a.jolt*Mathf.Sin(now*31+seed);
            a.face=Mathf.LerpAngle(a.face,a.dir>0?108:-108,1-Mathf.Exp(-dt*9));
            float charge=a.aim&&a.wait==0?1:0,buzz=charge*Mathf.Sin(now*36+seed)*.6f,breath=Mathf.Sin(now*2.1f+seed);
            a.t.position=Spot(a.x)+new Vector3(a.lunge+a.kick*a.jolt*a.jolt*.3f,a.lift,0);
            if(a.k=="D"){a.t.rotation=Quaternion.Euler(0,40*p.Key,j*9);continue;}
            a.t.rotation=Quaternion.Euler(0,a.face,0)*Quaternion.Euler(a.pitch-charge*7+buzz-9*j,0,a.roll+7*j+(a.wait>0?9:0));
            if(a.tool)a.tool.localRotation=Quaternion.Euler(a.arm-charge*48+breath*3+(a.wait>0?26:0),0,0);
            if(a.jolt>0||a.k=="X"&&charge>0)Heat(a.t,a.jolt>0?.42f*a.jolt*a.jolt:.10f+.10f*Mathf.Sin(now*5));
            else if(a.k=="X")Heat(a.t,0);
        }
        if(arrows){float s=Mathf.Repeat(now*.5f,1)*Step*run.yard.belt;arrows.position=Vector3.right*(resolving?s:0);}
        if(ram)
        {
            float shiver=st.slam==1&&!resolving?Mathf.Sin(now*40)*.015f:0;
            ram.position=new Vector3(ram.position.x,ramY-(4-st.slam)*(ramY>RamUp-.01f?.22f:0)+shiver,Lane.z);
        }
        if(now>sparkAt)
        {
            sparkAt=now+Random.Range(.25f,.7f);
            if(run.yard.wire>=0)Burst(Spot(run.yard.wire)+new Vector3(Random.Range(-.3f,.3f),.1f,Random.Range(-1f,1f)),Vector3.up,7,.35f);
            foreach(var a in cast.Values)
            {
                if(!a.t||a.k=="D")continue;
                if(a.hp==1&&a.k!="X")Puff(smoke,a.t.position+Vector3.up*1.6f+Random.insideUnitSphere*.3f,Vector3.up*1.1f,.7f,1.6f,SootTone,.5f);
                if(a.wait>0)Puff(smoke,a.t.position+Vector3.up*1.9f,Vector3.up*.7f,.6f,1.2f,SteamTone,.45f);
            }
        }
        if(!resolving&&(lightKey!=(st.turn,settings?-2:cursor))){lightKey=(st.turn,settings?-2:cursor);Light();}
    }
    (int,int) lightKey;

    IEnumerator Slide(Actor a,float to,float time,float hop=0,float lean=0)
    {
        int id=++a.moveId;float from=a.x;
        for(float t=0;t<1&&a.moveId==id;t+=Time.deltaTime/time)
        {
            a.x=Mathf.Lerp(from,to,Ease(t));a.lift=hop*4*t*(1-t);a.roll=lean*Mathf.Sin(t*Mathf.PI)*(to>from?-1:1);
            if(hop==0&&Random.value<.35f)Puff(dust,Spot(a.x)+Vector3.up*.15f,Vector3.up*.3f+Random.insideUnitSphere*.4f,Random.Range(.5f,1f),.9f,DustTone,.3f);
            yield return null;
        }
        if(a.moveId==id){a.x=to;a.lift=a.roll=0;}
    }
    // Wind up, snap forward, settle. Contact comes at .42 of the way through.
    IEnumerator Swing(Actor a,int dir,float reach,float time)
    {
        int id=++a.swingId;a.dir=dir;
        for(float t=0;t<1&&a.swingId==id;t+=Time.deltaTime/time)
        {
            a.lunge=Thrust(t)*reach*dir;a.pitch=Thrust(t)*9;
            a.arm=t<.30f?-78*Ease(t/.30f):Mathf.Lerp(-78,52,Ease(Span(t,.30f,.43f)))*(1-Ease(Span(t,.6f,1)));
            yield return null;
        }
        if(a.swingId==id)a.lunge=a.pitch=a.arm=0;
    }
    IEnumerator Wreckage(Actor a,bool fell)
    {
        var t=a.t;int side=a.dir;
        if(!fell)
        {
            var from=t.rotation;float last_=0;
            for(float k=0;k<1;k+=Time.deltaTime/.9f)
            {
                if(!t)yield break;
                t.rotation=from*Quaternion.Euler(-14*Ease(k*2),0,24*Ease(k*1.5f)*side);t.position+=Vector3.down*Time.deltaTime*.5f*k;
                if(Time.time>last_){last_=Time.time+.16f;Burst(t.position+Vector3.up*Random.Range(.4f,1.6f),Random.insideUnitSphere,22,.7f);Puff(smoke,t.position+Vector3.up*1.2f,Vector3.up*1.4f,1.5f,2.4f,SootTone,.6f);}
                Heat(t,.5f*(1-k));yield return null;
            }
        }
        if(t){StartCoroutine(Shed(t.position+Vector3.up*.8f,Vector3.up,fell?2:9));Kickup(t.position,10,1.6f);Destroy(t.gameObject);}
    }
    IEnumerator Throw(Vector3 from,Vector3 to,float high,float time,int color)
    {
        var shell=Piece(null,color,from.x,from.y,from.z,.34f,.4f,.34f,true);shade.Track(shell);
        for(float t=0;t<1;t+=Time.deltaTime/time)
        {
            shell.position=Vector3.Lerp(from,to,t)+Vector3.up*high*4*t*(1-t);shell.Rotate(9,5,3);
            Puff(smoke,shell.position,Vector3.up*.2f,.3f,.6f,SootTone*2,.4f);
            yield return null;
        }
        Destroy(shell.gameObject);
        Burst(to,Vector3.up,40,.8f);Kickup(to,7,1.2f);trauma=Mathf.Max(trauma,.45f);
    }
    IEnumerator Drop()
    {
        for(float t=0;t<1;t+=Time.deltaTime/.17f){ramY=Mathf.Lerp(RamUp,.1f,t*t);yield return null;}
        ramY=.1f;trauma=1;var at=ram.position;
        Burst(at+Vector3.up*.2f,Vector3.up,90,1.1f);Kickup(at,18,2);lens.flash=new Color(1,.6f,.3f)*.06f;
        yield return new WaitForSeconds(.35f);
        for(float t=0;t<1&&ram;t+=Time.deltaTime/1.1f){ramY=Mathf.Lerp(.1f,RamUp,Ease(t));yield return null;}
        ramY=RamUp;
    }
    void Say(Vector3 at,string text,Color tone,int size=30)=>popups.Add(new Popup{at=at,text=text,color=tone,born=Time.time,size=size});
    Vector3 Head(Actor a)=>Spot(a.x)+Vector3.up*(a.k=="D"?1.9f:2.5f);
    static WaitForSeconds Beat(float t)=>new WaitForSeconds(t);

    // One turn: the rules decide everything at once, then each thing that happened is acted out in order.
    IEnumerator Turn(Brawl.Option o)
    {
        resolving=true;last=o;note=Choices()[At];
        var n=Brawl.Act(st,o,run.kit,Marks);
        if(o.d!=0)Self.dir=o.d;
        action=Self.x;Light();
        string before="";int chain=0;
        foreach(var b in n.log)
        {
            // everyone rides the belt together
            if(before=="ride"&&b.t!="ride")yield return Beat(.42f);
            before=b.t;
            // Count what the yard, the rivals and Overdrive did to them, rather than your own direct hits.
            if(b.t=="hurt"&&b.who!=Brawl.Me&&b.who<90&&"bump crush foe boom wire over".Contains(b.why)&&++chain>1)
                Say(Spot(Mathf.Clamp(b.x,1,7))+Vector3.up*4.2f,"CHAIN x"+chain,Amber,30+6*Mathf.Min(chain,5));
            yield return StartCoroutine(Show(b,n));
        }
        if(before=="ride")yield return Beat(.42f);
        yield return Beat(.12f);
        st=n;resolving=false;
        string over=Brawl.Over(st);
        if(over=="")
        {
            int took=n.log.Where(b=>b.t=="hurt"&&b.who==Brawl.Me).Sum(b=>b.n);
            note=took>0?"You took "+took:"";
            lightKey=(-1,-1);Ready();
            yield break;
        }
        resolving=true;
        note=over=="won"?"Yard cleared!":"Scrapzilla is wrecked";
        if(over=="lost"){StartCoroutine(Wreckage(Self,false));hero=new GameObject("Gone").transform;hero.position=home;for(int i=0;i<4;i++)new GameObject(i==2?"Tool":"Bit").transform.SetParent(hero,false);cast.Remove(Brawl.Me);}
        yield return Beat(1.7f);
        resolving=false;
        Finish();
    }
    IEnumerator Show(Brawl.Beat b,Brawl.State n)
    {
        cast.TryGetValue(b.who,out var a);
        if(a==null&&b.t!="enter")yield break;
        action=Mathf.Clamp(b.x,0,Brawl.N-1);
        var me=cast.TryGetValue(Brawl.Me,out var self)?self:null;
        int way=b.x>=a?.x?1:-1;
        switch(b.t)
        {
            case "over":yield return StartCoroutine(Overdrive(a));break;
            case "surge":Say(Head(a)+Vector3.up*.35f,b.n>=Brawl.Full?"OVERDRIVE READY":"MOMENTUM "+b.n+" OF "+Brawl.Full,Phosphor,b.n>=Brawl.Full?34:22);yield return Beat(.1f);break;
            case "crack":a.bare=true;a.jolt=1;Burst(Spot(a.x)+Vector3.up*1.2f,Vector3.up,90,1.1f);StartCoroutine(Shed(Spot(a.x)+Vector3.up*1.2f,Vector3.up,6));Say(Head(a),"SHIELD BROKEN",Amber);yield return Beat(.35f);break;
            case "miss":Say(Head(a),"MISSED",Ice);yield return Beat(.16f);break;
            case "hold":Say(Head(a)+Vector3.up*.35f,"HELD "+b.n+" OF "+Brawl.Hold,Amber,28);yield return Beat(.25f);break;
            case "crate":
                if(boxes.TryGetValue(Mathf.RoundToInt(b.x),out var box)&&box){Burst(box.position+Vector3.up*.6f,Vector3.up,50,.8f);Destroy(box.gameObject);}
                Say(Head(a)+Vector3.up*.35f,b.n==0?"LAST CRATE":b.n+(b.n==1?" CRATE LEFT":" CRATES LEFT"),Amber,28);yield return Beat(.3f);break;
            case "move":yield return StartCoroutine(Slide(a,b.x,.15f+.10f*Mathf.Abs(b.x-a.x),0,3));break;
            case "slip":Say(Head(a),"SLIPS",Ice);yield return StartCoroutine(Slide(a,b.x,.24f,0,12));break;
            case "ride":StartCoroutine(Slide(a,b.x,.4f));break;
            case "knock":case "cut":case "spin":case "stun":case "stab":case "punch":case "push":
                StartCoroutine(Swing(a,way,b.t=="push"?.8f:.6f,.62f));yield return Beat(.27f);
                if(b.t=="cut")Burst(Spot(b.x)+new Vector3(-way*.5f,1.1f,-.3f),Vector3.up,70,1.1f);
                break;
            case "spear":
                StartCoroutine(Swing(a,way,.3f,.62f));yield return Beat(.24f);
                for(int i=0;i<16;i++)Puff(sparks,Vector3.Lerp(Spot(a.x),Spot(b.x),i/16f)+Vector3.up*1.2f,Vector3.right*way*14,.06f,.22f,new Color(.8f,.95f,1),1);
                break;
            case "burn":
                a.dir=way;
                for(float t=0;t<.5f;t+=Time.deltaTime)
                {
                    a.arm=-14;var from=Spot(a.x)+new Vector3(way*.8f,1.15f,-.2f);
                    for(int i=0;i<3;i++)Puff(embers,from,new Vector3(way*Random.Range(7f,12f),Random.Range(-.6f,1.1f),Random.Range(-.7f,.7f)),Random.Range(.35f,.95f),Random.Range(.3f,.5f),new Color(1,.42f,.12f),.4f);
                    Lamp(4,from+Vector3.right*way*1.6f,7,new Color(1,.5f,.2f)*4);
                    yield return null;
                }
                a.arm=0;Lamp(4,Lane,1,Color.clear);
                break;
            case "throw":yield return StartCoroutine(Slide(a,b.x,.5f,1.9f,40));Kickup(Spot(b.x),8,1.3f);trauma=Mathf.Max(trauma,.5f);break;
            case "hook":if(me!=null)StartCoroutine(Swing(me,b.x>me.x?1:-1,.3f,.6f));yield return StartCoroutine(Slide(a,b.x,.36f,.25f,-12));break;
            case "pull":if(me!=null)StartCoroutine(Swing(me,b.x>me.x?1:-1,.2f,.8f));Say(Head(a),"PULLED",Ice);yield return Beat(.2f);break;
            case "swap":{float old=a.x;if(me!=null)StartCoroutine(Slide(me,old,.46f,1.7f));yield return StartCoroutine(Slide(a,b.x,.46f));break;}
            case "leap":yield return StartCoroutine(Slide(a,b.x,.5f,2f));Kickup(Spot(b.x),8,1.3f);break;
            case "brace":
                for(int i=0;i<8;i++)Puff(b.why=="fridge"||b.why=="boiler"||b.why=="cage"?smoke:dust,Spot(a.x)+Vector3.up*Random.Range(.5f,1.8f),(b.why=="vacuum"?-1:1)*Random.insideUnitSphere*2.2f,1.1f,1f,b.why=="fridge"?new Color(.6f,.75f,.85f):SteamTone,.4f);
                Say(Head(a),note.ToUpper(),Ice);
                for(float t=0;t<1;t+=Time.deltaTime/.32f){a.pitch=9*Mathf.Sin(t*Mathf.PI);yield return null;}
                a.pitch=0;
                break;
            case "freeze":a.aim=false;a.wait=1;Say(Head(a),"STUNNED",Ice);yield return Beat(.25f);break;
            case "turn":a.dir=-a.dir;Say(Head(a),"SPUN",Ice);yield return Beat(.3f);break;
            case "wait":yield return Beat(.12f);break;
            case "block":Burst(Spot(a.x)+Vector3.up*1.2f,Vector3.up,24,.6f);Say(Head(a),"BLOCKED",Ice);yield return Beat(.3f);break;
            case "aim":a.aim=true;if(me!=null)a.dir=me.x>=a.x?1:-1;yield return Beat(.22f);break;
            case "smash":
                a.aim=false;StartCoroutine(Swing(a,way,.7f,.66f));yield return Beat(.29f);
                Kickup(Spot(b.x),9,1.5f);trauma=Mathf.Max(trauma,.5f);
                break;
            case "lob":a.aim=false;StartCoroutine(Swing(a,way,.2f,.5f));yield return StartCoroutine(Throw(Spot(a.x)+Vector3.up*1.9f,Spot(b.x)+Vector3.up*.4f,2.1f,.5f,Rust));break;
            case "charge":a.aim=false;yield return StartCoroutine(Slide(a,b.x,.16f+.05f*Mathf.Abs(b.x-a.x),0,6));StartCoroutine(Swing(a,a.dir,.4f,.4f));yield return Beat(.12f);break;
            case "yank":case "blow":case "zap":
                a.aim=false;
                for(float t=0;t<.36f;t+=Time.deltaTime)
                {
                    if(b.t=="zap")foreach(int s in new[]{-2,2})Burst(Spot(a.x+s*Random.value)+Vector3.up*Random.Range(.3f,1.6f),Vector3.up,4,.4f);
                    else for(int i=0;i<3;i++){float u=Random.value;Puff(b.t=="blow"?dust:sparks,Vector3.Lerp(Spot(a.x),Spot(b.x),u)+Vector3.up*Random.Range(.5f,1.7f),Vector3.right*a.dir*(b.t=="blow"?6:-7),b.t=="blow"?.9f:.05f,.35f,b.t=="blow"?DustTone:new Color(.5f,.8f,1),.6f);}
                    yield return null;
                }
                break;
            case "mend":a.hp++;Say(Head(a),"+1",Phosphor,44);for(int i=0;i<12;i++)Puff(embers,Head(a)-Vector3.up*Random.value,Vector3.up*.8f+Random.insideUnitSphere*.4f,.08f,.9f,new Color(.3f,1,.6f),1);yield return Beat(.3f);break;
            case "hurt":
            {
                a.hp=Mathf.Max(0,a.hp-b.n);a.jolt=1;a.kick=b.why=="crush"||b.why=="wire"||b.why=="fuel"?0:me!=null&&a!=me?Mathf.Sign(a.x-me.x):-a.dir;
                Strike(a.t,Spot(a.x)+new Vector3(-a.kick*.5f,1.15f,-.25f),Vector3.right*a.kick+Vector3.up*.3f,b.n,b.n>=3);
                if(b.why=="fuel")Say(Head(a)+Vector3.up*.35f,"OUT OF FUEL",Alarm);
                if(b.why=="wire")Say(Head(a)+Vector3.up*.35f,"SHOCKED",Ice);
                yield return Beat(b.n>=3?.36f:.26f);
                break;
            }
            case "fall":yield return StartCoroutine(Slide(a,b.x,.2f));Say(Spot(b.x)+Vector3.up*2.4f,"OVER THE EDGE",Amber);for(float t=0;t<1;t+=Time.deltaTime/.35f){a.lift=-3.4f*t*t;yield return null;}Kickup(Spot(b.x),12,1.8f);break;
            case "dead":
            {
                cast.Remove(b.who);bool lost=b.why=="crush"||b.why=="fall";
                StartCoroutine(Wreckage(a,b.why=="fall"));
                if(b.n>=0)Say(Head(a)+Vector3.up*.2f,lost?"PART LOST":"WON "+Brawl.Parts[b.n].name.ToUpper(),lost?Alarm:Amber,28);
                if(b.why=="crush"&&me!=null&&me.hp<st.max){me.hp++;Say(Head(me),"+1 REPAIR",Phosphor,34);}
                yield return Beat(.42f);
                break;
            }
            case "boom":
            {
                var at=Spot(b.x)+Vector3.up*.9f;trauma=1;lens.flash=new Color(1,.6f,.3f)*.09f;
                Burst(at,Vector3.up,150,1.35f);Kickup(at,16,2.2f);StartCoroutine(Glare(at));
                for(int i=0;i<6;i++)Puff(smoke,at+Random.insideUnitSphere,Vector3.up*1.8f,2.2f,2.4f,SootTone,.6f);
                yield return Beat(.28f);
                break;
            }
            case "crush":StartCoroutine(Drop());yield return Beat(.19f);break;
            case "enter":
            {
                var f=n.Who(b.who);if(f==null)yield break;
                a=Join(b.who,f.k,f.part,b.x,f.hp,f.dir);a.x=b.x-f.dir*2.2f;
                Say(Spot(b.x)+Vector3.up*2.9f,Name(f.k).ToUpper()+" ARRIVES",Alarm);
                yield return StartCoroutine(Slide(a,b.x,.55f));
                break;
            }
        }
    }
    // Crouch and glow, then everything stored goes out along the ground both ways. One soft flash, never a strobe.
    IEnumerator Overdrive(Actor a)
    {
        var at=Spot(a.x);
        for(float t=0;t<1;t+=Time.deltaTime/.7f)
        {
            a.pitch=-10*Ease(t);a.lift=-.1f*Ease(t);a.jolt=.5f*t;
            for(int i=0;i<3;i++){var off=Random.onUnitSphere*2.4f;off.y=Mathf.Abs(off.y);Puff(embers,at+Vector3.up*.8f+off,-off*2.2f,.10f,.42f,new Color(.35f,1,.7f),1);}
            Lamp(4,at+Vector3.up*1.2f,8,new Color(.3f,1,.65f)*5*t);
            yield return null;
        }
        Say(Head(a)+Vector3.up*.3f,"OVERDRIVE",Phosphor,58);
        trauma=1;a.pitch=12;a.lift=0;lens.flash=new Color(.45f,1,.7f)*.08f;Kickup(at,22,2.6f);Burst(at+Vector3.up*.6f,Vector3.up,170,1.5f);
        for(float t=0;t<1;t+=Time.deltaTime/.42f)
        {
            a.pitch=12*(1-t);
            foreach(int s in new[]{-1,1})
            {
                var front=at+Vector3.right*s*9*Ease(t);
                for(int i=0;i<3;i++)Puff(dust,front+new Vector3(0,.3f,Random.Range(-1.3f,1.3f)),new Vector3(s*5,Random.Range(1f,3f),0),1.3f,1.1f,DustTone,.55f);
                Burst(front+Vector3.up*.2f,Vector3.up,6,.8f);
            }
            Lamp(4,at+Vector3.up,10,new Color(.3f,1,.65f)*7*(1-t));
            yield return null;
        }
        a.pitch=0;Lamp(4,Lane,1,Color.clear);
    }
    // A new part drops onto the robot in a shower of sparks.
    int fitting=-1;
    IEnumerator Fit(int slot)
    {
        var bot=hero;var part=bot.GetChild(slot==0?2:slot==1?1:0);var rest=part.localPosition;
        fitting=slot;
        for(float t=0;t<1;t+=Time.deltaTime/.34f)
        {
            if(!part||bot!=hero)yield break;
            part.localPosition=rest+(slot==0?new Vector3(0,.2f,.9f):Vector3.up*(slot==1?.9f:-.12f))*(1-t*t);
            yield return null;
        }
        if(!part||bot!=hero)yield break;
        part.localPosition=rest;fitting=-1;
        Burst(part.position+Vector3.up*(slot==1?.6f:.2f),Vector3.up,60,.8f);trauma=Mathf.Max(trauma,.3f);
    }
}
