using HelpDesk.Entities;
using HelpDesk.Enums;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace HelpDesk.Mappers
{
    public static class DeviceTypeMapper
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
        public static List<TipoEquipoEntity> TableToList(DataSet table)
        {
            var deviceTypeList = table.Tables[0].AsEnumerable()
                                          .Select(dataRow => new TipoEquipoEntity
                                          {
                                              Id = dataRow.Field<int>("Id"),
                                              Nombre = dataRow.Field<string>("Nombre"),
                                              Marca = dataRow.Field<string>("Marca"),
                                          }).ToList();
            return deviceTypeList;
        }


        public static List<TipoEquipoEntity> TableToListUnic(DataSet table)
        {
            var deviceTypeList = table.Tables[0].AsEnumerable()
                                          .Select(dataRow => new TipoEquipoEntity
                                          {
                                              Nombre = dataRow.Field<string>("Nombre") + "," + dataRow.Field<string>("Marca"),
                                          }).ToList();
            return deviceTypeList;
        }


        public static TipoEquipoEntity TextToEntity(int id, string name, string marca)
        {
            return new TipoEquipoEntity()
            {
                Id = id,
                Nombre = name,
                Marca = marca,
            };
        }
    }
}