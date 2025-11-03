using HelpDesk.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace HelpDesk.Mappers
{
    public static class ProblemMapper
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
        public static List<ProblemaFrecuenteEntity> TableToList(DataSet table)
        {
            var deviceTypeList = table.Tables[0].AsEnumerable()
                                          .Select(dataRow => new ProblemaFrecuenteEntity
                                          {
                                              Id = dataRow.Field<int>("Id"),
                                              Nombre = dataRow.Field<string>("Nombre"),
                                              Descripcion = dataRow.Field<string>("Descripcion"),
                                              Solucion = dataRow.Field<string>("Solucion"),
                                          }).ToList();
            return deviceTypeList;
        }


        public static ProblemaFrecuenteEntity TextToEntity(string name, string descripcion, string solucion)
        {
            return new ProblemaFrecuenteEntity()
            {
                Nombre = name,
                Descripcion = descripcion,
                Solucion = solucion,
            };
        }
    }
}