using FluentValidation.Results;
using HelpDesk.Commands.Implementation.Assignment.Commands;
using HelpDesk.Commands.Implementation.Device.Commands;
using HelpDesk.Commands.Implementation.Request.Commands;
using HelpDesk.Commands.Implementation.Request.Queries;
using HelpDesk.Commands.Implementation.Users.Commands;
using HelpDesk.Commands.Interface;
using HelpDesk.Config;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Enums;
using HelpDesk.Mappers;
using HelpDesk.Reports;
using HelpDesk.Services.Database.Interface;
using HelpDesk.Validators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HelpDesk.View
{
    public partial class SolicitudAsignacion : Page
    {
        private ICommandQueries<List<SolicitudEquipoEntity>> queriesolicitud;
        private ICommand<SolicitudEntity> commandRequest;
        private ICommand<SolicitudEquipoEntity> commandRequestEquipo;
        private IDatabase database;
        public string permissions;

        protected void Page_Load(object sender, EventArgs e)
        {
            database = DependencyConfig.Resolve<IDatabase>();
            if (Session["Permiso"].ToString().Contains("ver todas las solicitudes"))
            {
                queriesolicitud = new QuerieRequestAssignmentCommand(database, EstatusSolicitud.PorAsignar);
            }
            else
            {
                var completeCommand = " and LOWER(so.Username) = LOWER('" + Session["User"].ToString() + "')";
                queriesolicitud = new QuerieRequestAssignmentEspecificUserCommand(database, EstatusSolicitud.PorAsignar,completeCommand);
            }

            

            var result = queriesolicitud.Execute();

            if (!IsPostBack)
            {

                ICommand<string> commandDropdown = new FillDeviceDropdownCommand(database, DeviceDropDown, "Serial");
                commandDropdown.Execute(string.Empty);

                commandDropdown = new FillDeviceListBoxCommand(database, Device, "Nombre");
                commandDropdown.Execute(string.Empty);

                commandDropdown = new FillAllUserDropdownCommand(database, Users, "Username");
                commandDropdown.Execute(string.Empty);
            }

            var commandList = new QuerieAssigmentByRequestCommand(database);
            commandList.Execute(result);

            Cards.DataSource = result;
            Cards.DataBind();
            permissions = (string)Session["Permiso"];
        }

        protected void AddRequest(object sender, EventArgs e)
        {
            try
            {
                var botonElegido = TipoGroupPanel.Controls.OfType<RadioButton>().FirstOrDefault(r => r.Checked);
                List<ListItem> selected = Device.Items.Cast<ListItem>().Where(li => li.Selected).ToList();
                var entityRequest = RequestMapper.TextToEntityDevice(TituloDevice.Text, DetalleDevice.Text, (string)Session["User"], botonElegido.Text, selected, Users.SelectedValue);

                
                var validator = new RequestValidator();
                ValidationResult result = validator.Validate(entityRequest);

                if (result.IsValid)
                {

                    commandRequest = new AddRequestAsignmentDeviceCommand(database, entityRequest.UsuarioAsig.Username);

                    commandRequest.Execute(entityRequest);

                    popupSuccess.Style["display"] = "block";
                    textSuccess.InnerText = "Su solicitud ha sido registrada con exito";
                    popupError.Style["display"] = "none";
                }
                else
                {
                    throw new ValidatorException(result);
                }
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

        protected void AddAssignment(object sender, EventArgs e)
        {
            try
            {
                var botonElegido = TipoAssigPanel.Controls.OfType<RadioButton>().FirstOrDefault(r => r.Checked);
                var entityRequest = RequestDeviceMapper.TextToEntityDevice(Request.Form[TituloInfo.UniqueID], Request.Form[DetalleInfo.UniqueID], Request.Form[UserInfo.UniqueID], Request.Form[ComentariosInfo.UniqueID]);
                entityRequest.Id = Int32.Parse(Request.Form[CodigoInfo.UniqueID]);
                List<ListItem> selected = DeviceDropDown.Items.Cast<ListItem>().Where(li => li.Selected).ToList();

                foreach (var item in selected)
                {
                    var entityAssignment = AssignmentMapper.TextToEntity(botonElegido.Text, Request.Form[UserAsigInfo.UniqueID], item.Value);
                    entityRequest.Asignacion = entityAssignment;


                    var validator = new AssignmentValidator();
                    ValidationResult result = validator.Validate(entityAssignment);

                    if (result.IsValid)
                    {

                        commandRequestEquipo = new AddAssignmentCommand(database);

                        commandRequestEquipo.Execute(entityRequest);

                        var filename = "Asignación/Préstamo de Equipos " + entityRequest.Asignacion.User.Username;
                        var pdfBytes = AsignacionPrestamoEquipo.GeneratePDF(entityRequest, filename);
                        Response.Clear();
                        Response.ContentType = "application/pdf";
                        Response.AddHeader("Content-Disposition", "attachment;filename = " + filename + ".pdf");
                        Response.OutputStream.Write(pdfBytes, 0, pdfBytes.Length);
                        Response.End();
                    }
                    else
                    {
                        throw new ValidatorException(result);
                    }
                }
              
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

        protected void ShowFinalizado(object sender, EventArgs e)
        {
            try
            {
                if (Session["Permiso"].ToString().Contains("ver todas las solicitudes"))
                {
                    queriesolicitud = new QuerieRequestAssignmentCommand(database, EstatusSolicitud.Finalizado);
                }
                else
                {
                    var completeCommand = " and LOWER(so.Username) = LOWER('" + Session["User"].ToString() + "')";
                    queriesolicitud = new QuerieRequestAssignmentEspecificUserCommand(database, EstatusSolicitud.Finalizado, completeCommand);
                }

                var result = queriesolicitud.Execute();

                var commandList = new QuerieAssigmentByRequestCommand(database);
                commandList.Execute(result);


                Cards.DataSource = null;
                Cards.DataSource = result;
                Cards.DataBind();
                popupError.Style["display"] = "none";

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

        protected void ShowRechazado(object sender, EventArgs e)
        {
            try
            {
                if (Session["Permiso"].ToString().Contains("ver todas las solicitudes"))
                {
                    queriesolicitud = new QuerieRequestAssignmentCommand(database, EstatusSolicitud.Rechazado);
                }
                else
                {
                    var completeCommand = " and LOWER(so.Username) = LOWER('" + Session["User"].ToString() + "')";
                    queriesolicitud = new QuerieRequestAssignmentEspecificUserCommand(database, EstatusSolicitud.Rechazado, completeCommand);
                }

                var result = queriesolicitud.Execute();

                var commandList = new QuerieAssigmentByRequestCommand(database);
                commandList.Execute(result);


                Cards.DataSource = null;
                Cards.DataSource = result;
                Cards.DataBind();
                popupError.Style["display"] = "none";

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

        protected void Rechazar(object sender, EventArgs e)
        {
            try
            {
                var entityRequest = RequestDeviceMapper.TextToEntityDevice("", "", "", ComentariosRechazo.Text);
                entityRequest.Id = Int32.Parse(DeclineId.Value);

                var entityAssignment = AssignmentMapper.TextToEntity("", DeclineUser.Value, "");
                entityRequest.Asignacion = entityAssignment;


                commandRequestEquipo = new ChangeStatusDeclineRequestCommand(database, EstatusSolicitud.Rechazado);

                commandRequestEquipo.Execute(entityRequest);

                popupSuccess.Style["display"] = "block";
                textSuccess.InnerText = "La asignación ha sido rechazada con exito";
                popupError.Style["display"] = "none";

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

        protected void Wait(object sender, EventArgs e)
        {
            try
            {
                var entityRequest = RequestDeviceMapper.TextToEntityDevice("", "", "", ComentariosWait.Text);
                entityRequest.Id = Int32.Parse(IdWait.Value);

                var entityAssignment = AssignmentMapper.TextToEntity("", UserWait.Value, "");
                entityRequest.Asignacion = entityAssignment;


                commandRequestEquipo = new ChangeStatusDeclineRequestCommand(database, EstatusSolicitud.EnEspera);

                commandRequestEquipo.Execute(entityRequest);

                popupSuccess.Style["display"] = "block";
                textSuccess.InnerText = "La asignación ha sido puesta en espera con exito";
                popupError.Style["display"] = "none";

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

        protected void ShowEnEspera(object sender, EventArgs e)
        {
            try
            {
                if (Session["Permiso"].ToString().Contains("ver todas las solicitudes"))
                {
                    queriesolicitud = new QuerieRequestAssignmentCommand(database, EstatusSolicitud.EnEspera);
                }
                else
                {
                    var completeCommand = " and LOWER(so.Username) = LOWER('" + Session["User"].ToString() + "')";
                    queriesolicitud = new QuerieRequestAssignmentEspecificUserCommand(database, EstatusSolicitud.EnEspera, completeCommand);
                }

                var result = queriesolicitud.Execute();

                var commandList = new QuerieAssigmentByRequestCommand(database);
                commandList.Execute(result);


                Cards.DataSource = null;
                Cards.DataSource = result;
                Cards.DataBind();
                popupError.Style["display"] = "none";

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