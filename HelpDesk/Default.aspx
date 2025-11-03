<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="HelpDesk._Default" %>

<!DOCTYPE html>

<html lang="es">

<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Login</title>

    <asp:PlaceHolder runat="server">
        <%: Scripts.Render("~/bundles/modernizr") %>
    </asp:PlaceHolder>

    <webopt:BundleReference runat="server" Path="~/Content/css" />
    <link href="~/img/icon.png" rel="shortcut icon" type="image/x-icon" />
    <link href="https://unpkg.com/aos@2.3.1/dist/aos.css" rel="stylesheet">
    <link href="../Content/Login.css" rel="stylesheet">
    <script src="https://ajax.googleapis.com/ajax/libs/jquery/2.1.1/jquery.min.js"></script>
    <script src="https://code.jquery.com/jquery-3.3.1.slim.min.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/twitter-bootstrap/4.3.1/js/bootstrap.bundle.min.js"></script>
</head>

<body>
    <form id="form1" runat="server">
        <div id="container" runat="server">
            <div class="container">
                <div class="col-md-6">
                    <img class="img-fluid" alt="Image" runat="server" src="~/img/Login.jpg" />
                </div>
                <!-- formulario de login  -->
                <div class="col-md-6 contents">
                    <div class="row justify-content-center">
                        <div class="col-md-8">
                            <div class="mb-4">
                                <h3 class="title-login">Iniciar Sesión</h3>
                                <p class="mb-4 login">El username es su correo sin @intercaps.com.ve</p>
                            </div>
                            <!-- Nombre de Usuario -->
                            <div class="form-group first">
                                <input type="text" class="form-control" id="txtUsername" runat="server" placeholder="Username">
                            </div>
                            <!-- Contraseña -->
                            <div class="form-group last mb-4">
                                <input type="password" class="form-control" id="txtPassword" runat="server" placeholder="Contraseña">
                            </div>

                            <!-- Botón que abre modal para recuperación de clave  -->
                            <div class="d-flex mb-5 align-items-center">
                                <span class="ml-auto forgot login"><a class="forgot-pass" data-toggle="modal" data-target="#addModal">¿Olvidó su contraseña?</a></span>
                            </div>

                            <!-- Botón de función de login  -->
                            <asp:Button ID="Button1" runat="server" class="btn btn-block btn-primary" Text="Iniciar Sesión" OnClick="LogInClave" />
                            <span class="d-block text-left my-4 text-muted">— ó hacer login con —</span>
                            <div class="windows">

                                <div class="social-login">
                                    <asp:Button ID="Button3" runat="server" class="facebook" OnClick="LogInWindows" />
                                </div>

                                <div class="windows-title">
                                    <span class="d-block text-left my-4 text-muted">Usuario Windows</span>
                                </div>
                            </div>
                        </div>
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
                        <button class="btn btn-danger btn-block" type="button" data-dismiss="modal" onclick="closeModal()">OK</button>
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
                                    </g>
                                    
                                    <g fill="#ffffff" fill-rule="nonzero" stroke="none" stroke-width="1" stroke-linecap="butt" stroke-linejoin="miter" stroke-miterlimit="10" stroke-dasharray="" stroke-dashoffset="0" font-family="none" font-weight="none" font-size="none" text-anchor="none" style="mix-blend-mode: normal">
                                        <g transform="scale(10.66667,10.66667)">
                                            <path d="M20.29297,5.29297l-11.29297,11.29297l-4.29297,-4.29297l-1.41406,1.41406l5.70703,5.70703l12.70703,-12.70703z"></path>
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
                        <a class="btn btn-success btn-block" runat="server" href="~/Default">OK</a>
                    </div>
                </div>
            </div>
        </div>

        <div class="modal modal-confirm" tabindex="-1" role="dialog" id="addModal" runat="server">
            <div class="modal-dialog modal-dialog-confirm" role="document">
                <div class="modal-content">
                    <div class="modal-header">
                          <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                            <svg xmlns="http://www.w3.org/2000/svg" x="0px" y="0px" width="19" height="19" viewBox="0 0 30 30">
                                <path d="M 7 4 C 6.744125 4 6.4879687 4.0974687 6.2929688 4.2929688 L 4.2929688 6.2929688 C 3.9019687 6.6839688 3.9019687 7.3170313 4.2929688 7.7070312 L 11.585938 15 L 4.2929688 22.292969 C 3.9019687 22.683969 3.9019687 23.317031 4.2929688 23.707031 L 6.2929688 25.707031 C 6.6839688 26.098031 7.3170313 26.098031 7.7070312 25.707031 L 15 18.414062 L 22.292969 25.707031 C 22.682969 26.098031 23.317031 26.098031 23.707031 25.707031 L 25.707031 23.707031 C 26.098031 23.316031 26.098031 22.682969 25.707031 22.292969 L 18.414062 15 L 25.707031 7.7070312 C 26.098031 7.3170312 26.098031 6.6829688 25.707031 6.2929688 L 23.707031 4.2929688 C 23.316031 3.9019687 22.682969 3.9019687 22.292969 4.2929688 L 15 11.585938 L 7.7070312 4.2929688 C 7.5115312 4.0974687 7.255875 4 7 4 z"></path>
                            </svg>
                        </button>
                        <img src="data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAADIAAAAyCAYAAAAeP4ixAAAACXBIWXMAAAsTAAALEwEAmpwYAAACjElEQVR4nO1YO4sUQRDuyEQTjVQ8NRAD8QfobdVOZKIHioH6H3whgpuLz8RcBAPhbqqGu8RAL1DBf3FgJndmGniC3latLTUPRPFubvZmt2dkPigYZra/7m/r0d3lXIf/HL3EHwbS68C6jCQrwPLNLHvWZUz0GsZ+xjUV0ZI/hCRPgUSR1W9tMkLWJIr9Udck9GO5mP7rrB5YvgPJfJ/1EsT++JkXfreZPWOil5FkAUh+pL8lWcdYzrsmAFhvIcnPfGHzFlplY04v+iPIEhfe6Sd604X2BLKMgESQ9WrV8WkupWNlFMwzGPuZIpzGEVEAWG+kHCRfZxf8QTdtIMvzIpx2ygUklOfXMzf9Eitqib2dnCiDVS8rAECiVv3ctGCxXZc3CvxOfh07TKtPSvraJrUSWxcnkF7Jhbyqi3Mbk8oHmzRK/LHaOG2f4TTpV+riLJ/UNrJMyJ66OI0L803STQvFUaMtvJuiE1IC7DyyBU4kfheyPAaST+XH8kmbrAHJQ1uTqwokeRRegP5hwPKguhCWtZQgHs66wAAa9grPND/xJrUe7IRMBth5hHeWIxDLHJC+TdtBJOv2jImca5VHkOTepiWU5G4rhEAsc/lxfANI79g93AxYB/YuvceQnG2+ENZ32ealg398G+S8b5ovhLK7Ci75A39/ixK/v+iYtHofgXm/Nxfyud1COOthAev7Vgo5lfh9SPKkaHADyYXWCYFkGCHLl1yA9Elvj8ODwYWwfMy5Xka0cXJcHgwtJDgPhl5A04TUBQwtJDgPhl5A04TUBeyEcOeRiQC70OKsQWfNMRcYvWQI+fF/tfJg67VOuyWKZUZyv7IQaxhnYvLWaVgBqyZirCZ2BxcGvwArxL1/93W/cAAAAABJRU5ErkJggg==">
                        <h4 class="modal-title w-100">Recuperar Clave</h4>
                    </div>

                    <div class="modal-body">
                         
                        <p class="mb-4 login message">Recibirá la nueva clave en su correo ejemplo@vivax.com.ve</p>
                          <input type="text" class="form-control" id="txtUsernameRecuperar" runat="server" placeholder="Username">
                    </div>

                    <div class="modal-footer">
                         <asp:Button ID="Button2" class="btn btn-secondary btn-actualizar" runat="server" Text="Recuperar" OnClick="RecuperarClave" />
                    </div>
                </div>
            </div>
        </div>
    </form>

    <script>
        function closeModal() {
            var popup = document.getElementById("<%= popupError.ClientID %>");
            popup.style["display"] = "none";
        }
    </script>

</body>
</html>
