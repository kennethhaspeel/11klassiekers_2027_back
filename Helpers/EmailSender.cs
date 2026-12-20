    using Resend;

namespace _11klassiekers_2027_back.Helpers
{

    public class EmailSender
    {
        private readonly IResend _resend;

        public EmailSender(IResend resend) => _resend = resend;

        public async Task ZendBevestigAanvraag(string recipient, string code, CancellationToken cancellationToken)
        {
            var email = new EmailMessage
            {
                From = "11 Klassiekers <contact@spelmaker.be>",
                Subject = "Welkom",
                HtmlBody = $"<p>Welkom! Je verificatiecode is: {code}</p>"
            };
            email.To.Add(recipient);

            await _resend.EmailSendAsync(email, cancellationToken);
        }
    }
}
