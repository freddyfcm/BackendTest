using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace Bsol.Business.Template.Api.Endpoints.Transaction;

public class TransactionRequest
{
    public const string Route = "/transactions";

    [Required]
    public int SourceAccount { get; set; }

    [Required]
    public int DestinationAccount{ get; set; }

    [Required]
    public decimal Amount { get; set; }
}
