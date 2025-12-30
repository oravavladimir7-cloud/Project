using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using RepairDesk.Application.Dto;
using RepairDesk.Application.Exporting;
using RepairDesk.Application.UseCases;
using RepairDesk.Domain.Common;
using RepairDesk.Domain.WorkOrders;
using RepairDesk.UI.Services;

namespace RepairDesk.UI.ViewModels;

public sealed partial class WorkOrdersViewModel : ObservableObject
{
    private readonly WorkOrderService _workOrders;
    private readonly IMessageService _msg;
    private readonly ILogger<WorkOrdersViewModel> _log;

    public WorkOrdersViewModel(WorkOrderService workOrders, IMessageService msg, ILogger<WorkOrdersViewModel> log)
    {
        _workOrders = workOrders;
        _msg = msg;
        _log = log;
        _ = SearchAsync();
    }

    [ObservableProperty] private string? textFilter;
    [ObservableProperty] private object? statusFilter;
    [ObservableProperty] private DateTime? fromDate;
    [ObservableProperty] private DateTime? toDate;

    [ObservableProperty] private List<WorkOrderListItemDto> items = new();
    [ObservableProperty] private WorkOrderListItemDto? selected;

    [ObservableProperty] private string? editNumber;
    [ObservableProperty] private string? editTitle;
    [ObservableProperty] private string? editDescription;

    [ObservableProperty] private string? newItemAssetId;
    [ObservableProperty] private string? newItemNote;

    [ObservableProperty] private string? errorText;

    partial void OnSelectedChanged(WorkOrderListItemDto? value)
    {
        if (value is null) return;
        _ = LoadAsync(value.Id);
    }

    [RelayCommand]
    private async Task SearchAsync()
    {
        try
        {
            ErrorText = null;
            WorkOrderStatus? st = null;
            if (StatusFilter is System.Windows.Controls.ComboBoxItem cbi && Enum.TryParse<WorkOrderStatus>(cbi.Content?.ToString(), out var parsed))
                st = parsed;

            var criteria = new WorkOrderSearchCriteria(
                TextFilter,
                st,
                FromDate.HasValue ? new DateTimeOffset(FromDate.Value) : null,
                ToDate.HasValue ? new DateTimeOffset(ToDate.Value) : null,
                CustomerId: null);

            Items = await _workOrders.SearchAsync(criteria);
        }
        catch (Exception ex)
        {
            Handle(ex, "Otsing ebaõnnestus.");
        }
    }

    [RelayCommand]
    private void New()
    {
        Selected = null;
        EditNumber = "";
        EditTitle = "";
        EditDescription = "";
        NewItemAssetId = "";
        NewItemNote = "";
        ErrorText = null;
    }

    [RelayCommand]
    private async Task SaveBasicsAsync()
    {
        try
        {
            ErrorText = null;
            if (Selected is null)
            {
                // MVP: customerId fikseeritult seed customer1, päris UI-s vali dropdownist
                var customerId = Guid.Parse("11111111-1111-1111-1111-111111111111");
                var id = await _workOrders.CreateAsync(EditNumber ?? "", customerId, EditTitle ?? "", EditDescription ?? "");
                _msg.Info("Loodud.");
                await SearchAsync();
                Selected = Items.FirstOrDefault(x => x.Id == id);
                return;
            }

            await _workOrders.UpdateBasicsAsync(Selected.Id, EditNumber ?? "", EditTitle ?? "", EditDescription ?? "");
            _msg.Info("Salvestatud.");
            await SearchAsync();
        }
        catch (Exception ex)
        {
            Handle(ex, "Salvestamine ebaõnnestus.");
        }
    }

    [RelayCommand]
    private async Task AddItemAsync()
    {
        if (Selected is null) return;
        try
        {
            ErrorText = null;
            if (!Guid.TryParse(NewItemAssetId, out var assetId))
                throw new DomainException("AssetId peab olema GUID.");

            await _workOrders.AddItemAsync(Selected.Id, assetId, NewItemNote ?? "—");
            _msg.Info("Item lisatud.");
            await LoadAsync(Selected.Id);
        }
        catch (Exception ex)
        {
            Handle(ex, "Itemi lisamine ebaõnnestus.");
        }
    }

    [RelayCommand]
    private async Task DeleteAsync()
    {
        if (Selected is null) return;
        try
        {
            ErrorText = null;
            await _workOrders.DeleteAsync(Selected.Id);
            _msg.Info("Kustutatud.");
            New();
            await SearchAsync();
        }
        catch (Exception ex)
        {
            Handle(ex, "Kustutamine ebaõnnestus.");
        }
    }

    [RelayCommand]
    private async Task ExportCsvAsync()
    {
        if (Selected is null) return;
        try
        {
            ErrorText = null;
            var details = await _workOrders.GetAsync(Selected.Id);
            if (details is null) return;

            var bytes = CsvExporter.WorkOrderToCsv(details);

            var dlg = new Microsoft.Win32.SaveFileDialog
            {
                FileName = $"{details.Number}.csv",
                Filter = "CSV (*.csv)|*.csv"
            };
            if (dlg.ShowDialog() == true)
            {
                await File.WriteAllBytesAsync(dlg.FileName, bytes);
                _msg.Info("CSV eksporditud.");
            }
        }
        catch (Exception ex)
        {
            Handle(ex, "Eksport ebaõnnestus.");
        }
    }

    private async Task LoadAsync(Guid id)
    {
        var d = await _workOrders.GetAsync(id);
        if (d is null) return;
        EditNumber = d.Number;
        EditTitle = d.Title;
        EditDescription = d.Description;
    }

    private void Handle(Exception ex, string userMessage)
    {
        if (ex is DomainException || ex.GetType().Name.Contains("Validation"))
            ErrorText = ex.Message;

        _msg.Error(userMessage);
        _log.LogError(ex, userMessage);
    }
}
