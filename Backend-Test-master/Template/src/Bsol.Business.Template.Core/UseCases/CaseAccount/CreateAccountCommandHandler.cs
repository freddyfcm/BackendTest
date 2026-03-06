using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ardalis.Result;
using Ardalis.SharedKernel;
using Bsol.Business.Template.Core.Interfaces.Services;
using Bsol.Business.Template.Core.TemplateAggregate.Specifications;
using Bsol.Business.Template.Core.UseCases.Template;
using Bsol.Business.Template.SharedKernel.Interfaces;

namespace Bsol.Business.Template.Core.UseCases.CaseAccount;
public class CreateAccountCommandHandler(SharedKernel.Interfaces.IRepository<TemplateAggregate.Account> _repository) : ICommandHandler<CreateAccountCommand, Result<List<TemplateAggregate.Account>>>
{
    public async Task<Result<List<TemplateAggregate.Account>>> Handle(CreateAccountCommand request, CancellationToken cancellationToken)
    {
        try
        {
            //var pokemonId = request.PokemonId == 0 ? 1 : request.PokemonId;
            var spec = new GetAccountById(request.accountNumber);
            var resultQuery = await _repository.ListAsync(spec, cancellationToken);
            return resultQuery;
        }
        catch (Exception ex)
        {

            return Result.Error(ex.Message);
        }
    }
}
