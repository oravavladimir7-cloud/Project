using System.Windows.Controls;
using Microsoft.Extensions.DependencyInjection;
using RepairDesk.UI.ViewModels;

namespace RepairDesk.UI.Views;

public partial class AssetsView : UserControl
{
    public AssetsView()
    {
        InitializeComponent();
        DataContext = App.Services.GetRequiredService<AssetsViewModel>();
    }
}
