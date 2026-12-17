
using System.ComponentModel.DataAnnotations;

namespace MewgenicsCatalog.Models;

public class CatEditViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введите имя")]
    [StringLength(50)]
    [Display(Name = "Имя")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Укажите класс")]
    [StringLength(50)]
    [Display(Name = "Класс")]
    public string CatClass { get; set; } = string.Empty;

    [Range(0, 100)]
    [Display(Name = "Возраст")]
    public int Age { get; set; }

    [StringLength(200)]
    [Display(Name = "Мутации")]
    public string? Mutations { get; set; }

    [StringLength(1000)]
    [Display(Name = "Описание")]
    public string? Description { get; set; }

    [Display(Name = "Фото")]
    public IFormFile? Photo { get; set; }

    // Нужно, чтобы в форме показать текущее фото
    public bool HasPhoto { get; set; }
}
