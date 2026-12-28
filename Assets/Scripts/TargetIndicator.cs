using UnityEngine;

// روی Managers. مثلث رو خودش می‌سازه
public class TargetIndicator : MonoBehaviour
{
    public Material material;
    public float height = 1.95f;
    public float size = 0.2f;
    public float showTime = 1.2f;

    private GameObject marker;
    private Kid target;
    private float hideAt;

    void Awake()
    {
        marker = new GameObject("TargetMarker");
        Mesh mesh = new Mesh();
        mesh.vertices = new[] { new Vector3(-0.5f, 0.8f, 0), new Vector3(0.5f, 0.8f, 0), new Vector3(0, 0, 0) };
        mesh.triangles = new[] { 0, 1, 2, 0, 2, 1 }; // دو رو
        mesh.RecalculateNormals();
        marker.AddComponent<MeshFilter>().mesh = mesh;
        marker.AddComponent<MeshRenderer>().sharedMaterial = material;
        marker.transform.localScale = Vector3.one * size;
        marker.SetActive(false);
    }

    public void Show(Kid kid)
    {
        target = kid;
        hideAt = Time.time + showTime;
        marker.SetActive(true);
    }

    void LateUpdate()
    {
        if (!marker.activeSelf) return;
        if (Time.time > hideAt || target.isEliminated)
        {
            marker.SetActive(false);
            return;
        }
        marker.transform.position = target.transform.position + Vector3.up * height;
        if (Camera.main != null) marker.transform.rotation = Camera.main.transform.rotation;
    }
}
