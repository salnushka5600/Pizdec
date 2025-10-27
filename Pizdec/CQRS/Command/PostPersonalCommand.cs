using MyMediator.Interfaces;
using MyMediator.Types;
using Pizdec.CQRS.DTO;
using Pizdec.db;

namespace Pizdec.CQRS.Command
{
    public class PostPersonalCommand
    {
        public int Aplication_Id { get; set; }

        public class PostPersonalCommandHandler : IRequestHandler<PostPersonalCommand, IEnumerable<Apli>>
        {
            private readonly Pizdec db;

            public PostPersonalCommandHandler(Pizdec db)
            {
                this.db = db;
            }
        }
    }
}
