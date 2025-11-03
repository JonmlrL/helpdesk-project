using HelpDesk.BussinessLogic;
using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Services.Database.Interface;
using System;

namespace HelpDesk.Commands.Implementation.Access.Commands
{
    public class DeleteAccessCommand : ICommand<AccesoEntity>
    {
        private readonly IDatabase _database;
        private string command = string.Empty;
        private readonly AccessLogic accessLogic;
        private readonly PermissionLogic permissionLogic;

        public DeleteAccessCommand(IDatabase database)
        {
            _database = database;
            accessLogic = new AccessLogic(_database);
            permissionLogic = new PermissionLogic(_database);
        }

        public void Execute(AccesoEntity entity)
        {
            try
            {
                var idPermiso = permissionLogic.GetCod(entity.Permiso);
                var idTipo = accessLogic.GetCodTipo(entity.TipoUsuario);

                command = "delete from acceso where IdTipoUsuario = "+ idTipo + " and IdPermiso = "+ idPermiso + "";
                _database.delete(command);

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