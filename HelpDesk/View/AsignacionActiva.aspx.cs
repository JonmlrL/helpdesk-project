using HelpDesk.Commands.Implementation.Assignment.Queries;
using HelpDesk.Commands.Implementation.Request.Commands;
using HelpDesk.Commands.Interface;
using HelpDesk.Config;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Mappers;
using HelpDesk.Services.Database.Interface;
using System;
using System.Collections.Generic;
using System.Web.UI;

namespace HelpDesk.View
{
    public partial class AsignacionActiva : Page
    {
        private ICommandQueries<List<AsignacionEntity>> querie;
        private ICommand<AsignacionEntity> command;
        private IDatabase database;

        protected void Page_Load(object sender, EventArgs e)
        {
            database = DependencyConfig.Resolve<IDatabase>();
            querie = new QuerieAssignmentCommand(database);

            var result = querie.Execute();

            AssignmentsTable.DataSource = result;
            AssignmentsTable.DataBind();

        }

        protected void ChangeStatusDevice(object sender, EventArgs e)
        {
            try
            {
                var entity = AssignmentMapper.TextToEntityStatus(SerialDelete.Value, IdDelete.Value);

                command = new ChangeStatusCommand(database);

                command.Execute(entity);

                popupSuccess.Style["display"] = "block";
                textSuccess.InnerText = "Su equipo ha sido eliminada con exito";
                popupError.Style["display"] = "none";
            }
            catch (ValidatorException ex)
            {
                popupError.Style["display"] = "block";
                textError.InnerText = ex._errorMessage;
            }
            catch (CustomException ex)
            {
                popupError.Style["display"] = "block";
                textError.InnerText = ex._errorMessage;
            }
            catch (Exception)
            {
                popupError.Style["display"] = "block";
                textError.InnerText = "Disculpe ha ocurrido un error por favor intente más tarde";
            }
        }
    }
}