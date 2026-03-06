using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace Bsol.Business.Template.Api.Endpoints.Account;

public class AccountRequest
{
    public const string Route = "/account/{AccountNumber}";

    [FromRoute]
    public string AccountNumber { get; set; }
    
}
