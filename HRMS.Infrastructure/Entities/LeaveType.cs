using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HRMS.Infrastructure.Entities;

public partial class LeaveType
{
    [Key]
    public int LeaveTypeId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Name { get; set; }

    public int? MaxDays { get; set; }

    [InverseProperty("LeaveType")]
    public virtual ICollection<LeaveRequest> LeaveRequests { get; set; } = new List<LeaveRequest>();
}
