using HelpDesk.BussinessLogic;
using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities.Auxiliar;
using HelpDesk.Services.Database.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HelpDesk.Commands.Implementation.Users.Command
{
    public class ChangePasswordCommand : ICommand<CambioClaveEntity>
    {
        private readonly IDatabase _database;
        private string command = string.Empty;
        private readonly UserLogic userLogic;

        public ChangePasswordCommand(IDatabase database)
        {
            _database = database;
            userLogic = new UserLogic(database);
        }

        public void Execute(CambioClaveEntity entity)
        {
            try
            {
                userLogic.ValidatePassword(entity);

                command = "update usuario set contra = '" + entity.ClaveNueva + "' where username = '" + entity.User.Username + "'";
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