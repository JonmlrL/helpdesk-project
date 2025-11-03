using HelpDesk.Commands.Implementation.Assignment.Queries;
using HelpDesk.Commands.Implementation.Request.Commands;
using HelpDesk.Commands.Interface;
using HelpDesk.Config;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Enums;
using HelpDesk.Mappers;
using HelpDesk.Services.Database.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HelpDesk.View
{
    public partial class AsignacionInactiva : System.Web.UI.Page
    {
        private ICommandQueries<List<AsignacionEntity>> querie;
        private IDatabase database;

        protected void Page_Load(object sender, EventArgs e)
        {
            database = DependencyConfig.Resolve<IDatabase>();
            querie = new QuerieAssignmentOFFCommand(database);

            var result = querie.Execute();

            AssignmentsTable.DataSource = result;
            AssignmentsTable.DataBind();
        }
    }
}