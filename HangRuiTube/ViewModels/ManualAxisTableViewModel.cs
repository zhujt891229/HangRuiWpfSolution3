using HangRuiTube.Infrastructure;
using Prism.Commands;

namespace HangRuiTube.ViewModels;

public class ManualAxisTableViewModel : ViewModelBase
{
    private readonly IPlcService _plc;

    public ManualAxisTableViewModel(IPlcService plc)
    {
        _plc = plc;
        Plc = plc;
        JogCommand = new DelegateCommand<string>(Jog);
        MovePositionCommand = new DelegateCommand<string>(MoveToPosition);
        HomeCommand = new DelegateCommand<string>(Home);
    }

    public IPlcService Plc { get; }
    public DelegateCommand<string> JogCommand { get; }
    public DelegateCommand<string> MovePositionCommand { get; }
    public DelegateCommand<string> HomeCommand { get; }

    private void Jog(string? parameter)
    {
        var parts = (parameter ?? "").Split(':');
        if (parts.Length != 2) return;
        _plc.JogAxis(int.Parse(parts[0]), parts[1] == "Up", true);
    }

    private void MoveToPosition(string? parameter)
    {
        var parts = (parameter ?? "").Split(':');
        if (parts.Length != 2) return;
        var table = parts[0];
        var key = parts[1];
        var p = _plc.SystemParams;

        double GetValue(int t) => key switch
        {
            "Loading" => t == 1 ? p.T1Loading : p.T2Loading,
            "NearLoading" => t == 1 ? p.T1NearLoading : p.T2NearLoading,
            "Waiting" => t == 1 ? p.T1Waiting : p.T2Waiting,
            _ => t == 1 ? p.T1Low : p.T2Low
        };

        if (table == "Both")
        {
            _plc.MoveAxisTo(1, GetValue(1));
            _plc.MoveAxisTo(2, GetValue(2));
        }
        else
        {
            _plc.MoveAxisTo(int.Parse(table), GetValue(int.Parse(table)));
        }
    }

    private void Home(string? parameter)
    {
        if (parameter == "Both")
        {
            _plc.HomeAxis(1);
            _plc.HomeAxis(2);
        }
        else
        {
            _plc.HomeAxis(int.Parse(parameter ?? "1"));
        }
    }
}
