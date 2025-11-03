using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Enums;
using HelpDesk.Mappers;
using HelpDesk.Services.Database.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HelpDesk.Commands.Implementation.Login.Queries
{
    public class LoginWindowsCommand : ICommandQueries<UserEntity>
    {

        private readonly IDatabase _database;
        private string command = string.Empty;
        private readonly UserEntity _entity;

        public LoginWindowsCommand(IDatabase database, UserEntity entity)
        {
            _database = database;
            _entity = entity;
        }

        UserEntity ICommandQueries<UserEntity>.Execute()
        {
            try
            {
                command = "select username, estatus, e_mail, descripcion from usuario u, EmpleadosActivos e, tipousuario t " +
                 "where LOWER(Username) = LOWER('" + _entity.Username + "')" +
                 "and u.CodEmpleado = e.CODEMPLEADO and u.IdTipoUsuario = t.Id";
                var result = _database.select(command, "usuario");
                if(result.Tables[0].Rows.Count <= 0)
                {
                    throw new CustomException("Error en usuario, verifique y vuelva a intentarlo");
                }
                var list = UserMapper.TableToListLogin(result);
                if (list[0].Estatus == Estatus.Inactivo)
                {
                    throw new CustomException("Disculpe el usuario no se encuentra activo, verifique y vuelva a intentarlo");
                }
                return list[0];
            }
            catch (CustomException ex)
            {
                throw new CustomException(ex._errorMessage);
            }
            catch (Exception ex)
            {
                throw new CustomException("Disculpe ha ocurrido un error conectando con el servidor, intente más tarde "+ ex.Message);
            }
        }
    }
}