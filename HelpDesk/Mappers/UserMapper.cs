using HelpDesk.Entities;
using HelpDesk.Enums;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace HelpDesk.Mappers
{
    public static class UserMapper
    {
        /// <summary>
        ///     Mapea un DataSet a una lista de empleados activos
        /// </summary>
        /// <remarks>
        ///     ## Parameters
        ///         - table: DataSet con la información
        /// </remarks>
        /// <returns>
        ///     ## Success
        ///         Lista de empleados activos
        ///     ## Failed
        ///         -
        /// </returns>
        /// 
        public static List<UserEntity> TableToList(DataSet table)
        {
            var list = table.Tables[0].AsEnumerable()
                                          .Select(dataRow => new UserEntity
                                          {
                                              Username = dataRow.Field<string>("Username"),
                                              CodEmpleado = dataRow.Field<string>("CodEmpleado"),
                                          }).ToList();
            return list;
        }

        public static List<UserEntity> TableToListLogin(DataSet table)
        {
            var list = table.Tables[0].AsEnumerable()
                                          .Select(dataRow => new UserEntity
                                          {
                                              Username = dataRow.Field<string>("Username"),
                                              TipoUsuario = dataRow.Field<string>("Descripcion"),
                                              Estatus = dataRow.Field<bool>("Estatus") ? Estatus.Activo : Estatus.Inactivo,
                                          }).ToList();
            return list;
        }


        public static UserEntity TextToEntity(string username, string pass)
        {
            return new UserEntity()
            {
                Username = username,
                Password = pass
            };
        }
    }
}