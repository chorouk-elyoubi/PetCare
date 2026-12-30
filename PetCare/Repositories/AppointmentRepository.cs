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

    public List<Appointment> GetPending() =>
        _db.Table<Appointment>()
            .Where(a => a.Status == AppointmentStatus.EnAttente)
            .OrderBy(a => a.DateTime)
            .ToList();

    // Uniquement les rendez-vous des animaux de ce propriétaire (RNF-05)
    public List<Appointment> GetByOwner(int ownerId) =>
        _db.Query<Appointment>(
            "SELECT ap.* FROM appointments ap " +
            "JOIN animals an ON an.id = ap.animal_id " +
            "WHERE an.owner_id = ? ORDER BY ap.date_time DESC", ownerId);

    // Aucun rendez-vous dans le passé (RF-41)
    public static bool DateValide(DateTime dateTime) => dateTime > DateTime.Now;

    public List<Appointment> GetActiveByDay(DateTime day) =>
        GetByDay(day)
            .Where(a => a.Status is AppointmentStatus.EnAttente or AppointmentStatus.Confirme)
            .ToList();

    public bool TryAdd(Appointment appointment, int? ownerId = null)
    {
        bool added = false;
        _db.RunInTransaction(() =>
        {
            if (ownerId is int id
                && !_db.Table<Animal>().Any(animal =>
                    animal.Id == appointment.AnimalId && animal.OwnerId == id))
                return;

            bool occupied = _db.Table<Appointment>().Any(existing =>
                existing.DateTime == appointment.DateTime
                && (existing.Status == AppointmentStatus.EnAttente
                    || existing.Status == AppointmentStatus.Confirme));
            if (occupied) return;

            _db.Insert(appointment);
            added = true;
        });
        return added;
    }

    public void Add(Appointment appointment)
    {
        if (!TryAdd(appointment))
            throw new InvalidOperationException("Ce créneau vient d’être réservé. Choisissez une autre heure.");
    }

    public void Confirm(Appointment appointment) =>
        SetStatus(appointment, AppointmentStatus.Confirme);

    public void Cancel(Appointment appointment) =>
        SetStatus(appointment, AppointmentStatus.Annule);

    public void Refuse(Appointment appointment, string reason)
    {
        _db.RunInTransaction(() =>
        {
            appointment.Status = AppointmentStatus.Refuse;
            appointment.RefusalReason = reason.Trim();
            _db.Update(appointment);
        });
    }

    // Le propriétaire annule seulement un rendez-vous à venir (RF-44)
    public static bool PeutAnnuler(Appointment a) =>
        a.DateTime > DateTime.Now && a.Status != AppointmentStatus.Annule;

    private void SetStatus(Appointment appointment, AppointmentStatus status)
    {
        appointment.Status = status;
        _db.Update(appointment);
    }
}
