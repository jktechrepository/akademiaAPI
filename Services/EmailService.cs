using akademiaAPI.Services.Repositories;
using System.Net;
using System.Net.Mail;

namespace akademiaAPI.Services
{
    /// <summary>
    /// Service d'envoi d'emails via SMTP (Gmail)
    /// </summary>
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailService> _logger;
        private readonly string _smtpServer;
        private readonly int _smtpPort;
        private readonly string _senderEmail;
        private readonly string _senderPassword;
        private readonly string _senderName;

        public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
        {
            _configuration = configuration;
            _logger = logger;

            // Récupérer les paramètres SMTP depuis appsettings.json
            _smtpServer = _configuration["EmailSettings:SmtpServer"] ?? "smtp.gmail.com";
            _smtpPort = int.Parse(_configuration["EmailSettings:Port"] ?? "587");
            _senderEmail = _configuration["EmailSettings:SenderEmail"] ?? "";
            _senderPassword = _configuration["EmailSettings:Password"] ?? "";
            _senderName = _configuration["EmailSettings:SenderName"] ?? "Akademia";
        }

        /// <summary>
        /// Envoie un email de bienvenue avec les identifiants de connexion
        /// </summary>
        public async Task<bool> SendWelcomeEmailAsync(
            string email,
            string nomComplet,
            string defaultUsername,
            string telephone,
            string motDePasseParDefaut,
            string role,
            string nomUniversite)
        {
            try
            {
                // Vérifier que l'email est fourni
                if (string.IsNullOrWhiteSpace(email))
                {
                    _logger.LogWarning("⚠️ Email non fourni. Envoi d'email ignoré.");
                    return false;
                }

                _logger.LogInformation($"📧 Préparation de l'email de bienvenue pour {email}...");

                // Créer le sujet
                string subject = $"Bienvenue sur Akademia - Vos identifiants de connexion";

                // Créer le contenu HTML
                string htmlBody = CreateWelcomeEmailTemplate(
                    nomComplet, 
                    email, 
                    defaultUsername, 
                    telephone, 
                    motDePasseParDefaut, 
                    role, 
                    nomUniversite);

                // Créer le contenu texte brut (fallback)
                string plainTextBody = CreatePlainTextWelcomeEmail(
                    nomComplet, 
                    email, 
                    defaultUsername, 
                    telephone, 
                    motDePasseParDefaut, 
                    role, 
                    nomUniversite);

                // Envoyer l'email
                bool success = await SendEmailAsync(email, nomComplet, subject, plainTextBody, htmlBody);

                if (success)
                {
                    _logger.LogInformation($"✅ Email de bienvenue envoyé avec succès à {email}");
                }
                else
                {
                    _logger.LogWarning($"⚠️ Échec de l'envoi de l'email à {email}");
                }

                return success;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"❌ Erreur lors de l'envoi de l'email de bienvenue à {email}");
                return false;
            }
        }

        /// <summary>
        /// Envoie un email de réinitialisation de mot de passe
        /// </summary>
        public async Task<bool> SendPasswordResetEmailAsync(string email, string nomComplet, string resetToken)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email))
                {
                    _logger.LogWarning("⚠️ Email non fourni. Envoi d'email ignoré.");
                    return false;
                }

                _logger.LogInformation($"📧 Préparation de l'email de réinitialisation pour {email}...");

                string subject = "Akademia - Réinitialisation de votre mot de passe";
                string htmlBody = CreatePasswordResetEmailTemplate(nomComplet, resetToken);
                string plainTextBody = $"Bonjour {nomComplet},\n\nVotre code de réinitialisation : {resetToken}\n\nCordialement,\nL'équipe Akademia";

                bool success = await SendEmailAsync(email, nomComplet, subject, plainTextBody, htmlBody);

                if (success)
                {
                    _logger.LogInformation($"✅ Email de réinitialisation envoyé avec succès à {email}");
                }

                return success;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"❌ Erreur lors de l'envoi de l'email de réinitialisation à {email}");
                return false;
            }
        }

        /// <summary>
        /// Méthode générique d'envoi d'email via SMTP
        /// </summary>
        private async Task<bool> SendEmailAsync(
            string toEmail, 
            string toName, 
            string subject, 
            string plainTextBody, 
            string htmlBody)
        {
            try
            {
                using (var smtpClient = new SmtpClient(_smtpServer, _smtpPort))
                {
                    smtpClient.EnableSsl = true;
                    smtpClient.UseDefaultCredentials = false;
                    smtpClient.Credentials = new NetworkCredential(_senderEmail, _senderPassword);
                    smtpClient.Timeout = 30000; // 30 secondes

                    using (var mailMessage = new MailMessage())
                    {
                        mailMessage.From = new MailAddress(_senderEmail, _senderName);
                        mailMessage.To.Add(new MailAddress(toEmail, toName));
                        mailMessage.Subject = subject;
                        
                        // Forcer l'affichage HTML uniquement (pas de version texte brut)
                        mailMessage.Body = htmlBody;
                        mailMessage.IsBodyHtml = true;
                        mailMessage.BodyEncoding = System.Text.Encoding.UTF8;
                        mailMessage.Priority = MailPriority.Normal;

                        await smtpClient.SendMailAsync(mailMessage);
                        return true;
                    }
                }
            }
            catch (SmtpException smtpEx)
            {
                _logger.LogError(smtpEx, $"❌ Erreur SMTP lors de l'envoi à {toEmail}: {smtpEx.Message}");
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"❌ Erreur générale lors de l'envoi à {toEmail}: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Crée le template HTML pour l'email de bienvenue
        /// </summary>
        private string CreateWelcomeEmailTemplate(
            string nomComplet,
            string email,
            string defaultUsername,
            string telephone,
            string motDePasseParDefaut,
            string role,
            string nomUniversite)
        {
            return $@"
<!DOCTYPE html>
<html lang='fr'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>Bienvenue sur Akademia</title>
    <style>
        body {{
            font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, 'Helvetica Neue', Arial, sans-serif;
            background-color: #F8F8F8;
            margin: 0;
            padding: 0;
            color: #232f3e;
        }}
        .email-wrapper {{
            max-width: 600px;
            margin: 0 auto;
            background-color: #F8F8F8;
        }}
        .header {{
            background-color: #232F3E;
            padding: 30px 40px;
            text-align: center;
        }}
        .logo {{
            color: #ffffff;
            font-size: 28px;
            font-weight: 600;
            letter-spacing: 1px;
            margin: 0;
        }}
        .content {{
            padding: 40px;
            background-color: #F8F8F8;
            color: #232f3e;
            line-height: 1.6;
        }}
        .message {{
            font-size: 15px;
            color: #232f3e;
            margin-bottom: 20px;
            line-height: 1.7;
        }}
        .benefits-list {{
            margin: 20px 0 30px 0;
            padding-left: 0;
            list-style: none;
        }}
        .benefits-list li {{
            font-size: 15px;
            color: #232f3e;
            margin-bottom: 12px;
            padding-left: 20px;
            position: relative;
        }}
        .benefits-list li:before {{
            content: '•';
            position: absolute;
            left: 0;
            color: #232f3e;
            font-weight: bold;
        }}
        .benefits-list li a {{
            color: #0066cc;
            text-decoration: underline;
        }}
        .credentials-section {{
            background-color: #ffffff;
            border: 1px solid #e0e0e0;
            border-radius: 4px;
            padding: 25px;
            margin: 30px 0;
        }}
        .section-title {{
            font-size: 16px;
            font-weight: 600;
            color: #232f3e;
            margin-bottom: 20px;
        }}
        .credential-item {{
            margin-bottom: 15px;
        }}
        .credential-label {{
            font-size: 14px;
            color: #545b64;
            margin-bottom: 5px;
            display: block;
        }}
        .credential-value {{
            font-size: 18px;
            font-weight: 600;
            color: #232f3e;
            font-family: 'Courier New', monospace;
            background-color: #f8f9fa;
            padding: 12px 16px;
            border-radius: 4px;
            display: inline-block;
            letter-spacing: 0.5px;
        }}
        .password-value {{
            font-size: 32px;
            font-weight: 700;
            color: #232f3e;
            font-family: 'Courier New', monospace;
            background-color: #f8f9fa;
            padding: 20px 24px;
            border-radius: 4px;
            text-align: center;
            letter-spacing: 2px;
            margin: 10px 0;
            display: block;
        }}
        .cta-button {{
            text-align: center;
            margin: 30px 0;
        }}
        .button {{
            display: inline-block;
            background-color: #232F3E;
            color: #ffffff;
            padding: 14px 32px;
            text-decoration: none;
            border-radius: 4px;
            font-size: 15px;
            font-weight: 600;
            letter-spacing: 0.5px;
        }}
        .closing {{
            font-size: 15px;
            color: #232f3e;
            margin-top: 30px;
        }}
        .signature {{
            font-size: 15px;
            color: #232f3e;
            margin-top: 20px;
        }}
        .footer {{
            background-color: #F8F8F8;
            padding: 30px 40px;
            text-align: center;
            color: #767676;
            font-size: 13px;
            line-height: 1.6;
        }}
        .footer p {{
            margin: 5px 0;
        }}
    </style>
</head>
<body>
    <div class='email-wrapper'>
        <div class='header'>
            <h1 class='logo'>AKADEMIA</h1>
        </div>
        
        <div class='content'>
            <p class='message'>
                Votre compte est désormais actif et prêt à être utilisé. Votre compte Akademia inclut :
            </p>
            
            <ul class='benefits-list'>
                <li>Un accès complet à la plateforme <strong>Akademia</strong> pour <strong>{nomUniversite}</strong></li>
                <li>Le rôle de <strong>{role}</strong> avec les permissions associées</li>
                <li>La possibilité de gérer vos informations et votre profil</li>
                <li>Un accès sécurisé à toutes les fonctionnalités de la plateforme</li>
            </ul>
            
            <div class='credentials-section'>
                <h3 class='section-title'>Vos identifiants de connexion</h3>
                
                <div class='credential-item'>
                    <span class='credential-label'>Email :</span>
                    <span class='credential-value'>{email}</span>
                </div>
                
                <div class='credential-item'>
                    <span class='credential-label'>Nom d'utilisateur :</span>
                    <span class='credential-value'>{defaultUsername}</span>
                </div>
                
                <div class='credential-item'>
                    <span class='credential-label'>Téléphone :</span>
                    <span class='credential-value'>{telephone}</span>
                </div>
                
                <div class='credential-item'>
                    <span class='credential-label'>Mot de passe :</span>
                    <span class='password-value'>{motDePasseParDefaut}</span>
                </div>
            </div>
            
            <p class='message'>
                <strong>⚠️ IMPORTANT :</strong> Pour des raisons de sécurité, vous devrez <strong>obligatoirement changer votre mot de passe</strong> lors de votre première connexion.
            </p>
            
            <p class='message'>
                Commencez à utiliser Akademia dès aujourd'hui.
            </p>
            
            <div class='cta-button'>
                <a href='https://akademia.kansaconsulting.com' class='button'>Connexion à Akademia</a>
            </div>
            
            <p class='closing'>
                Merci,
            </p>
            
            <p class='signature'>
                <strong>Akademia Platform</strong>
            </p>
        </div>
        
        <div class='footer'>
            <p>Si vous n'avez pas créé ce compte, nous vous recommandons de contacter immédiatement le support technique.</p>
            <p style='margin-top: 20px;'>© 2025 Akademia. Tous droits réservés.</p>
        </div>
    </div>
</body>
</html>";
        }

        /// <summary>
        /// Crée la version texte brut de l'email de bienvenue
        /// </summary>
        private string CreatePlainTextWelcomeEmail(
            string nomComplet,
            string email,
            string defaultUsername,
            string telephone,
            string motDePasseParDefaut,
            string role,
            string nomUniversite)
        {
            return $@"
═══════════════════════════════════════════════════════════
    BIENVENUE SUR AKADEMIA
═══════════════════════════════════════════════════════════

Bonjour {nomComplet},

Votre compte a été créé avec succès sur la plateforme Akademia.

📧 IDENTIFIANTS DE CONNEXION :
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
Email             : {email}
Nom d'utilisateur : {defaultUsername}
Téléphone         : {telephone}
Mot de passe      : {motDePasseParDefaut}
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

🔐 Rôle       : {role}
🏛️ Université : {nomUniversite}

⚠️ IMPORTANT : Pour des raisons de sécurité, vous devrez 
OBLIGATOIREMENT changer votre mot de passe lors de votre 
première connexion.

🔗 Se connecter : https://akademia.kansaconsulting.com

💡 Vous pouvez vous connecter en utilisant votre email, 
votre nom d'utilisateur ou votre numéro de téléphone.

═══════════════════════════════════════════════════════════

Cet email a été envoyé automatiquement.
Merci de ne pas y répondre.

Akademia Platform - Votre partenaire éducatif
© 2025 Akademia. Tous droits réservés.
";
        }

        /// <summary>
        /// Envoie un email de confirmation de changement de mot de passe
        /// </summary>
        public async Task<bool> SendPasswordChangedConfirmationEmailAsync(string email, string nomComplet, DateTime dateChangement, string adresseIP = null)
        {
            try
            {
                // Vérifier que l'email est fourni
                if (string.IsNullOrWhiteSpace(email))
                {
                    _logger.LogWarning("⚠️ Email non fourni. Envoi d'email de confirmation ignoré.");
                    return false;
                }

                _logger.LogInformation($"📧 Préparation de l'email de confirmation de changement de mot de passe pour {email}...");

                string subject = "✅ Confirmation de changement de mot de passe - Akademia";
                string htmlBody = CreatePasswordChangedConfirmationEmailTemplate(nomComplet, dateChangement, adresseIP);
                string plainTextBody = $"Bonjour {nomComplet},\n\nVotre mot de passe a été modifié avec succès le {dateChangement:dd/MM/yyyy à HH:mm}.\n\nSi vous n'avez pas effectué cette modification, contactez immédiatement le support.\n\nCordialement,\nL'équipe Akademia";

                bool success = await SendEmailAsync(email, nomComplet, subject, plainTextBody, htmlBody);

                if (success)
                {
                    _logger.LogInformation($"✅ Email de confirmation de changement de mot de passe envoyé avec succès à {email}");
                }

                return success;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"❌ Erreur lors de l'envoi de l'email de confirmation à {email}");
                return false;
            }
        }

        /// <summary>
        /// Crée le template HTML pour l'email de réinitialisation de mot de passe
        /// </summary>
        private string CreatePasswordResetEmailTemplate(string nomComplet, string resetToken)
        {
            return $@"
<!DOCTYPE html>
<html lang='fr'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>Réinitialisation de mot de passe</title>
    <style>
        body {{
            font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, 'Helvetica Neue', Arial, sans-serif;
            background-color: #F8F8F8;
            margin: 0;
            padding: 0;
            color: #232f3e;
        }}
        .email-wrapper {{
            max-width: 600px;
            margin: 0 auto;
            background-color: #F8F8F8;
        }}
        .header {{
            background-color: #232F3E;
            padding: 30px 40px;
            text-align: center;
        }}
        .logo {{
            color: #ffffff;
            font-size: 28px;
            font-weight: 600;
            letter-spacing: 1px;
            margin: 0;
        }}
        .content {{
            padding: 40px;
            background-color: #F8F8F8;
            color: #232f3e;
            line-height: 1.6;
        }}
        .message {{
            font-size: 15px;
            color: #232f3e;
            margin-bottom: 30px;
            line-height: 1.7;
        }}
        .code-section {{
            background-color: #ffffff;
            border: 1px solid #e0e0e0;
            border-radius: 4px;
            padding: 25px;
            margin: 30px 0;
            text-align: center;
        }}
        .code-label {{
            font-size: 16px;
            font-weight: 600;
            color: #232f3e;
            margin-bottom: 15px;
        }}
        .code-value {{
            font-size: 48px;
            font-weight: 700;
            color: #232f3e;
            font-family: 'Courier New', monospace;
            background-color: #f8f9fa;
            padding: 30px 40px;
            border-radius: 4px;
            text-align: center;
            letter-spacing: 4px;
            margin: 20px 0;
            display: block;
        }}
        .expiration {{
            font-size: 13px;
            color: #767676;
            margin-top: 15px;
            font-style: italic;
        }}
        .cta-button {{
            text-align: center;
            margin: 30px 0;
        }}
        .button {{
            display: inline-block;
            background-color: #232F3E;
            color: #ffffff;
            padding: 14px 32px;
            text-decoration: none;
            border-radius: 4px;
            font-size: 15px;
            font-weight: 600;
            letter-spacing: 0.5px;
        }}
        .closing {{
            font-size: 15px;
            color: #232f3e;
            margin-top: 30px;
        }}
        .signature {{
            font-size: 15px;
            color: #232f3e;
            margin-top: 20px;
        }}
        .footer {{
            background-color: #F8F8F8;
            padding: 30px 40px;
            text-align: center;
            color: #767676;
            font-size: 13px;
            line-height: 1.6;
        }}
        .footer p {{
            margin: 5px 0;
        }}
    </style>
</head>
<body>
    <div class='email-wrapper'>
        <div class='header'>
            <h1 class='logo'>AKADEMIA</h1>
        </div>
        
        <div class='content'>
            <p class='message'>
                Nous avons identifié une demande de réinitialisation de mot de passe pour l'utilisateur 
                <strong>{nomComplet}</strong> sur votre compte Akademia. Si vous avez demandé la réinitialisation 
                de votre mot de passe, veuillez saisir le code ci-dessous pour vérifier votre identité et 
                terminer votre réinitialisation.
            </p>
            
            <div class='code-section'>
                <div class='code-label'>Code de vérification</div>
                <span class='code-value'>{resetToken}</span>
                <p class='expiration'>(Ce code expirera 15 minutes après son envoi.)</p>
            </div>
            
            <p class='message'>
                Si vous n'avez pas demandé la réinitialisation de votre mot de passe, nous vous recommandons de contacter immédiatement le support technique et d'ignorer cet email.
            </p>
            
            <div class='cta-button'>
                <a href='https://akademia.kansaconsulting.com' class='button'>Accéder à Akademia</a>
            </div>
            
            <p class='closing'>
                Merci,
            </p>
            
            <p class='signature'>
                <strong>Akademia Platform</strong>
            </p>
        </div>
        
        <div class='footer'>
            <p>Si vous n'avez pas demandé cette réinitialisation, nous vous recommandons de contacter immédiatement le support technique.</p>
            <p style='margin-top: 20px;'>© 2025 Akademia. Tous droits réservés.</p>
        </div>
    </div>
</body>
</html>";
        }

        /// <summary>
        /// Crée le template HTML pour l'email de confirmation de changement de mot de passe
        /// </summary>
        private string CreatePasswordChangedConfirmationEmailTemplate(string nomComplet, DateTime dateChangement, string adresseIP = null)
        {
            string adresseIPInfo = !string.IsNullOrWhiteSpace(adresseIP) ? $" depuis l'adresse IP : <strong>{adresseIP}</strong>" : "";
            string dateFormatee = dateChangement.ToString("dd/MM/yyyy 'à' HH:mm");
            
            return $@"
<!DOCTYPE html>
<html lang='fr'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>Confirmation de changement de mot de passe</title>
    <style>
        body {{
            font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, 'Helvetica Neue', Arial, sans-serif;
            background-color: #F8F8F8;
            margin: 0;
            padding: 0;
            color: #232f3e;
        }}
        .email-wrapper {{
            max-width: 600px;
            margin: 0 auto;
            background-color: #F8F8F8;
        }}
        .header {{
            background-color: #232F3E;
            padding: 30px 40px;
            text-align: center;
        }}
        .logo {{
            color: #ffffff;
            font-size: 28px;
            font-weight: 600;
            letter-spacing: 1px;
            margin: 0;
        }}
        .content {{
            padding: 40px;
            background-color: #F8F8F8;
            color: #232f3e;
            line-height: 1.6;
        }}
        .message {{
            font-size: 15px;
            color: #232f3e;
            margin-bottom: 20px;
            line-height: 1.7;
        }}
        .info-box {{
            background-color: #ffffff;
            border: 1px solid #e0e0e0;
            border-radius: 4px;
            padding: 20px;
            margin: 30px 0;
        }}
        .info-box p {{
            margin: 8px 0;
            color: #232f3e;
            font-size: 15px;
        }}
        .cta-button {{
            text-align: center;
            margin: 30px 0;
        }}
        .button {{
            display: inline-block;
            background-color: #232F3E;
            color: #ffffff;
            padding: 14px 32px;
            text-decoration: none;
            border-radius: 4px;
            font-size: 15px;
            font-weight: 600;
            letter-spacing: 0.5px;
        }}
        .closing {{
            font-size: 15px;
            color: #232f3e;
            margin-top: 30px;
        }}
        .signature {{
            font-size: 15px;
            color: #232f3e;
            margin-top: 20px;
        }}
        .footer {{
            background-color: #F8F8F8;
            padding: 30px 40px;
            text-align: center;
            color: #767676;
            font-size: 13px;
            line-height: 1.6;
        }}
        .footer p {{
            margin: 5px 0;
        }}
    </style>
</head>
<body>
    <div class='email-wrapper'>
        <div class='header'>
            <h1 class='logo'>AKADEMIA</h1>
        </div>
        
        <div class='content'>
            <p class='message'>
                Nous vous confirmons que le mot de passe de l'utilisateur <strong>{nomComplet}</strong> 
                a été modifié avec succès sur votre compte Akademia.
            </p>
            
            <div class='info-box'>
                <p><strong>Date et heure :</strong> {dateFormatee}</p>
                {(!string.IsNullOrWhiteSpace(adresseIP) ? $"<p><strong>Connexion :</strong> {adresseIPInfo}</p>" : "")}
            </div>
            
            <p class='message'>
                Si vous n'avez pas effectué cette modification de mot de passe, nous vous recommandons de contacter immédiatement le support technique et de vérifier l'activité de votre compte.
            </p>
            
            <div class='cta-button'>
                <a href='https://akademia.kansaconsulting.com' class='button'>Accéder à Akademia</a>
            </div>
            
            <p class='closing'>
                Merci,
            </p>
            
            <p class='signature'>
                <strong>Akademia Platform</strong>
            </p>
        </div>
        
        <div class='footer'>
            <p>Si vous n'avez pas effectué cette modification, nous vous recommandons de contacter immédiatement le support technique.</p>
            <p style='margin-top: 20px;'>© 2025 Akademia. Tous droits réservés.</p>
        </div>
    </div>
</body>
</html>";
        }
    }
}

