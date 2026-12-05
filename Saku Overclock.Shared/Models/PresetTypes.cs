namespace Saku_Overclock.Shared.Models;

public enum OptimizationLevel
{
    Basic, // Только безопасные настройки
    Standard, // Стандартные настройки
    Deep // Стандартные + Андервольтинг + Агрессивные настройки
}

public enum PresetType
{
    Min,
    Eco,
    Balance,
    Speed,
    Max
}
