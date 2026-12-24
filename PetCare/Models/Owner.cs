using SQLite;

namespace PetCare.Models;

[Table("owners")]
public class Owner
{
    [PrimaryKey, AutoIncrement, Column("id")]
    public int Id { get; set; }

    [Column("name")]
    public string Name { get; set; } = "";
    [Column("phone")]
    public string Phone { get; set; } = "";
    [Unique, Column("email")]
    public string? Email { get; set; }
    [Column("address")]
    public string Address { get; set; } = "";
}