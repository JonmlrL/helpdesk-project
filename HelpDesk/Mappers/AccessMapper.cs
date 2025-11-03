using HelpDesk.Entities;
using HelpDesk.Enums;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace HelpDesk.Mappers
{
    public static class AccessMapper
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
        public static List<AccesoEntity> TableToList(DataSet table)
        {
            var deviceTypeList = table.Tables[0].AsEnumerable()
                                          .Select(dataRow => new AccesoEntity
                                          {
                                              Acceso = dataRow.Field<bool>("acceso") ? Estatus.Activo : Estatus.Inactivo,
                                              TipoUsuario = dataRow.Field<string>("tipo"),
                                              Permiso = new PermisoEntity
                                              {
                                                  Descripcion = dataRow.Field<string>("permiso"),
                                              }
                                          }).ToList();
            return deviceTypeList;
        }


        public static AccesoEntity TextToEntity(Estatus estatus, string tipo, string descripcion)
        {
            return new AccesoEntity()
            {
                Acceso = estatus,
                TipoUsuario = tipo,
                Permiso = new PermisoEntity
                {
                    Descripcion = descripcion
                }
            };
        }
    }
}