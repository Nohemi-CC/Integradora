using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class IngredientItem : MonoBehaviour
{
    public enum IngredientType { Bread, Ham, Cheese, Tomato, Lettuce }
    public IngredientType type;

    public Vector3 flatEuler = new Vector3(-90f, 0f, 0f);
    public bool placed = false;

    // 👇 nuevo campo
    public float customHeight = 0.02f; // altura manual del ingrediente (metros)

    public void LockPlacement(Transform parentForStack)
    {
        var grab = GetComponent<XRGrabInteractable>();
        if (grab) grab.enabled = false;

        var rb = GetComponent<Rigidbody>();
        if (rb)
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.useGravity = false;
            rb.isKinematic = true;
        }

        foreach (var c in GetComponentsInChildren<Collider>())
            c.isTrigger = false;

        if (parentForStack != null)
            transform.SetParent(parentForStack, true);

        placed = true;
    }

    // 👇 nuevo método
    public float GetHalfHeight()
    {
        var col = GetComponentInChildren<Collider>();
        if (col)
            return Mathf.Min(col.bounds.extents.y, customHeight / 2f); // usa el menor
        return customHeight / 2f;
    }
}
