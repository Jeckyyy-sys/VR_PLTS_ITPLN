using TMPro;using UnityEngine;using UnityEngine.UI;
namespace ITPLN.SolarLearning {
public sealed class OnGridUI:MonoBehaviour {
 public OnGridSimulation model;
 public GameObject page,protectionPage;
 public Button navigation,protectionNavigation,legacyNavigation;
 public GameObject selectionPage;
 public Button chooseOffGrid,chooseOnGrid;
 public TMP_Text systemHeading;
 public Button[] buttons;
 public TMP_Text readings,state,indoorReadout;
 public void ShowSelection(){selectionPage.SetActive(true);page.SetActive(false);protectionPage.SetActive(false);protectionNavigation.gameObject.SetActive(false);legacyNavigation.gameObject.SetActive(false);systemHeading.text="SOLAR LAB  /  PILIH SISTEM";}
 public void ChooseOffGrid(){selectionPage.SetActive(false);page.SetActive(false);protectionPage.SetActive(false);protectionNavigation.gameObject.SetActive(true);legacyNavigation.gameObject.SetActive(true);systemHeading.text="SOLAR LAB  /  OFF-GRID";}
 public void ChooseOnGrid(){selectionPage.SetActive(false);page.SetActive(true);protectionPage.SetActive(false);protectionNavigation.gameObject.SetActive(false);legacyNavigation.gameObject.SetActive(false);systemHeading.text="SOLAR LAB  /  ON-GRID";}
 void Start(){navigation.onClick.AddListener(ShowSelection);chooseOffGrid.onClick.AddListener(ChooseOffGrid);chooseOnGrid.onClick.AddListener(ChooseOnGrid);ShowSelection();protectionNavigation.onClick.AddListener(()=>page.SetActive(false));legacyNavigation.onClick.AddListener(()=>page.SetActive(false));
 buttons[0].onClick.AddListener(model.StartSystem);buttons[1].onClick.AddListener(model.StopSystem);buttons[2].onClick.AddListener(model.ToggleDc);buttons[3].onClick.AddListener(model.ToggleAc);buttons[4].onClick.AddListener(model.ToggleGrid);buttons[5].onClick.AddListener(model.LoadDown);buttons[6].onClick.AddListener(model.LoadUp);buttons[7].onClick.AddListener(model.ResetMeter);}
 void Update(){Refresh();}
 public void Refresh(){if(!model)return;var m=model;readings.text=$"ARRAY LUAR   {m.array.seriesPanels}S × {m.array.parallelStrings}P  |  {m.array.NominalWatts:F0} Wp\nPV tersedia   {m.array.PowerWatts:F1} W   |   {m.array.Voltage:F1} V DC\nINPUT INVERTER   {(m.dcClosed?m.array.Voltage:0):F1} V   •   {m.DcCurrent:F2} A   •   {m.DcPower:F1} W\nAC 3 FASA   {(m.Connected?m.gridVoltage:0):F0} V L-L   •   {m.AcCurrent:F2} A   •   {(m.Connected?m.gridFrequency:0):F1} Hz\nDAYA AC   {m.AcPower:F1} W    |    EFISIENSI {(m.DcPower>0?100*m.AcPower/m.DcPower:0):F1}%\n\nBEBAN GEDUNG (model)   {m.loadDemandWatts:F0} W\nPV ke beban   {m.LocalSolarWatts:F1} W\nEkspor jaringan   {m.ExportWatts:F1} W   |   Impor   {m.ImportWatts:F1} W\nProduksi   {m.ProductionKwh:F6} kWh\nEkspor   {m.ExportKwh:F6} kWh   |   Impor   {m.ImportKwh:F6} kWh";
 state.text=m.State;state.color=m.Connected?new Color(.3f,1,.6f):new Color(1,.7f,.3f);if(indoorReadout)indoorReadout.text=$"ON-GRID • SUNNY TRIPOWER\n7 panel luar → DC → inverter → AC\n{m.AcPower:F0} W AC  |  {m.ProductionKwh:F5} kWh\n{m.State}\nKontrol: dashboard Solar Lab / ON-GRID";}
}
}
