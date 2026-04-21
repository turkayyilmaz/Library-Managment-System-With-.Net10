using System.ComponentModel.DataAnnotations;
namespace Library.Entities.DTO;
public abstract record BookManipulation
{
    [Required(ErrorMessage = "Kitap başlığı boş bırakılamaz.")]
    [StringLength(200, ErrorMessage = "Kitap başlığı en fazla 200 karakter olabilir.")]
    public string Title { get; init; }

    [Required(ErrorMessage = "ISBN bilgisi boş bırakılamaz.")]
    [StringLength(20, MinimumLength = 10, ErrorMessage = "ISBN 10 ile 20 karakter arasında olmalıdır.")]
    public string ISBN { get; init; }

    [Required(ErrorMessage = "Sayfa sayısı girilmelidir.")]
    [Range(1, 10000, ErrorMessage = "Sayfa sayısı 1 ile 10000 arasında olmalıdır.")]
    public int PageCount { get; init; }

    [Required(ErrorMessage = "Stok sayısı girilmelidir.")]
    [Range(0, 100000, ErrorMessage = "Stok sayısı 0 veya daha büyük olmalıdır.")]
    public int StockCount { get; init; }

    [Required(ErrorMessage = "Yazar seçilmelidir.")]
    public int AuthorId { get; init; }

    [Required(ErrorMessage = "Kategori seçilmelidir.")]
    public int CategoryId { get; init; }
}