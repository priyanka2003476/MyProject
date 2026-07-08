using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HRMS.Infrastructure.Entities;

public partial class EmployeeDocument
{
    [Key]
    public int DocumentId { get; set; }

    public int EmployeeId { get; set; }

    [StringLength(100)]
    public string? DocumentName { get; set; }

    [StringLength(255)]
    public string? FilePath { get; set; }
}
