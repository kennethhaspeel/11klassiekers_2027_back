namespace _11klassiekers_2027_back.DB
{
    public class Uitslag
    {
        public int Id { get; set; }
        public int RennerId { get; set; }
        public required Renner Renner { get; set; }
        public int WedstrijdId { get; set; }
        public required Wedstrijd Wedstrijd { get; set; }
        public int Positie { get; set; }
    }
}
