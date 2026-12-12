namespace TaskForge.Domain.Shared.Audits.CreationAudit;

public interface IHasCreatedBy
{
    Guid? CreatedBy { get; set; }
}
