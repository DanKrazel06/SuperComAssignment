using System.ComponentModel.DataAnnotations;

namespace backend.DTOs;

public record TagDto(int Id, string Name);

public class CreateTagRequest
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
}
