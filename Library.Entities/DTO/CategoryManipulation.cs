using System.ComponentModel.DataAnnotations;

namespace Library.Entities.DTO;

public abstract record CategoryManipulation
{
    [Required(ErrorMessage = "Kategori başlığı boş bırakılamaz.")]
    [StringLength(200, ErrorMessage = "Kategori başlığı en fazla 200 karakter olabilir.")]
    public string Name { get; init; }
}