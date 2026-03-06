using Bsol.Business.Template.SharedKernel.Audit;
using IAggregateRoot = Bsol.Business.Template.SharedKernel.Interfaces.IAggregateRoot;
//using IAggregateRoot = Ardalis.SharedKernel.IAggregateRoot;


namespace Bsol.Business.Template.Core.TemplateAggregate;
public class Account : AuditableEntity, IAggregateRoot
{

    public string AccountNumber { get; set; } = null!;

    public decimal Balance { get; set; }

    public DateTime UpdatedAt { get; set; }


}
