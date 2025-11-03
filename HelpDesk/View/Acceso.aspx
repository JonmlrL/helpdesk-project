<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Acceso.aspx.cs" Inherits="HelpDesk.View.Acceso" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <section class="title">
        <h2>Accesos</h2>
    </section>

    <section class="add">
        <div class="no-button" onclick="active()">
            <figure class="add-btn" data-toggle="tooltip" data-placement="left" title="Añadir un acceso">
                <div class="first-add" id="first-add"></div>
                <div class="second-add rotate-second-open" id="second-add"></div>
            </figure>
        </div>
    </section>


    <!-- Lista de Permisos -->
    <div class="table-responsive">
        <asp:Repeater runat="server" ID="AccessTable">

            <HeaderTemplate>
                <table class="table table-sm" id="myTable">
                    <tr class="title-table">
                        <th scope="col">TIPO USUARIO</th>
                        <th scope="col">PERMISO</th>
                        <th scope="col">ESTATUS</th>
                        <!-- Operaciones que pueda realizar con el registro -->
                        <th scope="col">ACCIONES</th>
                    </tr>
            </HeaderTemplate>

            <ItemTemplate>
                <tr class="content-table">
                    <td><%#Eval("TipoUsuario") %></td>
                    <td><%#Eval("Permiso.Descripcion") %></td>
                    <td><%#Eval("Acceso") %></td>
                    <!-- Acciones de actualizar y eliminar el registro seleccionado  -->
                    <td class="acciones">
                        <!-- Botón que abre el modal y llena los campos para actualizar el registro -->
                        <button type="button" onclick="actualizar(this)" class="btn  btn-secondary btn-actualizar" data-toggle="tooltip" data-placement="top" title="Modificar permiso">
                            <img width="30" height="30" src="https://img.icons8.com/ios-glyphs/30/pencil--v1.png" alt="pencil--v1" /></button>
                        <!-- Botón que abre el modal y eliminar el registro -->
                        <button id="eliminarBtn" type="button" onclick="eliminar(this)" class="btn  btn-secondary btn-eliminar" data-toggle="tooltip" data-placement="top" title="Eliminar permiso">
                        <img width="30" height="30" src="https://img.icons8.com/ios-glyphs/30/filled-trash.png" alt="filled-trash" /></button>
                    </td>
                </tr>
            </ItemTemplate>

            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
    </div>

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
                            <img class="img-add-app" runat="server" src="~/img/add-img.jpg" />
                        </div>
                    </div>
                    <h4 class="modal-title w-100 modal-tittle-actions">Añadir Permiso</h4>
                </div>

                <div class="modal-body input-modal">
                    <div>
                        <p class="title-text">Tipo de Usuario</p>
                        <asp:DropDownList ID="TipoUsuario" CssClass="input-text" runat="server"></asp:DropDownList>
                    </div>

                    <div>
                        <p class="title-text">Permiso</p>
                        <asp:DropDownList ID="Permisos" CssClass="input-text" runat="server"></asp:DropDownList>
                    </div>

                    <div>
                        <p class="title-text">Estatus</p>
                        <asp:CheckBox ID="EstatusBox" runat="server" />
                    </div>
                </div>

                <div class="modal-footer">
                    <asp:Button ID="Button1" runat="server" Text="OK" OnClick="AddAccess" CssClass="btn-modal" />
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
                            <img class="img-add-app" runat="server" src="~/img/update-img.jpg" />
                        </div>
                    </div>
                    <h4 class="modal-title w-100 modal-tittle-actions">Actualizar Permiso</h4>
                </div>

                <div class="modal-body input-modal">

                    <div>
                        <p class="title-text">Tipo de Usuario</p>
                        <asp:TextBox ID="TipoUsuarioUpdate" CssClass="input-text" Text="Descripción" runat="server" ReadOnly="true"></asp:TextBox>
                        <asp:HiddenField ID="TipoUsuarioHidden" runat="server" />
                    </div>

                    <div>
                        <p class="title-text">Permiso</p>
                        <asp:TextBox ID="PermisoUpdate" CssClass="input-text" Text="Descripción" runat="server" ReadOnly="true"></asp:TextBox>
                        <asp:HiddenField ID="PermisoHidden" runat="server" />
                    </div>

                    <div>
                        <p class="title-text">Estatus</p>
                        <asp:CheckBox ID="AccessUpdate" runat="server" />
                    </div>

                </div>

                <div class="modal-footer">
                    <asp:Button ID="Button2" runat="server" Text="OK" OnClick="UpdateAccess" CssClass="btn-modal" />
                    <button type="button" class="btn btn-secondary close-modal" data-dismiss="modal">Cerrar</button>
                </div>
            </div>
        </div>
    </div>


    <div class="modal modal-delete" id="deleteModal" tabindex="-1" role="dialog">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                
                <div class="modal-header">
                    <div class="icon-box">
                        <div class="material-icons">
                            <svg xmlns="http://www.w3.org/2000/svg" x="0px" y="0px" width="96" height="96" viewBox="0,0,256,256"
                                style="fill: #000000;">
                                <g fill="#ffffff" fill-rule="nonzero" stroke="none" stroke-width="1" stroke-linecap="butt" stroke-linejoin="miter" stroke-miterlimit="10" stroke-dasharray="" stroke-dashoffset="0" font-family="none" font-weight="none" font-size="none" text-anchor="none" style="mix-blend-mode: normal">
                                    <path d="M0,256v-256h256v256z" id="bgRectangle"></path>
                                </g><g fill="#f15e5e" fill-rule="nonzero" stroke="none" stroke-width="1" stroke-linecap="butt" stroke-linejoin="miter" stroke-miterlimit="10" stroke-dasharray="" stroke-dashoffset="0" font-family="none" font-weight="none" font-size="none" text-anchor="none" style="mix-blend-mode: normal"><g transform="scale(4,4)"><path d="M32,10c-12.15,0 -22,9.85 -22,22c0,12.15 9.85,22 22,22c12.15,0 22,-9.85 22,-22c0,-12.15 -9.85,-22 -22,-22zM32,14c9.941,0 18,8.059 18,18c0,9.941 -8.059,18 -18,18c-9.941,0 -18,-8.059 -18,-18c0,-9.941 8.059,-18 18,-18zM25.63672,23.63672c-0.51175,0 -1.02356,0.19544 -1.41406,0.58594c-0.781,0.781 -0.781,2.04712 0,2.82813l4.94922,4.94922l-4.94922,4.94922c-0.781,0.781 -0.781,2.04713 0,2.82813c0.781,0.781 2.04712,0.781 2.82813,0l4.94922,-4.94922l4.94922,4.94922c0.781,0.781 2.04713,0.781 2.82813,0c0.781,-0.781 0.781,-2.04713 0,-2.82812l-4.94922,-4.94922l4.94922,-4.94922c0.781,-0.781 0.781,-2.04713 0,-2.82812c-0.781,-0.781 -2.04713,-0.781 -2.82812,0l-4.94922,4.94922l-4.94922,-4.94922c-0.3905,-0.3905 -0.90231,-0.58594 -1.41406,-0.58594z"></path>
                                </g>
                                </g>
                            </svg>
                        </div>
                    </div>
                    <h4 class="modal-title w-100">¿Está seguro que desea eliminarlo?</h4>
                </div>

                <div class="modal-body">
                    <p class="text-center">Una vez que acepte el registro será eliminado de manera permanente</p>
                </div>

                <div class="modal-footer">
                    <asp:Button ID="Button3" runat="server" CssClass="btn btn-danger" Text="Eliminar" OnClick="DeleteAccess" />
                    <button type="button" class="btn btn-secondary btn-close" data-dismiss="modal">Cerrar</button>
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
                    <a class="btn btn-success btn-block" runat="server" href="~/View/Acceso">OK</a>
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
    <script src="../Scripts/paginationTables.js"></script>
    <script>
        function actualizar(elemento)
        {
            var fila = elemento.parentNode.parentNode;
            var tipo = fila.querySelector("td:nth-child(1)").textContent;
            var permiso = fila.querySelector("td:nth-child(2)").textContent;
            var acceso = fila.querySelector("td:nth-child(3)").textContent;

            var tipoInput = document.getElementById("<%= TipoUsuarioUpdate.ClientID %>");
            var tipoInputHidden = document.getElementById("<%= TipoUsuarioHidden.ClientID %>");
            var permisoInput = document.getElementById("<%= PermisoUpdate.ClientID %>");
            var permisoInputHidden = document.getElementById("<%= PermisoHidden.ClientID %>");
            var accesoInput = document.getElementById("<%= AccessUpdate.ClientID %>");

            tipoInput.value = tipo;
            tipoInputHidden.value = tipo;
            permisoInput.value = permiso;
            permisoInputHidden.value = permiso;

            if (acceso == "Activo")
            {
                accesoInput.checked = true;
            }
            else
            {
                accesoInput.checked = false;
            }

            $('#updateModal').modal('show');
        }

        function eliminar(elemento)
        {
            var fila = elemento.parentNode.parentNode;
            var tipo = fila.querySelector("td:nth-child(1)").textContent;
            var permiso = fila.querySelector("td:nth-child(2)").textContent;

            var tipoInputHidden = document.getElementById("<%= TipoUsuarioHidden.ClientID %>");
            var permisoInputHidden = document.getElementById("<%= PermisoHidden.ClientID %>");

            tipoInputHidden.value = tipo;
            permisoInputHidden.value = permiso;

            $('#deleteModal').modal('show');
        }

        function closeModal()
        {
            var popup = document.getElementById("<%= popupError.ClientID %>");
            popup.style["display"] = "none";
        }
    </script>

</asp:Content>
