using System;
using System.IO;
using System.Linq;
using System.Text.Json;

// The game's rules must play every recorded turn exactly as the design does, event by event.
var read=new JsonSerializerOptions{IncludeFields=true,IgnoreReadOnlyProperties=true};
string Text(object o)=>JsonSerializer.Serialize(o,read);
int turns=0,yards=0,fair=0;double slow=0,all=0;
foreach(var line in File.ReadLines(File.Exists("Tests/turns.txt")?"Tests/turns.txt":"turns.txt"))
{
    var t=JsonSerializer.Deserialize<Turn>(line,read);
    void Same(string what,object got,object want){if(Text(got)!=Text(want))throw new Exception($"{what} differs after {turns} turns\n got {Text(got)}\nwant {Text(want)}\n{line}");}
    if(t.parts!=null)
    {
        Same("Parts",Brawl.Parts.Select(p=>new[]{p.id,p.name,p.from,p.does,p.two}),t.parts);
        Same("Kinds",Brawl.Kinds.Select(k=>new[]{k.Key,k.Value.name,k.Value.hp.ToString(),k.Value.bite.ToString(),k.Value.from,k.Value.does}),t.kinds);
        Same("Crews",Brawl.Crews.Select(c=>new[]{c.name,c.cast}),t.crews);
        continue;
    }
    if(t.fair!=null)
    {
        long z=t.seed;var clock=System.Diagnostics.Stopwatch.StartNew();var got=Brawl.Fair(t.n,t.crew,t.bag.ToList(),t.mom,()=>(z=z*48271%2147483647)/2147483647.0);
        slow=Math.Max(slow,clock.Elapsed.TotalMilliseconds);all+=clock.Elapsed.TotalMilliseconds;Same("Fair yard",got,t.fair);fair++;continue;
    }
    if(t.y!=null){long z=t.seed;Same("Yard",Brawl.Draw(t.n,t.crew,()=>(z=z*48271%2147483647)/2147483647.0),t.y);yards++;continue;}
    var opts=Brawl.Options(t.s,t.kit,t.mk);
    Same("Options",opts,t.opts);if(opts.Count<1||opts.Count>5)throw new Exception("Choices: "+opts.Count);
    Same("Danger",t.s.foes.Select(f=>Brawl.Cells(t.s,f)),t.cells);
    string was=Text(t.s);
    var n=Brawl.Act(t.s,t.o,t.kit,t.mk);
    Same("Events",n.log.Select(b=>string.Join(",",b.t,b.who,b.x,b.n,b.why)),t.log);
    Same("Result",n,t.w);
    Same("Ending",Brawl.Over(n)+Brawl.Met(n,t.deal),t.over+t.met);
    var spots=n.foes.Select(f=>f.x).Append(n.hp>0?n.x:-9).ToArray();
    if(spots.Distinct().Count()!=spots.Length)throw new Exception("Two robots in one space\n"+line);
    Brawl.Act(t.s,t.o,t.kit,t.mk,true);
    if(Text(t.s)!=was)throw new Exception("Looking ahead changed the fight");
    turns++;
}
if(turns<1500||yards<500||fair<60)throw new Exception("Too few samples: "+turns+", "+yards);
Console.WriteLine($"{fair} yards proved winnable, {all/fair:0} ms each, slowest {slow:0} ms.");
Console.WriteLine(yards+" yards and "+turns+" turns match the design, event by event.");

class Turn { public string[][] parts,kinds,crews; public int[] kit,mk; public int[][] cells; public Brawl.State s,w; public Brawl.Option[] opts; public Brawl.Option o; public string[] log; public string over; public bool met; public Brawl.Yard y,deal,fair; public int[] bag; public int mom; public long seed; public int n,crew; }
