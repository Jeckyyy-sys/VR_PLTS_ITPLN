using UnityEngine;using UnityEngine.InputSystem;using UnityEngine.EventSystems;using TMPro;using UnityEngine.UI;
namespace ITPLN.SolarLearning {
public sealed class EquipmentInfoPopup:MonoBehaviour {
 public GameObject view;
 public TMP_Text heading,body;
 public Button close;
 public Canvas canvas;
 readonly System.Collections.Generic.Dictionary<Collider,string> hits = new();
 CampusLearningJourney journey;
 System.Collections.IEnumerator Start(){
  close.onClick.AddListener(Hide);Hide();CampusEquipment.Bind(this,hits);
  yield return null;
  var ui=FindFirstObjectByType<OnGridUI>();
  if(!ui||!ui.model||!ui.model.environment||!ui.selectionPage)yield break;
  var conversion=ui.selectionPage.GetComponent<EnergyConversionLab>();
  if(!conversion)yield break;
  journey=gameObject.AddComponent<CampusLearningJourney>();
  journey.Bind(this,ui,conversion);
  if(!view.activeSelf)journey.Menu();
 }
 PhotovoltaicLab lab;
 public void Show(string title,string description){
  if(journey && journey.BlockEquipment)return;
  Present(title,description);
  if(journey && title=="PANEL SURYA" && lab)journey.PanelSelected(lab);
 }
 internal void Present(string title,string description){
  var camera=Camera.main;if(!camera)return;
  canvas.worldCamera=camera;
  VrPresentation.Place(view.transform,camera,!title.Contains(" / ") && title!="KONVERSI ENERGI",journey && journey.MenuVisible);
  heading.text=title;body.text=description;
  bool isPanel=title=="PANEL SURYA";
  if(isPanel&&!lab){
   var source=FindFirstObjectByType<SolarSimulationSystem>();
   if(source&&source.panel&&source.temperature&&source.sunlight&&source.inverter){
    lab=view.AddComponent<PhotovoltaicLab>();
    lab.Bind(this,source);
   }
  }
  if(lab)lab.Offer(isPanel);
  view.SetActive(true);Debug.Log("[EquipmentInfo] "+title,this);
 }
 public void Hide(){if(journey&&journey.ReturnFromHelp())return;if(journey)journey.Dismiss();view.SetActive(false);}
 void Update(){if(Keyboard.current!=null&&Keyboard.current.escapeKey.wasPressedThisFrame)Hide();var mouse=Mouse.current;var camera=Camera.main;if(mouse==null||camera==null||!mouse.leftButton.wasPressedThisFrame)return;
 // UI clicks must not pass through the popup and select equipment behind it.
 if(view.activeSelf)return;if(EventSystem.current&&EventSystem.current.IsPointerOverGameObject())return;
 Vector2 point=Cursor.lockState==CursorLockMode.Locked?new Vector2(Screen.width*.5f,Screen.height*.5f):mouse.position.ReadValue();
 SelectEquipment(camera.ScreenPointToRay(point));
 }
 public void SelectEquipment(Ray ray){
 if(!Physics.Raycast(ray,out var hit,12,~0,QueryTriggerInteraction.Ignore))return;
 var target=hit.collider.GetComponentInParent<EquipmentInfoTarget>();
 if(target)target.Show();
 else if(hits.TryGetValue(hit.collider,out var title))CampusEquipment.Show(this,title);
 }
}
}
