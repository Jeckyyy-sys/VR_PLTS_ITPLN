using TMPro;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public sealed class InverterSimulation : MonoBehaviour
{
    [Header("Optional PV learning model (assumed inverter ratings)")]
    public ITPLN.SolarLearning.SolarPanelSimulation solarSource;
    [Range(.5f, 1f)] public float solarConversionEfficiency = .94f;
    [Min(1)] public float solarRatedAcWatts = 3000f;
    [Min(0)] public float solarMinimumDcVoltage = 20f;
    [Min(1)] public float solarMaximumDcVoltage = 500f;
    public ITPLN.SolarLearning.ElectricalNetworkSimulation solarNetwork; private bool NetworkReady => !solarNetwork || (solarNetwork.DcPathClosed && solarNetwork.AcPathClosed && solarNetwork.DemandWatts > .01f); public bool SolarLearningActive { get; private set; }
    private bool savedBattery, savedPv, savedAcOutput, savedAcInput, savedPowered;
    public float SolarInputWatts { get; private set; }
    public float SolarInputVoltage { get; private set; }
    public float SolarInputCurrent { get; private set; }
    public float ConversionLossWatts => SolarLearningActive ? Mathf.Max(0, SolarInputWatts - OutputWatts) : 0;
    public float UnusedPvWatts => solarSource ? Mathf.Max(0, solarSource.PowerWatts - SolarInputWatts) : 0;
    public string EfficiencyLabel => SolarInputWatts > 0 ? $"{SolarEfficiency*100:F1}%" : "—";
    public float SolarEfficiency => OutputWatts > 0 && SolarInputWatts > 0 ? OutputWatts / SolarInputWatts : 0;
    public bool SolarVoltageValid => solarSource && solarSource.Voltage >= solarMinimumDcVoltage && solarSource.Voltage <= solarMaximumDcVoltage;
    public void BeginSolarLearning(ITPLN.SolarLearning.SolarPanelSimulation source)
    {
        if (!SolarLearningActive) { legacyEnergy=EnergyKwh; savedBattery=BatteryConnected; savedPv=PvConnected; savedAcOutput=AcOutputConnected; savedAcInput=AcInputConnected; savedPowered=Powered; }
        solarSource = source; SolarLearningActive = true;
        PvConnected = true; AcOutputConnected = true; Powered = true;
        RefreshOutputs();
    }
    public void StopSolarLearning() { if (!SolarLearningActive) return; Powered = false; RefreshOutputs(); }
    public void ReturnToLegacyControl()
    {
        if (!SolarLearningActive) return;
        SolarLearningActive=false; EnergyKwh=legacyEnergy; BatteryConnected=savedBattery; PvConnected=savedPv;
        AcOutputConnected=savedAcOutput; AcInputConnected=savedAcInput; Powered=savedPowered;
        SolarInputWatts=SolarInputVoltage=SolarInputCurrent=0;
        RefreshOutputs();
    }
    public void SetSessionEnergy(double kwh) { if (SolarLearningActive) EnergyKwh = kwh; }
    private double legacyEnergy;
    public void ResetSolarMeter() { if (SolarLearningActive) EnergyKwh = 0; powerHeld = false; }
    public void RefreshSolarMeasurements()
    {
        OutputActive = BatteryInstallationReady && NetworkReady && Powered && AcOutputConnected && PvConnected && pvAvailable && SolarVoltageValid && solarSource.PowerWatts > .01f;
        UpdateMeasurements(0);
        if (loadIndicator) loadIndicator.SetActive(OutputActive);
    }
    [Header("Assumed source availability for the learning simulation")]
    public bool batteryAvailable = true;
    [Tooltip("Off-grid installation interlock: all removable batteries must be docked.")]
    public bool requireInstalledBatteries;
    public bool BatteryInstallationReady => !requireInstalledBatteries || batteryAvailable;
    public void SetBatteryInstallationAvailable(bool available)
    {
        batteryAvailable = available;
        RefreshOutputs();
        if (solarNetwork && solarNetwork.system) solarNetwork.system.Evaluate(0);
    }
    public bool pvAvailable = true;
    public bool externalAcAvailable;
    public TMP_Text lcd;
    public TMP_Text statusBoard;
    public TMP_Text[] switchLabels;
    public Transform[] switchHandles;
    public GameObject loadIndicator;
    public Transform motorRotor;
    [Header("Illustrative model values, not device specifications")]
    [Min(1f)] public float nominalVoltage = 230f;
    [Min(1f)] public float frequencyHz = 50f;
    [Min(2)] public int motorPoles = 4;
    [Range(50f, 1000f)] public float requestedLoadWatts = 100f;
    [Range(0.1f, 1f)] public float powerFactor = 0.85f;

    public float OutputVoltage { get; private set; }
    public float OutputCurrent { get; private set; }
    public float OutputWatts { get; private set; }
    public double EnergyKwh { get; private set; }
    public float MotorRpm { get; private set; }
    public int DisplayPage { get; private set; }

    public bool BatteryConnected { get; private set; }
    public bool PvConnected { get; private set; }
    public bool AcOutputConnected { get; private set; }
    public bool AcInputConnected { get; private set; }
    public bool Powered { get; private set; }
    public bool OutputActive { get; private set; }

    private bool powerHeld;
    private float powerPressedAt;
    private bool previousSourceAvailable;
    private float nextDisplayTime;
    private string message = "Aktifkan BATT, tahan POWER 1 detik, lalu aktifkan AC OUT.";

    private bool SourceAvailable => BatteryInstallationReady && (SolarLearningActive
        ? PvConnected && pvAvailable && SolarVoltageValid && solarSource.PowerWatts > .01f
        : (BatteryConnected && batteryAvailable) || (AcInputConnected && externalAcAvailable));

    private void Start()
    {
        RefreshOutputs();
    }

    private void Update()
    {
        if (SourceAvailable != previousSourceAvailable)
            RefreshOutputs();

        if (SolarLearningActive && solarNetwork && solarNetwork.system && !solarNetwork.system.Running) powerHeld = false;
        if (powerHeld && Time.unscaledTime - powerPressedAt >= 1f)
        {
            powerHeld = false;
            Powered = !Powered && SourceAvailable;
            message = SourceAvailable
                ? (Powered ? "Inverter aktif. AC OUT menghubungkan beban." : "Inverter dimatikan.")
                : "Sumber belum tersedia. Aktifkan BATT pada simulasi ini.";
            RefreshOutputs();
        }

        UpdateMeasurements(Time.deltaTime);
        if (motorRotor != null)
            motorRotor.Rotate(0f, 0f, MotorRpm * 6f * Time.deltaTime, Space.Self);
        if (Time.unscaledTime >= nextDisplayTime)
        {
            UpdateDisplay();
            nextDisplayTime = Time.unscaledTime + 0.1f;
        }
    }

    public void NextDisplay(SelectEnterEventArgs args)
    {
        DisplayPage = (DisplayPage + 1) % 4;
        UpdateDisplay();
    }

    public void IncreaseLoad(SelectEnterEventArgs args)
    {
        requestedLoadWatts = Mathf.Clamp(requestedLoadWatts + 50f, 50f, 1000f);
        RefreshOutputs();
    }

    public void DecreaseLoad(SelectEnterEventArgs args)
    {
        requestedLoadWatts = Mathf.Clamp(requestedLoadWatts - 50f, 50f, 1000f);
        RefreshOutputs();
    }

    private void UpdateMeasurements(float seconds)
    {
        if (SolarLearningActive)
        {
            // PV-only exercise: existing battery hardware remains, but is not an unmodelled energy source.
            float efficiency = Mathf.Clamp(solarConversionEfficiency, .5f, 1f);
            SolarInputVoltage = (!solarNetwork || solarNetwork.DcPathClosed) && PvConnected && pvAvailable && solarSource ? solarSource.Voltage : 0;
            SolarInputWatts = BatteryInstallationReady && NetworkReady && OutputActive && solarSource ? Mathf.Min(Mathf.Min(solarSource.PowerWatts, solarNetwork ? solarNetwork.DemandWatts / efficiency : float.MaxValue), Mathf.Max(1, solarRatedAcWatts) / efficiency) : 0;
            SolarInputCurrent = SolarInputVoltage > 0 ? SolarInputWatts / SolarInputVoltage : 0;
            OutputWatts = SolarInputWatts * efficiency;
            OutputVoltage = OutputWatts > .01f ? Mathf.Max(1, nominalVoltage) : 0;
            OutputCurrent = OutputVoltage > 0 ? OutputWatts / (OutputVoltage * Mathf.Clamp(powerFactor, .1f, 1)) : 0;
            // The learning session integrates the final post-protection power once.
            MotorRpm = Mathf.MoveTowards(MotorRpm, OutputWatts > 0 ? 120 * frequencyHz / Mathf.Max(2,motorPoles) * .97f : 0, 600 * seconds);
            return;
        }
        requestedLoadWatts = Mathf.Clamp(requestedLoadWatts, 50f, 1000f);
        OutputVoltage = OutputActive ? Mathf.Max(1f, nominalVoltage) : 0f;
        OutputWatts = OutputActive ? requestedLoadWatts : 0f;
        OutputCurrent = OutputActive
            ? OutputWatts / (OutputVoltage * Mathf.Clamp(powerFactor, 0.1f, 1f))
            : 0f;
        EnergyKwh += OutputWatts * (double)seconds / 3600000d;
        float slip = Mathf.Lerp(0.01f, 0.05f, requestedLoadWatts / 1000f);
        float targetRpm = OutputActive
            ? 120f * Mathf.Max(1f, frequencyHz) / Mathf.Max(2, motorPoles) * (1f - slip)
            : 0f;
        MotorRpm = Mathf.MoveTowards(MotorRpm, targetRpm, 600f * seconds);
    }

    public void BeginPowerHold(SelectEnterEventArgs args)
    {
        powerHeld = true;
        powerPressedAt = Time.unscaledTime;
    }

    public void EndPowerHold(SelectExitEventArgs args)
    {
        powerHeld = false;
    }

    public void ToggleBattery(SelectEnterEventArgs args)
    {
        BatteryConnected = !BatteryConnected;
        RefreshOutputs();
    }

    public void TogglePv(SelectEnterEventArgs args)
    {
        PvConnected = !PvConnected;
        RefreshOutputs();
    }

    public void ToggleAcOutput(SelectEnterEventArgs args)
    {
        AcOutputConnected = !AcOutputConnected;
        RefreshOutputs();
    }

    public void ToggleAcInput(SelectEnterEventArgs args)
    {
        AcInputConnected = !AcInputConnected;
        RefreshOutputs();
    }

    public void RefreshOutputs()
    {
        if (!SourceAvailable && Powered && !SolarLearningActive)
        {
            Powered = false;
            message = "Sumber terputus. Aktifkan sumber lalu tahan POWER untuk mulai kembali.";
        }

        previousSourceAvailable = SourceAvailable;
        OutputActive = BatteryInstallationReady && Powered && AcOutputConnected && (!SolarLearningActive || (SourceAvailable && NetworkReady));
        if (loadIndicator != null)
            loadIndicator.SetActive(OutputActive);

        SetSwitch(0, "BATT", BatteryConnected);
        SetSwitch(1, "PV", PvConnected);
        SetSwitch(2, "AC OUT", AcOutputConnected);
        SetSwitch(3, "AC IN", AcInputConnected);

        UpdateMeasurements(0f);
        UpdateDisplay();
    }

    private void UpdateDisplay()
    {
        if (lcd != null)
        {
            switch (DisplayPage)
            {
                case 0: lcd.text = EnergyKwh.ToString("F6") + "\nkWh"; break;
                case 1: lcd.text = OutputVoltage.ToString("F1") + "\nV AC"; break;
                case 2: lcd.text = OutputCurrent.ToString("F2") + "\nA AC"; break;
                default: lcd.text = MotorRpm.ToString("F0") + "\nRPM"; break;
            }
        }

        if (statusBoard != null)
        {
            if (SolarLearningActive)
            {
                statusBoard.text = "SIMULASI PV → INVERTER\n\n" + (BatteryInstallationReady ? "BATERAI TERPASANG\n" : "BATERAI BELUM TERPASANG — OUTPUT OFF\n")
                    + $"PV {(PvConnected ? "ON" : "OFF")}  |  AC OUT {(AcOutputConnected ? "ON" : "OFF")}\n"
                    + $"DC {SolarInputVoltage:F1} V | {SolarInputCurrent:F2} A\n{SolarInputWatts:F1} W input\n"
                    + $"AC {OutputVoltage:F0} V | {OutputWatts:F1} W\nEfisiensi {EfficiencyLabel}\n\n"
                    + "Baterai wajib terpasang untuk operasi off-grid. Energi baterai belum dimodelkan.\n"
                    + "Rating inverter dan efisiensi adalah asumsi Inspector.\nGunakan dashboard Solar Learning.";
                return;
            }
            string pv = PvConnected && pvAvailable ? "TERSEDIA" : "TERPUTUS";
            string ac = AcInputConnected && externalAcAvailable ? "TERSEDIA" : "TIDAK TERSEDIA";
            statusBoard.text = "SIMULASI INVERTER\n\n"
                + "Inverter  " + (Powered ? "ON" : "OFF") + "\n"
                + "Baterai  " + (BatteryConnected && batteryAvailable ? "TERHUBUNG" : "TERPUTUS") + "\n"
                + "PV  " + pv + "\nAC eksternal  " + ac + "\n"
                + "Keluaran AC  " + (OutputActive ? "AKTIF" : "MATI") + "\n\n"
                + $"{OutputVoltage:F1} V   |   {OutputCurrent:F2} A\n"
                + $"{OutputWatts:F0} W   |   {EnergyKwh:F6} kWh\n"
                + $"Motor {MotorRpm:F0} RPM\nBeban dipilih {requestedLoadWatts:F0} W\n\n"
                + "UP/DOWN: beban +/-50 W\nFUNCTION: ganti halaman LCD\n\n"
                + message + "\n\nAngka model belajar. "
                + $"Asumsi {nominalVoltage:F0} V, {frequencyHz:F0} Hz, {motorPoles} kutub, PF {powerFactor:F2}. "
                + "RPM milik motor simulasi. kWh dihitung selama Play Mode. "
                + "Pengisian baterai dan proteksi perangkat belum dimodelkan.";
        }
    }

    private void SetSwitch(int index, string label, bool enabled)
    {
        if (switchLabels != null && index < switchLabels.Length && switchLabels[index] != null)
            switchLabels[index].text = label + "\n" + (enabled ? "ON" : "OFF");
        if (switchHandles != null && index < switchHandles.Length && switchHandles[index] != null)
            switchHandles[index].localRotation = Quaternion.Euler(0f, 0f, enabled ? 28f : -28f);
    }

    private void OnDisable()
    {
        powerHeld = false;
        Powered = false;
        OutputActive = false;
        OutputVoltage = 0f;
        OutputCurrent = 0f;
        OutputWatts = 0f;
        MotorRpm = 0f;
        if (loadIndicator != null)
            loadIndicator.SetActive(false);
    }
}

