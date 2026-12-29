using System;

// The fight's rules, free of graphics. Design/rules.mjs is the same thing for the balance tests.
[Serializable]
public class Bout
{
    public const int Strike=0, Brace=1, Slip=2, Vent=3, Smash=0, Rush=1, Wind=2;
    public static readonly string[] Moves={"Strike","Brace","Slip","Vent"}, Acts={"Smash","Rush","Wind up"}, Moods={"Bruiser","Ripper","Schemer"},
        Habits={"loves a big smash","is fast and impatient","mixes everything up"};
    // Chances in tenths of a smash, a rush and a wind-up. The rival always shows exactly two.
    public static readonly int[][] Tells={new[]{7,3,0},new[]{7,0,3},new[]{3,7,0},new[]{0,7,3},new[]{3,0,7},new[]{0,3,7},new[]{5,5,0}};
    static readonly int[][] Mood={new[]{4,3,1,0,3,0,1},new[]{1,0,4,3,0,2,2},new[]{2,2,2,2,2,2,3}};
    public const int Hot=2, Again=2, Burn=4, Limit=4;
    public int hull=12, foe=14, smash=4, boost=4, rush=2, trade=1, stop=3, brace=3, slip=2, chip=1;
    public struct State { public int h,e,arm,leg,heat,up,last,hit,took; public bool read,burnt; }
    public State Fresh()=>new State{h=hull,e=foe,arm=3,leg=3,last=3};
    public State Clash(State s,int m,int r)
    {
        var n=s;n.hit=0;n.read=n.burnt=false;n.last=m;
        int hot=s.heat>=2?Hot:0;
        int into=r==Smash?(s.arm>0?smash:smash-2)+(s.up>0?boost:0):r==Rush?(s.leg>0?rush:rush-1)+(s.up>0?1:0):0;
        n.took=into;
        if(m==Strike){n.hit=(r==Wind?stop:trade)+hot;n.read=r==Wind;}
        else if(m==Brace)
        {
            if(r==Rush){n.hit=brace+hot;n.took=0;n.arm=Math.Max(0,s.arm-1-hot);n.read=true;}
            else n.took=Math.Max(0,into-2);
        }
        else if(m==Slip)
        {
            if(r==Smash){n.hit=slip+hot;n.took=0;n.leg=Math.Max(0,s.leg-1-hot);n.read=true;}
            else n.hit=r==Wind?chip:0;
        }
        if(m==Vent){n.heat=0;n.took=Math.Max(0,into-1);}
        else n.heat+=s.last==m?Again:1;
        n.up=r==Wind&&m!=Strike?1:0;
        if(n.heat>=Limit){n.burnt=true;n.heat=1;n.took+=Burn;}
        n.e=Math.Max(0,s.e-n.hit);
        if(n.e==0)n.took=0;
        n.h=Math.Max(0,s.h-n.took);
        return n;
    }
    static int Draw(int[] weights,double roll)
    {
        int sum=0;foreach(int w in weights)sum+=w;
        double x=roll*sum;
        for(int i=0;i<weights.Length;i++){x-=weights[i];if(x<0)return i;}
        for(int i=weights.Length-1;i>0;i--)if(weights[i]>0)return i;
        return 0;
    }
    public static int[] Tell(int mood,double roll)=>Tells[Draw(Mood[mood],roll)];
    public static int Act(int[] tell,double roll)=>Draw(tell,roll);
    // Better parts sharpen the move they belong to. The rival toughens up as you win and as you gear up.
    // A weapon improves the interrupt only: when it improved every hit, mashing Strike won.
    public static Bout For(int[] mine,int[] theirs,int wins)
    {
        int a=Roster.Power(mine[0]),b=Roster.Power(mine[1]),c=Roster.Power(mine[2]),x=Roster.Power(theirs[0]),y=Roster.Power(theirs[1]),z=Roster.Power(theirs[2]);
        int up=Math.Max(0,(a-7)/2);
        return new Bout{
            hull=b==0?10:12+(b-5)/3,foe=Math.Min(20,10+2*wins)+(y-10)/3+Math.Max(0,(a+b+c-20)/4),
            smash=4+Math.Max(0,(x-6)/3),rush=2+Math.Max(0,(z-4)/4),
            trade=1,stop=3+up,brace=3+Math.Max(0,(b-5)/4),slip=2+Math.Max(0,(c-8)/2)};
    }
    // Learn its habits in order, then face the unpredictable one.
    public static int MoodOf(int bouts)=>Math.Min(2,bouts%4);
}
