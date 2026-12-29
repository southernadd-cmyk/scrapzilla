using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

public partial class Yard
{
    int pace;
    bool resolving, settings, voice;
    string spoken="";
    float Delay=>new[]{1.5f,2f,3f,4f,1f}[pace];
    // "Smash 7 in 10, Rush 3 in 10", likeliest first.
    IEnumerable<int> Likely()=>Enumerable.Range(0,3).Where(r=>tell[r]>0).OrderByDescending(r=>tell[r]);
    string Odds=>string.Join(", ",Likely().Select(r=>Bout.Acts[r]+" "+tell[r]+" in 10"));
    // What each answer would do against each thing the rival may try.
    List<string> Outcomes(int m,out bool burns)
    {
        burns=false;var list=new List<string>();
        foreach(int r in Likely())
        {
            var n=rules.Clash(st,m,r);burns|=n.burnt;
            list.Add(Bout.Acts[r]+": deal "+n.hit+", take "+n.took);
        }
        return list;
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
    [System.Serializable] class Facts { public string mode; public int hp,rival,heat,up,arm,leg,last,act,round,mood,cursor,tier,fps; public bool busy,scan; public string[] choices; public int[] tell,power; }
    string shared="";
    void Share()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        string mode=settings?"settings":briefing?"briefing":routes?"routes":bay?"bay":ready?"ready":choosing?"choosing":fight?"fight":"drive";
        string json=JsonUtility.ToJson(new Facts{mode=mode,hp=st.h,rival=st.e,heat=st.heat,up=st.up,arm=st.arm,leg=st.leg,last=st.last,act=act,round=round,mood=mood,tell=tell,power=new[]{rules.smash,rules.rush,rules.trade,rules.stop,rules.brace,rules.slip},cursor=cursor,tier=lens.tier,fps=Mathf.RoundToInt(lens.fps),busy=smashing||resolving,scan=scan,choices=Choices()});
        if(json!=shared){shared=json;ShareState(json);}
#endif
    }
    void SpeakChoice()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        string label=Choices()[cursor];
        if(voice && spoken!=label)
        {
            string detail=fight?string.Join(". ",Outcomes(cursor,out bool burns))+(burns?". Overheats":"")+(cursor==Bout.Vent?". Cools you":""):routes&&cursor<3?Offer(cursor):"";
            string intro=spoken==""?(fight?note+" Rival: "+Odds+". Your health "+st.h+". Rival health "+st.e+". Heat "+st.heat+". ":note+". "):"";
            SayMove(intro+label+" "+detail);
            spoken=label;
        }
#endif
    }
}
