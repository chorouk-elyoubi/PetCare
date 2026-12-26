using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PetCare.Models;
using PetCare.Repositories;

namespace PetCare.ViewModels;

public partial class VaccinationFormViewModel : ObservableObject
{
    private readonly VaccinationRepository _repository;
    private readonly Vaccination _vaccination;

    public event Action? Saved;

    [ObservableProperty] private string vaccine;
    [ObservableProperty] private DateTime? date;
    [ObservableProperty] private DateTime? nextDate;
    [ObservableProperty] private string notes;
    [ObservableProperty] private string error = "";

    // vaccination = null : ajout ; sinon : modification
    public VaccinationFormViewModel(VaccinationRepository repository, int animalId,
                                    Vaccination? vaccination = null)
    {
        _repository = repository;
        _vaccination = vaccination ?? new Vaccination { AnimalId = animalId };
        vaccine = _vaccination.Vaccine;
        date = vaccination?.Date ?? DateTime.Today;
        nextDate = vaccination?.NextDate;
        notes = _vaccination.Notes;
    }

    [RelayCommand]
    private void Save()
    {
        if (string.IsNullOrWhiteSpace(Vaccine) || Date is null || NextDate is null)
        {
            Error = "Remplissez le vaccin et les deux dates.";
            return;
        }
        if (Date.Value.Date > DateTime.Today)
        {
            Error = "La date du vaccin ne peut pas être dans le futur.";
            return;
        }

        // On vérifie avant de modifier l'objet (RF-31)
        var test = new Vaccination { Date = Date.Value, NextDate = NextDate.Value };
        if (!VaccinationRepository.DatesValides(test))
        {
            Error = "La date du rappel ne peut pas précéder celle du vaccin.";
            return;
        }

        _vaccination.Vaccine = Vaccine.Trim();
        _vaccination.Date = Date.Value;
        _vaccination.NextDate = NextDate.Value;
        _vaccination.Notes = Notes.Trim();

        if (_vaccination.Id == 0) _repository.Add(_vaccination);
        else _repository.Update(_vaccination);
        Saved?.Invoke();
    }
}