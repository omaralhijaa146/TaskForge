using TaskForge.Domain.Shared.Audits.CreationAudit;
using TaskForge.Domain.Shared.Audits.ModificationAudit;

namespace TaskForge.Domain.Shared.Audits;

public interface IAudited:ICreationAudited,IModificationAudited;