// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
using System.Windows.Controls;
using Meili.App.Services;

namespace Meili.App.Views.Pages;

public partial class DataSourcesPage : Page
{
    public DataSourcesPage()
    {
        InitializeComponent();
        var vm = AppServices.Get<DataSourcesViewModel>();
        DataContext = vm;
        Loaded += async (_, _) => await vm.ActivateAsync();
        Unloaded += (_, _) => vm.Deactivate();
    }
}