namespace Saku_Overclock.Shared.Models.PresetSettings;

public class PresetCurveOptimizerAdvancedOptions
{
    public PresetOption<int> CurveOptimizerPreferredMode = new(false, 0);
    // 16 physical slots (2 CCD * 8), the UI writes index 15
    public PresetLargeOption<double[]> CurveOptimizerCores = new(new bool[16], new double[16]);
    
}