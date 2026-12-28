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
