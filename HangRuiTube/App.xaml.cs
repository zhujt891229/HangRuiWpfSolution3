using HangRuiTube.Infrastructure;
using HangRuiTube.ViewModels;
using HangRuiTube.Views;
using Prism.DryIoc;
using Prism.Ioc;
using System.Windows;

namespace HangRuiTube;

public partial class App : PrismApplication
{
    public static IContainerProvider Services { get; private set; } = null!;

    protected override Window CreateShell()
    {
        Services = Container;
        var shell = Container.Resolve<MainWindow>();
        shell.DataContext = Container.Resolve<MainWindowViewModel>();
        return shell;
    }

    protected override void InitializeModules()
    {
        base.InitializeModules();
        TranslationSource.Instance.Initialize();
    }

    protected override void OnInitialized()
    {
        base.OnInitialized();
        Container.Resolve<Prism.Navigation.Regions.IRegionManager>()
            .RequestNavigate(RegionNames.ContentRegion, ViewNames.Main);
    }

    protected override void RegisterTypes(IContainerRegistry containerRegistry)
    {
        containerRegistry.RegisterSingleton<IPlcService, PlcService>();
        containerRegistry.RegisterSingleton<IAlarmService, AlarmService>();

        containerRegistry.RegisterForNavigation<MainView, MainViewModel>(ViewNames.Main);
        containerRegistry.RegisterForNavigation<ProductsParametersView, ProductsParametersViewModel>(ViewNames.ProductsParameters);
        containerRegistry.RegisterForNavigation<ManualPneumaticRollView, ManualPneumaticRollViewModel>(ViewNames.ManualPneumaticRoll);
        containerRegistry.RegisterForNavigation<ManualAxisTableView, ManualAxisTableViewModel>(ViewNames.ManualAxisTable);
        containerRegistry.RegisterForNavigation<ManualAxisPosmoView, ManualAxisPosmoViewModel>(ViewNames.ManualAxisPosmo);
        containerRegistry.RegisterForNavigation<FaultWarningSystemView, FaultWarningSystemViewModel>(ViewNames.FaultWarningSystem);
        containerRegistry.RegisterForNavigation<AlarmHistoryView, AlarmHistoryViewModel>(ViewNames.AlarmHistory);
        containerRegistry.RegisterForNavigation<SystemView, SystemViewModel>(ViewNames.System);
        containerRegistry.RegisterForNavigation<SystemParametersView, SystemParametersViewModel>(ViewNames.SystemParameters);
    }
}
