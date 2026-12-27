using System.Windows;
using PetCare.ViewModels;

namespace PetCare.Views;

public partial class TreatmentFormWindow : Window
{
    public TreatmentFormWindow(TreatmentFormViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        Owner = Application.Current.MainWindow;
        viewModel.Saved += () => DialogResult = true;
    }
}