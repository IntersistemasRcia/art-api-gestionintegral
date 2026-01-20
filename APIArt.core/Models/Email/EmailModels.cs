using MimeKit;

namespace ArtApiGestionIntegral.core.Models.Email;

public class EmailModels
{
    public class EmailMessage
    {
        public List<MailboxAddress> To { get; set; }
        public string Subject { get; set; }
        public string Cabecera { get; set; }
        public string Cuerpo { get; set; }
        public string Pie { get; set; }
        public string Link { get; set; }
        public string LinkDesc { get; set; }
        public string HeaderImage { get; set; }
        public List<Base64Attachment> Attachments { get; set; }
        //public IFormFileCollection Attachments { get; set; }

        public EmailMessage(IEnumerable<string> to, string subject, string cabecera, string cuerpo, string linkDesc, string pie, List<Base64Attachment> attachments, string link = "", string from = "Email", string headerImage = "HeaderConfirmacionEmail.jpg")
        {
            //To = new List<MailboxAddress>();

            To = to.Select(address => MailboxAddress.Parse(address)).ToList();
            To.AddRange(to.Select(x => new MailboxAddress(from, x)));
            Subject = subject;
            Cabecera = cabecera;
            Cuerpo = cuerpo;
            Link = link;
            LinkDesc = linkDesc;
            Pie = pie;
            HeaderImage = headerImage;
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
    }
}