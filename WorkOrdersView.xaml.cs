using System.Windows.Controls;
using Microsoft.Extensions.DependencyInjection;
using RepairDesk.UI.ViewModels;

namespace RepairDesk.UI.Views;

public partial class WorkOrdersView : UserControl
{
    public WorkOrdersView()
    {
        InitializeComponent();
        DataContext = App.Services.GetRequiredService<WorkOrdersViewModel>();
    }
}
