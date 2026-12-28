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
    string note="Salvage stronger parts, then beat Compactor to win the cup.";
    Vector3 home=new Vector3(0,0,-24);
    void Start()
    {
        data=PlayerPrefs.HasKey(Key)?JsonUtility.FromJson<Roster>(PlayerPrefs.GetString(Key)):new Roster();
        Roster.Names[0]="Hydraulic claw";
        Roster.Names[1]="Truck grille";
        Roster.Names[2]="Six wheels";
        Roster.Names[3]="Excavator";
        Roster.Names[8]="Spider legs";
        Roster.Names[7]="Roll cage";
        LoadParts();
        BuildYard();
        // Put the first upgrade of each class within a short drive of spawn.
        for(int k=0;k<3;k++)
        {
            if(junk[6+k])junk[6+k].position=new Vector3((k-1)*9,0,-14);
            if(junk[9+k])junk[9+k].position=new Vector3(8+k*9,0,-7);
        }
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
        hero=Assemble(ours,false);
        foe=Assemble(theirs,true);
        hero.position=home;
        next=Time.time+1.3f;
        foe.position=new Vector3(0,0,28);hero.rotation=Quaternion.identity;
        foe.rotation=Quaternion.Euler(0,180,0);
        hp=Roster.Hull(ours);
        enemyHp=Roster.Hull(theirs);
        fight=choosing=false;
        target=-1;
        cursor=page=0;
        Save();
    }
    bool bay=true, routes, ready, briefing;
    int charge;
    float kick,turn;
    string[] lanes={"Tool shed","Body shop","Tyre dump"};
    int Nearest(int slot)=>Enumerable.Range(0,30).Where(i=>junk[i]!=null && i%3==slot)
        .OrderByDescending(i=>Roster.Power(i%9)>Roster.Power(ours[slot])).ThenBy(i=>Vector3.Distance(hero.position,junk[i].position)).DefaultIfEmpty(-1).First();
    string Offer(int slot)
    {
        int i=Nearest(slot);
        return i<0?"Cleared":Roster.Names[i%9]+"    "+Roster.Power(i%9)+(Roster.Power(i%9)>Roster.Power(ours[slot])?"  UP":"");
    }
    void Follow()
    {
        var focus=fight||choosing?(hero.position+foe.position)/2:hero.position;
        if(bay || briefing)
        {
            Transform actor=briefing?foe:hero;
            if(!briefing){hero.rotation=Quaternion.identity;hero.position=home;}
            else foe.rotation=Quaternion.Euler(0,180,0);
            var centre=actor.position+Vector3.up*1.45f;
            eye.position=centre+Quaternion.Euler(0,briefing?204:turn+24,0)*new Vector3(0,2.05f,7.85f);
            eye.LookAt(centre);
            eye.position+=eye.right*1.36f;
            return;
        }
        eye.position=focus+(fight||choosing?new Vector3(8.9f,4.5f,0):new Vector3(0,7,-9))+Random.insideUnitSphere*Mathf.Max(0,kick-Time.time);
        eye.LookAt(focus+Vector3.up);
    }
    string Label(int id)=>id<0?"Spare":Roster.Names[id%10]+" #"+id;
    string[] Choices()
    {
        if(briefing)return new[]{"Start bout","Back to bay"};
        if(routes)return new[]{lanes[0],lanes[1],lanes[2],"Back"};
        if(bay)return new[]{"Salvage run","Enter cup","Rotate 45°","Free drive"};
        if(ready)return new[]{"Smash wreck","Leave"};
        if(choosing)return data.rival.Skip(page*3).Take(3).Select(Label)
            .Concat(data.rival.Count>3?new[]{"More"}:new string[0]).ToArray();
        if(fight)return new[]{charge>=3?"OVERDRIVE":"Strike","Guard","Dash in"};
        return new[]{"Routes","Garage","Auto scan "+(scan?"off":"on")};
    }
    void Choose(int n)
    {
        next=Time.time+1;
        cursor=0;
        if(briefing)
        {
            briefing=false;turn=0;
            if(n==0){hero.position=new Vector3(0,0,20);foe.rotation=Quaternion.Euler(0,180,0);bay=false;target=30;note="Heading to the ring";} 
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
            if(n==3){bay=false;note="Drive with WASD or choose Routes";}
            return;
        }
        if(ready)
        {
            ready=false;
            if(n==1){target=-1;bay=routes=true;return;}
            BreakWreck();
            return;
        }
        if(choosing)
        {
            int index=page*3+n;
            if(index>=data.rival.Count){page=(page+1)%((data.rival.Count+2)/3);cursor=0;return;}
            int part=data.rival[index];
            data.Claim(true,part);
            note="Cup won! Claimed "+Label(part);bay=true;
            ResetBots();
            return;
        }
        if(!fight)
        {
            if(n==2){scan=!scan;return;}
            target=-1;bay=true;routes=n==0;
            return;
        }
        if(n==1){guard=Time.time+1.3f;note="Guard up";return;}
        if(n==2){hero.position=Vector3.MoveTowards(hero.position,foe.position,Mathf.Max(0,Distance()-3.12f));return;}
        if(Time.time<hit)return;
        if(Distance()>3.6f){note="Too far away. Dash in.";return;}
        hit=Time.time+.85f;
        bool heavy=charge>=3;
        enemyHp=Mathf.Max(0,enemyHp-Roster.Damage(ours)*(heavy?3:1));
        charge=heavy?0:charge+1;
        kick=Time.time+(heavy ? .38f:.16f);
        foe.position+=foe.forward*-.35f;
        note=heavy?"Overdrive smash!":"Direct hit!";
        if(enemyHp<=0)
        {
            data.wins++;
            fight=false;
            cursor=0;
            choosing=data.rival.Count>0;
            if(!choosing)bay=true;
            note=choosing?"Victory! Choose one part.":"Victory! Only spare parts left.";
            if(!choosing)ResetBots();
        }
    }
    float Distance()=>Vector3.Distance(hero.position,foe.position);
    void Battle()
    {
        hero.LookAt(foe);
        foe.LookAt(hero);
        if(Distance()>3.15f)
            foe.position=Vector3.MoveTowards(foe.position,hero.position,Roster.Speed(theirs)*Time.deltaTime);
        if(Time.time>=strike && Distance()<3.35f)
        {
            swing=Time.time+.45f;
            kick=Time.time+.2f;
            strike=Time.time+2.7f;
            bool blocked=Time.time<guard;
            if(blocked)charge=3;
            hp-=blocked?2:Roster.Damage(theirs)+Mathf.Min(3,data.wins)*2;
            note=blocked?"Blocked":"Claw hit!";
            if(hp<=0)
            {
                data.losses++;bay=true;
                int id=data.Pick();
                note=data.Claim(false,id)?"Compactor took "+Label(id):"Defeat. Spares are safe.";
                ResetBots();
            }
        }
    }
    void BreakWreck()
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
                    home=new Vector3(0,0,-24);
                    int item=data.Smash(target);
                    int gain=Roster.Power(item)-Roster.Power(ours[Roster.Slot(item)]);
                    note=Roster.Names[item%10]+(gain>0?" fitted  +"+gain+" power":" stored in garage");
                    bay=true;turn=0;kick=Time.time+.2f;
                    ResetBots();
                    hit=Time.time+.85f;
    }
    void Explore()
    {
        int Axis(KeyCode a, KeyCode b) => Input.GetKey(a)||Input.GetKey(b)?1:0;
        var dir=new Vector3(Axis(KeyCode.RightArrow,KeyCode.D)-Axis(KeyCode.LeftArrow,KeyCode.A),
            0,Axis(KeyCode.UpArrow,KeyCode.W)-Axis(KeyCode.DownArrow,KeyCode.S));
        if(dir.sqrMagnitude>0)target=-1;
        if(target<0)
        {
            for(int i=0;i<30;i++)if(junk[i] && Vector3.Distance(hero.position,junk[i].position)<2.5f){target=i;break;}
        }
        if(target>=0)
        {
            var goal=target==30?new Vector3(0,0,23):junk[target].position;
            dir=goal-hero.position;
            if(dir.magnitude<(target==30 ? .4f : 2.7f))
            {
                if(target==30)
                {
                    fight=true;charge=0;
                    strike=Time.time+3;
                    hit=guard=0;
                    note="Fight! Guard before the claw lands.";
                    cursor=0;
                }
                else
                {
                    ready=true;cursor=0;next=Time.time+1;
                    note=Roster.Names[target%9]+" inside. Break it open?";
                    return;;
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
        else if(!choosing&&!bay&&!ready)Explore();
        hero.Find("Tool").localRotation=Quaternion.Euler(-Mathf.Sin(Mathf.Clamp01((hit-Time.time)*2)*Mathf.PI)*78,0,0);
        foe.Find("Tool").localRotation=Quaternion.Euler(0,0,Mathf.Clamp01((swing-Time.time)*3)*130);
        Follow();
    }
}
