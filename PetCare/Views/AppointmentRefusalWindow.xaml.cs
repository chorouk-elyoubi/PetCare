using System.Windows;
using PetCare.ViewModels;

namespace PetCare.Views;

public partial class AppointmentRefusalWindow : Window
{
    public AppointmentRefusalWindow(AppointmentRefusalViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        Owner = Application.Current.MainWindow;
        viewModel.Saved += () => DialogResult = true;
    }
}
