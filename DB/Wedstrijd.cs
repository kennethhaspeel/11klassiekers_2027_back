namespace _11klassiekers_2027_back.DB
{
    public class Wedstrijd
    {
        public int Id { get; set; }
        public required string Benaming { get; set; }
        public DateOnly Datum { get; set; }
        public bool Afgesloten { get; set; } = false;
        public ICollection<Uitslag> Uitslagen { get; set; } = new List<Uitslag>();
    }
}
