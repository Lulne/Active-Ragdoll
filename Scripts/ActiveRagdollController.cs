using UnityEngine;
using System;

/// <summary>
/// Example of a controller that could be used to manage an active ragdoll character.
/// </summary>
public class ActiveRagdollController : MonoBehaviour
{
    public Rigidbody rootRb;
    public ActiveRagdollBone[] bones;
    public ActiveRagdollRoot rootScript;
    public float impactThreshold = 10f;
    public float ragdollDuration = 2f;

    private bool isRagdoll = false;
    private float ragdollTimer = 0f;

    //event that can trigger other actions when ragdoll completes
    public event Action OnRagdollComplete;

    public bool IsRagdollActive => isRagdoll;

    void Update()
    {
        if (isRagdoll)
        {
            ragdollTimer -= Time.deltaTime;
            if (ragdollTimer <= 0f)
            {
                ExitRagdoll();
            }
        }
    }

    public void TriggerRagdoll()
    {
        Debug.Log("Ragdoll triggered");
        if (!isRagdoll)
        {
            EnterRagdoll();
        }

        // Reset timer if we retrigger ragdoll
        ragdollTimer = ragdollDuration;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (isRagdoll) return;

        if (collision.relativeVelocity.magnitude > impactThreshold)
        {
            TriggerRagdoll();
        }
    }

    private void EnterRagdoll()
    {
        isRagdoll = true;

        foreach (var bone in bones)
            bone.enabled = false;

        if (rootScript != null)
            rootScript.enabled = false;
    }

    private void ExitRagdoll()
    {
        foreach (var bone in bones)
            bone.enabled = true;

        if (rootScript != null)
            rootScript.enabled = true;

        isRagdoll = false;
        Debug.Log("Ragdoll complete");
        OnRagdollComplete?.Invoke();
    }
}
