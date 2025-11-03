using HelpDesk.BussinessLogic;
using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Services.Database.Interface;
using System;

namespace HelpDesk.Commands.Implementation.Request.Commands
{
    public class AddRequestCommand : ICommand<SolicitudSistemaEntity>
    {
        private readonly IDatabase _database;
        private string command = string.Empty;
        private readonly SistemLogic sistemLogic;
        private readonly RequestLogic requestLogic;
        private readonly SistemaEntity sistem;
        private readonly ICommand<SolicitudSistemaEntity> commandRequest;

        public AddRequestCommand(IDatabase database)
        {
            _database = database;
            sistemLogic = new SistemLogic(_database);
            requestLogic = new RequestLogic(_database);
            sistem = new SistemaEntity();
            commandRequest = new SendRequestSistemMailCommand(database);
        }

        public void Execute(SolicitudSistemaEntity entity)
        {
            try
            {
                sistem.Descripcion = entity.Sistema.Descripcion;
                var cod = sistemLogic.GetCod(sistem);
                
                command = "insert into solicitud(Fechasolicitud,Estado,Titulo,Detalle,Comentarios,Username) " +
                "values (CURRENT_TIMESTAMP, " + (int)entity.Estatus + ", " +
                "'" + entity.Titulo + "', '"+entity.Detalle+"', '"+entity.Comentarios+"', '"+entity.Usuario.Username+"')";
                _database.insert(command);

                var codSolicitud = requestLogic.GetCod(entity);

                command = "insert into solicitudsistema_fisico(IdSolicitud,IdSistema) " +
                "values ("+ codSolicitud + ", "+ cod + ")";
                _database.insert(command);

                commandRequest.Execute(entity);
            }
            catch (CustomException ex)
            {
                throw new CustomException(ex._errorMessage);
            }
            catch (Exception)
            {
                throw new CustomException("Disculpe ha ocurrido un error conectando con el servidor, intente más tarde");
            }
        }
    }
}