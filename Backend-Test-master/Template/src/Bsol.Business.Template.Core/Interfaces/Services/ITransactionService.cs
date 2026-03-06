using Bsol.Business.Template.Core.TemplateAggregate;
using FluentResults;

namespace Bsol.Business.Template.Core.Interfaces.Services;
public interface ITransactionService
{
    public Task<Result<List<Account>>> GetListAccount(CancellationToken ct);
    public  Task<Result<List<Account>>> UpdateAccount(Account account, CancellationToken ct);
}
