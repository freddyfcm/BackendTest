using System.Transactions;
using Ardalis.Result;
using Ardalis.SharedKernel;
using Bsol.Business.Template.Core.Interfaces.Services;
using Bsol.Business.Template.Core.TemplateAggregate.Specifications;
using Bsol.Business.Template.SharedKernel.Interfaces;

namespace Bsol.Business.Template.Core.UseCases.CaseTransaction;
public class CreateTransactionCommandHandler(SharedKernel.Interfaces.IRepository<TemplateAggregate.Transaction> _repository, ITransactionService transactionService) : ICommandHandler<CreateTransactionCommand, Result<TransactionResponseCore>>
{
    public async Task<Result<TransactionResponseCore>> Handle(CreateTransactionCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var listAcount = await transactionService.GetListAccount(cancellationToken); //;lista de cuentas
            var accountOrigenData = listAcount.Value.FirstOrDefault(x => x.AccountNumber == request.sourceAccountNumber.ToString());
            var accountDestinoData = listAcount.Value.FirstOrDefault(x => x.AccountNumber == request.destinationAccountNumber.ToString());

            if (accountOrigenData.Balance < request.amount)
            {
                return Result.NotFound("Saldo Insuficiente");
            }

            accountOrigenData.Balance = accountOrigenData.Balance - request.amount;
            accountDestinoData.Balance = accountDestinoData.Balance + request.amount;

            await transactionService.UpdateAccount(accountOrigenData, cancellationToken);
            await transactionService.UpdateAccount(accountDestinoData, cancellationToken);

            var code =  VoucherCodeGenerator.Generate( length: 16, hyphenEvery: 4, withChecksum: true);
            var resultCreate = await _repository.AddAsync(new TemplateAggregate.Transaction
            {
                SourceAccountId = request.sourceAccountNumber,
                DestinationAccountId = request.destinationAccountNumber,
                Amount = request.amount,
                VoucherCode = code
            },cancellationToken);

            var response = new TransactionResponseCore { id = resultCreate.Id, VoucherCode = code };
            
            


            if (resultCreate == null) return Result.Error("No se puedo registrar la transaccion");

            return Result.Created(response);
        }
        catch (Exception ex)
        {

            return Result.Error(ex.Message);
        }
    }



}

