using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HRMS.Infrastructure.Entities;

[Table("Payroll")]
public partial class Payroll
{
    [Key]
    public int PayrollId { get; set; }

    public int? EmployeeId { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal? BasicSalary { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal? Allowances { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal? Deductions { get; set; }

    [Column(TypeName = "decimal(12, 2)")]
    public decimal? NetSalary { get; set; }

    [Column("month")]
    public int? Month { get; set; }

    [Column("year")]
    public int? Year { get; set; }

    [ForeignKey("EmployeeId")]
    [InverseProperty("Payrolls")]
    public virtual Employee? Employee { get; set; }
}
