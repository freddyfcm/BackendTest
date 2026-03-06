using Bsol.Business.Template.Core.Interfaces.Services;
using Bsol.Business.Template.Core.TemplateAggregate;
using Bsol.Business.Template.SharedKernel.Interfaces;
using FluentResults;

namespace Bsol.Business.Template.Infrastructure.Services;
public class TransactionService : ITransactionService
{
    private readonly IRepository<Account> _repository;
    private readonly IRepository<Transaction> _transactionRepository;
    public TransactionService(IRepository<Account> repository, IRepository<Transaction> transactionRepository)
    {
        _repository = repository;
        _transactionRepository = transactionRepository;
    }



    public async Task<Result<List<Account>>> GetListAccount(CancellationToken ct)
    {
        var response = await _repository.ListAsync(ct);
        return Result.Ok(response);
    }

    public async Task<Result<List<Account>>> UpdateAccount(Account account, CancellationToken ct)
    {
        await _repository.UpdateAsync(account,ct);
        return Result.Ok();
    }
}
