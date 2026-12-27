using PetCare.Data;
using PetCare.Models;
using SQLite;

namespace PetCare.Repositories;

public class AppointmentRepository
{
    private readonly SQLiteConnection _db;

    public AppointmentRepository(DatabaseService database) => _db = database.Connection;

    // Rendez-vous du jour choisi dans le calendrier (RF-40)
    public List<Appointment> GetByDay(DateTime day)
    {
        DateTime start = day.Date;
        DateTime end = start.AddDays(1);
        return _db.Table<Appointment>()
            .Where(a => a.DateTime >= start && a.DateTime < end)
            .OrderBy(a => a.DateTime).ToList();
    }

    public List<Appointment> GetByAnimal(int animalId) =>
        _db.Table<Appointment>().Where(a => a.AnimalId == animalId)
           .OrderByDescending(a => a.DateTime).ToList();

    // Uniquement les rendez-vous des animaux de ce propriétaire (RNF-05)
    public List<Appointment> GetByOwner(int ownerId) =>
        _db.Query<Appointment>(
            "SELECT ap.* FROM appointments ap " +
            "JOIN animals an ON an.id = ap.animal_id " +
            "WHERE an.owner_id = ? ORDER BY ap.date_time DESC", ownerId);

    // Aucun rendez-vous dans le passé (RF-41)
    public static bool DateValide(DateTime dateTime) => dateTime > DateTime.Now;

    public void Add(Appointment appointment) => _db.Insert(appointment);

    public void Confirm(Appointment appointment) =>
        SetStatus(appointment, AppointmentStatus.Confirme);

    // Annuler change le statut : le rendez-vous reste dans l'historique
    public void Cancel(Appointment appointment) =>
        SetStatus(appointment, AppointmentStatus.Annule);

    // Le propriétaire annule seulement un rendez-vous à venir (RF-44)
    public static bool PeutAnnuler(Appointment a) =>
        a.DateTime > DateTime.Now && a.Status != AppointmentStatus.Annule;

    private void SetStatus(Appointment appointment, AppointmentStatus status)
    {
        appointment.Status = status;
        _db.Update(appointment);
    }
}
