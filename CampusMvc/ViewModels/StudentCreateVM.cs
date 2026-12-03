using System.ComponentModel.DataAnnotations;

namespace CampusMvc.ViewModels;

public class StudentCreateVm
{
    [Required, StringLength(80)]
    public string FullName { get; set; } = "";

    [Required, EmailAddress]
    public string Email { get; set; } = "";

    [Required, StringLength(80)]
    public string Course { get; set; } = "";
    [Required, StringLength(10)]
    public string Block { get; set; } = "";
}
