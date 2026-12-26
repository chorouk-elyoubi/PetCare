using System.Windows;
using CommunityToolkit.Mvvm.Input;
using PetCare.Models;
using PetCare.Views;

namespace PetCare.ViewModels;

// Fiche, suppression et animaux du propriétaire (RF-13, RF-14)
public partial class OwnerDetailViewModel
{
    private readonly MainViewModel _main;
    private readonly Action<object> _show;

    public Owner Owner { get; }
    public List<Animal> Animals { get; }

    public OwnerDetailViewModel(MainViewModel main, int ownerId, Action<object> show)
    {
        _main = main;
        _show = show;
        Owner = main.Owners.GetById(ownerId)!;
        Animals = main.Animals.GetByOwner(ownerId);
    }

    private void Reload() => _show(new OwnerDetailViewModel(_main, Owner.Id, _show));

    [RelayCommand] private void Back() => _show(new OwnersViewModel(_main, _show));
    [RelayCommand] private void Edit() => _show(new OwnerFormViewModel(_main, Owner, _show));
    [RelayCommand] private void OpenAnimal(Animal animal) => _show(new AnimalDetailViewModel(_main, animal, Reload));

    [RelayCommand]
    private void AddAnimal()
    {
        // Réutilise le formulaire des animaux, avec ce propriétaire déjà choisi
        var form = new AnimalFormViewModel(_main);
        form.SelectedOwner = form.Owners.FirstOrDefault(o => o.Id == Owner.Id);
        if (new AnimalFormWindow(form).ShowDialog() == true) Reload();
    }

    [RelayCommand]
    private void Delete()
    {
        var answer = MessageBox.Show($"Supprimer {Owner.Name}, ses animaux, leurs dossiers et son compte ?",
            "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (answer != MessageBoxResult.Yes) return;
        _main.Owners.Delete(Owner);
        Back();
    }
}
