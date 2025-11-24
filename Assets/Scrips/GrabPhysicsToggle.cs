using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

[RequireComponent(typeof(Rigidbody), typeof(XRGrabInteractable))]
public class GrabPhysicsToggle : MonoBehaviour
{
    Rigidbody rb;
    XRGrabInteractable grab;

    [Tooltip("Si quieres que inicien quietos en la repisa")]
    public bool startKinematicOnShelf = true;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        grab = GetComponent<XRGrabInteractable>();

        if (startKinematicOnShelf)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        grab.selectEntered.AddListener(OnGrab);
        grab.selectExited.AddListener(OnRelease);
    }

    void OnDestroy()
    {
        grab.selectEntered.RemoveListener(OnGrab);
        grab.selectExited.RemoveListener(OnRelease);
    }

    void OnGrab(SelectEnterEventArgs _)
    {
        // Mientras lo sostienes: SIN warnings y responsivo
        grab.movementType = XRBaseInteractable.MovementType.Kinematic;
        rb.isKinematic = true;
        rb.useGravity = false;
    }

    void OnRelease(SelectExitEventArgs _)
    {
        // Al soltar: física normal y caída natural
        grab.movementType = XRBaseInteractable.MovementType.VelocityTracking;
        rb.isKinematic = false;
        rb.useGravity = true;
    }
}
