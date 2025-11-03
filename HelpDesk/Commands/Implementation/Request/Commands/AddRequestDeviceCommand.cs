using HelpDesk.BussinessLogic;
using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Services.Database.Interface;
using System;

namespace HelpDesk.Commands.Implementation.Request.Commands
{
    public class AddRequestAsignmentDeviceCommand : ICommand<SolicitudEntity>
    {
        private readonly IDatabase _database;
        private string command = string.Empty;
        private readonly RequestLogic requestLogic;
        private readonly ICommand<SolicitudEntity> commandRequest;
        private readonly string _user;

        public AddRequestAsignmentDeviceCommand(IDatabase database, string user)
        {
            _database = database;
            commandRequest = new SendRequestDeviceMailCommand(database);
            requestLogic = new RequestLogic(_database);
            _user = user;
        }

        public void Execute(SolicitudEntity entity)
        {
            try
            {

                command = "insert into solicitud(Fechasolicitud,Estado,Titulo,Detalle,Comentarios,Username) " +
               "values (CURRENT_TIMESTAMP, " + (int)entity.Estatus + ", " +
               "'" + entity.Titulo + "', '" + entity.Detalle + "', '" + entity.Comentarios + "', '" + entity.Usuario.Username + "')";
                _database.insert(command);


                var codSolicitud = requestLogic.GetCod(entity);

                command = "insert into solicitudequipo(IdSolicitud, Username) " +
               "values (" + codSolicitud + ", '"+ _user + "')";
                _database.insert(command);

                commandRequest.Execute(entity);

            }
            catch (Exception ex)
            {
                var hola = ex.Message;
                throw new CustomException("Disculpe ha ocurrido un error conectando con el servidor, intente más tarde");
            }
        }
    }
}