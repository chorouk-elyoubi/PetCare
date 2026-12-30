using SQLite;

namespace PetCare.Models;

[Table("center_contact_information")]
public class CenterContactInformation
{
    [PrimaryKey, Column("id")]
    public int Id { get; set; } = 1;

    [Column("address")]
    public string Address { get; set; } = "";

    [Column("opening_hours")]
    public string OpeningHours { get; set; } = "";

    [Column("phone")]
    public string Phone { get; set; } = "";

    [Column("email")]
    public string Email { get; set; } = "";
}
