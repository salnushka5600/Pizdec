using System;
using System.Collections.Generic;

namespace Pizdec.db;

public partial class Emploee
{
    public int Id { get; set; }

    public string? FullName { get; set; }

    public int? DepartamentId { get; set; }
}
