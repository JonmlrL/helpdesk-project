using HelpDesk.BussinessLogic;
using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Entities.Auxiliar;
using HelpDesk.Services.Database.Interface;
using HelpDesk.Services.Email;
using HelpDesk.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HelpDesk.Commands.Implementation.Users.Command
{
    public class ForgotPasswordCommand : ICommand<UserEntity>
    {
        private readonly IDatabase _database;
        private string command = string.Empty;
        private readonly UserLogic userLogic;
        private readonly Hotmail hotmail;

        public ForgotPasswordCommand(IDatabase database)
        {
            _database = database;
            userLogic = new UserLogic(database);
            hotmail = new Hotmail(database);
        }

        public void Execute(UserEntity entity)
        {
            try
            {
                userLogic.ValidateUser(entity);

                var clave = RandomPassword.GenerarClaveAleatoria();

                command = "update usuario set contra = '" + clave + "' where username = '" + entity.Username + "'";
                _database.update(command);

                var message = "Le hemos enviado su clave de recuperación. \n" +
                    " Recuerde que al ingresar por seguridad debería realizar un cambio de clave, de lo contrario tendrá que seguir ingresando" +
                    "con la clave enviada. Clave temporal: "+ clave ;
                var subject = "Recuperación de clave";

                hotmail.SendMail(entity.Username+"@vivax.com.ve", message, subject);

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