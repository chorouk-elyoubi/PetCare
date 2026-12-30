using CommunityToolkit.Mvvm.ComponentModel;
using PetCare.Models;
using PetCare.Repositories;
using PetCare.Services;

namespace PetCare.ViewModels;

public partial class MainViewModel : ObservableObject
{
    public UserRepository Users { get; }
    public UserNotificationPreferencesRepository NotificationPreferences { get; }
    public CenterContactInformationRepository CenterContactInformation { get; }
    public OwnerRepository Owners { get; }
    public AnimalRepository Animals { get; }
    public VaccinationRepository Vaccinations { get; }
    public EmailService Email { get; }
    public TreatmentRepository Treatments { get; }
    public AppointmentRepository Appointments { get; }

    [ObservableProperty] private object? current;

    public MainViewModel(UserRepository users,
                         UserNotificationPreferencesRepository notificationPreferences,
                         CenterContactInformationRepository centerContactInformation,
                         OwnerRepository owners,
                         AnimalRepository animals, VaccinationRepository vaccinations,

                            EmailService email, TreatmentRepository treatments, AppointmentRepository appointments)
    {
        Users = users;
        NotificationPreferences = notificationPreferences;
        CenterContactInformation = centerContactInformation;
        Owners = owners;
        Animals = animals;
        Vaccinations = vaccinations;

        Email = email;
        Treatments = treatments;
        Appointments = appointments;
        
        ShowWelcome();
    }

    public void ShowWelcome() => Current = new WelcomeViewModel(this);
    public void ShowLogin() => Current = new LoginViewModel(this);
    public void ShowRegister() => Current = new RegisterViewModel(this);
    public void ShowHome(User user) => Current = new HomeViewModel(this, user);
}
