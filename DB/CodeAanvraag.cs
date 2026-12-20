namespace _11klassiekers_2027_back.DB
{
    public class CodeAanvraag
    {
        public Guid Id { get; set; }
        
        public required string AchterNaam { get; set; }
        public required string VoorNaam { get; set; } 
        public required string Email { get; set; }
        public required string GenormaliseerdEmail { get; set; }
        public required string PloegNaam { get; set; }
        public int SchiftingUren { get; set; }
        public int SchiftingMinuten { get; set; }
        public int SchiftingSeconden { get; set; }
        public required byte[] Verifier { get; set; }

        public DateTime AangemaaktOp { get; set; } // UTC
        public DateTime VerlooptOp { get; set; }  // UTC
        public DateTime? GebruiktOp { get; set; } // UTC
        public int AantalPogingen { get; set; }
    }
}
