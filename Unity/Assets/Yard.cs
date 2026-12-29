using UnityEngine;
using System.Collections.Generic;
using System.Linq;

// The run: break a wreck, fit your gear, fight five yards, choosing the road between each.
public partial class Yard : MonoBehaviour
{
    const string Key="scrapzilla.yard.2";
    enum Stage { Wreck, Garage, Road, Lost, Champion, Drive, Fight }
    [System.Serializable] class Run
    {
        public int stage,n=1,wins,losses;
        public List<int> bag=new List<int>(),finds=new List<int>();
        public int[] kit;
        public Brawl.Yard yard;
        public List<Brawl.Yard> roads=new List<Brawl.Yard>();
    }
    Run run;
    Stage stage;
    Transform eye, hero;
    readonly Transform[] junk=new Transform[30];
    int cursor, target=-1;
    bool scan=true;
    float next, turn;
    string note="";
    static readonly Vector3 home=new Vector3(0,0,-24);
    static readonly string[] Slots={"Weapon","Hull","Drive"};

    void Start()
    {
        useGUILayout=false;
        scan=PlayerPrefs.GetInt("autoScan",1)==1;
        pace=PlayerPrefs.GetInt("scanPace",0);
        voice=PlayerPrefs.GetInt("readMoves",1)==1;
        BuildYard();
        LoadParts();
        BuildLane();
        if(PlayerPrefs.HasKey(Key))run=JsonUtility.FromJson<Run>(PlayerPrefs.GetString(Key));
        if(run==null||run.kit==null||run.kit.Length!=3||run.yard==null||run.yard.kinds.Count==0)Fresh();
        else{stage=(Stage)run.stage;note=stage==Stage.Garage?"Welcome back. Fit your gear for yard "+run.n+".":"Welcome back.";}
        Refit();
        Follow();
        shade.Refresh();
    }
    void Save()
    {
        run.stage=(int)stage;
        PlayerPrefs.SetString(Key,JsonUtility.ToJson(run));
        PlayerPrefs.Save();
    }
    static double Roll()=>Mathf.Min(Random.value,.999999f);
    static int Dice(int n)=>(int)(Roll()*n);
    void Fresh()
    {
        run=new Run{bag=new List<int>(Brawl.Start),kit=Brawl.Start,yard=Brawl.Draw(1,Dice(4),Roll),wins=run?.wins??0,losses=run?.losses??0};
        // One wreck of each kind, never something already fitted.
        for(int k=0;k<3;k++)
        {
            var pool=Enumerable.Range(0,Brawl.Parts.Length).Where(i=>Brawl.Parts[i].slot==k&&!run.bag.Contains(i)).ToArray();
            run.finds.Add(pool[Dice(pool.Length)]);
        }
        for(int i=6;i<9;i++)if(!junk[i])Wreck(i);
        shade.Refresh();
        stage=Stage.Wreck;note="Three wrecks, one part each. Pick the one to break open.";
        Refit();Save();
    }
    int Mk(int part)=>run.bag.Count(p=>p==part)>1?2:1;
    int[] Marks=>run.kit.Select(Mk).ToArray();
    int[] Owned(int slot)=>run.bag.Distinct().Where(p=>Brawl.Parts[p].slot==slot).OrderBy(p=>p).ToArray();
    string Title(int part)=>Brawl.Parts[part].name+(Mk(part)>1?" Mk 2":"");
    void Refit()
    {
        if(hero)Destroy(hero.gameObject);
        fitting=-1;
        hero=Rig(run.kit,.8f);
        shade.Track(hero);
        hero.position=home;hero.rotation=Quaternion.identity;previous=home;
        Rewind();
    }
    void Rewind(){cursor=0;next=Time.time+Delay;spoken="";}
    bool Bay=>stage<Stage.Drive;

    static readonly Dictionary<string,string> Acts=new Dictionary<string,string>{{"drive","Drive"},{"knock","Knock"},{"cut","Cut"},{"burn","Burn"},{"spin","Spin"},{"stun","Stun"},{"stab","Stab"},{"punch","Punch"},
        {"throw","Throw"},{"push","Push"},{"swap","Swap"},{"leap","Leap"},{"hook","Hook"},{"pull","Pull"},{"spear","Spear"},
        {"grille","Brace"},{"boiler","Blast"},{"cage","Brace"},{"washer","Spin both"},{"telly","Dazzle"},{"fridge","Freeze"},{"toaster","Repair"},{"battery","Charge"},{"vacuum","Suck in"}};
    string Verb(Brawl.Option o)=>o.d!=0?Acts[o.act]:Resting?"Wait":Acts[Brawl.Parts[run.kit[1]].id];
    bool Resting=>st.body>1&&(Brawl.Parts[run.kit[1]].id=="cage"||Brawl.Parts[run.kit[1]].id=="telly");
    string[] Choices()
    {
        if(settings)return new[]{scan?"Use 2 switches":"Use 1 switch","Scan "+Delay+"s",voice?"Speech off":"Speech on","New run","Back"};
        switch(stage)
        {
            case Stage.Wreck:return run.finds.Select(p=>Brawl.Parts[p].name).Append("Controls").ToArray();
            case Stage.Garage:return new[]{Slots[0],Slots[1],Slots[2],"Start yard","Controls"};
            case Stage.Road:return new[]{"Left road","Right road","Controls"};
            case Stage.Lost:return new[]{"Try again","New run","Controls"};
            case Stage.Champion:return new[]{"New run","Controls"};
            case Stage.Fight:return options.Select(o=>Verb(o)+(o.d<0?" left":o.d>0?" right":"")).ToArray();
        }
        return new[]{"Driving"};
    }
    // What the highlighted choice means, in one or two short lines.
    string[] Detail(int n)
    {
        if(settings||stage==Stage.Drive)return new[]{""};
        if(stage==Stage.Wreck&&n<3)return new[]{Brawl.Parts[run.finds[n]].does};
        if(stage==Stage.Garage&&n<3)
        {
            int p=run.kit[n],spare=Owned(n).Length-1;
            return new[]{Title(p),spare>0?spare+(spare==1?" other to try":" others to try"):"No others yet"};
        }
        if(stage==Stage.Garage&&n==3)return new[]{"Yard "+run.n+" of "+Brawl.Yards,Brawl.Crews[run.yard.crew].name};
        if(stage==Stage.Road&&n<2)return new[]{Brawl.Crews[run.roads[n].crew].name};
        if(stage==Stage.Fight)return new[]{Meaning(options[n]),Result(options[n])};
        return new[]{""};
    }
    void Choose(int n)
    {
        if(smashing||resolving||n>=Choices().Length)return;
        string pick=Choices()[n];
#if UNITY_WEBGL && !UNITY_EDITOR
        if(voice)SayMove("");
#endif
        if(settings)
        {
            if(n==0)scan=!scan;
            if(n==1)pace=(pace+1)%5;
            if(n==2)voice=!voice;
            if(n>=3)settings=false;
            PlayerPrefs.SetInt("autoScan",scan?1:0);
            PlayerPrefs.SetInt("scanPace",pace);
            PlayerPrefs.SetInt("readMoves",voice?1:0);
            PlayerPrefs.Save();
            Rewind();
            if(n==3)Fresh();
            return;
        }
        if(pick=="Controls"){settings=true;Rewind();return;}
        if(pick=="New run"){Fresh();return;}
        switch(stage)
        {
            case Stage.Wreck:
                target=6+n;stage=Stage.Drive;note="Driving to the wreck";Rewind();
                return;
            case Stage.Garage:
                if(n==3){Rewind();Enter();return;}
                var have=Owned(n);int now=System.Array.IndexOf(have,run.kit[n]);
                run.kit[n]=have[(now+1)%have.Length];
                note=have.Length>1?Title(run.kit[n])+" fitted. "+Brawl.Parts[run.kit[n]].does+".":"That's your only "+Slots[n].ToLower()+". Wreck rivals to win more.";
                Refit();cursor=n;Save();
                if(have.Length>1)StartCoroutine(Fit(n));
                return;
            case Stage.Road:
                run.yard=run.roads[n];run.roads.Clear();stage=Stage.Garage;
                note="Fit your gear for the "+Brawl.Crews[run.yard.crew].name+".";
                Rewind();Save();
                return;
            case Stage.Lost:
                stage=Stage.Garage;note="Same yard, same rivals. Try different gear.";
                Rewind();Save();
                return;
            case Stage.Fight:
                cursor=n;StartCoroutine(Turn(options[n]));
                return;
        }
    }
    void BreakWreck()
    {
        int part=run.finds[target-6];
        Destroy(junk[target].gameObject);junk[target]=null;shade.Refresh();target=-1;
        run.bag.Add(part);run.kit[Brawl.Parts[part].slot]=part;
        stage=Stage.Garage;turn=0;
        note=Brawl.Parts[part].name+" fitted. "+Brawl.Parts[part].does+".";
        Refit();Save();
        StartCoroutine(Fit(Brawl.Parts[part].slot));
    }
    // After a yard: bank the parts, settle the contract, open the next two roads.
    void Finish()
    {
        bool won=Brawl.Over(st)=="won";
        ClearLane();
        if(!won)
        {
            run.losses++;stage=Stage.Lost;
            note="Wrecked in yard "+run.n+". You keep your gear.";
            Refit();Save();return;
        }
        run.wins++;run.bag.AddRange(st.got);
        string gained=st.got.Count==0?"No parts won":"Won "+string.Join(", ",st.got.Select(p=>Brawl.Parts[p].name));
        if(Brawl.Met(st,run.yard)){int extra=Dice(Brawl.Parts.Length);run.bag.Add(extra);gained+=". Contract bonus: "+Brawl.Parts[extra].name;}
        note=gained+".";
        if(run.n>=Brawl.Yards){stage=Stage.Champion;note="Five yards cleared. The breaker's yard is yours!";}
        else
        {
            run.n++;stage=Stage.Road;run.roads.Clear();
            int crews=run.n<3?4:Brawl.Crews.Length,a=Dice(crews),b=(a+1+Dice(crews-1))%crews;
            run.roads.Add(Brawl.Draw(run.n,a,Roll));run.roads.Add(Brawl.Draw(run.n,b,Roll));
        }
        Refit();Save();
    }
    void Approach()
    {
        var goal=junk[target].position;var dir=goal-hero.position;
        if(dir.magnitude<2.7f){hero.forward=dir.normalized;StartCoroutine(SmashSequence());return;}
        hero.rotation=Quaternion.RotateTowards(hero.rotation,Quaternion.LookRotation(dir.normalized),Time.deltaTime*230);
        hero.position+=dir.normalized*Mathf.Min(dir.magnitude,5.4f*Time.deltaTime);
    }
    void Update()
    {
        Share();
        if(smashing)return;
        if(!resolving&&stage!=Stage.Drive)
        {
            int count=Choices().Length;
            if(cursor>=count)cursor=0;
            if(Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.KeypadEnter)){Choose(cursor);return;}
            if(Input.GetKeyDown(KeyCode.Space)||(scan&&!Reading()&&Time.time>=next)){cursor=(cursor+1)%count;next=Time.time+Delay;}
            if(Reading())next=Time.time+Delay;
            SpeakChoice();
        }
        if(stage==Stage.Drive)Approach();
        if(smashing)return;
        if(stage==Stage.Fight)Idle();else Motion();
        Breathe();
        Follow();
    }
}
