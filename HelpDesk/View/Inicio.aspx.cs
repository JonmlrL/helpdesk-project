using HelpDesk.Commands.Implementation.Request.Queries;
using HelpDesk.Commands.Interface;
using HelpDesk.Config;
using HelpDesk.Enums;
using HelpDesk.Services.Database.Interface;
using System;
using System.Web.UI;

namespace HelpDesk.View
{
    public partial class Inicio : Page
    {
        private ICommandQueries<int> querie;
        private IDatabase database;
        private int total;
        public string progressfinished, progresspending, progressreview, progressclose, progressdiscard, progresswait;
        private double percent;
        public string permissions;

        protected void Page_Load(object sender, EventArgs e)
        {
            database = DependencyConfig.Resolve<IDatabase>();

            querie = new QuerieAllRequestCommand(database);

            total = querie.Execute();

            querie = new QuerieRequestFinishedCommand(database);

            var count = querie.Execute();

            finalizados.InnerText = count.ToString() +" de "+ total.ToString();
            percent = (double)count / total * 100;
            progressfinished = Math.Round(percent, 2).ToString().Replace(',', '.');

            querie = new QuerieRequestPendingCommand(database);

            count = querie.Execute();

            pendientes.InnerText = count.ToString() + " de " + total.ToString();
            percent = (double)count / total * 100;
            progresspending = Math.Round(percent, 2).ToString().Replace(',', '.');

            querie = new QuerieRequestStatusCommand(database, EstatusSolicitud.Revisión);

            count = querie.Execute();

            revision.InnerText = count.ToString() + " de " + total.ToString();
            percent = (double)count / total * 100;
            progressreview = Math.Round(percent, 2).ToString().Replace(',', '.');

            querie = new QuerieRequestStatusCommand(database, EstatusSolicitud.Cerrado);

            count = querie.Execute();

            cerradas.InnerText = count.ToString() + " de " + total.ToString();
            percent = (double)count / total * 100;
            progressclose = Math.Round(percent, 2).ToString().Replace(',', '.');

            querie = new QuerieRequestStatusCommand(database, EstatusSolicitud.Cerrado);

            count = querie.Execute();

            espera.InnerText = count.ToString() + " de " + total.ToString();
            percent = (double)count / total * 100;
            progresswait = Math.Round(percent, 2).ToString().Replace(',', '.');

            querie = new QuerieRequestStatusCommand(database, EstatusSolicitud.Rechazado);

            count = querie.Execute();

            rechazadas.InnerText = count.ToString() + " de " + total.ToString();
            percent = (double)count / total * 100;
            progressdiscard = Math.Round(percent, 2).ToString().Replace(',', '.');
        }
    }
}