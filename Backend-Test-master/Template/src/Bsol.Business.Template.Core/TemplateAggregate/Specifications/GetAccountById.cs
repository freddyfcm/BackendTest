using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ardalis.Specification;

namespace Bsol.Business.Template.Core.TemplateAggregate.Specifications;
public class GetAccountById : Specification<Account>, ISingleResultSpecification<Account>
{
    public GetAccountById(string accountnumber)
    {
        Query.Where(x => x.AccountNumber == accountnumber);
    }
}
