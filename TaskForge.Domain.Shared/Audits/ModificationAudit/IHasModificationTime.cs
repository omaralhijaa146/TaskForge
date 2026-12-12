namespace TaskForge.Domain.Shared.Audits.ModificationAudit;

public interface IHasModificationTime
{
    DateTimeOffset? ModificationTime { get; set; }
}
