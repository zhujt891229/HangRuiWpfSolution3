using HangRuiTube.Infrastructure;
using Prism.Commands;
using Prism.Events;

namespace HangRuiTube.ViewModels;

public class SystemParametersViewModel : ViewModelBase
{
    private readonly IAlarmService _alarms;

    public SystemParametersViewModel(IPlcService plc, IAlarmService alarms, IEventAggregator eventAggregator)
    {
        Plc = plc;
        _alarms = alarms;

        eventAggregator.GetEvent<LanguageChangedEvent>().Subscribe(_ =>
            Plc.SystemParams.RefreshDateTimeDisplay());

        ReadCfgCommand = new DelegateCommand(() =>
            _alarms.Add(AlarmKind.System, "$ 70003", "Comm. FL", "Msg_SystemCommunication"));
        WriteCfgCommand = new DelegateCommand(() =>
            _alarms.Add(AlarmKind.System, "$ 70004", "Comm. FL", "Msg_SystemCommunication"));
        ResetCommCommand = new DelegateCommand(() =>
            _alarms.Add(AlarmKind.System, "$ 70005", "Comm. FL", "Msg_WarningCommunication"));
        EnableCommCommand = new DelegateCommand(() =>
            Plc.SystemParams.CommunicationEnabled = !Plc.SystemParams.CommunicationEnabled);
        SetTimeToPlcCommand = new DelegateCommand(() =>
            Plc.SetPlcDateTime(DateTime.Now));
    }

    public static bool IsUnlocked { get; set; }

    public IPlcService Plc { get; }
    public DelegateCommand ReadCfgCommand { get; }
    public DelegateCommand WriteCfgCommand { get; }
    public DelegateCommand ResetCommCommand { get; }
    public DelegateCommand EnableCommCommand { get; }
    public DelegateCommand SetTimeToPlcCommand { get; }
}
