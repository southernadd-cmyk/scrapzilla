using System;
using System.Linq;
using System.Collections.Generic;

// Presentation only: a read-only description of the same state used by the yard HUD.
public static class YardWords
{
    static string Name(string k)=>Brawl.Kinds[k].name;
    public static string Sentences(params string[] fragments)
    {
        return string.Join(" ",fragments.Select(x=>(x??"").Trim().TrimStart('.').Trim())
            .Where(x=>x.Length>0).Select(x=>{
                if(x.EndsWith("!")||x.EndsWith("?"))return x;
                return x.TrimEnd('.').TrimEnd()+".";
            }));
    }
    public static string ChoiceLabel(string action,int direction)=>action+(direction<0?" left":direction>0?" right":"");
    public static string Deal(Brawl.Yard y)=>y.deal=="fast"?"Finish within "+Brawl.Limit(y)+" turns":Brawl.Deals[y.deal];
    public static string DealProgress(Brawl.State s,Brawl.Yard y)
    {
        switch(y.deal)
        {
            case "clean":return s.lost+" of 2 taken";
            case "fast":return "turn "+s.turn+" of "+Brawl.Limit(y);
            case "scrap":return s.fell+" of 2";
        }
        return s.mates+" of 2";
    }
    static string Where(int x,int player)=>x==player?"here":Math.Abs(x-player)+(x<player?" left":" right");
    public static string Situation(Brawl.State s,Brawl.Yard y,int[] kit)
    {
        var facts=new List<string>{
            "Your health "+s.hp+" of "+s.max,
            s.fuel>0?"Fuel for "+s.fuel+(s.fuel==1?" turn":" turns"):"Out of fuel: lose 1 health a turn",
            "Momentum "+s.mom+" of "+Brawl.Full+(s.mom>=Brawl.Full?", Overdrive ready":"")
        };
        var waiting=new List<string>();
        if(s.arm>1)waiting.Add(Brawl.Parts[kit[0]].name+" ready in "+(s.arm-1));
        if(s.body>1)waiting.Add(Brawl.Parts[kit[1]].name+" ready in "+(s.body-1));
        if(s.legs>1)waiting.Add(Brawl.Parts[kit[2]].name+" ready in "+(s.legs-1));
        if(s.charge>0)waiting.Add("Next hit +"+s.charge);
        facts.Add(waiting.Count==0?"All parts ready":string.Join(", ",waiting));
        if(s.press>=0)facts.Add("Crusher "+Where(s.press,s.x)+": "+(s.slam<=1?"slams this turn":"slams in "+s.slam+" turns"));
        facts.Add("Goal: "+Brawl.Goals[s.goal]);
        if(s.goal=="hold")facts.Add("Held "+s.held+" of "+Brawl.Hold+", marked space "+(s.x==s.spot?"is yours":Where(s.spot,s.x)));
        else if(s.goal=="heist")facts.Add(s.crates.Count==0?"All crates collected":s.crates.Count+(s.crates.Count==1?" crate left: ":" crates left: ")+string.Join(", ",s.crates.Select(c=>Where(c,s.x))));
        facts.Add(s.next.Count==0?"No more rivals coming":s.next.Count+" more coming: "+string.Join(", ",s.next.Take(3).Select(Name))+(s.next.Count>3?", and "+(s.next.Count-3)+" more":""));
        facts.Add("Bonus part: "+Deal(y)+", "+DealProgress(s,y)+". "+(Brawl.Met(s,y)?"Condition met if you clear the yard":"Condition not met"));
        facts.AddRange(s.foes.Where(f=>f.k!="D").OrderBy(f=>Math.Abs(f.x-s.x)).Select(f=>Name(f.k)+" "+Where(f.x,s.x)+(f.aim>=0?" about to strike":"")));
        return Sentences(facts.ToArray());
    }
}
