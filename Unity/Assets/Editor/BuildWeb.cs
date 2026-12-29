using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class BuildWeb
{
    const string Path = "Assets/Yard.unity";

    [MenuItem("Scrapzilla/Generate yard")]
    public static void Generate()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var yard = new GameObject("Breaker Yard").AddComponent<Yard>();
        var mat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Steel.mat");
        if (!mat)
        {
            mat = new Material(Shader.Find("Standard"));
            AssetDatabase.CreateAsset(mat, "Assets/Steel.mat");
        }
        yard.steel = mat;
        yard.boxMesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
        yard.wheelMesh = Resources.GetBuiltinResource<Mesh>("Cylinder.fbx");
        if (!yard.boxMesh || !yard.wheelMesh) throw new System.Exception("Missing yard meshes");
        EditorUtility.SetDirty(yard);
        if (!EditorSceneManager.SaveScene(scene, Path)) throw new System.Exception("Scene save failed");
    }

    // A broken shader still builds and then draws magenta, so stop here instead.
    static void CheckShaders()
    {
        bool bad=false;
        foreach(var id in AssetDatabase.FindAssets("t:Shader",new[]{"Assets"}))
        {
            var shader=AssetDatabase.LoadAssetAtPath<Shader>(AssetDatabase.GUIDToAssetPath(id));
            foreach(var m in ShaderUtil.GetShaderMessages(shader))
            {
                Debug.Log("SHADER "+shader.name+" "+m.severity+" line "+m.line+": "+m.message);
                if(m.severity==UnityEditor.Rendering.ShaderCompilerMessageSeverity.Error)bad=true;
            }
        }
        if(bad)throw new System.Exception("Shader errors");
    }

    [MenuItem("Scrapzilla/Build Web")]
    public static void Build()
    {
        PlayerSettings.colorSpace=ColorSpace.Linear;
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.WebGL,false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.WebGL,new[]{UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3});
        PlayerSettings.WebGL.template="PROJECT:Yard";
        EditorUserBuildSettings.webGLBuildSubtarget=WebGLTextureSubtarget.DXT;
        CheckShaders();
        Generate();
        PlayerSettings.productName = "Scrapzilla Yard";
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
        var report = BuildPipeline.BuildPlayer(new[] { Path }, "build/WebGL", BuildTarget.WebGL, BuildOptions.None);
        if (report.summary.result != BuildResult.Succeeded) throw new System.Exception("Web build failed");
    }
}
