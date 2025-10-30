using MyMediator.Interfaces;
using Pizdec.CQRS.DTO;
using Pizdec.db;

namespace Pizdec.CQRS.Command
{
    public class GetIdCommand : IRequest<ApplicationDTO>
    {
        public required int Id { get; set; }
        public class GetIdCommandHandler : IRequestHandler<GetIdCommand, ApplicationDTO>
        {
            private readonly PizdecContext db;
            public GetIdCommandHandler(PizdecContext db)
            {
                this.db = db;
                ApplicationType = db.ApplicationTypes.FirstOrDefault(s => s.Val == "personal");
            }
            private ApplicationType ApplicationType { get; set; }
            public async Task<ApplicationDTO> HandleAsync(GetIdCommand request, CancellationToken ct = default)
            {
                Application application = db.Applications.FirstOrDefault(s => s.Id == request.Id);
                return new ApplicationDTO
                {
                    Id = application.Id,
                    ApplicantEmail = application.ApplicantEmail,
                    ApplicationTypeId = application.ApplicationTypeId,
                    CreatedAt = application.CreatedAt,
                    DepartmentId = application.DepartamentId,
                    EmployeeId = application.EmploeeId,
                    EndDate = application.EndDate,
                    RejectionReason = application.RejectionReason,
                    StartDate = application.StartDate,
                    StatusId = application.StatusId,
                    UpdatedAt = application.UpdatedAt
                };
            }
        }
    }

}