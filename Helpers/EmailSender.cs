    using Resend;

namespace _11klassiekers_2027_back.Helpers
{

    public class EmailSender
    {
        private readonly IResend _resend;
        private readonly string _basisUrl;

        public EmailSender(IResend resend, IConfiguration configuration)
        {
            _resend = resend;
            _basisUrl = configuration["App:BaseUrl"]?.TrimEnd('/')
                ?? throw new InvalidOperationException("App:BaseUrl ontbreekt.");
        }

        public async Task ZendBevestigAanvraag(string recipient, string voorNaam, Guid aanvraagId, string code, CancellationToken cancellationToken)
        {
            // De code staat na '#', zodat ze niet in serverlogs terechtkomt.
            var link = $"{_basisUrl}/Auth/BevestigInschrijving?aanvraag={aanvraagId}#code={code}";
            var email = new EmailMessage
            {
                From = "11 Klassiekers <contact@spelmaker.be>",
                Template = new EmailMessageTemplate
                {
                    TemplateId = "bevestig-inschrijving",
                    Variables = new Dictionary<string, object>
                    {
                        // Gebruikersinvoer: geen HTML in de mail toelaten.
                        ["VOORNAAM"] = voorNaam.Replace("<", "").Replace(">", ""),
                        ["LINK"] = link,
                        ["CODE"] = code
                    }
                }
            };
            email.To.Add(recipient);

            await _resend.EmailSendAsync(email, cancellationToken);
        }
        public async Task ZendLoginAanvraag(string recipient, string voorNaam, Guid aanvraagId, string code, CancellationToken cancellationToken)
        {
            // De code staat na '#', zodat ze niet in serverlogs terechtkomt.
            var link = $"{_basisUrl}/Auth/LoginBevestiging?aanvraag={aanvraagId}#code={code}";
            var email = new EmailMessage
            {
                From = "11 Klassiekers <contact@spelmaker.be>",
                Template = new EmailMessageTemplate
                {
                    TemplateId = "loginaanvraag",
                    Variables = new Dictionary<string, object>
                    {
                        // Gebruikersinvoer: geen HTML in de mail toelaten.
                        ["VOORNAAM"] = voorNaam.Replace("<", "").Replace(">", ""),
                        ["LINK"] = link,
                        ["CODE"] = code
                    }
                }
            };
            email.To.Add(recipient);

            await _resend.EmailSendAsync(email, cancellationToken);
        }
    }
}
