using UnityEngine;
using UnityEditor;

public class ShapeManager : MonoBehaviour
{
    public GameObject[] cubes = new GameObject[5];
    public GameObject[] spheres = new GameObject[5];

    [Range(0.1f, 5f)] public float cubeSize = 1f;
    [Range(0.1f, 5f)] public float sphereRadius = 1f;

    private void OnValidate()
    {
        if (cubeSize > 2f)
            Debug.LogWarning("The cubes' sizes cannot be bigger than 2!");
        if (sphereRadius < 1f)
            Debug.LogWarning("The spheres' radius cannot be smaller than 1!");

        ApplySizes();
    }

    private void ApplySizes()
    {
        foreach (GameObject cube in cubes)
            if (cube != null) cube.transform.localScale = Vector3.one * cubeSize;

        foreach (GameObject sphere in spheres)
            if (sphere != null) sphere.transform.localScale = Vector3.one * (sphereRadius * 2f);
        
    }
}
[CustomEditor(typeof(ShapeManager))]
public class ShapeManagerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        ShapeManager manager = (ShapeManager)target;

        DrawDefaultInspector();
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Shape Controls", EditorStyles.boldLabel);

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Select All Cubes"))
            Selection.objects = manager.cubes;
        if (GUILayout.Button("Enable Cubes"))
            SetActive(manager.cubes, true);
        if (GUILayout.Button("Disable Cubes"))
            SetActive(manager.cubes, false);
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Select All Spheres"))
            Selection.objects = manager.spheres;
        if (GUILayout.Button("Enable Spheres"))
            SetActive(manager.spheres, true);
        if (GUILayout.Button("Disable Spheres"))
            SetActive(manager.spheres, false);
        EditorGUILayout.EndHorizontal();
        
        if (GUILayout.Button("Clear Selection"))
            Selection.objects = new Object[0];

        EditorGUILayout.Space();
        GUIStyle enabledStyle = new GUIStyle(EditorStyles.label) { normal = { textColor = Color.green } };
        GUIStyle disabledStyle = new GUIStyle(EditorStyles.label) { normal = { textColor = Color.red } };
        EditorGUILayout.LabelField("Cube State: " + (AllActive(manager.cubes) ? "Enabled" : "Disabled"),
            AllActive(manager.cubes) ? enabledStyle : disabledStyle);
        EditorGUILayout.LabelField("Sphere State: " + (AllActive(manager.spheres) ? "Enabled" : "Disabled"),
            AllActive(manager.spheres) ? enabledStyle : disabledStyle);
    }
    private void SetActive(GameObject[] objs, bool active)
    {
        foreach (GameObject obj in objs)
            if (obj != null) obj.SetActive(active);
    }
    private bool AllActive(GameObject[] objs)
    {
        foreach (GameObject obj in objs)
            if (obj != null && !obj.activeSelf) return false;
        return true;
    }
}