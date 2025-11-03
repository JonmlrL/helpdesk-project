using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Entities.Auxiliar;
using HelpDesk.Services.Database.Interface;
using System;

namespace HelpDesk.BussinessLogic
{
    public class UserLogic
    {
        private readonly IDatabase _database;
        private string command = string.Empty;

        public UserLogic(IDatabase database)
        {
            _database = database;
        }

        public void ValidateUser(UserEntity entity)
        {
            try
            {
                command = "select * from usuario where username = '" + entity.Username + "' ";
                var result = _database.select(command, "usuario");

                if (result.Tables[0].Rows.Count == 0)
                {
                    throw new CustomException("El usuario no existe, recuerde que es su correo empresarial sin el @vivax.com.ve");
                }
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

        public void ValidatePassword(CambioClaveEntity entity)
        {
            try
            {
                command = "select * from usuario where username = '" + entity.User.Username + "' and contra = '" + entity.ClaveActual + "'";
                var result = _database.select(command, "usuario");

                if (result.Tables[0].Rows.Count == 0)
                {
                    throw new CustomException("La clave introducida no coincide con la clave actual");
                }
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