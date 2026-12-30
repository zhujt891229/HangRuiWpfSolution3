using HangRuiTube.Infrastructure;
using Prism.Commands;
using Prism.Events;

namespace HangRuiTube.ViewModels;

public class ProductsParametersViewModel : ViewModelBase
{
    private readonly IPlcService _plc;

    public ProductsParametersViewModel(IPlcService plc, IEventAggregator eventAggregator)
    {
        _plc = plc;
        Plc = plc;
        ValidDataCommand = new DelegateCommand<string>(s => plc.ValidateStation(int.Parse(s ?? "1")));
        EraseDataCommand = new DelegateCommand<string>(s => plc.EraseStation(int.Parse(s ?? "1")));

        eventAggregator.GetEvent<LanguageChangedEvent>().Subscribe(_ => RefreshStatus(), true);
        foreach (var station in new[] { plc.Loader, plc.Bender, plc.Table })
            station.PropertyChanged += (_, _) => RefreshStatus();
        RefreshStatus();
    }

    public IPlcService Plc { get; }
    public DelegateCommand<string> ValidDataCommand { get; }
    public DelegateCommand<string> EraseDataCommand { get; }

    public string LoaderStatusText => StatusText(_plc.Loader.Validated);
    public string BenderStatusText => StatusText(_plc.Bender.Validated);
    public string TableStatusText => StatusText(_plc.Table.Validated);

    private string StatusText(bool validated) => T[validated ? "Prod_Validated" : "Prod_Missing"];

    private void RefreshStatus()
    {
        RaisePropertyChanged(nameof(LoaderStatusText));
        RaisePropertyChanged(nameof(BenderStatusText));
        RaisePropertyChanged(nameof(TableStatusText));
    }
}
