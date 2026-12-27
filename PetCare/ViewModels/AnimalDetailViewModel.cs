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
    [ObservableProperty] private List<Treatment> treatments = [];
    [ObservableProperty] private bool noTreatment;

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
        LoadTreatments();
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

    // Traitements (RF-32)
    private void LoadTreatments()
    {
        Treatments = _main.Treatments.GetByAnimal(Animal.Id);
        NoTreatment = Treatments.Count == 0;
    }

    [RelayCommand] private void AddTreatment() => OpenTreatmentForm(null);
    [RelayCommand] private void EditTreatment(Treatment t) => OpenTreatmentForm(t);

    private void OpenTreatmentForm(Treatment? treatment)
    {
        if (!CanEdit) return;
        var form = new TreatmentFormWindow(
            new TreatmentFormViewModel(_main.Treatments, Animal.Id, treatment));
        if (form.ShowDialog() == true) LoadTreatments();
    }

    [RelayCommand]
    private void DeleteTreatment(Treatment t)
    {
        if (!CanEdit) return;
        var answer = MessageBox.Show($"Supprimer le traitement « {t.Description} » ?",
            "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (answer != MessageBoxResult.Yes) return;
        _main.Treatments.Delete(t);
        LoadTreatments();
    }
}
