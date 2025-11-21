using UnityEngine;

/// <summary>
/// Makes a ragdoll limb follow its animated target.
/// Attach this to each ragdoll bone along with a Rigidbody, collider and joint.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class ActiveRagdollBone : MonoBehaviour
{
    [Header("Target Bone (Animated Rig)")]
    public Transform targetBone;

    [Header("Joint Settings")]
    [Range(0f, 10000f)] public float torqueStrength = 5000f;
    [Range(0f, 200f)] public float torqueDamping = 20f;

    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.maxAngularVelocity = 100f;
    }

    void FixedUpdate()
    {
        if (!targetBone) return;

        // Compute desired rotation difference
        Quaternion deltaRot = targetBone.rotation * Quaternion.Inverse(rb.rotation);

        deltaRot.ToAngleAxis(out float angle, out Vector3 axis);
        if (angle > 180f) angle -= 360f;
        Vector3 torque = axis * angle * Mathf.Deg2Rad * torqueStrength;



        // Add damping to prevent oscillation
        torque -= rb.angularVelocity * torqueDamping;


        rb.AddTorque(torque, ForceMode.Acceleration);
    }
}
