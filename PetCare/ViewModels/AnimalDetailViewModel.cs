using CommunityToolkit.Mvvm.Input;
using PetCare.Models;

namespace PetCare.ViewModels;

// Fiche d'un animal (RF-24)
public partial class AnimalDetailViewModel
{
    private readonly Action _goBack;

    public Animal Animal { get; }
    public string OwnerName { get; }
    public string OwnerPhone { get; }

    public string BirthDate => Animal.BirthDate.ToString("dd/MM/yyyy");
    public string Weight => $"{Animal.Weight} kg";
    public string Breed => string.IsNullOrWhiteSpace(Animal.Breed) ? "Non renseignée" : Animal.Breed;

    public string Age
    {
        get
        {
            var today = DateTime.Today;
            int months = (today.Year - Animal.BirthDate.Year) * 12 + today.Month - Animal.BirthDate.Month;
            if (today.Day < Animal.BirthDate.Day) months--;

            if (months < 12) return $"{months} mois";
            return months < 24 ? "1 an" : $"{months / 12} ans";
        }
    }

    public AnimalDetailViewModel(MainViewModel main, Animal animal, Action goBack)
    {
        Animal = animal;
        _goBack = goBack;

        var owner = main.Owners.GetById(animal.OwnerId);
        OwnerName = owner?.Name ?? "Inconnu";
        OwnerPhone = owner?.Phone ?? "";
    }

    [RelayCommand] private void Back() => _goBack();
}