using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HRMS.Infrastructure.Entities;

[Table("Attendance")]
public partial class Attendance
{
    [Key]
    [Column("Attendance")]
    public int Attendance1 { get; set; }

    public int? EmployeeId { get; set; }

    public DateOnly? Date { get; set; }

    public TimeOnly? CheckInTime { get; set; }

    public TimeOnly? CheckOutTime { get; set; }

    [StringLength(20)]
    public string? Status { get; set; }

    [ForeignKey("EmployeeId")]
    [InverseProperty("Attendances")]
    public virtual Employee? Employee { get; set; }
}
