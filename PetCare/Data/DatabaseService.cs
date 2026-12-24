using System.IO;
using PetCare.Models;
using SQLite;

namespace PetCare.Data;

public class DatabaseService
{
    public SQLiteConnection Connection { get; }

    public DatabaseService()
    {
        // La base est dans %LocalAppData%\PetCare : elle reste après la fermeture
        string folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "PetCare");
        Directory.CreateDirectory(folder);

        Connection = new SQLiteConnection(Path.Combine(folder, "petcare.db"));

        // Crée les tables si elles n'existent pas encore
        Connection.CreateTable<User>();
        Connection.CreateTable<Owner>();
        Connection.CreateTable<Animal>();
        Connection.CreateTable<Vaccination>();
        Connection.CreateTable<Treatment>();
        Connection.CreateTable<Appointment>();
    }
}