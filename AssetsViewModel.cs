using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using RepairDesk.Application.Dto;
using RepairDesk.Application.UseCases;
using RepairDesk.Domain.Common;
using RepairDesk.UI.Services;

namespace RepairDesk.UI.ViewModels;

public sealed partial class AssetsViewModel : ObservableObject
{
    private readonly AssetService _assets;
    private readonly IMessageService _msg;
    private readonly ILogger<AssetsViewModel> _log;

    public AssetsViewModel(AssetService assets, IMessageService msg, ILogger<AssetsViewModel> log)
    {
        _assets = assets;
        _msg = msg;
        _log = log;

        Edit = new AssetEditDto(null, "Laptop", "", "", null, null);
        _ = RefreshAsync();
    }

    [ObservableProperty] private string? searchText;
    [ObservableProperty] private string? selectedType;

    [ObservableProperty] private List<AssetListItemDto> items = new();
    [ObservableProperty] private AssetListItemDto? selected;

    [ObservableProperty] private AssetEditDto edit;
    [ObservableProperty] private string? errorText;

    partial void OnSelectedChanged(AssetListItemDto? value)
    {
        if (value is null) return;
        _ = LoadEditAsync(value.Id);
    }

    [RelayCommand]
    private async Task SearchAsync() => await RefreshAsync();

    [RelayCommand]
    private void New()
    {
        Selected = null;
        Edit = new AssetEditDto(null, "Laptop", "", "", null, null);
        ErrorText = null;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        try
        {
            ErrorText = null;
            await _assets.SaveAsync(Edit);
            _msg.Info("Salvestatud.");
            await RefreshAsync();
        }
        catch (Exception ex)
        {
            Handle(ex, "Salvestamine ebaõnnestus.");
        }
    }

    [RelayCommand]
    private async Task DeleteAsync()
    {
        if (Selected is null) return;
        try
        {
            ErrorText = null;
            await _assets.DeleteAsync(Selected.Id);
            _msg.Info("Kustutatud.");
            New();
            await RefreshAsync();
        }
        catch (Exception ex)
        {
            Handle(ex, "Kustutamine ebaõnnestus.");
        }
    }

    private async Task RefreshAsync()
    {
        Items = await _assets.SearchAsync(SearchText, SelectedType);
    }

    private async Task LoadEditAsync(Guid id)
    {
        var dto = await _assets.GetForEditAsync(id);
        if (dto is not null) Edit = dto;
    }

    private void Handle(Exception ex, string userMessage)
    {
        if (ex is DomainException || ex.GetType().Name.Contains("Validation"))
            ErrorText = ex.Message;

        _msg.Error(userMessage);
        _log.LogError(ex, userMessage);
    }
}
