using HelpDesk.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace HelpDesk.Mappers
{
    public static class SistemMapper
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
        public static List<SistemaEntity> TableToList(DataSet table)
        {
            var sistemList = table.Tables[0].AsEnumerable()
                                          .Select(dataRow => new SistemaEntity
                                          {
                                              Id = dataRow.Field<int>("Id"),
                                              Descripcion = dataRow.Field<string>("Descripcion"),
                                          }).ToList();
            return sistemList;
        }


        public static SistemaEntity TextToEntity(string descripcion)
        {
            return new SistemaEntity()
            {
                Descripcion = descripcion
            };
        }
    }
}