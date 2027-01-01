using System;
using System.Collections.Generic;
using System.Linq;

// A record of parts actually kept, not parts shown in a wreck or offered as salvage.
// It never grants equipment. A Mk 2 is earned only by owning two copies in one run.
[Serializable] public class PartBook
{
    public int[] best = new int[Brawl.Parts.Length];
    public void Normalise()
    {
        var clean=new int[Brawl.Parts.Length];
        if(best!=null)for(int i=0;i<Math.Min(clean.Length,best.Length);i++)clean[i]=Math.Max(0,Math.Min(2,best[i]));
        best=clean;
    }
    public bool Remember(IEnumerable<int> bag)
    {
        Normalise();bool changed=false;
        foreach(var group in bag.Where(i=>i>=0&&i<best.Length).GroupBy(i=>i))
        {
            int mark=Math.Min(2,group.Count());
            if(mark>best[group.Key]){best[group.Key]=mark;changed=true;}
        }
        return changed;
    }
    public int Found=>best.Count(m=>m>0);
    public int Upgraded=>best.Count(m=>m>=2);
    public int[] Parts(int slot)=>Enumerable.Range(0,Brawl.Parts.Length).Where(p=>Brawl.Parts[p].slot==slot).ToArray();
    public string Summary()=>Found+" of "+best.Length+" found. "+Upgraded+" upgraded to Mk 2.";
    public string Category(int slot)
    {
        var parts=Parts(slot);return parts.Count(p=>best[p]>0)+" of "+parts.Length+" found, "+parts.Count(p=>best[p]>=2)+" Mk 2.";
    }
    public string Mark(int p)=>best[p]==0?"Not found yet":best[p]==1?"Found":"Mk 2 achieved";
}
