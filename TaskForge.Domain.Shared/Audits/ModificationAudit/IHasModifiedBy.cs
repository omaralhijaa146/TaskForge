namespace TaskForge.Domain.Shared.Audits.ModificationAudit;

public interface IHasModifiedBy
{
    Guid? ModifiedBy { get; set; }
}
