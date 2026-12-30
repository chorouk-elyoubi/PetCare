using System.Windows.Controls;
using System.Windows;
using PetCare.ViewModels;

namespace PetCare.Views;

public partial class ProfileView : UserControl
{
    public ProfileView() => InitializeComponent();

    private void ChangePassword_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not ProfileViewModel viewModel) return;
        if (viewModel.ChangePassword(
                CurrentPasswordBox.Password,
                NewPasswordBox.Password,
                ConfirmPasswordBox.Password))
        {
            ClearPasswordFields();
        }
    }

    private void BackToMenu_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is ProfileViewModel viewModel)
            viewModel.BackToMenuCommand.Execute(null);
        ClearPasswordFields();
    }

    private void ClearPasswordFields()
    {
        CurrentPasswordBox.Clear();
        NewPasswordBox.Clear();
        ConfirmPasswordBox.Clear();
    }
}
