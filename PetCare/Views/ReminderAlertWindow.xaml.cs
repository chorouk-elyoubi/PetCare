using System.Windows;
using PetCare.ViewModels;

namespace PetCare.Views;

public partial class ReminderAlertWindow : Window
{
    public ReminderAlertWindow(List<ReminderItem> reminders)
    {
        InitializeComponent();
        DataContext = reminders;
        Subtitle.Text = reminders.Count == 1
            ? "1 vaccin à prévoir" : $"{reminders.Count} vaccins à prévoir";
        Owner = Application.Current.MainWindow;
    }
}