// Assets/Editor/CollisionProxyBuilder.cs
using UnityEngine;
using UnityEditor;
using System.Linq;

public class CollisionProxyBuilder : EditorWindow
{
    float paddingX = 0.2f;  // 좌우 두께 추가
    float paddingY = 0.2f;  // 위아래 두께 추가
    float paddingZ = 0.2f;  // 앞뒤 두께 추가
    string proxyName = "CollisionProxy";
    string colliderPrefix = "Col_";
    bool markStatic = true;
    bool asTriggers = false;
    int targetLayer = -1;   // -1: 변경 안 함

    [MenuItem("Tools/Build Collision Proxy (BoxColliders)")]
    public static void ShowWindow()
    {
        GetWindow<CollisionProxyBuilder>("Collision Proxy");
    }

    void OnGUI()
    {
        EditorGUILayout.LabelField("Padding (world units)", EditorStyles.boldLabel);
        paddingX = EditorGUILayout.FloatField("Padding X", paddingX);
        paddingY = EditorGUILayout.FloatField("Padding Y", paddingY);
        paddingZ = EditorGUILayout.FloatField("Padding Z", paddingZ);

        EditorGUILayout.Space(6);
        proxyName = EditorGUILayout.TextField("Proxy Root Name", proxyName);
        colliderPrefix = EditorGUILayout.TextField("Child Prefix", colliderPrefix);

        EditorGUILayout.Space(6);
        markStatic = EditorGUILayout.Toggle("Mark Proxy Static", markStatic);
        asTriggers = EditorGUILayout.Toggle("Set Colliders as Trigger", asTriggers);

        EditorGUILayout.Space(6);
        using (new EditorGUILayout.HorizontalScope())
        {
            EditorGUILayout.LabelField("Set Layer (optional)");
            string[] layers = Enumerable.Range(0, 32).Select(LayerMask.LayerToName).ToArray();
            int current = targetLayer < 0 ? 0 : targetLayer;
            int newIndex = EditorGUILayout.Popup(current, layers);
            if (!string.IsNullOrEmpty(layers[newIndex]))
                targetLayer = newIndex;
            else
                targetLayer = -1; // 빈 레이어면 적용하지 않음
        }

        EditorGUILayout.Space(12);
        GUI.enabled = Selection.gameObjects.Length > 0;
        if (GUILayout.Button($"Build Proxy for {Selection.gameObjects.Length} Selection(s)"))
        {
            BuildForSelection();
        }
        GUI.enabled = true;

        if (Selection.gameObjects.Length == 0)
        {
            EditorGUILayout.HelpBox("씬에서 하나 이상의 루트 오브젝트를 선택하세요.", MessageType.Info);
        }
    }

    void BuildForSelection()
    {
        var roots = Selection.gameObjects;
        Undo.IncrementCurrentGroup();
        int undoGroup = Undo.GetCurrentGroup();

        foreach (var root in roots)
        {
            BuildProxy(root);
        }

        Undo.CollapseUndoOperations(undoGroup);
        EditorUtility.DisplayDialog("Collision Proxy", "완료!", "OK");
    }

    void BuildProxy(GameObject root)
    {
        // 기존 Proxy가 있으면 지우고 새로 생성 (원하면 변경)
        Transform existing = root.transform.Find(proxyName);
        if (existing != null)
        {
            Undo.DestroyObjectImmediate(existing.gameObject);
        }

        // Proxy 루트 생성: 월드 변환값은 root와 동일, 로컬스케일 1로 고정
        GameObject proxyRoot = new GameObject(proxyName);
        Undo.RegisterCreatedObjectUndo(proxyRoot, "Create Collision Proxy");
        proxyRoot.transform.SetPositionAndRotation(root.transform.position, root.transform.rotation);
        proxyRoot.transform.localScale = Vector3.one;
        proxyRoot.transform.SetParent(root.transform, worldPositionStays: true);

        if (markStatic) proxyRoot.isStatic = true;
        if (targetLayer >= 0) proxyRoot.layer = targetLayer;

        // 하위 MeshRenderer 모두 스캔
        var renderers = root.GetComponentsInChildren<MeshRenderer>(includeInactive: true)
                            .Where(r => r.gameObject.activeInHierarchy)
                            .ToArray();

        foreach (var r in renderers)
        {
            var b = r.bounds; // 월드 좌표 기준 AABB
            if (b.size == Vector3.zero) continue;

            // 패딩 적용
            Vector3 paddedSize = new Vector3(
                Mathf.Max(0.001f, b.size.x + paddingX * 2f),
                Mathf.Max(0.001f, b.size.y + paddingY * 2f),
                Mathf.Max(0.001f, b.size.z + paddingZ * 2f)
            );

            // 각 렌더러마다 BoxCollider를 자식으로 하나 생성
            GameObject colObj = new GameObject($"{colliderPrefix}{r.gameObject.name}");
            Undo.RegisterCreatedObjectUndo(colObj, "Create BoxCollider");
            colObj.transform.SetParent(proxyRoot.transform, worldPositionStays: true);

            // Proxy 루트 기준으로 월드 -> 로컬 변환
            colObj.transform.position = b.center;
            colObj.transform.rotation = Quaternion.identity;   // 축 정렬(AABB)로 사용
            colObj.transform.localScale = Vector3.one;

            var box = colObj.AddComponent<BoxCollider>();
            // BoxCollider의 size/center는 로컬 기준이므로, proxyRoot 기준으로 역변환
            // proxyRoot는 root와 회전/위치 동일, scale=1이라 size를 월드값 그대로 사용 가능
            box.size = paddedSize;
            box.center = Vector3.zero;
            box.isTrigger = asTriggers;

            if (targetLayer >= 0) colObj.layer = targetLayer;
            if (markStatic) colObj.isStatic = true;
        }
    }
}
