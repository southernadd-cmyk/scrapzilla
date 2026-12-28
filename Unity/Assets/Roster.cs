using System;
using System.Collections.Generic;
using System.Linq;

[Serializable]
public class Roster
{
    // Each serial belongs to one garage. The last digit identifies its design.
    public List<int> player = new List<int>{10,11,12};
    public List<int> rival = new List<int>{23,24,25};
    public int cleared, wins, losses;
    public static readonly string[] Names = {
        "Axle hammer","Car bonnet","Trolley wheels",
        "Grab claw","Boiler","Tracks",
        "Disc saw","Press plate","Forklift tyres"
    };
    public static int Slot(int id) => id%10%3;
    public static int Power(int id) => id<0 ? 0 : new[]{7,5,8,6,10,4,11,14,10}[id%10];
    public static int[] Fit(List<int> garage)
    {
        int[] fit = {-1,-1,-1};
        foreach(int part in garage)
        {
            int slot = Slot(part);
            if(Power(part)>Power(fit[slot])) fit[slot]=part;
        }
        return fit;
    }
    public static int Damage(int[] fit) => 9 + Power(fit[0]);
    public static int Hull(int[] fit) => 80 + 3*Power(fit[1]);
    public static float Speed(int[] fit) => 4 + Power(fit[2])*.32f;
    public static int Score(int[] fit, int[] opponent)
    {
        // The Compactor favours durability, but needs to catch a fast opponent.
        int mobility = Power(fit[2]);
        return Hull(fit) + 5*Damage(fit) + 2*mobility - 3*Math.Max(0,Power(opponent[2])-mobility);
    }
    public int Pick()
    {
        int[] target = Fit(player);
        int best = -1, high = int.MinValue;
        foreach(int id in player)
        {
            var trial = new List<int>(rival){id};
            int score = Score(Fit(trial),target)*100 + Power(id);
            if(score>high){high=score;best=id;}
        }
        return best;
    }
    public bool Claim(bool won, int id)
    {
        var from = won ? rival : player;
        var to = won ? player : rival;
        if(to.Contains(id) || !from.Remove(id)) return false;
        to.Add(id);
        return true;
    }
    public int Smash(int index)
    {
        if(index<0 || index>=30 || (cleared & (1<<index))!=0) return -1;
        cleared |= 1<<index;
        int part = 100+index*10+index%9;
        player.Add(part);
        return part;
    }
}
