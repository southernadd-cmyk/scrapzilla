using UnityEngine;
using System.Collections.Generic;

// The operator's display: phosphor readouts over the live view, amber for whatever a switch press will do.
public partial class Yard
{
    static readonly Color Ink=new Color(.018f,.028f,.030f,1), Phosphor=new Color(.36f,1,.72f,1), Ice=new Color(.80f,.97f,.90f,1),
        Amber=new Color(1,.68f,.18f,1), Alarm=new Color(1,.36f,.22f,1), Dim=new Color(.36f,1,.72f,.30f);
    GUIStyle letter, frameFill, frameEdge;
    readonly Dictionary<string,Texture2D> art=new Dictionary<string,Texture2D>();
    readonly GUIContent words=new GUIContent();
    Font bold, medium;
    float lit;
    int lastCursor=-1;
    Texture2D Art(string n)
    {
        if(!art.TryGetValue(n,out var t))art[n]=t=Resources.Load<Texture2D>("Fx/"+n);
        return t;
    }
    static Color Fade(Color c,float a){c.a*=a;return c;}
    void Sprite(string n,float x,float y,float w,float h,Color c,float turn=0)
    {
        var keep=GUI.matrix;
        if(turn!=0)
        {
            var mid=new Vector3(x+w/2,y+h/2,0);
            GUI.matrix=keep*Matrix4x4.TRS(mid,Quaternion.Euler(0,0,turn),Vector3.one)*Matrix4x4.Translate(-mid);
        }
        GUI.color=c.linear;GUI.DrawTexture(new Rect(x,y,w,h),Art(n));GUI.color=Color.white;GUI.matrix=keep;
    }
    void Block(float x,float y,float w,float h,Color c)
    {
        GUI.color=c.linear;GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);GUI.color=Color.white;
    }
    void Plate(float x,float y,float w,float h,Color fill,Color edge)
    {
        if(frameFill==null)
        {
            frameFill=new GUIStyle{border=new RectOffset(32,32,32,32)};frameFill.normal.background=Art("hud_fill");
            frameEdge=new GUIStyle{border=new RectOffset(32,32,32,32)};frameEdge.normal.background=Art("hud_edge");
        }
        if(Event.current.type!=EventType.Repaint)return;
        // the art carries an 8px margin for its glow
        var r=new Rect(x-8,y-8,w+16,h+16);
        GUI.color=fill.linear;frameFill.Draw(r,false,false,false,false);
        GUI.color=edge.linear;frameEdge.Draw(r,false,false,false,false);
        GUI.color=Color.white;
    }
    void Line(float x,float y,float w,string value,int px,Color c,int align=-1,bool heavy=true,bool shadow=true)
    {
        if(letter==null)
        {
            bold=Resources.Load<Font>("Font/SairaCondensed-Bold");medium=Resources.Load<Font>("Font/SairaCondensed-SemiBold");
            letter=new GUIStyle{wordWrap=false,clipping=TextClipping.Overflow};
        }
        letter.font=heavy?bold:medium;
        letter.alignment=align==0?TextAnchor.MiddleCenter:align<0?TextAnchor.MiddleLeft:TextAnchor.MiddleRight;
        letter.fontSize=px;words.text=value;
        while(letter.fontSize>13&&letter.CalcSize(words).x>w)letter.fontSize--;
        if(shadow)
        {
            letter.normal.textColor=new Color(0,0,0,.72f*c.a);
            GUI.Label(new Rect(x+1.4f,y+1.8f,w,px+10),words,letter);
        }
        letter.normal.textColor=c;
        GUI.Label(new Rect(x,y,w,px+10),words,letter);
    }
    void Cells(float x,float y,float w,float value,float ghost,int count,Color c,bool mirror)
    {
        float step=w/count;
        for(int i=0;i<count;i++)
        {
            float f=(i+.5f)/count;
            var tone=f<=value?c:f<=ghost?new Color(1,1,1,.9f):new Color(1,1,1,.13f);
            float at=mirror?x+w-(i+1)*step:x+i*step;
            Sprite("hud_cell",at-1,y,step+4,17,tone);
        }
    }
    bool Project(Vector3 p,float w,float h,out Vector2 at)
    {
        var v=eye.GetComponent<Camera>().WorldToViewportPoint(p);
        at=new Vector2(v.x*w,(1-v.y)*h);
        return v.z>.3f;
    }
    void Fighter(bool left,float w,string name,int value,int most,float bar,Color c)
    {
        float x=left?26:w-26-336;
        float tx=left?x+68:x;
        Line(tx,8,268,name,20,c,left?-1:1,false);
        Line(tx,24,268,value.ToString(),42,Color.white,left?-1:1);
        Line(tx+(left?74:0),36,268-74,"/ "+most+" HEALTH",15,Fade(c,.85f),left?-1:1,false);
        Cells(tx,72,268,(float)value/most,bar/most,most,value*3<most?Alarm:c,!left);
    }
    static readonly Color[] ActTone={new Color(1,.50f,.38f,1),new Color(1,.80f,.35f,1),new Color(.52f,.80f,1,1)};
    void Joint(float x,string name,int left)
    {
        if(left==0){Line(x,91,136,name+" BROKEN",15,Alarm,-1,false);return;}
        Line(x,91,62,name,15,Amber,-1,false);
        for(int i=0;i<3;i++)Sprite("hud_cell",x+60+i*18,95,22,13,left>i?Amber:new Color(1,1,1,.16f));
    }
    void Reticle(float w,float h)
    {
        if(!Project(foe.position+Vector3.up*1.25f,w,h,out var c)||!Project(foe.position+Vector3.up*2.6f,w,h,out var top))return;
        float r=Mathf.Clamp((c.y-top.y)*1.25f,56,170),pulse=Mathf.Sin(Time.time*2.4f)*3;
        var tone=Fade(Color.white,.85f);
        float s=r*.62f,o=r+pulse;
        Sprite("hud_bracket",c.x-o,c.y-o,s,s,tone);Sprite("hud_bracket",c.x+o-s,c.y-o,s,s,tone,90);
        Sprite("hud_bracket",c.x+o-s,c.y+o-s,s,s,tone,180);Sprite("hud_bracket",c.x-o,c.y+o-s,s,s,tone,270);
        float g=r*.70f-pulse,q=24;
        Sprite("hud_arrow",c.x-q/2,c.y-g-q/2,q,q,tone);Sprite("hud_arrow",c.x-q/2,c.y+g-q/2,q,q,tone,180);
        Sprite("hud_arrow",c.x-g-q/2,c.y-q/2,q,q,tone,270);Sprite("hud_arrow",c.x+g-q/2,c.y-q/2,q,q,tone,90);
        Sprite("hud_diamond",c.x-13,c.y-13,26,26,tone);
        float k=r*2.5f;Sprite("hud_ring",c.x-k/2,c.y-k/2,k,k,Fade(Phosphor,.55f));
    }
    void Popups(float w,float h)
    {
        for(int i=popups.Count-1;i>=0;i--)
        {
            var p=popups[i];float t=Time.time-p.born;
            if(t>1.5f){popups.RemoveAt(i);continue;}
            if(!Project(p.at,w,h,out var at))continue;
            float grow=t<.12f?1.7f-5.8f*t:1,a=Mathf.Clamp01((1.5f-t)*2.6f);
            Line(at.x-160,Mathf.Max(118,at.y-40-26*(1-Mathf.Exp(-3*t))),320,p.text,Mathf.RoundToInt(58*grow),Fade(p.color,a),0);
        }
    }
    void Update2D()
    {
        if(cursor!=lastCursor){lastCursor=cursor;lit=0;}
        lit=Mathf.MoveTowards(lit,1,Time.unscaledDeltaTime*7);
        barHero=Mathf.MoveTowards(barHero,shownHero,Time.deltaTime*5);barRival=Mathf.MoveTowards(barRival,shownRival,Time.deltaTime*5);
    }
    readonly Vector2[] tags=new Vector2[3];
    void OnGUI()
    {
        if(ours==null||!eye)return;
        bool paint=Event.current.type==EventType.Repaint;
        if(paint)Update2D();
        float scale=Mathf.Min(Screen.width/1080f,Screen.height/630f);
        GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
        float w=Screen.width/scale,h=Screen.height/scale;
        if(paint)
        {
            Panels(w,h);
            if(fight)
            {
                if(!resolving)Reticle(w,h);
                Sprite("hud_target",26,16,60,60,Phosphor,Time.time*14);Sprite("hud_target",w-86,16,60,60,Amber,Time.time*-14);
            }
            if(!bay&&!fight&&!choosing&&!smashing&&!ready)Tags(w,h);
            Popups(w,h);
        }
        int count=Choices().Length;
        for(int i=0;i<count;i++)if(GUI.Button(Slot(i,count,w,h,fight),"",GUIStyle.none)){Choose(i);break;}
    }
    static Rect Slot(int i,int count,float w,float h,bool tall){float step=(w-32)/count;return new Rect(20+i*step,tall?h-139:h-113,step-8,tall?100:74);}
    RenderTexture onBlack, onWhite;
    int painted, settle;
    bool fontMoved, listening;
    // The panels are painted twice, on black and on white, only when they change. The lens lays them over the view.
    void Panels(float w,float h)
    {
        if(!listening){listening=true;Font.textureRebuilt+=_=>fontMoved=true;}
        var k=new System.HashCode();
        k.Add(fight);k.Add(resolving);k.Add(bay);k.Add(routes);k.Add(briefing);k.Add(settings);k.Add(smashing);k.Add(scan);
        k.Add(cursor);k.Add(lit);k.Add(note);k.Add(shownHero);k.Add(shownRival);k.Add(barHero);k.Add(barRival);k.Add(st.heat);k.Add(st.last);k.Add(st.arm);k.Add(st.leg);k.Add(st.up);k.Add(round);
        k.Add(data.player.Count);k.Add(data.wins);k.Add(data.losses);k.Add(ours);k.Add(theirs);
        foreach(var c in Choices())k.Add(c);
        int now=k.ToHashCode();
        if(!onBlack||onBlack.width!=Screen.width||onBlack.height!=Screen.height||!onBlack.IsCreated())
        {
            if(onBlack){onBlack.Release();Destroy(onBlack);onWhite.Release();Destroy(onWhite);}
            onBlack=new RenderTexture(Screen.width,Screen.height,0,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB){filterMode=FilterMode.Bilinear};
            onWhite=new RenderTexture(Screen.width,Screen.height,0,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB){filterMode=FilterMode.Bilinear};
            onBlack.Create();onWhite.Create();settle=2;
        }
        // A second pass a frame later catches letters that were still being added to the font.
        if(now!=painted||fontMoved){painted=now;settle=2;fontMoved=false;}
        if(settle==0)return;
        settle--;
        var screen=RenderTexture.active;
        foreach(var sheet in new[]{onBlack,onWhite})
        {
            RenderTexture.active=sheet;
            GL.Clear(false,true,sheet==onBlack?Color.black:Color.white);
            PaintPanels(w,h);
        }
        RenderTexture.active=screen;
        lens.onBlack=onBlack;lens.onWhite=onWhite;
    }
    void PaintPanels(float w,float h)
    {
        // soft falloff behind text instead of solid bars, so the yard fills the screen
        Sprite("hud_shade",0,h-232,w,232,Fade(Ink,.93f));
        var keep=GUI.matrix;
        GUI.matrix=keep*Matrix4x4.TRS(new Vector3(0,128,0),Quaternion.identity,new Vector3(1,-1,1));
        Sprite("hud_shade",0,0,w,128,Fade(Ink,.78f));GUI.matrix=keep;
        if(fight)
        {
            Fighter(true,w,"CRUSHER",Mathf.RoundToInt(shownHero),rules.hull,barHero,Phosphor);
            Fighter(false,w,"COMPACTOR  /  "+Bout.Moods[mood].ToUpper(),Mathf.RoundToInt(shownRival),rules.foe,barRival,Amber);
            float pw=384,px=w/2-pw/2;
            Plate(px,10,pw,72,Fade(Ink,.74f),Fade(resolving?Phosphor:Alarm,.8f));
            Line(px,9,pw,resolving?"EXCHANGE":st.up>0?"BOOSTED! WHAT WILL IT DO?":"WHAT WILL IT DO?",16,resolving?Phosphor:Alarm,0,false);
            if(resolving)Line(px+10,38,pw-20,note,24,Color.white,0);
            else
            {
                float at=px+12;
                foreach(int r in Likely())
                {
                    float wide=(pw-24)*tell[r]/10f;
                    Block(at,31,wide-2,46,ActTone[r]);
                    Line(at+4,28,wide-10,Bout.Acts[r].ToUpper(),21,Ink,0,true,false);
                    Line(at+4,50,wide-10,tell[r]+" IN 10",20,Ink,0,true,false);
                    at+=wide;
                }
            }
            // heat: a gamble, so it changes colour the moment it starts paying
            var warm=st.heat>=3?Alarm:st.heat>=2?Amber:Phosphor;
            Block(px+20,88,344,22,Fade(Ink,.6f));
            Line(px+6,87,78,"HEAT",16,warm,1,false);
            for(int i=0;i<Bout.Limit;i++)Sprite("hud_cell",px+92+i*36,89,42,20,st.heat>i?warm:new Color(1,1,1,.16f));
            Line(px+246,87,130,st.heat>=2?"HITS +"+Bout.Hot:"",16,warm,-1);
            Block(w-368,92,286,20,Fade(Ink,.72f));
            if(st.last<Bout.Vent)Block(88,92,280,20,Fade(Ink,.72f));
            if(st.last<Bout.Vent)Line(94,91,268,Bout.Moves[st.last].ToUpper()+" AGAIN COSTS +2 HEAT",15,Ice,-1,false);
            Joint(w-362,"WEAPON",st.arm);Joint(w-222,"DRIVE",st.leg);
        }
        else
        {
            Line(28,10,300,"SCRAPZILLA",44,Color.white);
            Line(30,52,300,"BREAKER'S YARD  01",16,Amber,-1,false);
            Line(w-440,14,412,data.player.Count+" PARTS     "+data.wins+" WON     "+data.losses+" LOST",20,Ice,1,false);
        }
        if(bay)Readout(w,h);
        Commands(w,h);
    }
    // Nearest three wrecks only, and never two labels on top of each other.
    void Tags(float w,float h)
    {
        int shown=0;float past=0;
        while(shown<3)
        {
            int best=-1;float near=22;
            for(int i=0;i<30;i++)
            {
                if(!junk[i])continue;
                float d=Vector3.Distance(junk[i].position,hero.position);
                if(d>past&&d<near){near=d;best=i;}
            }
            if(best<0)return;
            past=near;
            if(!Project(junk[best].position+Vector3.up*2.5f,w,h,out var at)||at.x<90||at.x>w-90||at.y<100||at.y>h-190)continue;
            bool clash=false;for(int k=0;k<shown;k++)clash|=Mathf.Abs(tags[k].x-at.x)<230&&Mathf.Abs(tags[k].y-at.y)<34;
            if(clash)continue;
            tags[shown++]=at;
            bool better=Roster.Power(best%9)>Roster.Power(ours[best%3]);var tone=Fade(better?Amber:Ice,Mathf.Clamp01((22-near)/5));
            Sprite("hud_arrow",at.x-11,at.y-6,22,22,tone);
            Line(at.x-110,at.y-34,220,Roster.Names[best%9].ToUpper()+(better?"  UPGRADE":""),17,tone,0,false);
        }
    }
    void Readout(float w,float h)
    {
        float x=w-392,y=Mathf.Max(92,(h-352)/2-52),pw=362;
        var tone=briefing?Amber:Phosphor;
        Plate(x,y,pw,344,Fade(Ink,.80f),Fade(tone,.75f));
        Line(x+24,y+12,pw-48,routes?"SALVAGE MAP":briefing?"YARD CUP  /  RIVAL":"ASSEMBLY BAY",17,tone,-1,false);
        Line(x+24,y+32,pw-48,(routes?"Pick a route":briefing?"Compactor":"Crusher").ToUpper(),44,Color.white);
        var fit=briefing?theirs:ours;
        for(int i=0;i<3;i++)
        {
            float row=y+92+i*58;
            Block(x+24,row,pw-48,1,Fade(tone,.28f));
            Line(x+24,row+4,pw-48,routes?lanes[i].ToUpper():new[]{"WEAPON","HULL","DRIVE"}[i],15,Fade(tone,.95f),-1,false);
            Line(x+24,row+21,pw-48,routes?Offer(i):Label(fit[i]),25,Color.white,-1,false);
        }
        float b=y+270;
        if(routes){Line(x+24,b+16,pw-48,"Next wreck and its part power",18,Ice,-1,false);return;}
        // the numbers the fight actually uses
        var b_=rules;
        string[] head=briefing?new[]{"HEALTH","SMASH","RUSH"}:new[]{"HEALTH","STRIKE","BRACE","SLIP"};
        int[] val=briefing?new[]{b_.foe,b_.smash,b_.rush}:new[]{b_.hull,b_.stop,b_.brace,b_.slip},most=briefing?new[]{22,8,5}:new[]{15,6,6,5};
        float gap=(pw-40)/head.Length;
        for(int i=0;i<head.Length;i++)
        {
            float cx=x+24+i*gap;
            Line(cx,b-2,gap,head[i],14,Fade(tone,.95f),-1,false);
            Line(cx,b+12,gap,val[i].ToString(),28,Color.white);
            Cells(cx,b+48,gap-12,(float)val[i]/most[i],0,6,tone,false);
        }
    }
    void Commands(float w,float h)
    {
        string say=fight&&resolving?"":settings?"Choose a switch mode, scan interval or speech setting.":briefing?"Today it's a "+Bout.Moods[mood]+": it "+Bout.Habits[mood]+". Winner takes a part.":routes?"Drive to a wreck, then smash it to salvage the part.":note;
        Line(26,fight?h-180:h-154,w-52,say,23,Color.white,0,false);
        var list=Choices();
        bool idle=smashing||resolving;
        for(int i=0;i<list.Length;i++)
        {
            var r=Slot(i,list.Length,w,h,fight);
            bool hot=i==cursor&&!idle;
            float a=idle?.35f:1;
            if(hot)
            {
                float swell=1.5f+2.5f*Ease(lit);
                Sprite("glow",r.x-30,r.y-26,r.width+60,r.height+52,Fade(Amber,.34f));
                Plate(r.x-swell,r.y-swell,r.width+swell*2,r.height+swell*2,Amber,new Color(1,.93f,.72f,1));
            }
            else Plate(r.x,r.y,r.width,r.height,Fade(Ink,.78f*a),Fade(Phosphor,.42f*a));
            string title=list[i];
            if(fight)
            {
                var lines=Outcomes(i,out bool burns);
                Line(r.x+12,r.y+4,r.width-24,burns?title.ToUpper()+": OVERHEATS":title.ToUpper(),27,hot?Ink:Fade(burns?Alarm:Color.white,a),0,true,!hot);
                for(int k=0;k<lines.Count;k++)Line(r.x+10,r.y+38+k*25,r.width-20,lines[k],20,hot?Ink:Fade(k==0?Color.white:Ice,a),0,false,!hot);
            }
            else Line(r.x+12,r.y+18,r.width-24,title.ToUpper(),28,hot?Ink:Fade(Color.white,a),0,true,!hot);
            if(hot)Sprite("hud_arrow",r.x+r.width/2-9,r.y-17,18,18,Amber);
        }
        Line(20,h-32,w-40,scan?"ONE SWITCH   /   ENTER selects":"TWO SWITCHES   /   SPACE moves   /   ENTER selects",16,Fade(Ice,.85f),0,false);
    }
}
