using System;
using System.Collections.Generic;

namespace DBFirstLogic.Models;

public partial class Employee
{
    public int EmpId { get; set; }

    public string? EmpName { get; set; }

    public string? Email { get; set; }

    public string? Salary { get; set; }

    public string? EmpDept { get; set; }
}
