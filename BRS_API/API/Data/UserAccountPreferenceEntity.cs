using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BRS_API.Data;

[Table("UserAccountPreference")]
public class UserAccountPreferenceEntity
{
    [Key]
    public int Id { get; set; }

    public int UserAccountId { get; set; }

    [Column(TypeName = "nvarchar(250)")]
    public string? ProgramSort { get; set; }
}
