using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Saku_Overclock.Shared.Models;

/// <summary>
///     Adaptive features state, written by the service into <see cref="MapName" /> after every adaptive tick.
///     Seqlock: Iteration is odd while writing, IterationEnd equals Iteration when the snapshot is consistent.
///     Enumerations are passed as short strings, so clients do not depend on Core enums
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 8)]
public struct AdaptiveMetricsShared
{
    public const string MapName = @"Global\SakuOverclock_Adaptive";
    public const int CurrentVersion = 3;

    public volatile int Iteration;
    public int Version;

    /// <summary>
    ///     UTC ticks of the last write (stale data detection)
    /// </summary>
    public long Timestamp;

    #region Smart TDP optimization

    public bool PowerActive;
    public SafeString16 PowerState;
    public SafeString16 PowerSource;
    public SafeString16 PowerDeviceClass;
    public SafeString16 PowerReason;
    public SafeString64 PowerThrottle;
    public double PowerTarget;
    public double PowerFloor;
    public double PowerCeiling;
    public double PowerValue;
    public double PowerAverage;
    public double PowerLimitSustained;
    public double PowerLimitAverage;
    public double PowerLimitFast;
    public double PowerLimitStt;
    public double SweetSpot;
    public bool SweetSpotOpen;
    public double BoostUsed;
    public double BoostBudget;
    public int CalibrationLevel;
    public double ThermalResistance;
    public double ThermalTimeConstant;
    public double SustainablePower;
    public double BurstPower;
    public double IdlePower;

    #endregion

    #region Adaptive temperature limit

    public bool TemperatureActive;
    public SafeString16 TemperatureState;
    public SafeString16 TemperatureReason;
    public double TemperatureLimit;
    public double TemperatureIntensity;

    #endregion

    #region Turbo boost enhancement

    public bool TurboActive;
    public SafeString16 TurboStage;
    public double TurboSlowTime;
    public double TurboFastTime;
    public double TurboVendorSlowTime;
    public double TurboVendorFastTime;

    #endregion

    #region Automatic undervolting (v3)

    // New fields only extend the end: the transport is a raw struct image, so all sides must be updated together

    public bool UndervoltActive;

    /// <summary>
    ///     Stage: WaitingCapabilities / Probing / Unsupported / Ready / Confirming / Converged / Suspended
    /// </summary>
    public SafeString16 UndervoltStage;

    /// <summary>
    ///     Phase: Group / Refine / Converged / Suspended
    /// </summary>
    public SafeString16 UndervoltPhase;

    /// <summary>
    ///     Mode: None / AllCore / PerCore
    /// </summary>
    public SafeString16 UndervoltMode;

    /// <summary>
    ///     Deepest and shallowest applied margin, the average, the number of slots in use
    /// </summary>
    public int UndervoltAppliedMin;

    public int UndervoltAppliedMax;

    public double UndervoltAppliedAvg;

    public int UndervoltAppliedCount;

    /// <summary>
    ///     Level under the stability test: slot (group number for a group step), -1 when nothing is tested
    /// </summary>
    public int UndervoltTestedSlot;

    public int UndervoltTestedLevel;

    /// <summary>
    ///     Confirmation of the tested level: seconds and progress 0..1
    /// </summary>
    public double UndervoltConfirmSeconds;

    public double UndervoltConfirmProgress;

    /// <summary>
    ///     Stability counters: step failures, WHEA processor errors, unexplained crashes
    /// </summary>
    public int UndervoltFailures;

    public int UndervoltWheaErrors;

    public int UndervoltCrashes;

    /// <summary>
    ///     The SMU confirmed the written margin (Set + Get readback)
    /// </summary>
    public bool UndervoltVerified;

    /// <summary>
    ///     OC caps of the platform (raw SMU bits), for availability diagnostics
    /// </summary>
    public uint UndervoltOcCapsRaw;

    /// <summary>
    ///     Applied margin per core slot (index = CCD * 8 + core), int.MinValue = no such slot
    /// </summary>
    public SafeIntArray16 UndervoltSlots;

    /// <summary>
    ///     Current status, e.g. "PerCore -18..-25, testing -27 on core 3"
    /// </summary>
    public SafeString16 UndervoltStatus;

    #endregion

    public volatile int IterationEnd;
}

[InlineArray(64)]
public struct SafeString64
{
    private char _element0;
}

/// <summary>
///     Blittable inline int array for the shared struct (same idea as <see cref="SafeString64" />)
/// </summary>
[InlineArray(16)]
public struct SafeIntArray16
{
    private int _element0;
}
