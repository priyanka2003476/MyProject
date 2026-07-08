using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HRMS.Infrastructure.Entities;

public partial class AuditLog
{
    [Key]
    public int AuditId { get; set; }

    public int? UserId { get; set; }

    [StringLength(50)]
    public string? Action { get; set; }

    public int? RecordId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Timestamp { get; set; }
}
