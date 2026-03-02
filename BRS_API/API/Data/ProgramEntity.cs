using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BRS_API.Data;

[Table("Program")]
public class ProgramEntity
{
    [Key]
    public int Id { get; set; }

    public int CustomerId { get; set; }

    [StringLength(20)]
    public string ProgramNumber { get; set; } = string.Empty;

    [StringLength(50)]
    public string? ProgramName { get; set; }

    public int ProgramStatusTypeId { get; set; }

    public ICollection<ProgramUserEntity> ProgramUsers { get; set; } = new List<ProgramUserEntity>();
}
