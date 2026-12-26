using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PetCare.Models;
using PetCare.Views;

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
    private readonly Action<Animal> _open;

    public List<string> Filters { get; } = ["Tous", "Chiens", "Chats", "Autres"];

    [ObservableProperty] private List<AnimalItem> items = [];
    [ObservableProperty] private string searchText = "";
    [ObservableProperty] private string filter = "Tous";
    [ObservableProperty] private bool isEmpty;

    public AnimalsViewModel(MainViewModel main, Action<Animal> open)
    {
        _main = main;
        _open = open;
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

    [RelayCommand] private void Open(AnimalItem item) => _open(item.Animal);
    [RelayCommand] private void Add() => OpenForm(null);
    [RelayCommand] private void Edit(AnimalItem item) => OpenForm(item.Animal);

    private void OpenForm(Animal? animal)
    {
        var form = new AnimalFormWindow(new AnimalFormViewModel(_main, animal));
        if (form.ShowDialog() == true) Load();
    }

    [RelayCommand]
    private void Delete(AnimalItem item)
    {
        var answer = MessageBox.Show($"Supprimer {item.Name} et tout son dossier ?",
            "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (answer != MessageBoxResult.Yes) return;
        _main.Animals.Delete(item.Animal);
        Load();
    }
}