using System.Linq;
using ITPLN.SolarLearning;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public static class PanelExplanationSetup
{
    public static void Install()
    {
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/ITPLNCampusPLTS.unity");
        var popup = Object.FindFirstObjectByType<EquipmentInfoPopup>();
        var panel = Object.FindFirstObjectByType<HybridTrainerSimulation>().transform;
        var solar = Object.FindObjectsByType<EquipmentInfoTarget>(FindObjectsSortMode.None)
            .Where(t => t.title == "PANEL SURYA").ToArray();
        if (!popup || !popup.close || !popup.view || !popup.body || !popup.heading || solar.Length != 10)
            throw new System.Exception("Check scene popup references and solar targets before installing.");
        foreach (var target in solar)
        {
            target.description = "Panel surya mengubah cahaya matahari menjadi listrik arus searah (DC).";
            EditorUtility.SetDirty(target);
        }
        var face = panel.Find("Hybrid panel information");
        if (!face)
        {
            face = new GameObject("Hybrid panel information").transform;
            face.SetParent(panel, false);
            face.localPosition = new Vector3(0, 1.99f, -.18f);
            face.gameObject.AddComponent<BoxCollider>().size = new Vector3(.96f, .82f, .006f);
        }
        foreach (var part in new[] { face, panel.Find("Hybrid cabinet body"), panel.Find("Hybrid lower door") })
        {
            var collider = part.GetComponent<BoxCollider>();
            if (!collider) collider = part.gameObject.AddComponent<BoxCollider>();
            var xr = part.GetComponent<XRSimpleInteractable>();
            if (!xr) xr = part.gameObject.AddComponent<XRSimpleInteractable>();
            if (!xr.colliders.Contains(collider)) xr.colliders.Add(collider);
            var info = part.GetComponent<EquipmentInfoTarget>();
            if (!info) info = part.gameObject.AddComponent<EquipmentInfoTarget>();
            info.popup = popup;
            info.title = "PANEL LISTRIK HIBRIDA";
            info.description = "Panel ini mengatur listrik dari turbin angin dan panel surya untuk mengisi baterai dan menyalakan peralatan melalui inverter.";
            EditorUtility.SetDirty(info);
        }
        Physics.SyncTransforms();
        var controls = panel.GetComponentsInChildren<HybridTrainerControl>();
        foreach (var control in controls)
        {
            var start = control.transform.position - panel.forward * .5f;
            if (!Physics.Raycast(start, panel.forward, out var hit, .6f) || hit.transform == face)
                throw new System.Exception("Control blocked: " + control.name);
        }
        if (!Physics.Raycast(face.position - panel.forward * .5f, panel.forward, out var center, .6f) || center.transform != face)
            throw new System.Exception("Panel center is obstructed");
        var camera = Camera.main;
        if (!camera) throw new System.Exception("Missing main camera");
        var originalPopup = popup;
        popup = Object.Instantiate(originalPopup);
        var panelInfo = face.GetComponent<EquipmentInfoTarget>();
        panelInfo.popup = popup;
        panelInfo.Show();
        panelInfo.popup = originalPopup;
        if (!popup.view.activeSelf || popup.heading.text != "PANEL LISTRIK HIBRIDA")
            throw new System.Exception("Popup failed to open");
        popup.Hide();
        if (popup.view.activeSelf) throw new System.Exception("Popup failed to close");
        Object.DestroyImmediate(popup.gameObject);
        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene)) throw new System.Exception("Scene save failed");
        Debug.Log("Panel popup checks passed. Controls: " + controls.Length + ", solar panels: " + solar.Length);
    }
}
