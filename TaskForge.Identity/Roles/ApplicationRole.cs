using Microsoft.AspNetCore.Identity;
using TaskForge.Domain.Shared.Audits;

namespace TaskForge.Identity.Roles;

public class ApplicationRole:IdentityRole<Guid>,IAudited
{
    public DateTimeOffset CreationTime { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTimeOffset? ModificationTime { get; set; }
    public Guid? ModifiedBy { get; set; }
    
}