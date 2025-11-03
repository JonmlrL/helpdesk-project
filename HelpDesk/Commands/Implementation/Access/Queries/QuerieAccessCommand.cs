using HelpDesk.BussinessLogic;
using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Mappers;
using HelpDesk.Services.Database.Interface;
using System;
using System.Collections.Generic;

namespace HelpDesk.Commands.Implementation.Access.Queries
{
    public class QuerieAccessCommand : ICommandQueries<List<AccesoEntity>>
    {
        private readonly IDatabase _database;
        private string command = string.Empty;

        public QuerieAccessCommand(IDatabase database)
        {
            _database = database;
        }


        List<AccesoEntity> ICommandQueries<List<AccesoEntity>>.Execute()
        {
            try
            {
                command = "select acceso, t.descripcion as tipo, p.Descripcion as permiso" +
                    " from acceso a, TIPOUSUARIO t, PERMISO p, SISTEMA s " +
                    "where a.IdPermiso = p.Id and a.IdTipoUsuario = t.Id " +
                    "and s.Id = p.IdSistema and s.Descripcion = 'HelpDesk'";

                var result = _database.select(command, "acceso");

                return AccessMapper.TableToList(result);
            }
            catch(Exception)
            {
                throw new CustomException("Disculpe ha ocurrido un error conectando con el servidor, intente más tarde");
            }
        }
    }
}