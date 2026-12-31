using System;
using System.Collections.Generic;
using System.Linq;

// The yard fight's rules, free of graphics. Design/yard.mjs is the same thing for the balance tests; Tests holds one to the other.
public static class Brawl
{
    public const int N=9, Me=-1, Crowd=3, Every=4, Crush=5, Yards=5, Hold=5, Full=5;
    public class Part { public readonly string id,name,from,does,two; public readonly int slot; public Part(string i,int s,string n,string f,string d,string t){id=i;slot=s;name=n;from=f;does=d;two=t;} }
    public class Kind { public readonly string name,from,does; public readonly int hp,bite; public readonly bool heavy,quick; public Kind(string n,int h,int b,bool y,bool q,string f,string d){name=n;hp=h;bite=b;heavy=y;quick=q;from=f;does=d;} }
    public class Crew { public readonly string name,cast; public Crew(string n,string c){name=n;cast=c;} }
    // Weapon: what you do to a rival. Hull: what bracing does. Drive: how you move. `two` is the Mk 2 improvement.
    public static readonly Part[] Parts={
        new Part("digger",0,"Excavator","Titan","Hits 1 and knocks back 3. Heavy ones take 2","hits 1 more"),
        new Part("claw",0,"Hydraulic claw","Crusher","Hooks far rivals, throws or crushes near ones","throws hit 1"),
        new Part("saw",0,"Disc saw","Ripper","Cuts for 3, does not move them","cuts for 4"),
        new Part("magnet",0,"Magnet","Magnetron","Drags any far rival 2 spaces closer","and hits 1"),
        new Part("burner",0,"Burner","Firestorm","Burns everyone within 3 spaces for 1","burns for 2"),
        new Part("scrubber",0,"Scrubber drum","Spin Cycle","Hits 1 and spins a rival to face away","hits 2"),
        new Part("harpoon",0,"Harpoon","Deep Six","Spears a far rival for 2, then reloads","spears for 3"),
        new Part("pan",0,"Frying pan","Lunchbox","Hits 1 and stuns: it misses a turn","hits 2"),
        new Part("fork",0,"Hay fork","Haywire","Stabs 2 deep, and whoever is behind","stabs for 3"),
        new Part("grille",1,"Truck grille","Crusher","Blocks 1 and bounces 2 back","bounces 3"),
        new Part("boiler",1,"Steam boiler","Whistle","Blocks 1, blasts both sides away for 1","blasts for 2"),
        new Part("cage",1,"Roll cage","Titan","Blocks everything, then 1 while it rests","1 more health"),
        new Part("washer",1,"Washing machine","Spin Cycle","Blocks 1, spins both sides to face away","and hits 1"),
        new Part("telly",1,"Television","Dead Air","Every rival loses its aim, then blocks 1","rests less"),
        new Part("fridge",1,"Fridge","Cold Snap","Blocks 1, freezes both sides for a turn","freezes for 2"),
        new Part("toaster",1,"Toaster","Lunchbox","Blocks 1 and repairs 1, then rests","rests less"),
        new Part("battery",1,"Transformer","Blackout","Blocks 1, next hit does 2 more","3 more"),
        new Part("vacuum",1,"Vacuum","Dust Devil","Blocks 1, sucks in the nearest each side","and hits 1"),
        new Part("wheels",2,"Six wheels","Magnetron","Rolls 2 spaces at a time","and rams for 1"),
        new Part("tracks",2,"Tracks","Dust Devil","Bulldozes a rival 1 space for 1","for 2"),
        new Part("spider",2,"Spider legs","Ripper","Swaps places with a rival, then rests","and hits 1"),
        new Part("walker",2,"Walker legs","Firestorm","Leaps over a rival to the space behind","and hits 1"),
        new Part("roller",2,"Road roller","Roadkill","Driving up to a rival hits 1","hits 2"),
        new Part("ram",2,"Cowcatcher","Whistle","Drives until it hits something, for 2","for 3"),
        new Part("skis",2,"Skis","Cold Snap","Blocks 1 whenever you move","blocks 2"),
        new Part("tractor",2,"Tractor","Haywire","Rolls 2, towing a rival behind you for 1","for 2"),
        new Part("stilts",2,"Insulated legs","Blackout","Yard hazards never hurt you","1 more health")};
    // heavy cannot be knocked, hooked or thrown; quick cannot be hooked or thrown.
    public static readonly Dictionary<string,Kind> Kinds=new Dictionary<string,Kind>{
        {"B",new Kind("Bruiser",5,4,true,false,"Deep Six","Smashes the space in front")},
        {"R",new Kind("Ripper",3,2,false,true,"Ripper","Charges until it hits someone")},
        {"L",new Kind("Lobber",2,2,false,false,"Firestorm","Lobs at where you stood")},
        {"S",new Kind("Shield",3,2,false,false,"Roadkill","First hit from the front only breaks its shield")},
        {"T",new Kind("Whistle",4,3,false,true,"Whistle","Charges hard, then needs a rest")},
        {"P",new Kind("Magnetron",3,1,false,false,"Magnetron","Drags you 2 spaces closer")},
        {"H",new Kind("Dust Devil",3,1,false,false,"Dust Devil","Blows you 2 spaces away")},
        {"M",new Kind("Mender",2,0,false,false,"Spin Cycle","Repairs the others")},
        {"X",new Kind("Toaster",1,3,false,false,"Lunchbox","Blows up both sides, even when wrecked")},
        {"Z",new Kind("Blackout",4,2,false,false,"Blackout","Zaps the spaces 2 away")},
        {"K",new Kind("Compactor",9,3,true,false,"Titan","Boss: smashes 2 deep. Half wrecked, it charges")},
        {"D",new Kind("Fuel drum",1,2,false,false,"","Blows up both sides when hit")}};
    public static readonly Crew[] Crews={new Crew("Smashers","BBSR"),new Crew("Chargers","RRTB"),new Crew("Throwers","LLHB"),new Crew("All sorts","BRLS"),new Crew("Menders","MBSR"),new Crew("Bombers","XXLB"),new Crew("Magnets","PPTS"),new Crew("Live wires","ZZLX")};
    public static readonly Dictionary<string,string> Hazards=new Dictionary<string,string>{
        {"press","Crusher: slams every 4 turns"},
        {"oil","Oil: anyone who lands on it slides on"},
        {"wire","Live wire: hurts whoever ends a turn there"},
        {"drums","Fuel drums: blow up when hit"},
        {"belt","Belt: carries everyone along each turn"},
        {"pit","Open ends: shove rivals off"}};
    public static readonly Dictionary<string,string> Deals=new Dictionary<string,string>{{"clean","Take 2 damage or less"},{"fast","Finish quickly"},{"scrap","Lose 2 rivals to the yard"},{"traitor","Make rivals wreck 2 of their own"}};
    // What clears a yard. Wrecking everyone always does.
    public static readonly Dictionary<string,string> Goals=new Dictionary<string,string>{{"wreck","Wreck every rival"},{"hold","Hold the marked space for 5 turns"},{"heist","Collect all 3 crates"},{"boss","Wreck the Compactor"}};
    static int Id(string id)=>Array.FindIndex(Parts,p=>p.id==id);
    public static int[] Start=>new[]{Id("digger"),Id("grille"),Id("wheels")};

    [Serializable] public class Foe { public int id; public string k; public int x,hp,dir,aim=-1,wait,bare,part; public Foe Copy()=>(Foe)MemberwiseClone(); }
    [Serializable] public class Yard { public int n,crew,eased,press=-1,oil=-1,wire=-1,belt; public bool pit; public List<int> drums=new List<int>(); public List<string> hazards=new List<string>(),kinds=new List<string>(); public List<int> at=new List<int>(); public List<string> next=new List<string>(); public List<int> loot=new List<int>(); public string deal="",goal="wreck"; public int spot=-1; public List<int> crates=new List<int>(),key=new List<int>(); }
    [Serializable] public class State
    {
        public int x,hp,max,turn,arm,body,legs,charge,press,slam,tough,fuel,oil,wire,belt; public bool pit;
        public List<Foe> foes=new List<Foe>(); public List<string> next; public List<int> loot,got=new List<int>();
        public int made,lost,mates,fell,spot=-1,held,mom; public string goal="wreck"; public List<int> crates=new List<int>();
        [NonSerialized] internal int guard,bounce,rise; [NonSerialized] internal bool spent; [NonSerialized] internal bool safe;
        [NonSerialized] internal List<Beat> log=new List<Beat>();
        public Foe On(int at){foreach(var f in foes)if(f.x==at&&f.hp>0)return f;return null;}
        public Foe Who(int id)=>foes.Find(f=>f.id==id);
        internal State Copy()
        {
            var s=(State)MemberwiseClone();s.foes=foes.Select(f=>f.Copy()).ToList();s.next=new List<string>(next);s.got=new List<int>(got);s.crates=new List<int>(crates);s.log=new List<Beat>();return s;
        }
        internal int Rivals=>foes.Count(f=>f.k!="D");
    }
    [Serializable] public class Option { public string act; public int d,x; }
    public struct Beat { public string t,why; public int who,x,n; }

    public static Yard Draw(int n,int crew,Func<double> roll)
    {
        int R(int m)=>(int)(roll()*m);
        T Pick<T>(IList<T> a)=>a[R(a.Count)];
        var cast=Crews[crew].cast.Select(c=>c.ToString()).ToArray();var all=Hazards.Keys.ToArray();int waves=n+(n>1?2:0);
        var y=new Yard{n=n,crew=crew};
        y.hazards.Add(n==1?"press":Pick(all));
        if(n>1){string b=Pick(all);while(b==y.hazards[0])b=Pick(all);y.hazards.Add(b);}
        y.pit=y.hazards.Contains("pit");
        var spots=new List<int>{2,3,5,6};
        int Take(){int i=R(spots.Count),v=spots[i];spots.RemoveAt(i);return v;}
        if(y.hazards.Contains("press"))y.press=Take();
        if(y.hazards.Contains("oil"))y.oil=Take();
        if(y.hazards.Contains("wire"))y.wire=Take();
        if(y.hazards.Contains("drums")){y.drums.Add(Take());y.drums.Add(Take());}
        if(y.hazards.Contains("belt"))y.belt=Pick(new[]{-1,1});
        y.goal=n==1?"wreck":n==Yards?"boss":Pick(new[]{"wreck","hold","heist"});
        if(y.goal=="hold")y.spot=Pick(new[]{3,4,5}.Where(x=>x!=y.wire).ToArray());
        if(y.goal=="heist"){y.crates.Add(Pick(new[]{0,1}));y.crates.Add(Pick(new[]{3,5}));y.crates.Add(Pick(new[]{7,8}));}
        y.kinds.Add(Pick(cast));y.kinds.Add(Pick(cast));y.at.Add(Pick(new[]{0,1}));y.at.Add(Pick(new[]{7,8}));
        if(n>2){y.kinds.Add(Pick(cast));y.at.Add(Pick(new[]{1-y.at[0],15-y.at[1]}));}
        for(int i=0;i<waves;i++)y.next.Add(Pick(cast));
        if(n==Yards)y.next[y.next.Count-1]="K";
        for(int i=0;i<waves+y.kinds.Count;i++)y.loot.Add(R(Parts.Length));
        var d=new List<string>{"clean","fast","traitor"};if(y.press>=0||y.pit)d.Add("scrap");
        y.deal=Pick(d);
        return y;
    }
    // A yard is only offered if some gear you own is known to win it, and no gear you own is doomed from the start.
    public static bool Doomed(State s,int[] kit,int[] mk,int d=3)
    {
        if(s.hp<=0)return true;
        if(d==0||Over(s)=="won")return false;
        foreach(var o in Options(s,kit,mk))if(!Doomed(Act(s,o,kit,mk),kit,mk,d-1))return false;
        return true;
    }
    public static bool Solve(Yard y,int[] kit,int[] mk,int mom)
    {
        var s=Begin(y,kit,mk,mom);
        while(Over(s)=="")
        {
            double best=-1e9;State go=null;
            foreach(var o in Options(s,kit,mk))
            {
                var a=Act(s,o,kit,mk);double q;
                if(Over(a)!="")q=Value(a);else{q=-1e9;foreach(var p in Options(a,kit,mk))q=Math.Max(q,Value(Act(a,p,kit,mk)));}
                if(q>best){best=q;go=a;}
            }
            s=go;
        }
        return Over(s)=="won";
    }
    static double Value(State s)
    {
        if(s.hp<=0)return -500+s.turn;
        double v=s.hp*4+s.got.Count*2+s.charge-s.next.Count*9+(Over(s)!=""?50:0)+s.mom*1.5;
        foreach(var f in s.foes)if(f.k!="D"){v-=3+f.hp*1.5-(f.wait>0?1:0);if(s.goal=="boss"&&f.k=="K")v-=f.hp*2;}
        if(s.goal=="boss"&&s.next.Contains("K"))v-=20;
        if(s.goal=="hold")v+=s.held*7-Math.Abs(s.x-s.spot);
        if(s.goal=="heist"&&s.crates.Count>0)v-=s.crates.Count*8+s.crates.Min(x=>Math.Abs(x-s.x));
        return v;
    }
    public static List<int[]> Kits(List<int> bag,Func<double> roll,int most)
    {
        int[] Of(int k)=>bag.Distinct().Where(p=>Parts[p].slot==k).OrderBy(p=>p).ToArray();
        var all=new List<int[]>();
        foreach(int a in Of(0))foreach(int b in Of(1))foreach(int c in Of(2))all.Add(new[]{a,b,c});
        while(all.Count>most)all.RemoveAt((int)(roll()*all.Count));
        return all;
    }
    public static int[] Marks(int[] kit,List<int> bag)=>kit.Select(p=>bag.Count(q=>q==p)>1?2:1).ToArray();
    // Every yard goes through the same proof, however many tries it takes. Each set of failures eases the next ones a little:
    // fewer rivals, then fewer to come, then no hazards. The goal and the boss always stay.
    const int Tries=12,Ease=5;
    static void Soften(Yard y,int k)
    {
        void Leave(){int last=y.kinds.Count-1;y.kinds.RemoveAt(last);y.at.RemoveAt(last);}
        if(k>0&&y.kinds.Count>2)Leave();
        if(k>1){int keep=k>3?1:k>2?2:3;if(y.next.Count>keep)y.next.RemoveRange(0,y.next.Count-keep);}
        if(k>2){y.hazards.Clear();y.press=y.oil=y.wire=-1;y.belt=0;y.pit=false;y.drums.Clear();if(y.deal=="scrap")y.deal="clean";}
        if(k>3&&y.kinds.Count>1)Leave();
    }
    public static Yard Fair(int n,int crew,List<int> bag,int mom,Func<double> roll)
    {
        return Generate(n,crew,bag,mom,roll,null);
    }
    static bool Prove(Yard y,List<int> bag,int mom,Func<double> roll)
    {
        var from=mom>0?new[]{0,mom}:new[]{0};
        var all=Kits(bag,roll,int.MaxValue);
        if(all.Any(k=>from.Any(m=>Doomed(Begin(y,k,Marks(k,bag),m),k,Marks(k,bag)))))return false;
        // Try all owned gear on the reserve layouts. Preserve normal generation's RNG stream.
        var pool=y.eased==Ease?all:Kits(bag,roll,8);
        var win=pool.Find(k=>from.All(m=>Solve(y,k,Marks(k,bag),m)));
        if(win==null)return false;
        y.key.AddRange(win);
        return true;
    }
    internal static Yard Generate(int n,int crew,List<int> bag,int mom,Func<double> roll,
        Func<Yard,bool> allowDraw)
    {
        Yard y=null;
        for(int t=0;t<Tries*Ease;t++)
        {
            y=Draw(n,crew,roll);Soften(y,t/Tries);y.eased=t/Tries;
            if((allowDraw==null||allowDraw(y))&&Prove(y,bag,mom,roll))return y;
        }
        // A rightward belt and open ends give even low-damage gear a way to win.
        // Keep the objective and loot. The final reinforcement is still the Compactor.
        foreach(string kind in new[]{"B","X"})
        for(int x=0;x<=2;x++)
        {
            var reserve=new Yard{n=n,crew=crew,eased=Ease,goal=y.goal,spot=y.spot,
                crates=y.crates,loot=y.loot,deal="clean",pit=true,belt=1,
                hazards={"belt","pit"},kinds={kind},at={x}};
            if(n==Yards)reserve.next.Add("K");
            if(Prove(reserve,bag,mom,roll))return reserve;
        }
        throw new InvalidOperationException("No verified yard for this inventory");
    }
    public static int Limit(Yard y)=>10+3*y.next.Count;
    // Compare legal openings from a fresh copy, never the live fight or the yard solver.
    // Damage and travel are independent maxima before the rival response.
    public class Preview
    {
        public int part,health,damage,move;
        public bool objective;
        public string Stats=>"Health "+health+"   /   Damage "+damage+"   /   Move "+move;
    }
    public static Preview PreviewPart(Yard yard,int[] fitted,List<int> bag,int mom,int part)
    {
        int[] kit=(int[])fitted.Clone();
        kit[Parts[part].slot]=part;
        var marks=Marks(kit,bag);
        var start=Begin(yard,kit,marks,mom);
        var result=new Preview{part=part,health=start.hp};
        foreach(var option in Options(start,kit,marks))
        {
            var action=Act(start,option,kit,marks,true);
            int damage=0;
            foreach(var foe in start.foes)
                if(foe.k!="D")damage+=foe.hp-(action.Who(foe.id)?.hp??0);
            result.damage=Math.Max(result.damage,damage);
            result.move=Math.Max(result.move,Math.Abs(action.x-start.x));
            if(yard.goal=="hold"||yard.goal=="heist")
            {
                var end=Act(start,option,kit,marks);
                if(end.hp>0&&(end.held>0||end.crates.Count<start.crates.Count))result.objective=true;
            }
        }
        return result;
    }
    public static string Compare(Yard yard,Preview a,Preview b)
    {
        string NameOf(Preview p)=>Parts[p.part].name;
        if(a.objective!=b.objective)return NameOf(a.objective?a:b)+(yard.goal=="heist"?" can collect a crate on turn one.":" can hold the spot on turn one.");
        bool Has(string id)=>Parts[a.part].id==id||Parts[b.part].id==id;
        if(Has("stilts")&&(yard.wire>=0||yard.press>=0||yard.drums.Count>0))
            return "Insulated legs protect against "+(yard.wire>=0?"the live wire.":yard.press>=0?"the crusher.":"exploding drums.");
        if(yard.goal=="boss"&&Has("claw"))return "The Compactor is too heavy to hook or throw.";
        if(a.health!=b.health)return NameOf(a.health>b.health?a:b)+" gives you more starting health.";
        if(a.damage!=b.damage)return NameOf(a.damage>b.damage?a:b)+" can deal more damage on turn one.";
        if(a.move!=b.move)return NameOf(a.move>b.move?a:b)+" can move farther on turn one.";
        if(a.objective)return yard.goal=="heist"?"Both can collect a crate on turn one.":"Both can hold the spot on turn one.";
        return "Same opening numbers. Compare the special effects.";
    }

    // Turns of fuel. Once it runs dry you lose 1 health a turn, so nobody can dodge forever.
    public static int Tank(Yard y)=>Limit(y)+8;
    public static int Hull(int[] kit,int[] mk)=>4+(Parts[kit[1]].id=="cage"&&mk[1]>1?1:0)+(Parts[kit[2]].id=="stilts"&&mk[2]>1?1:0);
    public static bool Met(State s,Yard y)=>y.deal=="clean"?s.lost<=2:y.deal=="fast"?s.turn<=Limit(y):y.deal=="scrap"?s.fell>=2:s.mates>=2;
    public static string Over(State s)=>s.hp<=0?"lost":s.Rivals==0&&s.next.Count==0||s.goal=="hold"&&s.held>=Hold||s.goal=="heist"&&s.crates.Count==0||s.goal=="boss"&&!s.next.Contains("K")&&!s.foes.Exists(f=>f.k=="K")?"won":"";
    // Rivals in later yards wear extra armour.
    public static int Armour(int n)=>n>1?1:0;
    public static int Health(State s,string k)=>Kinds[k].hp+(k=="D"||k=="X"?0:s.tough);
    public static State Begin(Yard y,int[] kit,int[] mk,int mom=0)
    {
        int hp=Hull(kit,mk);
        var s=new State{x=4,hp=hp,max=hp,press=y.press,slam=Every,tough=Armour(y.n),fuel=Tank(y),oil=y.oil,wire=y.wire,belt=y.belt,pit=y.pit,next=new List<string>(y.next),loot=y.loot,made=y.kinds.Count,goal=y.goal,spot=y.spot,crates=new List<int>(y.crates),mom=mom};
        Foe New(string k,int x,int id,int part)=>new Foe{id=id,k=k,x=x,hp=Health(s,k),dir=x<4?1:-1,part=part};
        for(int i=0;i<y.kinds.Count;i++)s.foes.Add(New(y.kinds[i],y.at[i],i,y.loot[i]));
        for(int i=0;i<y.drums.Count;i++)s.foes.Add(New("D",y.drums[i],90+i,-1));
        return s;
    }
    static bool In(int x)=>x>=0&&x<N;
    static bool Free(State s,int y)=>In(y)&&y!=s.x&&s.On(y)==null;
    static bool Light(Foe f)=>!Kinds[f.k].heavy&&!Kinds[f.k].quick;
    // Everything you can do is a place in the yard, never more than five.
    public static List<Option> Options(State s,int[] kit,int[] mk)
    {
        var o=new List<Option>();string w=Parts[kit[0]].id,v=Parts[kit[2]].id;
        void Add(string act,int d,int x)=>o.Add(new Option{act=act,d=d,x=x});
        for(int d=-1;d<=1;d+=2)
        {
            int a=s.x+d;if(!In(a))continue;
            var f=s.On(a);int y=a;while(In(y)&&s.On(y)==null)y+=d;var far=s.On(y);
            if(f!=null)
            {
                if(w=="claw"){if(s.arm==0&&Light(f)&&In(s.x-d)&&s.On(s.x-d)==null)Add("throw",d,s.x-d);else Add("punch",d,a);}
                else Add(w=="digger"?"knock":w=="saw"?"cut":w=="burner"?"burn":w=="scrubber"?"spin":w=="pan"?"stun":w=="fork"?"stab":"punch",d,a);
                if(v=="tracks")Add("push",d,a);
                if(v=="spider"&&s.legs==0)Add("swap",d,a);
                if(v=="walker"&&In(a+d)&&s.On(a+d)==null)Add("leap",d,a+d);
                continue;
            }
            int x=a;
            if((v=="wheels"||v=="tractor")&&In(a+d)&&s.On(a+d)==null)x=a+d;
            if(v=="ram")while(In(x+d)&&s.On(x+d)==null)x+=d;
            Add("drive",d,x);
            if(far==null)continue;
            if(w=="claw"&&s.arm==0&&Light(far))Add("hook",d,y);
            if(w=="magnet")Add("pull",d,y);
            if(w=="harpoon"&&s.arm==0)Add("spear",d,y);
            if(w=="burner"&&Math.Abs(y-s.x)<=3)Add("burn",d,y);
        }
        if(s.mom>=Full)Add("over",0,s.x);
        if(o.Count<5)Add("brace",0,s.x);
        return o;
    }
    static void Note(State s,string t,int who,int x,int n=0,string why="")=>s.log.Add(new Beat{t=t,who=who,x=x,n=n,why=why});
    // `from` is where the blow comes from, so a Shield can stop it. `why` names what did it.
    static void Hurt(State s,Foe f,int n,string why,int? from=null)
    {
        if(n<=0||f.hp<=0)return;
        if(f.k=="S"&&from!=null&&Math.Sign(from.Value-f.x)==f.dir&&f.bare==0){f.bare=1;Note(s,"crack",f.id,f.x);return;}
        f.hp-=n;Note(s,"hurt",f.id,f.x,n,why);
        if(f.k!="D"&&(why=="bump"||why=="crush"||why=="foe"||why=="boom"||why=="wire"))Surge(s);
        if(f.hp<=0)Die(s,f,why);
    }
    // Momentum: turning the yard and the rivals against each other, or making an attack miss or stopping it dead. One a turn at most.
    // Any robot can dodge, and Overdrive reaches the whole yard, so no rival is ever out of reach for good.
    static void Surge(State s){if(s.rise<1&&s.mom<Full&&!s.spent){s.rise++;s.mom++;Note(s,"surge",Me,s.x,s.mom);}}
    static void Die(State s,Foe f,string why)
    {
        f.hp=0;Note(s,"dead",f.id,f.x,f.part,why);
        if(f.k=="D"){Boom(s,f);return;}
        // What the yard takes, you can't keep.
        if(why=="crush"||why=="fall"){s.fell++;if(why=="fall")Surge(s);if(why=="crush"&&s.hp>0)s.hp=Math.Min(s.max,s.hp+1);}
        else s.got.Add(f.part);
        if(why=="foe")s.mates++;
        if(f.k=="X")Boom(s,f);
    }
    static void Boom(State s,Foe f)
    {
        Note(s,"boom",f.id,f.x);
        foreach(int x in new[]{f.x-1,f.x+1})
        {
            if(x==s.x)HurtMe(s,Kinds[f.k].bite,"boom",null);
            var g=s.On(x);if(g!=null)Hurt(s,g,Kinds[f.k].bite,"boom");
        }
    }
    static void HurtMe(State s,int n,string why,Foe by)
    {
        if(s.hp<=0)return;
        if(s.safe&&(why=="crush"||why=="wire"||why=="boom"))n=0;else if(why!="bump"&&why!="fuel")n=Math.Max(0,n-s.guard);
        if(by!=null&&s.bounce>0)Hurt(s,by,s.bounce,"bounce");
        if(n==0){Note(s,"block",Me,s.x);if(why=="foe")Surge(s);return;}
        s.hp=Math.Max(0,s.hp-n);s.lost+=n;Note(s,"hurt",Me,s.x,n,why);
    }
    // Put a robot somewhere; oil carries it one further.
    static void Put(State s,Foe f,int y,int d){f.x=y;Note(s,"move",f.id,y);if(y==s.oil&&Free(s,y+d)){f.x=y+d;Note(s,"slip",f.id,f.x);}}
    static void PutMe(State s,int y,int d){s.x=y;Note(s,"move",Me,y);if(y==s.oil&&Free(s,y+d)){s.x=y+d;Note(s,"slip",Me,s.x);}}
    static void Shove(State s,Foe f,int d,int n,int hit)
    {
        for(int i=0;i<n&&f.hp>0;i++)
        {
            int y=f.x+d;
            if(!In(y)&&s.pit){Note(s,"fall",f.id,y);Die(s,f,"fall");return;}
            if(!Free(s,y)){Hurt(s,f,hit,"bump");var g=s.On(y);if(g!=null)Hurt(s,g,hit,"bump");return;}
            Put(s,f,y,d);
        }
    }
    static void ShoveMe(State s,int d,int n)
    {
        for(int i=0;i<n;i++)
        {
            int y=s.x+d;
            if(!Free(s,y)){HurtMe(s,1,"bump",null);var g=s.On(y);if(g!=null)Hurt(s,g,1,"bump");return;}
            PutMe(s,y,d);
        }
    }
    static void Drag(State s,Foe f,int d,int n){for(int i=0;i<n&&f.hp>0&&Free(s,f.x+d);i++)Put(s,f,f.x+d,d);}
    static void Turn(Foe f){f.dir=-f.dir;if(f.k=="L"&&f.aim>=0){f.aim=2*f.x-f.aim;if(!In(f.aim))f.aim=-1;}}
    public static bool Angry(Foe f)=>f.k=="K"&&f.hp<=4;
    // The spaces a rival will hit if nothing changes. Off the line means a charge that meets nobody.
    public static int[] Cells(State s,Foe f)
    {
        if(f.aim<0)return new int[0];
        switch(f.k)
        {
            case "L":return new[]{f.aim};
            case "B":case "S":return new[]{f.x+f.dir};
            case "K":if(Angry(f))break;return new[]{f.x+f.dir,f.x+2*f.dir};
            case "X":return new[]{f.x-1,f.x+1};
            case "Z":return new[]{f.x-2,f.x+2};
        }
        int y=f.x+f.dir;while(Free(s,y))y+=f.dir;return new[]{y};
    }
    // With `half` set it stops after your own action, so the display can show who would then hit what.
    public static State Act(State old,Option o,int[] kit,int[] mk,bool half=false)
    {
        var s=old.Copy();string w=Parts[kit[0]].id,h=Parts[kit[1]].id,v=Parts[kit[2]].id;int a=mk[0],b=mk[1],c=mk[2],d=o.d,first=s.x;
        s.turn++;if(s.arm>0)s.arm--;if(s.body>0)s.body--;if(s.legs>0)s.legs--;s.guard=0;s.bounce=0;s.rise=0;s.spent=false;s.safe=v=="stilts";
        var near=d!=0?s.On(s.x+d):null;
        int Blow(int n){int t=n+s.charge;s.charge=0;return t;}
        void Tidy()=>s.foes.RemoveAll(f=>f.hp<=0);
        if(v=="skis"&&o.act=="drive")s.guard=c;
        switch(o.act)
        {
            case "drive":
            {
                var back=s.On(s.x-d);PutMe(s,o.x,d);var f=s.On(s.x+d);
                if(f!=null&&v=="wheels"&&c>1)Hurt(s,f,1,"ram",s.x);
                if(f!=null&&v=="roller")Hurt(s,f,c,"ram",s.x);
                if(f!=null&&v=="ram")Hurt(s,f,Blow(1+c),"ram",s.x);
                if(back!=null&&v=="tractor"&&back.hp>0){Hurt(s,back,c,"tow");if(back.hp>0&&!Kinds[back.k].heavy)Drag(s,back,d,Math.Abs(s.x-first));}
                break;
            }
            case "brace":
            {
                Note(s,"brace",Me,s.x,1,h);var both=new[]{s.On(s.x-1),s.On(s.x+1)};
                if(h=="cage"){if(s.body==0){s.guard=99;s.body=4;}else s.guard=1;}
                else if(h=="telly"){if(s.body==0){foreach(var f in s.foes)if(f.aim>=0){f.aim=-1;f.wait=Math.Max(f.wait,1);}s.body=5-b;}else s.guard=1;}
                else s.guard=1;
                if(h=="grille")s.bounce=1+b;
                if(h=="toaster"&&s.body==0){s.hp=Math.Min(s.max,s.hp+1);s.body=6-b;}
                if(h=="battery")s.charge=1+b;
                if(h=="boiler")for(int i=0;i<2;i++)if(both[i]!=null){Hurt(s,both[i],b,"blast");if(both[i].hp>0)Shove(s,both[i],i==1?1:-1,2,1);}
                if(h=="washer")foreach(var f in both)if(f!=null){Turn(f);Note(s,"turn",f.id,f.x);Hurt(s,f,b-1,"blast");}
                if(h=="fridge")foreach(var f in both)if(f!=null){f.wait=b;Note(s,"freeze",f.id,f.x);}
                if(h=="vacuum")for(int e=-1;e<=1;e+=2){int y=s.x+e;while(In(y)&&s.On(y)==null)y+=e;var f=s.On(y);if(f!=null){if(!Kinds[f.k].heavy)Drag(s,f,-e,2);Hurt(s,f,b-1,"blast");}}
                break;
            }
            // Overdrive: everyone on both sides takes 2 and is hurled outwards, farthest first, and nothing touches you this turn.
            case "over":
                Note(s,"over",Me,s.x);s.mom=0;s.spent=true;s.guard=99;
                for(int e=-1;e<=1;e+=2)
                    foreach(var f in s.foes.Where(f=>f.hp>0&&Math.Sign(f.x-s.x)==e).OrderBy(f=>-f.x*e).ToArray())
                    {
                        if(f.hp<=0)continue;
                        Hurt(s,f,2,"over");
                        if(f.hp>0&&f.k!="D"&&!Kinds[f.k].heavy)Shove(s,f,e,3,2);
                    }
                break;
            case "throw":Note(s,"throw",near.id,s.x-d);near.x=s.x-d;s.arm=2;Hurt(s,near,a-1,"throw");break;
            case "hook":{var f=s.On(o.x);Note(s,"hook",f.id,s.x+d);f.x=s.x+d;s.arm=2;break;}
            case "pull":{var f=s.On(o.x);Note(s,"pull",f.id,f.x);Drag(s,f,-d,2);Hurt(s,f,a-1,"hit",s.x);break;}
            case "swap":{int x=near.x;Note(s,"swap",near.id,s.x);s.legs=4;near.x=s.x;s.x=x;Hurt(s,near,c-1,"hit");break;}
            case "leap":Note(s,"leap",Me,o.x);s.x=o.x;Hurt(s,near,c-1,"hit");break;
            case "push":{int was=near.x;Note(s,"push",Me,was);Hurt(s,near,Blow(c),"hit",s.x);if(near.hp>0)Shove(s,near,d,1,1);if(s.On(was)==null)PutMe(s,was,d);break;}
            case "spear":{var f=s.On(o.x);Note(s,"spear",Me,f.x);s.arm=3;Hurt(s,f,Blow(1+a),"hit",s.x);break;}
            case "burn":{Note(s,"burn",Me,s.x+3*d);int n=Blow(a);for(int i=1;i<=3;i++){var f=s.On(s.x+i*d);if(f!=null)Hurt(s,f,n,"hit",s.x);}break;}
            case "stab":{Note(s,"stab",Me,near.x);int n=Blow(1+a);var g=s.On(near.x+d);Hurt(s,near,n,"hit",s.x);if(g!=null)Hurt(s,g,n,"hit",s.x);break;}
            default:
                Note(s,o.act,Me,near.x);Hurt(s,near,Blow(o.act=="cut"?2+a:o.act=="punch"?2:o.act=="knock"&&Kinds[near.k].heavy?1+a:a),"hit",s.x);
                if(near.hp<=0)break;
                if(o.act=="knock"&&!Kinds[near.k].heavy)Shove(s,near,d,3,2);
                if(o.act=="spin"){Turn(near);Note(s,"turn",near.id,near.x);}
                if(o.act=="stun"){near.aim=-1;near.wait=1;Note(s,"freeze",near.id,near.x);}
                break;
        }
        Tidy();
        if(half)return s;
        foreach(var f in s.foes.ToArray())if(f.hp>0&&s.hp>0&&f.k!="D")Rival(s,f);
        Tidy();
        if(s.belt!=0&&s.hp>0)
        {
            var all=s.foes.Select(f=>f.x).Append(s.x).OrderBy(x=>-x*s.belt).ToArray();
            foreach(int x in all)
            {
                int y=x+s.belt;
                if(x==s.x){if(Free(s,y)){s.x=y;Note(s,"ride",Me,y);}continue;}
                var f=s.On(x);if(f==null)continue;
                if(Free(s,y)){f.x=y;Note(s,"ride",f.id,y);}
                else if(!In(y)&&s.pit){Note(s,"fall",f.id,y);Die(s,f,"fall");}
            }
            Tidy();
        }
        if(s.wire>=0&&s.hp>0)
        {
            if(s.x==s.wire)HurtMe(s,1,"wire",null);else{var f=s.On(s.wire);if(f!=null)Hurt(s,f,1,"wire");}
            Tidy();
        }
        if(s.press>=0&&s.hp>0&&--s.slam<=0)
        {
            Note(s,"crush",Me,s.press);
            if(s.x==s.press)HurtMe(s,Crush,"crush",null);
            var f=s.On(s.press);if(f!=null)Hurt(s,f,Crush,"crush");
            s.slam=Every;Tidy();
        }
        if(s.hp>0)
        {
            if(s.goal=="hold"&&s.x==s.spot){s.held++;Note(s,"hold",Me,s.x,s.held);}
            if(s.goal=="heist"&&s.crates.Remove(s.x))Note(s,"crate",Me,s.x,s.crates.Count);
        }
        if(s.hp>0&&Over(s)!="won"){if(s.fuel>0)s.fuel--;else HurtMe(s,1,"fuel",null);}
        if(s.hp>0&&Over(s)!="won"&&s.next.Count>0&&s.Rivals<Crowd)
        {
            int e=s.x<=4?N-1:0,x=Free(s,e)?e:N-1-e;
            if(Free(s,x))
            {
                string k=s.next[0];s.next.RemoveAt(0);
                s.foes.Add(new Foe{id=s.made,k=k,x=x,hp=Health(s,k),dir=x>0?-1:1,part=s.loot[s.made]});
                Note(s,"enter",s.made,x);s.made++;
            }
        }
        return s;
    }
    static void Rival(State s,Foe f)
    {
        if(f.wait>0){f.wait--;Note(s,"wait",f.id,f.x);return;}
        var q=Kinds[f.k];
        if(f.aim>=0)
        {
            var list=Cells(s,f);f.aim=-1;
            if(f.k=="X"){Die(s,f,"fuse");return;}
            if(f.k=="R"||f.k=="T"||f.k=="K"&&list.Length==1)
            {
                int y=list[0];f.x=y-f.dir;Note(s,"charge",f.id,f.x);
                if(!In(y)){if(s.pit){Note(s,"fall",f.id,y);Die(s,f,"fall");}else Hurt(s,f,1,"wall");}
                if(f.k=="T")f.wait=1;
            }
            else Note(s,f.k=="L"?"lob":f.k=="P"?"yank":f.k=="H"?"blow":f.k=="Z"?"zap":"smash",f.id,list[list.Length-1]);
            bool hit=false;
            foreach(int y in list)
            {
                if(y==s.x)
                {
                    hit=true;
                    HurtMe(s,q.bite,"foe",f);
                    if(f.hp<=0||s.hp<=0)continue;
                    if(f.k=="P")for(int i=0;i<2&&Free(s,s.x-f.dir);i++)PutMe(s,s.x-f.dir,-f.dir);
                    if(f.k=="H")ShoveMe(s,f.dir,2);
                    continue;
                }
                var g=s.On(y);if(g==null)continue;
                hit=true;Hurt(s,g,q.bite,"foe",f.x);if(g.hp<=0)continue;
                if(f.k=="P")Drag(s,g,-f.dir,2);
                if(f.k=="H")Shove(s,g,f.dir,2,1);
            }
            if(!hit&&s.hp>0){Note(s,"miss",f.id,f.x);Surge(s);}
            return;
        }
        int to=Math.Sign(s.x-f.x),far=Math.Abs(s.x-f.x);
        bool Go(int d){if(!Free(s,f.x+d))return false;Put(s,f,f.x+d,d);return true;}
        void Aim(){f.aim=s.x;Note(s,"aim",f.id,f.x);}
        if(f.k=="M")
        {
            var g=s.foes.Find(e=>e!=f&&e.hp>0&&e.k!="D"&&e.hp<Health(s,e.k));
            if(g!=null){g.hp++;Note(s,"mend",g.id,g.x,1);}else if(far<=2)Go(-to);
            return;
        }
        f.dir=to;
        if(f.k=="B"||f.k=="S"||f.k=="X"){if(far==1)Aim();else Go(to);}
        else if(f.k=="K"){if(far<=2||Angry(f))Aim();else Go(to);}
        else if(f.k=="Z"){if(far==2)Aim();else if(far>2)Go(to);else if(!Go(-to))Aim();}
        else if(far>1||!Go(-to))Aim();
    }
}
