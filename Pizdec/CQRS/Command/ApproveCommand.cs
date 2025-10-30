using MyMediator.Interfaces;
using MyMediator.Types;
using Pizdec.db;

namespace Pizdec.CQRS.Command
{
    public class ApproveCommand : IRequest
    {
        public required Application Application { get; set; }
        public class ApproveCommandHandler : IRequestHandler<ApproveCommand, Unit>
        {
            private readonly PizdecContext db;
            public ApproveCommandHandler(PizdecContext db)
            {
                this.db = db;
            }
            public async Task<Unit> HandleAsync(ApproveCommand request, CancellationToken ct = default)
            {
                Status status = db.Statuses.FirstOrDefault(s => s.Val == "approved");
                request.Application.StatusId = status.Id;
                request.Application.Status = status;
                db.SaveChanges();
                return Unit.Value;
            }
        }
    }
}
