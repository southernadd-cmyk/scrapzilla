using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

public partial class Yard
{
    int round, pace;
    bool spent, recovering, resolving, settings, voice;
    string spoken="";
    float Delay=>new[]{1.5f,2f,3f,4f,1f}[pace];
    int Threat=>new[]{1,0,2,0}[round%4];
    int Incoming=>new[]{20,35,48}[Threat]+Mathf.Max(0,Roster.Damage(theirs)-15);
    string Forecast=>new[]{"Quick strike","Charge","Power smash"}[Threat]+"  •  "+Incoming+" damage";
    struct Move
    {
        public string name;
        public int damage, gain;
        public bool safe;
        public Move(string label,int dmg,int delta,bool block=false)
        {name=label;damage=dmg;gain=delta;safe=block;chargeFull=false;}
        public string Detail=>damage+" dmg"+(safe?" / safe":"")+(gain>0?(chargeFull?" / full":" / +1 power"):gain<0?" / "+gain+" power":"");
        public bool chargeFull;
    }
    List<Move> Moves()
    {
        var m=new List<Move>();
        if(charge==3)m.Add(new Move("Overdrive",58,-3,true));
        m.Add(new Move(ours[0]<0?"Jab":Roster.Names[ours[0]%10],ours[0]<0?16:ours[0]%10==6?25:ours[0]%10==3?23:22,1));
        if(charge>0)m.Add(new Move("Drum hammer",37,-1));
        if(!recovering)m.Add(new Move(Threat==0?"Dodge":"Dodge & counter",Threat==1?26:Threat==2?15:0,1,true));
        if(!spent)m.Add(new Move("Throw oil drum",31,0,true));
        for(int i=0;i<m.Count;i++){var a=m[i];a.chargeFull=charge==3;m[i]=a;}
        return m;
    }
    IEnumerator Exchange(Move move)
    {
        resolving=true;
        bool evade=move.name.StartsWith("Dodge");
        bool toss=move.name=="Throw oil drum";
        int hurt=move.safe||move.damage>=enemyHp?0:Incoming;
        note=move.name;
        var a=hero.position;var b=foe.position;
        Transform drum=null;
        if(toss)
        {
            drum=Drum(null,Rust,0,0,0,.8f,1.1f);
            for(int i=-1;i<=1;i++)Drum(drum,Yellow,0,i*.68f,0,1.05f,.10f);
        }
        var hand=modules!=null && (toss||move.gain<0)?hero.GetChild(3):hero.Find("Tool");
        float start=Time.time;
        bool landed=false;
        while(Time.time-start<1.45f)
        {
            float t=(Time.time-start)/1.45f;
            float lunge=Mathf.Sin(Mathf.PI*Mathf.Clamp01(t*2));
            float reply=Mathf.Sin(Mathf.PI*Mathf.Clamp01((t-.5f)*2));
            hero.position=a+(evade?Vector3.right*1.5f*Mathf.Sin(t*Mathf.PI):Vector3.forward*lunge*(toss?0:1.2f))-Vector3.forward*(hurt>0?reply*.45f:0);
            foe.position=b+Vector3.forward*(lunge*.35f-(move.damage<enemyHp?reply:0));
            hand.localRotation=Quaternion.Euler(-80*lunge,0,0);
            foe.Find("Tool").localRotation=Quaternion.Euler(-70*reply,0,0);
            if(drum)
            {
                drum.position=Vector3.Lerp(a,b,t*2)+Vector3.up*(1.5f+lunge*1.8f);
                drum.rotation=Quaternion.Euler(t*720,0,0);
            }
            if(t>=.45f&&!landed)
            {
                landed=true; kick=Time.time+.14f;
                if(drum)Destroy(drum.gameObject);
                note=move.damage+" dealt   /   "+(hurt==0?"No damage taken":hurt+" taken");
            }
            Follow();
            yield return null;
        }
        if(drum)Destroy(drum.gameObject);
        hero.position=a;foe.position=b;
        hand.localRotation=foe.Find("Tool").localRotation=Quaternion.identity;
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
#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")] static extern void SayMove(string text);
    [DllImport("__Internal")] static extern int ReadingMove();
#endif
    bool Reading()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        return voice && ReadingMove()!=0;
#else
        return false;
#endif
    }
    void SpeakChoice()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        string label=Choices()[cursor];
        if(voice && spoken!=label)
        {
            string detail=fight?Moves()[cursor].Detail:routes&&cursor<3?Offer(cursor):"";
            string intro=spoken==""?(fight?"Compactor. "+Forecast+". Your health "+hp+". Rival health "+enemyHp+". Power "+charge+". ":note+". "):"";
            SayMove(intro+label+" "+detail);
            spoken=label;
        }
#endif
    }
}
