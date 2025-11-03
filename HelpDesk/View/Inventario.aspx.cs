using FluentValidation.Results;
using HelpDesk.BussinessLogic;
using HelpDesk.Commands.Implementation.DeviceType.Commands;
using HelpDesk.Commands.Implementation.Stock.Commands;
using HelpDesk.Commands.Implementation.Stock.Queries;
using HelpDesk.Commands.Interface;
using HelpDesk.Config;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Mappers;
using HelpDesk.Services.Database.Interface;
using HelpDesk.Validators;
using System;
using System.Collections.Generic;
using System.Web.UI;

namespace HelpDesk.View
{
    public partial class Inventario : Page
    {
        private ICommandQueries<List<InventarioEntity>> querie;
        private ICommand<InventarioEntity> command;
        private IDatabase database;
        private StockLogic stockLogic;

        protected void Page_Load(object sender, EventArgs e)
        {

            database = DependencyConfig.Resolve<IDatabase>();
            querie = new QuerieStockCommand(database);

          /*  if (!IsPostBack)
            {
                ICommand<string> commandDropdown = new FillDeviceDropdownStockCommand(database, Equipo, "Nombre");
                commandDropdown.Execute(string.Empty);

                commandDropdown = new FillDeviceDropdownStockCommand(database, EquipoSubtract, "Nombre");
                commandDropdown.Execute(string.Empty);
            }*/
           
            var result = querie.Execute();

            stockTable.DataSource = result;
            stockTable.DataBind();
        }

        /*protected void AddStock(object sender, EventArgs e)
        {
            try
            {
                var entity = StockMapper.TextToEntity(Int32.Parse(cant.Value), (string)Session["User"], Equipo.SelectedValue);

                var validator = new StockValidator();
                ValidationResult result = validator.Validate(entity);

                if (result.IsValid)
                {

                    var devicelogic = new DeviceTypeLogic(database);

                    var cod = devicelogic.GetCod(entity.Equipo);
                    entity.Equipo.Id = cod;

                    command = new UpdateStockCommand(database, "+");

                    command.Execute(entity);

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

        protected void DeleteItem(object sender, EventArgs e)
        {
            try
            {
                var entity = StockMapper.TextToEntity(Int32.Parse(cantSubtract.Value), (string)Session["User"], EquipoSubtract.SelectedValue);

                var validator = new StockValidator();
                ValidationResult result = validator.Validate(entity);

                if (result.IsValid)
                {

                    var devicelogic = new DeviceTypeLogic(database);

                    var cod = devicelogic.GetCod(entity.Equipo);
                    entity.Equipo.Id = cod;

                    stockLogic = new StockLogic(database);

                    stockLogic.ValidateDelete(entity);

                    command = new UpdateStockCommand(database, "-");

                    command.Execute(entity);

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
        }*/
    }
}