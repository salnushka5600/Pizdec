namespace Pizdec.CQRS.DTO
{
    public class PersonalVisitorDTO
    {
        public int Id { get; set; }

        public int ApplicationId { get; set; }

        public string FirstName { get; set; } = null!;

        public string Phone { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string? Organization { get; set; }

        public DateOnly BirthDate { get; set; }

        public string PassportSeries { get; set; } = null!;

        public string PassportNumber { get; set; } = null!;
    }
}
