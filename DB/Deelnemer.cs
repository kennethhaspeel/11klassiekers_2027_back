namespace _11klassiekers_2027_back.DB
{
    public class Deelnemer
    {
        public int Id { get; set; }
        public string AchterNaam { get; set; } = string.Empty;
        public string VoorNaam { get; set; } = string.Empty;
        public required string Email { get; set; } = string.Empty;
        public required string PloegNaam { get; set; }
        public bool MetFoto { get; set; } = false;
        public bool Bevestigd { get; set; } = false;
        public int SchiftingUren { get; set; }
        public int SchiftingMinuten { get; set; }
        public int SchiftingSeconden { get; set; }
    }
}
