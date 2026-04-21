using System.ComponentModel.DataAnnotations;

namespace Library.Entities.DTO;

public record LoanManipulation
{
    [Required(ErrorMessage = "Ödünç kitap id'si boş bırakılamaz.")]
    public int BookId { get; init; }
    public string MemberId { get; init; }
    [Required(ErrorMessage = "Ödünç kitap veriliş tarihi boş bırakılamaz.")]
    public DateTime LoanDate { get; init; }      // Veriliş tarihi
    [Required(ErrorMessage = "Ödünç kitap son getirildiği tarihi boş bırakılamaz.")]
    public DateTime ReturnDate { get; init; }    // Getirmesi gereken tarih
    public DateTime? ActualReturnDate { get; init; } // Gerçekte getirdiği tarih (null olabilir)
    public decimal PenaltyFee { get; init; }     // Eğer geç getirdiyse ceza miktarı
}