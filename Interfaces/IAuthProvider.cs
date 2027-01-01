using _11klassiekers_2027_back.DB;
using _11klassiekers_2027_back.Helpers;
using _11klassiekers_2027_back.Models;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace _11klassiekers_2027_back.Interfaces
{
    public interface IAuthProvider
    {
        Task<Guid> VerwerkAanvraag(Registratie_dto registratie, CancellationToken cancellationToken);
        Task<bool> VerwerkVerificatie(Guid aanvraagId, string code, CancellationToken cancellationToken);
        Task<Guid> VerwerkLoginAanvraag(LoginAanvraag_dto Login, CancellationToken cancellationToken);
        Task<Deelnemer?> VerwerkLoginVerificatie(Guid aanvraagId, string code, CancellationToken cancellationToken);
        Task<Deelnemer> GetDeelnemerById(int deelnemerId, CancellationToken cancellationToken);
    }

    public class AuthProvider : IAuthProvider
    {
        private readonly DB_Context _db;
        private readonly EmailSender _email;
        private readonly byte[] _otpSecret;
        private readonly ICheckTurnstile _turnstile;

        public AuthProvider(DB_Context db, EmailSender email, ICheckTurnstile turnstile, IConfiguration configuration)
        {
            _db = db;
            _email = email;
            _turnstile = turnstile;


            var secret = configuration["Otp:SecretKey"] ?? throw new InvalidOperationException("OTP-sleutel ontbreekt.");

            _otpSecret = Convert.FromBase64String(secret);
        }
        public async Task<Guid> VerwerkAanvraag(Registratie_dto registratie, CancellationToken cancellationToken)
        {
            var email = registratie.Email.Trim();
            var genormaliseerdEmail = email.ToUpperInvariant();


            await _turnstile.VerifyTokenAsync(registratie.TurnstileToken, cancellationToken);

            var id = Guid.NewGuid();
            var code = OtpCode.Generate();
            var nu = DateTime.UtcNow;

            var codeAanvraag = new CodeAanvraag
            {
                Id = id,
                Email = email,
                GenormaliseerdEmail = genormaliseerdEmail,
                VoorNaam = registratie.VoorNaam.Trim(),
                AchterNaam = registratie.AchterNaam.Trim(),
                PloegNaam = registratie.PloegNaam.Trim(),
                Verifier = OtpCode.CreateVerifier(id, code, _otpSecret),
                AangemaaktOp = nu,
                VerlooptOp = nu.AddMinutes(5),
                SchiftingUren = registratie.SchiftingUren,
                SchiftingMinuten = registratie.SchiftingMinuten,
                SchiftingSeconden = registratie.SchiftingSeconden
            };
            _db.CodeAanvragen.Add(codeAanvraag);
            await _db.SaveChangesAsync(cancellationToken);
            await _email.ZendBevestigAanvraag(email, codeAanvraag.VoorNaam, id, code, cancellationToken);
            return id;
        }

        public async Task<bool> VerwerkVerificatie(Guid aanvraagId, string code, CancellationToken cancellationToken)
        {

            var maxVerificatiePogingen = 5;
            // check turnstile

            await using var transactie = await _db.Database.BeginTransactionAsync(cancellationToken);
            var aanvraag = await _db.CodeAanvragen
                .FromSqlInterpolated($"SELECT * FROM codeaanvragen WHERE id = {aanvraagId} FOR UPDATE")
                .SingleOrDefaultAsync(cancellationToken);
            var nu = DateTime.UtcNow;
            if (aanvraag == null || aanvraag.GebruiktOp != null || aanvraag.VerlooptOp < nu || aanvraag.AantalPogingen >= maxVerificatiePogingen)
            {
                return false; // Ongeldige aanvraag
            }

            aanvraag.AantalPogingen++;
            // Controleer of de code geldig is (6 cijfers)
            var GeldigeCode = code.Length == 6 && code.All(c => c >= '0' && c <= '9') && OtpCode.Verify(aanvraagId, code, _otpSecret, aanvraag.Verifier);
            if (!GeldigeCode)
            {
                await _db.SaveChangesAsync(cancellationToken);
                await transactie.CommitAsync(cancellationToken);
                return false;
            }
            aanvraag.GebruiktOp = nu;
            // controleer of gebruiker al bestaat
            var bestaandeGebruiker = await _db.Deelnemers.AnyAsync(d => d.GenormaliseerdEmail == aanvraag.GenormaliseerdEmail, cancellationToken);
            if (bestaandeGebruiker)
            {
                await _db.SaveChangesAsync(cancellationToken);
                await transactie.CommitAsync(cancellationToken);
                return false;
            }
            _db.Deelnemers.Add(new Deelnemer
            {
                Email = aanvraag.Email,
                GenormaliseerdEmail = aanvraag.GenormaliseerdEmail,
                VoorNaam = aanvraag.VoorNaam,
                AchterNaam = aanvraag.AchterNaam,
                PloegNaam = aanvraag.PloegNaam,
                MetFoto = false,
                SchiftingUren = aanvraag.SchiftingUren,
                SchiftingMinuten = aanvraag.SchiftingMinuten,
                SchiftingSeconden = aanvraag.SchiftingSeconden,
            });

            try
            {
                await _db.SaveChangesAsync(cancellationToken);
                await transactie.CommitAsync(cancellationToken);
                return true;
            }
            catch (DbUpdateException ex) when (
                ex.InnerException is PostgresException
                {
                    SqlState: PostgresErrorCodes.UniqueViolation,
                    ConstraintName: "ux_deelnemers_genormaliseerd_email"
                })
            {
                // Een gelijktijdige registratie gebruikte hetzelfde e-mailadres.
                await transactie.RollbackAsync(cancellationToken);
                return false;
            }
        }

        public async Task<Guid> VerwerkLoginAanvraag(LoginAanvraag_dto Login, CancellationToken cancellationToken)
        {

            var email = Login.Emailadres.Trim();
            var genormaliseerdEmail = email.ToUpperInvariant();
            await _turnstile.VerifyTokenAsync(Login.TurnstileToken, cancellationToken);
            var deelnemer = await _db.Deelnemers.SingleOrDefaultAsync(d => d.GenormaliseerdEmail == genormaliseerdEmail, cancellationToken);
            if (deelnemer == null || !deelnemer.Bevestigd)
            {
                return Guid.Empty; // Gebruiker bestaat niet of is niet actief
            }
            var id = Guid.NewGuid();
            var code = OtpCode.Generate();
            var nu = DateTime.UtcNow;
            var AantalAanvragen = await _db.LoginAanvragen.CountAsync(a => 
                a.DeelnemerId == deelnemer.Id && 
                a.VerlooptOp > nu &&
                a.GebruiktOp == null
                , cancellationToken);
            if(AantalAanvragen >= 5)
            {
                return Guid.Empty; // Te veel openstaande aanvragen
            }
            var codeAanvraag = new LoginAanvraag
            {
                Id = id,
                DeelnemerId = deelnemer.Id,
                Verifier = OtpCode.CreateVerifier(id, code, _otpSecret),
                AangemaaktOp = nu,
                VerlooptOp = nu.AddMinutes(15),
                AantalPogingen = 0
            };
            _db.LoginAanvragen.Add(codeAanvraag);
            await _db.SaveChangesAsync(cancellationToken);
            await _email.ZendLoginAanvraag(deelnemer.Email, deelnemer.VoorNaam, id, code, cancellationToken);
            return id;
        }

        public async Task<Deelnemer?> VerwerkLoginVerificatie(Guid aanvraagId, string code, CancellationToken cancellationToken)
        {
            var maxVerificatiePogingen = 5;
            await using var transactie = await _db.Database.BeginTransactionAsync(cancellationToken);
            var aanvraag = await _db.LoginAanvragen
                .FromSqlInterpolated($"SELECT * FROM loginaanvragen WHERE id = {aanvraagId} FOR UPDATE")
                .SingleOrDefaultAsync(cancellationToken);
            var nu = DateTime.UtcNow;
            if (aanvraag == null || aanvraag.GebruiktOp != null || aanvraag.VerlooptOp < nu || aanvraag.AantalPogingen >= maxVerificatiePogingen)
            {
                return null; // Ongeldige aanvraag
            }
            aanvraag.AantalPogingen++;
            // Controleer of de code geldig is (6 cijfers)
            var GeldigeCode = code.Length == 6 && code.All(c => c >= '0' && c <= '9') && OtpCode.Verify(aanvraagId, code, _otpSecret, aanvraag.Verifier);
            if (!GeldigeCode)
            {
                await _db.SaveChangesAsync(cancellationToken);
                await transactie.CommitAsync(cancellationToken);
                return null;
            }
            aanvraag.GebruiktOp = nu;
            await _db.SaveChangesAsync(cancellationToken);
            await transactie.CommitAsync(cancellationToken);
            return await _db.Deelnemers.SingleOrDefaultAsync(d => d.Id == aanvraag.DeelnemerId, cancellationToken);

        }

        public async Task<Deelnemer> GetDeelnemerById(int deelnemerId, CancellationToken cancellationToken)
        {
            var deelnemer = await _db.Deelnemers.SingleOrDefaultAsync(d => d.Id == deelnemerId, cancellationToken);
            if (deelnemer == null)
            {
                throw new InvalidOperationException("Deelnemer niet gevonden.");
            }
            return deelnemer;

        }
    }
}
