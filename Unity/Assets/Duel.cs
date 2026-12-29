using UnityEngine;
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
#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")] static extern void SayMove(string text);
    [DllImport("__Internal")] static extern int ReadingMove();
    [DllImport("__Internal")] static extern void ShareState(string json);
#endif
    bool Reading()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        return voice && ReadingMove()!=0;
#else
        return false;
#endif
    }
    // Mirrors the game state to the page, so browser checks read facts rather than pixels.
    [System.Serializable] class Facts { public string mode; public int hp,rival,charge,cursor,tier,fps; public bool busy,scan; public string[] choices; }
    string shared="";
    void Share()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        string mode=settings?"settings":briefing?"briefing":routes?"routes":bay?"bay":ready?"ready":choosing?"choosing":fight?"fight":"drive";
        string json=JsonUtility.ToJson(new Facts{mode=mode,hp=hp,rival=enemyHp,charge=charge,cursor=cursor,tier=lens.tier,fps=Mathf.RoundToInt(lens.fps),busy=smashing||resolving,scan=scan,choices=Choices()});
        if(json!=shared){shared=json;ShareState(json);}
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
