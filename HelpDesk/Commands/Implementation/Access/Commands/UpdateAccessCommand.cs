using HelpDesk.BussinessLogic;
using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Services.Database.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HelpDesk.Commands.Implementation.Access.Commands
{
    public class UpdateAccessCommand : ICommand<AccesoEntity>
    {
        private readonly IDatabase _database;
        private string command = string.Empty;
        private readonly PermissionLogic permissionLogic;
        private readonly AccessLogic accessLogic;

        public UpdateAccessCommand(IDatabase database)
        {
            _database = database;
            permissionLogic = new PermissionLogic(_database);
            accessLogic = new AccessLogic(_database);
        }

        public void Execute(AccesoEntity entity)
        {
            try
            {
                var idPermiso = permissionLogic.GetCod(entity.Permiso);
                var idTipo = accessLogic.GetCodTipo(entity.TipoUsuario);

                command = "update acceso set acceso = " + (int)entity.Acceso + "" +
                    " where IdPermiso = " + idPermiso + " and IdTipoUsuario = " + idTipo;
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