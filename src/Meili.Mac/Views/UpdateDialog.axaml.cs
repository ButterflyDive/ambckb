// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
using Meili.Mac.Views.Controls;
namespace Meili.Mac.Views;
public partial class UpdateDialog : AppDialog
{
    public UpdateDialog() { InitializeComponent(); }
    public UpdateDialog(UpdateViewModel updates) : this() { DataContext = updates; }
}
