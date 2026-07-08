using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HRMS.Infrastructure.Entities;

[Index("Username", Name = "UQ__Users__536C85E434325E17", IsUnique = true)]
[Index("EmployeeId", Name = "UQ__Users__7AD04F1038A39C71", IsUnique = true)]
public partial class User
{
    [Key]
    public int UserId { get; set; }

    public int? EmployeeId { get; set; }

    [StringLength(100)]
    public string? Username { get; set; }

    [StringLength(255)]
    public string? PasswordHash { get; set; }

    // ✅ NEW FK
    public int? RoleId { get; set; }

    [ForeignKey("EmployeeId")]
    [InverseProperty("User")]
    public virtual Employee? Employee { get; set; }
}
