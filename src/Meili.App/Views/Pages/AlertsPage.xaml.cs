// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
using System.Windows.Controls;
using Meili.App.Services;

namespace Meili.App.Views.Pages;

public partial class AlertsPage : Page
{
    public AlertsPage()
    {
        InitializeComponent();
        DataContext = AppServices.Get<AlertsViewModel>();
    }
}