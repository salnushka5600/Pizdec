using MyMediator.Interfaces;
using Pizdec.CQRS.DTO;
using Pizdec.db;

namespace Pizdec.CQRS.Command
{
    public class GetDepartmentsCommand : IRequest<List<DepartamentDTO>>
    {
        public class GetDepartmentsCommandHandler : IRequestHandler<GetDepartmentsCommand, List<DepartamentDTO>>
        {
            private readonly PizdecContext db;
            public GetDepartmentsCommandHandler(PizdecContext db)
            {
                this.db = db;
            }
            public async Task<List<DepartamentDTO>> HandleAsync(GetDepartmentsCommand request, CancellationToken ct = default)
            {
                return db.Departaments.Select(s => new DepartamentDTO()
                {
                    Id = s.Id,
                    Name = s.Name,
                    Code = s.Name,
                }).ToList();
            }
        }
    }
}
