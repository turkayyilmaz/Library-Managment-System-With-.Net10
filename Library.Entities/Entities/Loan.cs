using System.ComponentModel.DataAnnotations.Schema;

namespace Library.Entities;

public class Loan : BaseEntity
{
    public int BookId { get; set; }
    public Book Book { get; set; }
    public string MemberId { get; set; }
    public User User { get; set; }

    public DateTime LoanDate { get; set; }      // Veriliş tarihi
    public DateTime ReturnDate { get; set; }    // Getirmesi gereken tarih
    public DateTime? ActualReturnDate { get; set; } // Gerçekte getirdiği tarih (null olabilir)

    public decimal PenaltyFee { get; set; }     // Eğer geç getirdiyse ceza miktarı
}