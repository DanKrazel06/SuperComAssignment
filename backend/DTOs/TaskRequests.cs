using System.ComponentModel.DataAnnotations;
using Shared.Models;

namespace backend.DTOs;

public class CreateTaskRequest
{
    [Required(ErrorMessage = "Title is required.")]
    [MaxLength(200, ErrorMessage = "Title must not exceed 200 characters.")]
    public string Title { get; set; } = string.Empty;

    [MaxLength(2000, ErrorMessage = "Description must not exceed 2000 characters.")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Due date is required.")]
    public DateTime DueDate { get; set; }

    [Required(ErrorMessage = "Priority is required.")]
    [EnumDataType(typeof(Priority), ErrorMessage = "Invalid priority value.")]
    public Priority Priority { get; set; }

    [Required(ErrorMessage = "Full name is required.")]
    [MaxLength(150, ErrorMessage = "Full name must not exceed 150 characters.")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Telephone is required.")]
    [MaxLength(30, ErrorMessage = "Telephone must not exceed 30 characters.")]
    [Phone(ErrorMessage = "Invalid telephone number.")]
    public string Telephone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [MaxLength(254, ErrorMessage = "Email must not exceed 254 characters.")]
    [EmailAddress(ErrorMessage = "Invalid email address.")]
    public string Email { get; set; } = string.Empty;

    public List<int> TagIds { get; set; } = new();
}

public class UpdateTaskRequest
{
    [Required(ErrorMessage = "Title is required.")]
    [MaxLength(200, ErrorMessage = "Title must not exceed 200 characters.")]
    public string Title { get; set; } = string.Empty;

    [MaxLength(2000, ErrorMessage = "Description must not exceed 2000 characters.")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Due date is required.")]
    public DateTime DueDate { get; set; }

    [Required(ErrorMessage = "Priority is required.")]
    [EnumDataType(typeof(Priority), ErrorMessage = "Invalid priority value.")]
    public Priority Priority { get; set; }

    [Required(ErrorMessage = "Full name is required.")]
    [MaxLength(150, ErrorMessage = "Full name must not exceed 150 characters.")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Telephone is required.")]
    [MaxLength(30, ErrorMessage = "Telephone must not exceed 30 characters.")]
    [Phone(ErrorMessage = "Invalid telephone number.")]
    public string Telephone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [MaxLength(254, ErrorMessage = "Email must not exceed 254 characters.")]
    [EmailAddress(ErrorMessage = "Invalid email address.")]
    public string Email { get; set; } = string.Empty;

    public List<int> TagIds { get; set; } = new();
}
