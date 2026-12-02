using System.ComponentModel.DataAnnotations;

namespace ProfileValidation.Models;

public sealed class ProfileForm : IValidatableObject
{
    [Display(Name = "Аты"), Required(ErrorMessage = "Атыңызды жазыңыз."), StringLength(80)]
    public string FirstName { get; set; } = "";

    [Display(Name = "Тегі"), Required(ErrorMessage = "Тегіңізді жазыңыз."), StringLength(80)]
    public string LastName { get; set; } = "";

    [Display(Name = "Электрондық пошта"), Required(ErrorMessage = "Поштаңызды жазыңыз."), EmailAddress(ErrorMessage = "Пошта пішімі қате.")]
    public string Email { get; set; } = "";

    [Display(Name = "Жасы"), Range(14, 120, ErrorMessage = "Жас 14 пен 120 аралығында болуы керек.")]
    public int Age { get; set; }

    [Display(Name = "Құпиясөз"), Required(ErrorMessage = "Құпиясөзді енгізіңіз."), StringLength(128, MinimumLength = 8, ErrorMessage = "8–128 таңба енгізіңіз."), DataType(DataType.Password)]
    public string Password { get; set; } = "";

    [Display(Name = "Құпиясөзді растау"), Required(ErrorMessage = "Құпиясөзді қайталаңыз."), Compare(nameof(Password), ErrorMessage = "Құпиясөздер сәйкес емес."), DataType(DataType.Password)]
    public string ConfirmPassword { get; set; } = "";

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (FirstName?.Any(char.IsControl) == true)
            yield return new ValidationResult("Атыңызды бір жолға жазыңыз.", new[] { nameof(FirstName) });
    }
}

public sealed record ProfileSummary(string FirstName, string LastName, string Email, int Age);