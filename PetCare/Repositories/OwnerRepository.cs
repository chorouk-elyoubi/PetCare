using PetCare.Data;
using PetCare.Models;
using PetCare.Services;
using SQLite;

namespace PetCare.Repositories;

public class OwnerRepository
{
    private readonly SQLiteConnection _db;

    public OwnerRepository(DatabaseService database) => _db = database.Connection;

    public List<Owner> GetAll() => _db.Table<Owner>().OrderBy(o => o.Name).ToList();

    public Owner? GetById(int id) => _db.Find<Owner>(id);

    public Owner? GetByEmail(string email)
    {
        string value = email.Trim().ToLowerInvariant();
        return _db.Table<Owner>().FirstOrDefault(o => o.Email == value);
    }

    // Recherche par nom ou téléphone (RF-11)
    public List<Owner> Search(string text) => GetAll()
        .Where(o => o.Name.Contains(text.Trim(), StringComparison.OrdinalIgnoreCase)
                 || o.Phone.Contains(text.Trim()))
        .ToList();

    public int CountAnimals(int ownerId) =>
        _db.Table<Animal>().Count(a => a.OwnerId == ownerId);

    public void Add(Owner owner)
    {
        Clean(owner);
        _db.Insert(owner);
    }

    public void Update(Owner owner)
    {
        Clean(owner);
        _db.RunInTransaction(() =>
        {
            string? oldEmail = GetById(owner.Id)?.Email;
            _db.Update(owner);
            // Le compte de connexion suit le nouvel e-mail
            if (oldEmail is not null && owner.Email is not null && oldEmail != owner.Email)
                _db.Execute("UPDATE users SET email = ? WHERE email = ? AND role = ?",
                    owner.Email, oldEmail, (int)UserRole.Proprietaire);
        });
    }

    public User CreateOwnerAccount(int ownerId, string email, string name, string phone, string password)
    {
        string normalizedEmail = email.Trim().ToLowerInvariant();
        User? createdUser = null;

        _db.RunInTransaction(() =>
        {
            Owner? owner = _db.Find<Owner>(ownerId);
            if (owner is null || owner.Email?.Trim().ToLowerInvariant() != normalizedEmail)
                throw new InvalidOperationException("La fiche propriétaire n’existe plus ou son adresse e-mail a changé.");
            if (_db.Table<User>().Any(user => user.Email == normalizedEmail))
                throw new InvalidOperationException("Un compte existe déjà avec cet e-mail.");

            var (hash, salt) = PasswordHasher.Hash(password);
            createdUser = new User
            {
                Email = normalizedEmail,
                PasswordHash = hash,
                PasswordSalt = salt,
                Role = UserRole.Proprietaire
            };

            owner.Name = name.Trim();
            owner.Phone = phone.Trim();
            _db.Update(owner);
            _db.Insert(createdUser);
        });

        return createdUser ?? throw new InvalidOperationException("La création du compte a échoué.");
    }

    // Supprime le propriétaire et toutes ses données liées (RF-13)
    public void Delete(Owner owner)
    {
        _db.RunInTransaction(() =>
        {
            foreach (var animal in _db.Table<Animal>().Where(a => a.OwnerId == owner.Id).ToList())
            {
                _db.Execute("DELETE FROM vaccinations WHERE animal_id = ?", animal.Id);
                _db.Execute("DELETE FROM treatments WHERE animal_id = ?", animal.Id);
                _db.Execute("DELETE FROM appointments WHERE animal_id = ?", animal.Id);
                _db.Delete(animal);
            }
            if (owner.Email is not null)
                _db.Execute("DELETE FROM users WHERE email = ? AND role = ?",
                    owner.Email, (int)UserRole.Proprietaire);
            _db.Delete(owner);
        });
    }

    private static void Clean(Owner owner) =>
        owner.Email = string.IsNullOrWhiteSpace(owner.Email)
            ? null : owner.Email.Trim().ToLowerInvariant();
}