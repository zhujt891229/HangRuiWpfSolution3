using HangRuiTube.Infrastructure;
using Prism.Commands;
using Prism.Events;
using System.Windows;

namespace HangRuiTube.ViewModels;

public class SystemViewModel : ViewModelBase
{
    private readonly IPlcService _plc;
    private readonly IAlarmService _alarms;
    private readonly IEventAggregator _eventAggregator;

    public SystemViewModel(IPlcService plc, IAlarmService alarms, IEventAggregator eventAggregator)
    {
        _plc = plc;
        _alarms = alarms;
        _eventAggregator = eventAggregator;

        CleanScreenCommand = new DelegateCommand(() =>
        {
            _plc.CleanScreenActive = !_plc.CleanScreenActive;
            _eventAggregator.GetEvent<ScreenCleanRequestedEvent>().Publish(_plc.CleanScreenActive);
        });
        CalibrateTouchScreenCommand = new DelegateCommand(() =>
        {
            _plc.TouchCalibrationActive = true;
            _alarms.Add(AlarmKind.System, "$ 70001", "HMI", "Msg_Calibration");
            _eventAggregator.GetEvent<CalibrationRequestedEvent>().Publish();
        });
        LightTestCommand = new DelegateCommand(() =>
        {
            _plc.LightTestActive = !_plc.LightTestActive;
            _alarms.Add(AlarmKind.System, "$ 70002", "HMI",
                _plc.LightTestActive ? "Msg_LightTestOn" : "Msg_LightTestOff");
        });
        ExitRunTimeCommand = new DelegateCommand(() =>
        {
            var result = MessageBox.Show(T["Msg_ExitRuntime"], T["Sys_ExitRunTime"],
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
                Application.Current.Shutdown();
        });
    }

    public DelegateCommand CleanScreenCommand { get; }
    public DelegateCommand CalibrateTouchScreenCommand { get; }
    public DelegateCommand LightTestCommand { get; }
    public DelegateCommand ExitRunTimeCommand { get; }
}
