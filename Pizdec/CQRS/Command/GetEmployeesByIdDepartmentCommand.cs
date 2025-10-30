using MyMediator.Interfaces;
using Pizdec.CQRS.DTO;
using Pizdec.db;


namespace Pizdec.CQRS.Command
{
    public class GetEmployeesByIdDepartmentCommand : IRequest<List<DepartamentDTO>>
    {
        public required int Id { get; set; }
        public class ApproveCommandHandler : IRequestHandler<GetEmployeesByIdDepartmentCommand, List<DepartamentDTO>>
        {
            private readonly PizdecContext db;
            public ApproveCommandHandler(PizdecContext db)
            {
                this.db = db;
            }
            public async Task<List<DepartamentDTO>> HandleAsync(GetEmployeesByIdDepartmentCommand request, CancellationToken ct = default)
            {
                return db.Departaments.Where(s => s.Id == request.Id).Select(s => new DepartamentDTO()
                {
                    Id = s.Id,
                    Name = s.Name,
                    Code = s.Name,
                }).ToList();

            }
        }
    }
}
