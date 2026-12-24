using CommunityToolkit.Mvvm.Input;

namespace PetCare.ViewModels;

public partial class WelcomeViewModel(MainViewModel main)
{
    [RelayCommand] private void Start() => main.ShowLogin();
}
