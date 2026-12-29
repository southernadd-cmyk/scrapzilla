using UnityEngine;
using System.Collections;

public partial class Yard
{
    bool smashing;
    float odometer;
    Vector3 previous;
    void Motion()
    {
        float travel=Vector3.Distance(hero.position,previous);
        previous=hero.position;
        if(modules==null)return;
        bool driving=!bay&&!fight&&!ready&&travel>0&&travel<4;
        if(driving)odometer+=travel;
        float sway=Mathf.Sin(Time.time*2.3f);
        float spring=driving?Mathf.Sin(odometer*5):sway*.24f;
        for(int i=1;i<=3;i++)
        {
            var t=hero.GetChild(i);
            var drive=ours[2]<0?3:new[]{2,0,1}[ours[2]%10/3];
            t.localPosition=sockets[drive*4+i]+Vector3.up*(spring*.089f);
            if(i==1)t.localRotation=Quaternion.Euler(spring*3,sway*4,-spring*2);
            if(i==3)t.localRotation=Quaternion.Euler(-sway*6+spring*9,0,-spring*5);
        }
        if(hit<=Time.time)
            hero.GetChild(2).localRotation=Quaternion.Euler(sway*7-spring*12,2*sway,0);
    }

    IEnumerator SmashSequence()
    {
        smashing=true;
        var wreck=junk[target];
        var aim=wreck.position;
        if(Vector3.Distance(hero.position,aim)<.4f)hero.position=aim-Vector3.forward*2.4f;
        hero.LookAt(aim);
        var origin=aim-hero.forward*2.65f;
        var tool=modules==null?hero.Find("Tool"):hero.GetChild(3);
        var focus=Vector3.Lerp(origin,aim,.52f)+Vector3.up*1.2f;
        var view=focus+hero.right*5.3f+Vector3.up*.75f-hero.forward*1.1f;
        note="Winding up the drum hammer";
        float start=Time.time;
        while(Time.time-start<.56f)
        {
            float t=(Time.time-start)/.56f;
            eye.position=Vector3.Lerp(eye.position,view,Mathf.Clamp01(Time.deltaTime*6));
            eye.LookAt(focus);lens.focus=Vector3.Distance(eye.position,focus);
            hero.position=origin-hero.forward*(.27f*t);
            tool.localRotation=Quaternion.Euler(-105*t,0,0);
            yield return null;
        }
        start=Time.time;
        while(Time.time-start<.17f)
        {
            float t=(Time.time-start)/.17f;
            hero.position=origin+hero.forward*Mathf.Lerp(-.27f,.85f,t*t);
            tool.localRotation=Quaternion.Euler(Mathf.Lerp(-105,40,t*t),0,0);
            yield return null;
        }
        note="Impact!  /  "+Roster.Names[target%9]+" recovered";
        var contact=aim+Vector3.up*1.2f;
        // Fracture the machine casing along its seams before applying impulses.
        var shell=wreck.GetChild(0);
        shell.gameObject.SetActive(false);
        for(int x=-1;x<=1;x++)
        for(int z=-1;z<=1;z+=2)
        {
            var shard=Piece(wreck,x==0?Iron:Rust,x,.66f,z*.82f,.94f,1.05f,.085f);
            shard.localRotation=Quaternion.Euler(x*14,z*9,x*16);
            Piece(wreck,Pipe,x*.7f,1.22f,z*.46f,.5f,.04f,.44f).localRotation=Random.rotation;
            Piece(wreck,x==0?Yellow:Iron,x*.5f,.9f,z*.3f,.09f,Random.Range(.7f,1.5f),.09f,true).localRotation=Random.rotation;
            site.Loose(z>0?"tyre":"rim",wreck,new Vector3(x*.6f,1.1f,z*.6f),Random.rotation,z>0?1.5f:1.7f);
        }
        foreach(Transform child in wreck)
        {
            if(!child.gameObject.activeSelf)continue;
            var collider=child.gameObject.AddComponent<BoxCollider>();
            collider.size*=.72f;
            var rb=child.gameObject.AddComponent<Rigidbody>();
            rb.mass=Mathf.Clamp(Vector3.Scale(collider.size,child.localScale).magnitude,.25f,6);
            rb.linearVelocity=Vector3.up*Random.Range(2f,6f)+(child.position-aim).normalized*2+Random.insideUnitSphere*3;
            // Keep large fragments clear of the lens.
            rb.linearVelocity-=hero.right*Mathf.Max(0,Vector3.Dot(rb.linearVelocity,hero.right)-.55f);
            rb.angularVelocity=Random.onUnitSphere*7;
        }
        Strike(wreck,contact-hero.forward*.8f,hero.forward,0,true);popups.Clear();
        Kickup(aim,16,2.4f);
        var flash=new GameObject("Arc").AddComponent<Light>();
        flash.type=LightType.Point;flash.transform.position=contact+Vector3.up;
        flash.color=new Color(1,.58f,.15f);flash.range=8;
        start=Time.time;
        while(Time.time-start<1.9f)
        {
            float t=Time.time-start;
            flash.intensity=12*Mathf.Exp(-7*t);
            Breathe();
            eye.position=view-hero.right*(.5f*Ease(t/1.4f))+Random.insideUnitSphere*(.16f*Mathf.Exp(-6*t));
            eye.LookAt(focus);
            tool.localRotation=Quaternion.Euler(40*Mathf.Exp(-4*t),0,0);
            yield return null;
        }
        Destroy(flash.gameObject);
        BreakWreck();
        smashing=false;
    }
}
