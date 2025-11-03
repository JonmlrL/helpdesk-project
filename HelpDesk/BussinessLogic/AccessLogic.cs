using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Mappers;
using HelpDesk.Services.Database.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HelpDesk.BussinessLogic
{
    public class AccessLogic
    {
        private IDatabase _database;
        private string command = string.Empty;

        public AccessLogic(IDatabase database)
        {
            _database = database;
        }

        public int GetCodTipo(string tipo)
        {
            try
            {
                command = "select * from TIPOUSUARIO where Descripcion = '"+ tipo + "'";
                var result = _database.select(command, "TIPOUSUARIO");

                var list = TipoUsuarioMapper.TableToListTipoUsuario(result);

                return list[0].ID;
            }
            catch (Exception)
            {
                throw new CustomException("Disculpe ha ocurrido un error conectando con el servidor, intente más tarde");
            }
        }

        public void ValidateAdd(int idTipo, int IdPermiso)
        {
            try
            {
                command = "select * from ACCESO where IdTipoUsuario = " + idTipo + " and IdPermiso = " + IdPermiso;
                var result = _database.select(command, "ACCESO");

                if (result.Tables[0].Rows.Count > 0)
                {
                    throw new CustomException("Disculpe el acceso a ese permiso para ese tipo de usuario ya se encuentra registrado");
                }
            }
            catch(CustomException ex)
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