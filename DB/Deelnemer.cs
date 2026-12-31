namespace _11klassiekers_2027_back.DB
{
    public class Deelnemer
    {
        public int Id { get; set; }
        public bool IsAdmin { get; set; } = false;
        public string KindeId { get; set; } = string.Empty;
        public required string AchterNaam { get; set; }
        public required string VoorNaam { get; set; }
        public required string Email { get; set; }
        public required string GenormaliseerdEmail { get; set; }
        public required string PloegNaam { get; set; }
        public bool MetFoto { get; set; } = false;
        public bool Bevestigd { get; set; } = false;
        public int SchiftingUren { get; set; }
        public int SchiftingMinuten { get; set; }
        public int SchiftingSeconden { get; set; }
        public ICollection<Selectie> Selecties { get; set; } = [];
        public ICollection<PushAbonnement> PushAbonnementen { get; set; } = [];
    }
}
