using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HRMS.Infrastructure.Entities;

public partial class Notification
{
    [Key]
    public int NotificationId { get; set; }

    public int EmployeeId { get; set; }

    [StringLength(500)]
    public string? Message { get; set; }

    public bool? IsRead { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreatedAt { get; set; }

    [ForeignKey("EmployeeId")]
    [InverseProperty("Notifications")]
    public virtual Employee Employee { get; set; } = null!;
}
