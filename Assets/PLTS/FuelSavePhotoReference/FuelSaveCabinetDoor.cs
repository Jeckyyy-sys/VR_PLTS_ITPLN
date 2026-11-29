using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRSimpleInteractable))]
public sealed class FuelSaveCabinetDoor : MonoBehaviour
{
    public float openAngle = -100f;
    public float degreesPerSecond = 115f;
    public bool IsOpen { get; private set; }
    XRSimpleInteractable interaction;
    Quaternion closedRotation;
    void Awake()
    {
        closedRotation = transform.localRotation;
        interaction = GetComponent<XRSimpleInteractable>();
        interaction.selectEntered.AddListener(Toggle);
    }
    public void Toggle(SelectEnterEventArgs args) => SetOpen(!IsOpen);
    public void SetOpen(bool value)
    {
        IsOpen = value;
        Debug.Log($"[FuelSaveDoor] {name}: {(value ? "open" : "closed")}", this);
    }
    void Update()
    {
        var target = closedRotation * Quaternion.Euler(0, IsOpen ? openAngle : 0, 0);
        transform.localRotation = Quaternion.RotateTowards(transform.localRotation, target, degreesPerSecond * Time.deltaTime);
    }
    void OnMouseDown() { if (!UnityEngine.XR.XRSettings.isDeviceActive) Toggle(null); }
    void OnDestroy() { if (interaction) interaction.selectEntered.RemoveListener(Toggle); }
}
