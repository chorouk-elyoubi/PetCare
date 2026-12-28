using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PetCare.Models;
using PetCare.Repositories;

namespace PetCare.ViewModels;

public partial class AppointmentFormViewModel : ObservableObject
{
    private readonly AppointmentRepository _repository;
    private readonly bool _isStaff;

    public event Action? Saved;

    public List<Animal> Animals { get; }

    // Toutes les demi-heures de 08:00 à 18:30
    public List<string> Hours { get; } = Enumerable.Range(16, 22)
        .Select(i => $"{i / 2:00}:{i % 2 * 30:00}").ToList();

    [ObservableProperty] private Animal? animal;
    [ObservableProperty] private DateTime? date;
    [ObservableProperty] private string? hour;
    [ObservableProperty] private string reason = "";
    [ObservableProperty] private string error = "";

    public AppointmentFormViewModel(AppointmentRepository repository, List<Animal> animals,
                                    bool isStaff, DateTime day)
    {
        _repository = repository;
        _isStaff = isStaff;
        Animals = animals;
        date = day < DateTime.Today ? DateTime.Today : day;
    }

    [RelayCommand]
    private void Save()
    {
        if (Animal is null || Date is null || Hour is null || string.IsNullOrWhiteSpace(Reason))
        {
            Error = "Choisissez l’animal, la date, l’heure et saisissez le motif.";
            return;
        }

        DateTime dateTime = Date.Value.Date + TimeSpan.Parse(Hour, CultureInfo.InvariantCulture);
        if (!AppointmentRepository.DateValide(dateTime))
        {
            Error = "Impossible de prendre un rendez-vous dans le passé.";
            return;
        }

        _repository.Add(new Appointment
        {
            AnimalId = Animal.Id,
            DateTime = dateTime,
            Reason = Reason.Trim(),
            // La demande d'un propriétaire arrive « en attente » (RF-43)
            Status = _isStaff ? AppointmentStatus.Confirme : AppointmentStatus.EnAttente
        });
        Saved?.Invoke();
    }
}
