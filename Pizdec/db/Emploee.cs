using System;
using System.Collections.Generic;

namespace Pizdec.db;

public partial class Emploee
{
    public int Id { get; set; }

    public string FullName { get; set; } = null!;

    public int DepartamentId { get; set; }

    public virtual ICollection<Application> Applications { get; set; } = new List<Application>();

    public virtual Departament Departament { get; set; } = null!;
}
