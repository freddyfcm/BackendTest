using Ardalis.Result;
using Ardalis.SharedKernel;

namespace Bsol.Business.Template.Core.UseCases.CaseTransaction;
public record  CreateTransactionCommand(int sourceAccountNumber, int destinationAccountNumber, decimal amount) : ICommand<Result<TransactionResponseCore>>
{
}
