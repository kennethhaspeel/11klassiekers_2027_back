namespace _11klassiekers_2027_back.Models
{
    public class Registratie_dto
    {
        public string AchterNaam { get; set; } = string.Empty;
        public string VoorNaam { get; set; } = string.Empty;
        public required string Email { get; set; } = string.Empty;
        public required string PloegNaam { get; set; }
        public int SchiftingUren { get; set; }
        public int SchiftingMinuten { get; set; }
        public int SchiftingSeconden { get; set; }
        public required string TurnstileToken { get; set; }
    }

    public class Verificatie_dto
    {
        public required Guid AanvraagId { get; set; }
        public required string Code { get; set; }
    }
}
