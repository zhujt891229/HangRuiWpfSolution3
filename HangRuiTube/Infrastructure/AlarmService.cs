using Prism.Events;
using System.Collections.ObjectModel;

namespace HangRuiTube.Infrastructure;

public interface IAlarmService
{
    ObservableCollection<AlarmEntry> Faults { get; }
    ObservableCollection<AlarmEntry> Warnings { get; }
    ObservableCollection<AlarmEntry> SystemMessages { get; }
    ObservableCollection<AlarmEntry> History { get; }

    AlarmEntry Add(AlarmKind kind, string number, string location, string textKey);
    void ClearActive();
    void ClearKind(AlarmKind kind);
}

public sealed class AlarmService : IAlarmService
{
    private const int MaxHistory = 1000;
    private int _sequence = 70011;

    public ObservableCollection<AlarmEntry> Faults { get; } = new();
    public ObservableCollection<AlarmEntry> Warnings { get; } = new();
    public ObservableCollection<AlarmEntry> SystemMessages { get; } = new();
    public ObservableCollection<AlarmEntry> History { get; } = new();

    public AlarmService(IEventAggregator eventAggregator)
    {
        SeedDemoAlarms();
        eventAggregator.GetEvent<LanguageChangedEvent>().Subscribe(_ => RefreshTexts(), true);
    }

    public AlarmEntry Add(AlarmKind kind, string number, string location, string textKey)
    {
        var now = DateTime.Now;
        var entry = new AlarmEntry
        {
            Number = number,
            Location = location,
            Timestamp = now,
            TextKey = textKey,
            Kind = kind
        };

        var target = GetCollection(kind);
        var existing = target.FirstOrDefault(x => x.TextKey == textKey && x.Location == location);
        if (existing == null)
            target.Insert(0, entry);

        History.Insert(0, entry);
        while (History.Count > MaxHistory)
            History.RemoveAt(History.Count - 1);

        return entry;
    }

    public void ClearActive()
    {
        Faults.Clear();
        Warnings.Clear();
        SystemMessages.Clear();
    }

    public void ClearKind(AlarmKind kind) => GetCollection(kind).Clear();

    private ObservableCollection<AlarmEntry> GetCollection(AlarmKind kind) => kind switch
    {
        AlarmKind.Fault => Faults,
        AlarmKind.Warning => Warnings,
        _ => SystemMessages
    };

    private void RefreshTexts()
    {
        foreach (var entry in Faults.Concat(Warnings).Concat(SystemMessages).Concat(History))
            entry.RefreshText();
    }

    private void SeedDemoAlarms()
    {
        var t = DateTime.Now.AddSeconds(-15);
        void AddSeed(AlarmKind kind, string number, string location, string textKey, int secondsBack)
        {
            var stamp = t.AddSeconds(-secondsBack);
            var entry = new AlarmEntry
            {
                Number = number,
                Location = location,
                Timestamp = stamp,
                TextKey = textKey,
                Kind = kind
            };
            GetCollection(kind).Add(entry);
            History.Insert(0, entry);
            _sequence++;
        }

        AddSeed(AlarmKind.Fault, "G-15", "Bender", "Msg_FaultLifftComm", 0);
        AddSeed(AlarmKind.Fault, "G-15", "Door 2", "Msg_Door2Opened", 0);
        AddSeed(AlarmKind.Fault, "G-10", "Door 1", "Msg_EStopBoxDoor1", 2);
        AddSeed(AlarmKind.Fault, "G-10", "Door 2", "Msg_EStopBoxDoor2", 2);
        AddSeed(AlarmKind.Fault, "G-7", "Cabinet", "Msg_EStopCabinet", 2);
        AddSeed(AlarmKind.Fault, "G-7", "Bender", "Msg_EStopBender", 2);
        AddSeed(AlarmKind.Fault, "G-6", "Drive 2", "Msg_DefaultSwitch", 2);
        AddSeed(AlarmKind.Fault, "G-6", "Drive 2", "Msg_DefaultBreaker", 2);

        AddSeed(AlarmKind.Warning, "W-12", "Comm. FL", "Msg_WarningCommunication", 10);

        for (var i = 0; i < 22; i++)
            AddSeed(AlarmKind.System, "$ " + (_sequence + i), "PLC", "Msg_DateTimeCouldNotBeSet", 30 + i * 30);
    }
}
