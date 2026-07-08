using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HRMS.Infrastructure.Entities;

public partial class PerformanceReview
{
    [Key]
    public int ReviewId { get; set; }

    public int EmployeeId { get; set; }

    public int ReviewerId { get; set; }

    public int? Rating { get; set; }

    [StringLength(500)]
    public string? Comments { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ReviewDate { get; set; }

    [ForeignKey("EmployeeId")]
    [InverseProperty("PerformanceReviewEmployees")]
    public virtual Employee Employee { get; set; } = null!;

    [ForeignKey("ReviewerId")]
    [InverseProperty("PerformanceReviewReviewers")]
    public virtual Employee Reviewer { get; set; } = null!;
}
