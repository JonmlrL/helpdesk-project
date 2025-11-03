using HelpDesk.BussinessLogic;
using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Services.Database.Interface;
using System;

namespace HelpDesk.Commands.Implementation.Permission.Commands
{
    public class AddPermissionCommand : ICommand<PermisoEntity>
    {
        private readonly IDatabase _database;
        private string command = string.Empty;
        private readonly SistemLogic sistemLogic;
        private readonly PermissionLogic permissionLogic;

        public AddPermissionCommand(IDatabase database)
        {
            _database = database;
            sistemLogic = new SistemLogic(_database);
            permissionLogic = new PermissionLogic(_database);
        }

        public void Execute(PermisoEntity entity)
        {
            try
            {
                entity.Sistema.Id = sistemLogic.GetCod(entity.Sistema);

                permissionLogic.ValidateAdd(entity);

                command = "insert into permiso(Descripcion, IdSistema) values ('" + entity.Descripcion + "', "+ entity.Sistema.Id + ")";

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