using ArtApiGestionIntegral.core.Contracts;
using MailKit;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Configuration;
using MimeKit;
using MimeKit.Utils;
using System.Net;
using static core.Models.Email.EmailModels;

namespace ArtApiGestionIntegral.logic.Services.Email;

public class EmailService : IEmailService
{
    private readonly IConfiguration _config;
    private EmailConfiguration _emailConfig;

    //public EmailSender(EmailConfiguration emailConfig)
    //{
    //    _emailConfig = emailConfig;
    //}
    public EmailService(IConfiguration config)
    {
        _config = config;
    }
    
    public async Task SendEmailAsync(EmailMessage message, string? emailConfiguration = "EmailConfiguration")
    {
        try
        {
            _emailConfig = (EmailConfiguration)_config.GetSection(emailConfiguration).GetSection("EmailConfiguration");
            var mailMessage = CreateEmailMessage(message);

            await SendAsync(mailMessage);
        }
        catch (Exception)
        {

            throw;
        }
        
    }

    private MimeMessage CreateEmailMessage(EmailMessage message)
    {
        var emailMessage = new MimeMessage();
        emailMessage.From.Add(new MailboxAddress(_emailConfig.From, _emailConfig.UserName));
        emailMessage.To.AddRange(message.To);
        emailMessage.Subject = _emailConfig.Asunto;


        var bodyBuilder = new BodyBuilder();

        //agregar imagen de header con fallback:
        MimeEntity headerImage;
        try
        {
            headerImage = bodyBuilder.LinkedResources.Add($@".\Assets\{_emailConfig.CabeceraImagen}");
        }
        catch
        {
            headerImage = bodyBuilder.LinkedResources.Add(@".\Assets\InterSistemas.jpg");
        }
        headerImage.ContentId = MimeUtils.GenerateMessageId();

        //agregar imagen de footer con fallback:
        MimeEntity footerImage;
        try
        {
            footerImage = bodyBuilder.LinkedResources.Add($@".\Assets\{_emailConfig.PieImagen}");
        }
        catch
        {
            footerImage = bodyBuilder.LinkedResources.Add(@".\Assets\InterSistemas.jpg");
        }
        footerImage.ContentId = MimeUtils.GenerateMessageId();

        bodyBuilder.HtmlBody = string.Format(@"
            <!DOCTYPE html>
            <html>
            <head>
                <meta charset='UTF-8'>
                <meta name='viewport' content='width=device-width, initial-scale=1.0'>
            </head>
            <body style='margin:0; padding:0; font-family: Arial, sans-serif; background-color: #f4f4f4;'>
                <table width='100%' cellpadding='0' cellspacing='0' style='background-color: #f4f4f4; padding: 20px 0;'>
                    <tr>
                        <td align='center'>
                            <table width='700' cellpadding='0' cellspacing='0' style='background-color: #ffffff; border-radius: 8px; overflow: hidden; box-shadow: 0 2px 4px rgba(0,0,0,0.1);'>
                                <!-- Header con imagen -->
                                <tr>
                                    <td style='padding: 0;'>
                                        <img src=""cid:{0}"" alt='Header' style='width: 100%; display: block; height: auto;' />
                                    </td>
                                </tr>
                                <!-- Contenido -->
                                <tr>
                                    <td style='padding: 30px 40px;'>
                                        <p style='margin: 0 0 15px 0; font-size: 16px; color: #333333; font-weight: bold;'>{1}</p>
                                        <p style='margin: 0 0 15px 0; font-size: 18px; font-weight: bold; color: #f59838;'>{2}</p>
                                        <p style='margin: 0 0 25px 0; font-size: 14px; color: #666666; font-weight: bold;'>{3}</p>
                                                                    
                                    </td>
                                </tr>
                                <!-- Imagen de contacto a ancho completo -->
                                <tr>
                                    <td style='padding: 0;'>
                                        <img src=""cid:{4}"" alt='Contacto' style='width: 100%; display: block; height: auto;' />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </body>
            </html>",
            headerImage.ContentId, _emailConfig.Cabecera, message.Cuerpo, _emailConfig.Pie, footerImage.ContentId);

        if (message.Attachments != null && message.Attachments.Any())
        {
            foreach (var attachment in message.Attachments)
            {
                byte[] fileBytes = Convert.FromBase64String(attachment.Base64Data);
                bodyBuilder.Attachments.Add(attachment.FileName, fileBytes, ContentType.Parse(attachment.ContentType));
            }
        }

        emailMessage.Body = bodyBuilder.ToMessageBody();
        return emailMessage;
    }    

    private async Task SendAsync(MimeMessage mailMessage)
    {
        using (var client = new SmtpClient(new ProtocolLogger(".\\smtp.log")))
        {
            try
            {
                if (!_emailConfig.RequireTLS)
                {
                    await client.ConnectAsync(_emailConfig.SmtpServer, _emailConfig.Port, MailKit.Security.SecureSocketOptions.None);
                    client.AuthenticationMechanisms.Remove("XOAUTH2");
                    await client.AuthenticateAsync(_emailConfig.UserName, _emailConfig.Password);
                    await client.SendAsync(mailMessage);
                }
                else
                {
                    await client.ConnectAsync(_emailConfig.SmtpServer, _emailConfig.Port, MailKit.Security.SecureSocketOptions.StartTls);
                    client.AuthenticationMechanisms.Remove("XOAUTH2");
                    //client.RequireTLS = true;

                    var creds = new NetworkCredential(_emailConfig.UserName, _emailConfig.Password);
                    await client.AuthenticateAsync(creds);
                }
                    
                var ret = await client.SendAsync(mailMessage);
            }
            catch
            {
                //log an error message or throw an exception, or both.
                throw;
            }
            finally
            {
                await client.DisconnectAsync(true);
                client.Dispose();
            }
        }
    }
}
