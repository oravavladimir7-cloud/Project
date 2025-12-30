using System.Windows.Controls;
using Microsoft.Extensions.DependencyInjection;
using RepairDesk.UI.ViewModels;

namespace RepairDesk.UI.Views;

public partial class WorkflowView : UserControl
{
    public WorkflowView()
    {
        InitializeComponent();
        DataContext = App.Services.GetRequiredService<WorkflowViewModel>();
    }
}
