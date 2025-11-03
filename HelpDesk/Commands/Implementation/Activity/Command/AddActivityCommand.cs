using HelpDesk.BussinessLogic;
using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Services.Database.Interface;
using System;

namespace HelpDesk.Commands.Implementation.Activity.Commands
{
    public class AddActivityCommand : ICommand<ActividadEntity>
    {
        private readonly IDatabase _database;
        private string command = string.Empty;
        private readonly ICommand<ActividadEntity> commandRequest;

        public AddActivityCommand(IDatabase database)
        {
            _database = database;
            commandRequest = new SendActivityMailCommand(database);
        }

        public void Execute(ActividadEntity entity)
        {
            try
            {
                command = "insert into actividad(Fecha,Estado,nombre,Descripcion,SolicitudSistemaFisico,Username, tiempoestimado) " +
                "values (CURRENT_TIMESTAMP, " + (int)entity.Estatus + ", " +
                "'" + entity.Nombre + "', '"+entity.Descripcion+"', "+entity.Solicitud.Id+", '"+entity.Usuario.Username+"', "+entity.TiempoCulminacion+")";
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