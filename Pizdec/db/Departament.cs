using System;
using System.Collections.Generic;

namespace Pizdec.db;

public partial class Departament
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Code { get; set; } = null!;

    public virtual ICollection<Application> Applications { get; set; } = new List<Application>();

    public virtual ICollection<Emploee> Emploees { get; set; } = new List<Emploee>();
}
