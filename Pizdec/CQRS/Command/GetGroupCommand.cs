using MyMediator.Interfaces;
using Pizdec.CQRS.DTO;
using Pizdec.db;

namespace Pizdec.CQRS.Command
{
    public class GetGroupCommand : IRequest<List<RaApplicationDTO>>
    {
        public required string Email { get; set; }
        public class GetGroupCommandHandler : IRequestHandler<GetGroupCommand, List<RaApplicationDTO>>
        {
            private readonly PizdecContext db;
            public GetGroupCommandHandler(PizdecContext db)
            {
                this.db = db;
            }
            public async Task<List<RaApplicationDTO>> HandleAsync(GetGroupCommand request, CancellationToken ct = default)
            {
                return db.PersonalVisitors.Where(s => s.Email == request.Email).Select(s => new RaApplicationDTO
                {
                    IdApplicationTypeDTO = s.Application.ApplicationTypeId,
                    IdDepartamentDTO = s.Application.DepartamentId,
                    IdStatus = s.Application.StatusId,
                    Date = s.Application.CreatedAt,
                    Reason = s.Application.RejectionReason,
                }).ToList();
            }
        }
    }
}
