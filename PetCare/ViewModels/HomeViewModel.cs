using CommunityToolkit.Mvvm.Input;
using PetCare.Models;

namespace PetCare.ViewModels;

public partial class HomeViewModel(MainViewModel main, User user)
{
    public string Title => user.Role == UserRole.Personnel ? "Espace personnel" : "Espace propriétaire";
    public string Email => user.Email;

    [RelayCommand] private void Logout() => main.ShowLogin();
}
