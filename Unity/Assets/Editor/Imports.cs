using UnityEditor;
using UnityEngine;

// Import rules for the scanned art, so no hand-made .meta files are needed.
public class Imports : AssetPostprocessor
{
    // Raise this when a rule changes, so a cached project imports everything again.
    public override uint GetVersion()=>2;
    // Things that only ever stand in the background or fill a small part of the picture.
    static readonly string[] Far={"overhead_crane","portable_generator","old_military_compressor","flood_lights","modular_","covered_car","concrete_road_barrier","rollershutter","concrete_debris"};
    void OnPreprocessTexture()
    {
        var t=(TextureImporter)assetImporter;
        if(assetPath.Contains("Resources/Sky/"))
        {
            t.textureShape=TextureImporterShape.TextureCube;
            t.sRGBTexture=false;
            var s=new TextureImporterSettings();t.ReadTextureSettings(s);
            s.generateCubemap=TextureImporterGenerateCubemap.Cylindrical;
            s.seamlessCubemap=true;
            bool gloss=assetPath.Contains("_spec");
            s.cubemapConvolution=gloss?TextureImporterCubemapConvolution.Specular:TextureImporterCubemapConvolution.None;
            t.SetTextureSettings(s);
            t.mipmapEnabled=gloss;t.maxTextureSize=gloss?256:512;
            t.textureCompression=TextureImporterCompression.CompressedHQ;
            return;
        }
        if(assetPath.Contains("Resources/Tex/"))
        {
            bool normal=assetPath.EndsWith("_n.jpg");
            t.textureType=normal?TextureImporterType.NormalMap:TextureImporterType.Default;
            t.sRGBTexture=assetPath.EndsWith("_d.jpg");
            t.mipmapEnabled=true;t.anisoLevel=6;t.wrapMode=TextureWrapMode.Repeat;
            t.textureCompression=TextureImporterCompression.Compressed;
            t.crunchedCompression=true;t.compressionQuality=55;
            // Shine and dirt maps are soft anyway, and nobody gets near the far things: half size there.
            bool far=System.Array.Exists(Far,f=>assetPath.Contains("/"+f));
            t.maxTextureSize=far||assetPath.EndsWith("_m.jpg")?512:1024;
            return;
        }
        if(assetPath.Contains("Resources/Fx/"))
        {
            bool hud=assetPath.Contains("/hud_");
            t.alphaIsTransparency=true;t.mipmapEnabled=!hud;t.anisoLevel=hud?1:6;
            bool tile=assetPath.EndsWith("noise.png")||assetPath.EndsWith("link.png")||assetPath.EndsWith("hazard.png")||assetPath.EndsWith("line.png");
            t.wrapMode=tile?TextureWrapMode.Repeat:TextureWrapMode.Clamp;
            t.npotScale=TextureImporterNPOTScale.None;
            if(assetPath.EndsWith("noise.png")){t.sRGBTexture=false;t.alphaIsTransparency=false;}
            t.textureCompression=hud?TextureImporterCompression.Uncompressed:assetPath.EndsWith("noise.png")?TextureImporterCompression.CompressedHQ:TextureImporterCompression.Compressed;
            if(!hud&&!assetPath.EndsWith("noise.png")){t.crunchedCompression=true;t.compressionQuality=70;}
        }
    }
}
