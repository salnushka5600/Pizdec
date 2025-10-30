using System;
using System.Collections.Generic;

namespace Pizdec.db;

public partial class ApplicationType
{
    public int Id { get; set; }

    public string Val { get; set; } = null!;

    public virtual ICollection<Application> Applications { get; set; } = new List<Application>();
}
