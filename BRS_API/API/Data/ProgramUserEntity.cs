using System.ComponentModel.DataAnnotations.Schema;

namespace BRS_API.Data;

[Table("ProgramUser")]
public class ProgramUserEntity
{
    public int ProgramId { get; set; }
    public int UserAccountId { get; set; }

    [Column(TypeName = "nvarchar(20)")]
    public string Role { get; set; } = string.Empty;

    [Column(TypeName = "nvarchar(500)")]
    public string Permissions { get; set; } = string.Empty;

    public bool Active { get; set; }

    public ProgramEntity Program { get; set; } = null!;
}
