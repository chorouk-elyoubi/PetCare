using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PetCare.Models;
using PetCare.Repositories;

namespace PetCare.ViewModels;

public record AppointmentTimeSlot(string Time, bool IsReserved, bool IsSelected)
{
    public string AvailabilityLabel => IsReserved ? "Réservé" : "Disponible";
}

public partial class AppointmentFormViewModel : ObservableObject
{
    private readonly AppointmentRepository _repository;
    private readonly bool _isStaff;
    private readonly int? _ownerId;

    public event Action? Saved;

    public List<Animal> Animals { get; }
    public bool IsStaff => _isStaff;
    public bool IsOwnerRequest => !_isStaff;
    public DateTime FirstBookableDate => DateTime.Today;
    public bool HasAnimals => Animals.Count > 0;
    public bool HasNoAnimals => !HasAnimals;
    public List<string> ConsultationReasons { get; } =
    [
        "Consultation générale",
        "Vaccination",
        "Contrôle annuel",
        "Suivi de traitement",
        "Autre"
    ];

    [ObservableProperty] private List<AppointmentTimeSlot> timeSlots = [];
    [ObservableProperty] private Animal? animal;
    [ObservableProperty] private DateTime? date;
    [ObservableProperty] private string? hour;
    [ObservableProperty] private string reason = "";
    [ObservableProperty] private string description = "";
    [ObservableProperty] private string error = "";

    public AppointmentFormViewModel(AppointmentRepository repository, List<Animal> animals,
                                    bool isStaff, DateTime day, int? ownerId = null)
    {
        _repository = repository;
        _isStaff = isStaff;
        _ownerId = ownerId;
        Animals = animals;
        date = day < DateTime.Today ? DateTime.Today : day;
        RefreshSlots();
    }

    partial void OnDateChanged(DateTime? value)
    {
        Hour = null;
        RefreshSlots();
    }

    partial void OnHourChanged(string? value) => RefreshSlots();

    [RelayCommand]
    private void SelectSlot(AppointmentTimeSlot slot)
    {
        if (slot.IsReserved) return;
        Hour = slot.Time;
    }

    [RelayCommand]
    private void Save()
    {
        Error = "";
        if (Animal is null || Date is null || Hour is null || string.IsNullOrWhiteSpace(Reason))
        {
            Error = "Choisissez l’animal, la date, l’heure et le motif.";
            return;
        }

        DateTime dateTime = Date.Value.Date + TimeSpan.Parse(Hour, CultureInfo.InvariantCulture);
        if (dateTime <= DateTime.Now)
        {
            Error = "Impossible de choisir une date ou une heure passée.";
            RefreshSlots();
            return;
        }

        var appointment = new Appointment
        {
            AnimalId = Animal.Id,
            DateTime = dateTime,
            Reason = Reason.Trim(),
            Description = Description.Trim(),
            Status = _isStaff ? AppointmentStatus.Confirme : AppointmentStatus.EnAttente
        };
        if (!_repository.TryAdd(appointment, _ownerId))
        {
            Error = "Ce créneau vient d’être réservé ou l’animal n’appartient pas à votre compte. Choisissez un autre créneau.";
            RefreshSlots();
            return;
        }

        Saved?.Invoke();
    }

    private void RefreshSlots()
    {
        if (Date is null) return;

        var reservedTimes = _repository.GetActiveByDay(Date.Value)
            .Select(appointment => appointment.DateTime.ToString("HH:mm", CultureInfo.InvariantCulture))
            .ToHashSet(StringComparer.Ordinal);

        TimeSlots = Enumerable.Range(0, 18)
            .Select(index => TimeSpan.FromMinutes(8 * 60 + 30 + index * 30)
                .ToString(@"hh\:mm", CultureInfo.InvariantCulture))
            .Select(time => new AppointmentTimeSlot(
                time,
                reservedTimes.Contains(time)
                    || (Date.Value.Date == DateTime.Today
                        && TimeSpan.Parse(time, CultureInfo.InvariantCulture) <= DateTime.Now.TimeOfDay),
                Hour == time))
            .ToList();
    }
}
