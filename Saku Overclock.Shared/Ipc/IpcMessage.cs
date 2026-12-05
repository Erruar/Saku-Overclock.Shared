using Saku_Overclock.Shared.Models;

namespace Saku_Overclock.Shared.Ipc;

public enum IpcMessageKind
{
    Command,   // клиент -> Core, ждём ответ
    Response,  // Core -> клиент, ответ на Command по Id
    Event      // Core -> любой клиент, без ожидания ответа
}

public class IpcMessage
{
    public IpcMessageKind Kind { get; set; }
    public string Id { get; set; } = string.Empty;     // correlation id, только для Command/Response
    public string Name { get; set; } = string.Empty;   // имя команды или события
    public string Payload { get; set; } = string.Empty; // сериализованные данные внутри
    public bool IsSuccess { get; set; } = true;
    public string? Error { get; set; }
}

public class PresetUpdateMessage
{
    public int Index { get; set; }
    public Preset Preset { get; set; } = null!;
}

public class ImportPresetsRequest
{
    public string Folder { get; set; } = string.Empty;
    public string File { get; set; } = string.Empty;
    public bool Append { get; set; }
}

public class AddPremadePresetRequest
{
    /// <summary>
    ///     Required premade preset type
    /// </summary>
    public PresetType Type { get; set; }

    /// <summary>
    ///     Preset optimization level
    /// </summary>
    public OptimizationLevel Level { get; set; }

    /// <summary>
    ///     Enable all adaptive features instead of set options (smart mode template)
    /// </summary>
    public bool AdaptiveSmart { get; set; }

    public string PresetName { get; set; } = string.Empty;
    public string PresetDesc { get; set; } = string.Empty;
    public string PresetIcon { get; set; } = string.Empty;
}

public class ExportPresetRequest
{
    public int Index { get; set; }
    public string Folder { get; set; } = string.Empty;
    public string File { get; set; } = string.Empty;
}

public class ExportPresetsRequest
{
    public int[] Indices { get; set; } = [];
    public string Folder { get; set; } = string.Empty;
    public string File { get; set; } = string.Empty;
}

public class ExportAllPresetsRequest
{
    public string Folder { get; set; } = string.Empty;
    public string File { get; set; } = string.Empty;
}

public class HardwareInfoSnapshot
{
    public bool IsAvailable { get; set; }
    public uint PhysicalCores { get; set; }
    public uint[] CoreDisableMap { get; set; } = [];
    public uint Cores { get; set; }
    public string CpuName { get; set; } = string.Empty;
    public bool Smt { get; set; }
    public CommonMotherBoardInfo MotherBoardInfo { get; set; }
    public bool Avx512AvailableByCodename { get; set; }
    public string CpuCodeName { get; set; } = string.Empty;
    public string SmuVersion { get; set; } = string.Empty;
    public uint PowerTableVersion { get; set; }
    public uint PowerTableSize { get; set; }
    public CodenameGeneration CodenameGeneration { get; set; }
    public MemoryConfig MemoryConfig { get; set; } 
    public bool PstateSupported { get; set; }
}

public class ApplyPresetRequest
{
    public Preset Preset { get; set; } = null!;
    public bool SaveInfo { get; set; }
}

public class SwitchPresetRequest
{
    /// <summary>
    ///     Preset category to cycle: user presets (falls back to templates) or template presets
    /// </summary>
    public PresetCycleScope Scope { get; set; }
}