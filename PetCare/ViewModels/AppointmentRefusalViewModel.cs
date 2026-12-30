using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace PetCare.ViewModels;

public partial class AppointmentRefusalViewModel : ObservableObject
{
    public event Action? Saved;

    [ObservableProperty] private string reason = "";
    [ObservableProperty] private string error = "";

    [RelayCommand]
    private void Save()
    {
        if (string.IsNullOrWhiteSpace(Reason))
        {
            Error = "Saisissez la raison du refus.";
            return;
        }

        Error = "";
        Saved?.Invoke();
    }
}
