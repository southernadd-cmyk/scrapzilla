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
        var view=focus+hero.right*6.4f+Vector3.up*2.35f-hero.forward*.65f;
        note="Winding up the drum hammer";
        float start=Time.time;
        while(Time.time-start<.56f)
        {
            float t=(Time.time-start)/.56f;
            eye.position=Vector3.Lerp(eye.position,view,Mathf.Clamp01(Time.deltaTime*13));
            eye.LookAt(focus);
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
        foreach(Transform child in wreck)
        {
            child.gameObject.AddComponent<BoxCollider>();
            var rb=child.gameObject.AddComponent<Rigidbody>();
            rb.mass=Mathf.Clamp(child.localScale.sqrMagnitude*.25f,.25f,6);
            rb.linearVelocity=Vector3.up*Random.Range(2f,6f)+(child.position-aim).normalized*2+Random.insideUnitSphere*3;
            rb.angularVelocity=Random.onUnitSphere*7;
        }
        var flash=new GameObject("Arc").AddComponent<Light>();
        flash.type=LightType.Point;flash.transform.position=contact+Vector3.up;
        flash.color=new Color(1,.58f,.15f);flash.range=8;
        var sparks=new Transform[38];
        var velocities=new Vector3[sparks.Length];
        for(int i=0;i<sparks.Length;i++)
        {
            sparks[i]=Piece(null,i%3==0?0xBEFFFF:Brass,0,0,0,.034f,.034f,.36f);
            velocities[i]=Random.insideUnitSphere*7+Vector3.up*3;
        }
        start=Time.time;
        while(Time.time-start<1.38f)
        {
            float t=Time.time-start;
            flash.intensity=14*Mathf.Exp(-12*t);
            eye.position=view+Random.insideUnitSphere*(.26f*Mathf.Exp(-8*t));
            eye.LookAt(focus);
            tool.localRotation=Quaternion.Euler(40*Mathf.Exp(-4*t),0,0);
            for(int i=0;i<sparks.Length;i++)
            {
                var v=velocities[i];
                var pos=contact+v*t+Vector3.down*8*t*t;
                sparks[i].position=pos;
                sparks[i].forward=v-Vector3.up*16*t;
                if(pos.y<0||t>.85f)sparks[i].gameObject.SetActive(false);
            }
            yield return null;
        }
        foreach(var spark in sparks)Destroy(spark.gameObject);
        Destroy(flash.gameObject);
        BreakWreck();
        smashing=false;
    }
}
