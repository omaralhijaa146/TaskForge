namespace TaskForge.Domain.Shared.Audits.CreationAudit;

public interface IHasCreationTime
{
    DateTimeOffset CreationTime { get; set; }
}
