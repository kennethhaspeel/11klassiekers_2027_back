using Microsoft.EntityFrameworkCore;

namespace _11klassiekers_2027_back.DB
{

    public class Selectie
    {
        public int Id { get; set; }
        public int DeelnemerId { get; set; }
        public Deelnemer Deelnemer { get; set; } = null!;
        public int RennerId { get; set; }
        public Renner Renner { get; set; } = null!;
        public DateOnly PloegIn { get; set; }
        public DateOnly? PloegUit { get; set; }
    }
}
