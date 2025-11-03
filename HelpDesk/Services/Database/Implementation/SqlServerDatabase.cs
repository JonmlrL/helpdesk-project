using HelpDesk.CustomExceptions;
using HelpDesk.Services.Database.Interface;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;

namespace HelpDesk.Services.Database.Implementation
{
    public class SQLServerDatabase : IDatabase
    {
        private readonly string _connectionString = WebConfigurationManager.ConnectionStrings["BD_PRIVILEGIOSConnectionString"].ToString();
        private SqlDataAdapter _adapter;
        private readonly SqlConnection _conexion;

        public SQLServerDatabase()
        {
            try
            {
                _conexion = new SqlConnection(_connectionString);
                _conexion.Open();
            }
            catch (Exception ex)
            {
                throw new CustomException("Disculpe ha ocurrido un error conectando con el servidor " + ex.Message);
            }
        }

        public void CloseConnection()
        {
            try
            {
                _conexion.Close();
            }
            catch (Exception ex)
            {
                throw new CustomException("Disculpe ha ocurrido un error conectando con el servidor " + ex.Message);
            }
        }

        public DataSet select(string command, string tabla)
        {
            try
            {
                DataSet dataSet = new DataSet();
                _adapter = new SqlDataAdapter(command, _conexion);
                _adapter.Fill(dataSet, tabla);
                return dataSet;
            }
            catch (Exception ex)
            {
                throw new CustomException("Disculpe ha ocurrido un error " + ex.Message);
            }
        }

        public void insert(string command)
        {
            try
            {
                _adapter.InsertCommand = new SqlCommand(command, _conexion);
                _adapter.InsertCommand.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new CustomException("Disculpe ha ocurrido un error " + ex.Message);
            }
        }

        public void update(string command)
        {
            try
            {
                _adapter.UpdateCommand = new SqlCommand(command, _conexion);
                _adapter.UpdateCommand.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new CustomException("Disculpe ha ocurrido un error " + ex.Message);
            }

        }

        public void delete(string command)
        {
            try
            {
                _adapter.DeleteCommand = new SqlCommand(command, _conexion);
                _adapter.DeleteCommand.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new CustomException("Disculpe ha ocurrido un error " + ex.Message);
            }

        }
    }
}