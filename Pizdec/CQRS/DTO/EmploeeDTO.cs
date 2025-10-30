namespace Pizdec.CQRS.DTO
{
    public class EmploeeDTO
    {
        public int Id { get; set; }

        public string FullName { get; set; } = null!;

        public int DepartamentId { get; set; }
    }
}
