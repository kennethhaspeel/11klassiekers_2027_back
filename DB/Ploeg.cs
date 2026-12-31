namespace _11klassiekers_2027_back.DB
{
    public class Ploeg
    {
        public int Id { get; set; }
        public required string UciId { get; set; }
        public required string Naam { get; set; }
        public ICollection<Renner> Renners { get; set; } = new List<Renner>();
    }
}
