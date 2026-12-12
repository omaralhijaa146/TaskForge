using Microsoft.AspNetCore.Identity;
using TaskForge.Domain.Shared.Audits;

namespace TaskForge.Identity.Users;

public class ApplicationUser:IdentityUser<Guid>,IAudited
{
    public required string FirstName { get; set; }
    public required  string LastName { get; set; }

    public DateTimeOffset CreationTime { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTimeOffset? ModificationTime { get; set; }
    public Guid? ModifiedBy { get; set; }
    
}