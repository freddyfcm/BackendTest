
//using Bsol.Business.Template.Api.Endpoints.Template;
using Bsol.Business.Template.Core.UseCases.CaseTransaction;
using FastEndpoints;


using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Bsol.Business.Template.Api.Endpoints.Transaction;

public class Transaction(IMediator _mediator) : Endpoint<TransactionRequest, Results<Ok<TransactionResponse>, NotFound, ProblemDetails>>
{
    public override void Configure()
    {
        Version(1);
        Post(TransactionRequest.Route);
        AllowAnonymous();
    }

    public override async Task<Results<Ok<TransactionResponse>, NotFound, ProblemDetails>> ExecuteAsync(TransactionRequest request, CancellationToken ct)
    {



        var result = await _mediator.Send(new CreateTransactionCommand(request.SourceAccount, request.DestinationAccount, request.Amount), ct);

        if (!result.IsSuccess)
        {

            return new ProblemDetails
            {
                Detail = result.Errors.FirstOrDefault(),
                Status = StatusCodes.Status403Forbidden,
                
            };
        }
        return TypedResults.Ok(new TransactionResponse { TransactionId = result.Value.id, VoucherCode= result.Value.VoucherCode});


    }


}
