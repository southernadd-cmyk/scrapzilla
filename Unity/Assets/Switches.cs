using UnityEngine;
using System.Runtime.InteropServices;

// Switches, the menu and the player's own settings. The page (hub.js) gathers these from the hub or from this browser.
public partial class Yard
{
    [System.Serializable] class Setup
    {
        public bool auto=true,pause,wait=true,speech=true,highContrast,largeText,reducedMotion,embedded,fresh;
        public int interval=2000,loops=2;public string parking="off",highlight="amber",mode="alone";
    }
    Setup own=new Setup();
    int ownVersion=-1;
    // Where the highlight is: -1 is the resting stop before the first choice, where a press does nothing.
    int cursor=-1,loops;
    bool parked,paused;
    float next;
    enum Page { None, Menu, Settings, Fresh, Help, Collection }
    Page page;
    bool settings=>page!=Page.None;
    bool scan=>own.auto;
    float Delay=>own.interval/1000f;
    int At=>Mathf.Max(cursor,0);

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")] static extern int HubVersion();
    [DllImport("__Internal")] static extern string HubState();
    [DllImport("__Internal")] static extern int HubPress();
    [DllImport("__Internal")] static extern string HubLoad(string record);
    [DllImport("__Internal")] static extern void HubSave(string record,string text);
    [DllImport("__Internal")] static extern void HubChange(string json);
    [DllImport("__Internal")] static extern void HubExit();
#else
    static int HubVersion()=>0;
    static string HubState()=>JsonUtility.ToJson(new Setup());
    static int HubPress()=>Input.GetKeyDown(KeyCode.Space)?1:Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.KeypadEnter)?2:0;
    static string HubLoad(string record)=>PlayerPrefs.GetString("scrapzilla-"+record,"");
    static void HubSave(string record,string text){PlayerPrefs.SetString("scrapzilla-"+record,text);PlayerPrefs.Save();}
    static void HubChange(string json){}
    static void HubExit(){}
#endif
    // Picks up a change of settings the moment the hub sends one.
    void Heed()
    {
        int v=HubVersion();if(v==ownVersion)return;
        bool first=ownVersion<0,was=own.auto;ownVersion=v;
        own=JsonUtility.FromJson<Setup>(HubState());
        if(!own.auto||own.parking=="off")parked=false;
        if(!own.auto)paused=false;
        if(first||was!=own.auto)next=Time.time+Delay;
        if(first&&own.auto&&own.parking=="chosen")parked=true;
        lens.still=own.reducedMotion;
        lightKey=(-1,-1);
    }
    void Rewind(){cursor=-1;loops=0;paused=false;parked=own.auto&&own.parking=="chosen";next=Time.time+Delay;spoken="";}
    void Open(Page p){page=p;Rewind();}

    void Listen()
    {
        int count=Choices().Length,press=HubPress();
        if(cursor>=count)cursor=-1;
        if(press!=0&&(parked||paused))
        {
            // Either switch starts the highlight again, without choosing anything.
            if(parked){loops=0;cursor=0;}
            parked=paused=false;next=Time.time+Delay;return;
        }
        if(press==2)
        {
            if(cursor>=0){Choose(cursor);return;}
            if(scan&&own.parking=="chosen")parked=true;
        }
        if(press==1&&scan&&own.pause){paused=true;return;}
        bool reading=Reading();
        if(press==1||scan&&!parked&&!paused&&!reading&&Time.time>=next){Advance(count);next=Time.time+Delay;}
        if(reading)next=Time.time+Delay;
        SpeakChoice();
    }
    void Advance(int count)
    {
        if(++cursor<count)return;
        cursor=-1;
        if(scan&&own.parking=="auto"&&++loops>=own.loops)parked=true;
    }
    // Names what to do by the switch's job, never by a key, because every player's switches are set up differently.
    string Tip()
    {
        if(parked||paused)return "Press your switch to resume";
        return scan?"Wait for the highlight, then press your switch to choose":"Next switch moves the highlight   /   Select switch chooses";
    }

    string[] MenuChoices()
    {
        switch(page)
        {
            case Page.Settings:return new[]{scan?"Use 2 switches":"Use 1 switch","Scan "+Delay+"s",own.speech?"Speech off":"Speech on","Back"};
            case Page.Fresh:return new[]{"Keep this run","Start again"};
            case Page.Help:return new[]{"Back"};
            case Page.Collection:return collectionSlot<0?new[]{"Weapon","Hull","Drive","Back"}:new[]{"Next page","Read again","Back"};
        }
        return own.embedded?new[]{"Back to game","How to play","Settings","New run","Parts collection","Exit to hub"}:new[]{"Back to game","How to play","Settings","New run","Parts collection"};
    }
    string MenuNote()
    {
        switch(page)
        {
            case Page.Settings:return own.embedded?"Changes here are kept for your player in every game.":"Setup: Space is the Next switch, Enter is the Select switch.";
            case Page.Fresh:return "Start again from the first yard? Your equipment resets, but your collection record stays.";
            case Page.Collection:return collectionSlot<0?"Parts collection · "+book.Summary():Slots[collectionSlot]+" · Page "+(collectionPage+1)+" of 3";
            case Page.Help:return "How to play";
        }
        return stage==Stage.Fight?"Paused. Leaving now starts this yard again next time.":"Paused. Your run is saved.";
    }
    static readonly string[][] Guide={
        new[]{"Your turn","Pick a space to act on. Nothing is timed"},
        new[]{"Red spaces","Are about to be hit"},
        new[]{"Momentum","Make rivals miss, bump or hurt each other"},
        new[]{"Overdrive","Full Momentum hits everyone at once"},
        new[]{"Parts","Wreck rivals to win theirs"},
        new[]{"Garage","Match your gear to the yard"}};
    void ChooseMenu(string pick)
    {
        if(page==Page.Collection)
        {
            if(pick=="Back"){if(collectionSlot<0)Open(Page.Menu);else {collectionSlot=-1;Rewind();}}
            else if(pick=="Next page"){collectionPage=(collectionPage+1)%3;Rewind();}
            else if(pick=="Read again")Rewind();
            else {collectionSlot=System.Array.IndexOf(Slots,pick);collectionPage=0;Rewind();}
            return;
        }
        switch(pick)
        {
            case "Back to game":case "Keep this run":Open(Page.None);return;
            case "How to play":Open(Page.Help);return;
            case "Parts collection":collectionSlot=-1;collectionPage=0;Open(Page.Collection);return;
            case "Settings":Open(Page.Settings);return;
            case "New run":Open(Page.Fresh);return;
            case "Back":Open(Page.Menu);return;
            case "Exit to hub":HubExit();return;
            case "Start again":if(stage==Stage.Fight)ClearLane();page=Page.None;Fresh();return;
        }
        // A changed setting keeps the highlight where it is.
        int keep=cursor;
        if(keep==0)HubChange("{\"autoScan\":"+(scan?"false":"true")+"}");
        if(keep==1)HubChange("{\"scanInterval\":"+(own.interval%5000+1000)+"}");
        if(keep==2)HubChange("{\"ttsEnabled\":"+(own.speech?"false":"true")+"}");
        Heed();Rewind();cursor=keep;parked=false;
    }

    // Display settings. The highlight colour is the player's; amber is the game's own.
    Color Hot=>own.highlight=="yellow"?new Color(1,.88f,.10f,1):own.highlight=="cyan"?new Color(.20f,.93f,1,1):own.highlight=="white"?Color.white:own.highlight=="pink"?new Color(1,.55f,.82f,1):Amber;
    float Big=>own.largeText?1.15f:1;
}
