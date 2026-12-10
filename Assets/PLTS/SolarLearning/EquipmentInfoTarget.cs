using UnityEngine;using UnityEngine.XR.Interaction.Toolkit;using UnityEngine.XR.Interaction.Toolkit.Interactables;
namespace ITPLN.SolarLearning {
public sealed class EquipmentInfoTarget:MonoBehaviour {
 public EquipmentInfoPopup popup;
 public string title="PANEL SURYA";
 [TextArea] public string description="Panel surya mengubah cahaya matahari menjadi listrik arus searah (DC). Listrik ini dialirkan ke inverter untuk diubah menjadi arus bolak-balik (AC) yang digunakan oleh peralatan listrik.";
 XRSimpleInteractable interactable;
 void Awake(){interactable=GetComponent<XRSimpleInteractable>();}
 void OnEnable(){if(interactable)interactable.selectEntered.AddListener(Selected);}
 void OnDisable(){if(interactable)interactable.selectEntered.RemoveListener(Selected);}
 void Selected(SelectEnterEventArgs args){Show();}
 public void Show(){if(popup)popup.Show(title,description);}
}
}
