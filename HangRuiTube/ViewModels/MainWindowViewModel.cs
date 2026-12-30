using HangRuiTube.Infrastructure;
using HangRuiTube.Views;
using Prism.Commands;
using Prism.Events;
using Prism.Navigation.Regions;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace HangRuiTube.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    private readonly IRegionManager _regionManager;
    private readonly IPlcService _plc;
    private readonly IEventAggregator _eventAggregator;
    private readonly DispatcherTimer _clockTimer;
    private string _clockText = string.Empty;
    private string _bannerText = string.Empty;
    private Brush _bannerBrush = Brushes.Green;
    private string _infoText = string.Empty;
    private Brush _infoBrush = Brushes.Blue;
    private bool _isCleanScreenActive;
    private bool _isCalibrationActive;
    private ModeOption? _selectedMode;
    private bool _syncingMode;

    public MainWindowViewModel(IRegionManager regionManager, IPlcService plc, IEventAggregator eventAggregator)
    {
        _regionManager = regionManager;
        _plc = plc;
        _eventAggregator = eventAggregator;

        _clockTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _clockTimer.Tick += (_, _) => UpdateClock();
        _clockTimer.Start();
        UpdateClock();

        ModeOptions = new ObservableCollection<ModeOption>
        {
            new(OperationMode.Manual, "Mode_Manual"),
            new(OperationMode.Automatic, "Mode_Automatic"),
            new(OperationMode.Homing, "Mode_Homing")
        };
        _selectedMode = ModeOptions.First(m => m.Value == _plc.Mode);

        ToggleLanguageCommand = new DelegateCommand(() => TranslationSource.Instance.ToggleLanguage());
        ResetFaultCommand = new DelegateCommand(() => _plc.ResetFaults());
        ShowMessagesCommand = new DelegateCommand(() => Navigate(ViewNames.FaultWarningSystem));
        NavigateCommand = new DelegateCommand<string>(Navigate);
        ResumeTouchCommand = new DelegateCommand(() =>
        {
            _plc.CleanScreenActive = false;
            _isCleanScreenActive = false;
            RaisePropertyChanged(nameof(IsCleanScreenActive));
        });
        CloseCalibrationCommand = new DelegateCommand(() =>
        {
            _plc.TouchCalibrationActive = false;
            _isCalibrationActive = false;
            RaisePropertyChanged(nameof(IsCalibrationActive));
        });

        _eventAggregator.GetEvent<LanguageChangedEvent>().Subscribe(_ => RefreshStatus());
        _eventAggregator.GetEvent<NavigateToEvent>().Subscribe(Navigate);
        _eventAggregator.GetEvent<ScreenCleanRequestedEvent>().Subscribe(active =>
        {
            _isCleanScreenActive = active;
            RaisePropertyChanged(nameof(IsCleanScreenActive));
        });
        _eventAggregator.GetEvent<CalibrationRequestedEvent>().Subscribe(() =>
        {
            _isCalibrationActive = true;
            RaisePropertyChanged(nameof(IsCalibrationActive));
        });

        _plc.PropertyChanged += (_, _) => RefreshStatus();
        RefreshStatus();
    }

    public string ClockText { get => _clockText; private set => SetProperty(ref _clockText, value); }
    public string BannerText { get => _bannerText; private set => SetProperty(ref _bannerText, value); }
    public Brush BannerBrush { get => _bannerBrush; private set => SetProperty(ref _bannerBrush, value); }
    public string InfoText { get => _infoText; private set => SetProperty(ref _infoText, value); }
    public Brush InfoBrush { get => _infoBrush; private set => SetProperty(ref _infoBrush, value); }
    public bool IsCleanScreenActive { get => _isCleanScreenActive; private set => SetProperty(ref _isCleanScreenActive, value); }
    public bool IsCalibrationActive { get => _isCalibrationActive; private set => SetProperty(ref _isCalibrationActive, value); }

    public ObservableCollection<ModeOption> ModeOptions { get; }

    public ModeOption? SelectedMode
    {
        get => _selectedMode;
        set
        {
            if (!SetProperty(ref _selectedMode, value) || value is null || _syncingMode) return;
            _syncingMode = true;
            try
            {
                _plc.SetMode(value.Value);
            }
            finally
            {
                _syncingMode = false;
            }
        }
    }

    public DelegateCommand ToggleLanguageCommand { get; }
    public DelegateCommand ResetFaultCommand { get; }
    public DelegateCommand ShowMessagesCommand { get; }
    public DelegateCommand<string> NavigateCommand { get; }
    public DelegateCommand ResumeTouchCommand { get; }
    public DelegateCommand CloseCalibrationCommand { get; }

    private void UpdateClock()
    {
        var culture = CultureInfo.GetCultureInfo(TranslationSource.Instance.CultureName);
        ClockText = TranslationSource.Instance.LanguageCode == "zh"
            ? DateTime.Now.ToString("M/d/yyyy HH:mm:ss", culture)
            : DateTime.Now.ToString("M/d/yyyy hh:mm:ss tt", culture);
    }

    private void Navigate(string viewName)
    {
        if (string.IsNullOrEmpty(viewName)) return;

        if (viewName == ViewNames.SystemParameters && !SystemParametersViewModel.IsUnlocked)
        {
            var dialog = new PasswordDialog { Owner = Application.Current.MainWindow };
            if (dialog.ShowDialog() != true) return;
            SystemParametersViewModel.IsUnlocked = true;
        }

        _regionManager.RequestNavigate(RegionNames.ContentRegion, viewName);
    }

    private void RefreshStatus()
    {
        UpdateClock();
        foreach (var option in ModeOptions)
            option.RefreshLabel();
        var modeOption = ModeOptions.FirstOrDefault(m => m.Value == _plc.Mode);
        if (modeOption is not null && !ReferenceEquals(_selectedMode, modeOption))
        {
            _syncingMode = true;
            try { SelectedMode = modeOption; }
            finally { _syncingMode = false; }
        }

        var eStop = _plc.EstopBoxDoor1 || _plc.EstopCabinet || _plc.EstopBender || _plc.EstopLine;
        var doorOpen = _plc.Door1State == GateState.Open || _plc.Door2State == GateState.Open;
        var bannerKey = eStop ? "Banner_EStop"
            : doorOpen ? "Banner_DoorOpen"
            : _plc.AirPressureLow ? "Banner_AirDefault"
            : _plc.DefaultPresent || _plc.CommFault ? "Banner_DefaultPresent"
            : null;

        if (bannerKey != null)
        {
            BannerText = T[bannerKey];
            BannerBrush = Brushes.Red;
        }
        else
        {
            BannerText = T[_plc.Mode == OperationMode.Automatic ? "Blue_Automatic"
                : _plc.Mode == OperationMode.Homing ? "Blue_Homing" : "Blue_Manual"];
            BannerBrush = Brushes.Green;
        }

        var modeKey = _plc.Mode == OperationMode.Automatic ? "Blue_Automatic"
            : _plc.Mode == OperationMode.Homing ? "Blue_Homing" : "Blue_Manual";

        var infoKey = eStop ? "Msg_EmergencyStopActive"
            : doorOpen ? (_plc.Door2State == GateState.Open ? "Msg_Door2Opened" : "Msg_Door1Opened")
            : _plc.AirPressureLow ? "Msg_AirPressureLow"
            : _plc.CommFault ? "Blue_LatestFault"
            : _plc.DefaultPresent ? "Msg_DefaultSwitch"
            : modeKey;

        InfoText = T[infoKey];
        InfoBrush = bannerKey != null ? Brushes.Blue : Brushes.Green;
    }
}
