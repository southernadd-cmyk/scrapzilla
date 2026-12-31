using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

// Putting a turn into words, and sharing the game's state with speech and the browser checks.
public partial class Yard
{
    bool resolving;
    string spoken="";
    static string Name(string k)=>Brawl.Kinds[k].name;
    string Meaning(Brawl.Option o)
    {
        var weapon=Brawl.Parts[run.kit[0]];var hull=Brawl.Parts[run.kit[1]];var drive=Brawl.Parts[run.kit[2]];
        switch(o.act)
        {
            case "over":return "Hurls everyone outwards for 2, and nothing can touch you";
            case "drive":return "Move "+Mathf.Abs(o.x-st.x)+(Mathf.Abs(o.x-st.x)==1?" space":" spaces");
            case "brace":return Resting?hull.name+" is resting for "+(st.body-1)+" more, so it blocks 1":hull.does;
            case "punch":return "A plain hit for 2";
            case "push":case "swap":case "leap":return drive.does;
        }
        return weapon.does;
    }
    // What this turn does for you besides damage: progress on the yard's goal, and Momentum.
    string Gain(Brawl.Option o)
    {
        var n=Brawl.Act(st,o,run.kit,Marks);string s="";
        if(n.held>st.held)s+=", holds "+n.held+" of "+Brawl.Hold;
        if(n.crates.Count<st.crates.Count)s+=", takes a crate";
        if(n.mom>st.mom)s+=", +"+(n.mom-st.mom)+" Momentum";
        return s;
    }
    // Exactly what this turn does to everybody: nothing in a yard is left to chance.
    string Result(Brawl.Option o)
    {
        var n=Brawl.Act(st,o,run.kit,Marks);
        var who=new List<int>();var hurt=new Dictionary<int,int>();var gone=new Dictionary<int,string>();
        foreach(var b in n.log)
        {
            if(b.t!="hurt"&&b.t!="dead")continue;
            if(!who.Contains(b.who))who.Add(b.who);
            if(b.t=="hurt"){hurt.TryGetValue(b.who,out int was);hurt[b.who]=was+b.n;}else gone[b.who]=b.why;
        }
        var say=new List<string>();
        foreach(int id in who)
        {
            if(id==Brawl.Me)continue;
            var f=st.Who(id);if(f==null)continue;
            hurt.TryGetValue(id,out int amount);
            string end=gone.TryGetValue(id,out string why)?why=="crush"?" is crushed":why=="fall"?" falls off":f.k=="D"?" explodes":" is wrecked":" takes "+amount;
            say.Add(Name(f.k)+end);
        }
        if(hurt.TryGetValue(Brawl.Me,out int mine))say.Add(n.hp<=0?"you are wrecked":"you take "+mine);
        if(say.Count==0)return "Nobody is hurt this turn";
        string all=string.Join(", ",say);
        return char.ToUpper(all[0])+all.Substring(1);
    }
#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")] static extern void SayMove(string text);
    [DllImport("__Internal")] static extern int ReadingMove();
    [DllImport("__Internal")] static extern void ShareState(string json);
#endif
    bool Reading()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        return ReadingMove()!=0;
#else
        return false;
#endif
    }
    // Mirrors the game state to the page, so browser checks read facts rather than pixels.
    [System.Serializable] class Facts
    {
        public string mode,note,over; public int cursor,tier,fps,turns; public bool busy,scan,parked,paused; public string highlight; public bool calm,big,contrast,speech; public float interval;
        public string[] choices,details; public float[] spots; public int[] kit,mk,bag;
        public Brawl.Yard yard; public Brawl.State fight; public Brawl.Option[] options; public Brawl.Option last;
    }
    float shareAt;int sharedKey;
    void Share()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        int key=(cursor,resolving||smashing,(int)page*4+(parked?1:0)+(paused?2:0)+ownVersion*32,(int)stage,scan,note,st?.turn??0,run.n).GetHashCode();
        if(key==sharedKey&&Time.unscaledTime<shareAt)return;
        sharedKey=key;shareAt=Time.unscaledTime+.5f;
        string mode=comparing>=0?"compare":settings?page.ToString().ToLower():stage.ToString().ToLower();
        bool fighting=stage==Stage.Fight;
        ShareState(JsonUtility.ToJson(new Facts{mode=mode,note=note,cursor=cursor,tier=lens.tier,fps=Mathf.RoundToInt(lens.fps),busy=smashing||resolving||stage==Stage.Drive,scan=scan,parked=parked,paused=paused,highlight=own.highlight,calm=own.reducedMotion,big=own.largeText,contrast=own.highContrast,speech=own.speech,interval=Delay,
            choices=Choices(),details=Enumerable.Range(0,Choices().Length).Select(i=>string.Join(" / ",Detail(i))).ToArray(),spots=spots,kit=run.kit,mk=Marks,bag=run.bag.ToArray(),yard=run.yard,
            fight=st??new Brawl.State(),options=fighting?options.ToArray():new Brawl.Option[0],last=last??new Brawl.Option(),over=st==null?"":Brawl.Over(st),turns=st?.turn??0}));
#endif
    }
    string Situation()
    {
        var list=st.foes.Where(f=>f.k!="D").OrderBy(f=>Mathf.Abs(f.x-st.x)).Select(f=>Name(f.k)+" "+Mathf.Abs(f.x-st.x)+(f.x<st.x?" left":" right")+(f.aim>=0?" about to strike":""));
        return "Your health "+st.hp+". "+(st.fuel<=4?st.fuel>0?"Fuel for "+st.fuel+" turns. ":"Out of fuel. ":"")+(st.goal=="hold"?"Held "+st.held+" of "+Brawl.Hold+", marked space "+(st.x==st.spot?"is yours":Mathf.Abs(st.x-st.spot)+(st.spot<st.x?" left":" right"))+". ":st.goal=="heist"?st.crates.Count+" crates left: "+string.Join(", ",st.crates.Select(c=>c==st.x?"here":Mathf.Abs(c-st.x)+(c<st.x?" left":" right")))+". ":"")+(st.mom>0?"Momentum "+st.mom+" of "+Brawl.Full+". ":"")+string.Join(". ",list)+". ";
    }
    void SpeakChoice()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        // The resting stop tells you how things stand; each choice then says what it does.
        string label=cursor<0?"~":Choices()[cursor];
        if(spoken==label)return;
        string intro=spoken==""?(settings?MenuNote():note+(stage==Stage.Fight?". "+Situation():""))+". ":"";
        if(comparing>=0&&spoken=="")intro=ComparisonSpeech()+" ";
        if(page==Page.Help&&spoken=="")foreach(var g in Guide)intro+=g[0]+": "+g[1]+". ";
        string line=intro+(cursor<0?"":label+". "+string.Join(". ",Detail(cursor)));
        if(line!="")SayMove(line);
        spoken=label;
#endif
    }
}
