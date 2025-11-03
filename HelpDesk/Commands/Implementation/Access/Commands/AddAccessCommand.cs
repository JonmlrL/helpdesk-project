using HelpDesk.BussinessLogic;
using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Services.Database.Interface;
using System;

namespace HelpDesk.Commands.Implementation.Access.Commands
{
    public class AddAccessCommand : ICommand<AccesoEntity>
    {
        private IDatabase _database;
        private string command = string.Empty;
        private PermissionLogic permissionLogic;
        private AccessLogic accessLogic;

        public AddAccessCommand(IDatabase database)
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

                accessLogic.ValidateAdd(idTipo, idPermiso);

                command = "insert into acceso(acceso, FechaRegistro, UsuarioRegistro, IdTipoUsuario, IdPermiso) " +
                    "values (" + (int)entity.Acceso + ", "+entity.FechaRegistro.ToShortDateString() + ", 'andy.cubillan', "+idTipo+", "+idPermiso+")";

                _database.insert(command);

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