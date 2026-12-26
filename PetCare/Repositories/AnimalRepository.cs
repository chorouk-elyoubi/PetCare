using PetCare.Data;
using PetCare.Models;
using SQLite;

namespace PetCare.Repositories;

public class AnimalRepository
{
    private readonly SQLiteConnection _db;

    public AnimalRepository(DatabaseService database) => _db = database.Connection;

    public List<Animal> GetAll() => _db.Table<Animal>().OrderBy(a => a.Name).ToList();

    public List<Animal> GetByOwner(int ownerId) =>
        _db.Table<Animal>().Where(a => a.OwnerId == ownerId).OrderBy(a => a.Name).ToList();

    public Animal? GetById(int id) => _db.Find<Animal>(id);

    // Recherche par nom + filtre : "Tous", "Chiens", "Chats", "Autres" (RF-21)
    public List<Animal> Search(string text, string filter = "Tous") => GetAll()
        .Where(a => a.Name.Contains(text.Trim(), StringComparison.OrdinalIgnoreCase))
        .Where(a => filter switch
        {
            "Chiens" => a.Species == "Chien",
            "Chats" => a.Species == "Chat",
            "Autres" => a.Species != "Chien" && a.Species != "Chat",
            _ => true
        })
        .ToList();

    public void Add(Animal animal) => _db.Insert(animal);

    public void Update(Animal animal) => _db.Update(animal);

    // Supprime l'animal et ses données liées dans une même transaction
    public void Delete(Animal animal)
    {
        _db.RunInTransaction(() =>
        {
            _db.Execute("DELETE FROM vaccinations WHERE animal_id = ?", animal.Id);
            _db.Execute("DELETE FROM treatments WHERE animal_id = ?", animal.Id);
            _db.Execute("DELETE FROM appointments WHERE animal_id = ?", animal.Id);
            _db.Delete(animal);
        });
    }
}