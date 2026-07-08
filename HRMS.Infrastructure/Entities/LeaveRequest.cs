using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HRMS.Infrastructure.Entities;

public partial class LeaveRequest
{
    [Key]
    public int LeaveId { get; set; }

    public int? EmployeeId { get; set; }

    public int? LeaveTypeId { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    [StringLength(255)]
    public string? Reason { get; set; }

    [StringLength(20)]
    public string? Status { get; set; }

    public int? ApprovedBy { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("LeaveRequestApprovedByNavigations")]
    public virtual Employee? ApprovedByNavigation { get; set; }

    [ForeignKey("EmployeeId")]
    [InverseProperty("LeaveRequestEmployees")]
    public virtual Employee? Employee { get; set; }

    [ForeignKey("LeaveTypeId")]
    [InverseProperty("LeaveRequests")]
    public virtual LeaveType? LeaveType { get; set; }
}
