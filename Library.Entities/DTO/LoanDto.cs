namespace Library.Entities.DTO;

public record LoanDto
{
    public int Id { get; init; }
    public int BookId { get; init; }
    public string MemberId { get; init; }
    public DateTime LoanDate { get; init; }      // Veriliş tarihi
    public DateTime ReturnDate { get; init; }    // Getirmesi gereken tarih
    public DateTime? ActualReturnDate { get; init; } // Gerçekte getirdiği tarih (null olabilir)
    public decimal PenaltyFee { get; init; }     // Eğer geç getirdiyse ceza miktarı
}