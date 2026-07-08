using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HRMS.Infrastructure.Entities;

public partial class Designation
{
    [Key]
    public int DesignationId { get; set; }

    [StringLength(100)]
    public string Title { get; set; } = null!;

    [InverseProperty("Designation")]
    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
