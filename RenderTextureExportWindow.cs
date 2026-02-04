using UnityEditor;
using UnityEngine;
using System.IO;

public class RenderTextureExportWindow : EditorWindow
{
    RenderTexture rt;

    [MenuItem("Tools/RenderTexture Exporter")]
    static void Open()
    {
        GetWindow<RenderTextureExportWindow>("RT Exporter");
    }

    void OnGUI()
    {
        rt = (RenderTexture)EditorGUILayout.ObjectField(
            "Render Texture",
            rt,
            typeof(RenderTexture),
            false
        );

        if (rt && GUILayout.Button("Export PNG"))
        {
            string path = EditorUtility.SaveFilePanel(
                "Save PNG",
                Application.dataPath,
                rt.name,
                "png"
            );

            if (!string.IsNullOrEmpty(path))
                Export(rt, path);
        }
    }

    void Export(RenderTexture rt, string path)
    {
        RenderTexture prev = RenderTexture.active;
        RenderTexture.active = rt;

        Texture2D tex = new Texture2D(
            rt.width,
            rt.height,
            TextureFormat.RGBA32,
            false
        );

        tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
        tex.Apply();

        File.WriteAllBytes(path, tex.EncodeToPNG());

        RenderTexture.active = prev;
        DestroyImmediate(tex);

        AssetDatabase.Refresh();
    }
}