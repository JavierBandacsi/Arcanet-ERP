$(document).ready(function () {
    console.log("Inicio del documento listo.");

    // Al final de cada función de carga, después de actualizar los totales

    const urlParams = new URLSearchParams(window.location.search);
    const idCotizacion = urlParams.get("idCotizacion");
    const idTareaCotizacion = urlParams.get("idTareaCotizacion");
    console.log("Cargando viáticos con parámetros:", {
        idTareaCotizacion,
        idCotizacion,
    });
    const numeroPartida = urlParams.get("numeroPartida");
    const idProyecto = urlParams.get("Proyecto");
    cargarTotalesConsolidados();
    cargarManoDeObraAgregada(idCotizacion, idTareaCotizacion);
    cargarMaterialesAgregados(idCotizacion, idTareaCotizacion);
    cargarMaquinariaAgregados(idCotizacion, idTareaCotizacion);
    cargarUnidades();
    cargarUnidadesMateriales();
    cargarManoDeObra();
    //actualizarTotalGeneral();
    cargarTotalesTareaCotizacion();
    
    calcularTotalMaquinaria();
    // Validación de parámetros y carga de viáticos al iniciar la página
    if (idCotizacion && idTareaCotizacion && numeroPartida && idProyecto) {
        console.log("Cargando viáticos con parámetros:", {
            idTareaCotizacion,
            idCotizacion,
            numeroPartida,
            idProyecto,
        });

        cargarViaticos(idTareaCotizacion, idCotizacion, numeroPartida, idProyecto);
    } else {
        console.warn("Parámetros faltantes para cargar viáticos.");
    }



    // Configurar eventos dinámicos
    $(".porcentaje-input").on("change",);

    $.scrollUp({
        scrollName: "scrollUp",
        scrollDistance: 300,
        scrollSpeed: 300,
        easingType: "linear",
        animation: "fade",
        animationSpeed: 200,
        scrollText: "Scroll to top",
        activeOverlay: false,
    });
});


let paginaActual = 1;
let totalPaginas = 1;
let terminoBusqueda = ""; // Término actual de búsqueda

function cargarMateriales(pagina = 1, registrosPorPagina = 10, termino = terminoBusqueda) {
    if (pagina < 1 || (totalPaginas && pagina > totalPaginas)) return;

    $.ajax({
        type: "POST",
        url: "TpuTarea.aspx/ObtenerMateriales",
        data: JSON.stringify({ termino: termino, pagina: pagina, registrosPorPagina: registrosPorPagina }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            let resultado;
            try {
                resultado = JSON.parse(response.d);
            } catch (error) {
                console.error("Error al parsear la respuesta:", error);
                Swal.fire("Error", "Respuesta inválida del servidor.", "error");
                return;
            }

            if (resultado && Array.isArray(resultado.materiales)) {
                // Actualiza las variables globales de paginación
                paginaActual = pagina;
                totalPaginas = resultado.totalPaginas || 1;

                // Llena la tabla con los materiales
                let tabla = $("#tablaMaterialesN tbody");
                tabla.empty();
                resultado.materiales.forEach(material => {
                    tabla.append(`
                                <tr>
                                    <td>${material.idmat}</td>
                                    <td>${material.Descripcionmat}</td>
                                    <td>${material.unidadmat}</td>
                                    <td>${material.costoumat.toFixed(2)}</td>
                                    <td>
                                        <button type="button" class="btn btn-sm btn-primary" 
                                                onclick="seleccionarMaterial('${material.idmat}', 
                                                                              '${encodeURIComponent(quitApostrophe(material.Descripcionmat))}', 
                                                                              '${material.unidadmat}', 
                                                                              '${material.costoumat}')">
                                            Seleccionar
                                        </button>
                                    </td>
                                </tr>
                            `);
                });


                // Actualiza los botones de paginación
                actualizarBotonesPaginacion();

                // Muestra el modal
                $('#modalSeleccionarMaterial').modal('show');
            } else {
                console.error("Datos inválidos o vacíos:", resultado);
                Swal.fire("Sin resultados", "No se encontraron materiales.", "info");
            }
        },
        error: function (xhr, status, error) {
            console.error("Error al cargar materiales:", xhr.responseText);
            Swal.fire("Error", "No se pudieron cargar los materiales. Intenta nuevamente.", "error");
        }
    });
}

function quitApostrophe(text) {
    return text.replace(/'/g, "|"); // Reemplaza ' con |
}

function buscarMateriales(event) {
    event.preventDefault(); // Evita el recargado de la página
    terminoBusqueda = $("#txtBuscar").val(); // Actualiza la variable global con el término de búsqueda
    cargarMateriales(1, 10, terminoBusqueda); // Carga desde la primera página con el término buscado
}


function abrirModal() {
    document.getElementById('modalMateriales').style.display = 'block';
}

function cerrarModal() {
    document.getElementById('modalMateriales').style.display = 'none';
}

function eliminarMaterial(idDetalleTarea) {
    Swal.fire({
        title: "¿Estás seguro?",
        text: "Este material será eliminado permanentemente.",
        icon: "warning",
        showCancelButton: true,
        confirmButtonText: "Sí, eliminar",
        cancelButtonText: "Cancelar",
    }).then((result) => {
        if (result.isConfirmed) {
            $.ajax({
                type: "POST",
                url: "TpuTarea.aspx/EliminarMaterialAjax",
                data: JSON.stringify({ idDetalleTarea: idDetalleTarea }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    //Swal.fire("¡Eliminado!", response.d, "success");
                    // Recargar los datos sin refrescar la página completa
                    location.reload();
                },
                error: function (xhr, status, error) {
                    Swal.fire("Error", "No se pudo eliminar el material. Intente nuevamente.", "error");
                    console.error("Error: ", xhr.responseText);
                },
            });
        }
    });
}


function calcularTotalMateriales() {
    // Selecciona la tabla específica de materiales
    const tabla = document.querySelector("#tablaMateriales");
    let total = 0;

    // Recorre las filas del repeater y calcula el total
    tabla.querySelectorAll("tr").forEach(row => {
        const cantidadInput = row.querySelector(".material-cantidad");
        const precioUInput = row.querySelector(".material-precioU");
        const subtotalCell = row.querySelector(".subtotal");

        if (cantidadInput && precioUInput) {
            const cantidad = parseFloat(cantidadInput.value) || 0;
            const precioUnitario = parseFloat(precioUInput.value) || 0;
            const subtotal = cantidad * precioUnitario;

            // Actualiza el subtotal en la celda correspondiente
            if (subtotalCell) {
                subtotalCell.textContent = `$${truncarDecimales(subtotal, 4)}`;
            }

            // Suma el subtotal al total general
            total += subtotal;
        }
    });

    // Actualiza el total en el span correspondiente
    const totalSpan = document.querySelector("#totalMaterial");
    if (totalSpan) {
        totalSpan.textContent = `$${truncarDecimales(total, 4)}`;
    }
}

function calcularTotalMaquinaria() {
    // Selecciona la tabla específica de maquinaria
    const tabla = document.querySelector("#tablaMaquinaria");
    let total = 0;

    // Recorre las filas del repeater y calcula el total
    tabla.querySelectorAll("tr").forEach(row => {
        const cantidadInput = row.querySelector(".material-cantidad");
        const precioUInput = row.querySelector(".material-precioU");
        const subtotalCell = row.querySelector(".subtotal");

        if (cantidadInput && precioUInput) {
            const cantidad = parseFloat(cantidadInput.value) || 0;
            const precioUnitario = parseFloat(precioUInput.value) || 0;
            const subtotal = cantidad * precioUnitario;

            // Actualiza el subtotal en la celda correspondiente
            if (subtotalCell) {
                subtotalCell.textContent = `$${truncarDecimales(subtotal, 4)}`;
            }

            // Suma el subtotal al total general
            total += subtotal;
        }
    });

    // Actualiza el total en el span correspondiente
    const totalSpan = document.querySelector("#totalMaquinaria");
    if (totalSpan) {
        totalSpan.textContent = `$${truncarDecimales(total, 4)}`;
    }
}


function actualizarCantidadMaquinariaMaterial(input) {
    const idDetalleTarea = input.dataset.id;
    var nuevaCantidad = parseFloat(input.value.replace(",", ".")); // Asegúrate de que siempre use punto como separador decimal

    if (isNaN(nuevaCantidad) || nuevaCantidad <= 0) {
        Swal.fire("Error", "Ingrese una cantidad válida.", "warning");
        return;
    }

    // Limitar a 4 decimales
    nuevaCantidad = truncarDecimales(nuevaCantidad, 4);
    input.value = nuevaCantidad;

    $.ajax({
        type: "POST",
        url: "TpuTarea.aspx/ActualizarCantidadMaterialMaquinaria",
        data: JSON.stringify({ idDetalleTarea: idDetalleTarea, cantidad: nuevaCantidad }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            const resultado = response.d;

            if (resultado.success) {
                //Swal.fire("Éxito", "Cantidad actualizada correctamente.", "success");

                // Actualizar el total en el DOM
                const fila = $(input).closest("tr");
                const inputPrecioUnitario = fila.find("input.material-precioU[data-id='" + idDetalleTarea + "']");
                const precioUnitario = parseFloat(inputPrecioUnitario.val());
                const nuevoTotal = nuevaCantidad * precioUnitario;
                nuevoTotal = truncarDecimales(nuevoTotal, 4);

                // Actualiza la celda del total y fuerza el formato en dólares
                fila.find("td:nth-child(6)").text(`$${nuevoTotal.toFixed(2)}`);

                // Si tienes un subtotal general, actualízalo aquí (opcional)
                //actualizarSubtotalGeneral();
                calcularTotalMateriales();
                calcularTotalMaquinaria();
            } else {
                Swal.fire("Error", resultado.message, "error");
            }
        },
        error: function (xhr, status, error) {
            console.error("Error al actualizar la cantidad:", xhr.responseText);
            Swal.fire("Error", "Hubo un problema al actualizar la cantidad.", "error");
        }
    });
}

function actualizarPrecioUnitarioMaquinariaMaterial(input) {
    const idDetalleTarea = input.dataset.id;
    var nuevoPrecio = parseFloat(input.value.replace(",", ".")); // Asegúrate de que siempre use punto como separador decimal

    if (isNaN(nuevoPrecio) || nuevoPrecio <= 0) {
        Swal.fire("Error", "Ingrese un precio válido.", "warning");
        return;
    }

    // Limitar a 4 decimales
    nuevoPrecio= truncarDecimales(nuevoPrecio, 4);
    input.value = nuevoPrecio;
    $.ajax({
        type: "POST",
        url: "TpuTarea.aspx/ActualizarPrecioUnitarioMaterialMaquinaria",
        data: JSON.stringify({ idDetalleTarea: idDetalleTarea, precio: nuevoPrecio }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            const resultado = response.d;

            if (resultado.success) {
                //Swal.fire("Éxito", "Precio actualizado correctamente.", "success");

                // Actualizar el total en el DOM
                const fila = $(input).closest("tr");
                const inputCantidad = fila.find("input.material-cantidad[data-id='" + idDetalleTarea + "']");
                const cantidad = parseFloat(inputCantidad.val());
                const nuevoTotal = nuevoPrecio * cantidad;
                nuevoTotal = truncarDecimales(nuevoTotal, 4);

                // Actualiza la celda del total y fuerza el formato en dólares
                fila.find("td:nth-child(6)").text(`$${nuevoTotal.toFixed(2)}`);

                // Si tienes un subtotal general, actualízalo aquí (opcional)
                //actualizarSubtotalGeneral();
                calcularTotalMateriales();
                calcularTotalMaquinaria();
            } else {
                Swal.fire("Error", resultado.message, "error");
            }
        },
        error: function (xhr, status, error) {
            console.error("Error al actualizar la cantidad:", xhr.responseText);
            Swal.fire("Error", "Hubo un problema al actualizar la cantidad.", "error");
        }
    });
}

function abrirModalNuevoMaterial() {
    $('#modalNuevoMaterial').modal('show');
    console.log("Familia:", document.getElementById("ddlFamiliaCostosNuevo").value);
    console.log("Unidad:", document.getElementById("ddlUnidadNuevo").value);
    console.log("Precio Unitario:", document.getElementById("txtPrecioUnitarioNuevo").value);
    console.log("Cantidad:", document.getElementById("txtCantidadNuevo").value);
    console.log("Descripción:", document.getElementById("txtDescripcionNuevo").value);
}


function guardarNuevoMaterial() {
    const familia = document.getElementById("ddlFamiliaCostosNuevoMaterial").value;
    const unidad = document.getElementById("ddlUnidadNuevoMaterial").value;
    const precioUnitario = parseFloat(document.getElementById("txtPrecioUnitarioNuevoMaterial").value) || 0;
    const cantidad = parseFloat(document.getElementById("txtCantidadNuevoMaterial").value) || 0;
    const descripcion = document.getElementById("txtDescripcionNuevoMaterial").value;

    console.log("Datos del nuevo material:", { familia, unidad, precioUnitario, cantidad, descripcion });

    // Extraer valores de la URL
    const urlParams = new URLSearchParams(window.location.search);
    const idTareaCotizacion = urlParams.get("idTareaCotizacion");
    const idCotizacion = urlParams.get("idCotizacion");
    const numeroPartida = urlParams.get("numeroPartida");
    const proyecto = urlParams.get("Proyecto");

    // Validar datos antes de enviar
    if (!unidad) {
        alert("Por favor, selecciona una unidad válida.");
        return;
    }
    if (precioUnitario <= 0) {
        alert("Por favor, ingresa un precio unitario válido.");
        return;
    }
    if (cantidad <= 0) {
        alert("Por favor, ingresa una cantidad válida.");
        return;
    }
    if (!descripcion.trim()) {
        alert("Por favor, ingresa una descripción.");
        return;
    }

    // Enviar datos al servidor
    $.ajax({
        type: "POST",
        url: "TpuTarea.aspx/GuardarMaterialNuevo",
        contentType: "application/json; charset=utf-8",
        data: JSON.stringify({
            familia: familia,
            unidad: unidad,
            precioUnitario: precioUnitario,
            cantidad: cantidad,
            descripcion: descripcion,
            idTareaCotizacion: idTareaCotizacion,
            idCotizacion: idCotizacion,
            numeroPartida: numeroPartida,
            proyecto: proyecto
        }),
        success: function (response) {
            alert("Material guardado exitosamente.");
            $('#modalNuevoMaterial').modal('hide');
            location.reload(); // Recargar la página para actualizar la tabla
        },
        error: function (xhr, status, error) {
            alert("Error al guardar el material: " + xhr.responseText);
        }
    });
}

function cargarUnidadesMateriales() {
    $.ajax({
        type: "POST",
        url: "TpuTarea.aspx/ObtenerUnidades",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            const unidades = response.d;
            const ddlUnidad = document.getElementById("ddlUnidadNuevoMaterial");

            // Limpiar las opciones existentes
            ddlUnidad.innerHTML = '<option value="" disabled selected>Seleccione una unidad</option>';

            // Agregar opciones al select
            unidades.forEach(unidad => {
                const option = document.createElement("option");
                option.value = unidad.unidad;
                option.textContent = unidad.unidad;
                ddlUnidad.appendChild(option);
            });
        },
        error: function (xhr, status, error) {
            console.error("Error al cargar unidades de materiales: " + xhr.responseText);
        }
    });
}


function cargarUnidades() {
    $.ajax({
        type: "POST",
        url: "TpuTarea.aspx/ObtenerUnidades",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            const unidades = response.d;
            const ddlUnidad = document.getElementById("ddlUnidadNuevo");

            // Limpiar las opciones existentes
            ddlUnidad.innerHTML = '<option value="" disabled selected>Seleccione una unidad</option>';

            // Agregar opciones al select
            unidades.forEach(unidad => {
                const option = document.createElement("option");
                option.value = unidad.unidad;
                option.textContent = unidad.unidad;
                ddlUnidad.appendChild(option);
            });
        },
        error: function (xhr, status, error) {
            console.error("Error al cargar unidades: " + xhr.responseText);
        }
    });
}

function seleccionarMaterial(idmat, descripcion, unidad, precio) {
    // Extraer valores de la URL
    const urlParams = new URLSearchParams(window.location.search);
    const idTareaCotizacion = urlParams.get("idTareaCotizacion");
    const idCotizacion = urlParams.get("idCotizacion");
    const numeroPartida = urlParams.get("numeroPartida");
    const proyecto = urlParams.get("Proyecto");

    // Cantidad predeterminada (puedes agregar un input para editar si es necesario)
    const cantidad = 1;

    // Enviar datos al servidor
    $.ajax({
        type: "POST",
        url: "TpuTarea.aspx/GuardarMaterialSeleccionado",
        contentType: "application/json; charset=utf-8",
        data: JSON.stringify({
            idMaterial: idmat,
            descripcion: decodeURIComponent(descripcion).replace(/\|/g, "'"),
            unidad: unidad,
            precioUnitario: precio,
            cantidad: cantidad,
            idTareaCotizacion: idTareaCotizacion,
            idCotizacion: idCotizacion,
            numeroPartida: numeroPartida,
            proyecto: proyecto
        }),
        success: function (response) {
            const resultado = JSON.parse(response.d);
            
            if (resultado.success) {
                //Swal.fire("Éxito", "Material agregado correctamente.", "success");
                //Actualizar la tabla
                $('#modalSeleccionarMaterial').modal('hide');
                cargarMaterialesAgregados(idCotizacion, idTareaCotizacion);

            } else {
                Swal.fire("Error", resultado.message, "error");
            }
        },
        error: function (xhr, status, error) {
            console.error("Error al procesar la respuesta del servidor:", response);
            Swal.fire("Error", "No se pudo agregar el material. Intente nuevamente.", "error");
        }
    });
}


function abrirModalNuevaMaquinaria() {
    // Mostrar el modal con el ID 'modalNuevaMaquinaria'
    $('#modalNuevaMaquinaria').modal('show');
}

let paginaActualMaquinaria = 1;
let totalPaginasMaquinaria = 1;
let terminoBusquedaMaquinaria = ""; // Término actual de búsqueda

function cargarMaquinaria(pagina = 1, registrosPorPagina = 10, termino = terminoBusquedaMaquinaria) {
    // Evita cargar páginas fuera de rango
    if (pagina < 1 || (totalPaginasMaquinaria && pagina > totalPaginasMaquinaria)) return;

    $.ajax({
        type: "POST",
        url: "TpuTarea.aspx/ObtenerMaquinaria",
        data: JSON.stringify({ termino: termino, pagina: pagina, registrosPorPagina: registrosPorPagina }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            let resultado;
            try {
                resultado = JSON.parse(response.d);
            } catch (error) {
                console.error("Error al parsear la respuesta:", error);
                Swal.fire("Error", "Respuesta inválida del servidor.", "error");
                return;
            }

            if (resultado && Array.isArray(resultado.materiales)) {
                // Actualiza las variables globales de paginación
                paginaActualMaquinaria = pagina;
                totalPaginasMaquinaria = resultado.totalPaginas || 1;

                // Llena la tabla con las maquinarias
                let tabla = $("#tablaMaquinariaN tbody");
                tabla.empty(); // Limpia las filas anteriores

                resultado.materiales.forEach(material => {
                    tabla.append(`
                        <tr>
                            <td>${material.idmat}</td>
                            <td>${material.Descripcionmat}</td>
                            <td>${material.unidadmat}</td>
                            <td>${material.costoumat.toFixed(2)}</td>
                            <td>
                                <button type="button" class="btn btn-sm btn-primary"
                                    onclick="seleccionarMaquinaria('${material.idmat}', 
                                                                    '${encodeURIComponent(material.Descripcionmat)}', 
                                                                    '${material.unidadmat}', 
                                                                    '${material.costoumat}')">Seleccionar</button>
                            </td>
                        </tr>
                    `);
                });

                // Actualiza los botones de paginación
                actualizarBotonesPaginacionMaquinaria();

                // Asegúrate de que el modal esté visible
                $('#modalSeleccionarMaquinaria').modal('show');
            } else {
                console.error("Datos inválidos o vacíos:", resultado);
                Swal.fire("Sin resultados", "No se encontraron maquinarias.", "info");
            }
        },
        error: function (xhr, status, error) {
            console.error("Error al cargar maquinarias:", xhr.responseText);
            Swal.fire("Error", "No se pudieron cargar las maquinarias. Intenta nuevamente.", "error");
        }
    });
}

function actualizarBotonesPaginacionMaquinaria() {
    $('#paginaActualMaquinaria').text(paginaActualMaquinaria);
    $('#totalPaginasMaquinaria').text(totalPaginasMaquinaria);

    // Habilita o deshabilita los botones según la página actual
    $('#btnAnteriorMaquinaria').prop('disabled', paginaActualMaquinaria <= 1);
    $('#btnSiguienteMaquinaria').prop('disabled', paginaActualMaquinaria >= totalPaginasMaquinaria);
}


function buscarMaquinaria(event) {
    event.preventDefault(); // Evita el recargado de la página
    terminoBusquedaMaquinaria = $("#txtBuscarMaquinaria").val(); // Actualiza el término de búsqueda
    cargarMaquinaria(1, 10, terminoBusquedaMaquinaria); // Carga desde la primera página
}



function seleccionarMaquinaria(idmat, descripcion, unidad, precio) {
    // Valores extraídos de la URL
    const urlParams = new URLSearchParams(window.location.search);
    const idTareaCotizacion = urlParams.get("idTareaCotizacion");
    const idCotizacion = urlParams.get("idCotizacion");
    const numeroPartida = urlParams.get("numeroPartida");
    const proyecto = urlParams.get("Proyecto");

    // Cantidad predeterminada (puedes agregar un input para editar si es necesario)
    const cantidad = 1;

    $.ajax({
        type: "POST",
        url: "TpuTarea.aspx/GuardarMaquinariaExistente",
        contentType: "application/json; charset=utf-8",
        data: JSON.stringify({
            idMaterial: idmat,
            descripcion: descripcion,
            unidad: unidad,
            precioUnitario: precio,
            cantidad: cantidad,
            idTareaCotizacion: idTareaCotizacion,
            idCotizacion: idCotizacion,
            numeroPartida: numeroPartida,
            proyecto: proyecto
        }),
        success: function (response) {
            //alert("Maquinaria agregada correctamente.");
            //location.reload(); // Recargar para actualizar la tabla
            //Actualizar la tabla
            $('#modalSeleccionarMaquinaria').modal('hide');
            cargarMaquinariaAgregados(idCotizacion, idTareaCotizacion);
        },
        error: function (xhr, status, error) {
            alert("Error al agregar la maquinaria: " + xhr.responseText);
        }
    });
}

function guardarNuevaMaquinaria() {
    const familia = "Renta de maquinaria"; // Configuración fija
    const unidad = document.getElementById("ddlUnidadNuevo").value;
    const precioUnitario = parseFloat(document.getElementById("txtPrecioUnitarioNuevo").value) || 0;
    const cantidad = parseFloat(document.getElementById("txtCantidadNuevo").value) || 0;
    const descripcion = document.getElementById("txtDescripcionNuevo").value;

    console.log("Unidad:", unidad);
    console.log("Precio Unitario:", precioUnitario);
    console.log("Cantidad:", cantidad);
    console.log("Descripción:", descripcion);

    // Extraer valores de la URL
    const urlParams = new URLSearchParams(window.location.search);
    const idTareaCotizacion = urlParams.get("idTareaCotizacion");
    const idCotizacion = urlParams.get("idCotizacion");
    const numeroPartida = urlParams.get("numeroPartida");
    const proyecto = urlParams.get("Proyecto");

    // Validar datos antes de enviar
    if (!unidad) {
        alert("Por favor, selecciona una unidad válida.");
        return;
    }
    if (precioUnitario <= 0) {
        alert("Por favor, ingresa un precio unitario válido.");
        return;
    }
    if (cantidad <= 0) {
        alert("Por favor, ingresa una cantidad válida.");
        return;
    }
    if (!descripcion.trim()) {
        alert("Por favor, ingresa una descripción.");
        return;
    }

    // Enviar datos al servidor
    $.ajax({
        type: "POST",
        url: "TpuTarea.aspx/GuardarMaquinariaNueva",
        contentType: "application/json; charset=utf-8",
        data: JSON.stringify({
            familia: familia,
            unidad: unidad,
            precioUnitario: precioUnitario,
            cantidad: cantidad,
            descripcion: descripcion,
            idTareaCotizacion: idTareaCotizacion,
            idCotizacion: idCotizacion,
            numeroPartida: numeroPartida,
            proyecto: proyecto
        }),
        success: function (response) {
            alert("Maquinaria guardada exitosamente.");
            $('#modalNuevaMaquinaria').modal('hide');
            location.reload(); // Recargar la página para actualizar la tabla
        },
        error: function (xhr, status, error) {
            alert("Error al guardar la maquinaria: " + xhr.responseText);
        }
    });
}

// Función común para la paginación
function actualizarBotonesPaginacion() {
    $('#paginaActual').text(paginaActual);
    $('#totalPaginas').text(totalPaginas);
    $('#btnAnterior').prop('disabled', paginaActual <= 1);
    $('#btnSiguiente').prop('disabled', paginaActual >= totalPaginas);
}

function eliminarMaquinaria(idDetalleTarea) {
    Swal.fire({
        title: "¿Estás seguro?",
        text: "Esta maquinaria será eliminada permanentemente.",
        icon: "warning",
        showCancelButton: true,
        confirmButtonText: "Sí, eliminar",
        cancelButtonText: "Cancelar",
    }).then((result) => {
        if (result.isConfirmed) {
            $.ajax({
                type: "POST",
                url: "TpuTarea.aspx/EliminarMaquinariaAjax",
                data: JSON.stringify({ idDetalleTarea: idDetalleTarea }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    //Swal.fire("¡Eliminado!", response.d, "success");
                    // Recargar los datos sin refrescar la página completa
                    location.reload();
                },
                error: function (xhr, status, error) {
                    Swal.fire("Error", "No se pudo eliminar la maquinaria. Intente nuevamente.", "error");
                    console.error("Error: ", xhr.responseText);
                },
            });
        }
    });
}

function abrirModalManoDeObra() {
    event.preventDefault()
    cargarManoDeObra(); // Carga los datos antes de mostrar el modal
    $('#modalManoDeObra').modal('show');
}



function cargarManoDeObra() {
    $.ajax({
        type: "POST",
        url: "TpuTarea.aspx/ObtenerManoDeObra", // URL del WebMethod
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            let resultado;

            try {
                // Parsear el JSON que viene dentro de la propiedad `d`
                resultado = JSON.parse(response.d);
            } catch (error) {
                console.error("Error al parsear la respuesta:", error);
                Swal.fire("Error", "Respuesta inválida del servidor.", "error");
                return;
            }

            if (resultado.success) {
                let manoDeObra = resultado.data; // Obtener los datos
                let tabla = $("#tablaManoDeObra"); // Seleccionar el cuerpo de la tabla
                let total = 0; // Inicializar el total
                tabla.empty(); // Limpiar cualquier dato existente

                // Iterar sobre los datos para crear las filas
                manoDeObra.forEach((item, index) => {
                    let fila = `
                    <tr>
                        <td>${index + 1}</td>
                        <td>${item.Puesto}</td>
                        <td>
                            <button id="btn-agregar-${item.Id}" class="btn btn-primary btn-sm" 
                                onclick="agregarManoDeObra(${item.Id}, '${item.Puesto}', '${item.Unidad}', ${item.Costo});">
                                Agregar
                            </button>
                        </td>
                        <td style="display:none;">
                            <input type="number" class="form-control cantidad-input"
                                id="cantidad-${item.Id}" min="0" step="1" value="1"/>
                        </td>
                    </tr>
                `;
                    tabla.append(fila); // Agregar la fila a la tabla
                });

                
            } else {
                console.error("Error en la respuesta del servidor:", resultado.message);
                Swal.fire("Error", resultado.message, "error");
            }
        },
        error: function (xhr, status, error) {
            console.error("Error al obtener mano de obra:", error);
            Swal.fire("Error", "No se pudo obtener la mano de obra.", "error");
        }
    });
}

function cargarMaterialesAgregados(idCotizacion, idTarea) {

    $.ajax({
        type: "POST",
        url: "TpuTarea.aspx/ObtenerMaterialesDetallesTarea",
        data: JSON.stringify({ idCotizacion: idCotizacion, idTarea: idTarea }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            let resultado;

            try {
                resultado = response.d;
            } catch (error) {
                console.error("Error al parsear la respuesta:", error);
                Swal.fire("Error", "Respuesta inválida del servidor.", "error");
                return;
            }

            if (resultado.success) {
                const manoDeObra = resultado.data;
                const tabla = $("#tablaMateriales");
                let totalManoDeObra = 0;

                // Limpiar la tabla antes de agregar los datos
                tabla.empty();

                // Iterar sobre los datos de Mano de Obra
                manoDeObra.forEach((item, index) => {
                    const subtotal = item.PrecioUnitario * item.Cantidad;
                    totalManoDeObra += subtotal;

                    const fila = `
                        <tr>
                            <td>${index + 1}</td>
                            <td class="text-left">${item.DescripcionMaterial}</td>
                            <td>${item.UnidadMaterial}</td>
                            <td>
                                <input type="text" class="form-control cantidad-editable material-cantidad text-right"
                                    value="${item.Cantidad}"
                                    data-id="${item.IdDetalleTarea}"
                                    onblur="actualizarCantidadMaquinariaMaterial(this)" />
                            </td>
                            <td>
                                <input type="text" class="form-control cantidad-editable material-precioU text-right"
                                    value="${item.PrecioUnitario}"
                                    data-id="${item.IdDetalleTarea}"
                                    onblur="actualizarPrecioUnitarioMaquinariaMaterial(this)" />
                            </td>
                            <td class="text-right">$${truncarDecimales(item.PrecioTotal, 4)}</td>
                            <td>
                                <a href="javascript:void(0);" onclick="eliminarMaterial('${item.IdDetalleTarea}')">Eliminar</a>
                            </td>
                        </tr>
                    `;
                    tabla.append(fila);
                });

                calcularTotalMateriales();
            } else {
                console.error("Error en la respuesta del servidor:", resultado.message);
                Swal.fire("Error", resultado.message, "error");
            }
        },
        error: function (xhr, status, error) {
            console.error("Error al obtener materiales:", xhr.responseText);
            Swal.fire("Error", "No se pudo obtener los materiales.", "error");
        },
    });
}
function cargarMaquinariaAgregados(idCotizacion, idTarea) {

    $.ajax({
        type: "POST",
        url: "TpuTarea.aspx/ObtenerMaquinariaDetallesTarea",
        data: JSON.stringify({ idCotizacion: idCotizacion, idTarea: idTarea }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            let resultado;

            try {
                resultado = response.d;
            } catch (error) {
                console.error("Error al parsear la respuesta:", error);
                Swal.fire("Error", "Respuesta inválida del servidor.", "error");
                return;
            }

            if (resultado.success) {
                const manoDeObra = resultado.data;
                const tabla = $("#tablaMaquinaria");
                let totalManoDeObra = 0;

                // Limpiar la tabla antes de agregar los datos
                tabla.empty();

                // Iterar sobre los datos de Mano de Obra
                manoDeObra.forEach((item, index) => {
                    const subtotal = item.PrecioUnitario * item.Cantidad;
                    totalManoDeObra += subtotal;

                    const fila = `
                        <tr>
                            <td>${index + 1}</td>
                            <td class="text-left">${item.DescripcionMaterial}</td>
                            <td>${item.UnidadMaterial}</td>
                            <td>
                                <input type="text" class="form-control cantidad-editable material-cantidad text-right"
                                    value="${item.Cantidad}"
                                    data-id="${item.IdDetalleTarea}"
                                    onblur="actualizarCantidadMaquinariaMaterial(this)" />
                            </td>
                            <td>
                                <input type="text" class="form-control cantidad-editable material-precioU text-right"
                                    value="${item.PrecioUnitario}"
                                    data-id="${item.IdDetalleTarea}"
                                    onblur="actualizarPrecioUnitarioMaquinariaMaterial(this)" />
                            </td>
                            <td class="text-right">${truncarDecimales(item.PrecioTotal, 4)}</td>
                            <td>
                                <a href="javascript:void(0);" onclick="eliminarMaquinaria('${item.IdDetalleTarea}')">Eliminar</a>
                            </td>
                        </tr>
                    `;
                    tabla.append(fila);
                });

                calcularTotalMaquinaria();
            } else {
                console.error("Error en la respuesta del servidor:", resultado.message);
                Swal.fire("Error", resultado.message, "error");
            }
        },
        error: function (xhr, status, error) {
            console.error("Error al obtener maquinaria:", xhr.responseText);
            Swal.fire("Error", "No se pudo obtener la maquinaria.", "error");
        },
    });
}

// Función para habilitar el botón "Agregar" al ingresar cantidad
function habilitarBotonAgregar(id) {
    let cantidad = $(`#cantidad-${id}`).val();
    $(`#btn-agregar-${id}`).prop("disabled", !(cantidad > 0)); // Habilitar si cantidad > 0
}

function agregarManoDeObra(idMaterial, descripcion, unidad, precio) {
    event.preventDefault();
    const cantidad = parseFloat($(`#cantidad-${idMaterial}`).val()); // Obtener la cantidad desde el input

    if (!cantidad || cantidad <= 0) {
        Swal.fire("Error", "Por favor, ingrese una cantidad válida.", "error");
        return;
    }

    // Extraer valores de la URL
    const urlParams = new URLSearchParams(window.location.search);
    const idTareaCotizacion = urlParams.get("idTareaCotizacion");
    const idCotizacion = urlParams.get("idCotizacion");
    const numeroPartida = urlParams.get("numeroPartida");
    const proyecto = urlParams.get("Proyecto");

    // Extraer los porcentajes desde el DOM
    const porcentajeHerramienta = parseFloat($("#porcentajeHerramienta").val()) || 0;
    const porcentajeSeguridad = parseFloat($("#porcentajeSeguridad").val()) || 0;
    const porcentajeSupervision = parseFloat($("#porcentajeSupervision").val()) || 0;

    $.ajax({
        type: "POST",
        url: "TpuTarea.aspx/AgregarManoDeObra",
        contentType: "application/json; charset=utf-8",
        data: JSON.stringify({
            idCotizacion: idCotizacion,
            idTarea: idTareaCotizacion,
            idMaterial: idMaterial,
            unidadMaterial: unidad,
            idProyecto: proyecto,
            numeroPartida: numeroPartida,
            descripcionMaterial: descripcion,
            familiaMaterial: "Mano de Obra",
            precioUnitario: precio,
            cantidad: cantidad,
            porcentajeHerramienta: porcentajeHerramienta,
            porcentajeSeguridad: porcentajeSeguridad,
            porcentajeSupervision: porcentajeSupervision,
        }),
        success: function (response) {
            //Swal.fire("Éxito", "Se agregó la mano de obra correctamente.", "success");

            // Refrescar la tabla
            if (idCotizacion && idTareaCotizacion) {
                cargarManoDeObraAgregada(idCotizacion, idTareaCotizacion);
            }
        },
        error: function (xhr, status, error) {
            console.error("Error al agregar mano de obra:", xhr.responseText);
            Swal.fire("Error", "No se pudo agregar la mano de obra. Intente nuevamente.", "error");
        },
    });
}



function eliminarManoDeObra(idDetalleTarea) {
    event.preventDefault();

    Swal.fire({
        title: "¿Estás seguro?",
        text: "Esta mano de obra será eliminada permanentemente.",
        icon: "warning",
        showCancelButton: true,
        confirmButtonText: "Sí, eliminar",
        cancelButtonText: "Cancelar",
    }).then((result) => {
        if (result.isConfirmed) {
            // Extraer los porcentajes desde el DOM
            const porcentajeHerramienta = parseFloat($("#porcentajeHerramienta").val()) || 0;
            const porcentajeSeguridad = parseFloat($("#porcentajeSeguridad").val()) || 0;
            const porcentajeSupervision = parseFloat($("#porcentajeSupervision").val()) || 0;

            $.ajax({
                type: "POST",
                url: "TpuTarea.aspx/EliminarManoDeObra", // WebMethod para eliminar mano de obra
                data: JSON.stringify({
                    idDetalleTarea: idDetalleTarea,
                    porcentajeHerramienta: porcentajeHerramienta,
                    porcentajeSeguridad: porcentajeSeguridad,
                    porcentajeSupervision: porcentajeSupervision,
                }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    //Swal.fire("¡Eliminado!", response.d, "success");

                    // Extraer los parámetros necesarios desde la URL
                    const urlParams = new URLSearchParams(window.location.search);
                    const idCotizacion = urlParams.get("idCotizacion");
                    const idTarea = urlParams.get("idTareaCotizacion");

                    if (idCotizacion && idTarea) {
                        cargarManoDeObraAgregada(idCotizacion, idTarea);
                    }
                },
                error: function (xhr, status, error) {
                    console.error("Error al eliminar la mano de obra:", xhr.responseText);
                    Swal.fire("Error", "No se pudo eliminar la mano de obra. Intente nuevamente.", "error");
                },
            });
        }
    });
}

function actualizarManoDeObra(idDetalleTarea) {
    // Extraer los porcentajes desde el DOM
    const porcentajeHerramienta = parseFloat($("#porcentajeHerramienta").val()) || 0;
    const porcentajeSeguridad = parseFloat($("#porcentajeSeguridad").val()) || 0;
    const porcentajeSupervision = parseFloat($("#porcentajeSupervision").val()) || 0;

    // Encuentra el input que tiene el data-id correcto 
    const input = $(`input[data-id='manoObra${idDetalleTarea}']`);
    // Obtiene el nuevo valor del input 
    var nuevoPrecioUnitario = parseFloat(input.val());
    
    if (isNaN(nuevoPrecioUnitario)) {
        console.error("El nuevo precio unitario no es válido:", input.val());
        Swal.fire("Error", "El nuevo precio unitario no es válido.", "error");
        return;
    }
    nuevoPrecioUnitario = truncarDecimales(nuevoPrecioUnitario, 4);
    input.val(nuevoPrecioUnitario);

    // Encuentra el input que tiene el data-id correcto 
    const inputC = $(`input[data-id='manoObraCantidad${idDetalleTarea}']`);
    // Obtiene el nuevo valor del input 
    var nuevaCantidad = parseFloat(inputC.val());
    
    if (isNaN(nuevaCantidad)) {
        console.error("La cantidad ingresada en mano de obra no es válida:", input.val());
        Swal.fire("Error", "La cantidad ingresada en mano de obra no es válida.", "error");
        return;
    }
    nuevaCantidad = truncarDecimales(nuevaCantidad, 4);
    inputC.val(nuevaCantidad);

    $.ajax({
        type: "POST",
        url: "TpuTarea.aspx/ActualizarManoDeObra", // WebMethod para eliminar mano de obra
        data: JSON.stringify({
            idDetalleTarea: idDetalleTarea,
            porcentajeHerramienta: porcentajeHerramienta,
            porcentajeSeguridad: porcentajeSeguridad,
            porcentajeSupervision: porcentajeSupervision,
            precioUnitario: nuevoPrecioUnitario,
            cantidad: nuevaCantidad,
        }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            //Swal.fire("Actualizado con éxito", response.d, "success");

            // Extraer los parámetros necesarios desde la URL
            const urlParams = new URLSearchParams(window.location.search);
            const idCotizacion = urlParams.get("idCotizacion");
            const idTarea = urlParams.get("idTareaCotizacion");

            if (idCotizacion && idTarea) {
                cargarManoDeObraAgregada(idCotizacion, idTarea);
            }
        },
        error: function (xhr, status, error) {
            console.error("Error al actualizar la mano de obra:", xhr.responseText);
            Swal.fire("Error", "No se pudo actualizar la mano de obra. Intente nuevamente.", "error");
        },
    });
}

function cargarManoDeObraAgregada(idCotizacion, idTarea) {

    $.ajax({
        type: "POST",
        url: "TpuTarea.aspx/ObtenerManoDeObraDetallesTarea",
        data: JSON.stringify({ idCotizacion: idCotizacion, idTarea: idTarea }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            let resultado;

            try {
                resultado = response.d;
            } catch (error) {
                console.error("Error al parsear la respuesta:", error);
                Swal.fire("Error", "Respuesta inválida del servidor.", "error");
                return;
            }

            if (resultado.success) {
                const manoDeObra = resultado.data;
                const tabla = $("#tablaManoDeObraAgregada");
                let totalManoDeObra = 0;

                // Limpiar la tabla antes de agregar los datos
                tabla.empty();

                // Iterar sobre los datos de Mano de Obra
                manoDeObra.forEach((item, index) => {
                    const subtotal = item.PrecioUnitario * item.Cantidad;
                    totalManoDeObra += subtotal;

                    const fila = `
                        <tr>
                            <td>${index + 1}</td>
                            <td class="text-left">${item.DescripcionMaterial}</td>
                            <td>${item.UnidadMaterial}</td>
                            <td>
                                <input type="text" class="form-control text-right" data-id="manoObraCantidad${item.IdDetalleTarea}"
                                    value="${truncarDecimales(item.Cantidad, 4)}" onblur="actualizarManoDeObra(${item.IdDetalleTarea})">
                            </td>
                            <td>
                                <input type="text" class="form-control precio-unitario text-right" data-id="manoObra${item.IdDetalleTarea}" 
                                    value="${truncarDecimales(item.PrecioUnitario, 4)}" onblur="actualizarManoDeObra(${item.IdDetalleTarea})" />
                            </td>
                            <td class="text-right">
                                ${truncarDecimales((item.Cantidad * item.PrecioUnitario), 4)}
                            </td>
                            <td>
                                <button class="btn btn-danger btn-sm" 
                                    onclick="eliminarManoDeObra(${item.IdDetalleTarea});">
                                    Eliminar
                                </button>
                            </td>
                        </tr>
                    `;
                    tabla.append(fila);
                });

                // Pintar el Total de Mano de Obra en el pie de la tabla
                $("#totalManoDeObra").text(`$${truncarDecimales(totalManoDeObra, 4)}`);

                // Recalcular y pintar los Gastos Adicionales y Total General
                var PorcentajeHerramienta = $("#porcentajeHerramienta").val();
                var PorcentajeSeguridad = $("#porcentajeSeguridad").val();
                var PorcentajeSupervision = $("#porcentajeSupervision").val();

                var subtotal;
                var subtotalHerramienta = (totalManoDeObra * PorcentajeHerramienta / 100);
                var subtotalSeguridad = (totalManoDeObra * PorcentajeSeguridad / 100);
                var subtotalSupervision = (totalManoDeObra * PorcentajeSupervision / 100);
                var subtotal = subtotalHerramienta + subtotalSeguridad + subtotalSupervision;

                $("#subtotalHerramienta").text(`$${truncarDecimales(subtotalHerramienta, 4)}`);
                $("#subtotalSeguridad").text(`$${truncarDecimales(subtotalSeguridad, 4)}`);
                $("#subtotalSupervision").text(`$${truncarDecimales(subtotalSupervision, 4)}`);
                $("#totalAdicional").text(`$${truncarDecimales(subtotal, 4)}`);
            } else {
                console.error("Error en la respuesta del servidor:", resultado.message);
                Swal.fire("Error", resultado.message, "error");
            }
        },
        error: function (xhr, status, error) {
            console.error("Error al obtener mano de obra:", xhr.responseText);
            Swal.fire("Error", "No se pudo obtener la mano de obra.", "error");
        },
    });
}

function actualizarPorcentaje(tipo, nuevoValor) {
    // Validar el nuevo valor
    if (nuevoValor < 0 || isNaN(nuevoValor)) {
        Swal.fire("Error", "El porcentaje debe ser un número positivo.", "error");
        return;
    }

    // Extraer los parámetros necesarios desde la URL
    const urlParams = new URLSearchParams(window.location.search);
    const idCotizacion = urlParams.get("idCotizacion");
    const idTarea = urlParams.get("idTareaCotizacion");
    const idProyecto = urlParams.get("Proyecto");

    // Determinar qué porcentaje se está actualizando
    let columna = "";
    if (tipo === "Herramienta") columna = "PorcentajeHerramienta";
    if (tipo === "Seguridad") columna = "PorcentajeSeguridad";
    if (tipo === "Supervision") columna = "PorcentajeSupervision";

    console.log("Actualizando porcentaje:", { columna, nuevoValor });

    // Llamada AJAX para actualizar el porcentaje en la base de datos
    $.ajax({
        type: "POST",
        url: "TpuTarea.aspx/ActualizarPorcentaje", // Método web para actualizar el porcentaje
        contentType: "application/json; charset=utf-8",
        data: JSON.stringify({
            idCotizacion: parseInt(idCotizacion),
            idTarea: parseInt(idTarea),
            idProyecto: parseInt(idProyecto),
            columna: columna,
            nuevoValor: parseFloat(nuevoValor),
        }),
        success: function (response) {
            console.log("Respuesta del servidor:", response);

            const resultado = response.d;
            if (resultado.success) {
                //Swal.fire("Éxito", "El porcentaje se actualizó correctamente.", "success");
                cargarTotalesConsolidados();
                // Recalcular y pintar los Gastos Adicionales y Total General
                cargarManoDeObraAgregada(idCotizacion, idTarea);
            } else {
                Swal.fire("Error", resultado.message, "error");
            }
        },
        error: function (xhr, status, error) {
            console.error("Error al actualizar el porcentaje:", xhr.responseText);
            //Swal.fire("Error", "No se pudo actualizar el porcentaje. Intente nuevamente.", "error");
        },
    });
}

function cargarTotalesConsolidados() {
    console.log("Iniciando carga de totales consolidados...");

    // Obtener parámetros desde la URL
    const idCotizacion = obtenerParametroUrl("idCotizacion");
    const idTarea = obtenerParametroUrl("idTareaCotizacion");

    if (!idCotizacion || !idTarea) {
        console.error("Parámetros inválidos: idCotizacion o idTarea no están presentes.");
        Swal.fire("Error", "Parámetros inválidos en la URL.", "error");
        return;
    }

    fetch("TpuTarea.aspx/ObtenerTotalesConsolidados", {
        method: "POST",
        headers: {
            "Content-Type": "application/json",
        },
        body: JSON.stringify({
            idCotizacion: parseInt(idCotizacion),
            idTarea: parseInt(idTarea),
        }),
    })
        .then((response) => response.json())
        .then((data) => {
            const result = data.d;
            if (result.success) {
                const data = result.data;

                // Actualizar valores en el DOM
                $("#totalManoDeObra").text(`$${truncarDecimales(data.TotalManoDeObra, 4)}`);
                $("#totalGeneral").text(`$${truncarDecimales(data.TotalGeneral, 4)}`);

                

            } else {
                //Swal.fire("Error", result.message, "error");
            }
        })
        .catch((error) => {
            console.error("Error en la solicitud:", error);
            Swal.fire("Error", "No se pudo obtener los totales consolidados. Intente nuevamente.", "error");
        });
}



function cargarViaticos(idTareaCotizacion, idCotizacion, numeroPartida, idProyecto) {
    $.ajax({
        type: "POST",
        url: "TpuTarea.aspx/BuscarViaticos",
        contentType: "application/json; charset=utf-8",
        data: JSON.stringify({
            idTareaCotizacion: idTareaCotizacion,
            idCotizacion: idCotizacion,
            numeroPartida: numeroPartida,
            idProyecto: idProyecto,
        }),
        success: function (response) {
            let resultado;

            try {
                resultado = JSON.parse(response.d);
                console.log("Datos iniciales cargados:", resultado);
            } catch (error) {
                console.error("Error al parsear la respuesta:", error);
                Swal.fire("Error", "Respuesta inválida del servidor.", "error");
                return;
            }

            if (resultado.success && resultado.data.length > 0) {
                resultado.data.forEach((item) => {
                    console.log("Procesando item:", item);
                    const row = $(`#tablaComidasHospedaje tr:contains('${item.Descripcion}')`);
                    if (row.length > 0) {
                        row.find(".cantidad-editable").val(item.Cantidad);
                        row.find(".cantidad-editable").attr("data-idDetalleTarea", item.IdDetalleTarea);
                        row.find(".precio-unitario").val(item.PrecioUnitario);
                        var total = (item.Cantidad * item.PrecioUnitario);
                        total = truncarDecimales(total, 4);
                        row.find("td:nth-child(6)").text(`$${total}`);
                    } else {
                        console.warn("Fila no encontrada para:", item.Descripcion);
                    }
                });
                // Calcular el total de viáticos después de actualizar las filas
                calcularTotalViaticos(resultado.data);
            } else {
                console.warn("No se encontraron registros en la base de datos.");
            }
        },
        error: function (xhr, status, error) {
            console.error("Error al cargar los viáticos:", xhr.responseText);
            Swal.fire("Error", "No se pudieron cargar los viáticos. Intente nuevamente.", "error");
        },
    });
}

function calcularTotalViaticos(data) {
    let totalViaticos = 0; // Inicializa el total de viáticos

    // Itera sobre los datos recibidos
    data.forEach((item) => {
        let cantidad = parseFloat(item.Cantidad) || 0;
        let precioUnitario = parseFloat(item.PrecioUnitario) || 0;

        // Truncar cantidad y precio unitario a 4 decimales
        cantidad = truncarDecimales(cantidad, 4);
        precioUnitario = truncarDecimales(precioUnitario, 4);

        if (isNaN(cantidad) || isNaN(precioUnitario)) {
            console.warn("Datos inválidos: Cantidad o Precio Unitario no válidos.", item);
            return; // Salta esta iteración si los datos son inválidos
        }

        // Calcula el total de la fila
        let totalFila = cantidad * precioUnitario;
        totalFila = truncarDecimales(totalFila, 2); // Truncar total de fila a 2 decimales

        // Acumula el total
        totalViaticos += totalFila;

        console.log(`Procesando item: Cantidad=${cantidad}, Precio Unitario=${precioUnitario}, Total Fila=${totalFila}`);
    });

    // Truncar total general a 2 decimales
    totalViaticos = truncarDecimales(totalViaticos, 2);

    // Actualiza el total general en el pie de la tabla
    $("#totalViaticos").text(`$${totalViaticos.toFixed(2)}`);
    console.log("Total Viáticos Calculado:", totalViaticos);
}



function actualizarCantidad(input) {
    const cantidad = parseFloat(input.value) || 0;
    const idDetalleTarea = $(input).data("idDetalleTarea");
    const precioUnitario = parseFloat(
        $(input).closest("tr").find("td:nth-child(5)").text().replace("$", "")
    );
    const total = cantidad * precioUnitario;

    console.log("Datos capturados para actualizar:", { idDetalleTarea, cantidad, precioUnitario });

    if (!idDetalleTarea) {
        console.error("Error: idDetalleTarea no está definido.");
        Swal.fire("Error", "No se pudo identificar el detalle de tarea.", "error");
        return;
    }

    $(input).closest("tr").find("td:nth-child(6)").text(`$${total.toFixed(2)}`);

    $.ajax({
        type: "POST",
        url: "TpuTarea.aspx/ActualizarCantidad",
        contentType: "application/json; charset=utf-8",
        data: JSON.stringify({ idDetalleTarea, cantidad, total }),
        success: function (response) {
            try {
                const resultado = JSON.parse(response.d);
                if (resultado.success) {
                    Swal.fire("Éxito", "Cantidad actualizada correctamente.", "success");
                } else {
                    console.error("Error en la respuesta del servidor:", resultado.message);
                    Swal.fire("Error", resultado.message, "error");
                }
            } catch (error) {
                console.error("Error al parsear la respuesta:", error);
                Swal.fire("Error", "Respuesta inválida del servidor.", "error");
            }
        },
        error: function (xhr) {
            console.error("Error al actualizar la cantidad:", xhr.responseText);
            Swal.fire("Error", "No se pudo actualizar la cantidad.", "error");
        },
    });
}



function guardarOActualizarViaticos(tipo) {
    const filaId = tipo === "comida" ? "#fila-comida" : "#fila-hospedaje";
    const fila = $(filaId);
    var cantidad = parseFloat(fila.find(".cantidad-editable").val()) || 0;
    cantidad = truncarDecimales(cantidad, 4);
    fila.find(".cantidad-editable").val(cantidad);

    var precioUnitario = parseFloat(fila.find(".precio-unitario").val()) || 0;
    precioUnitario = truncarDecimales(precioUnitario, 4);
    fila.find(".precio-unitario").val(precioUnitario);
    const descripcion = tipo === "comida" ? "Comidas" : "Hospedaje";
    const idDetalleTarea = fila.find(".cantidad-editable").data("idDetalleTarea");

    // Extraer valores de la URL
    const urlParams = new URLSearchParams(window.location.search);
    const idTareaCotizacion = urlParams.get("idTareaCotizacion");
    const idCotizacion = urlParams.get("idCotizacion");
    const numeroPartida = urlParams.get("numeroPartida");
    const idProyecto = urlParams.get("Proyecto");

    $.ajax({
        type: "POST",
        url: "TpuTarea.aspx/GuardarOActualizarViaticos",
        contentType: "application/json; charset=utf-8",
        data: JSON.stringify({
            idDetalleTarea: idDetalleTarea || 0,
            idTareaCotizacion,
            idCotizacion,
            numeroPartida,
            idProyecto,
            descripcion,
            unidad: fila.find("td:nth-child(3)").text(),
            cantidad,
            precioUnitario,
            total: cantidad * precioUnitario,
        }),
        success: function (response) {
            const resultado = JSON.parse(response.d);
            if (resultado.success) {
                //Swal.fire("Éxito", "Registro guardado o actualizado correctamente.", "success");

                // Extraer los parámetros de la URL o mantenerlos en variables globales
                const urlParams = new URLSearchParams(window.location.search);
                const idTareaCotizacion = urlParams.get("idTareaCotizacion");
                const idCotizacion = urlParams.get("idCotizacion");
                const numeroPartida = urlParams.get("numeroPartida");
                const idProyecto = urlParams.get("Proyecto");

                // Asegurarte de pasar los valores necesarios
                cargarViaticos(idTareaCotizacion, idCotizacion, numeroPartida, idProyecto);
            } else {
                Swal.fire("Error", resultado.message, "error");
            }
        },

        error: function (xhr) {
            console.error("Error al guardar o actualizar viáticos:", xhr.responseText);
            Swal.fire("Error", "No se pudo guardar el registro.", "error");
        },
    });
}

function obtenerParametroUrl(parametro) {
    console.log("Extrayendo parámetro:", parametro);
    const urlParams = new URLSearchParams(window.location.search);
    const valor = urlParams.get(parametro);
    console.log(`Valor obtenido para ${parametro}:`, valor);
    return valor;
}

function actualizarTotalesTareaCotizacion() {
    event.preventDefault(); // Evita el recargado de la página
    console.log("Iniciando actualización de totales...");

    // Extrayendo parámetros de la URL
    const idCotizacion = obtenerParametroUrl('idCotizacion');
    console.log("Parámetro idCotizacion:", idCotizacion);

    const idTarea = obtenerParametroUrl('idTareaCotizacion');
    console.log("Parámetro idTarea:", idTarea);

    const idProyecto = obtenerParametroUrl('Proyecto');
    console.log("Parámetro idProyecto:", idProyecto);

    const numeroPartida = obtenerParametroUrl('numeroPartida');
    console.log("Parámetro numeroPartida:", numeroPartida);

    // Obteniendo valores de los inputs
    const indirectosPorcentajeElement = document.getElementById('indirectosPorcentaje');
    if (!indirectosPorcentajeElement) {
        console.error("El elemento 'indirectosPorcentaje' no se encuentra en el DOM.");
        return;
    }
    const indirectosPorcentaje = parseFloat(indirectosPorcentajeElement.value) || 0;
    console.log("Porcentaje de indirectos:", indirectosPorcentaje);

    // Realizando la solicitud AJAX
    $.ajax({
        type: "POST",
        url: "TpuTarea.aspx/ActualizarTotalesTareaCotizacion",
        data: JSON.stringify({
            idCotizacion: parseInt(idCotizacion),
            idTarea: parseInt(idTarea),
            idProyecto: parseInt(idProyecto),
            indirectosPorcentaje: indirectosPorcentaje,
            NumeroPartida: numeroPartida,
        }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            console.log("Respuesta del servidor:", response);

            const result = JSON.parse(response.d);
            if (result.success) {
                console.log("Totales actualizados correctamente:");
                console.log("Total General:", result.totalGeneral);
                console.log("Total Indirectos:", result.totalIndirectos);
                console.log("Total Utilidad:", result.totalUtilidad);
                console.log("Total Tarea Base:", result.totalTareaBase);
                console.log("Total Consolidados:", result.totalConsolidados);
                console.log("Suma Total Base:", result.sumaTotalBase);

                cargarTotalesTareaCotizacion();
                Swal.fire("Éxito", "Totales actualizados correctamente.", "success");
            } else {
                console.error("Error en el resultado:", result.message);
            }
        },

        error: function (xhr) {
            console.error("Error en la solicitud AJAX:", xhr.responseText);
        }
    });
}



function cargarTotalesTareaCotizacion() {
    console.log("Cargando totales de la tarea...");

    const idCotizacion = obtenerParametroUrl('idCotizacion');
    const idTarea = obtenerParametroUrl('idTareaCotizacion');
    const idProyecto = obtenerParametroUrl('Proyecto');

    fetch("TpuTarea.aspx/ObtenerTotalesTareaCotizacion", {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify({
            idCotizacion: parseInt(idCotizacion),
            idTarea: parseInt(idTarea),
            idProyecto: parseInt(idProyecto)
        })
    })
        .then(response => response.json())
        .then(data => {
            const result = JSON.parse(data.d);
            if (result.success) {
                console.log("Totales cargados correctamente:", result);

                // Actualizar valores en el DOM
                document.getElementById('subtotalMateriales').innerText = `$${truncarDecimales(result.materiales, 4)}`;
                document.getElementById('subtotalManoObra').innerText = `$${truncarDecimales(result.manoDeObra, 4)}`;
                document.getElementById('subtotalMaquinaria').innerText = `$${truncarDecimales(result.maquinaria, 4)}`;
                document.getElementById('subtotalViaticos').innerText = `$${truncarDecimales(result.viaticos, 4)}`;
                document.getElementById('subtotalIndirectos').innerText = `$${truncarDecimales(result.totalIndirectos, 4)}`;
                //document.getElementById('utilidadTotal').innerText = `$${result.totalUtilidad.toFixed(2)}`;
                document.getElementById('totalFinal').innerText = `$${truncarDecimales(result.totalGeneral, 4)}`;

            } else {
                console.error("Error al cargar los totales:", result.message);
            }
        })
        .catch(error => {
            console.error("Error en la solicitud:", error);
        });
}


function truncarDecimales(num, digits) {
    var numS = num.toString(),
        decPos = numS.indexOf('.'),
        substrLength = decPos == -1 ? numS.length : 1 + decPos + digits,
        trimmedResult = numS.substr(0, substrLength),
        finalResult = isNaN(trimmedResult) ? 0 : trimmedResult;

    // Convertimos a número para eliminar errores, luego a string con ceros
    return Number(finalResult).toFixed(digits);
}
