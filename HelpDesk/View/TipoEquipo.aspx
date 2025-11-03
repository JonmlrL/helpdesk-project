<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TipoEquipo.aspx.cs" Inherits="HelpDesk.View.TipoEquipo" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

        <style>
        body {
            background: rgb(144,180,206);
            background: linear-gradient(90deg, rgba(144,180,206,1) 0%, rgba(216,238,254,1) 85%);
        }
    </style>

     <section class="title">
        <h2>Tipos de Equipos</h2>
    </section>

    <section class="add">
        <div class="no-button" onclick="active()">
            <figure class="add-btn" data-toggle="tooltip" data-placement="left" title="Agregar Tipo de Equipo">
                <div class="first-add" id="first-add"></div>
                <div class="second-add rotate-second-open" id="second-add"></div>
            </figure>
        </div>
    </section>

    <section class="cards" id="cards">
        <asp:Repeater runat="server" ID="DeviceTypeCards">
            <ItemTemplate>
                <article class="card">
                     <div class="img-cards">
                        <figure class="img-cards">
                           
                        </figure>
                    </div>
                    <p id="Id" class="hidden-request"><%#Eval("Id") %></p>
                    <div class="title-cards">
                        <p id="Nombre"><%#Eval("Nombre") %></p>
                    </div>
                    <div class="description-cards">
                        <div class="text-cards">
                             <p>Marca</p>
                        </div>
                        <div class="text-description">
                            <p id="Marca"><%#Eval("Marca") %></p>
                        </div>
                    </div>
                    <div class="actions">
                        <button type="button" id="UpdateBtn" class="no-button update-btn" onclick="actualizar(this)">Actualizar</button>
                    </div>
                </article>
            </ItemTemplate>
        </asp:Repeater>
    </section>

     <section class="pagination">
        <button class="no-button btn-pagination" type="button" onclick="previous()" id="btnPrevious"><</button>
        <input class="text-pagination" id="txtPage" type="text" />
        <button class="no-button btn-pagination" type="button" onclick="next()" id="btnNext">></button>
    </section>


     <div class="modal" id="addModal" tabindex="-1" role="dialog">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <div class="icon-box">
                        <div class="material-icons">
                            <img class="img-add-app" runat="server" src="~/img/add-img.jpg"/>
                        </div>
                    </div>
                    <h4 class="modal-title w-100 modal-tittle-actions">Añadir Tipo de Equipo</h4>
                </div>
                <div class="modal-body input-modal">
                    <div>
                        <p>Nombre</p>
                        <asp:TextBox ID="txtNombre" CssClass="input-text" runat="server"></asp:TextBox>
                    </div>
                    <div>
                        <p>Marca</p>
                        <asp:TextBox ID="txtMarca" CssClass="input-text"  runat="server"></asp:TextBox>
                    </div>
                </div>
                <div class="modal-footer">
                    <asp:Button ID="Button1" runat="server" Text="OK" OnClick="AddDeviceType" CssClass="btn-modal" />
                    <button type="button" class="btn btn-secondary close-modal" data-dismiss="modal" onclick="active()">Cerrar</button>
                </div>
            </div>
        </div>
    </div>

    <div class="modal" id="updateModal" tabindex="-1" role="dialog">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <div class="icon-box">
                        <div class="material-icons">
                            <img class="img-add-app" runat="server" src="~/img/update-img.jpg"/>
                        </div>
                    </div>
                    <h4 class="modal-title w-100 modal-tittle-actions">Actualizar Tipo de USuario</h4>
                </div>
                <div class="modal-body input-modal">
                    <asp:HiddenField ID="IdHidden" runat="server" />
                    <div>
                        <p>Nombre</p>
                        <asp:TextBox ID="txtNombreUpdate" CssClass="input-text" Text="Nombre" runat="server"></asp:TextBox>
                        <asp:HiddenField ID="txtNombreHidden" runat="server" />
                        </div>
                    <div>
                        <p>Marca</p>
                        <asp:TextBox ID="txtMarcaUpdate" CssClass="input-text" Text="Marca" runat="server"></asp:TextBox>
                        <asp:HiddenField ID="txtMarcaHidden" runat="server" />
                    </div>
                </div>
                <div class="modal-footer">
                    <asp:Button ID="Button2" runat="server" Text="OK" OnClick="UpdateDeviceType"  CssClass="btn-modal" />
                    <button type="button" class="btn btn-secondary  close-modal" data-dismiss="modal">Cerrar</button>
                </div>
            </div>
        </div>
    </div>


    <div class="modal modal-confirm" tabindex="-1" role="dialog" id="popupSuccess" runat="server">
        <div class="modal-dialog modal-dialog-confirm" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <div class="icon-box">
                        <div class="material-icons">
                            <svg xmlns="http://www.w3.org/2000/svg" x="0px" y="0px" width="50" height="50" viewBox="0,0,256,256"
                                style="fill: #000000;">
                                <g fill="#82ce34" fill-rule="nonzero" stroke="none" stroke-width="1" stroke-linecap="butt" stroke-linejoin="miter" stroke-miterlimit="10" stroke-dasharray="" stroke-dashoffset="0" font-family="none" font-weight="none" font-size="none" text-anchor="none" style="mix-blend-mode: normal">
                                    <path d="M0,256v-256h256v256z" id="bgRectangle"></path>
                                </g><g fill="#ffffff" fill-rule="nonzero" stroke="none" stroke-width="1" stroke-linecap="butt" stroke-linejoin="miter" stroke-miterlimit="10" stroke-dasharray="" stroke-dashoffset="0" font-family="none" font-weight="none" font-size="none" text-anchor="none" style="mix-blend-mode: normal"><g transform="scale(10.66667,10.66667)"><path d="M20.29297,5.29297l-11.29297,11.29297l-4.29297,-4.29297l-1.41406,1.41406l5.70703,5.70703l12.70703,-12.70703z"></path>
                                </g>
                                </g>
                            </svg>
                        </div>
                    </div>
                    <h4 class="modal-title w-100">¡Operación Exitosa!</h4>
                </div>
                <div class="modal-body">
                    <p class="text-center" id="textSuccess" runat="server"></p>
                </div>
                <div class="modal-footer">
                    <a class="btn btn-success btn-block" runat="server" href="~/View/TipoEquipo">OK</a>
                </div>
            </div>
        </div>
    </div>


    <div class="modal modal-error" tabindex="-1" role="dialog" id="popupError" runat="server">
        <div class="modal-dialog modal-dialog-confirm" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <div class="icon-box">
                        <div class="material-icons">
                            <img src="data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAADwAAAA8CAYAAAA6/NlyAAAACXBIWXMAAAsTAAALEwEAmpwYAAADh0lEQVR4nO2b/UvUYBzA7+9Ky5CiJAzne4ZXloKJlBD2RoEhhVChidALhVb+lGVBqQi+leYblb0oaEmZ+W6y7Xbb3e1uzzee/ZLXTvZs95zbzn3ggWO757vvhz377tmzOw/L7IKd1DxWJ+AKM+4ZBndIM+41DLYsWnxFAcjD/YB8nNrk4T51W1JWab6iQJX8H8RzwFfkJ5+w/GEEtgLvSyph//Vq0MN/rTpJhPPSQFmc1xVWlheAzU9zvrD0qAlIkVqanC3MHT8ESBSIhZEkAn8i07nCod7XYJRQzytnCvvOlgAgxbAw7uM7V+ow4ewUCE99ArOEp7+qMRwjLDZchXgR62ucIcwVpoOyvhK3sLKxBtyRdPsLB9pagBaBp832FubLGEDBADVhJIeAL8+xr7A8MgC0wU9XthQWrlRCohBqzthMOCcVInPfdRNX1lch/Hk8quFteuDY+Bi2EZbu3yI6U6HuF5q+oe6XRH2lezftIcwVH1Af4omE+zq1wv2dRH2RwAPnzbBeONjxDEiRh3o0/eWhXuL+wY42a4V9p4sAImFy4bG3WuHxQeL+oCjgqyq2Tjg8MWpsjjwxGiPGmLEYX95bI+yvu2goUTXZyY9a4akJw3H8dRe2WTgvDZSleePCM5OaWJGZKcNxlJVFYPP3bp9woPUumCHy45tW+Kf+/TsWgdY72yPMl2QCEv3mhBfmNPGUhV+mYqGABPzJw4kXDg10gVmU1SWt8Nqy6Xj4Hp5QYeF8GQBC5oXZP5qYiN0wHQ/nIlwqT5BwdoqpAhOVn1/QChtY1YxFZHYa2OxU+sJiYy3ETVgG/43LUQ1vixfxdi1dYa5oHygb62BX8GXBHd1PTzjY/gTsTuD5YzrC/Kk8ADn+YZdwwjLRu2aP3hfwhJ8muHDhmLjhzzSJ9XDCGhHGSys0wZMMrvjgv9rgzSB6s0hzOciz5c7c3RCZm6WajNTcGNfbRRIiv38Cm7vHuLD0sAFosx3C6nEe1BsT5o5lABJ81BPBc+nNyzSJGNIYnDt2YEmFg13t1JOIKlrjg2qjXbQ2gx1YEmFflVddSnE86nKQV19Yfke+qGZ35KFefeFEXLtWgQSeQFgSIVlAokAwpEffwI4a0nxlYVIMa/wzR740i+y2xJdlqcXL7NqVleCc8ZmNJcu6fwFgkr95rE7AFWbcMwzukGbcaxjcosXErtJ/AaCrqG0sT8NaAAAAAElFTkSuQmCC">
                        </div>
                    </div>
                    <h4 class="modal-title w-100">¡Ha Ocurrido un error!</h4>
                </div>
                <div class="modal-body">
                    <p class="text-center" id="textError" runat="server"></p>
                </div>
                <div class="modal-footer">
                    <button class="btn btn-danger btn-block" type="button" onclick="closeModal()">OK</button>
                </div>
            </div>
        </div>
    </div>


    <script src="../Scripts/script.js"></script>
    <script src="../Scripts/paginationCards.js"></script>
    <script>
        function actualizar(elemento) {

            var card = elemento.parentNode.parentNode;
            var id = card.querySelector("#Id");
            var nombre = card.querySelector("#Nombre");
            var marca = card.querySelector("#Marca");


            var nombreInput = document.getElementById("<%= txtNombreUpdate.ClientID %>");
            var idInput = document.getElementById("<%= IdHidden.ClientID %>");
            var nombreInputHidden = document.getElementById("<%= txtNombreHidden.ClientID %>");
            var marcaInput = document.getElementById("<%= txtMarcaUpdate.ClientID %>");
            var marcaInputHidden = document.getElementById("<%= txtMarcaHidden.ClientID %>");

            nombreInput.value = nombre.innerHTML;
            nombreInputHidden.value = nombre.innerHTML;
            marcaInput.value = marca.innerHTML;
            marcaInputHidden.value = marca.innerHTML;
            idInput.value = id.innerHTML;

            $('#updateModal').modal('show');
        }

        function closeModal() {
            var popup = document.getElementById("<%= popupError.ClientID %>");
            popup.style["display"] = "none";
        }
    </script>
</asp:Content>
