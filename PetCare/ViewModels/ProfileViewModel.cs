using System.Net.Mail;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PetCare.Models;

namespace PetCare.ViewModels;

public enum ProfileSection
{
    EditProfile,
    Security,
    Notifications,
    Activity,
    Help
}

public record ProfileMenuItem(ProfileSection Section, string Title, string Icon);
public record ProfileFaqItem(string Question, string Answer);

public partial class ProfileViewModel : ObservableObject
{
    private readonly MainViewModel _main;
    private readonly User _user;
    private readonly Owner? _owner;
    private readonly UserNotificationPreferences _notificationPreferences;
    private readonly CenterContactInformation _centerContact;

    public string Email => _user.Email;
    public bool IsOwner => _owner is not null;
    public bool IsStaff => _user.Role == UserRole.Personnel;
    public string Name => _owner?.Name ?? "Personnel du centre";
    public string RoleName => IsOwner ? "Propriétaire" : "Personnel";
    public string HeaderSummary => IsOwner
        ? $"{RoleName} · {AnimalCount} {(AnimalCount == 1 ? "animal" : "animaux")}"
        : RoleName;
    public string Initials => AvatarLetter;
    public string AvatarLetter
    {
        get
        {
            string value = Name.Trim();
            return value.Length == 0 ? "?" : char.ToUpperInvariant(value[0]).ToString();
        }
    }

    public int AnimalCount { get; }
    public int AppointmentCount { get; }
    public int PendingAppointmentCount { get; }
    public int UpcomingVaccinationCount { get; }
    public IReadOnlyList<ProfileMenuItem> MenuItems { get; }
    public IReadOnlyList<ProfileFaqItem> FrequentlyAskedQuestions { get; } =
    [
        new("Comment modifier mes informations ?",
            "Ouvrez « Modifier mon profil », mettez vos informations à jour puis confirmez l’enregistrement."),
        new("Où consulter le dossier de santé de mon animal ?",
            "Ouvrez l’onglet « Mes animaux », puis sélectionnez l’animal concerné."),
        new("Comment demander un rendez-vous ?",
            "Ouvrez l’onglet « Rendez-vous » et utilisez l’action de demande.")
    ];

    public string CenterAddressDisplay => DisplayOrUnspecified(_centerContact.Address);
    public string CenterHoursDisplay => DisplayOrUnspecified(_centerContact.OpeningHours);
    public string CenterPhoneDisplay => DisplayOrUnspecified(_centerContact.Phone);
    public string CenterEmailDisplay => DisplayOrUnspecified(_centerContact.Email);

    public bool IsMenuVisible => SelectedSection is null;
    public bool IsSectionVisible => SelectedSection is not null;
    public bool IsEditProfileVisible => SelectedSection == ProfileSection.EditProfile;
    public bool IsSecurityVisible => SelectedSection == ProfileSection.Security;
    public bool IsNotificationsVisible => SelectedSection == ProfileSection.Notifications;
    public bool IsActivityVisible => SelectedSection == ProfileSection.Activity;
    public bool IsHelpVisible => SelectedSection == ProfileSection.Help;
    public string SectionTitle => SelectedSection switch
    {
        ProfileSection.EditProfile => "Modifier mon profil",
        ProfileSection.Security => "Sécurité du compte",
        ProfileSection.Notifications => "Notifications",
        ProfileSection.Activity => "Mon activité",
        ProfileSection.Help => "Aide et assistance",
        _ => ""
    };

    [ObservableProperty] private ProfileSection? selectedSection;
    [ObservableProperty] private string editName = "";
    [ObservableProperty] private string editEmail = "";
    [ObservableProperty] private string editPhone = "";
    [ObservableProperty] private string editAddress = "";
    [ObservableProperty] private string editError = "";
    [ObservableProperty] private string passwordMessage = "";
    [ObservableProperty] private bool emailHealthReminders;
    [ObservableProperty] private bool emailAppointmentUpdates;
    [ObservableProperty] private string notificationMessage = "";
    [ObservableProperty] private bool isEditingCenterContact;
    [ObservableProperty] private string centerAddress = "";
    [ObservableProperty] private string centerOpeningHours = "";
    [ObservableProperty] private string centerPhone = "";
    [ObservableProperty] private string centerEmail = "";
    [ObservableProperty] private string centerContactMessage = "";

    public ProfileViewModel(MainViewModel main, User user)
    {
        _main = main;
        _user = user;
        if (user.Role == UserRole.Proprietaire)
            _owner = main.Owners.GetByEmail(user.Email);

        _notificationPreferences = main.NotificationPreferences.GetOrDefault(user.Id);
        EmailHealthReminders = _notificationPreferences.EmailHealthReminders;
        EmailAppointmentUpdates = _notificationPreferences.EmailAppointmentUpdates;
        _centerContact = main.CenterContactInformation.Get();

        var menuItems = new List<ProfileMenuItem>();
        if (_owner is not null)
            menuItems.Add(new(ProfileSection.EditProfile, "Modifier mon profil", "\uE70F"));
        menuItems.Add(new(ProfileSection.Security, "Sécurité du compte", "\uE72E"));
        menuItems.Add(new(ProfileSection.Notifications, "Notifications", "\uE7F4"));
        if (_owner is not null)
        {
            menuItems.Add(new(ProfileSection.Activity, "Mon activité", "\uE787"));
            AnimalCount = main.Owners.CountAnimals(_owner.Id);
            var appointments = main.Appointments.GetByOwner(_owner.Id);
            AppointmentCount = appointments.Count;
            PendingAppointmentCount = appointments.Count(
                appointment => appointment.Status == AppointmentStatus.EnAttente);
            UpcomingVaccinationCount = main.Vaccinations
                .GetUpcomingByOwner(_owner.Id).Count;
        }
        menuItems.Add(new(ProfileSection.Help, "Aide et assistance", "\uE897"));
        MenuItems = menuItems;
    }

    partial void OnSelectedSectionChanged(ProfileSection? value)
    {
        OnPropertyChanged(nameof(IsMenuVisible));
        OnPropertyChanged(nameof(IsSectionVisible));
        OnPropertyChanged(nameof(IsEditProfileVisible));
        OnPropertyChanged(nameof(IsSecurityVisible));
        OnPropertyChanged(nameof(IsNotificationsVisible));
        OnPropertyChanged(nameof(IsActivityVisible));
        OnPropertyChanged(nameof(IsHelpVisible));
        OnPropertyChanged(nameof(SectionTitle));
    }

    [RelayCommand]
    private void OpenSection(ProfileSection section)
    {
        if (section == ProfileSection.EditProfile)
        {
            EditName = Name;
            EditEmail = Email;
            EditPhone = _owner?.Phone ?? "";
            EditAddress = _owner?.Address ?? "";
            EditError = "";
        }
        else if (section == ProfileSection.Security)
        {
            PasswordMessage = "";
        }
        else if (section == ProfileSection.Notifications)
        {
            NotificationMessage = "";
        }

        SelectedSection = section;
    }

    [RelayCommand]
    private void BackToMenu() => SelectedSection = null;

    [RelayCommand]
    private void SaveProfile()
    {
        if (_owner is null) return;

        string normalizedEmail = EditEmail.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(EditName) || EditPhone.Count(char.IsDigit) < 10)
        {
            EditError = "Saisissez un nom et un téléphone complet.";
            return;
        }
        if (!MailAddress.TryCreate(normalizedEmail, out _))
        {
            EditError = "L’adresse e-mail n’est pas valide.";
            return;
        }
        if ((_main.Owners.GetByEmail(normalizedEmail) is { } otherOwner
                && otherOwner.Id != _owner.Id)
            || (normalizedEmail != _user.Email
                && _main.Users.GetByEmail(normalizedEmail) is not null))
        {
            EditError = "Cet e-mail est déjà utilisé.";
            return;
        }

        var answer = MessageBox.Show("Confirmer l’enregistrement de vos modifications ?",
            "Modifier mon profil", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (answer != MessageBoxResult.Yes) return;

        _owner.Name = EditName.Trim();
        _owner.Phone = EditPhone.Trim();
        _owner.Email = normalizedEmail;
        _owner.Address = EditAddress.Trim();
        _main.Owners.Update(_owner);
        _user.Email = normalizedEmail;

        OnPropertyChanged(nameof(Name));
        OnPropertyChanged(nameof(Email));
        OnPropertyChanged(nameof(AvatarLetter));
        OnPropertyChanged(nameof(Initials));
        SelectedSection = null;
    }

    [RelayCommand]
    private void SaveNotificationPreferences()
    {
        _notificationPreferences.EmailHealthReminders = EmailHealthReminders;
        _notificationPreferences.EmailAppointmentUpdates = EmailAppointmentUpdates;
        _main.NotificationPreferences.Save(_notificationPreferences);
        NotificationMessage = "Préférences enregistrées.";
    }

    public bool ChangePassword(string currentPassword, string newPassword, string confirmation)
    {
        PasswordMessage = "";
        if (string.IsNullOrEmpty(currentPassword) || string.IsNullOrEmpty(newPassword)
            || string.IsNullOrEmpty(confirmation))
        {
            PasswordMessage = "Remplissez les trois champs.";
            return false;
        }
        if (newPassword.Length < 8)
        {
            PasswordMessage = "Le nouveau mot de passe doit avoir au moins 8 caractères.";
            return false;
        }
        if (newPassword != confirmation)
        {
            PasswordMessage = "Les nouveaux mots de passe ne correspondent pas.";
            return false;
        }
        if (!_main.Users.ChangePassword(_user, currentPassword, newPassword))
        {
            PasswordMessage = "Le mot de passe actuel est incorrect.";
            return false;
        }

        PasswordMessage = "Mot de passe modifié avec succès.";
        return true;
    }

    [RelayCommand]
    private void SaveCenterContact()
    {
        string email = CenterEmail.Trim();
        if (!string.IsNullOrEmpty(email) && !MailAddress.TryCreate(email, out _))
        {
            CenterContactMessage = "L’adresse e-mail du centre n’est pas valide.";
            return;
        }

        var answer = MessageBox.Show("Confirmer l’enregistrement des coordonnées du centre ?",
            "Coordonnées du centre", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (answer != MessageBoxResult.Yes) return;

        _centerContact.Address = CenterAddress.Trim();
        _centerContact.OpeningHours = CenterOpeningHours.Trim();
        _centerContact.Phone = CenterPhone.Trim();
        _centerContact.Email = email;
        _main.CenterContactInformation.Save(_centerContact);
        IsEditingCenterContact = false;
        CenterContactMessage = "Coordonnées enregistrées.";
        OnPropertyChanged(nameof(CenterAddressDisplay));
        OnPropertyChanged(nameof(CenterHoursDisplay));
        OnPropertyChanged(nameof(CenterPhoneDisplay));
        OnPropertyChanged(nameof(CenterEmailDisplay));
    }

    [RelayCommand]
    private void EditCenterContact()
    {
        CenterAddress = _centerContact.Address;
        CenterOpeningHours = _centerContact.OpeningHours;
        CenterPhone = _centerContact.Phone;
        CenterEmail = _centerContact.Email;
        CenterContactMessage = "";
        IsEditingCenterContact = true;
    }

    [RelayCommand]
    private void CancelCenterContactEdit()
    {
        IsEditingCenterContact = false;
        CenterContactMessage = "";
    }

    [RelayCommand]
    private void Logout()
    {
        var answer = MessageBox.Show("Voulez-vous vraiment vous déconnecter ?",
            "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (answer == MessageBoxResult.Yes) _main.ShowLogin();
    }

    private static string DisplayOrUnspecified(string value) =>
        string.IsNullOrWhiteSpace(value) ? "Non renseigné" : value;
}
