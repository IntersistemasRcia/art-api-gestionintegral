using MimeKit;

namespace ArtApiGestionIntegral.core.Models.Email;

public class EmailModels
{
    public class EmailMessage
    {
        public List<MailboxAddress> To { get; set; }
        public string Cuerpo { get; set; }
        public List<Base64Attachment> Attachments { get; set; }
        //public IFormFileCollection Attachments { get; set; }

        public EmailMessage(IEnumerable<string> to, string cuerpo, List<Base64Attachment>? attachments)
        {
            //To = new List<MailboxAddress>();

            To = to.Select(address => MailboxAddress.Parse(address)).ToList();
            Cuerpo = cuerpo;
            Attachments = attachments ?? new List<Base64Attachment>(); ;
        }
    }

    public class Base64Attachment
    {
        public string? FileName { get; set; }

        public string? ContentType { get; set; }

        public string? Base64Data { get; set; }
    }

    public class EmailConfiguration
    {
        public string? From { get; set; }

        public string? SmtpServer { get; set; }

        public int Port { get; set; }

        public string? UserName { get; set; }

        public string? Password { get; set; }

        public bool RequireTLS { get; set; } = false;

        public string? Asunto { get; set; }

        public string? Pie { get; set; }

        public string? PieImagen { get; set; }

        public string? Cabecera { get; set; }

        public string? CabeceraImagen { get; set; }
    }
}