using System;
using System.Linq;
static void Check(bool ok){if(!ok) throw new Exception("Salvage regression");}
var r=new Roster();
Check(r.Pick()==12);
int part=r.Smash(6);
Check(part==166 && r.Smash(6)==-1);
Check(r.Pick()==part);
Check(r.Claim(false,part) && !r.Claim(false,part));
Check(Roster.Fit(r.rival)[0]==part);
Check(r.Claim(true,part) && !r.Claim(true,part));
for(int i=0;i<30;i++) r.Smash(i);
while(r.player.Count>0) Check(r.Claim(false,r.Pick()));
Check(r.rival.Distinct().Count()==36 && r.Pick()==-1);
Check(Roster.Damage(Roster.Fit(r.player))>0);
Console.WriteLine("Ownership, rival selection, recovery and fallback passed.");

// Every sample exchange must come out exactly as the design rules say.
int cases=0;
foreach(var line in System.IO.File.ReadLines(System.IO.File.Exists("Tests/clashes.txt")?"Tests/clashes.txt":"clashes.txt"))
{
    var v=line.Split(' ').Select(int.Parse).ToArray();
    var b=new Bout{smash=v[0],rush=v[1],trade=1+v[2],stop=3+v[2],brace=v[3],slip=v[4]};
    var n=b.Clash(new Bout.State{h=v[5],e=v[6],arm=v[7],leg=v[8],heat=v[9],up=v[10],last=v[11]},v[12],v[13]);
    if(!new[]{n.h,n.e,n.arm,n.leg,n.heat,n.up,n.last,n.hit,n.took,n.read?1:0,n.burnt?1:0}.SequenceEqual(v.Skip(14)))throw new Exception("Rules differ: "+line);
    cases++;
}
// Guard the balance: reading the rival must pay, mashing must not.
var rng=new Random(5);
double Wins(int[] mine,int wins,int mood,Func<Bout.State,int[],int> play)
{
    int won=0;const int N=3000;
    for(int g=0;g<N;g++)
    {
        var b=Bout.For(mine,new[]{23,24,25},wins);var s=b.Fresh();
        while(s.h>0&&s.e>0){var t=Bout.Tell(mood,rng.NextDouble());s=b.Clash(s,play(s,t),Bout.Act(t,rng.NextDouble()));}
        if(s.e<=0)won++;
    }
    return 100.0*won/N;
}
int Sensible(Bout.State s,int[] t)=>s.heat>=3?3:new[]{2,1,0}[Array.IndexOf(t,t.Max())];
int[] first={10,11,12},best={16,17,18};
for(int bout=0;bout<4;bout++)
{
    int mood=Bout.MoodOf(bout);
    double sense=Wins(first,bout,mood,Sensible),mash=Wins(first,bout,mood,(s,t)=>rng.Next(4)),kit=Wins(best,bout,mood,Sensible);
    Console.WriteLine($"Bout {bout+1} {Bout.Moods[mood]}: sensible {sense:0}%, mashing {mash:0}%, best parts {kit:0}%, one move {string.Join("/",Enumerable.Range(0,3).Select(m=>Wins(first,bout,mood,(s,t)=>m).ToString("0")))}%");
    Check(sense>mash+30&&mash<45&&kit>=sense);
}
// No set of parts may bring back the one-button win.
foreach(int a in new[]{0,3,6})foreach(int b in new[]{1,4,7})foreach(int c in new[]{2,5,8})
{
    int[] kit={a,b,c};double strike=0;
    for(int bout=0;bout<4;bout++)
    {
        int mood=Bout.MoodOf(bout);double sense=Wins(kit,bout,mood,Sensible),only=Wins(kit,bout,mood,(s,t)=>0);
        strike=Math.Max(strike,only);
        if(sense<65||only>sense-25)throw new Exception($"Kit {a},{b},{c} bout {bout+1}: sensible {sense:0}%, only Strike {only:0}%");
    }
}
Console.WriteLine(cases+" exchanges match the design.");
