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

    [ObservableProperty] private List<AnimalItem> items = [];

    public AnimalsViewModel(MainViewModel main)
    {
        _main = main;
        Load();
    }

    private void Load()
    {
        var owners = _main.Owners.GetAll().ToDictionary(o => o.Id, o => o.Name);
        Items = _main.Animals.GetAll()
            .Select(a => new AnimalItem(a, owners.GetValueOrDefault(a.OwnerId, "Inconnu")))
            .ToList();
    }
}