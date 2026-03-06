namespace Bsol.Business.Template.Api.Endpoints.Account;

public class AccountResponse
{
    public Guid Id { get; set; }
    public string AccountNumber { get; set; } = null!;

    public decimal Balance { get; set; }

    public DateTime UpdatedAt { get; set; }
}
