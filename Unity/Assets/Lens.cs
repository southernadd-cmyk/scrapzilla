using UnityEngine;

// Renders the yard at an adjustable scale, then develops it like film.
public class Lens : MonoBehaviour
{
    public float focus=8, aperture=.006f, exposure=.92f, fade=1, haze=.0105f;
    public Color flash=Color.black;
    public Vector3 sun=Vector3.up;
    public int tier=2;
    public float fps;
    public bool still;
    public Shade shade;
    public Texture onBlack, onWhite;
    int ceiling=3, frames, calm, slow;
    float clock=-3;
    bool pinned;
    Material film;
    Camera cam;
    RenderTexture plate, depth;
    // half the memory traffic of a full float picture; grain hides the coarser steps
    static RenderTextureFormat Light=>SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.RGB111110Float)?RenderTextureFormat.RGB111110Float:RenderTextureFormat.DefaultHDR;
    static readonly float[] Scale={.66f,.74f,.86f,1};
    class Screening : MonoBehaviour
    {
        public Lens lens;
        void OnRenderImage(RenderTexture s,RenderTexture d)=>lens.Develop(d);
    }
    void Awake()
    {
        cam=GetComponent<Camera>();
        film=new Material(Site.Find("Film"));
        cam.allowHDR=true;cam.allowMSAA=false;
        cam.depthTextureMode=DepthTextureMode.None;
        var g=new GameObject("Screen");
        var o=g.AddComponent<Camera>();
        o.cullingMask=0;o.depth=10;o.clearFlags=CameraClearFlags.SolidColor;o.backgroundColor=Color.black;o.allowHDR=false;o.allowMSAA=false;
        // depth decoding uses this camera's planes, so they must match the view
        o.nearClipPlane=cam.nearClipPlane;o.farClipPlane=cam.farClipPlane;
        g.AddComponent<Screening>().lens=this;
        string url=Application.absoluteURL??"",gpu=SystemInfo.graphicsDeviceName??"";
        if(url.Contains("quality=low")||gpu.Contains("SwiftShader")){tier=0;pinned=true;}
        if(url.Contains("quality=high")){tier=3;pinned=true;}
    }
    void Start()=>Apply();
    void Apply()
    {
        QualitySettings.vSyncCount=1;
        QualitySettings.shadows=ShadowQuality.Disable;
        if(shade)shade.tier=tier;
        QualitySettings.anisotropicFiltering=tier>0?AnisotropicFiltering.ForceEnable:AnisotropicFiltering.Disable;
        QualitySettings.pixelLightCount=1;
        Fit();
    }
    void Fit()
    {
        int w=Mathf.Max(64,Mathf.RoundToInt(Screen.width*Scale[tier])),h=Mathf.Max(64,Mathf.RoundToInt(Screen.height*Scale[tier]));
        if(plate&&plate.width==w&&plate.height==h)return;
        if(plate){plate.Release();Destroy(plate);depth.Release();Destroy(depth);}
        plate=new RenderTexture(w,h,0,Light){filterMode=FilterMode.Bilinear,name="Plate"};
        depth=new RenderTexture(w,h,24,RenderTextureFormat.Depth){filterMode=FilterMode.Point,name="Plate depth"};
        plate.Create();depth.Create();
        // Keeping the scene's own depth saves drawing everything a second time.
        cam.SetTargetBuffers(plate.colorBuffer,depth.depthBuffer);
        cam.aspect=(float)w/h;
    }
    void Update()
    {
        Fit();
        fade=Mathf.MoveTowards(fade,1,Time.deltaTime*2.6f);
        if(still)flash=Color.black;
        flash=Color.Lerp(flash,Color.black,Time.deltaTime*9);
        // loading and tab switches are not slowness
        if(Time.unscaledDeltaTime>.3f&&!pinned)return;
        clock+=Time.unscaledDeltaTime;
        if(clock<0)return;
        frames++;
        if(clock<2)return;
        fps=frames/clock;clock=0;frames=0;
        if(pinned)return;
        slow=fps<38?slow+1:0;
        if(slow>1&&tier>0){tier--;ceiling=tier;calm=slow=0;Apply();clock=-1;}
        else if(fps>54&&tier<ceiling&&++calm>2){tier++;calm=0;Apply();clock=-1;}
    }
    RenderTexture Take(int w,int h,bool alpha=false)
    {
        var t=RenderTexture.GetTemporary(Mathf.Max(2,w),Mathf.Max(2,h),0,alpha?RenderTextureFormat.DefaultHDR:Light);
        t.filterMode=FilterMode.Bilinear;t.wrapMode=TextureWrapMode.Clamp;return t;
    }
    void Develop(RenderTexture dst)
    {
        var src=plate;
        film.SetTexture("_PlateDepth",depth);
        int w=src.width,h=src.height;
        float tan=Mathf.Tan(cam.fieldOfView*.5f*Mathf.Deg2Rad);
        film.SetVector("_Ray",new Vector4(tan*cam.aspect,tan,0,0));
        film.SetMatrix("_ToWorld",cam.cameraToWorldMatrix);
        film.SetVector("_Sun",sun);film.SetVector("_Eye",cam.transform.position);
        film.SetColor("_Cool",new Color(.215f,.255f,.29f));film.SetColor("_Warm",new Color(.60f,.45f,.32f));
        film.SetVector("_Haze",new Vector4(haze,.045f,7,.9f));
        bool ao=tier>0,dof=tier>1;
        film.SetVector("_Focus",new Vector4(focus,aperture,aperture*1.4f,dof?1:0));
        film.SetVector("_Look",new Vector4(exposure*fade*fade,1,0,ao?1:0));
        film.SetVector("_Flash",new Vector4(flash.r,flash.g,flash.b,fade));
        film.SetFloat("_Seed",still?0:Time.frameCount%61);
        src.wrapMode=TextureWrapMode.Clamp;
        RenderTexture shade=null;
        if(ao)
        {
            var raw=RenderTexture.GetTemporary(w/2,h/2,0,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Linear);
            shade=RenderTexture.GetTemporary(w/2,h/2,0,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Linear);
            Graphics.Blit(src,raw,film,0);Graphics.Blit(raw,shade,film,1);
            RenderTexture.ReleaseTemporary(raw);
            film.SetTexture("_AO",shade);
        }
        else film.SetTexture("_AO",Texture2D.whiteTexture);
        var air=Take(w,h);
        Graphics.Blit(src,air,film,2);
        if(shade)RenderTexture.ReleaseTemporary(shade);
        int levels=tier>0?6:4;
        var chain=new RenderTexture[levels];
        for(int i=0;i<levels;i++)
        {
            chain[i]=Take(w>>(i+1),h>>(i+1));
            Graphics.Blit(i==0?air:chain[i-1],chain[i],film,i==0?3:4);
        }
        var glow=chain[levels-1];
        for(int i=levels-2;i>=0;i--)
        {
            var up=Take(chain[i].width,chain[i].height);
            film.SetTexture("_Bloom",chain[i]);
            Graphics.Blit(glow,up,film,5);
            RenderTexture.ReleaseTemporary(glow);RenderTexture.ReleaseTemporary(chain[i]);
            glow=up;
        }
        film.SetTexture("_Bloom",glow);
        RenderTexture soft=null;
        if(dof){soft=Take(w/2,h/2,true);Graphics.Blit(air,soft,film,6);film.SetTexture("_Blur",soft);}
        else film.SetTexture("_Blur",Texture2D.blackTexture);
        var print=RenderTexture.GetTemporary(w,h,0,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB);
        print.filterMode=FilterMode.Bilinear;print.wrapMode=TextureWrapMode.Clamp;
        Graphics.Blit(air,print,film,7);
        film.SetTexture("_OnBlack",onBlack?onBlack:Texture2D.blackTexture);film.SetTexture("_OnWhite",onWhite?onWhite:Texture2D.whiteTexture);
        Graphics.Blit(print,dst,film,8);
        RenderTexture.ReleaseTemporary(print);RenderTexture.ReleaseTemporary(glow);RenderTexture.ReleaseTemporary(air);
        if(soft)RenderTexture.ReleaseTemporary(soft);
    }
}
