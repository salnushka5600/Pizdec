using System;
using System.Collections.Generic;

namespace Pizdec.db;

public partial class Application
{
    public int Id { get; set; }

    public string? ApplicationType { get; set; }

    public string? RejectionReason { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public int? DepartamentId { get; set; }

    public int? EmploeeId { get; set; }

    public string? ApplicantEmail { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
