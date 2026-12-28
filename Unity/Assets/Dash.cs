using UnityEngine;

public partial class Yard
{
    static Color Ink=new Color32(13,22,28,246), Slate=new Color32(32,47,55,255),
        Amber=new Color32(255,186,52,255), Ice=new Color32(102,236,209,255);
    GUIStyle letter;
    void Panel(float x,float y,float w,float h,Color c)
    {
        GUI.color=c;
        GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);
        GUI.color=Color.white;
    }
    void Line(float x,float y,float w,string value,int px,Color c,bool centre=false)
    {
        if(letter==null)letter=new GUIStyle(GUI.skin.label){fontStyle=FontStyle.Bold,wordWrap=false};
        letter.alignment=centre?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft;
        letter.normal.textColor=c;
        letter.fontSize=px;
        var label=new GUIContent(value);
        while(letter.fontSize>12 && letter.CalcSize(label).x>w)letter.fontSize--;
        GUI.Label(new Rect(x,y,w,px+12),label,letter);
    }
    void Meter(float x,float y,float w,float f,Color c)
    {
        Panel(x,y,w,9,Slate);
        Panel(x,y,w*Mathf.Clamp01(f),9,c);
    }
    void OnGUI()
    {
        if(ours==null)return;
        float scale=Mathf.Min(Screen.width/1080f,Screen.height/630f);
        GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
        float w=Screen.width/scale,h=Screen.height/scale;
        Panel(0,0,w,64,Ink);
        Panel(0,0,9,64,Amber);
        if(fight)
        {
            Line(20,6,330,"CRUSHER    "+hp,23,Ice);
            Line(w-350,6,330,"COMPACTOR    "+enemyHp,23,Amber);
            Meter(22,45,320,(float)hp/Roster.Hull(ours),Ice);
            Meter(w-348,45,320,(float)enemyHp/Roster.Hull(theirs),Amber);
            Line(w/2-170,5,340,resolving?"EXCHANGE":Forecast,22,Amber,true);
            Line(w/2-170,35,340,"POWER   "+charge+" / 3",15,Ice,true);
            for(int i=0;i<3;i++)Panel(w/2-75+i*52,70,46,10,charge>i?Ice:Slate);
        }
        else
        {
            Line(24,7,238,"SCRAPZILLA",32,Amber);
            Line(264,15,330,"BREAKER'S YARD   /   01",19,Color.white);
            Line(w-410,15,390,data.player.Count+" PARTS      "+data.wins+" WINS      "+data.losses+" LOSSES",19,Ice);
        }
        if(bay)
        {
            float x=w-382,y=(h-345)/2-38;
            Panel(x,y,360,345,Ink);Panel(x,y,360,5,briefing?Amber:Ice);
            Line(x+22,y+16,315,routes?"SALVAGE MAP":briefing?"YARD CUP    /    RIVAL":"ASSEMBLY BAY",18,Ice);
            Line(x+22,y+48,315,routes?"Pick a route":briefing?"Compactor":"Crusher",37,Color.white);
            var fit=briefing?theirs:ours;
            for(int i=0;i<3;i++)
            {
                float row=y+106+i*64;
                Line(x+22,row,310,routes?lanes[i]:new[]{"WEAPON","HULL","DRIVE"}[i],15,Amber);
                Line(x+22,row+21,310,routes?Offer(i):Label(fit[i]),21,Color.white);
            }
            Line(x+22,y+300,315,routes?"Next wreck  /  part power":Roster.Damage(fit)+" ATK    "+Roster.Hull(fit)+" HP    "+Roster.Speed(fit).ToString("0.0")+" SPD",18,Ice);
        }
        Panel(0,h-154,w,154,Ink);
        Line(22,h-148,w-44,settings?"Choose a switch mode, scan interval or speech setting.":briefing?"Winner takes one part. Compactor waits for your choice.":routes?"Drive to a wreck, then smash it to salvage the part.":note,22,Color.white,true);
        var list=Choices();
        float step=(w-32)/list.Length;
        for(int i=0;i<list.Length;i++)
        {
            var r=new Rect(20+i*step,h-105,step-8,65);
            bool hot=i==cursor;
            Panel(r.x,r.y,r.width,r.height,hot?Amber:Slate);
            if(fight)Line(r.x+6,r.y+32,r.width-12,Moves()[i].Detail,17,hot?Ink:Ice,true);
            Line(r.x+8,r.y+(fight?0:13),r.width-16,(hot?">  ":"")+list[i],24,hot?Ink:Color.white,true);
            if(GUI.Button(r,"",GUIStyle.none)){Choose(i);break;}
        }
        Line(10,h-36,w-20,scan?"ONE SWITCH     /     ENTER selects":"TWO SWITCHES     /     SPACE moves     /     ENTER selects",15,Ice,true);
    }
}
