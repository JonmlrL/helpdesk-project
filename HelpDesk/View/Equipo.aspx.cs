using FluentValidation.Results;
using HelpDesk.Commands.Implementation.Device.Commands;
using HelpDesk.Commands.Implementation.Device.Queries;
using HelpDesk.Commands.Implementation.DeviceType.Commands;
using HelpDesk.Commands.Implementation.Stock.Commands;
using HelpDesk.Commands.Interface;
using HelpDesk.Config;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Enums;
using HelpDesk.Mappers;
using HelpDesk.Services.Database.Interface;
using HelpDesk.Validators;
using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HelpDesk.View
{
    public partial class Equipo : Page
    {
        private ICommandQueries<List<EquipoEntity>> querie;
        private ICommand<EquipoEntity> command;
        private IDatabase database;

        protected void Page_Load(object sender, EventArgs e)
        {

            database = DependencyConfig.Resolve<IDatabase>();
            querie = new QuerieDeviceCommand(database);

            var result = querie.Execute();

            if (!IsPostBack)
            {
                ICommand<string> commandDropdown = new FillDeviceDropdownStockCommand(database, EquipoSinSerial, "Nombre");
                commandDropdown.Execute(string.Empty);

                commandDropdown = new FillOtherDeviceDropdownCommand(database, NombreEquipo, "Nombre");
                commandDropdown.Execute(string.Empty);

                commandDropdown = new FillOtherDeviceDropdownCommand(database, NombreEquipoUpdate, "Nombre");
                commandDropdown.Execute(string.Empty);
                NombreEquipoUpdate.Items.Insert(0, new ListItem("Elija una Opcion", "0"));

                EstatusList.DataSource = Enum.GetNames(typeof(EstatusEquipo));
                EstatusList.DataBind();
            }

            deviceTable.DataSource = result;
            deviceTable.DataBind();
        }

        protected void AddSerialDevice(object sender, EventArgs e)
        {
            try
            {
                var entity = DeviceMapper.TextToEntity(txtSerial.Text,(string)Session["User"], txtComentarios.Text, NombreEquipo.SelectedValue, txtModelo.Text);

                var validator = new DeviceValidator();
                ValidationResult result = validator.Validate(entity);

                if (result.IsValid)
                {

                    command = new AddDeviceCommand(database);

                    command.Execute(entity);

                    popupSuccess.Style["display"] = "block";
                    textSuccess.InnerText = "Su equipo ha sido registrada con exito";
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

        protected void AddDevice(object sender, EventArgs e)
        {
            try
            {
                var equipo = EquipoSinSerial.SelectedValue.Split(',');
                var entity = DeviceMapper.TextToEntity(equipo[0], (string)Session["User"], EquipoSinSerial.Text, EquipoSinSerial.SelectedValue, equipo[0]);

                var validator = new DeviceValidator();
                ValidationResult result = validator.Validate(entity);

                if (result.IsValid)
                {

                    command = new AddDeviceWithoutSerialCommand(database);

                    command.Execute(entity);

                    popupSuccess.Style["display"] = "block";
                    textSuccess.InnerText = "Su equipo ha sido registrada con exito";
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

        protected void UpdateDevice(object sender, EventArgs e)
        {
            try
            {
                var entity = DeviceMapper.TextToEntity(Request.Form[txtSerialUpdate.UniqueID],(string)Session["User"],txtComentarioUpdate.Text, NombreEquipoUpdate.SelectedValue, txtModeloUpdate.Text);

                var validator = new DeviceValidator();
                ValidationResult result = validator.Validate(entity);

                if (result.IsValid)
                {
                    command = new UpdateDeviceCommand(database);

                    command.Execute(entity);

                    popupSuccess.Style["display"] = "block";
                    textSuccess.InnerText = "Su equipo ha sido actualizada con exito";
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

        protected void ChangeStatusDevice(object sender, EventArgs e)
        {
            try
            {
                var entity = DeviceMapper.TextToEntity(txtSerialDelete.Value,"", "", Tipo.Value, "");
                entity.TipoEquipo.Id = Int32.Parse(IdEquipo.Value);
                EstatusEquipo estatus;
                Enum.TryParse(EstatusList.SelectedValue, out estatus);
                entity.Estatus = estatus;

                command = new ChangeStatusDeviceCommand(database);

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