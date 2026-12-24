using SQLite;

namespace PetCare.Models;

public enum UserRole { Personnel, Proprietaire }

[Table("users")]
public class User
{
    [PrimaryKey, AutoIncrement, Column("id")]
    public int Id { get; set; }

    [Unique, Column("email")]
    public string Email { get; set; } = "";
    [Column("password_hash")]
    public string PasswordHash { get; set; } = "";
    [Column("password_salt")]
    public string PasswordSalt { get; set; } = "";
    [Column("role")]
    public UserRole Role { get; set; }
}