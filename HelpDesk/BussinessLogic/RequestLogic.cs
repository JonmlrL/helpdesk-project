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
    public class RequestLogic
    {
        private IDatabase _database;
        private string command = string.Empty;

        public RequestLogic(IDatabase database)
        {
            _database = database;
        }

        public int GetCod(SolicitudEntity solicitud)
        {
            try
            {
                command = "select so.Id, so.FechaSolicitud,so.Estado, so.Detalle, so.Comentarios, so.Titulo, so.Username, u.CodEmpleado" +
                    " from solicitud so, usuario u" +
                    " where CONVERT(VARCHAR(10), FechaSolicitud, 23) <= replace(convert(varchar,'" + solicitud.FechaSolicitud.ToString("yyyy/MM/dd") + "',101),'/','-') " +
                    "and so.Username = '" + solicitud.Usuario.Username + "' " +
                    "and Titulo = '" + solicitud.Titulo + "' and so.Username = u.Username";
                var result = _database.select(command, "solicitud");

                if(result.Tables[0].Rows.Count <= 0)
                {
                    throw new CustomException("La solicitud no existe, por favor intente nuevamente");
                }

                var list = RequestMapper.TableToListHardware(result);

                return list[0].Id;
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