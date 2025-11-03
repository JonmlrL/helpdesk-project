using HelpDesk.BussinessLogic;
using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Services.Database.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HelpDesk.Commands.Implementation.Permission.Commands
{
    public class UpdatePermissionCommand : ICommand<PermisoEntity>
    {
        private IDatabase _database;
        private string command = string.Empty;
        private PermissionLogic permissionLogic;
        private PermisoEntity _actual;

        public UpdatePermissionCommand(IDatabase database, PermisoEntity actual)
        {
            _database = database;
            permissionLogic = new PermissionLogic(_database);
            _actual= actual;
        }

        public void Execute(PermisoEntity entity)
        {
            try
            {
                var cod = permissionLogic.GetCod(_actual);

                command = "update permiso set descripcion = '" + entity.Descripcion + "' where id = " + cod;
                _database.update(command);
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