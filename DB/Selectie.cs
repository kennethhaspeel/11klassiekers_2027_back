using Microsoft.EntityFrameworkCore;

namespace _11klassiekers_2027_back.DB
{
    [PrimaryKey(nameof(DeelnemerId), nameof(RennerId))]
    public class Selectie
    {
        public int DeelnemerId { get; set; }
        public Deelnemer Deelnemer { get; set; } = null!;
        public int RennerId { get; set; }
        public Renner Renner { get; set; } = null!;
        public DateTime PloegIn { get; set; }
        public DateTime PloegUit { get; set; }
    }
}
