using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PetCare.Models;
using PetCare.Repositories;
using PetCare.Views;

namespace PetCare.ViewModels;

public record AppointmentItem(Appointment Appointment, string Title, string When,
                              bool CanConfirm, bool CanCancel)
{
    public string Reason => Appointment.Reason;
    public AppointmentStatus Status => Appointment.Status;
    public string StatusText => Status switch
    {
        AppointmentStatus.Confirme => "Confirmé",
        AppointmentStatus.Annule => "Annulé",
        _ => "En attente"
    };
}

// Personnel : rendez-vous du jour choisi (RF-40). Propriétaire : les siens (RF-43, RF-44).
public partial class AppointmentsViewModel : ObservableObject
{
    private readonly MainViewModel _main;
    private readonly int? _ownerId; // null : personnel

    public bool IsStaff { get; }
    public string AddLabel => IsStaff ? "+ Nouveau rendez-vous" : "+ Demander un rendez-vous";

    [ObservableProperty] private DateTime? selectedDate = DateTime.Today;
    [ObservableProperty] private List<AppointmentItem> items = [];
    [ObservableProperty] private bool isEmpty;

    public AppointmentsViewModel(MainViewModel main, User user)
    {
        _main = main;
        IsStaff = user.Role == UserRole.Personnel;
        // -1 : compte sans fiche propriétaire, il ne voit rien (RNF-05)
        if (!IsStaff) _ownerId = main.Owners.GetByEmail(user.Email)?.Id ?? -1;
        Load();
    }

    partial void OnSelectedDateChanged(DateTime? value) => Load();

    private void Load()
    {
        var list = _ownerId is int id
            ? _main.Appointments.GetByOwner(id)
            : _main.Appointments.GetByDay(SelectedDate ?? DateTime.Today);

        Items = list.Select(a =>
        {
            var animal = _main.Animals.GetById(a.AnimalId);
            var owner = animal is null ? null : _main.Owners.GetById(animal.OwnerId);
            string title = IsStaff ? $"{animal?.Name} ({owner?.Name})" : animal?.Name ?? "";
            return new AppointmentItem(a, title, a.DateTime.ToString("dd/MM/yyyy 'à' HH:mm"),
                IsStaff && a.Status == AppointmentStatus.EnAttente,
                IsStaff ? a.Status != AppointmentStatus.Annule : AppointmentRepository.PeutAnnuler(a));
        }).ToList();
        IsEmpty = Items.Count == 0;
    }

    [RelayCommand]
    private void Add()
    {
        var animals = _ownerId is int id ? _main.Animals.GetByOwner(id) : _main.Animals.GetAll();
        var viewModel = new AppointmentFormViewModel(_main.Appointments, animals,
            IsStaff, SelectedDate ?? DateTime.Today);
        if (new AppointmentFormWindow(viewModel).ShowDialog() != true) return;

        // On affiche le jour du nouveau rendez-vous
        if (IsStaff) SelectedDate = viewModel.Date;
        Load();
    }

    [RelayCommand]
    private void Confirm(AppointmentItem item)
    {
        if (!item.CanConfirm) return;
        _main.Appointments.Confirm(item.Appointment);
        Load();
    }

    [RelayCommand]
    private void Cancel(AppointmentItem item)
    {
        if (!item.CanCancel) return;
        var answer = MessageBox.Show($"Annuler le rendez-vous du {item.When} ?",
            "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (answer != MessageBoxResult.Yes) return;
        _main.Appointments.Cancel(item.Appointment);
        Load();
    }
}
