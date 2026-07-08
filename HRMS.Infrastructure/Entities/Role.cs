using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HRMS.Infrastructure.Entities;

[Index("RoleName", Name = "UQ__Roles__8A2B61609C52EF1D", IsUnique = true)]
public partial class Role
{
    [Key]
    public int RoleId { get; set; }
    [Required]
    [StringLength(50)]
    public string RoleName { get; set; } = null!;
}
