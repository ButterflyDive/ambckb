// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
using System.Windows.Controls;
using Meili.App.Services;

namespace Meili.App.Views.Pages;

public partial class SettingsPage : Page
{
    public SettingsPage()
    {
        InitializeComponent();
        DataContext = AppServices.Get<SettingsViewModel>();
    }
}
