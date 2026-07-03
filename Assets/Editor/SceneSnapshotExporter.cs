#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.Text;
using System.IO;

public class SceneSnapshotExporter : EditorWindow
{
    [MenuItem("Tools/Export Scene Snapshot")]
    static void Export()
    {
        var sb = new StringBuilder();
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        sb.AppendLine($"# Scene Snapshot: {scene.name}");
        sb.AppendLine($"Generated: {System.DateTime.Now}");
        sb.AppendLine();
        sb.AppendLine("## Hierarchy + Components + Layers");
        sb.AppendLine("```");

        foreach (var root in scene.GetRootGameObjects())
            AppendGO(root, sb, 0);

        sb.AppendLine("```");

        string path = Path.Combine(Application.dataPath, "../SCENE_SNAPSHOT.md");
        File.WriteAllText(path, sb.ToString());
        Debug.Log($"Scene snapshot saved to {path}");
        EditorUtility.RevealInFinder(path);
    }

    static void AppendGO(GameObject go, StringBuilder sb, int depth)
    {
        string indent = new string(' ', depth * 2);
        string active = go.activeSelf ? "" : " [INACTIVE]";
        string layer = LayerMask.LayerToName(go.layer);
        string tag = go.tag != "Untagged" ? $" tag={go.tag}" : "";

        sb.AppendLine($"{indent}► {go.name}{active}  layer={layer}{tag}");

        foreach (var comp in go.GetComponents<Component>())
        {
            if (comp == null || comp is Transform) continue;
            string compName = comp.GetType().Name;
            string extra = "";
            if (comp is SpriteRenderer sr)
                extra = $" sortingLayer={sr.sortingLayerName} order={sr.sortingOrder}";
            else if (comp is Collider2D col)
                extra = $" trigger={col.isTrigger}";
            else if (comp is Rigidbody2D rb)
                extra = $" bodyType={rb.bodyType}";
            sb.AppendLine($"{indent}  [{compName}{extra}]");
        }

        for (int i = 0; i < go.transform.childCount; i++)
            AppendGO(go.transform.GetChild(i).gameObject, sb, depth + 1);
    }
}
#endif
