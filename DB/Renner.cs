namespace _11klassiekers_2027_back.DB
{
    public class Renner
    {
        public int Id { get; set; }
        public required string UciId { get; set; }
        public required string Naam { get; set; }
        public string FotoUrl { get; set; } = string.Empty;
        public Ploeg Ploeg { get; set; } = null!;
        public int PloegId { get; set; }
        public ICollection<Uitslag> Uitslagen { get; set; } = new List<Uitslag>();
    }
}
