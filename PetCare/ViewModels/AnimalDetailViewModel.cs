using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PetCare.Models;
using PetCare.Views;

namespace PetCare.ViewModels;

// Fiche d'un animal (RF-24)
public partial class AnimalDetailViewModel : ObservableObject
{
    private readonly MainViewModel _main;
    private readonly Action _goBack;

    public Animal Animal { get; }
    public string OwnerName { get; }
    public string OwnerPhone { get; }
    public bool CanEdit { get; } // faux pour le propriétaire (RNF-05)


    [ObservableProperty] private List<Vaccination> vaccinations = [];
    [ObservableProperty] private bool noVaccination;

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

    public AnimalDetailViewModel(MainViewModel main, Animal animal, Action goBack, bool canEdit = true)
    {
        CanEdit = canEdit;
        _main = main;
        Animal = animal;
        _goBack = goBack;

        var owner = main.Owners.GetById(animal.OwnerId);
        OwnerName = owner?.Name ?? "Inconnu";
        OwnerPhone = owner?.Phone ?? "";
        LoadVaccinations();
    }

    [RelayCommand] private void Back() => _goBack();

    private void LoadVaccinations()
    {
        Vaccinations = _main.Vaccinations.GetByAnimal(Animal.Id);
        NoVaccination = Vaccinations.Count == 0;
    }

    [RelayCommand] private void AddVaccination() => OpenVaccinationForm(null);
    [RelayCommand] private void EditVaccination(Vaccination v) => OpenVaccinationForm(v);

    private void OpenVaccinationForm(Vaccination? vaccination)
    {
        if (!CanEdit) return;
        var form = new VaccinationFormWindow(
            new VaccinationFormViewModel(_main.Vaccinations, Animal.Id, vaccination));
        if (form.ShowDialog() == true) LoadVaccinations();
    }

    [RelayCommand]
    private void DeleteVaccination(Vaccination v)
    {
        if (!CanEdit) return;
        var answer = MessageBox.Show($"Supprimer le vaccin « {v.Vaccine} » ?",
            "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (answer != MessageBoxResult.Yes) return;
        _main.Vaccinations.Delete(v);
        LoadVaccinations();
    }
}