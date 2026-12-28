using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PetCare.Models;
using PetCare.Repositories;

namespace PetCare.ViewModels;

public partial class TreatmentFormViewModel : ObservableObject
{
    private readonly TreatmentRepository _repository;
    private readonly Treatment _treatment;

    public event Action? Saved;

    [ObservableProperty] private string description;
    [ObservableProperty] private DateTime? startDate;
    [ObservableProperty] private DateTime? endDate;
    [ObservableProperty] private string notes;
    [ObservableProperty] private string error = "";

    // treatment = null : ajout ; sinon : modification
    public TreatmentFormViewModel(TreatmentRepository repository, int animalId,
                                  Treatment? treatment = null)
    {
        _repository = repository;
        _treatment = treatment ?? new Treatment { AnimalId = animalId };
        description = _treatment.Description;
        startDate = treatment?.StartDate ?? DateTime.Today;
        endDate = treatment?.EndDate;
        notes = _treatment.Notes;
    }

    [RelayCommand]
    private void Save()
    {
        if (string.IsNullOrWhiteSpace(Description) || StartDate is null || EndDate is null)
        {
            Error = "Remplissez la description et les deux dates.";
            return;
        }

        // On vérifie avant de modifier l'objet (RF-33)
        var test = new Treatment { StartDate = StartDate.Value, EndDate = EndDate.Value };
        if (!TreatmentRepository.DatesValides(test))
        {
            Error = "La date de fin ne peut pas précéder la date de début.";
            return;
        }

        _treatment.Description = Description.Trim();
        _treatment.StartDate = StartDate.Value;
        _treatment.EndDate = EndDate.Value;
        _treatment.Notes = Notes.Trim();

        if (_treatment.Id == 0) _repository.Add(_treatment);
        else _repository.Update(_treatment);
        Saved?.Invoke();
    }
}
