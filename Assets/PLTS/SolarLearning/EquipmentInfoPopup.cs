using UnityEngine;using UnityEngine.InputSystem;using UnityEngine.EventSystems;using TMPro;using UnityEngine.UI;
namespace ITPLN.SolarLearning {
public sealed class EquipmentInfoPopup:MonoBehaviour {
 public GameObject view;
 public TMP_Text heading,body;
 public Button close;
 public Canvas canvas;
 readonly System.Collections.Generic.Dictionary<Collider,string> hits = new();
 void Start(){close.onClick.AddListener(Hide);Hide();CampusEquipment.Bind(this,hits);}
 public void Show(string title,string description){var camera=Camera.main;if(!camera)return;canvas.worldCamera=camera;view.transform.position=camera.transform.position+camera.transform.forward*1.15f-camera.transform.up*.08f;view.transform.rotation=Quaternion.LookRotation(view.transform.position-camera.transform.position,camera.transform.up);heading.text=title;body.text=description;view.SetActive(true);Debug.Log("[EquipmentInfo] "+title,this);}
 public void Hide(){view.SetActive(false);}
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
