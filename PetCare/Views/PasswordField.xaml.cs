using System.Windows;
using System.Windows.Controls;

namespace PetCare.Views;

public partial class PasswordField : UserControl
{
    public static readonly DependencyProperty PasswordProperty = DependencyProperty.Register(
        nameof(Password), typeof(string), typeof(PasswordField),
        new FrameworkPropertyMetadata("", FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnPasswordChanged));

    public string Password
    {
        get => (string)GetValue(PasswordProperty);
        set => SetValue(PasswordProperty, value);
    }

    public string Label { set => Caption.Text = value; }

    public PasswordField() => InitializeComponent();

    private static void OnPasswordChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var field = (PasswordField)d;
        var value = (string)e.NewValue;
        if (field.Hidden.Password != value) field.Hidden.Password = value;
        if (field.Visible.Text != value) field.Visible.Text = value;
    }

    private void Hidden_Changed(object sender, RoutedEventArgs e) => Password = Hidden.Password;
    private void Visible_Changed(object sender, TextChangedEventArgs e) => Password = Visible.Text;

    private void Eye_Click(object sender, RoutedEventArgs e)
    {
        bool show = Eye.IsChecked == true;
        Visible.Visibility = show ? Visibility.Visible : Visibility.Collapsed;
        Hidden.Visibility = show ? Visibility.Collapsed : Visibility.Visible;
    }
}
