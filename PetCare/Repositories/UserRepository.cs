using PetCare.Data;
using PetCare.Models;
using PetCare.Services;
using SQLite;

namespace PetCare.Repositories;

public class UserRepository
{
    private readonly SQLiteConnection _db;

    public UserRepository(DatabaseService database) => _db = database.Connection;

    public User? GetByEmail(string email)
    {
        string value = Normalize(email);
        return _db.Table<User>().FirstOrDefault(u => u.Email == value);
    }

    public User Create(string email, string password, UserRole role)
    {
        var (hash, salt) = PasswordHasher.Hash(password);
        var user = new User
        {
            Email = Normalize(email),
            PasswordHash = hash,
            PasswordSalt = salt,
            Role = role
        };
        _db.Insert(user);
        return user;
    }

    // Retourne null si l'e-mail ou le mot de passe est faux
    public User? Login(string email, string password)
    {
        User? user = GetByEmail(email);
        if (user is null) return null;
        return PasswordHasher.Verify(password, user.PasswordHash, user.PasswordSalt) ? user : null;
    }

    public bool ChangePassword(User user, string currentPassword, string newPassword)
    {
        if (!PasswordHasher.Verify(currentPassword, user.PasswordHash, user.PasswordSalt))
            return false;

        var (hash, salt) = PasswordHasher.Hash(newPassword);
        user.PasswordHash = hash;
        user.PasswordSalt = salt;
        _db.Update(user);
        return true;
    }

    // Compte du personnel préparé à l'avance (données de test)
    public void EnsureStaffAccount()
    {
        if (GetByEmail("personnel@petcare.ma") is null)
            Create("personnel@petcare.ma", "PetCare2026!", UserRole.Personnel);
    }

    private static string Normalize(string email) => email.Trim().ToLowerInvariant();
}