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
    public const int CurrentVersion = 2;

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

    public volatile int IterationEnd;
}

[InlineArray(64)]
public struct SafeString64
{
    private char _element0;
}
