namespace Pizdec.CQRS.DTO
{
    public class RaApplicationDTO
    {
        public int IdApplicationTypeDTO { get; set; }
        public int IdDepartamentDTO { get; set; }
        public int IdStatus { get; set; }
        public DateTime Date { get; set; }
        public string? Reason { get; set; }

    }
}
