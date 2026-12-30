using HangRuiTube.Infrastructure;
using Prism.Commands;
using Prism.Events;

namespace HangRuiTube.ViewModels;

public class AlarmHistoryViewModel : ViewModelBase
{
    public AlarmHistoryViewModel(IAlarmService alarms, IEventAggregator eventAggregator)
    {
        Alarms = alarms;
        BackCommand = new DelegateCommand(() =>
            eventAggregator.GetEvent<NavigateToEvent>().Publish(ViewNames.FaultWarningSystem));
    }

    public IAlarmService Alarms { get; }
    public DelegateCommand BackCommand { get; }
}
