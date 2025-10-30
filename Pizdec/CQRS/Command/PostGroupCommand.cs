using MyMediator.Interfaces;
using MyMediator.Types;
using Pizdec.CQRS.DTO;
using Pizdec.db;

namespace Pizdec.CQRS.Command
{
    public class PostGroupCommand : IRequest
    {
        public required ApplicationDTO Application { get; set; }
        public class PostGroupCommandHandler : IRequestHandler<PostGroupCommand, Unit>
        {
            private readonly PizdecContext db;
            public PostGroupCommandHandler(PizdecContext db)
            {
                this.db = db;
                ApplicationType = db.ApplicationTypes.FirstOrDefault(s => s.Val == "group");
            }
            private ApplicationType ApplicationType { get; set; }
            public async Task<Unit> HandleAsync(PostGroupCommand request, CancellationToken ct = default)
            {
                db.Applications.Add(new Application()
                {
                    ApplicantEmail = request.Application.ApplicantEmail,
                    ApplicationType = ApplicationType,
                    ApplicationTypeId = ApplicationType.Id,
                    CreatedAt = request.Application.CreatedAt,
                    DepartamentId = request.Application.DepartmentId,
                    UpdatedAt = request.Application.UpdatedAt,
                    EmploeeId = request.Application.EmployeeId,
                    EndDate = request.Application.EndDate,
                    RejectionReason = request.Application.RejectionReason,
                    StartDate = request.Application.StartDate,
                    StatusId = request.Application.StatusId
                });
                db.SaveChanges();
                return Unit.Value;
            }
        }
    }
}
