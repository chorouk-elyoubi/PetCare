using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PetCare.Models;
using PetCare.Services;

namespace PetCare.ViewModels;

public partial class RegisterViewModel : ObservableObject
{
    private const int MaximumAttempts = 5;
    private static readonly TimeSpan CodeLifetime = TimeSpan.FromMinutes(10);
    private static readonly TimeSpan ResendDelay = TimeSpan.FromSeconds(60);
    private readonly DispatcherTimer _resendTimer = new() { Interval = TimeSpan.FromSeconds(1) };
    private int? _pendingOwnerId;
    private string? _pendingEmail;
    private string _sentCode = "";
    private DateTimeOffset _sentAt;
    private DateTimeOffset _resendAt;
    private int _attempts;
    private readonly MainViewModel _main;

    [ObservableProperty] private string name = "";
    [ObservableProperty] private string phone = "";
    [ObservableProperty] private string email = "";
    [ObservableProperty] private string password = "";
    [ObservableProperty] private string confirm = "";
    [ObservableProperty] private string error = "";
    [ObservableProperty] private string verificationCode = "";
    [ObservableProperty] private string resendStatus = "";
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanResend))]
    [NotifyPropertyChangedFor(nameof(VerificationInstructions))]
    [NotifyPropertyChangedFor(nameof(IsRegistrationStep))]
    private bool isVerificationStep;
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanResend))]
    [NotifyPropertyChangedFor(nameof(CanSubmit))]
    private bool isBusy;
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanResend))]
    private bool isResendAvailable;

    public bool CanResend => IsVerificationStep && IsResendAvailable && !IsBusy;
    public bool CanSubmit => !IsBusy;
    public bool IsRegistrationStep => !IsVerificationStep;
    public string VerificationInstructions => $"Un code à 6 chiffres a été envoyé à {_pendingEmail}.";

    public RegisterViewModel(MainViewModel main)
    {
        _main = main;
        _resendTimer.Tick += (_, _) => UpdateResendAvailability();
    }

    [RelayCommand]
    private async Task SignUpAsync()
    {
        if (IsBusy || IsVerificationStep) return;

        Error = Validate();
        if (Error.Length > 0) return;

        string normalizedEmail = Email.Trim().ToLowerInvariant();
        Owner? owner = _main.Owners.GetByEmail(normalizedEmail);
        if (owner is null)
        {
            Error = "E-mail inconnu : contactez le centre pour l’enregistrer.";
            return;
        }

        _pendingOwnerId = owner.Id;
        _pendingEmail = normalizedEmail;
        await SendCodeAsync();
    }

    [RelayCommand]
    private async Task VerifyCodeAsync()
    {
        if (IsBusy) return;
        if (_pendingOwnerId is null || _pendingEmail is null)
        {
            Error = "La vérification a expiré. Recommencez l’inscription.";
            return;
        }
        if (VerificationCode.Length != 6 || VerificationCode.Any(character => character < '0' || character > '9'))
        {
            Error = "Saisissez le code à 6 chiffres reçu par e-mail.";
            return;
        }
        if (DateTimeOffset.UtcNow - _sentAt >= CodeLifetime)
        {
            Error = "Ce code a expiré. Demandez-en un nouveau.";
            return;
        }
        if (_attempts >= MaximumAttempts)
        {
            Error = "Le nombre maximum d’essais est atteint. Demandez un nouveau code après le délai indiqué.";
            return;
        }

        byte[] entered = Encoding.UTF8.GetBytes(VerificationCode);
        byte[] expected = Encoding.UTF8.GetBytes(_sentCode);
        if (!CryptographicOperations.FixedTimeEquals(entered, expected))
        {
            _attempts++;
            Error = _attempts >= MaximumAttempts
                ? "Code incorrect. Le nombre maximum d’essais est atteint ; demandez un nouveau code après le délai indiqué."
                : $"Code incorrect. Il vous reste {MaximumAttempts - _attempts} essais.";
            return;
        }

        Owner? owner = _main.Owners.GetById(_pendingOwnerId.Value);
        if (owner is null || owner.Email?.Trim().ToLowerInvariant() != _pendingEmail)
        {
            Error = "La fiche propriétaire n’existe plus ou son adresse e-mail a changé.";
            return;
        }
        if (_main.Users.GetByEmail(_pendingEmail) is not null)
        {
            Error = "Un compte existe déjà avec cet e-mail.";
            return;
        }

        try
        {
            User user = _main.Owners.CreateOwnerAccount(
                owner.Id, _pendingEmail, Name, Phone, Password);
            _resendTimer.Stop();
            _main.ShowHome(user);
        }
        catch (InvalidOperationException exception)
        {
            Error = exception.Message;
        }
    }

    [RelayCommand]
    private async Task ResendCodeAsync()
    {
        if (!CanResend || _pendingEmail is null) return;
        await SendCodeAsync();
    }

    private async Task SendCodeAsync()
    {
        IsBusy = true;
        Error = "";
        string code = RandomNumberGenerator.GetInt32(1_000_000).ToString("D6");

        try
        {
            await _main.Email.SendAsync(
                _pendingEmail!,
                "Votre code de vérification PetCare",
                $"Votre code de vérification PetCare est : {code}\n\nIl est valable pendant 10 minutes. Si vous n’êtes pas à l’origine de cette demande, ignorez cet e-mail.");

            _sentCode = code;
            _sentAt = DateTimeOffset.UtcNow;
            _attempts = 0;
            VerificationCode = "";
            IsVerificationStep = true;
            _resendAt = DateTimeOffset.UtcNow.Add(ResendDelay);
            IsResendAvailable = false;
            ResendStatus = "Vous pourrez demander un autre code dans 60 secondes.";
            _resendTimer.Start();
        }
        catch (EmailConfigurationException exception)
        {
            Error = exception.Message;
        }
        catch (EmailDeliveryException exception)
        {
            Error = exception.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void UpdateResendAvailability()
    {
        TimeSpan remaining = _resendAt - DateTimeOffset.UtcNow;
        if (remaining <= TimeSpan.Zero)
        {
            IsResendAvailable = true;
            ResendStatus = "Vous pouvez demander un nouveau code.";
            _resendTimer.Stop();
            return;
        }

        ResendStatus = $"Vous pourrez demander un autre code dans {(int)Math.Ceiling(remaining.TotalSeconds)} secondes.";
    }

    private string Validate()
    {
        if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Phone) || string.IsNullOrWhiteSpace(Email))
            return "Remplissez tous les champs.";
        if (Phone.Count(char.IsDigit) < 10) return "Le numéro de téléphone est incomplet.";
        if (!MailAddress.TryCreate(Email.Trim(), out _)) return "L’adresse e-mail n’est pas valide.";
        if (Password.Length < 8) return "Le mot de passe doit avoir au moins 8 caractères.";
        if (Password != Confirm) return "Les deux mots de passe sont différents.";
        if (_main.Users.GetByEmail(Email) is not null) return "Un compte existe déjà avec cet e-mail.";
        if (_main.Owners.GetByEmail(Email) is null) return "E-mail inconnu : contactez le centre pour l’enregistrer.";
        return "";
    }

    [RelayCommand]
    private void Back()
    {
        _resendTimer.Stop();
        _main.ShowLogin();
    }
}
