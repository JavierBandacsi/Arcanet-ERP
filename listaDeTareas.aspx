<%@ Page Title="Lista de Tareas" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="listaDeTareas.aspx.cs" Inherits="despacho.listaDeTareas" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="scripts" runat="server">
        <link rel="stylesheet"
            href="https://cdnjs.cloudflare.com/ajax/libs/bootstrap-datepicker/1.9.0/css/bootstrap-datepicker.min.css">
        <script
            src="https://cdnjs.cloudflare.com/ajax/libs/bootstrap-datepicker/1.9.0/js/bootstrap-datepicker.min.js"></script>
        <script
            src="https://cdnjs.cloudflare.com/ajax/libs/bootstrap-datepicker/1.9.0/locales/bootstrap-datepicker.es.min.js"></script>
        <script>
            $(document).ready(function () {
                // Delegación de evento para manejar los inputs dentro del ListView
                $(document).on('input', '.custom-range', function () {
                    var progreso = $(this).val();
                    var idTareaCotizacion = $(this).attr('id').split('customRangeProgres')[1]; // Obtiene el idTareaCotizacion

                    // Actualizar el porcentaje en el front-end
                    $('#progressPercentageRange' + idTareaCotizacion).text(progreso + '%');
                });

                // Función para alternar la visibilidad de los bloques y ocultar los botones de Materiales y Evidencia
                function toggleProgressDisplay(idTareaCotizacion) {
                    var progressBar = $('#progressBarContainer' + idTareaCotizacion);
                    var rangeInput = $('#rangeInputContainer' + idTareaCotizacion);
                    var materialButton = $('#materialButton' + idTareaCotizacion);
                    var evidenceButton = $('#evidenceButton' + idTareaCotizacion);
                    var progressButton = $('#progressButton' + idTareaCotizacion);
                    var dateButton = $('#dateButton' + idTareaCotizacion);
                    var updateProgressButton = $('#updateProgressButton' + idTareaCotizacion);

                    // Alternar visibilidad entre el progress bar y el range input
                    if (progressBar.is(':visible')) {
                        progressBar.hide();
                        rangeInput.show();
                        materialButton.hide(); // Ocultar botón de materiales
                        evidenceButton.hide(); // Ocultar botón de evidencia
                        progressButton.hide(); // Ocultar botón de progreso
                        dateButton.hide(); // Ocultar botón de progreso
                        updateProgressButton.show();
                    } else {
                        progressBar.show();
                        rangeInput.hide();
                        materialButton.show(); // Mostrar botón de materiales
                        evidenceButton.show(); // Mostrar botón de evidencia
                        progressButton.show(); // Mostrar botón de evidencia
                        dateButton.show(); // Mostrar botón de evidencia
                        updateProgressButton.hide();
                    }
                }

                // Asignar la función al evento click del botón
                $(document).on('click', '.btn-progress', function (event) {
                    event.preventDefault();  // Evitar la recarga de la página
                    var idTareaCotizacion = $(this).data('id'); // Obtener el idTareaCotizacion del botón

                    // Ocultar el botón de progreso actual
                    //$(this).hide();

                    toggleProgressDisplay(idTareaCotizacion);
                });

                // Configuración inicial para mostrar/ocultar los contenedores y botones
                $('div[id^="progressBarContainer"]').show(); // Muestra todos los progress bar por defecto
                $('div[id^="rangeInputContainer"]').hide();  // Oculta todos los range input por defecto
                $('a[id^="materialButton"]').show(); // Muestra todos los botones de Materiales por defecto
                $('a[id^="evidenceButton"]').show(); // Muestra todos los botones de Evidencia por defecto
                $('a[id^="dateButton"]').show(); // Muestra todos los botones de dateButton por defecto
                $('a[id^="updateProgressButton"]').hide(); // Muestra todos los botones de Actalizar  por defecto

                $(document).on('click', '.btn-update-progress', function (event) {
                    event.preventDefault();
                    var idTareaCotizacion = $(this).data('id'); // Asegúrate de que data-id esté asignado en el HTML
                    var progreso = $('#customRangeProgres' + idTareaCotizacion).val(); // Obtiene el valor del rango

                    // Llamada a la función de AJAX para actualizar el progreso
                    updateProgress(idTareaCotizacion, progreso);
                });


                function updateProgress(idTareaCotizacion, progress) {
                    $.ajax({
                        type: "POST",
                        url: "listaDeTareas.aspx/UpdateProgress",
                        data: JSON.stringify({ idTareaCotizacion: idTareaCotizacion, progress: progress }),
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (response) {
                            // Handle the successful response
                            console.log("Progress updated successfully.");

                            // Actualiza el progress bar en el frontend
                            $('#progressBar' + idTareaCotizacion).find('.progress-bar').css('width', progress + '%');
                            $('#progressPercentageProgress' + idTareaCotizacion).text(progress + '%');  // Actualiza el porcentaje de progreso

                            // Opcionalmente, alternar entre el input range y el progress bar
                            toggleProgressDisplay(idTareaCotizacion);
                        },
                        error: function (xhr, status, error) {
                            // Handle the error
                            console.error("Error updating progress:", error);
                        }
                    });
                }


            });


        </script>


                <script>
                    $(document).ready(function () {
                        // Función para alternar la visibilidad de los campos de fecha
                        function toggleDateDisplayDates(idTareaCotizacion) {
                            var materialButton = $('#materialButton' + idTareaCotizacion);
                            var progressButton = $('#progressButton' + idTareaCotizacion);
                            var evidenceButton = $('#evidenceButton' + idTareaCotizacion);
                            var dateButton = $('#dateButton' + idTareaCotizacion);
                            var dateInputContainer = $('#dateInputContainer' + idTareaCotizacion);

                            // Ocultar botones de acciones
                            materialButton.hide();
                            progressButton.hide();
                            evidenceButton.hide();
                            dateButton.hide();

                            // Mostrar contenedor de inputs de fecha
                            dateInputContainer.show();
                        }

                        // Función para restaurar la visibilidad de los botones
                        function restoreDateButtons(idTareaCotizacion) {
                            var materialButton = $('#materialButton' + idTareaCotizacion);
                            var progressButton = $('#progressButton' + idTareaCotizacion);
                            var evidenceButton = $('#evidenceButton' + idTareaCotizacion);
                            var dateButton = $('#dateButton' + idTareaCotizacion);
                            var dateInputContainer = $('#dateInputContainer' + idTareaCotizacion);

                            // Mostrar botones de acciones
                            materialButton.show();
                            progressButton.show();
                            evidenceButton.show();
                            dateButton.show();

                            // Ocultar contenedor de inputs de fecha
                            dateInputContainer.hide();
                        }

                        // Evento para el botón de fechas
                        $(document).on('click', '.btn-dates', function (event) {
                            event.preventDefault();
                            var idTareaCotizacion = $(this).data('id');
                            toggleDateDisplayDates(idTareaCotizacion);
                        });

                        // Evento para el botón de guardar fechas
                        $(document).on('click', '.btn-save-dates', function (event) {
                            event.preventDefault();
                            var idTareaCotizacion = $(this).data('id');

                            // Obtener valores de fechas
                            var fechaInicio = $('#fechaInicio' + idTareaCotizacion).val();
                            var fechaTermino = $('#fechaTermino' + idTareaCotizacion).val();

                            // Llamar al método de actualización de fechas
                            saveDates(idTareaCotizacion, fechaInicio, fechaTermino);
                            //restoreDateButtons(idTareaCotizacion);
                        });

                        // Función para guardar fechas
                        function saveDates(idTareaCotizacion, fechaInicio, fechaTermino) {
                            console.log("idTareaCotizacion:", idTareaCotizacion);
                            console.log("fechaInicio:", fechaInicio);
                            console.log("fechaTermino:", fechaTermino);

                            // Validar datos
                            if (!idTareaCotizacion || !fechaInicio || !fechaTermino) {
                                console.error("Faltan datos para actualizar las fechas");
                                return;
                            }

                            // Convertir fechas al formato ISO 8601 (recomendado para JSON y C#)
                            fechaInicio = new Date(fechaInicio).toISOString().split("T")[0]; // yyyy-MM-dd
                            fechaTermino = new Date(fechaTermino).toISOString().split("T")[0]; // yyyy-MM-dd

                            var data = JSON.stringify({
                                idTareaCotizacion: idTareaCotizacion,
                                FechaDeInicio: fechaInicio,
                                FechaDeTermino: fechaTermino
                            });

                            console.log("Datos enviados:", data);

                            $.ajax({
                                type: "POST",
                                url: "listaDeTareas.aspx/UpdateTaskDatesById",
                                data: data,
                                contentType: "application/json; charset=utf-8",
                                dataType: "json",
                                success: function (response) {
                                    console.log("Fechas actualizadas exitosamente");
                                    alert("Fechas actualizadas correctamente.");
                                    restoreDateButtons(idTareaCotizacion);
                                },
                                error: function (xhr, status, error) {
                                    console.error("Error al actualizar fechas:", xhr.responseText || error);
                                    alert("Ocurrió un error al actualizar las fechas. Inténtalo nuevamente.");
                                }
                            });
                        }




                        // Configuración inicial para ocultar los contenedores de fechas
                        $('div[id^="dateInputContainer"]').hide();
                    });


                </script>



        <style>
            .dashboard-wrapper {
                padding-left: 0;
                padding-right: 0;
            }

            .category-section {
                grid-column: 1 / -1;
                background-color: #adb5bd;
                padding: 1rem;
                border-radius: 4px;
                /*margin-bottom: 0.5rem;*/
            }

            .hierarchy-path {
                display: flex;
                gap: 0.5rem;
                flex-wrap: wrap;
                align-items: center;
                font-weight: bold;
                font-size: smaller;
                text-align: justify;
            }

            .hierarchy-path span:not(:last-child)::after {
                content: ">";
                margin-left: 0.5rem;
            }

            .partida-section {
                grid-column: 1 / -1;
                background-color: #adb5bd;
                padding: 1rem;
                border-radius: 4px;
                display: block;
                /* Hace que el enlace cubra toda el área */
                cursor: pointer;
                /* Cambia el cursor a pointer */
                color: inherit;
                /* Mantiene el color del texto */
                text-decoration: none;
                /* Quita subrayado */
            }

            .btn-base{
                margin-top:5px;
            }

            .progress {
                border-radius: 6px;
                margin-top: 5px;
                margin-bottom: 0px;
                height: 10px;
            }

            .card-row.progress-container {
                display: flex;
                align-items: center;
                gap: 0.5rem;
            }

            .card-row.progress-container .progress {
                flex-grow: 1;
                height: 10px;
            }

            .progress-percentage-range {
                white-space: nowrap;
            }

            .progress-percentage-progress {
                white-space: nowrap;
            }
        </style>
        <link href="css/mobile-components/mobile-styles.css" rel="stylesheet" type="text/css" />
    </asp:Content>
    <asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder" runat="server">
        <!-- Top Bar Starts -->
        <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server"></asp:ScriptManagerProxy>
        <div class="top-bar clearfix">
            <div class="row gutter">
                <div class="col-lg-6 col-md-6 col-sm-6 col-xs-12">
                    <div class="page-title">
                        <h3>Tareas</h3>
                        <p><a href="ListaDeTareasPorProyCot.aspx">Proyectos/Cotizacion</a></p>
                    </div>
                </div>
                <%-- <div class="col-lg-6 col-md-6 col-sm-6 col-xs-12">
                    <ul class="right-stats" id="mini-nav-right">
                        <li>
                            <a href="TareatiposAdd.aspx" class="btn btn-info">
                                <i class="icon-add-to-list"></i>Agregar
                            </a>
                        </li>
                    </ul>
            </div>--%>
        </div>
        </div>
        <!-- Top Bar Ends -->


        <!-- Card informacion de la cotizacion -->
        <div class="card-item" style="margin-bottom: 10px;">
            <div class="card-header">
                <span class="card-label">Folio cotización:</span>
                <span class="card-value">
                    <asp:Label ID="lblFolio" runat="server" />
                </span>
            </div>
            <div class="card-row">
                <span class="card-label">Cliente:</span>
                <span class="card-value">
                    <asp:Label ID="lblNombreCliente" runat="server" />
                </span>
            </div>
            <div class="card-row">
                <span class="card-label">Proyecto:</span>
                <span class="card-value">
                    <asp:Label ID="lblIdNombreProyecto" runat="server" />
                </span>
            </div>
        </div>



        <!-- Row Starts -->

        <asp:UpdatePanel ID="upGrid" runat="server">
            <ContentTemplate>
                <div id="ContentPlaceHolder_upGrid">
                    <div class="row gutter">
                        <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">

                            <asp:ListView ID="ListViewTareas" runat="server">
                                <LayoutTemplate>
                                    <div class="responsive-grid">
                                        <asp:PlaceHolder ID="itemPlaceholder" runat="server" />
                                    </div>
                                </LayoutTemplate>
                                <ItemTemplate>
                                    <!-- Encabezado de la Partida -->
                                    <a href="#collapsePartida<%# Eval(" NumeroPartida") %>" data-toggle="collapse"
                                        class="partida-section">
                                        <div class="hierarchy-path">
                                            <strong>#Partida: <%# Eval("NumeroPartida") %> - <%# Eval("NombrePartida")
                                                        %></strong>
                                        </div>
                                    </a>


                                    <!-- Contenido Colapsable -->
                                    <div id="collapsePartida<%# Eval(" NumeroPartida") %>" class="collapse">
                                        <asp:Repeater ID="RepeaterTareas" runat="server"
                                            DataSource='<%# Eval("Tareas") %>'>
                                            <ItemTemplate>
                                                <div class="card-item">
                                                    <div class="card-header">
                                                        <strong>Clave: <%# Eval("Clave") %></strong>
                                                    </div>
                                                    <div class="card-row">
                                                        <span class="card-label">Tarea:</span>
                                                        <span class="card-value">
                                                            <%# Eval("Descripcion") %>
                                                        </span>
                                                    </div>


                                                    <!-- Progress Bar (Visible por defecto) -->
                                                    <div class="card-row progress-container"
                                                        id="progressBarContainer<%# Eval(" idTareaCotizacion") %>">
                                                        <div class="progress" role="progressbar"
                                                            id="progressBar<%# Eval(" idTareaCotizacion") %>">
                                                            <div class="progress-bar"
                                                                style='<%# "width:" + Eval("Progreso") + "%;" %>'></div>
                                                        </div>
                                                        <span class="progress-percentage-progress"
                                                            id="progressPercentageProgress<%# Eval(" idTareaCotizacion")%>">
                                                            <%# Eval("Progreso") %>%
                                                        </span>
                                                    </div>

                                                    <!-- Range Input (Oculto por defecto) -->
                                                    <div class="card-row progress-container"
                                                        id="rangeInputContainer<%# Eval(" idTareaCotizacion") %>">
                                                        <input type="range" class="custom-range" min="0" max="100"
                                                            step="5" id="customRangeProgres<%# Eval("idTareaCotizacion") %>" 
                                                            name="Price" 
                                                            value="<%#Eval("Progreso") %>"
                                                            >
                                                            <span class="progress-percentage-range"
                                                                id="progressPercentageRange<%# Eval("idTareaCotizacion") %>">
                                                                <%# Eval("Progreso") %>%
                                                            </span>
                                                    </div>

<%--                                                    <div class="card-row">
                                                        <span class="card-label">Fecha de inicio:</span>
                                                        <span class="card-value">
                                                            <%# Eval("FechaDeInicio") %>
                                                        </span>
                                                        <span class="card-label">Fecha de Termino:</span>
                                                        <span class="card-value">
                                                            <%# Eval("FechaDeTermino") %>
                                                        </span>
                                                    </div>--%>





                                                    <div class="card-actions">
                                                        <!-- Botón Materiales -->
                                                        <a href="tareaPedirMaterial.aspx?idCotizacion=<%# Eval("idCotizacion") %>&idTareaCotizacion=<%#Eval("idTareaCotizacion") %>"
                                                                id="materialButton<%# Eval("idTareaCotizacion") %>"
                                                                    class="btn-base btn-verMateriales">
                                                                    <i class="icon-layers3"></i>
                                                                    <span>Materiales</span>
                                                        </a>


                                                        <!-- Botón Progreso -->
                                                        <a href="#" id="progressButton<%# Eval(" idTareaCotizacion") %>"
                                                            class="btn-base btn-progress"
                                                            data-id="<%#Eval("idTareaCotizacion") %>">
                                                                <i class="icon-chart4"></i>
                                                                <span>Progreso</span>
                                                        </a>

                                                        <!-- Botón Evidencia -->
                                                        <a href="#" id="evidenceButton<%# Eval(" idTareaCotizacion") %>"
                                                            class="btn-base btn-evidence"
                                                            onclick="event.preventDefault(); alert('Work in progress');">
                                                            <i class="icon-paperclip2"></i>
                                                            <span>Evidencia</span>
                                                        </a>

                                                        <!-- Botón Update Progress (inicialmente oculto) -->
                                                        <a href="#" class="btn-base btn-update-progress"
                                                            id="updateProgressButton<%# Eval(" idTareaCotizacion") %>"
                                                            data-id="<%# Eval("idTareaCotizacion") %>">
                                                                <i class="icon-refresh"></i>
                                                                <span>Actualizar Progreso</span>
                                                        </a>


<!-- Dentro del card-actions, reemplaza o agrega el botón de fechas -->
<a href="#" id="dateButton<%# Eval("idTareaCotizacion") %>"
    class="btn-base btn-dates"
    data-id="<%# Eval("idTareaCotizacion") %>">
    <i class="icon-calendar"></i>
    <span>Fechas</span>
</a>

<!-- Contenedor para inputs de fecha (oculto por defecto) -->
<div class="card-row date-input-container" 
     id="dateInputContainer<%# Eval("idTareaCotizacion") %>">
    <div class="form-group">
        <label>Fecha de Inicio</label>
        <input type="date" 
               class="form-control" 
               id="fechaInicio<%# Eval("idTareaCotizacion") %>" 
               <%--value="<%# Eval("FechaDeInicio", "{0:yyyy-MM-dd}") %>"--%>
            >
    </div>
    <div class="form-group">
        <label>Fecha de Término</label>
        <input type="date" 
               class="form-control" 
               id="fechaTermino<%# Eval("idTareaCotizacion") %>" 
               <%--value="<%# Eval("FechaDeTermino", "{0:yyyy-MM-dd}") %>"--%>
            >
    </div>






    <a href="#" 
       class="btn-base btn-save-dates"
       data-id="<%# Eval("idTareaCotizacion") %>">
        <i class="icon-save"></i>
        <span>Guardar</span>
    </a>
</div>









                                                    </div>

                                                </div>
                                            </ItemTemplate>
                                        </asp:Repeater>
                                    </div>
                                </ItemTemplate>
                                <EmptyDataTemplate>
                                    <div class="no-records">
                                        <label class="label label-danger">¡No hay Registros!</label>
                                    </div>
                                </EmptyDataTemplate>
                            </asp:ListView>

                        </div>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </asp:Content>