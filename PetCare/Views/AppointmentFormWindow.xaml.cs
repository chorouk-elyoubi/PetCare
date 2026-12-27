using System.Windows;
using PetCare.ViewModels;

namespace PetCare.Views;

public partial class AppointmentFormWindow : Window
{
    public AppointmentFormWindow(AppointmentFormViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        Owner = Application.Current.MainWindow;
        viewModel.Saved += () => DialogResult = true;
    }
}