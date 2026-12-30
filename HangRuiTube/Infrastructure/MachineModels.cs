using Prism.Mvvm;

namespace HangRuiTube.Infrastructure;

public enum OperationMode
{
    Manual,
    Automatic,
    Homing
}

public class ModeOption : BindableBase
{
    public ModeOption(OperationMode value, string labelKey)
    {
        Value = value;
        LabelKey = labelKey;
    }

    public OperationMode Value { get; }
    public string LabelKey { get; }
    public string Label => TranslationSource.Instance[LabelKey];

    public void RefreshLabel() => RaisePropertyChanged(nameof(Label));
}

public enum GateState
{
    Closed,
    Blue,
    Open
}

public enum DriverStatus
{
    Ok,
    Warning,
    Fault
}

public enum AlarmKind
{
    Fault,
    Warning,
    System
}

public class AxisState : BindableBase
{
    private double _targetPosition;
    private double _actualPosition;
    private DriverStatus _driverStatus = DriverStatus.Ok;
    private bool _homingSensor;
    private bool _homed = true;

    public double TargetPosition
    {
        get => _targetPosition;
        set => SetProperty(ref _targetPosition, value);
    }

    public double ActualPosition
    {
        get => _actualPosition;
        set => SetProperty(ref _actualPosition, value);
    }

    public DriverStatus DriverStatus
    {
        get => _driverStatus;
        set => SetProperty(ref _driverStatus, value);
    }

    public bool HomingSensor
    {
        get => _homingSensor;
        set => SetProperty(ref _homingSensor, value);
    }

    public bool Homed
    {
        get => _homed;
        set => SetProperty(ref _homed, value);
    }
}

public class PosmoState : BindableBase
{
    private double _targetPosition;
    private double _actualPosition;
    private DriverStatus _driverStatus = DriverStatus.Ok;
    private bool _homingSensor;
    private bool _homed = true;

    public double TargetPosition
    {
        get => _targetPosition;
        set => SetProperty(ref _targetPosition, value);
    }

    public double ActualPosition
    {
        get => _actualPosition;
        set => SetProperty(ref _actualPosition, value);
    }

    public DriverStatus DriverStatus
    {
        get => _driverStatus;
        set => SetProperty(ref _driverStatus, value);
    }

    public bool HomingSensor
    {
        get => _homingSensor;
        set => SetProperty(ref _homingSensor, value);
    }

    public bool Homed
    {
        get => _homed;
        set => SetProperty(ref _homed, value);
    }
}

public class TubeStation : BindableBase
{
    private double _radius;
    private double _length;
    private int _row;
    private bool _validated;

    public double Radius
    {
        get => _radius;
        set => SetProperty(ref _radius, value);
    }

    public double Length
    {
        get => _length;
        set => SetProperty(ref _length, value);
    }

    public int Row
    {
        get => _row;
        set => SetProperty(ref _row, value);
    }

    public bool Validated
    {
        get => _validated;
        set => SetProperty(ref _validated, value);
    }
}

public class AlarmEntry : BindableBase
{
    private string _number = string.Empty;
    private string _location = string.Empty;
    private DateTime _timestamp = DateTime.Now;
    private string _textKey = string.Empty;
    private AlarmKind _kind;

    public string Number
    {
        get => _number;
        set => SetProperty(ref _number, value);
    }

    public string Location
    {
        get => _location;
        set => SetProperty(ref _location, value);
    }

    public DateTime Timestamp
    {
        get => _timestamp;
        set
        {
            if (SetProperty(ref _timestamp, value))
            {
                RaisePropertyChanged(nameof(Time));
                RaisePropertyChanged(nameof(Date));
            }
        }
    }

    public string Time
    {
        get
        {
            var culture = System.Globalization.CultureInfo.GetCultureInfo(TranslationSource.Instance.CultureName);
            return TranslationSource.Instance.LanguageCode == "zh"
                ? _timestamp.ToString("HH:mm:ss", culture)
                : _timestamp.ToString("h:mm:ss tt", culture);
        }
    }

    public string Date => _timestamp.ToString("M/d/yyyy",
        System.Globalization.CultureInfo.GetCultureInfo(TranslationSource.Instance.CultureName));

    public string TextKey
    {
        get => _textKey;
        set
        {
            if (SetProperty(ref _textKey, value))
                RaisePropertyChanged(nameof(Text));
        }
    }

    public string Text => TranslationSource.Instance[TextKey];

    public AlarmKind Kind
    {
        get => _kind;
        set => SetProperty(ref _kind, value);
    }

    public void RefreshText()
    {
        RaisePropertyChanged(nameof(Text));
        RaisePropertyChanged(nameof(Time));
        RaisePropertyChanged(nameof(Date));
    }
}

public class SystemParametersState : BindableBase
{
    private double _t1Loading = 2890, _t1NearLoading = 2500, _t1Waiting = 1800, _t1Low = 1300, _t1Bender = 0, _t1Line = 2000;
    private double _t2Loading = 2890, _t2NearLoading = 2500, _t2Waiting = 1800, _t2Low = 1300, _t2Bender = 0, _t2Line = 2000;
    private string _ipCp1_1 = "10", _ipCp1_2 = "110", _ipCp1_3 = "143", _ipCp1_4 = "28";
    private string _ipCp2_1 = "192", _ipCp2_2 = "168", _ipCp2_3 = "1", _ipCp2_4 = "20";
    private string _portLocalCp1 = "5072", _portRemoteCp1 = "2001";
    private string _portLocalCp2 = "5073", _portRemoteCp2 = "2002";
    private bool _presenceVee34 = true, _presenceVee56 = true, _presenceVee78 = true, _presenceVee910 = true, _presenceVee1112 = true;
    private bool _communicationEnabled = true;
    private DateTime _plcDateTime = DateTime.Now;

    public double T1Loading { get => _t1Loading; set => SetProperty(ref _t1Loading, value); }
    public double T1NearLoading { get => _t1NearLoading; set => SetProperty(ref _t1NearLoading, value); }
    public double T1Waiting { get => _t1Waiting; set => SetProperty(ref _t1Waiting, value); }
    public double T1Low { get => _t1Low; set => SetProperty(ref _t1Low, value); }
    public double T1Bender { get => _t1Bender; set => SetProperty(ref _t1Bender, value); }
    public double T1Line { get => _t1Line; set => SetProperty(ref _t1Line, value); }

    public double T2Loading { get => _t2Loading; set => SetProperty(ref _t2Loading, value); }
    public double T2NearLoading { get => _t2NearLoading; set => SetProperty(ref _t2NearLoading, value); }
    public double T2Waiting { get => _t2Waiting; set => SetProperty(ref _t2Waiting, value); }
    public double T2Low { get => _t2Low; set => SetProperty(ref _t2Low, value); }
    public double T2Bender { get => _t2Bender; set => SetProperty(ref _t2Bender, value); }
    public double T2Line { get => _t2Line; set => SetProperty(ref _t2Line, value); }

    public string IpCp1_1 { get => _ipCp1_1; set => SetProperty(ref _ipCp1_1, value); }
    public string IpCp1_2 { get => _ipCp1_2; set => SetProperty(ref _ipCp1_2, value); }
    public string IpCp1_3 { get => _ipCp1_3; set => SetProperty(ref _ipCp1_3, value); }
    public string IpCp1_4 { get => _ipCp1_4; set => SetProperty(ref _ipCp1_4, value); }
    public string IpCp2_1 { get => _ipCp2_1; set => SetProperty(ref _ipCp2_1, value); }
    public string IpCp2_2 { get => _ipCp2_2; set => SetProperty(ref _ipCp2_2, value); }
    public string IpCp2_3 { get => _ipCp2_3; set => SetProperty(ref _ipCp2_3, value); }
    public string IpCp2_4 { get => _ipCp2_4; set => SetProperty(ref _ipCp2_4, value); }
    public string PortLocalCp1 { get => _portLocalCp1; set => SetProperty(ref _portLocalCp1, value); }
    public string PortRemoteCp1 { get => _portRemoteCp1; set => SetProperty(ref _portRemoteCp1, value); }
    public string PortLocalCp2 { get => _portLocalCp2; set => SetProperty(ref _portLocalCp2, value); }
    public string PortRemoteCp2 { get => _portRemoteCp2; set => SetProperty(ref _portRemoteCp2, value); }

    public bool PresenceVee34 { get => _presenceVee34; set => SetProperty(ref _presenceVee34, value); }
    public bool PresenceVee56 { get => _presenceVee56; set => SetProperty(ref _presenceVee56, value); }
    public bool PresenceVee78 { get => _presenceVee78; set => SetProperty(ref _presenceVee78, value); }
    public bool PresenceVee910 { get => _presenceVee910; set => SetProperty(ref _presenceVee910, value); }
    public bool PresenceVee1112 { get => _presenceVee1112; set => SetProperty(ref _presenceVee1112, value); }
    public bool CommunicationEnabled { get => _communicationEnabled; set => SetProperty(ref _communicationEnabled, value); }
    public DateTime PlcDateTime { get => _plcDateTime; set => SetProperty(ref _plcDateTime, value); }

    public void RefreshDateTimeDisplay()
    {
        var current = _plcDateTime;
        SetProperty(ref _plcDateTime, current.AddSeconds(1), nameof(PlcDateTime));
        SetProperty(ref _plcDateTime, current, nameof(PlcDateTime));
    }
}
