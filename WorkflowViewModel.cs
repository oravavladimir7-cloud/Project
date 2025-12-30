using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using RepairDesk.Application.UseCases;
using RepairDesk.Domain.Common;
using RepairDesk.UI.Services;

namespace RepairDesk.UI.ViewModels;

public sealed partial class WorkflowViewModel : ObservableObject
{
    private readonly WorkOrderService _workOrders;
    private readonly IMessageService _msg;
    private readonly ILogger<WorkflowViewModel> _log;

    public WorkflowViewModel(WorkOrderService workOrders, IMessageService msg, ILogger<WorkflowViewModel> log)
    {
        _workOrders = workOrders;
        _msg = msg;
        _log = log;
        SelectedAction = "Submit";
    }

    [ObservableProperty] private string? workOrderIdText;
    [ObservableProperty] private string? selectedAction;
    [ObservableProperty] private string? cancelReason;

    [ObservableProperty] private string statusText = "Lae WorkOrder, et näha staatust.";
    [ObservableProperty] private string? errorText;

    [RelayCommand]
    private async Task LoadAsync()
    {
        try
        {
            ErrorText = null;
            if (!Guid.TryParse(WorkOrderIdText, out var id))
                throw new DomainException("WorkOrderId peab olema GUID.");

            var wo = await _workOrders.GetAsync(id);
            if (wo is null) { StatusText = "Ei leitud."; return; }

            StatusText = $"Number: {wo.Number} | Status: {wo.Status} | Created: {wo.CreatedAt:u}";
        }
        catch (Exception ex)
        {
            Handle(ex, "Laadimine ebaõnnestus.");
        }
    }

    [RelayCommand]
    private async Task ApplyAsync()
    {
        try
        {
            ErrorText = null;
            if (!Guid.TryParse(WorkOrderIdText, out var id))
                throw new DomainException("WorkOrderId peab olema GUID.");

            await _workOrders.ChangeStatusAsync(id, SelectedAction ?? "", CancelReason);
            _msg.Info("Staatust uuendati.");
            await LoadAsync();
        }
        catch (Exception ex)
        {
            Handle(ex, "Workflow ebaõnnestus.");
        }
    }

    private void Handle(Exception ex, string userMessage)
    {
        if (ex is DomainException || ex.GetType().Name.Contains("Validation"))
            ErrorText = ex.Message;

        _msg.Error(userMessage);
        _log.LogError(ex, userMessage);
    }
}
