namespace _11klassiekers_2027_back.DB
{
    public class FinTransactie
    {
        public int Id { get; set; }
        public int DeelnemerId { get; set; }
        public required Deelnemer Deelnemer { get; set; }
        public int Bedrag { get; set; }
        public DateOnly Datum { get; set; }
        public FinTransactieType FinTransactieType { get; set; }
    }

    public enum FinTransactieType
    {
        Rekening = 1,
        Cash = 2,

    }
}
