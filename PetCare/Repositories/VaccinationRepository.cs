using PetCare.Data;
using PetCare.Models;
using SQLite;

namespace PetCare.Repositories;

public class VaccinationRepository
{
    private readonly SQLiteConnection _db;

    public VaccinationRepository(DatabaseService database) => _db = database.Connection;

    public List<Vaccination> GetByAnimal(int animalId) =>
        _db.Table<Vaccination>().Where(v => v.AnimalId == animalId)
           .OrderByDescending(v => v.Date).ToList();

    // Le rappel ne peut pas précéder le vaccin (RF-31)
    public static bool DatesValides(Vaccination v) => v.NextDate.Date >= v.Date.Date;

    public void Add(Vaccination vaccination) => _db.Insert(vaccination);

    public void Update(Vaccination vaccination) => _db.Update(vaccination);

    public void Delete(Vaccination vaccination) => _db.Delete(vaccination);

    // Rappels en retard ou dans les 30 jours (RF-51).
    // Seule la dernière injection de chaque vaccin compte.
    public List<Vaccination> GetReminders(int days = 30)
    {
        DateTime limit = DateTime.Today.AddDays(days);
        return _db.Table<Vaccination>().ToList()
            .GroupBy(v => (v.AnimalId, Name: v.Vaccine.Trim().ToLowerInvariant()))
            .Select(g => g.OrderByDescending(v => v.Date).First())
            .Where(v => v.NextDate.Date <= limit)
            .OrderBy(v => v.NextDate)
            .ToList();
    }

    public List<Vaccination> GetUpcomingByOwner(int ownerId)
    {
        DateTime today = DateTime.Today;
        return _db.Query<Vaccination>(
                "SELECT v.* FROM vaccinations v " +
                "JOIN animals a ON a.id = v.animal_id " +
                "WHERE a.owner_id = ?", ownerId)
            .GroupBy(v => (v.AnimalId, Name: v.Vaccine.Trim().ToLowerInvariant()))
            .Select(group => group.OrderByDescending(v => v.Date).First())
            .Where(v => v.NextDate.Date >= today)
            .OrderBy(v => v.NextDate)
            .ToList();
    }
}