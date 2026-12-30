using HangRuiTube.Infrastructure;
using Prism.Commands;

namespace HangRuiTube.ViewModels;

public class ManualAxisPosmoViewModel : ViewModelBase
{
    private readonly IPlcService _plc;

    public ManualAxisPosmoViewModel(IPlcService plc)
    {
        _plc = plc;
        Plc = plc;
        JogCommand = new DelegateCommand<string>(Jog);
        HomeCommand = new DelegateCommand<string>(Home);
        MoveToBenderCommand = new DelegateCommand(plc.MoveAllVeesToBender);
        MoveToLineCommand = new DelegateCommand(plc.MoveAllVeesToLine);
    }

    public IPlcService Plc { get; }
    public DelegateCommand<string> JogCommand { get; }
    public DelegateCommand<string> HomeCommand { get; }
    public DelegateCommand MoveToBenderCommand { get; }
    public DelegateCommand MoveToLineCommand { get; }

    private PosmoState GetAxis(string key) => key switch
    {
        "Fixe1" => Plc.PosmoFixe1,
        "Fixe2" => Plc.PosmoFixe2,
        "Mobile1" => Plc.PosmoMobile1,
        _ => Plc.PosmoMobile2
    };

    private void Jog(string? parameter)
    {
        var parts = (parameter ?? "").Split(':');
        if (parts.Length != 2) return;
        _plc.JogPosmo(GetAxis(parts[0]), parts[1] == "Forward", true);
    }

    private void Home(string? parameter) => _plc.HomePosmo(GetAxis(parameter ?? "Fixe1"));
}
