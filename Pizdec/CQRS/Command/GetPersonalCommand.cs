using MyMediator.Interfaces;
using MyMediator.Types;
using Pizdec.CQRS.DTO;
using Pizdec.db;

namespace Pizdec.CQRS.Command
{
    public class GetPersonalCommand : IRequest<List<PersonalVisitorDTO>>
    {
        public required string Email { get; set; }
        public class GetPersonalCommandHandler : IRequestHandler<GetPersonalCommand, List<PersonalVisitorDTO>>
        {
            private readonly PizdecContext db;
            public GetPersonalCommandHandler(PizdecContext db)
            {
                this.db = db;
            }
            public async Task<List<PersonalVisitorDTO>> HandleAsync(GetPersonalCommand request, CancellationToken ct = default)
            {
                return db.PersonalVisitors.Where(s => s.Email == request.Email).Select(s => new PersonalVisitorDTO
                {
                    Email = s.Email,
                    ApplicationId = s.ApplicationId,
                    BirthDate = s.BirthDate,
                    FirstName = s.FirstName,
                    Id = s.Id,
                    Organization = s.Organization,
                    PassportNumber = s.PassportNumber,
                    PassportSeries = s.PassportSeries,
                    Phone = s.Phone
                }).ToList();
            }
        }
    }
}
