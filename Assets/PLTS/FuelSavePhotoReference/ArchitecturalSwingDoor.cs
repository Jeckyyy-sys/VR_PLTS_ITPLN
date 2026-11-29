using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
[RequireComponent(typeof(XRSimpleInteractable))]
public sealed class ArchitecturalSwingDoor : MonoBehaviour {
 public float openAngle=-90f;
 public float speed=100f;
 public bool IsOpen {get;private set;}
 Quaternion closed;XRSimpleInteractable interaction;
 void Awake(){closed=transform.localRotation;interaction=GetComponent<XRSimpleInteractable>();interaction.selectEntered.AddListener(Toggle);}
 public void Toggle(SelectEnterEventArgs args){IsOpen=!IsOpen;Debug.Log("[ArchitectureDoor] "+name+": "+(IsOpen?"open":"closed"),this);}
 void Update(){transform.localRotation=Quaternion.RotateTowards(transform.localRotation,closed*Quaternion.Euler(0,IsOpen?openAngle:0,0),speed*Time.deltaTime);}
 void OnDestroy(){if(interaction)interaction.selectEntered.RemoveListener(Toggle);}
}
