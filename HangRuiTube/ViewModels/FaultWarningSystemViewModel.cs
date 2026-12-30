using HangRuiTube.Infrastructure;
using Prism.Commands;
using Prism.Events;

namespace HangRuiTube.ViewModels;

public class FaultWarningSystemViewModel : ViewModelBase
{
    public FaultWarningSystemViewModel(IAlarmService alarms, IEventAggregator eventAggregator)
    {
        Alarms = alarms;
        HistoryAlarmCommand = new DelegateCommand(() =>
            eventAggregator.GetEvent<NavigateToEvent>().Publish(ViewNames.AlarmHistory));
    }

    public IAlarmService Alarms { get; }
    public DelegateCommand HistoryAlarmCommand { get; }
}
