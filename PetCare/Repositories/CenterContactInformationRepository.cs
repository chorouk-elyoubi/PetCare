using PetCare.Data;
using PetCare.Models;
using SQLite;

namespace PetCare.Repositories;

public class CenterContactInformationRepository
{
    private readonly SQLiteConnection _db;

    public CenterContactInformationRepository(DatabaseService database) =>
        _db = database.Connection;

    public CenterContactInformation Get() =>
        _db.Find<CenterContactInformation>(1) ?? new CenterContactInformation();

    public void Save(CenterContactInformation information)
    {
        information.Id = 1;
        if (_db.Find<CenterContactInformation>(1) is null)
            _db.Insert(information);
        else
            _db.Update(information);
    }
}
