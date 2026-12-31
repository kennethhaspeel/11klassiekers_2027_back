namespace _11klassiekers_2027_back.DB
{
    public class PushAbonnement
    {
        public int Id { get; set; }
        public int DeelnemerId { get; set; }
        public Deelnemer Deelnemer { get; set; } = null!;
        public required string Endpoint { get; set; }
        public required string P256dh { get; set; }
        public required string Auth { get; set; }
        public DateTime AangemaaktOp { get; set; } = DateTime.UtcNow;
    }
}
