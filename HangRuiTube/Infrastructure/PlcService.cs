using Prism.Mvvm;
using System.ComponentModel;

namespace HangRuiTube.Infrastructure;

/// <summary>String-keyed PLC signal map with indexer change notification.</summary>
public sealed class SignalMap : INotifyPropertyChanged
{
    private readonly Dictionary<string, bool> _values = new(StringComparer.Ordinal);
    public event PropertyChangedEventHandler? PropertyChanged;

    public bool this[string key]
    {
        get => _values.TryGetValue(key, out var v) && v;
        set
        {
            if (this[key] == value) return;
            _values[key] = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Item[" + key + "]"));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Item[]"));
        }
    }

    public void Set(string key, bool value) => this[key] = value;
    public void ClearPrefix(string prefix)
    {
        foreach (var key in _values.Keys.Where(k => k.StartsWith(prefix, StringComparison.Ordinal)).ToList())
            this[key] = false;
    }
}

public interface IPlcService : INotifyPropertyChanged
{
    OperationMode Mode { get; set; }
    GateState Door1State { get; set; }
    GateState Door2State { get; set; }
    bool EstopBoxDoor1 { get; set; }
    bool EstopCabinet { get; set; }
    bool EstopBender { get; set; }
    bool EstopLine { get; set; }
    bool AirPressureLow { get; set; }
    bool CommFault { get; set; }
    bool DefaultPresent { get; set; }
    bool WarningPresent { get; set; }
    bool HomingActive { get; set; }
    bool CommReadyToSend { get; set; }
    bool CommAllowToSend { get; set; }
    bool CommSendTube { get; set; }
    bool CommTubeReceive { get; set; }
    bool CleanScreenActive { get; set; }
    bool LightTestActive { get; set; }
    bool TouchCalibrationActive { get; set; }
    double SemiAutoRadius { get; set; }

    SignalMap Cylinders { get; }
    SignalMap Rollers { get; }
    AxisState Table1 { get; }
    AxisState Table2 { get; }
    PosmoState PosmoFixe1 { get; }
    PosmoState PosmoFixe2 { get; }
    PosmoState PosmoMobile1 { get; }
    PosmoState PosmoMobile2 { get; }
    TubeStation Loader { get; }
    TubeStation Bender { get; }
    TubeStation Table { get; }
    SystemParametersState SystemParams { get; }

    void ResetFaults();
    void ToggleDoor(int doorNumber);
    void ToggleEstop(string key);
    void ToggleAirPressure();
    void ToggleCommFault();
    void SetMode(OperationMode mode);
    void JogAxis(int tableNumber, bool up, bool running);
    void MoveAxisTo(int tableNumber, double position);
    void HomeAxis(int tableNumber);
    void JogPosmo(PosmoState axis, bool forward, bool running);
    void MovePosmo(PosmoState axis, double position);
    void HomePosmo(PosmoState axis);
    void MoveAllVeesToBender();
    void MoveAllVeesToLine();
    void ValidateStation(int stationNumber);
    void EraseStation(int stationNumber);
    void SetPlcDateTime(DateTime value);
}

public sealed class PlcService : BindableBase, IPlcService
{
    private readonly IAlarmService _alarms;

    private OperationMode _mode = OperationMode.Manual;
    private GateState _door1State = GateState.Closed;
    private GateState _door2State = GateState.Open;
    private bool _estopBoxDoor1;
    private bool _estopCabinet;
    private bool _estopBender;
    private bool _estopLine;
    private bool _airPressureLow;
    private bool _commFault = true;
    private bool _defaultPresent = true;
    private bool _warningPresent = true;
    private bool _homingActive;
    private bool _commReadyToSend;
    private bool _commAllowToSend;
    private bool _commSendTube;
    private bool _commTubeReceive;
    private bool _cleanScreenActive;
    private bool _lightTestActive;
    private bool _touchCalibrationActive;
    private double _semiAutoRadius = 75.00;

    public PlcService(IAlarmService alarms)
    {
        _alarms = alarms;
        Cylinders = new SignalMap();
        Rollers = new SignalMap();
        Table1 = new AxisState { TargetPosition = 2890, ActualPosition = 2890 };
        Table2 = new AxisState { TargetPosition = 2890, ActualPosition = 2890 };
        PosmoFixe1 = new PosmoState();
        PosmoFixe2 = new PosmoState();
        PosmoMobile1 = new PosmoState();
        PosmoMobile2 = new PosmoState();
        Loader = new TubeStation();
        Bender = new TubeStation();
        Table = new TubeStation();
        SystemParams = new SystemParametersState();
    }

    public OperationMode Mode { get => _mode; set => SetProperty(ref _mode, value); }
    public GateState Door1State { get => _door1State; set => SetProperty(ref _door1State, value); }
    public GateState Door2State { get => _door2State; set => SetProperty(ref _door2State, value); }
    public bool EstopBoxDoor1 { get => _estopBoxDoor1; set => SetProperty(ref _estopBoxDoor1, value); }
    public bool EstopCabinet { get => _estopCabinet; set => SetProperty(ref _estopCabinet, value); }
    public bool EstopBender { get => _estopBender; set => SetProperty(ref _estopBender, value); }
    public bool EstopLine { get => _estopLine; set => SetProperty(ref _estopLine, value); }
    public bool AirPressureLow { get => _airPressureLow; set => SetProperty(ref _airPressureLow, value); }
    public bool CommFault { get => _commFault; set => SetProperty(ref _commFault, value); }
    public bool DefaultPresent { get => _defaultPresent; set => SetProperty(ref _defaultPresent, value); }
    public bool WarningPresent { get => _warningPresent; set => SetProperty(ref _warningPresent, value); }
    public bool HomingActive { get => _homingActive; set => SetProperty(ref _homingActive, value); }
    public bool CommReadyToSend { get => _commReadyToSend; set => SetProperty(ref _commReadyToSend, value); }
    public bool CommAllowToSend { get => _commAllowToSend; set => SetProperty(ref _commAllowToSend, value); }
    public bool CommSendTube { get => _commSendTube; set => SetProperty(ref _commSendTube, value); }
    public bool CommTubeReceive { get => _commTubeReceive; set => SetProperty(ref _commTubeReceive, value); }
    public bool CleanScreenActive { get => _cleanScreenActive; set => SetProperty(ref _cleanScreenActive, value); }
    public bool LightTestActive { get => _lightTestActive; set => SetProperty(ref _lightTestActive, value); }
    public bool TouchCalibrationActive { get => _touchCalibrationActive; set => SetProperty(ref _touchCalibrationActive, value); }
    public double SemiAutoRadius { get => _semiAutoRadius; set => SetProperty(ref _semiAutoRadius, value); }

    public SignalMap Cylinders { get; }
    public SignalMap Rollers { get; }
    public AxisState Table1 { get; }
    public AxisState Table2 { get; }
    public PosmoState PosmoFixe1 { get; }
    public PosmoState PosmoFixe2 { get; }
    public PosmoState PosmoMobile1 { get; }
    public PosmoState PosmoMobile2 { get; }
    public TubeStation Loader { get; }
    public TubeStation Bender { get; }
    public TubeStation Table { get; }
    public SystemParametersState SystemParams { get; }

    public void ResetFaults()
    {
        CommFault = false;
        DefaultPresent = false;
        WarningPresent = false;
        AirPressureLow = false;
        HomingActive = false;
        EstopBoxDoor1 = false;
        EstopCabinet = false;
        EstopBender = false;
        EstopLine = false;
        Door1State = GateState.Closed;
        Door2State = GateState.Closed;
        _alarms.ClearActive();
        _alarms.Add(AlarmKind.System, "$ " + (70000 + DateTime.Now.Second), "PLC", "Msg_FaultReset");
    }

    public void ToggleDoor(int doorNumber)
    {
        if (doorNumber == 1)
        {
            Door1State = Door1State == GateState.Open ? GateState.Closed : GateState.Open;
            if (Door1State == GateState.Open)
                _alarms.Add(AlarmKind.Fault, "G-15", "Door 1", "Msg_Door1Opened");
            else
                RemoveAlarm("Msg_Door1Opened");
        }
        else
        {
            Door2State = Door2State == GateState.Open ? GateState.Closed : GateState.Open;
            if (Door2State == GateState.Open)
                _alarms.Add(AlarmKind.Fault, "G-15", "Door 2", "Msg_Door2Opened");
            else
                RemoveAlarm("Msg_Door2Opened");
        }
        DefaultPresent = _alarms.Faults.Count > 0;
    }

    public void ToggleEstop(string key)
    {
        switch (key)
        {
            case "BoxDoor1":
                EstopBoxDoor1 = !EstopBoxDoor1;
                ToggleEstopAlarm("G-10", "Door 1", "Msg_EStopBoxDoor1", EstopBoxDoor1);
                break;
            case "Cabinet":
                EstopCabinet = !EstopCabinet;
                ToggleEstopAlarm("G-7", "Cabinet", "Msg_EStopCabinet", EstopCabinet);
                break;
            case "Bender":
                EstopBender = !EstopBender;
                ToggleEstopAlarm("G-7", "Bender", "Msg_EStopBender", EstopBender);
                break;
            case "Line":
                EstopLine = !EstopLine;
                ToggleEstopAlarm("G-7", "Line", "Msg_EStopLine", EstopLine);
                break;
        }
        DefaultPresent = _alarms.Faults.Count > 0;
    }

    private void ToggleEstopAlarm(string number, string location, string textKey, bool active)
    {
        if (active)
            _alarms.Add(AlarmKind.Fault, number, location, textKey);
        else
            RemoveAlarm(textKey);
    }

    private void RemoveAlarm(string textKey)
    {
        var found = _alarms.Faults.FirstOrDefault(a => a.TextKey == textKey);
        if (found != null)
            _alarms.Faults.Remove(found);
    }

    public void ToggleAirPressure()
    {
        AirPressureLow = !AirPressureLow;
        if (AirPressureLow)
            _alarms.Add(AlarmKind.Fault, "G-20", "Pneumatic", "Msg_AirPressureLow");
        else
            RemoveAlarm("Msg_AirPressureLow");
        DefaultPresent = _alarms.Faults.Count > 0;
    }

    public void ToggleCommFault()
    {
        CommFault = !CommFault;
        if (CommFault)
            _alarms.Add(AlarmKind.Fault, "G-15", "Bender", "Msg_FaultLifftComm");
        else
            RemoveAlarm("Msg_FaultLifftComm");
        DefaultPresent = _alarms.Faults.Count > 0;
    }

    public void SetMode(OperationMode mode)
    {
        Mode = mode;
        HomingActive = mode == OperationMode.Homing;
    }

    public void JogAxis(int tableNumber, bool up, bool running)
    {
        if (!running) return;
        var axis = tableNumber == 1 ? Table1 : Table2;
        var delta = up ? 20 : -20;
        axis.ActualPosition = Math.Max(0, axis.ActualPosition + delta);
        axis.TargetPosition = axis.ActualPosition;
    }

    public void MoveAxisTo(int tableNumber, double position)
    {
        var axis = tableNumber == 1 ? Table1 : Table2;
        axis.TargetPosition = position;
        axis.ActualPosition = position;
        axis.Homed = true;
    }

    public void HomeAxis(int tableNumber)
    {
        var axis = tableNumber == 1 ? Table1 : Table2;
        axis.HomingSensor = true;
        axis.Homed = true;
        axis.ActualPosition = 0;
        axis.TargetPosition = 0;
    }

    public void JogPosmo(PosmoState axis, bool forward, bool running)
    {
        if (!running) return;
        var next = axis.ActualPosition + (forward ? 10 : -10);
        axis.ActualPosition = next;
        axis.TargetPosition = next;
    }

    public void MovePosmo(PosmoState axis, double position)
    {
        axis.TargetPosition = position;
        axis.ActualPosition = position;
        axis.Homed = true;
    }

    public void HomePosmo(PosmoState axis)
    {
        axis.HomingSensor = true;
        axis.Homed = true;
        axis.ActualPosition = 0;
        axis.TargetPosition = 0;
    }

    public void MoveAllVeesToBender()
    {
        var offset = SemiAutoRadius * 0.5;
        MovePosmo(PosmoFixe1, offset);
        MovePosmo(PosmoFixe2, offset);
        MovePosmo(PosmoMobile1, offset);
        MovePosmo(PosmoMobile2, offset);
    }

    public void MoveAllVeesToLine()
    {
        MovePosmo(PosmoFixe1, 0);
        MovePosmo(PosmoFixe2, 0);
        MovePosmo(PosmoMobile1, 0);
        MovePosmo(PosmoMobile2, 0);
    }

    public void ValidateStation(int stationNumber)
    {
        var station = stationNumber switch { 1 => Loader, 2 => Bender, _ => Table };
        station.Validated = station.Radius > 0 && station.Length > 0;
    }

    public void EraseStation(int stationNumber)
    {
        var station = stationNumber switch { 1 => Loader, 2 => Bender, _ => Table };
        station.Radius = 0;
        station.Length = 0;
        station.Row = 0;
        station.Validated = false;
    }

    public void SetPlcDateTime(DateTime value) => SystemParams.PlcDateTime = value;
}
