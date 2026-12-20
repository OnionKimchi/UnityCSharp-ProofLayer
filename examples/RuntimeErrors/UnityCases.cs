using UnityEngine;
// Isolated fixture; invoke only in a dedicated test scene.
public class UnityCases : MonoBehaviour {
    [SerializeField] private Transform target;
    public Vector3 MissingReferenceBad() => target.position;
    public Vector3 MissingReferenceGood() => target != null ? target.position : Vector3.zero;
    public float MissingComponentBad() => GetComponent<Rigidbody>().mass;
    public float MissingComponentGood() { var rb = GetComponent<Rigidbody>(); return rb != null ? rb.mass : 0f; }
    public Vector3 DestroyedBad() { var go = new GameObject(); DestroyImmediate(go); return go.transform.position; }
    public Vector3 DestroyedGood() { var go = new GameObject(); DestroyImmediate(go); return go != null ? go.transform.position : Vector3.zero; }
}