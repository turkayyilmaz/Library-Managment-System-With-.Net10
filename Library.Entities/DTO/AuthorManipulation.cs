using System.ComponentModel.DataAnnotations;

namespace Library.Entities;

public abstract record AuthorManipulation
{
    [Required(ErrorMessage = "Yazar ismi boş bırakılamaz.")]
    [StringLength(200, ErrorMessage = "Yazar ismi en fazla 200 karakter olabilir.")]
    public string FirstName { get; init; }
    [Required(ErrorMessage = "Yazar soy ismi boş bırakılamaz.")]
    [StringLength(200, ErrorMessage = "Yazar soy ismi en fazla 200 karakter olabilir.")]
    public string LastName { get; init; }
    [Required(ErrorMessage = "Yazar biyografisi boş bırakılamaz.")]
    [StringLength(200, ErrorMessage = "Yazar biyografisi en fazla 200 karakter olabilir.")]
    public string Biography { get; init; }
}
