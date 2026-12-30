using Prism.Events;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Markup;

namespace HangRuiTube.Infrastructure;

/// <summary>
/// Bilingual string source. English is the default language; switching to Chinese
/// updates all XAML bindings that use {Binding [Key], Source={x:Static infra:TranslationSource.Instance}}.
/// </summary>
public sealed class TranslationSource : INotifyPropertyChanged
{
    private static readonly string SettingsPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "HangRuiTube", "language.txt");

    private readonly ResourceDictionary _english;
    private readonly ResourceDictionary _chinese;
    private ResourceDictionary _current;
    private string _languageCode = "en";

    public static TranslationSource Instance { get; } = new();

    public event PropertyChangedEventHandler? PropertyChanged;

    private TranslationSource()
    {
        if (DesignerProperties.GetIsInDesignMode(new DependencyObject()))
        {
            // The XAML designer has no running application pack URI resolver.
            // Read the merged dictionary from App.xaml for design-time preview instead.
            _english = new ResourceDictionary();
            _chinese = new ResourceDictionary();
            _current = _english;
            return;
        }

        _english = LoadDictionary("Strings.en.xaml");
        _chinese = LoadDictionary("Strings.zh.xaml");
        _current = _english;
    }

    private static ResourceDictionary LoadDictionary(string fileName) => new()
    {
        Source = new Uri($"pack://application:,,,/HangRuiTube;component/Resources/{fileName}")
    };

    public ResourceDictionary English => _english;
    public ResourceDictionary Chinese => _chinese;

    public string LanguageCode => _languageCode;
    public string LanguageDisplayName => _languageCode == "zh" ? "中文" : "English";
    public string CultureName => _languageCode == "zh" ? "zh-CN" : "en-US";

    public string this[string key]
    {
        get
        {
            if (_current.Contains(key) && _current[key] is string value)
                return value;
            if (_english.Contains(key) && _english[key] is string fallback)
                return fallback;
            if (!DesignerProperties.GetIsInDesignMode(new DependencyObject()) &&
                Application.Current?.Resources.Contains(key) == true &&
                Application.Current.Resources[key] is string appValue)
                return appValue;
            return key;
        }
    }

    public string L(string key) => this[key];

    public void Initialize()
    {
        try
        {
            if (File.Exists(SettingsPath))
            {
                var saved = File.ReadAllText(SettingsPath).Trim();
                if (saved == "zh" || saved == "en")
                    SetLanguage(saved, false);
            }
        }
        catch
        {
            // Ignore unreadable language preference.
        }

        ApplyCulture();
    }

    public void SetLanguage(string code, bool publishEvent = true)
    {
        var normalized = code == "zh" ? "zh" : "en";
        _languageCode = normalized;
        _current = normalized == "zh" ? _chinese : _english;

        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath)!);
            File.WriteAllText(SettingsPath, normalized);
        }
        catch
        {
            // Ignore unwritable settings directory.
        }

        OnPropertyChanged(string.Empty);
        OnPropertyChanged("Item[]");
        OnPropertyChanged(nameof(LanguageDisplayName));
        OnPropertyChanged(nameof(LanguageCode));
        OnPropertyChanged(nameof(CultureName));

        ApplyCulture();

        if (publishEvent && Application.Current is App)
        {
            var ea = App.Services.Resolve<IEventAggregator>();
            ea.GetEvent<LanguageChangedEvent>().Publish(normalized);
        }
    }

    /// <summary>
    /// Applies the active language's culture to the thread and WPF so DatePicker's short date
    /// format (no Chinese weekday) and date/time StringFormat (AM/PM) follow the selected language.
    /// </summary>
    public void ApplyCulture()
    {
        var culture = CultureInfo.GetCultureInfo(CultureName);
        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;
        Thread.CurrentThread.CurrentCulture = culture;
        Thread.CurrentThread.CurrentUICulture = culture;

        if (Application.Current?.MainWindow is not null)
            Application.Current.MainWindow.Language = XmlLanguage.GetLanguage(CultureName);
    }

    public void ToggleLanguage() => SetLanguage(_languageCode == "en" ? "zh" : "en");

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
