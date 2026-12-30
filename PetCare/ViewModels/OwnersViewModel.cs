using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PetCare.Models;

namespace PetCare.ViewModels;

public record OwnerItem(Owner Owner, int Count)
{
    public string Name => Owner.Name;
    public string Details => $"{Owner.Phone} · {Count} {(Count > 1 ? "animaux" : "animal")}";
    public string Initials => string.Concat(Name.Split(' ', StringSplitOptions.RemoveEmptyEntries)
        .Take(2)
        .Select(part => char.ToUpperInvariant(part[0])));
}

// Liste et recherche (RF-10, RF-11) : réservé au personnel
public partial class OwnersViewModel : ObservableObject
{
    private readonly MainViewModel _main;
    private readonly Action<object> _show;

    [ObservableProperty] private List<OwnerItem> items = [];
    [ObservableProperty] private string searchText = "";

    public OwnersViewModel(MainViewModel main, Action<object> show)
    {
        _main = main;
        _show = show;
        Load();
    }

    partial void OnSearchTextChanged(string value) => Load();

    private void Load() => Items = _main.Owners.Search(SearchText)
        .Select(o => new OwnerItem(o, _main.Owners.CountAnimals(o.Id)))
        .ToList();

    [RelayCommand] private void Open(OwnerItem item) => _show(new OwnerDetailViewModel(_main, item.Owner.Id, _show));
    [RelayCommand] private void Add() => _show(new OwnerFormViewModel(_main, null, _show));
}
