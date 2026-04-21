using Microsoft.AspNetCore.Identity;

namespace Library.Entities;

public class User : IdentityUser
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime RefreshTokenExpiryTime { get; set; }
    public DateTime MembershipDate { get; set; }

    // Üyenin aldığı emanet kitaplar
    public ICollection<Loan> Loans { get; set; }
}