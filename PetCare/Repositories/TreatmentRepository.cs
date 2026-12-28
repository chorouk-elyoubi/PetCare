using PetCare.Data;
using PetCare.Models;
using SQLite;

namespace PetCare.Repositories;

public class TreatmentRepository
{
    private readonly SQLiteConnection _db;

    public TreatmentRepository(DatabaseService database) => _db = database.Connection;

    public List<Treatment> GetByAnimal(int animalId) =>
        _db.Table<Treatment>().Where(t => t.AnimalId == animalId)
           .OrderByDescending(t => t.StartDate).ToList();

    // La date de fin ne peut pas précéder la date de début (RF-33)
    public static bool DatesValides(Treatment t) => t.EndDate.Date >= t.StartDate.Date;

    public void Add(Treatment treatment) => _db.Insert(treatment);

    public void Update(Treatment treatment) => _db.Update(treatment);

    public void Delete(Treatment treatment) => _db.Delete(treatment);
}
