using System.Windows.Controls;
using Microsoft.Extensions.DependencyInjection;
using RepairDesk.UI.ViewModels;

namespace RepairDesk.UI.Views;

public partial class DashboardView : UserControl
{
    public DashboardView()
    {
        InitializeComponent();
        DataContext = App.Services.GetRequiredService<DashboardViewModel>();
    }
}
