using UnityEngine;

/// <summary>
/// Makes the ragdoll's root follow the animated rig's root.
/// This controls the position of the ragdoll.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class ActiveRagdollRoot : MonoBehaviour
{
    [Header("Target root (Animated Rig)")]
    public Transform targetRoot;
    public float positionStrength = 500f;
    public float positionDamping = 50f;

    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (!targetRoot) return;

        //find amount of position error to move towards target
        Vector3 error = targetRoot.position - rb.position;
        Vector3 force = error * positionStrength - rb.linearVelocity * positionDamping;

        rb.AddForce(force, ForceMode.Acceleration);
    }
}
