using UnityEditor;
using UnityEngine;

// Import rules for the scanned art, so no hand-made .meta files are needed.
public class Imports : AssetPostprocessor
{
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
            t.mipmapEnabled=gloss;t.maxTextureSize=gloss?256:1024;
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
            t.crunchedCompression=true;t.compressionQuality=75;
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
            t.textureCompression=hud||assetPath.EndsWith("noise.png")?TextureImporterCompression.Uncompressed:TextureImporterCompression.CompressedHQ;
        }
    }
}
