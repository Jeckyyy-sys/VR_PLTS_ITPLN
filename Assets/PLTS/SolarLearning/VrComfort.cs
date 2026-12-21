using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR;
using Unity.XR.CoreUtils;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Turning;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;

namespace ITPLN.SolarLearning
{
    internal static class VrPresentation
    {
        internal static readonly Color Dc=new Color32(255,203,88,255);
        internal static readonly Color Ac=new Color32(70,224,212,255);
        internal static readonly Color Loss=new Color32(255,142,126,255);
        internal static readonly Color Navy=new Color32(9,26,45,255);

        internal static void Style(Button b)
        {
            if(!b)return;
            b.transition=Selectable.Transition.ColorTint;
            var c=b.colors;
            c.colorMultiplier=1;
            c.normalColor=Color.white;
            c.highlightedColor=new Color(1.65f,1.65f,1.65f);
            c.selectedColor=new Color(1.14f,1.14f,1.14f);
            c.pressedColor=new Color(.55f,.68f,.78f);
            c.disabledColor=new Color(.54f,.54f,.54f,1);
            c.fadeDuration=.075f;
            b.colors=c;
            var label=b.GetComponentInChildren<TMP_Text>(true);
            if(!label)return;
            label.raycastTarget=false;
            label.enableAutoSizing=true;
            label.fontSizeMin=Mathf.Min(18,label.fontSize);
            label.fontSizeMax=23;
        }

        internal static void Prepare(EquipmentInfoPopup popup,OnGridUI ui)
        {
            var bg=popup.view.GetComponent<Image>();
            if(bg)bg.color=Navy;
            popup.heading.color=Ac;
            popup.body.color=Color.white;
            popup.heading.enableAutoSizing=popup.body.enableAutoSizing=true;
            popup.body.fontSizeMin=20;
            popup.body.fontSizeMax=26;
            popup.heading.fontSizeMax=31;
            popup.heading.fontSizeMin=21;
            popup.close.image.color=new Color32(29,78,109,255);
            popup.close.GetComponentInChildren<TMP_Text>(true).text="Tutup";
            Style(popup.close);
            var hint=popup.view.transform.Find("Close hint");
            if(hint)hint.GetComponent<TMP_Text>().text="Y kiri  •  Tutup / menu";
            foreach(var b in ui.GetComponentsInChildren<Button>(true))
            {
                Style(b);
                var t=b.GetComponentInChildren<TMP_Text>(true);
                if(!t)continue;
                t.text=t.text switch {
                    "START"=>"Mulai","STOP"=>"Berhenti","RESET"=>"Atur ulang",
                    "AUTOMATIC"=>"Otomatis","MANUAL"=>"Manual",
                    "START ON-GRID"=>"Mulai on-grid","STOP ON-GRID"=>"Berhenti on-grid",
                    "RESET kWh"=>"Nolkan kWh","DC ISOLATOR"=>"Isolator DC",_=>t.text
                };
            }
        }

        // World-locked until reopened. Never follow head roll or pitch with the text.
        internal static void Place(Transform view,Camera camera,bool info,bool menu=false)
        {
            var head=camera.transform;
            var forward=Vector3.ProjectOnPlane(head.forward,Vector3.up);
            if(forward.sqrMagnitude<.01f)forward=Vector3.Cross(head.right,Vector3.up);
            forward.Normalize();
            float distance=1.35f;
            if(Physics.SphereCast(head.position,.07f,forward,out var hit,distance,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))
                distance=Mathf.Clamp(hit.distance-.08f,.85f,distance);
            // The desktop simulator parks both controller meshes across the lower
            // center of the camera. Keep the menu clear without moving the XR rig.
            bool desktopMenu=menu && !XRSettings.isDeviceActive;
            float offset=desktopMenu ? .316f : info ? -.18f : -.08f;
            view.SetPositionAndRotation(head.position+forward*distance+Vector3.up*(distance*offset),
                Quaternion.LookRotation(forward,Vector3.up));
            view.localScale=Vector3.one*(distance*(desktopMenu ? .0012f : .00136f));
        }
    }

    public sealed class VrComfort : MonoBehaviour
    {
        SnapTurnProvider snap;
        TeleportationProvider teleport;
        XROrigin rig;
        EquipmentInfoPopup popup;
        CampusLearningJourney journey;
        bool held, saved;
        Vector3 bookmark;
        Collider floor;

        internal void Bind(EquipmentInfoPopup owner, CampusLearningJourney guide)
        {
            popup=owner;
            journey=guide;
            rig=FindFirstObjectByType<XROrigin>();
            snap=FindFirstObjectByType<SnapTurnProvider>();
            teleport=FindFirstObjectByType<TeleportationProvider>();
            Snap(30);
        }

        void Update()
        {
            var left=InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
            bool down=left.TryGetFeatureValue(CommonUsages.secondaryButton,out bool value)&&value;
            if(down&&!held)
            {
                if(popup.view.activeSelf)journey.LeaveNavigation();
                else journey.Menu();
            }
            held=down;
        }

        internal string Snap(int degrees)
        {
            if(!snap)return "Putaran bertahap tidak tersedia.";
            foreach(var m in FindObjectsByType<ControllerInputActionManager>(FindObjectsSortMode.None))
                if(m.smoothTurnEnabled)m.smoothTurnEnabled=false;
            snap.turnAmount=degrees;
            snap.debounceTime=.5f;
            snap.enableTurnAround=false;
            return $"Putaran bertahap {degrees}° aktif. Lepas stik setelah berputar.";
        }

        bool Clear(Vector3 point)
        {
            if(!rig || !rig.Camera)return false;
            float h=Mathf.Max(1.95f,rig.CameraInOriginSpaceHeight+.15f);
            foreach(var c in Physics.OverlapCapsule(point+Vector3.up*.36f,point+Vector3.up*(h-.3f),.3f,
                Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))
                if(!c.transform.IsChildOf(rig.transform))return false;
            return true;
        }

        internal string SaveSpot()
        {
            if(!rig || !rig.Camera || !teleport)return "Navigasi XR belum siap.";
            var origin=rig.Camera.transform.position;
            origin.y=rig.Origin.transform.position.y+.24f;
            if(!Physics.Raycast(origin,Vector3.down,out var hit,.48f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)
                || hit.normal.y<.98f || hit.rigidbody || hit.collider.transform.IsChildOf(rig.transform) || !Clear(hit.point))
                return "Titik ditolak. Berdiri di lantai rata, jauh dari alat dan dinding.";
            floor=hit.collider;
            bookmark=hit.point;
            saved=true;
            return "Titik tersimpan. Pilih Kembali ke titik dari lokasi lain.";
        }

        internal string ReturnToSpot()
        {
            if(!saved)return "Simpan titik berdiri dahulu.";
            if(!teleport || !teleport.isActiveAndEnabled || !floor || !Clear(bookmark)
                || !Physics.Raycast(bookmark+Vector3.up*.18f,Vector3.down,out var hit,.25f,
                    Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)
                || hit.collider!=floor || hit.normal.y<.98f || Vector3.Distance(hit.point,bookmark)>.03f)
                return "Tujuan terhalang atau lantai berubah. Perpindahan dibatalkan.";
            if(!teleport.QueueTeleportRequest(new TeleportRequest{
                destinationPosition=bookmark,destinationRotation=Quaternion.identity,
                matchOrientation=MatchOrientation.None,requestTime=Time.time}))
                return "Teleport belum siap. Coba lagi.";
            // Dismiss the navigation page without reopening the menu at the departure point.
            journey.LeaveNavigation();
            return "Permintaan teleport dikirim.";
        }
    }
}
