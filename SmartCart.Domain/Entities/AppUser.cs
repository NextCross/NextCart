using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SmartCart.Domain.Entities.Common;

namespace SmartCart.Domain.Entities;

public class AppUser : BaseEntity
{
    public string PublicId { get; set; }
    public string AppIdentityUserId { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string? CompanyId { get; set; }

    //Navigasyon
    public AppIdentityUser AppIdentityUser { get; set; }
}
