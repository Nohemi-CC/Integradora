using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class StepSocket : MonoBehaviour
{
    [Header("Refs")]
    public AssemblyManager Manager;
    public Transform SnapPoint;     // céntralo sobre el plato

    [Header("Snap/stack")]
    public float stackHeight = 0f;  // se va acumulando el grosor apilado
    public float liftEpsilon = 0.001f; // pequeño margen para evitar z-fighting

    private void OnTriggerEnter(Collider other)
    {
        var item = other.GetComponentInParent<IngredientItem>();
        if (item == null) return;

        bool ok = Manager != null && Manager.TryPlace(item);

        if (ok)
        {
            var grab = item.GetComponent<XRGrabInteractable>();
            if (grab != null && grab.isSelected && grab.interactionManager != null)
            {
                grab.interactionManager.CancelInteractableSelection((IXRSelectInteractable)grab);
            }

            // ---------- 1) ORIENTACIÓN PLANA Y YAW DEL PLATO ----------
            // Tomamos la Y (yaw) del SnapPoint para que mire igual que el plato,
            // y usamos el flatEuler del ingrediente para forzarlo a quedar horizontal.
            float yaw = (SnapPoint ? SnapPoint.eulerAngles.y : transform.eulerAngles.y);
            var fe = item.flatEuler; // usualmente (-90, 0, 0)
            item.transform.rotation = Quaternion.Euler(fe.x, yaw + fe.y, fe.z);

            // ---------- 2) ALTURA SIN PENETRACIÓN ----------
            // Posición base (centro del plato)
            Vector3 basePos = (SnapPoint ? SnapPoint.position : transform.position);

            // Grosor del ingrediente
            float halfH = item.GetHalfHeight();

            // Coloca a la altura de la pila + su medio + un epsilon
            // Si es el primer ingrediente, que empiece un poco más bajo
            if (stackHeight == 0f)
                basePos.y += halfH;  // toca el plato
            else
                basePos.y += stackHeight + halfH + liftEpsilon;

            item.transform.position = basePos;

            // Congélalo
            item.LockPlacement(SnapPoint != null ? SnapPoint : this.transform);

            // Acumula grosor para el siguiente (apilado)
            stackHeight += halfH * 2f;
        }
        else
        {
            // feedback de error si quieres
        }
    }
}
