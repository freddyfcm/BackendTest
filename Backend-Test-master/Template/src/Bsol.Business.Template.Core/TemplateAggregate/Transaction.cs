using Bsol.Business.Template.SharedKernel.Audit;
using IAggregateRoot = Bsol.Business.Template.SharedKernel.Interfaces.IAggregateRoot;

namespace Bsol.Business.Template.Core.TemplateAggregate;


public class Transaction : AuditableEntity, IAggregateRoot

{
    public int SourceAccountId { get; set; }

    public int DestinationAccountId { get; set; }

    public decimal Amount { get; set; }

    public DateTime Timestamp { get; set; }

    public string VoucherCode { get; set; } = null!;
}
