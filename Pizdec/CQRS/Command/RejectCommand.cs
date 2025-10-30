using MyMediator.Interfaces;
using MyMediator.Types;
using Pizdec.db;

namespace Pizdec.CQRS.Command
{
    public class RejectCommand : IRequest
    {
        public required Application Application { get; set; }
        public class RejectCommandHandler : IRequestHandler<RejectCommand, Unit>
        {
            private readonly PizdecContext db;
            public RejectCommandHandler(PizdecContext db)
            {
                this.db = db;
            }
            public async Task<Unit> HandleAsync(RejectCommand request, CancellationToken ct = default)
            {
                Status status = db.Statuses.FirstOrDefault(s => s.Val == "rejected");
                request.Application.StatusId = status.Id;
                request.Application.Status = status;
                db.SaveChanges();
                return Unit.Value;
            }
        }
    }

}