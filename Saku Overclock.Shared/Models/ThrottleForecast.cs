namespace Saku_Overclock.Shared.Models;

/// <summary>
///     Forecast of CPU thermal throttling (reaching the Tctl limit)
/// </summary>
public enum ThrottleForecast
{
    /// <summary>
    ///     Not enough data yet or no valid temperature
    /// </summary>
    Unknown,

    /// <summary>
    ///     The CPU heats up towards the limit, <see cref="SensorsInformation.CpuThrottleTime" /> seconds left
    /// </summary>
    Countdown,

    /// <summary>
    ///     The CPU is at the limit already
    /// </summary>
    Throttling,

    /// <summary>
    ///     Temperature is stable or falling
    /// </summary>
    NotHeating,

    /// <summary>
    ///     The CPU heats up, but the cooling holds it below the limit
    /// </summary>
    NotExpected
}
