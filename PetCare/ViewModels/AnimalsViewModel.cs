using CommunityToolkit.Mvvm.ComponentModel;
using PetCare.Models;

namespace PetCare.ViewModels;

public record AnimalItem(Animal Animal, string OwnerName)
{
    public string Name => Animal.Name;
    public string Details => $"{Animal.Species} · {Animal.Breed}";
    public string? Photo => Animal.PhotoPath;
}

public partial class AnimalsViewModel : ObservableObject
{
    private readonly MainViewModel _main;

    public List<string> Filters { get; } = ["Tous", "Chiens", "Chats", "Autres"];

    [ObservableProperty] private List<AnimalItem> items = [];
    [ObservableProperty] private string searchText = "";
    [ObservableProperty] private string filter = "Tous";
    [ObservableProperty] private bool isEmpty;

    public AnimalsViewModel(MainViewModel main)
    {
        _main = main;
        Load();
    }

    partial void OnSearchTextChanged(string value) => Load();
    partial void OnFilterChanged(string value) => Load();

    private void Load()
    {
        var owners = _main.Owners.GetAll().ToDictionary(o => o.Id, o => o.Name);
        Items = _main.Animals.Search(SearchText, Filter)
            .Select(a => new AnimalItem(a, owners.GetValueOrDefault(a.OwnerId, "Inconnu")))
            .ToList();
        IsEmpty = Items.Count == 0;
    }
}