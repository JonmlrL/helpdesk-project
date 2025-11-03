using HelpDesk.BussinessLogic;
using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Services.Database.Interface;
using System;

namespace HelpDesk.Commands.Implementation.Permission.Commands
{
    public class DeletePermissionCommand : ICommand<PermisoEntity>
    {
        private IDatabase _database;
        private string command = string.Empty;
        private PermissionLogic permissionLogin;

        public DeletePermissionCommand(IDatabase database)
        {
            _database = database;
            permissionLogin = new PermissionLogic(_database);
        }

        public void Execute(PermisoEntity entity)
        {
            try
            {
                var cod = permissionLogin.GetCod(entity);
                permissionLogin.ValidateEliminar(entity);

                command = "delete from permiso where id = '"+ cod + "'";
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