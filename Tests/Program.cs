using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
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
// An opening comparison must not equip, spend Momentum or change the yard.
{
    int Part(string id)=>Array.FindIndex(Brawl.Parts,p=>p.id==id);
    var kit=Brawl.Start;
    var bag=Enumerable.Range(0,Brawl.Parts.Length).ToList();
    bag.Add(Part("cage"));bag.Add(Part("saw"));
    var y=new Brawl.Yard{n=1,goal="heist",kinds={"B"},at={3},loot={1},crates={0,5,8}};
    var before=Text(new{kit,bag,y});
    Brawl.Preview Try(string id)=>Brawl.PreviewPart(y,kit,bag,0,Part(id));
    var wheels=Try("wheels");var skis=Try("skis");
    if(wheels.move!=2||skis.move!=1||wheels.objective||!skis.objective||!Brawl.Compare(y,wheels,skis).Contains("crate"))throw new Exception("First crate preview");
    if(Try("saw").damage!=4||Try("cage").health!=5||wheels.health!=4)throw new Exception("Mk 2 comparison");
    foreach(int part in bag.Distinct())
        foreach(int momentum in new[]{0,Brawl.Full})
        {
            var preview=Brawl.PreviewPart(y,kit,bag,momentum,part);
            if(preview.part!=part||preview.health<4||preview.damage<0||preview.move>=Brawl.N)throw new Exception("Invalid preview");
        }
    if(before!=Text(new{kit,bag,y}))throw new Exception("Comparison changed the run");
    y.goal="hold";y.spot=5;
    if(!Brawl.Compare(y,Try("wheels"),Try("skis")).Contains("hold"))throw new Exception("Hold comparison");
    y.goal="boss";
    if(!Brawl.Compare(y,Try("claw"),Try("saw")).Contains("Compactor"))throw new Exception("Boss advice");
    Console.WriteLine("All 27 parts compared at empty and full Momentum.");
}

// Force every ordinary draw to fail, including the last softened one.
foreach(int stage in Enumerable.Range(1,Brawl.Yards))
foreach(var inventory in new[]{Brawl.Start,new[]{3,3,9,26},new[]{0,16,18}})
{
    var rng=new Random(71+stage);
    int rejected=0;
    var owned=inventory.ToList();
    var reserve=Brawl.Generate(stage,0,owned,5,rng.NextDouble,candidate=>{rejected++;return false;});
    var gear=reserve.key.ToArray();
    if(rejected!=60||gear.Length!=3||!gear.All(owned.Contains))throw new Exception("Unverified fallback");
    if(stage==Brawl.Yards&&(reserve.goal!="boss"||!reserve.next.SequenceEqual(new[]{"K"})))throw new Exception("Missing Compactor");
    foreach(int start in new[]{0,5})
        if(!Brawl.Solve(reserve,gear,Brawl.Marks(gear,owned),start))throw new Exception("Unwinnable fallback");
}
// Whatever you own, every yard on offer can be won, dooms none of your gear, and the last one always has its boss.
{
    var dice=new Random(7);var clock=System.Diagnostics.Stopwatch.StartNew();int many=0,eased=0;int Some(int slot){int p;do p=dice.Next(Brawl.Parts.Length);while(Brawl.Parts[p].slot!=slot);return p;}
    while(clock.Elapsed.TotalSeconds<20)
    {
        int n=many%2==0?5:2+dice.Next(3);var bag=new List<int>{Some(0),Some(1),Some(2)};for(int i=dice.Next(6);i>0;i--)bag.Add(dice.Next(Brawl.Parts.Length));
        int mom=dice.Next(6);var y=Brawl.Fair(n,dice.Next(n<3?4:8),bag,mom,dice.NextDouble);many++;if(y.eased>0)eased++;string where=$" (yard {n}, parts {string.Join(",",bag)})";
        if(y.key.Count!=3)throw new Exception("A yard was never proved winnable"+where);
        if(n==5&&(y.goal!="boss"||!y.next.Contains("K")))throw new Exception("The last yard lost its boss"+where);
        foreach(int m in new[]{0,mom})
        {
            var key=y.key.ToArray();if(!Brawl.Solve(y,key,Brawl.Marks(key,bag),m))throw new Exception("The proven gear does not win"+where);
            foreach(var k in Brawl.Kits(bag,dice.NextDouble,int.MaxValue))if(Brawl.Doomed(Brawl.Begin(y,k,Brawl.Marks(k,bag),m),k,Brawl.Marks(k,bag)))throw new Exception("Some gear is doomed from the start"+where);
        }
    }
    if(many<300)throw new Exception("Too few yards checked: "+many);
    Console.WriteLine($"{many} more yards checked for any gear, {eased} of them eased.");
}
Console.WriteLine($"{fair} yards proved winnable, {all/fair:0} ms each, slowest {slow:0} ms.");
Console.WriteLine(yards+" yards and "+turns+" turns match the design, event by event.");

// Read-only narration is exercised with the actual rules state, including
// zero Momentum, full fuel, crusher countdown, contract status and reinforcements.
{
    void Has(string actual,string expected){if(!actual.Contains(expected))throw new Exception("Missing '"+expected+"' in "+actual);}
    void Clean(string s){if(s.StartsWith(".")||s.Contains("..")||s.Contains(". .")||s.EndsWith(" "))throw new Exception("Bad speech: "+s);}
    var kit=Brawl.Start;
    var yard=new Brawl.Yard{n=1,deal="scrap",press=3,kinds={"B"},at={2},loot={0},next={"R","S"}};
    var s=Brawl.Begin(yard,kit,new[]{1,1,1});
    var unchanged=Text(s);
    string first=YardWords.Situation(s,yard,kit);Clean(first);
    if(Text(s)!=unchanged)throw new Exception("Narration changed the rules state");
    Has(first,"Your health 4 of 4");Has(first,"Fuel for "+s.fuel+" turns");Has(first,"Momentum 0 of 5");
    Has(first,"Crusher 1 left: slams in 4 turns");Has(first,"2 more coming: Ripper, Shield");
    Has(first,"Bonus part: Lose 2 rivals to the yard, 0 of 2. Condition not met");Has(first,"Bruiser 2 left");
    Has(first,"All parts ready");
    s.fuel=1;s.slam=1;s.mom=5;s.fell=2;s.next.Clear();s.arm=3;s.charge=2;
    string later=YardWords.Situation(s,yard,kit);Clean(later);
    Has(later,"Fuel for 1 turn.");Has(later,"Crusher 1 left: slams this turn");Has(later,"Momentum 5 of 5, Overdrive ready");
    Has(later,"No more rivals coming");Has(later,"2 of 2. Condition met if you clear the yard");
    Has(later,"ready in 2");Has(later,"Next hit +2");
    s.fuel=0;s.goal="hold";s.spot=s.x;s.held=3;s.press=-1;s.foes.Clear();
    string held=YardWords.Situation(s,yard,kit);Clean(held);
    Has(held,"Out of fuel: lose 1 health a turn");Has(held,"Held 3 of 5, marked space is yours");
    if(held.Contains("Crusher"))throw new Exception("Announced nonexistent crusher");
    yard.deal="clean";s.lost=3;Has(YardWords.Situation(s,yard,kit),"3 of 2 taken. Condition not met");
    yard.deal="fast";Has(YardWords.Situation(s,yard,kit),"Finish within "+Brawl.Limit(yard)+" turns");
    yard.deal="traitor";s.mates=1;Has(YardWords.Situation(s,yard,kit),"Make rivals wreck 2 of their own, 1 of 2");
    s.goal="heist";s.crates.Add(6);Has(YardWords.Situation(s,yard,kit),"1 crate left: 2 right");
    if(YardWords.Sentences("",". ", "Wreck every rival.", "Magnet fitted.", "Drags any far rival 2 spaces closer.")!="Wreck every rival. Magnet fitted. Drags any far rival 2 spaces closer.")throw new Exception("Sentence joining");
    if(YardWords.Sentences("Five yards cleared!", "Bonus part won: Magnet.", "")!="Five yards cleared! Bonus part won: Magnet.")throw new Exception("Sentence punctuation");
    if(YardWords.ChoiceLabel("Drive",-1)!="Drive left"||YardWords.ChoiceLabel("Pull",1)!="Pull right"||YardWords.ChoiceLabel("Brace",0)!="Brace")throw new Exception("Directional label");
    Console.WriteLine("PASS HUD and announcement wording for actual yard state.");
}

// Records only accepted inventory; duplicates from separate runs never make Mk 2.
{
    var book=new PartBook();var kit=Brawl.Start.ToList();
    if(!book.Remember(kit)||book.Found!=3||book.Upgraded!=0||book.Remember(kit))throw new Exception("Starting collection");
    int part=Enumerable.Range(0,Brawl.Parts.Length).First(p=>!kit.Contains(p));
    var bag=kit.Append(part).ToList();
    if(!book.Remember(bag)||book.Found!=4||book.Remember(bag)||book.Upgraded!=0)throw new Exception("Duplicate across runs");
    bag.Add(part);if(!book.Remember(bag)||book.Upgraded!=1||book.Mark(part)!="Mk 2 achieved")throw new Exception("Mk 2 in one run");
    var copy=JsonSerializer.Deserialize<PartBook>(Text(book),read);copy.Normalise();
    if(copy.Remember(kit)||copy.Found!=4||copy.Upgraded!=1||kit.Count!=3)throw new Exception("Collection persists without granting gear");
    if(new PartBook().Found!=0||copy.Parts(0).Length!=9||copy.Parts(1).Length!=9||copy.Parts(2).Length!=9)throw new Exception("Collection categories");
    copy.best=new[]{-1,3};copy.Normalise();if(copy.best.Length!=27||copy.best[0]!=0||copy.best[1]!=2)throw new Exception("Malformed collection");
    Console.WriteLine("PASS collection bookkeeping across runs and Mk 2 thresholds.");
}

class Turn { public string[][] parts,kinds,crews; public int[] kit,mk; public int[][] cells; public Brawl.State s,w; public Brawl.Option[] opts; public Brawl.Option o; public string[] log; public string over; public bool met; public Brawl.Yard y,deal,fair; public int[] bag; public int mom; public long seed; public int n,crew; }
