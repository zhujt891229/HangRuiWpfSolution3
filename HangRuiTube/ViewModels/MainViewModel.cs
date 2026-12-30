using HangRuiTube.Infrastructure;
using Prism.Commands;
using Prism.Events;

namespace HangRuiTube.ViewModels;

public class MainViewModel : ViewModelBase
{
    private readonly IPlcService _plc;

    public MainViewModel(IPlcService plc, IEventAggregator eventAggregator)
    {
        _plc = plc;
        Plc = plc;

        ToggleDoorCommand = new DelegateCommand<string>(d => plc.ToggleDoor(int.Parse(d ?? "1")));
        ToggleEstopCommand = new DelegateCommand<string>(plc.ToggleEstop);
        ToggleCommFlagCommand = new DelegateCommand<string>(key =>
        {
            switch (key)
            {
                case "Ready": plc.CommReadyToSend = !plc.CommReadyToSend; break;
                case "Allow": plc.CommAllowToSend = !plc.CommAllowToSend; break;
                case "Send": plc.CommSendTube = !plc.CommSendTube; break;
                case "Receive": plc.CommTubeReceive = !plc.CommTubeReceive; break;
            }
        });
        ToggleAirCommand = new DelegateCommand(plc.ToggleAirPressure);
        ToggleCommFaultCommand = new DelegateCommand(plc.ToggleCommFault);

        plc.PropertyChanged += (_, _) => RefreshStatusTexts();
        eventAggregator.GetEvent<LanguageChangedEvent>().Subscribe(_ => RefreshStatusTexts(), true);
        RefreshStatusTexts();
    }

    public IPlcService Plc { get; }

    public string Gate1StatusText => T[_plc.Door1State == GateState.Open ? "Main_GateOpen" : "Main_GateClosed"];
    public string Gate2StatusText => T[_plc.Door2State == GateState.Open ? "Main_GateOpen" : "Main_GateClosed"];
    public string EStopBoxText => T[_plc.EstopBoxDoor1 ? "Main_EStopActivated" : "Main_EStopArmed"];
    public string EStopCabinetText => T[_plc.EstopCabinet ? "Main_EStopActivated" : "Main_EStopArmed"];
    public string EStopBenderText => T[_plc.EstopBender ? "Main_EStopActivated" : "Main_EStopArmed"];
    public string EStopLineText => T[_plc.EstopLine ? "Main_EStopActivated" : "Main_EStopArmed"];

    public DelegateCommand<string> ToggleDoorCommand { get; }
    public DelegateCommand<string> ToggleEstopCommand { get; }
    public DelegateCommand<string> ToggleCommFlagCommand { get; }
    public DelegateCommand ToggleAirCommand { get; }
    public DelegateCommand ToggleCommFaultCommand { get; }

    private void RefreshStatusTexts()
    {
        RaisePropertyChanged(nameof(Gate1StatusText));
        RaisePropertyChanged(nameof(Gate2StatusText));
        RaisePropertyChanged(nameof(EStopBoxText));
        RaisePropertyChanged(nameof(EStopCabinetText));
        RaisePropertyChanged(nameof(EStopBenderText));
        RaisePropertyChanged(nameof(EStopLineText));
    }
}
