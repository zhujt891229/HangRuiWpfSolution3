using HangRuiTube.Infrastructure;
using Prism.Commands;

namespace HangRuiTube.ViewModels;

public class ManualPneumaticRollViewModel : ViewModelBase
{
    private readonly string[] _table1Guides = { "G1", "G2", "G3" };
    private readonly string[] _table2Guides = { "G4", "G5", "G6" };

    public ManualPneumaticRollViewModel(IPlcService plc)
    {
        Plc = plc;
        ToggleCylinderCommand = new DelegateCommand<string>(ToggleCylinder);
        ToggleRollerCommand = new DelegateCommand<string>(ToggleRoller);
    }

    public IPlcService Plc { get; }
    public DelegateCommand<string> ToggleCylinderCommand { get; }
    public DelegateCommand<string> ToggleRollerCommand { get; }

    private void ToggleCylinder(string? key)
    {
        switch (key)
        {
            case "AllG1":
                SetAll(_table1Guides, !Plc.Cylinders[_table1Guides[0]]);
                break;
            case "AllG2":
                SetAll(_table2Guides, !Plc.Cylinders[_table2Guides[0]]);
                break;
            case "AllG":
                SetAll(_table1Guides.Concat(_table2Guides), !Plc.Cylinders[_table1Guides[0]]);
                break;
            case "AllC1":
                Plc.Cylinders["C1"] = !Plc.Cylinders["C1"];
                break;
            case "AllC2":
                Plc.Cylinders["C2"] = !Plc.Cylinders["C2"];
                break;
            case "AllC":
                var next = !Plc.Cylinders["C1"];
                Plc.Cylinders["C1"] = next;
                Plc.Cylinders["C2"] = next;
                break;
            case "OpenClamp":
                Plc.Cylinders["ClampOpen"] = !Plc.Cylinders["ClampOpen"];
                Plc.Cylinders["ClampClose"] = false;
                break;
            case "CloseClamp":
                Plc.Cylinders["ClampClose"] = !Plc.Cylinders["ClampClose"];
                Plc.Cylinders["ClampOpen"] = false;
                break;
            default:
                if (!string.IsNullOrEmpty(key))
                    Plc.Cylinders[key] = !Plc.Cylinders[key];
                break;
        }
    }

    private void SetAll(IEnumerable<string> keys, bool value)
    {
        foreach (var key in keys)
            Plc.Cylinders[key] = value;
    }

    private void ToggleRoller(string? key)
    {
        switch (key)
        {
            case "Bender": Plc.Rollers["Bender"] = !Plc.Rollers["Bender"]; break;
            case "T1": Plc.Rollers["T1"] = !Plc.Rollers["T1"]; break;
            case "T2": Plc.Rollers["T2"] = !Plc.Rollers["T2"]; break;
            case "Both":
                var next = !Plc.Rollers["T1"];
                Plc.Rollers["T1"] = next;
                Plc.Rollers["T2"] = next;
                break;
        }
    }
}
