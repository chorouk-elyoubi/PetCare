using PetCare.Data;
using PetCare.Models;
using SQLite;

namespace PetCare.Repositories;

public class UserNotificationPreferencesRepository
{
    private readonly SQLiteConnection _db;

    public UserNotificationPreferencesRepository(DatabaseService database) =>
        _db = database.Connection;

    public UserNotificationPreferences GetOrDefault(int userId) =>
        _db.Find<UserNotificationPreferences>(userId)
        ?? new UserNotificationPreferences { UserId = userId };

    public void Save(UserNotificationPreferences preferences)
    {
        if (_db.Find<UserNotificationPreferences>(preferences.UserId) is null)
            _db.Insert(preferences);
        else
            _db.Update(preferences);
    }
}
