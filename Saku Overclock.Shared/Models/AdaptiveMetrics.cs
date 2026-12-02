namespace Saku_Overclock.Shared.Models;

/// <summary>
///     Adaptive features metrics for UI and overlays. NaN means "unknown / not learned yet"
/// </summary>
public sealed class AdaptiveMetrics
{
    /// <summary>
    ///     At least one adaptive feature is active and the data is fresh
    /// </summary>
    public bool IsAvailable => PowerActive || TemperatureActive || TurboActive || UndervoltActive;

    #region Smart TDP optimization

    public bool PowerActive { get; set; }

    /// <summary>
    ///     Idle, Burst, Sustained, Cooldown
    /// </summary>
    public string PowerState { get; set; } = string.Empty;

    /// <summary>
    ///     Ac, Battery, LowBattery
    /// </summary>
    public string PowerSource { get; set; } = string.Empty;

    public string PowerDeviceClass { get; set; } = string.Empty;
    public string PowerReason { get; set; } = string.Empty;

    /// <summary>
    ///     Active limiters joined by '|', "None" if nothing limits the CPU
    /// </summary>
    public string PowerThrottle { get; set; } = string.Empty;

    public double PowerTarget { get; set; }
    public double PowerFloor { get; set; }
    public double PowerCeiling { get; set; }
    public double PowerValue { get; set; }
    public double PowerAverage { get; set; }
    public double PowerLimitSustained { get; set; }
    public double PowerLimitAverage { get; set; }
    public double PowerLimitFast { get; set; }
    public double PowerLimitStt { get; set; }
    public double SweetSpot { get; set; } = double.NaN;
    public bool SweetSpotOpen { get; set; }
    public double BoostUsed { get; set; }
    public double BoostBudget { get; set; }

    /// <summary>
    ///     Remaining boost above the sweet spot, s
    /// </summary>
    public double BoostLeft => Math.Max(0, BoostBudget - BoostUsed);

    /// <summary>
    ///     Efficiency calibration sweep level, -1 if not running
    /// </summary>
    public int CalibrationLevel { get; set; } = -1;

    public double ThermalResistance { get; set; } = double.NaN;
    public double ThermalTimeConstant { get; set; } = double.NaN;
    public double SustainablePower { get; set; } = double.NaN;
    public double BurstPower { get; set; } = double.NaN;
    public double IdlePower { get; set; } = double.NaN;

    #endregion

    #region Adaptive temperature limit

    public bool TemperatureActive { get; set; }

    /// <summary>
    ///     Idle, Burst, Sustained, Cooldown
    /// </summary>
    public string TemperatureState { get; set; } = string.Empty;

    public string TemperatureReason { get; set; } = string.Empty;
    public double TemperatureLimit { get; set; }

    /// <summary>
    ///     Load intensity 0..1
    /// </summary>
    public double TemperatureIntensity { get; set; }

    #endregion

    #region Turbo boost enhancement

    public bool TurboActive { get; set; }

    /// <summary>
    ///     Observing, Baseline, Tuned, Stored, Unsupported
    /// </summary>
    public string TurboStage { get; set; } = string.Empty;

    /// <summary>
    ///     Long boost (STAPM) time, s
    /// </summary>
    public double TurboSlowTime { get; set; } = double.NaN;

    /// <summary>
    ///     Short boost (slow PPT) time, s. NaN if the platform has none
    /// </summary>
    public double TurboFastTime { get; set; } = double.NaN;

    public double TurboVendorSlowTime { get; set; } = double.NaN;
    public double TurboVendorFastTime { get; set; } = double.NaN;

    #endregion

    #region Automatic undervolting

    public bool UndervoltActive { get; set; }

    /// <summary>
    ///     WaitingCapabilities, Probing, Unsupported, Ready, Confirming, Converged, Suspended
    /// </summary>
    public string UndervoltStage { get; set; } = string.Empty;

    /// <summary>
    ///     Group, Refine, Converged, Suspended
    /// </summary>
    public string UndervoltPhase { get; set; } = string.Empty;

    /// <summary>
    ///     None, AllCore, PerCore
    /// </summary>
    public string UndervoltMode { get; set; } = string.Empty;

    /// <summary>
    ///     Deepest, shallowest and average applied margin over the cores that have one
    /// </summary>
    public int UndervoltAppliedMin { get; set; }

    public int UndervoltAppliedMax { get; set; }

    public double UndervoltAppliedAvg { get; set; }

    public int UndervoltAppliedCount { get; set; }

    /// <summary>
    ///     Slot under the stability test (group number for a group step), -1 when nothing is tested
    /// </summary>
    public int UndervoltTestedSlot { get; set; } = -1;

    public int UndervoltTestedLevel { get; set; }

    public double UndervoltConfirmSeconds { get; set; }

    /// <summary>
    ///     Confirmation of the tested level, 0..1
    /// </summary>
    public double UndervoltConfirmProgress { get; set; }

    /// <summary>
    ///     Stability counters: step failures, WHEA processor errors, unexplained crashes
    /// </summary>
    public int UndervoltFailures { get; set; }

    public int UndervoltWheaErrors { get; set; }

    public int UndervoltCrashes { get; set; }

    /// <summary>
    ///     The SMU confirmed a written margin (Set + Get readback)
    /// </summary>
    public bool UndervoltVerified { get; set; }

    public uint UndervoltOcCapsRaw { get; set; }

    /// <summary>
    ///     Applied margin per core slot (index = CCD * 8 + core), int.MinValue = no such slot
    /// </summary>
    public int[] UndervoltSlots { get; set; } = [];

    public string UndervoltStatus { get; set; } = string.Empty;

    /// <summary>
    ///     Compact per-core list for displays: "−18 −20 −22 ..." (only existing slots)
    /// </summary>
    public string UndervoltSlotsText
    {
        get
        {
            Span<char> buffer = stackalloc char[16 * 6];
            var written = 0;
            foreach (var value in UndervoltSlots)
            {
                if (value == int.MinValue)
                {
                    continue;
                }

                Span<char> number = stackalloc char[8];
                if (value.TryFormat(number, out var len))
                {
                    number[..len].CopyTo(buffer[written..]);
                    written += len;
                    buffer[written++] = ' ';
                }
            }

            return new string(buffer[..Math.Max(0, written - 1)]);
        }
    }

    #endregion
}
