using HelpDesk.Services.Database.Interface;
using MimeKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using HelpDesk.CustomExceptions;
using HelpDesk.Commands.Interface;
using HelpDesk.Entities.Auxiliar;
using HelpDesk.Commands.Implementation.Parameters.Queries;
using System;

namespace HelpDesk.Services.Email
{
    public class Hotmail
    {
        private readonly IDatabase _database;
        private ICommandQueries<ParametrosEntity> command;

        public Hotmail(IDatabase database)
        {
            _database = database;
        }

        public void SendMail(string correo, string message, string subject)
        {
            try
            {
                command = new QuerieEmailCommand(_database, "Cuenta Correo");

                var correoCuenta = command.Execute();

                command = new QuerieEmailCommand(_database, "Clave Correo");

                var claveCuenta = command.Execute();

                var mensaje = new MimeMessage();

                mensaje.From.Add(new MailboxAddress("HelpDesk", correoCuenta.Valor));
                mensaje.To.Add(new MailboxAddress("Destinatario", correo));
                mensaje.Subject = subject;
                mensaje.Body = new TextPart("plain")
                {
                    Text = message,
                };

                using (var clienteSmtp = new SmtpClient())
                {
                    clienteSmtp.Connect("smtp.office365.com", 587, SecureSocketOptions.StartTls);
                    clienteSmtp.Authenticate(correoCuenta.Valor, claveCuenta.Valor);

                    clienteSmtp.Send(mensaje);
                    clienteSmtp.Disconnect(true);
                }
            }
            catch(Exception ex)
            {
                throw new CustomException("Disculpe, ha ocurrido un error al enviar el correo, intente más tarde "+ ex.Message);
            }
        }
    }
}