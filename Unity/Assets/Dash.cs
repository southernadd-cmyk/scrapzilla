using UnityEngine;
using System.Collections.Generic;
using System.Linq;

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
        if(own.highContrast)fill.a=edge.a=1;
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
        // High contrast: full-strength letters on solid black.
        bool strong=own.highContrast&&shadow;if(strong&&c.a>.2f)c=new Color(Mathf.Max(c.r,.55f),Mathf.Max(c.g,.55f),Mathf.Max(c.b,.55f),1);
        while(letter.fontSize>13&&letter.CalcSize(words).x>w)letter.fontSize--;
        if(strong&&value!=""&&Event.current.type==EventType.Repaint)
        {
            var size=letter.CalcSize(words);float left=align<0?x:align==0?x+(w-size.x)/2:x+w-size.x;
            Block(left-6,y+2,size.x+12,px+6,Color.black);
        }
        else if(shadow)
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
    void Popups(float w,float h)
    {
        for(int i=popups.Count-1;i>=0;i--)
        {
            var p=popups[i];float t=Time.time-p.born;
            if(t>1.5f){popups.RemoveAt(i);continue;}
            if(!Project(p.at,w,h,out var at))continue;
            float grow=t<.12f&&!own.reducedMotion?1.7f-5.8f*t:1,a=Mathf.Clamp01((1.5f-t)*2.6f);
            Line(at.x-160,Mathf.Max(118,at.y-40-26*(1-Mathf.Exp(-3*t))),320,p.text,Mathf.RoundToInt(p.size*grow),Fade(p.color,a),0);
        }
    }
    void Update2D()
    {
        int at=stage==Stage.Fight?cursor+st.turn*10:cursor;
        if(at!=lastCursor){lastCursor=at;lit=0;}
        lit=Mathf.MoveTowards(lit,1,Time.unscaledDeltaTime*7);
    }
    float[] spots=new float[0];
    readonly List<Rect> tags=new List<Rect>();
    void OnGUI()
    {
        if(run==null||!eye||!hero)return;
        bool paint=Event.current.type==EventType.Repaint;
        if(paint)Update2D();
        float scale=Mathf.Min(Screen.width/1080f,Screen.height/630f)*Big;
        GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
        float w=Screen.width/scale,h=Screen.height/scale;
        int count=Choices().Length;
        if(paint)
        {
            Place(count,w,h);
            Panels(w,h);
            if(stage==Stage.Fight&&page!=Page.Help&&page!=Page.Collection)Overlay(w,h);
            Popups(w,h);
        }
        if(smashing||resolving||stage==Stage.Drive)return;
        for(int i=0;i<tags.Count&&i<count;i++)if(GUI.Button(tags[i],"",GUIStyle.none)){Choose(i);break;}
    }
    // Choices sit along the bottom, except in a fight, where each one sits on the space it uses.
    void Place(int count,float w,float h)
    {
        tags.Clear();
        if(stage!=Stage.Fight||settings){float step=(w-32)/count;for(int i=0;i<count;i++)tags.Add(new Rect(20+i*step,h-113,step-8,74));}
        else
        {
            var used=new int[Brawl.N];
            foreach(var o in options)
            {
                Project(Spot(o.x)+Vector3.back*1.3f,w,h,out var at);
                float tw=98/Big;tags.Add(new Rect(at.x-tw/2,at.y+4+used[o.x]*51,tw,48));used[o.x]++;
            }
            tags.Add(new Rect(20,h-64,104,44));
        }
        if(spots.Length!=tags.Count*2)spots=new float[tags.Count*2];
        for(int i=0;i<tags.Count;i++){spots[i*2]=tags[i].center.x/w;spots[i*2+1]=tags[i].center.y/h;}
    }
    void Hearts(float x,float y,int value,int most,Color c)
    {
        const float d=13;float from=x-most*d/2;
        for(int i=0;i<most;i++)Sprite("hud_cell",from+i*d-1,y,d+4,13,i<value?c:new Color(1,1,1,.18f));
    }
    // Drawn live over the view: who is who, who is about to be hit, and what you can do where.
    void Overlay(float w,float h)
    {
        foreach(var p in cast)
        {
            var a=p.Value;
            if(!a.t||!Project(Spot(a.x)+Vector3.up*(a.k=="D"?1.55f:a.k=="K"?2.75f:2.2f),w,h,out var at)||a.lift<-.2f)continue;
            if(p.Key==Brawl.Me){Hearts(at.x,at.y-14,a.hp,st.max,a.hp<=1?Alarm:Phosphor);Line(at.x-60,at.y-36,120,"YOU",17,Phosphor,0);continue;}
            if(a.k=="D"){Line(at.x-60,at.y-22,120,"FUEL",15,Alarm,0,false);continue;}
            var kind=Brawl.Kinds[a.k];
            Hearts(at.x,at.y-14,a.hp,Brawl.Health(st,a.k),Amber);
            Line(at.x-70,at.y-36,140,kind.name.ToUpper()+(a.bare?" / OPEN":a.k=="K"&&a.hp<=4?" / ENRAGED":""),17,a.k=="K"&&a.hp<=4?Alarm:Color.white,0);
            Line(at.x-50,at.y-52,100,a.wait>0?"STUNNED":Brawl.Parts[a.part].name,15,a.wait>0?Ice:Amber,0,false);
        }
        if(ram&&Project(Spot(st.press)+new Vector3(0,5.75f,0),w,h,out var top))
        {
            bool now=st.slam==1;
            Line(top.x-90,Mathf.Max(84,top.y-24),180,resolving?"CRUSHER":now?"CRUSHER: NOW":"CRUSHER IN "+st.slam,18,now?Alarm:Amber,0);
        }
        if(resolving||settings)return;
        void Sign(float x,string word)
        {
            if(Project(Spot(x)+new Vector3(0,.05f,1.75f),w,h,out var p))Line(p.x-60,p.y-24,120,word,15,Amber,0,false);
        }
        if(st.oil>=0)Sign(st.oil,"OIL");
        if(st.goal=="hold")Sign(st.spot,"HOLD "+st.held+" OF "+Brawl.Hold);
        foreach(int c in st.crates)Sign(c,"CRATE");
        if(st.wire>=0)Sign(st.wire,"LIVE WIRE");
        if(st.belt!=0)Sign(st.belt>0?7.2f:.8f,st.belt>0?"BELT MOVES RIGHT":"BELT MOVES LEFT");
        if(st.pit){Sign(-.75f,"DROP");Sign(8.75f,"DROP");}
        for(int i=0;i<Brawl.N;i++)
        {
            if(danger[i]==0)continue;
            Project(Spot(i)+new Vector3(-.6f,.35f,-1.05f),w,h,out var at);
            Block(at.x-20,at.y-17,42,31,new Color(1,.55f,.4f,1));Block(at.x-18,at.y-15,38,27,new Color(.72f,.06f,.03f,1));
            Line(at.x-19,at.y-20,40,"-"+danger[i],24,Color.white,0);
        }
        for(int i=0;i<tags.Count;i++)
        {
            var r=tags[i];bool hot=i==cursor;string word=i<options.Count?ChoiceLabel(options[i]).ToUpper():"MENU";
            if(hot)
            {
                float s=1+2*Ease(lit);
                Sprite("glow",r.x-22,r.y-20,r.width+44,r.height+40,Fade(Hot,.45f));
                Plate(r.x-s,r.y-s,r.width+s*2,r.height+s*2,Hot,Color.Lerp(Hot,Color.white,.7f));
            }
            else Plate(r.x,r.y,r.width,r.height,Fade(Ink,.86f),Fade(Phosphor,.7f));
            if(i<options.Count&&options[i].d!=0)
            {
                int space=word.LastIndexOf(' ');
                Line(r.x+6,r.y-1,r.width-12,word.Substring(0,space),22,hot?Ink:Color.white,0,true,!hot);
                Line(r.x+6,r.y+21,r.width-12,word.Substring(space+1),17,hot?Ink:Color.white,0,true,!hot);
            }
            else Line(r.x+6,r.y+8,r.width-12,word,22,hot?Ink:Color.white,0,true,!hot);
        }
    }
    RenderTexture onBlack, onWhite;
    int painted, settle;
    bool fontMoved, listening;
    // The panels are painted twice, on black and on white, only when they change. The lens lays them over the view.
    void Panels(float w,float h)
    {
        if(!listening){listening=true;Font.textureRebuilt+=_=>fontMoved=true;}
        var k=new System.HashCode();
        k.Add((int)stage);k.Add(resolving);k.Add((int)page);k.Add(parked);k.Add(paused);k.Add(ownVersion);k.Add(smashing);k.Add(scan);k.Add(cursor);k.Add(stage==Stage.Fight?1:lit);k.Add(note);
        k.Add(collectionSlot);k.Add(collectionPage);k.Add(book.Found);k.Add(book.Upgraded);k.Add(comparing);k.Add(alternative);k.Add(run.bag.Count);k.Add(run.picks);k.Add(run.mom);k.Add(run.wins);k.Add(run.n);k.Add(st?.turn??0);foreach(int p in run.kit)k.Add(p);k.Add(run.yard.GetHashCode());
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
        if(own.highContrast)Block(0,h-166,w,166,Color.black);
        Sprite("hud_shade",0,h-232,w,232,Fade(Ink,.93f));
        var keep=GUI.matrix;
        GUI.matrix=keep*Matrix4x4.TRS(new Vector3(0,128,0),Quaternion.identity,new Vector3(1,-1,1));
        Sprite("hud_shade",0,0,w,128,Fade(Ink,.78f));GUI.matrix=keep;
        if(stage==Stage.Fight)FightPanels(w,h);
        else
        {
            Line(28,10,300,"SCRAPZILLA",44,Color.white);
            Line(30,52,300,stage==Stage.Champion?"CHAMPION OF THE YARD":"YARD "+run.n+" OF "+Brawl.Yards,16,Amber,-1,false);
            Line(w-440,14,412,run.bag.Distinct().Count()+" OF 27 PARTS     "+run.wins+(run.wins==1?" YARD CLEARED":" YARDS CLEARED"),20,Ice,1,false);
        }
        if(settings||stage!=Stage.Fight)
        {
            if(page==Page.Collection)CollectionCard(w,h);
            else if(page==Page.Help||(stage<=Stage.Road||stage==Stage.Salvage)&&!settings)Card(w,h);
            Commands(w,h);
        }
    }
    string DealProgress()=>YardWords.DealProgress(st,run.yard);
    string Deal(Brawl.Yard y)=>YardWords.Deal(y);
    void FightPanels(float w,float h)
    {
        Line(28,8,420,"YARD "+run.n+" OF "+Brawl.Yards+"  /  "+Brawl.Crews[run.yard.crew].name.ToUpper(),26,Color.white);
        string wait="";
        if(st.arm>1)wait+=Brawl.Parts[run.kit[0]].name+" ready in "+(st.arm-1)+".  ";
        if(st.body>1)wait+=Brawl.Parts[run.kit[1]].name+" ready in "+(st.body-1)+".  ";
        if(st.legs>1)wait+=Brawl.Parts[run.kit[2]].name+" ready in "+(st.legs-1)+".  ";
        if(st.charge>0)wait+="Next hit +"+st.charge+".";
        Line(28,40,460,wait==""?"All parts ready":wait,18,wait==""?Fade(Phosphor,.85f):Amber,-1,false);
        Line(28,62,460,st.fuel>0?"Fuel for "+st.fuel+(st.fuel==1?" turn":" turns"):"OUT OF FUEL: lose 1 health a turn",18,st.fuel<=4?Alarm:Fade(Ice,.8f),-1,false);
        bool full=st.mom>=Brawl.Full;
        Line(28,86,200,full?"OVERDRIVE READY":"MOMENTUM",18,full?Amber:Fade(Phosphor,.85f),-1,full);
        for(int i=0;i<Brawl.Full;i++)Sprite("hud_cell",(full?166:122)+i*21,91,25,18,i<st.mom?full?Amber:Phosphor:new Color(1,1,1,.16f));
        string goal=Brawl.Goals[st.goal].ToUpper();
        if(st.goal=="hold")goal+="  ("+st.held+" OF "+Brawl.Hold+")";if(st.goal=="heist")goal+="  ("+(3-st.crates.Count)+" OF 3)";
        Line(w-488,6,460,goal,24,Amber,1);
        Line(w-488,34,460,st.next.Count==0?"NO MORE COMING":st.next.Count+" MORE COMING: "+string.Join(", ",st.next.Take(3).Select(Name))+(st.next.Count>3?"...":""),18,Ice,1,false);
        bool met=Brawl.Met(st,run.yard);
        Line(w-488,56,460,"BONUS PART: "+Deal(run.yard)+"  ("+DealProgress()+")",18,met?Phosphor:Fade(Ice,.6f),1,false);
        if(resolving){Line(20,h-80,w-40,note.ToUpper(),34,Color.white,0);return;}
        if(settings)return;
        // Resting before the first choice: what just happened, or what you are here to do.
        var say=cursor<0?new[]{"Your turn",note!=""?note:Brawl.Goals[st.goal]}:Detail(cursor);
        bool bad=say[1].ToLower().Contains("you take")||say[1].ToLower().Contains("you are wrecked");
        Line(134,h-94,w-268,say[0],19,Ice,0,false);
        Line(134,h-71,w-268,say[1],28,bad?new Color(1,.62f,.5f,1):Color.white,0);
        Line(134,h-34,w-268,Tip(),17,Fade(Ice,.85f),0,false);
    }
    // The bay's screen: your parts while you fit them, the yard while you choose where to go.
    void ComparisonCard(float w,float h)
    {
        const float width=432;
        float x=w-width-26, top=62, height=Mathf.Min(364,h-top-158);
        Plate(x,top,width,height,Fade(Ink,.94f),Phosphor);
        float l=x+18, span=width-36;
        Line(l,top+6,span,Slots[comparing].ToUpper()+"   /   "+Aim(run.yard).ToUpper(),22,Amber);
        Line(l,top+34,span,"Turn 1: best damage and move may be separate",18,Ice,-1,false);
        float row=(height-62)/2;
        for(int i=0;i<2;i++)
        {
            var p=i==0?currentPart:sparePart;
            float y=top+60+i*row;
            Block(l,y,span,1,Fade(Phosphor,.5f));
            Line(l,y+3,span,i==0?"FITTED":"ALTERNATIVE "+(alternative+1)+" OF "+spares.Length,16,i==0?Phosphor:Amber);
            Line(l,y+23,span,Title(p.part),25,Color.white);
            Line(l,y+52,span,p.Stats,20,Amber);
            Line(l,y+78,span,Brawl.Parts[p.part].does,18,Ice,-1,false);
            if(Mk(p.part)>1)Line(l,y+100,span,"Mk 2: "+Brawl.Parts[p.part].two,17,Phosphor,-1,false);
        }
    }

    void CollectionCard(float w,float h)
    {
        float pw=Mathf.Min(w-64,760),ph=Mathf.Min(340,h-238),x=(w-pw)/2,y=68;
        Plate(x,y,pw,ph,Fade(Ink,.97f),Phosphor);
        Line(x+22,y+8,pw-44,collectionSlot<0?"PARTS COLLECTION":Slots[collectionSlot].ToUpper()+" COLLECTION",32,Amber);
        Line(x+22,y+48,pw-44,collectionSlot<0?book.Summary():book.Category(collectionSlot),22,Color.white);
        float row=(ph-104)/3;
        if(collectionSlot<0)
        {
            for(int i=0;i<3;i++)
            {
                float at=y+80+i*row;
                Block(x+18,at,pw-36,1,Fade(Phosphor,.45f));
                Line(x+22,at+3,pw*.35f,Slots[i],24,Color.white);
                Line(x+pw*.37f,at+3,pw*.58f,book.Category(i),22,Phosphor,1,false);
            }
            Line(x+22,y+ph-27,pw-44,"Across runs. Your equipment starts fresh each run.",16,Ice,-1,false);
        }
        else
        {
            var parts=CollectionParts();
            for(int i=0;i<parts.Length;i++)
            {
                int p=parts[i];float at=y+80+i*row;
                Block(x+18,at,pw-36,1,Fade(Phosphor,.45f));
                Line(x+22,at+3,pw*.60f,Brawl.Parts[p].name,24,Color.white);
                Line(x+pw*.62f,at+3,pw*.34f,book.Mark(p),20,book.best[p]>0?Phosphor:Ice,1,false);
                if(run.bag.Contains(p))Line(x+22,at+30,pw-44,Mk(p)>1?"Mk 2 owned in this run":"Owned in this run",16,Ice,-1,false);
            }
            Line(x+22,y+ph-27,pw-44,"Page "+(collectionPage+1)+" of 3 · Record only; no parts granted",16,Ice,-1,false);
        }
    }

    void Card(float w,float h)
    {
        if(comparing>=0){ComparisonCard(w,h);return;}
        var rows=new List<string[]>();string over,head;
        bool help=page==Page.Help,road=stage==Stage.Road,look=help||road||stage==Stage.Garage&&cursor==3;
        if(help){over="HOW TO PLAY";head="Scrapzilla";rows.AddRange(Guide);}
        else if(look)
        {
            var y=road?run.roads[Mathf.Min(At,1)]:run.yard;
            over=(road?(At==0?"LEFT ROAD":"RIGHT ROAD"):"NEXT")+"  /  YARD "+y.n+" OF "+Brawl.Yards;head=Brawl.Crews[y.crew].name;
            rows.Add(new[]{"To clear it",Brawl.Goals[y.goal]});
            foreach(var g in Lineup(y))rows.Add(new[]{Name(g.Key)+(g.Count()>1?" x"+g.Count():""),Brawl.Kinds[g.Key].does});
            foreach(var z in y.hazards){var t=Brawl.Hazards[z].Split(':');rows.Add(new[]{t[0],char.ToUpper(t[1].Trim()[0])+t[1].Trim().Substring(1)});}
            rows.Add(new[]{"Bonus part",Deal(y)});
        }
        else if(stage==Stage.Salvage)
        {
            over="CHOOSE "+run.picks+" TO KEEP";head="Salvage";
            if(At<run.salvage.Count)
            {
                int p=run.salvage[At];var part=Brawl.Parts[p];var worn=Brawl.Parts[run.kit[part.slot]];
                rows.Add(new[]{Slots[part.slot],part.name,part.does,Worth(p)});
                rows.Add(new[]{Slots[part.slot]+" fitted now",Title(run.kit[part.slot]),worn.does,Mk(run.kit[part.slot])>1?"Mk 2: "+worn.two:"Second copy: "+worn.two});
            }
        }
        else
        {
            bool wrecks=stage==Stage.Wreck;
            over=wrecks?"PICK ONE WRECK":"GARAGE";head=wrecks?"Salvage":"Scrapzilla";
            for(int i=0;i<3;i++)
            {
                int p=wrecks?run.finds[i]:run.kit[i];var part=Brawl.Parts[p];
                rows.Add(new[]{Slots[i],Title(p),part.does,Mk(p)>1?"Mk 2: "+part.two:"Second copy: "+part.two});
            }
        }
        const float pw=402;float x=w-pw-26,row=look?34:96;
        // Large text leaves less room: tighten the rows so the card always ends above the choices.
        float room=h-158-62;row=Mathf.Min(row,(room-94)/rows.Count);bool brief=!look&&row<88;
        float ph=86+rows.Count*row+8,y0=Mathf.Clamp((h-170-ph)/2+40,62,h-158-ph);
        Plate(x,y0,pw,ph,Fade(Ink,.84f),Fade(look?Amber:Phosphor,.75f));
        Line(x+22,y0+8,pw-44,over,17,look?Amber:Phosphor,-1,false);
        Line(x+22,y0+26,pw-44,head.ToUpper(),42,Color.white);
        for(int i=0;i<rows.Count;i++)
        {
            float at=y0+84+i*row;var r=rows[i];bool on=!look&&cursor>=0&&i==(stage==Stage.Salvage?0:cursor);
            if(on)Block(x+10,at+2,pw-20,row-4,Fade(Hot,.20f));
            Block(x+22,at,pw-44,1,Fade(look?Amber:Phosphor,.28f));
            if(r.Length==2){Line(x+22,at+3,118,r[0].ToUpper(),17,Amber,-1,false);Line(x+144,at+2,pw-166,r[1],19,Color.white,-1,false);continue;}
            Line(x+22,at+3,pw-44,r[0].ToUpper(),15,on?Amber:Phosphor,-1,false);
            Line(x+22,at+18,pw-44,r[1],27,Color.white);
            Line(x+22,at+47,pw-44,r[2],18,Ice,-1,false);
            if(!brief)Line(x+22,at+68,pw-44,r[3],16,r[3].StartsWith("Mk")?Amber:Fade(Ice,.68f),-1,false);
        }
    }
    void Commands(float w,float h)
    {
        Line(26,h-154,w-52,settings?MenuNote():note,23,Color.white,0,false);
        bool idle=smashing||stage==Stage.Drive;
        if(!idle)
        {
            var list=Choices();
            for(int i=0;i<list.Length&&i<tags.Count;i++)
            {
                var r=tags[i];bool hot=i==cursor;
                if(hot)
                {
                    float swell=1.5f+2.5f*Ease(lit);
                    Sprite("glow",r.x-30,r.y-26,r.width+60,r.height+52,Fade(Hot,.34f));
                    Plate(r.x-swell,r.y-swell,r.width+swell*2,r.height+swell*2,Hot,Color.Lerp(Hot,Color.white,.7f));
                }
                else Plate(r.x,r.y,r.width,r.height,Fade(Ink,.78f),Fade(Phosphor,.42f));
                string sub=list[i]=="Menu"?"":stage==Stage.Garage&&!settings?Detail(i)[0]:stage==Stage.Road&&!settings?Detail(i)[0]:stage==Stage.Salvage&&i<run.salvage.Count?Worth(run.salvage[i]).Split(':')[0]:"";
                Line(r.x+12,r.y+(sub==""?18:8),r.width-24,list[i].ToUpper(),28,hot?Ink:Color.white,0,true,!hot);
                if(sub!="")Line(r.x+10,r.y+41,r.width-20,sub,18,hot?Ink:Ice,0,false,!hot);
                if(hot)Sprite("hud_arrow",r.x+r.width/2-9,r.y-17,18,18,Hot);
            }
        }
        Line(20,h-32,w-40,Tip(),17,Fade(Ice,.85f),0,false);
    }
}
