using System.IO.MemoryMappedFiles;
using System.Runtime.CompilerServices;
using System.Runtime.Versioning;

namespace Saku_Overclock.Shared.Models;

/// <summary>
///     Reads <see cref="AdaptiveMetricsShared" /> written by the service. Missing mapping (older service, service
///     stopped) or stale data simply means "no adaptive metrics"
/// </summary>
[SupportedOSPlatform("windows")]
public sealed class AdaptiveMetricsReader : IDisposable
{
    private static readonly long StaleTicks = TimeSpan.FromSeconds(5).Ticks;
    private const int MaxAttempts = 5;

    private MemoryMappedFile? _mmf;
    private MemoryMappedViewAccessor? _accessor;
    private readonly AdaptiveMetrics _metrics = new();

    /// <summary>
    ///     Read the latest snapshot
    /// </summary>
    /// <returns>Metrics when at least one adaptive feature is active, otherwise null</returns>
    public AdaptiveMetrics? Read()
    {
        try
        {
            if (_accessor == null)
            {
                _mmf = MemoryMappedFile.OpenExisting(AdaptiveMetricsShared.MapName, MemoryMappedFileRights.Read);
                _accessor = _mmf.CreateViewAccessor(0, Unsafe.SizeOf<AdaptiveMetricsShared>(),
                    MemoryMappedFileAccess.Read);
            }

            if (!TryRead(out var data) || data.Version != AdaptiveMetricsShared.CurrentVersion
                                       || DateTime.UtcNow.Ticks - data.Timestamp > StaleTicks)
            {
                return null;
            }

            Map(ref data);
            return _metrics.IsAvailable ? _metrics : null;
        }
        catch (Exception ex) when (ex is FileNotFoundException or IOException or UnauthorizedAccessException)
        {
            Close();
            return null;
        }
    }

    private bool TryRead(out AdaptiveMetricsShared data)
    {
        data = default;
        for (var attempt = 0; attempt < MaxAttempts; attempt++)
        {
            var start = _accessor!.ReadInt32(0);
            if ((start & 1) != 0)
            {
                Thread.Yield(); // Writer is in progress
                continue;
            }

            _accessor.Read(0, out data);
            if (start == data.IterationEnd)
            {
                return true;
            }
        }

        return false;
    }

    private void Map(ref AdaptiveMetricsShared d)
    {
        var m = _metrics;
        m.PowerActive = d.PowerActive;
        m.PowerState = Text(d.PowerState);
        m.PowerSource = Text(d.PowerSource);
        m.PowerDeviceClass = Text(d.PowerDeviceClass);
        m.PowerReason = Text(d.PowerReason);
        m.PowerThrottle = Text(d.PowerThrottle);
        m.PowerTarget = d.PowerTarget;
        m.PowerFloor = d.PowerFloor;
        m.PowerCeiling = d.PowerCeiling;
        m.PowerValue = d.PowerValue;
        m.PowerAverage = d.PowerAverage;
        m.PowerLimitSustained = d.PowerLimitSustained;
        m.PowerLimitAverage = d.PowerLimitAverage;
        m.PowerLimitFast = d.PowerLimitFast;
        m.PowerLimitStt = d.PowerLimitStt;
        m.SweetSpot = d.SweetSpot;
        m.SweetSpotOpen = d.SweetSpotOpen;
        m.BoostUsed = d.BoostUsed;
        m.BoostBudget = d.BoostBudget;
        m.CalibrationLevel = d.CalibrationLevel;
        m.ThermalResistance = d.ThermalResistance;
        m.ThermalTimeConstant = d.ThermalTimeConstant;
        m.SustainablePower = d.SustainablePower;
        m.BurstPower = d.BurstPower;
        m.IdlePower = d.IdlePower;

        m.TemperatureActive = d.TemperatureActive;
        m.TemperatureState = Text(d.TemperatureState);
        m.TemperatureReason = Text(d.TemperatureReason);
        m.TemperatureLimit = d.TemperatureLimit;
        m.TemperatureIntensity = d.TemperatureIntensity;

        m.TurboActive = d.TurboActive;
        m.TurboStage = Text(d.TurboStage);
        m.TurboSlowTime = d.TurboSlowTime;
        m.TurboFastTime = d.TurboFastTime;
        m.TurboVendorSlowTime = d.TurboVendorSlowTime;
        m.TurboVendorFastTime = d.TurboVendorFastTime;

        m.UndervoltActive = d.UndervoltActive;
        m.UndervoltStage = Text(d.UndervoltStage);
        m.UndervoltPhase = Text(d.UndervoltPhase);
        m.UndervoltMode = Text(d.UndervoltMode);
        m.UndervoltAppliedMin = d.UndervoltAppliedMin;
        m.UndervoltAppliedMax = d.UndervoltAppliedMax;
        m.UndervoltAppliedAvg = d.UndervoltAppliedAvg;
        m.UndervoltAppliedCount = d.UndervoltAppliedCount;
        m.UndervoltTestedSlot = d.UndervoltTestedSlot;
        m.UndervoltTestedLevel = d.UndervoltTestedLevel;
        m.UndervoltConfirmSeconds = d.UndervoltConfirmSeconds;
        m.UndervoltConfirmProgress = d.UndervoltConfirmProgress;
        m.UndervoltFailures = d.UndervoltFailures;
        m.UndervoltWheaErrors = d.UndervoltWheaErrors;
        m.UndervoltCrashes = d.UndervoltCrashes;
        m.UndervoltVerified = d.UndervoltVerified;
        m.UndervoltOcCapsRaw = d.UndervoltOcCapsRaw;
        m.UndervoltStatus = Text(d.UndervoltStatus);

        var slots = new int[UndervoltSlotCount];
        for (var i = 0; i < slots.Length; i++)
        {
            slots[i] = d.UndervoltSlots[i];
        }

        m.UndervoltSlots = slots;
    }

    private const int UndervoltSlotCount = 16;

    private static string Text(ReadOnlySpan<char> span)
    {
        var end = span.IndexOf('\0');
        return new string(end == -1 ? span : span[..end]);
    }

    private void Close()
    {
        _accessor?.Dispose();
        _mmf?.Dispose();
        _accessor = null;
        _mmf = null;
    }

    public void Dispose() => Close();
}
