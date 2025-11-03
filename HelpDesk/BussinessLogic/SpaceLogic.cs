using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Services.Database.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HelpDesk.BussinessLogic
{
    public class SpaceLogic
    {
        private readonly IDatabase _database;
        private string command = string.Empty;

        public SpaceLogic(IDatabase database)
        {
            _database = database;
        }

        public void ValidateAdd(EspacioEntity entity)
        {
            try
            {
                command = "select * from espacio where LOWER(nombre) = LOWER('" + entity.Nombre + "') " +
                    "and Empresa = " + (int)entity.Empresa ;

                var result = _database.select(command, "espacio");

                if (result.Tables[0].Rows.Count > 0)
                {
                    throw new CustomException("Disculpe ya existe un espacio con ese nombre en la empresa");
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