using HangRuiTube.Infrastructure;

namespace HangRuiTube.ViewModels;

public abstract class ViewModelBase : Prism.Mvvm.BindableBase
{
    protected TranslationSource T => TranslationSource.Instance;
    protected static string L(string key) => TranslationSource.Instance[key];
}
