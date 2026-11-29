using UnityEngine;
using Unity.XR.CoreUtils;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation;

/// <summary>Constrain desktop simulator FPS tracking translations using the actual XR body.</summary>
[DefaultExecutionOrder(30000)]
[RequireComponent(typeof(CharacterController))]
public sealed class SimulatorBodyCollision : MonoBehaviour
{
    public XRInteractionSimulator simulator;
    public XROrigin xrOrigin;
    CharacterController body;
    Vector3 previousHead;
    bool initialized;
    public int BlockedFrames { get; private set; }
    void Awake() { body = GetComponent<CharacterController>(); }
    void LateUpdate()
    {
        if (!simulator || !simulator.isActiveAndEnabled || !simulator.manipulatingFPS || !xrOrigin || !xrOrigin.Camera || !body.enabled)
        { initialized = false; return; }
        ConstrainHead();
    }
    public void ResetTrackingAnchor() { initialized = false; }
    public void ConstrainHead()
    {
        var head = xrOrigin.Camera.transform;
        if (!initialized) { previousHead = head.position; initialized = true; return; }
        Vector3 requested = head.position - previousHead;
        // Teleportation/reset is a deliberate relocation, not FPS translation.
        if (requested.sqrMagnitude > 9f) { previousHead = head.position; return; }
        if (requested.sqrMagnitude < 0.00000001f) return;
        // Rewind the unconstrained tracked displacement of the entire rig, then move
        // the capsule by that same displacement. Head and hands keep their relative poses.
        transform.position -= requested;
        var localHead = transform.InverseTransformPoint(head.position);
        float height = Mathf.Clamp(body.height, .5f, 2.2f);
        body.center = new Vector3(localHead.x, localHead.y - height * .5f, localHead.z);
        Physics.SyncTransforms();
        Vector3 start = transform.position;
        body.Move(requested);
        Vector3 actual = transform.position - start;
        if ((actual-requested).sqrMagnitude > .000004f)
        {
            BlockedFrames++;
            if (BlockedFrames == 1) Debug.Log("[SimulatorBodyCollision] Desktop FPS movement blocked by scene collider.", this);
        }
        previousHead = head.position;
    }
}
