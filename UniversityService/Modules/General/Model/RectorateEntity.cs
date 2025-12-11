using System.ComponentModel.DataAnnotations;

namespace UniversityService.Modules.General.Model;

public class RectorateEntity
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    
    public string Name { get; set; } = string.Empty;
}
