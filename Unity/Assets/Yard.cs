using UnityEngine;
using System.Linq;

public partial class Yard : MonoBehaviour
{
    const string Key="scrapzilla.yard.1";
    Roster data;
    Transform eye, hero, foe;
    Transform[] junk=new Transform[30];
    int[] ours, theirs;
    int hp, enemyHp, cursor, page, target=-1;
    bool fight, choosing, scan=true;
    float next, hit, strike, guard, swing;
    string note="Break wrecks for parts or enter the north ring.";
    Vector3 home=new Vector3(0,0,-24);
    void Start()
    {
        data=PlayerPrefs.HasKey(Key)?JsonUtility.FromJson<Roster>(PlayerPrefs.GetString(Key)):new Roster();
        BuildYard();
        ResetBots();
        Follow();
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
        hero=Bot(ours,false);
        foe=Bot(theirs,true);
        hero.position=home;
        next=Time.time+1.3f;
        foe.position=new Vector3(0,0,28);
        foe.rotation=Quaternion.Euler(0,180,0);
        hp=Roster.Hull(ours);
        enemyHp=Roster.Hull(theirs);
        fight=choosing=false;
        target=-1;
        cursor=page=0;
        Save();
    }
    void Follow()
    {
        var focus=fight||choosing?(hero.position+foe.position)/2:hero.position;
        eye.position=focus+new Vector3(0,10,-11);
        eye.LookAt(focus+Vector3.up);
    }
    string Label(int id)=>id<0?"Spare":Roster.Names[id%10]+" #"+id;
    string[] Choices()
    {
        if(choosing)return data.rival.Skip(page*3).Take(3).Select(Label)
            .Concat(data.rival.Count>3?new[]{"More"}:new string[0]).ToArray();
        if(fight)return new[]{"Strike","Guard","Dash in"};
        return new[]{"Find scrap","Challenge","Auto scan "+(scan?"off":"on")};
    }
    void Choose(int n)
    {
        next=Time.time+1;
        if(choosing)
        {
            int index=page*3+n;
            if(index>=data.rival.Count){page=(page+1)%((data.rival.Count+2)/3);cursor=0;return;}
            int part=data.rival[index];
            data.Claim(true,part);
            note="Claimed "+Label(part);
            ResetBots();
            return;
        }
        if(!fight)
        {
            if(n==2){scan=!scan;return;}
            if(n==1){target=30;note="Heading to the ring. Winner takes one part.";return;}
            target=Enumerable.Range(0,30).Where(i=>junk[i]!=null)
                .OrderBy(i=>Vector3.Distance(hero.position,junk[i].position)).DefaultIfEmpty(-1).First();
            note=target<0?"Yard cleared. Challenge the Compactor.":"Moving to wreck";
            return;
        }
        if(n==1){guard=Time.time+1.3f;return;}
        if(n==2){hero.position=Vector3.MoveTowards(hero.position,foe.position,Mathf.Max(0,Distance()-2.4f));return;}
        if(Time.time<hit)return;
        if(Distance()>3.6f){note="Too far away. Dash in.";return;}
        hit=Time.time+.85f;
        enemyHp-=Roster.Damage(ours);
        foe.position+=foe.forward*-.55f;
        note="Direct hit!";
        if(enemyHp<=0)
        {
            data.wins++;
            fight=false;
            cursor=0;
            choosing=data.rival.Count>0;
            note=choosing?"Victory! Choose one part.":"Victory! Only spare parts left.";
            if(!choosing)ResetBots();
        }
    }
    float Distance()=>Vector3.Distance(hero.position,foe.position);
    void Battle()
    {
        hero.LookAt(foe);
        foe.LookAt(hero);
        if(Distance()>2.6f)
            foe.position=Vector3.MoveTowards(foe.position,hero.position,Roster.Speed(theirs)*Time.deltaTime);
        if(Time.time>=strike && Distance()<3.2f)
        {
            swing=Time.time+.45f;
            strike=Time.time+2.7f;
            bool blocked=Time.time<guard;
            hp-=blocked?2:Roster.Damage(theirs);
            note=blocked?"Blocked":"Claw hit!";
            if(hp<=0)
            {
                data.losses++;
                int id=data.Pick();
                note=data.Claim(false,id)?"Compactor took "+Label(id):"Defeat. Spares are safe.";
                ResetBots();
            }
        }
    }
    void Explore()
    {
        int Axis(KeyCode a, KeyCode b) => Input.GetKey(a)||Input.GetKey(b)?1:0;
        var dir=new Vector3(Axis(KeyCode.RightArrow,KeyCode.D)-Axis(KeyCode.LeftArrow,KeyCode.A),
            0,Axis(KeyCode.UpArrow,KeyCode.W)-Axis(KeyCode.DownArrow,KeyCode.S));
        if(dir.sqrMagnitude>0)target=-1;
        if(target>=0)
        {
            var goal=target==30?new Vector3(0,0,23):junk[target].position;
            dir=goal-hero.position;
            if(dir.magnitude<(target==30 ? .4f : 2.7f))
            {
                if(target==30)
                {
                    fight=true;
                    strike=Time.time+3;
                    hit=guard=0;
                    note="Fight! Guard before the claw lands.";
                    cursor=0;
                }
                else
                {
                    var p=junk[target];
                    foreach(Transform child in p)
                    {
                        var body=child.gameObject.AddComponent<Rigidbody>();
                        body.linearVelocity=new Vector3(Random.Range(-4f,4f),6,Random.Range(-3f,3f));
                        body.angularVelocity=Random.onUnitSphere*7;
                    }
                    Destroy(p.gameObject,1);
                    junk[target]=null;
                    home=hero.position;
                    note="Recovered "+Label(data.Smash(target));
                    ResetBots();
                    hit=Time.time+.85f;
                }
                target=-1;
                return;
            }
        }
        if(dir.sqrMagnitude>0)
        {
            hero.forward=dir.normalized;
            var pos=hero.position+dir.normalized*Roster.Speed(ours)*Time.deltaTime;
            hero.position=new Vector3(Mathf.Clamp(pos.x,-31,31),0,Mathf.Clamp(pos.z,-31,31));
        }
    }
    void Update()
    {
        int count=Choices().Length;
        if(Input.GetKeyDown(KeyCode.Space))scan=false;
        if(Input.GetKeyDown(KeyCode.Space)||(scan&&Time.time>=next))
        {cursor=(cursor+1)%count;next=Time.time+.8f;}
        if(Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.KeypadEnter))Choose(cursor);
        if(fight)Battle();
        else if(!choosing)Explore();
        hero.Find("Tool").localRotation=Quaternion.Euler(0,0,Mathf.Clamp01((hit-Time.time)*2)*130);
        foe.Find("Tool").localRotation=Quaternion.Euler(0,0,Mathf.Clamp01((swing-Time.time)*3)*130);
        Follow();
    }
    void OnGUI()
    {
        float scale=Mathf.Min(Screen.width/960f,Screen.height/540f);
        GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
        float w=Screen.width/scale,h=Screen.height/scale;
        GUI.skin.box.fontSize=22;
        GUI.skin.button.fontSize=21;
        GUI.Box(new Rect(0,0,w,42),fight?"CRUSHER  "+hp+"      /      COMPACTOR  "+enemyHp+"      /      Incoming in "+Mathf.Max(0,strike-Time.time).ToString("0.0"):
            "BREAKER'S YARD     "+data.wins+" wins     "+data.losses+" losses     "+data.player.Count+" parts");
        GUI.Box(new Rect(0,44,w,39),Label(ours[0])+"     "+Label(ours[1])+"     "+Label(ours[2]));
        GUI.Box(new Rect(0,h-136,w,44),note+"     Space moves   Enter selects");
        var list=Choices();
        float step=w/list.Length;
        for(int i=0;i<list.Length;i++)
        {
            GUI.backgroundColor=i==cursor?Color.yellow:Color.white;
            if(GUI.Button(new Rect(i*step+4,h-88,step-8,80),(i==cursor?"> ":"")+list[i])){Choose(i);break;}
        }
        GUI.backgroundColor=Color.white;
    }
}
