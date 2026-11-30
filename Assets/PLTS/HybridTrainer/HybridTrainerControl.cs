using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRSimpleInteractable))]
public sealed class HybridTrainerControl : MonoBehaviour
{
    public HybridTrainerSimulation trainer;
    public int action;
    public Transform pushVisual;
    Vector3 rest;
    float releaseAt;
    XRSimpleInteractable interaction;
    void Awake() {
        interaction=GetComponent<XRSimpleInteractable>();
        interaction.selectEntered.AddListener(Press);
        if(pushVisual) rest=pushVisual.localPosition;
    }
    public void Press(SelectEnterEventArgs args) {
        if(trainer) trainer.Operate(action);
        if(pushVisual) {pushVisual.localPosition=rest+Vector3.forward*.004f;releaseAt=Time.time+.18f;}
    }
    void Update() {if(pushVisual && Time.time>=releaseAt) pushVisual.localPosition=rest;}
    void OnDestroy() {if(interaction) interaction.selectEntered.RemoveListener(Press);}
}
