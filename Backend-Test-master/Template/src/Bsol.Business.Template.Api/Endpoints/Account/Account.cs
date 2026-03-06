using Bsol.Business.Template.Core.UseCases.CaseAccount;
using FastEndpoints;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Bsol.Business.Template.Api.Endpoints.Account;

public class Account(IMediator _mediator) : Endpoint<AccountRequest, Results<Ok<List<AccountResponse>>, NotFound, ProblemDetails>>
{
    public override void Configure()
    {
        Version(1);
        Get(AccountRequest.Route);
        AllowAnonymous();
    }

    public override async Task<Results<Ok<List<AccountResponse>>, NotFound, ProblemDetails>> ExecuteAsync(AccountRequest request, CancellationToken ct)
    {


        var result = await _mediator.Send(new CreateAccountCommand(request.AccountNumber), ct);

        if (!result.IsSuccess)
        {


            return new ProblemDetails
            {
                Detail = result.Errors.FirstOrDefault(),
                Status = StatusCodes.Status403Forbidden
            };
        }
        var accountList = new List<AccountResponse>();
        foreach (var account in result.Value)
        {
            accountList.Add(
                new AccountResponse
                {
                    AccountNumber = account.AccountNumber,
                    Balance = account.Balance,
                    UpdatedAt = account.UpdatedAt,
                    Id = account.Id,

                }
                );
        }
        return TypedResults.Ok(accountList);

    }


}
