using HelpDesk.BussinessLogic;
using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Services.Database.Interface;
using System;

namespace HelpDesk.Commands.Implementation.Request.Commands
{
    public class AddRequestDeviceCommand : ICommand<SolicitudSistemaEntity>
    {
        private readonly IDatabase _database;
        private string command = string.Empty;
        private readonly RequestLogic requestLogic;
        private readonly ICommand<SolicitudEntity> commandRequest;

        public AddRequestDeviceCommand(IDatabase database)
        {
            _database = database;
            commandRequest = new SendRequestDeviceMailCommand(database);
            requestLogic = new RequestLogic(_database);
        }

        public void Execute(SolicitudSistemaEntity entity)
        {
            try
            {

                command = "insert into solicitud(Fechasolicitud,Estado,Titulo,Detalle,Comentarios,Username) " +
               "values (CURRENT_TIMESTAMP, " + (int)entity.Estatus + ", " +
               "'" + entity.Titulo + "', '" + entity.Detalle + "', '" + entity.Comentarios + "', '" + entity.Usuario.Username + "')";
                _database.insert(command);


                var codSolicitud = requestLogic.GetCod(entity);

                command = "insert into solicitudsistema_fisico(IdSolicitud) " +
               "values (" + codSolicitud + ")";
                _database.insert(command);

                commandRequest.Execute(entity);

            }
            catch (Exception)
            {
                throw new CustomException("Disculpe ha ocurrido un error conectando con el servidor, intente más tarde");
            }
        }
    }
}