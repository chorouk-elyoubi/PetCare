using System.Globalization;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PetCare.Models;
using PetCare.Repositories;
using PetCare.Views;

namespace PetCare.ViewModels;

public record AppointmentItem(Appointment Appointment, string Title, string When,
                              bool CanConfirm, bool CanCancel, bool CanRefuse)
{
    public string Reason => Appointment.Reason;
    public string Description => Appointment.Description;
    public string RefusalReason => Appointment.RefusalReason;
    public AppointmentStatus Status => Appointment.Status;
    public string StatusText => Status switch
    {
        AppointmentStatus.Confirme => "Confirmé",
        AppointmentStatus.Annule => "Annulé",
        AppointmentStatus.Refuse => "Refusé",
        _ => "En attente"
    };
    public string CancelLabel => Status == AppointmentStatus.EnAttente
        ? "Annuler la demande"
        : "Annuler le rendez-vous";
}

public record StaffScheduleSlot(string StartTime, string EndTime, AppointmentItem? Appointment)
{
    public bool IsFree => Appointment is null;
    public bool IsOccupied => Appointment is not null;
    public string Label => IsFree ? "Libre" : "Occupé";
    public string TimeRange => $"{StartTime} – {EndTime}";
}

public partial class AppointmentsViewModel : ObservableObject
{
    private readonly MainViewModel _main;
    private readonly int? _ownerId;

    public bool IsStaff { get; }
    public bool IsOwner => !IsStaff;
    public bool IsNotRequesting => !IsRequesting;
    public string AddLabel => IsStaff ? "+ Nouveau rendez-vous" : "+ Demander un rendez-vous";
    public string PageTitle => IsRequesting ? "Demander un rendez-vous" : "Mes rendez-vous";
    public bool HasSuccessMessage => !string.IsNullOrWhiteSpace(SuccessMessage);
    public bool HasOtherAppointments => !HasNoOtherAppointments;
    public int PendingRequestCount => PendingRequests.Count;
    public string SelectedDateLabel => (SelectedDate ?? DateTime.Today)
        .ToString("dddd dd MMMM", CultureInfo.GetCultureInfo("fr-FR"));

    [ObservableProperty] private DateTime? selectedDate = DateTime.Today;
    [ObservableProperty] private List<AppointmentItem> items = [];
    [ObservableProperty] private List<AppointmentItem> otherItems = [];
    [ObservableProperty] private List<AppointmentItem> upcomingItems = [];
    [ObservableProperty] private List<AppointmentItem> historyItems = [];
    [ObservableProperty] private List<AppointmentItem> pendingRequests = [];
    [ObservableProperty] private List<StaffScheduleSlot> scheduleSlots = [];
    [ObservableProperty] private bool isEmpty;
    [ObservableProperty] private bool hasNoOtherAppointments;
    [ObservableProperty] private bool hasNoUpcoming;
    [ObservableProperty] private bool hasNoHistory;
    [ObservableProperty] private bool hasNoPendingRequests = true;
    [ObservableProperty] private bool isRequesting;
    [ObservableProperty] private string successMessage = "";
    [ObservableProperty] private AppointmentFormViewModel? requestForm;

    partial void OnIsRequestingChanged(bool value)
    {
        OnPropertyChanged(nameof(IsNotRequesting));
        OnPropertyChanged(nameof(PageTitle));
    }

    partial void OnSuccessMessageChanged(string value) =>
        OnPropertyChanged(nameof(HasSuccessMessage));

    partial void OnPendingRequestsChanged(List<AppointmentItem> value) =>
        OnPropertyChanged(nameof(PendingRequestCount));

    partial void OnHasNoOtherAppointmentsChanged(bool value) =>
        OnPropertyChanged(nameof(HasOtherAppointments));

    public AppointmentsViewModel(MainViewModel main, User user)
    {
        _main = main;
        IsStaff = user.Role == UserRole.Personnel;
        if (!IsStaff) _ownerId = main.Owners.GetByEmail(user.Email)?.Id ?? -1;
        Load();
    }

    partial void OnSelectedDateChanged(DateTime? value)
    {
        OnPropertyChanged(nameof(SelectedDateLabel));
        if (IsStaff) Load();
    }

    private void Load()
    {
        var appointments = IsStaff
            ? _main.Appointments.GetByDay(SelectedDate ?? DateTime.Today)
            : _main.Appointments.GetByOwner(_ownerId ?? -1);

        if (IsStaff)
        {
            Items = appointments.Select(CreateItem).ToList();
            PendingRequests = _main.Appointments.GetPending()
                .Select(CreateItem)
                .ToList();
            HasNoPendingRequests = PendingRequests.Count == 0;
            BuildStaffSchedule(Items);
            return;
        }

        Items = appointments.Select(CreateItem).ToList();
        IsEmpty = Items.Count == 0;
        var now = DateTime.Now;
        UpcomingItems = Items
            .Where(item => item.Appointment.DateTime >= now
                && item.Status is AppointmentStatus.EnAttente or AppointmentStatus.Confirme)
            .OrderBy(item => item.Appointment.DateTime)
            .ToList();
        HistoryItems = Items
            .Where(item => item.Appointment.DateTime < now
                || item.Status is AppointmentStatus.Annule or AppointmentStatus.Refuse)
            .OrderByDescending(item => item.Appointment.DateTime)
            .ToList();
        HasNoUpcoming = UpcomingItems.Count == 0;
        HasNoHistory = HistoryItems.Count == 0;
    }

    private void BuildStaffSchedule(List<AppointmentItem> dayItems)
    {
        var activeByTime = dayItems
            .Where(item => item.Status is AppointmentStatus.EnAttente or AppointmentStatus.Confirme)
            .GroupBy(item => item.Appointment.DateTime.ToString("HH:mm", CultureInfo.InvariantCulture))
            .ToDictionary(group => group.Key, group => group.ToList(), StringComparer.Ordinal);

        ScheduleSlots = Enumerable.Range(0, 18)
            .Select(index => TimeSpan.FromMinutes(8 * 60 + 30 + index * 30))
            .Select(start =>
            {
                string key = start.ToString(@"hh\:mm", CultureInfo.InvariantCulture);
                AppointmentItem? appointment = activeByTime.TryGetValue(key, out var matches)
                    ? matches[0]
                    : null;
                return new StaffScheduleSlot(
                    key,
                    start.Add(TimeSpan.FromMinutes(30))
                        .ToString(@"hh\:mm", CultureInfo.InvariantCulture),
                    appointment);
            })
            .ToList();

        var scheduledIds = ScheduleSlots
            .Where(slot => slot.Appointment is not null)
            .Select(slot => slot.Appointment!.Appointment.Id)
            .ToHashSet();
        OtherItems = dayItems
            .Where(item => item.Status is not AppointmentStatus.EnAttente
                && !scheduledIds.Contains(item.Appointment.Id))
            .ToList();
        HasNoOtherAppointments = OtherItems.Count == 0;
    }

    private AppointmentItem CreateItem(Appointment appointment)
    {
        var animal = _main.Animals.GetById(appointment.AnimalId);
        var owner = animal is null ? null : _main.Owners.GetById(animal.OwnerId);
        string title = IsStaff ? $"{animal?.Name} ({owner?.Name})" : animal?.Name ?? "";
        bool active = appointment.Status is AppointmentStatus.EnAttente or AppointmentStatus.Confirme;
        return new AppointmentItem(
            appointment,
            title,
            appointment.DateTime.ToString("dd/MM/yyyy 'à' HH:mm"),
            IsStaff && appointment.Status == AppointmentStatus.EnAttente,
            active && appointment.DateTime > DateTime.Now
                && (!IsStaff || appointment.Status == AppointmentStatus.Confirme),
            IsStaff && appointment.Status == AppointmentStatus.EnAttente);
    }

    [RelayCommand]
    private void Add()
    {
        SuccessMessage = "";
        var animals = IsStaff
            ? _main.Animals.GetAll()
            : _main.Animals.GetByOwner(_ownerId ?? -1);
        var form = new AppointmentFormViewModel(
            _main.Appointments, animals, IsStaff, SelectedDate ?? DateTime.Today, _ownerId);

        if (IsStaff)
        {
            form.Saved += Load;
            if (new AppointmentFormWindow(form).ShowDialog() == true)
            {
                if (form.Date is not null) SelectedDate = form.Date;
                Load();
            }
            return;
        }

        form.Saved += OnRequestSaved;
        RequestForm = form;
        IsRequesting = true;
    }

    private void OnRequestSaved()
    {
        IsRequesting = false;
        RequestForm = null;
        SuccessMessage = "Votre demande a été envoyée. Le centre doit la confirmer.";
        Load();
    }

    [RelayCommand]
    private void BackToList()
    {
        IsRequesting = false;
        RequestForm = null;
    }

    [RelayCommand]
    private void PreviousDay() =>
        SelectedDate = (SelectedDate ?? DateTime.Today).AddDays(-1);

    [RelayCommand]
    private void NextDay() =>
        SelectedDate = (SelectedDate ?? DateTime.Today).AddDays(1);

    [RelayCommand]
    private void Confirm(AppointmentItem item)
    {
        if (!item.CanConfirm) return;
        _main.Appointments.Confirm(item.Appointment);
        Load();
    }

    [RelayCommand]
    private void Refuse(AppointmentItem item)
    {
        if (!item.CanRefuse) return;

        var viewModel = new AppointmentRefusalViewModel();
        if (new AppointmentRefusalWindow(viewModel).ShowDialog() != true) return;
        _main.Appointments.Refuse(item.Appointment, viewModel.Reason);
        Load();
    }

    [RelayCommand]
    private void Cancel(AppointmentItem item)
    {
        if (!item.CanCancel) return;
        string message = item.Status == AppointmentStatus.EnAttente
            ? $"Annuler la demande du {item.When} ?"
            : $"Annuler le rendez-vous du {item.When} ?";
        var answer = MessageBox.Show(message, "Confirmation",
            MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (answer != MessageBoxResult.Yes) return;
        _main.Appointments.Cancel(item.Appointment);
        Load();
    }
}
