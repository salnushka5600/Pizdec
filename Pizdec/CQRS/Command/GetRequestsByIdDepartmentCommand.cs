using MyMediator.Interfaces;
using Pizdec.CQRS.DTO;
using Pizdec.db;

namespace Pizdec.CQRS.Command
{
    public class GetRequestsByIdDepartmentCommand : IRequest<List<ApplicationDTO>>
    {
        public required int IdDepartment;
        public class GetRequestsByIdDepartmentCommandHandler : IRequestHandler<GetRequestsByIdDepartmentCommand, List<ApplicationDTO>>
        {
            private readonly PizdecContext db;
            public GetRequestsByIdDepartmentCommandHandler(PizdecContext db)
            {
                this.db = db;
            }
            private ApplicationType ApplicationType { get; set; }
            public async Task<List<ApplicationDTO>> HandleAsync(GetRequestsByIdDepartmentCommand request, CancellationToken ct = default)
            {
                return db.Applications.Where(s => s.DepartamentId == request.IdDepartment).Select(s => new ApplicationDTO()
                {
                    ApplicantEmail = s.ApplicantEmail,
                    ApplicationTypeId = ApplicationType.Id,
                    CreatedAt = s.CreatedAt,
                    DepartmentId = s.DepartamentId,
                    UpdatedAt = s.UpdatedAt,
                    EmployeeId = s.EmploeeId,
                    EndDate = s.EndDate,
                    RejectionReason = s.RejectionReason,
                    StartDate = s.StartDate,
                    StatusId = s.StatusId

                }).ToList();
            }
        }
    }
}
