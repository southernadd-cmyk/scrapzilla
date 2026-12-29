using UnityEngine;
using System.Linq;

public partial class Yard : MonoBehaviour
{
    const string Key="scrapzilla.yard.1";
    Roster data;
    Transform eye, hero, foe;
    Transform[] junk=new Transform[30];
    int[] ours, theirs;
    int cursor, page, target=-1;
    bool fight, choosing, scan=true;
    float next, hit, swing;
    float shownHero, shownRival, barHero, barRival;
    string note="Salvage stronger parts, then beat Compactor to win the cup.";
    Vector3 home=new Vector3(0,0,-24);
    void Start()
    {
        useGUILayout=false;
        data=PlayerPrefs.HasKey(Key)?JsonUtility.FromJson<Roster>(PlayerPrefs.GetString(Key)):new Roster();
        Roster.Names[0]="Hydraulic claw";
        Roster.Names[1]="Truck grille";
        Roster.Names[2]="Six wheels";
        Roster.Names[3]="Excavator";
        Roster.Names[8]="Spider legs";
        Roster.Names[7]="Roll cage";
        scan=PlayerPrefs.GetInt("autoScan",1)==1;
        pace=PlayerPrefs.GetInt("scanPace",0);
        voice=PlayerPrefs.GetInt("readMoves",1)==1;
        BuildYard();
        LoadParts();
        // Put the first upgrade of each class within a short drive of spawn.
        for(int k=0;k<3;k++)
        {
            if(junk[6+k])junk[6+k].position=new Vector3((k-1)*9,0,-14);
            if(junk[9+k])junk[9+k].position=new Vector3(8+k*9,0,-7);
        }
        ResetBots();
        Follow();
        shade.Refresh();
    }
    void Save()
    {
        PlayerPrefs.SetString(Key,JsonUtility.ToJson(data));
        PlayerPrefs.Save();
    }
    void ResetBots()
    {
        if(hero)Destroy(hero.gameObject);
        if(foe)Destroy(foe.gameObject);
        ours=Roster.Fit(data.player);
        theirs=Roster.Fit(data.rival);
        hero=Assemble(ours,false);
        foe=Assemble(theirs,true);
        shade.Track(hero);shade.Track(foe);
        hero.position=home;
        next=Time.time+Delay;
        foe.position=FoeMark;hero.rotation=Quaternion.identity;
        foe.rotation=Quaternion.Euler(0,180,0);
        rules=Bout.For(ours,theirs,data.wins);mood=Bout.MoodOf(data.wins+data.losses);st=rules.Fresh();
        shownHero=barHero=st.h;shownRival=barRival=st.e;
        fight=choosing=false;
        target=-1;
        cursor=page=0;
        Save();
    }
    bool bay=true, routes, ready, briefing;
    float turn;
    string[] lanes={"Tool shed","Body shop","Tyre dump"};
    int Nearest(int slot)=>Enumerable.Range(0,30).Where(i=>junk[i]!=null && i%3==slot)
        .OrderByDescending(i=>Roster.Power(i%9)>Roster.Power(ours[slot])).ThenBy(i=>Vector3.Distance(hero.position,junk[i].position)).DefaultIfEmpty(-1).First();
    string Offer(int slot)
    {
        int i=Nearest(slot);
        return i<0?"Cleared":Roster.Names[i%9]+"    "+Roster.Power(i%9)+(Roster.Power(i%9)>Roster.Power(ours[slot])?"  UP":"");
    }
    string Label(int id)=>id<0?"Spare":Roster.Names[id%10]+" #"+id;
    string[] Choices()
    {
        if(settings)return new[]{scan?"Use 2 switches":"Use 1 switch","Scan "+Delay+"s",voice?"Speech off":"Speech on","Free drive","Back"};
        if(briefing)return new[]{"Start bout","Back to bay"};
        if(routes)return new[]{lanes[0],lanes[1],lanes[2],"Back"};
        if(bay)return new[]{"Salvage run","Enter cup","Rotate 45°","Controls"};
        if(ready)return new[]{"Smash wreck","Leave"};
        if(choosing)return Prizes().Skip(page*3).Take(3).Select(Label)
            .Concat(Prizes().Count>3?new[]{"More"}:new string[0]).ToArray();
        if(fight)return Bout.Moves;
        return new[]{"Routes","Garage","Controls"};
    }
    void Choose(int n)
    {
        if(smashing||resolving)return;
        spoken="";
#if UNITY_WEBGL && !UNITY_EDITOR
        if(voice)SayMove("");
#endif
        if(settings)
        {
            if(n==0)scan=!scan;
            if(n==1)pace=(pace+1)%5;
            if(n==2)voice=!voice;
            if(n==3){bay=false;note="Use Routes for assisted travel";}
            if(n>=3)settings=false;
            PlayerPrefs.SetInt("autoScan",scan?1:0);
            PlayerPrefs.SetInt("scanPace",pace);
            PlayerPrefs.SetInt("readMoves",voice?1:0);
            PlayerPrefs.Save();
            cursor=0;next=Time.time+Delay;return;
        }
        next=Time.time+Delay;
        cursor=0;
        if(briefing)
        {
            briefing=false;turn=0;
            if(n==0)
            {
                hero.position=HeroMark;foe.position=FoeMark;
                hero.rotation=Quaternion.LookRotation(FoeMark-HeroMark);
                foe.rotation=Quaternion.LookRotation(HeroMark-FoeMark);
                bay=false;target=-1;fight=true;
                st=rules.Fresh();round=0;act=-1;Read();
                note="Slip beats smash. Brace beats rush. Strike beats wind up.";
            } 
            return;
        }
        if(routes)
        {
            if(n==3){routes=false;return;}
            int dest=Nearest(n);
            if(dest<0)return;
            routes=bay=false;target=dest;
            note=lanes[n]+"  /  "+Offer(n);
            return;
        }
        if(bay)
        {
            if(n==0)routes=true;
            if(n==1){briefing=true;foe.rotation=Quaternion.identity;}
            if(n==2)turn+=45;
            if(n==3)settings=true;
            return;
        }
        if(ready)
        {
            ready=false;
            if(n==1){target=-1;bay=routes=true;return;}
            StartCoroutine(SmashSequence());
            return;
        }
        if(choosing)
        {
            int index=page*3+n;
            var prizes=Prizes();
            if(index>=prizes.Count){page=(page+1)%((prizes.Count+2)/3);cursor=0;return;}
            int part=prizes[index];
            data.Claim(true,part);
            note="Cup won! Claimed "+Label(part);bay=true;
            ResetBots();
            return;
        }
        if(!fight)
        {
            if(n==2){bay=settings=true;target=-1;return;}
            target=-1;bay=true;routes=n==0;
            return;
        }
        StartCoroutine(Exchange(n));
    }
    void BreakWreck()
    {
        var p=junk[target];
                    Destroy(p.gameObject);
                    junk[target]=null;shade.Refresh();
                    home=new Vector3(0,0,-24);
                    int item=data.Smash(target);
                    int gain=Roster.Power(item)-Roster.Power(ours[Roster.Slot(item)]);
                    note=Roster.Names[item%10]+(gain>0?" fitted  +"+gain+" power":" stored in garage");
                    bay=true;turn=0;
                    ResetBots();
                    hit=Time.time+.85f;
    }
    void Explore()
    {
        int Axis(KeyCode a, KeyCode b) => Input.GetKey(a)||Input.GetKey(b)?1:0;
        var dir=new Vector3(Axis(KeyCode.RightArrow,KeyCode.D)-Axis(KeyCode.LeftArrow,KeyCode.A),
            0,Axis(KeyCode.UpArrow,KeyCode.W)-Axis(KeyCode.DownArrow,KeyCode.S));
        // Steering follows the view, so up always means away from the camera.
        dir=Quaternion.Euler(0,heading,0)*dir;
        if(dir.sqrMagnitude>0)target=-1;
        if(target<0)
        {
            for(int i=0;i<30;i++)if(junk[i] && Vector3.Distance(hero.position,junk[i].position)<2.5f){target=i;break;}
        }
        if(target>=0)
        {
            var goal=junk[target].position;
            dir=goal-hero.position;
            if(dir.magnitude<2.7f)
            {
                if(dir.sqrMagnitude>.01f)hero.forward=dir.normalized;
                ready=true;cursor=0;next=Time.time+Delay;
                note=Roster.Names[target%9]+" inside. Break it open?";
                return;
            }
        }
        if(dir.sqrMagnitude>0)
        {
            hero.rotation=Quaternion.RotateTowards(hero.rotation,Quaternion.LookRotation(dir.normalized),Time.deltaTime*230);
            float travel=Roster.Speed(ours)*Time.deltaTime;
            var pos=hero.position+dir.normalized*(target>=0?Mathf.Min(dir.magnitude,travel):travel);
            hero.position=new Vector3(Mathf.Clamp(pos.x,-31,31),0,Mathf.Clamp(pos.z,-31,31));
        }
    }
    void Update()
    {
        Share();
        if(smashing||resolving)return;
        int count=Choices().Length;
        if(cursor>=count)cursor=0;
        bool step=Input.GetKeyDown(KeyCode.Space);
        bool select=Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.KeypadEnter);
        if(select){Choose(cursor);return;}
        if(step||(scan&&!Reading()&&Time.time>=next))
        {cursor=(cursor+1)%count;next=Time.time+Delay;}
        if(Reading())next=Time.time+Delay;
        if(!fight&&!choosing&&!bay&&!ready)Explore();
        SpeakChoice();
        hero.Find("Tool").localRotation=Quaternion.Euler(-Mathf.Sin(Mathf.Clamp01((hit-Time.time)*2)*Mathf.PI)*78,0,0);
        foe.Find("Tool").localRotation=Quaternion.Euler(0,0,Mathf.Clamp01((swing-Time.time)*3)*130);
        Motion();
        if(fight){Pose();Strain();}
        Breathe();
        Follow();
    }
}
