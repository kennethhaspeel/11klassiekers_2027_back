namespace _11klassiekers_2027_back.DB
{
    public class LoginAanvraag
    {
        public Guid Id { get; set; }
        public int DeelnemerId { get; set; }
        public required byte[] Verifier { get; set; }
        public DateTime AangemaaktOp { get; set; }
        public DateTime VerlooptOp { get; set; }
        public DateTime? GebruiktOp { get; set; }
        public int AantalPogingen { get; set; }
    }
}
