using HelpDesk.Entities;
using HelpDesk.Enums;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace HelpDesk.Mappers
{
    public static class FileMapper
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
        public static List<AdjuntoEntity> TableToList(DataSet table)
        {
            var list = table.Tables[0].AsEnumerable()
                                          .Select(dataRow => new AdjuntoEntity
                                          {
                                              Descripcion = dataRow.Field<string>("Descripcion"),
                                              NombreDoc = dataRow.Field<string>("NombreDocumento"),
                                          }).ToList();
            return list;
        }


        public static AdjuntoEntity TextToEntity(string nombre, string descripcion)
        {
            return new AdjuntoEntity()
            {
                Descripcion = descripcion,
                NombreDoc = nombre,
            };
        }
    }
}