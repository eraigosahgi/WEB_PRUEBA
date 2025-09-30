app.controller('ImpresionEtiquetasController', function ImpresionEtiquetasController(
    $scope, $rootScope, $location,
    SrvComboTabla, SrvListaGenerica, SrvImpresionEtiquetas
) {
    // 1) Estado global del controlador
    // ------------------------------------------------------------------------

    // ===== VARIABLES GLOBALES =====
    // Formato seleccionado en lookups de cada pestaña (ID del formato de etiqueta)
    var Global_formato_impresion;

    // Instancias de grillas por ID de contenedor (una por pestaña)
    var Global_gridInstances = {};

    // Permisos para impresión de etiquetas
    var Global_Permisos_ImpresionEtiquetas = null;

    // Lista global de datos (productos o detalles) de las consultas
    var Global_listaDatos = [];


    // ===== VARIABLES PESTAÑA PLANO CSV =====
    // Buffer del archivo CSV y su representación parseada
    var Plano_ArchivoCSVContenido = null; // Texto completo del CSV
    var Plano_ListaCSV = [];              // Filas parseadas del CSV

    // Radio: Tipo de búsqueda en CSV (0=Codigo, 1=EAN)
    var Plano_TipoBusquedaSeleccionada = 0;
    $scope.TipoBusquedaSeleccionada = Plano_TipoBusquedaSeleccionada;

    // ===== VARIABLES PESTAÑA DOCUMENTO =====
    // Valores capturados en pestaña Documento (según lookups/inputs)
    var Documento_txt_transaccion; // ID transacción seleccionada
    var Documento_txt_documento;   // Número de documento

    // Lista de productos consultados (pestaña Documento)
    var Documento_listaProducto;

    // Timeout para debounce en selección de productos
    var Documento_selectionTimeout;

    // ===== VARIABLES PESTAÑA MANUAL =====
    // Lista de productos seleccionados en Manual
    var Manual_lista_productos = [];

    // Radio: Tipo de lectura en Manual (0=Manual, 1=Elegir productos)
    var Manual_TipoLecturaSeleccionada = 0;
    $scope.TipoLecturaSeleccionada = Manual_TipoLecturaSeleccionada;

    // Filtros Manual (persistencia local de selección)
    // Línea y Grupo: arreglos de claves seleccionadas; [] representa "Todos"
    var Manual_Datos_StrLinea = Array.isArray(window.Datos_StrLinea) ? window.Datos_StrLinea : [];
    var Manual_Datos_StrGrupo = Array.isArray(window.Datos_StrGrupo) ? window.Datos_StrGrupo : [];
    var Manual_Datos_StrProducto = Array.isArray(window.Datos_StrProducto) ? window.Datos_StrProducto : [];


    // 2) TabPanel: definición, plantillas y ciclo de vida
    // ------------------------------------------------------------------------
    // Se crea el dxTabPanel con 3 items. El contenido de cada pestaña está
    // definido en templates HTML (tplTabGenerar, tplTabVistaPrevia, tplTabHistorial).
    var tabPanelInstance = $("#ImpresionEtiquetasController #TabPanelImpresionEtiquetas").dxTabPanel({
        items: [
            { title: "Plano CSV", key: "plano" },
            { title: "Documento", key: "documento" },
            { title: "Manual", key: "manual" }
        ],
        itemTemplate: function (itemData, itemIndex, element) {
            // Id del contenedor de la tab igual al título saneado (evita ambigüedad en estilos/JS)
            try {
                var tabId = String(itemData.title || itemData.key || ("tab_" + itemIndex))
                    .replace(/[^A-Za-z0-9]+/g, "_")
                    .replace(/^_+|_+$/g, "");
                element.attr("id", tabId);
            } catch (__) { }
            if (itemData.key === "plano") {
                element.append($("#ImpresionEtiquetasController #tplTabGenerar").html());
            } else if (itemData.key === "documento") {
                element.append($("#ImpresionEtiquetasController #tplTabVistaPrevia").html());
            } else if (itemData.key === "manual") {
                element.append($("#ImpresionEtiquetasController #tplTabHistorial").html());
            }
        },
        selectedIndex: 0,
        deferRendering: false,
        animationEnabled: true,
        swipeEnabled: false
    }).dxTabPanel("instance");

    // Flags para evitar inicializar más de una vez por pestaña
    // (nombres históricos: generar=plano, vistaPrevia=documento, historial=manual)
    var initFlags = {
        generar: false,
        vistaPrevia: false,
        historial: false
    };

    // Inicializa controles/handlers de la pestaña correspondiente al índice actual
    function initTabByIndex(index) {
        var items = tabPanelInstance.option("items") || [];
        var item = items[index];
        if (!item) return;

        if (item.key === "plano" && !initFlags.generar) {
            initGenerarTab();
            initFlags.generar = true;
        } else if (item.key === "documento" && !initFlags.vistaPrevia) {
            initVistaPreviaTab();
            initFlags.vistaPrevia = true;
        } else if (item.key === "manual" && !initFlags.historial) {
            initHistorialTab();
            initFlags.historial = true;
        }
    }

    // Función para limpiar todos los campos y grillas al cambiar de pestaña
    function clearAllFieldsAndGrids() {
        try {
            // Limpiar variables globales
            Global_formato_impresion = null;
            Global_listaDatos = [];
            Documento_txt_transaccion = null;
            Documento_txt_documento = null;
            Plano_ArchivoCSVContenido = null;
            Plano_ListaCSV = [];
            Documento_listaProducto = [];
            if (Documento_selectionTimeout) {
                clearTimeout(Documento_selectionTimeout);
                Documento_selectionTimeout = null;
            }
            Plano_TipoBusquedaSeleccionada = 0;
            $scope.TipoBusquedaSeleccionada = Plano_TipoBusquedaSeleccionada;
            Manual_TipoLecturaSeleccionada = 0;
            $scope.TipoLecturaSeleccionada = Manual_TipoLecturaSeleccionada;

            // Limpiar campos de Plano CSV
            try {
                var formatoPlano = $("#ImpresionEtiquetasController #TxtFormatoEtiqueta_Plano").dxLookup("instance");
                if (formatoPlano) formatoPlano.option("value", null);
                var radio = $("#ImpresionEtiquetasController #TipoBusquedaRadio").dxRadioGroup("instance");
                if (radio) radio.option("value", 0);
                var radioLectura = $("#ImpresionEtiquetasController #TipoLecturaRadio").dxRadioGroup("instance");
                if (radioLectura) radioLectura.option("value", 0);
                resetCargaCSV(true); // Silenciar el mensaje
                setGridData("#GridVistaPreviaPlano", []);
            } catch (_) { }

            // Limpiar campos de Documento
            try {
                var transaccion = $("#ImpresionEtiquetasController #TxtTransaccion_Documentos_Etiq").dxLookup("instance");
                if (transaccion) transaccion.option("value", null);
                var documento = $("#ImpresionEtiquetasController #TxtDocumento_Documentos").dxNumberBox("instance");
                if (documento) documento.option("value", null);
                var formatoDoc = $("#ImpresionEtiquetasController #TxtFormatoEtiqueta_Documentos").dxLookup("instance");
                if (formatoDoc) formatoDoc.option("value", null);
                setGridData("#GridVistaPreviaDocumento", []);
            } catch (_) { }

            // Limpiar campos de Manual
            try {
                var lineaDD = $("#ImpresionEtiquetasController #TxtLinea_Manual").dxDropDownBox("instance");
                if (lineaDD) {
                    lineaDD.option("value", []);
                } else {
                    var linea = $("#ImpresionEtiquetasController #TxtLinea_Manual").dxLookup("instance");
                    if (linea) linea.option("value", null);
                }
                var grupoDD = $("#ImpresionEtiquetasController #TxtGrupo_Manual").dxDropDownBox("instance");
                if (grupoDD) {
                    grupoDD.option("value", []);
                } else {
                    var grupo = $("#ImpresionEtiquetasController #TxtGrupo_Manual").dxLookup("instance");
                    if (grupo) grupo.option("value", null);
                }
                var formatoManual = $("#ImpresionEtiquetasController #TxtFormatoEtiqueta_Manual").dxLookup("instance");
                if (formatoManual) formatoManual.option("value", null);
                var producto = $("#ImpresionEtiquetasController #TxtProducto_Manual").dxTextBox("instance");
                if (producto) producto.option("value", "");
                var productoLookup = $("#ImpresionEtiquetasController #TxtProductoLookup_Manual").dxDropDownBox("instance");
                if (productoLookup) productoLookup.option("value", []);
                var cantidad = $("#ImpresionEtiquetasController #TxtCantidad_Manual").dxNumberBox("instance");
                if (cantidad) cantidad.option("value", 1);
                setGridData("#GridVistaPreviaManual", []);
            } catch (_) { }

            // Limpiar nombre de archivo CSV
            try { setCsvFileName(""); } catch (_) { }

            // Deshabilitar botones de impresión
            try {
                var btnPlano = $("#ImpresionEtiquetasController #BtnImprimirPlano").dxButton("instance");
                if (btnPlano) btnPlano.option("disabled", true);
                var btnDoc = $("#ImpresionEtiquetasController #BtnImprimirDocumento_Etiq").dxButton("instance");
                if (btnDoc) btnDoc.option("disabled", true);
                var btnManual = $("#ImpresionEtiquetasController #BtnImprimirManual").dxButton("instance");
                if (btnManual) btnManual.option("disabled", true);
            } catch (_) { }
        } catch (ex) {
            console.error("Error al limpiar campos y grillas:", ex);
        }
    }

    // Reacciona al cambio de pestaña y dispara la inicialización específica
    $("#ImpresionEtiquetasController #TabPanelImpresionEtiquetas").dxTabPanel("instance").on("selectionChanged", function (e) {
        clearAllFieldsAndGrids();
        initTabByIndex(e.component.option("selectedIndex"));
        // Set focus on transaccion field when Documento tab is selected
        if (e.component.option("selectedIndex") === 1) {
            setTimeout(function() {
                var txtInst = $("#ImpresionEtiquetasController #TxtTransaccion_Documentos_Etiq").dxLookup("instance");
                if (txtInst) txtInst.focus();
            }, 100);
        }
        // Set focus on product field when Manual tab is selected
        if (e.component.option("selectedIndex") === 2) {
            setTimeout(function() {
                var txtInst = $("#ImpresionEtiquetasController #TxtProducto_Manual").dxTextBox("instance");
                if (txtInst) txtInst.focus();
            }, 100);
        }
    });

    // Inicializa la primera pestaña por defecto
    initTabByIndex(0);

    // Función para parsear CSV simple
    function parseCSV(content) {
        var text = String(content || '').replace(/^\uFEFF/, '');
        var delim = text.indexOf(';') > text.indexOf(',') ? ';' : ',';
        var lines = text.replace(/\r\n/g, '\n').replace(/\r/g, '\n').split('\n').filter(function (l) { return l.trim() !== ''; });
        var result = [];
        for (var i = 0; i < lines.length; i++) {
            var parts = lines[i].split(delim);
            if (parts.length !== 2) {
                throw new Error("Error en la línea " + (i + 1) + ": La fila debe tener exactamente 2 columnas. Tiene " + parts.length + ".");
            }
            result.push({ Codigo: String(parts[0] || '').trim(), Cantidad: String(parts[1] || '').trim() });
        }
        return result;
    }

    // 3) Pestaña Plano CSV (carga de archivo, validación, vista previa e impresión)
    // ------------------------------------------------------------------------
    function initGenerarTab() {
        // 3.1) Lookup: Formato de etiqueta
        CargarListaLookup("api/FormatosNet/ConsultarTipoNew?tipo=7", "TxtFormatoEtiqueta_Plano", "", "IntIdFormato", "StrNombre", 10532171);
        $("#ImpresionEtiquetasController #TxtFormatoEtiqueta_Plano").dxLookup({
            label: "Formato de etiqueta",
            placeholder: "Seleccione...",
            tabIndex: 10532171,
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true
            },
            searchEnabled: true,
            onValueChanged: function (e) {
                Global_formato_impresion = e.value;
            }
        });

        // 3.2) Radio Group: Tipo de búsqueda (Código vs EAN)
        $("#ImpresionEtiquetasController #TipoBusquedaRadio").dxRadioGroup({
            items: [
                { text: "Código Producto", value: 0 },
                { text: "EAN", value: 1 }
            ],
            valueExpr: "value",
            value: Plano_TipoBusquedaSeleccionada,
            layout: "horizontal",
            onValueChanged: function (e) {
                Plano_TipoBusquedaSeleccionada = e.value;
                try {
                    $scope.$applyAsync(function () {
                        $scope.TipoBusquedaSeleccionada = e.value;
                    });
                } catch (_) { }
                console.log(Plano_TipoBusquedaSeleccionada);
            }
        });

        // 3.3) Uploader CSV: configuración + manejo de selección y drag&drop
        var fuInstance = $('#BtnRuta2').dxFileUploader({
            multiple: false,
            allowedFileExtensions: [".csv"],
            uploadMode: "form",
            readyToUploadMessage: "Listo para subir",
            selectButtonText: "Elija archivo CSV",
            uploadAbortedMessage: "Carga cancelada",
            uploadButtonText: "Subir",
            uploadedMessage: "Subido",
            uploadFailedMessage: "Subida fallida",
            labelText: "",
            invalidFileExtensionMessage: "El tipo de archivo no es permitido",
            onValueChanged: function (e) {
                var files = e.value || [];
                if (files.length > 0) {
                    var reader = new FileReader();
                    // Mostrar el nombre del archivo
                    try { setCsvFileName(files[0] && files[0].name); } catch (_) { }
                    reader.onloadend = function () {
                        Plano_ArchivoCSVContenido = reader.result;
                        try { updatePlanoButtonsState(); } catch (__) { }
                    };
                    try { reader.readAsText(files[0], 'utf-8'); } catch (ex) { DevExpress.ui.notify("No fue posible leer el archivo CSV.", 'error', 4000); }
                } else {
                    Plano_ArchivoCSVContenido = null;
                    Plano_ListaCSV = [];
                    try { updatePlanoButtonsState(); } catch (__) { }
                }
            }
        }).dxFileUploader('instance');

        // Ajustes de inputs aceptados y drag&drop
        try {
            // Forzar tipos permitidos en los inputs
            $('#BtnRuta2').find('input[type=file]').attr('accept', '.csv,text/csv,application/vnd.ms-excel');
            $('#InputImportarRuta').attr('accept', '.csv,text/csv,application/vnd.ms-excel');

            // Desactivar click únicamente dentro del dropzone de esta vista; el archivo se elige con botón
            $('#ImpresionEtiquetasController .ie-dropzone')
                .off('click.ieDrop')
                .on('click.ieDrop', function (ev) { ev.preventDefault(); return false; });
 
            // Manejar selección desde input nativo oculto
            $('#InputImportarRuta').off('change.ie').on('change.ie', function () {
                var f = (this.files && this.files[0]) || null;
                if (!f) return;
                if (!/\.csv$/i.test(f.name)) {
                    try { DevExpress.ui.notify('Seleccione un archivo .csv', 'warning', 2500); } catch (__) { }
                    return;
                }
                try { setCsvFileName(f.name); } catch (__) { }
                try {
                    var reader = new FileReader();
                    reader.onloadend = function () { Plano_ArchivoCSVContenido = reader.result; try { updatePlanoButtonsState(); } catch (__) { } };
                    reader.readAsText(f, 'utf-8');
                } catch (ex) {
                    try { DevExpress.ui.notify('No fue posible leer el archivo CSV.', 'error', 3500); } catch (__) { }
                }
                // limpiar para permitir volver a seleccionar el mismo archivo si hace falta
                try { this.value = ''; } catch (__) { }
            });


            // Estados visuales del dropzone y manejo de "drop" solo en esta vista
            var $dz = $('#ImpresionEtiquetasController .ie-dropzone');
            $dz.off('.ieDnd');
            $dz.on('dragenter.ieDnd dragover.ieDnd', function (e) {
                e.preventDefault();
                e.originalEvent && (e.originalEvent.dataTransfer.dropEffect = 'copy');
                $(this).addClass('drag-over');
            });
            $dz.on('dragleave.ieDnd dragend.ieDnd', function (e) {
                e.preventDefault();
                $(this).removeClass('drag-over');
            });
            $dz.on('drop.ieDnd', function (e) {
                e.preventDefault();
                $(this).removeClass('drag-over');
                var files = (e.originalEvent && e.originalEvent.dataTransfer && e.originalEvent.dataTransfer.files) || [];
                if (!files.length) return;
                var f = files[0];
                if (!/\.csv$/i.test(f.name)) {
                    try { DevExpress.ui.notify('Seleccione un archivo .csv', 'warning', 2500); } catch (__) { }
                    return;
                }
                try { setCsvFileName(f.name); } catch (__) { }
                try {
                    var reader = new FileReader();
                    reader.onloadend = function () { Plano_ArchivoCSVContenido = reader.result; try { updatePlanoButtonsState(); } catch (__) { } };
                    reader.readAsText(f, 'utf-8');
                } catch (ex) {
                    try { DevExpress.ui.notify('No fue posible leer el archivo CSV.', 'error', 3500); } catch (__) { }
                }
            });
        } catch (_) { }

        // Deshabilitar clicks en overlay del uploader, mostrar botón dedicado
        try {
            // Evitar que el overlay capture clics (se usa un botón visible aparte)
            $('#BtnRuta2').css('pointer-events', 'none');

            // Actualizar texto de ayuda solo en el contenedor de esta vista
            $('#ImpresionEtiquetasController .ie-dropzone-sub').text('o usa el botón para seleccionarlo (.csv)');

            // Si no existe el contenedor del botón, crearlo
            if ($('#BtnElegirCsvPlano').length === 0) {
                var $dropCol = $('.ie-dropzone').closest('.col-md-12');
                var $btnCol = $('<div class="col-md-12 d-flex align-items-center" style="margin-top: 8px;"><div id="BtnElegirCsvPlano"></div></div>');
                if ($dropCol.length) {
                    $btnCol.insertAfter($dropCol);
                } else {
                    $('.ie-dropzone').parent().append($btnCol);
                }
            }

            // Crear input oculto persistente y configurar el botón visible
            try {
                if ($('#HiddenFileInputPlano').length === 0) {
                    var $hidden = $('<input id="HiddenFileInputPlano" type="file" accept=".csv,text/csv,application/vnd.ms-excel" style="position:absolute;left:-10000px;opacity:0;width:1px;height:1px;" />');
                    $hidden.appendTo($('#ImpresionEtiquetasController'));
                    $hidden.on('change.ieHidden', function () {
                        var f = (this.files && this.files[0]) || null;
                        if (!f) return;
                        if (!/\.csv$/i.test(f.name)) {
                            try { DevExpress.ui.notify('Seleccione un archivo .csv', 'warning', 2500); } catch (__) { }
                            try { this.value = ''; } catch (__) { }
                            return;
                        }
                        try { setCsvFileName(f.name); } catch (__) { }
                        try {
                            var reader = new FileReader();
                            reader.onloadend = function () { Plano_ArchivoCSVContenido = reader.result; try { updatePlanoButtonsState(); } catch (__) { } };
                            reader.readAsText(f, 'utf-8');
                        } catch (ex) {
                            try { DevExpress.ui.notify('No fue posible leer el archivo CSV.', 'error', 3500); } catch (__) { }
                        }
                        try { this.value = ''; } catch (__) { }
                    });
                }

                $('#BtnElegirCsvPlano').dxButton({
                    text: 'Seleccionar archivo CSV',
                    icon: 'folder',
                    type: 'default',
                    stylingMode: 'contained',
                    hint: 'Seleccionar archivo CSV',
                    onClick: function () {
                        try {
                            var h = document.getElementById('HiddenFileInputPlano');
                            if (h) {
                                h.click();
                            } else {
                                var $input = $('#BtnRuta2').find('input[type=file]').first();
                                if ($input && $input.length && $input[0]) { $input[0].click(); }
                            }
                        } catch (_) { }
                    }
                });
            } catch (_) { }
        } catch (_) { }


        // 3.4) Botones de proceso (Plano CSV)
        $("#ImpresionEtiquetasController #BtnCancelar").dxButton({
            text: "Limpiar",
            icon: "revert",
            type: "normal",
            stylingMode: "outlined",
            hint: "Quitar archivo y limpiar vista previa",
            disabled: true,
            onClick: function () {
                resetCargaCSV(false);
                setGridData("#GridVistaPreviaPlano", []);
            }
        });

        $("#ImpresionEtiquetasController #BtnCargar").dxButton({
            text: "Cargar vista previa",
            type: "success",
            stylingMode: "contained",
            icon: "check",
            hint: "Procesar archivo y cargar vista previa",
            disabled: true,
            onClick: function () {
                if (!Plano_ArchivoCSVContenido) {
                    DevExpress.ui.notify("Seleccione un archivo CSV primero.", "warning", 3000);
                    return;
                }

                // Parseo y validación del CSV
                var parsed;
                try {
                    parsed = parseCSV(Plano_ArchivoCSVContenido);
                } catch (e) {
                    DevExpress.ui.notify(e.message, "error", 4000);
                    setGridData("#GridVistaPreviaPlano", []);
                    return;
                }
                if (!parsed.length) {
                    DevExpress.ui.notify("El archivo CSV no contiene registros de datos.", "warning", 3000);
                    setGridData("#GridVistaPreviaPlano", []);
                    return;
                }

                // Validación: cantidad > 0 en cada registro
                for (var i = 0; i < parsed.length; i++) {
                    var qty = Number(parsed[i].Cantidad);
                    if (isNaN(qty) || qty <= 0) {
                        DevExpress.ui.notify("Error en la línea " + (i + 1) + ": La cantidad debe ser un número mayor que 0. Valor encontrado: '" + parsed[i].Cantidad + "'.", "error", 4000);
                        setGridData("#GridVistaPreviaPlano", []);
                        return;
                    }
                }

                var payload = [];
                for (var i = 0; i < parsed.length; i++) {
                    var c = String(parsed[i].Codigo || "").trim();
                    if (!c) continue;
                    var q = Number(parsed[i].Cantidad) || 1;
                    payload.push({ CodigoProducto: c, Cantidad: q, TipoCodigo: Plano_TipoBusquedaSeleccionada });
                }
                if (!payload.length) {
                    DevExpress.ui.notify("No se detectaron códigos válidos.", "warning", 2500);
                    setGridData("#GridVistaPreviaPlano", []);
                    return;
                }

                var btnProc = $("#ImpresionEtiquetasController #BtnCargar").dxButton("instance");
                if (btnProc) btnProc.option("disabled", true);

                // Envío al servicio para consultar productos
                SrvImpresionEtiquetas.ConsultarxProducto(payload)
                    .then(function (resp) {
                        var rowsSrv = normalizarRespuesta(resp) || [];
                        // Por defecto, las filas cargadas desde el plano quedan seleccionadas para imprimir
                        rowsSrv = rowsSrv.map(function (r) { return $.extend({}, r, { Seleccion: true }); });
                        setGridData("#GridVistaPreviaPlano", rowsSrv);
                        Global_listaDatos = rowsSrv;
                    })
                    .catch(function (err) {
                        try { ErrorGeneral(err); } catch (_) { }
                        DevExpress.ui.notify("No fue posible procesar el archivo.", "error", 3000);
                        setGridData("#GridVistaPreviaPlano", []);
                    })
                    .finally(function () {
                        if (btnProc) btnProc.option("disabled", false);
                    });
            }
        });

        // Preseleccionar formato (si aplica)
        $("#ImpresionEtiquetasController #TxtFormatoEtiqueta_Plano").dxLookup("option", "value", Global_formato_impresion);

        // Inicializar únicamente la grilla de esta pestaña
        ensureGrid("#GridVistaPreviaPlano");

        // Acciones inferior derecha: Eliminar e Imprimir etiquetas (Plano CSV)
        $("#ImpresionEtiquetasController #BtnEliminarPlano").dxButton({
            text: "Eliminar seleccionados",
            icon: "trash",
            type: "danger",
            stylingMode: "outlined",
            hint: "Eliminar filas seleccionadas",
            disabled: true,
            onClick: function () {
                eliminarSeleccionadosDeGrid("#GridVistaPreviaPlano");
            }
        });

        $("#ImpresionEtiquetasController #BtnImprimirPlano").dxButton({
            text: "Imprimir etiquetas",
            type: "success",
            stylingMode: "contained",
            disabled: true,
            onClick: function () {
                // Validar formato de etiqueta
                if (!Global_formato_impresion) {
                    try { DevExpress.ui.notify("Seleccione un Formato de etiqueta.", "warning", 3000); } catch (_) { }
                    return;
                }

                var data = getCurrentData();
                if (!data || data.length === 0) {
                    try { DevExpress.ui.notify("No hay datos para imprimir.", "warning", 3000); } catch (_) { }
                    return;
                }

                var seleccionados = data.filter(function (x) { return x.Seleccion !== false; });
                var totalEtiquetas = 0;
                for (var i = 0; i < seleccionados.length; i++) {
                    var c = parseFloat(seleccionados[i].Cantidad);
                    if (isNaN(c) || c <= 0) c = 1;
                    totalEtiquetas += c;
                }
                var formatoNombre = getFormatoDisplayText();

                showConfirmImpresion(totalEtiquetas, seleccionados.length, formatoNombre, function () {
                    var listaRegistrosSeleccionados = seleccionados.map(function (item) {
                        // Buscar en Global_listaDatos el elemento correspondiente para obtener EAN y precios
                        var datosCompletos = Global_listaDatos.find(function (d) { return d.Codigo === item.Codigo; }) || {};
                        return {
                            CodigoProducto: item.Codigo,
                            ProductoDes: item.Nombre,
                            Cantidad: item.Cantidad,
                            Linea: item.Linea,
                            Grupo: item.Grupo,
                            EAN: datosCompletos.EAN || "",
                            Precio1: datosCompletos.Precio1 || 0,
                            Precio2: datosCompletos.Precio2 || 0,
                            Precio3: datosCompletos.Precio3 || 0,
                            Precio4: datosCompletos.Precio4 || 0,
                            Precio5: datosCompletos.Precio5 || 0,
                            Precio6: datosCompletos.Precio6 || 0,
                            Precio7: datosCompletos.Precio7 || 0,
                            Precio8: datosCompletos.Precio8 || 0
                        };
                    });
                    doReportPrint(listaRegistrosSeleccionados, Global_formato_impresion);
                });
            }
        });
    }

    // 5) Utilidades de la pestaña Plano CSV
    // ------------------------------------------------------------------------
    // Limpia selección de archivo y estado de botones; no toca la grilla
    function resetCargaCSV(silent) {
        try {
            var up = $('#BtnRuta2').dxFileUploader('instance');
            if (up) up.reset();
        } catch (_) {
            try { $('#BtnRuta2').dxFileUploader('option', 'value', []); } catch (__) { }
        }
        try { setCsvFileName(""); } catch (_) { }

        Plano_ArchivoCSVContenido = null;
        Plano_ListaCSV = [];
        try { updatePlanoButtonsState(); } catch (_) { }

        if (!silent) {
            DevExpress.ui.notify('Selección cancelada.', 'info', 2000);
        }
    }

    // Habilita/Deshabilita acciones del plano según si hay archivo seleccionado
    function updatePlanoButtonsState() {
        try {
            var has = !!Plano_ArchivoCSVContenido;
            var btnProc = $("#ImpresionEtiquetasController #BtnCargar").dxButton("instance");
            var btnCancel = $("#ImpresionEtiquetasController #BtnCancelar").dxButton("instance");
            if (btnProc) btnProc.option("disabled", !has);
            if (btnCancel) btnCancel.option("disabled", !has);
        } catch (_) { }
    }

    // 4) Pestaña Documento (consulta por transacción/documento y vista previa)
    // ------------------------------------------------------------------------
    function initVistaPreviaTab() {
        // Asegurar la grilla de esta pestaña
        ensureGrid("#GridVistaPreviaDocumento");

        // 4.1) Lookup Transacción
        CargarListaLookup("api/Transacciones/ObtenerLista?valida_permiso=false", "TxtTransaccion_Documentos_Etiq", "Transacción", "IntIdTransaccion", "StrDescripcion", 0);
        $("#ImpresionEtiquetasController #TxtTransaccion_Documentos_Etiq").dxLookup({
            label: "Transacción",
            placeholder: "Seleccione...",
            tabIndex: 10532171,
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true
            },
            searchEnabled: true,
            onValueChanged: function (e) {
                Documento_txt_transaccion = e.value;
            }
        });

        // 4.2) Lookup Formato de etiqueta
        CargarListaLookup("api/FormatosNet/ConsultarTipoNew?tipo=7", "TxtFormatoEtiqueta_Documentos", "", "IntIdFormato", "StrNombre", 10532171);
        $("#ImpresionEtiquetasController #TxtFormatoEtiqueta_Documentos").dxLookup({
            label: "Formato de etiqueta",
            placeholder: "Seleccione...",
            tabIndex: 10532171,
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true
            },
            searchEnabled: true,
            onValueChanged: function (e) {
                Global_formato_impresion = e.value;
            }
        });

        // 4.3) Input Número de Documento
        $("#ImpresionEtiquetasController #TxtDocumento_Documentos").dxNumberBox({
            label: "Documento",
            placeholder: "Número de documento",
            showSpinButtons: true,
            min: 0,
            format: "#",
            value: null,
            onValueChanged: function (e) {
                Documento_txt_documento = e.value;
                try {
                    $scope.$applyAsync(function () {
                        $scope.txt_documento = e.value;
                    });
                } catch (_) { }
            }
        });

        // 4.4) Acción: Cargar detalle desde el servicio
        $("#ImpresionEtiquetasController #BtnConsultarDocumento").dxButton({
            text: "Consultar",
            type: "success",
            icon: "search",
            stylingMode: "contained",
            onClick: function () {
                // Validación: transacción seleccionada y documento ingresado
                var transInst = null, docInst = null;
                var transVal = null, docVal = null;
                try {
                    transInst = $("#ImpresionEtiquetasController #TxtTransaccion_Documentos_Etiq").dxLookup("instance");
                    docInst = $("#ImpresionEtiquetasController #TxtDocumento_Documentos").dxNumberBox("instance");
    
                    transVal = (Documento_txt_transaccion != null && Documento_txt_transaccion !== "")
                        ? Documento_txt_transaccion
                        : (transInst ? transInst.option("value") : null);
    
                    docVal = (Documento_txt_documento != null && Documento_txt_documento !== "")
                        ? Documento_txt_documento
                        : (docInst ? docInst.option("value") : null);
                } catch (_) { }
    
                if (transVal == null || transVal === "" || transVal === 0) {
                    DevExpress.ui.notify("Seleccione una transacción.", "warning", 3000);
                    try { if (transInst && transInst.focus) transInst.focus(); } catch (_) { }
                    return;
                }
                if (docVal == null || Number(docVal) <= 0) {
                    DevExpress.ui.notify("Ingrese un número de documento válido.", "warning", 3000);
                    try { if (docInst && docInst.focus) docInst.focus(); } catch (_) { }
                    return;
                }
    
                var btn = $("#ImpresionEtiquetasController #BtnConsultarDocumento").dxButton("instance");
                if (btn) btn.option("disabled", true);
                // Limpiar la grilla antes de cargar nuevos datos
                setGridData("#GridVistaPreviaDocumento", []);
    
                SrvImpresionEtiquetas.ObtenerDatosDetalle(transVal, docVal)
                    .then(function (resp) {
                        var rows = normalizarRespuesta(resp);

                        if (!rows.length) {
                            DevExpress.ui.notify("No se encontraron registros para el documento.", "warning", 3000);
                            setGridData("#GridVistaPreviaDocumento", []);
                            return;
                        }
                        Documento_listaProducto = rows.slice();
                        setGridData("#GridVistaPreviaDocumento", rows);
                        Global_listaDatos = rows;
                        DevExpress.ui.notify("Datos cargados (" + rows.length + " ítems).", "success", 2000);
                    })
                    .catch(function (err) {
                        try { ErrorGeneral(err); } catch (_) { }
                        DevExpress.ui.notify("No fue posible consultar el detalle.", "error", 3500);
                    })
                    .finally(function () {
                        if (btn) btn.option("disabled", false);
                    });
                console.log(Global_listaDatos);
            }
        });

        // 4.5) Acciones: Eliminar e Imprimir etiquetas (habilitadas solo si hay selección)
        $("#ImpresionEtiquetasController #BtnEliminarDocumento").dxButton({
            text: "Eliminar seleccionados",
            icon: "trash",
            type: "danger",
            stylingMode: "outlined",
            disabled: true,
            hint: "Eliminar filas seleccionadas",
            onClick: function () {
                eliminarSeleccionadosDeGrid("#GridVistaPreviaDocumento");
            }
        });

        $("#ImpresionEtiquetasController #BtnImprimirDocumento_Etiq").dxButton({
            text: "Imprimir etiquetas",
            type: "success",
            stylingMode: "contained",
            disabled: true,
            onClick: function () {
                // Validar formato de etiqueta
                if (!Global_formato_impresion) {
                    try { DevExpress.ui.notify("Seleccione un Formato de etiqueta.", "warning", 3000); } catch (_) { }
                    return;
                }

                var data = getCurrentData();
                if (!data || data.length === 0) {
                    try { DevExpress.ui.notify("No hay datos para imprimir.", "warning", 3000); } catch (_) { }
                    return;
                }

                var seleccionados = data.filter(function (x) { return x.Seleccion !== false; });
                if (!seleccionados.length) {
                    try { DevExpress.ui.notify("Seleccione al menos un registro de la grilla.", "warning", 3000); } catch (_) { }
                    return;
                }

                var totalEtiquetas = 0;
                for (var i = 0; i < seleccionados.length; i++) {
                    var c = parseFloat(seleccionados[i].Cantidad);
                    if (isNaN(c) || c <= 0) c = 1;
                    totalEtiquetas += c;
                }
                var formatoNombre = getFormatoDisplayText();

                showConfirmImpresion(totalEtiquetas, seleccionados.length, formatoNombre, function () {
                    var listaRegistrosSeleccionados = seleccionados.map(function (item) {
                        // Buscar en Global_listaDatos el elemento correspondiente para obtener EAN y precios
                        var datosCompletos = Global_listaDatos.find(function (d) { return d.Codigo === item.Codigo; }) || {};
                        return {
                            CodigoProducto: item.Codigo,
                            ProductoDes: item.Nombre,
                            Cantidad: item.Cantidad,
                            Linea: item.Linea,
                            Grupo: item.Grupo,
                            EAN: datosCompletos.EAN || "",
                            Precio1: datosCompletos.Precio1 || 0,
                            Precio2: datosCompletos.Precio2 || 0,
                            Precio3: datosCompletos.Precio3 || 0,
                            Precio4: datosCompletos.Precio4 || 0,
                            Precio5: datosCompletos.Precio5 || 0,
                            Precio6: datosCompletos.Precio6 || 0,
                            Precio7: datosCompletos.Precio7 || 0,
                            Precio8: datosCompletos.Precio8 || 0
                        };
                    });
                    doReportPrint(listaRegistrosSeleccionados, Global_formato_impresion);
                });
            }
        });
    }



    // 6) Configuración de columnas para todas las grillas
    // ------------------------------------------------------------------------
    // Devuelve la definición base de columnas; cada pestaña puede ocultar/mostrar
    // o ajustar visibilidad según corresponda.
    function buildColumns() {
        return [
            // 6.1) Columna de selección (checkbox editable en celda)
            {
                dataField: "Seleccion",
                caption: "Selección",
                dataType: "boolean",
                width: 110,
                alignment: "center",
                allowEditing: true,
                showEditorAlways: true,
                allowSorting: false,
                allowFiltering: true,
                allowHeaderFiltering: true,
                allowSearch: false,
                headerCellTemplate: function (container, options) {
                    // Checkbox de "Seleccionar todos" en encabezado (sin activar sort)
                    var grid = options.component;
                    try {
                        $(container).on('mousedown.selectStop click.selectStop touchstart.selectStop', function (ev) {
                            ev.stopPropagation();
                        });
                    } catch (_) { }

                    var $wrap = $('<div>').css({ display: 'flex', alignItems: 'center', justifyContent: 'center', width: '100%' });

                    // Valor inicial del master checkbox
                    var initial = false;
                    try {
                        var items = (grid.getDataSource() && grid.getDataSource().items()) || [];
                        if (items.length > 0) {
                            initial = items.every(function (i) { return i.Seleccion !== false; });
                        }
                    } catch (_) { initial = false; }

                    // Checkbox header
                    var $cbDiv = $('<div>').appendTo($wrap);
                    var cbInstance = $cbDiv.dxCheckBox({
                        value: initial,
                        hint: 'Seleccionar todos',
                        onValueChanged: function (e) {
                            try {
                                var ds = grid.getDataSource();
                                var store = ds && ds.store && ds.store();
                                if (!store) return;

                                var items = (ds.items && ds.items()) || [];
                                var keyExpr = store.key && store.key();
                                var updates = [];

                                for (var i = 0; i < items.length; i++) {
                                    var it = items[i];
                                    var key = (typeof keyExpr === 'string') ? it[keyExpr] : (store.keyOf ? store.keyOf(it) : it.Id);
                                    if (key == null) continue;
                                    if (it.Seleccion === e.value) continue;
                                    updates.push(store.update(key, $.extend({}, it, { Seleccion: !!e.value })));
                                }

                                if (updates.length) {
                                    $.when.apply($, updates).always(function () {
                                        grid.refresh();
                                    });
                                } else {
                                    grid.refresh();
                                }
                            } catch (__) { }
                        }
                    }).dxCheckBox('instance');

                    // Etiqueta "Sel" o "Seleccionar" conmutando el checkbox
                    (function () {
                        var raw = (window.ImpresionEtiquetas && window.ImpresionEtiquetas.SelTitulo) || localStorage.getItem('IE_SelTitulo') || 'Sel';
                        var norm = String(raw).toLowerCase().trim();
                        var labelTxt = (norm === 'seleccionar') ? 'Seleccionar' : 'Sel';

                        $('<span>')
                            .text(labelTxt)
                            .css({ marginLeft: '6px', fontWeight: 600, cursor: 'pointer', userSelect: 'none' })
                            .attr('title', 'Seleccionar todos')
                            .appendTo($wrap)
                            .on('click', function () {
                                try { cbInstance.option('value', !cbInstance.option('value')); } catch (__) { }
                            });
                    })();

                    $wrap.appendTo(container);
                }
            },

            // 6.2) Columnas estandarizadas
            { dataField: "Documento", caption: "Documento", width: 200, allowEditing: false, visible: false, cellTemplate: function (container, options) { $('<div>').text(options.value || '').appendTo(container); } },
            { dataField: "Codigo", caption: "Código", width: 160, allowEditing: false },
            { dataField: "Nombre", caption: "Nombre", minWidth: 320, alignment: "left", allowEditing: false, cellTemplate: function (container, options) { $('<div>').text(options.value || '').attr('title', options.value || '').css('white-space', 'normal').appendTo(container); } },
            { dataField: "Linea", caption: "Línea", width: 160, allowEditing: false, visible: true },
            { dataField: "Grupo", caption: "Grupo", width: 160, allowEditing: false, visible: true },

            // 6.3) Cantidad: editable
            { dataField: "Cantidad", caption: "Cantidad", dataType: "number", width: 120, alignment: "right", format: "#,##0", allowFiltering: true, allowHeaderFiltering: true, allowSearch: false, filterOperations: ["=", "<>", ">", ">=", "<", "<="], allowEditing: true, editorOptions: { min: 1, showSpinButtons: true, format: "#,##0" } }
        ];
    }

    // 7) Creación de una grilla por pestaña si no existe
    // ------------------------------------------------------------------------
    function ensureGrid(id) {
        if (!Global_gridInstances[id]) {
            var $el = $(id);
            if ($el.length) {
                // Base de columnas
                var columns = buildColumns();

                // Ajustes visuales por pestaña
                if (id === "#GridVistaPreviaPlano") {
                    // En Plano no se requiere mostrar "Documento" de entrada
                    columns = columns.map(function (c) {
                        if (c.dataField === "Documento") c.visible = false;
                        return c;
                    });
                } else if (id === "#GridVistaPreviaManual") {
                    // En Manual se manejan columnas estándar; visibilidad se ajusta según datos
                    columns = columns.map(function (c) {
                        if (c.dataField === "Documento") c.visible = false;
                        return c;
                    });
                } else {
                    // En Documento ocultar Documento por defecto (se habilita si vienen datos)
                    columns = columns.map(function (c) {
                        if (c.dataField === "Documento") c.visible = false;
                        return c;
                    });
                }

                Global_gridInstances[id] = $el.dxDataGrid({
                    dataSource: new DevExpress.data.DataSource({
                        store: new DevExpress.data.ArrayStore({ key: "Id", data: [] }),
                        paginate: true,
                        pageSize: 50
                    }),
                    rowAlternationEnabled: true,
                    showRowLines: true,
                    showColumnLines: true,
                    showBorders: true,
                    allowColumnResizing: true,
                    columnAutoWidth: true,
                    paging: { pageSize: 50 },
                    filterRow: { visible: true, applyFilter: "auto" },
                    headerFilter: { visible: true },
                    searchPanel: { visible: false },
                    editing: {
                        mode: "cell",
                        allowUpdating: true,
                        allowAdding: false,
                        allowDeleting: false,
                        selectTextOnEditStart: true,
                        startEditAction: "click"
                    },
                    columns: columns,

                    // Habilitar botón "Imprimir" según la selección en la grilla
                    onCellValueChanged: function (e) {
                        try {
                            var isSeleccionField = (e.dataField === "Seleccion" || (e.column && e.column.dataField === "Seleccion"));
                            if (!isSeleccionField) return;

                            var g = e.component;
                            var ds = g.getDataSource && g.getDataSource();
                            var store = ds && ds.store && ds.store();
                            var items = [];
                            if (store && store._array) {
                                items = store._array;
                            } else if (ds && ds.items) {
                                items = ds.items();
                            }
                            var selectedCount = 0;
                            for (var i = 0; i < items.length; i++) {
                                var it = items[i];
                                if (it && it.Seleccion !== false) selectedCount++;
                            }

                            if (id === "#GridVistaPreviaDocumento") {
                                var btnDoc = $("#ImpresionEtiquetasController #BtnImprimirDocumento_Etiq").dxButton("instance");
                                if (btnDoc) btnDoc.option("disabled", !(selectedCount > 0 && tienePermisoImprimir()));
                                var btnDelDoc = $("#ImpresionEtiquetasController #BtnEliminarDocumento").dxButton("instance");
                                if (btnDelDoc) btnDelDoc.option("disabled", !(selectedCount > 0));

                                // Llamar a ConsultarxProducto con los productos seleccionados
                                if (selectedCount > 0) {
                                    clearTimeout(Documento_selectionTimeout);
                                    Documento_selectionTimeout = setTimeout(function () {
                                        var payload = items.filter(function (it) { return it && it.Seleccion !== false; }).map(function (item) {
                                            return {
                                                CodigoProducto: item.Codigo,
                                                Cantidad: item.Cantidad,
                                                TipoCodigo: 0
                                            };
                                        });
                                        SrvImpresionEtiquetas.ConsultarxProducto(payload)
                                            .then(function (resp) {
                                                var rows = normalizarRespuesta(resp);
                                                setGridData("#GridVistaPreviaDocumento", rows);
                                                Global_listaDatos = rows;
                                            })
                                            .catch(function (err) {
                                                try { ErrorGeneral(err); } catch (_) { }
                                            });
                                    }, 500);
                                }
                            } else if (id === "#GridVistaPreviaManual") {
                                var btnMan = $("#ImpresionEtiquetasController #BtnImprimirManual").dxButton("instance");
                                if (btnMan) btnMan.option("disabled", !(selectedCount > 0 && tienePermisoImprimir()));
                                var btnDelMan = $("#ImpresionEtiquetasController #BtnEliminarManual").dxButton("instance");
                                if (btnDelMan) btnDelMan.option("disabled", !(selectedCount > 0));
                            } else if (id === "#GridVistaPreviaPlano") {
                                var btnDelPl = $("#ImpresionEtiquetasController #BtnEliminarPlano").dxButton("instance");
                                if (btnDelPl) btnDelPl.option("disabled", !(selectedCount > 0));
                            }
                        } catch (_) { }
                    },

                    // Al finalizar el pintado, sincronizar habilitación del botón de impresión
                    onContentReady: function (e) {
                        try {
                            var g = e.component;
                            var ds = g.getDataSource && g.getDataSource();
                            var store = ds && ds.store && ds.store();
                            var items = [];
                            if (store && store._array) {
                                items = store._array;
                            } else if (ds && ds.items) {
                                items = ds.items();
                            }
                            var selectedCount = 0;
                            for (var i = 0; i < items.length; i++) {
                                var it = items[i];
                                if (it && it.Seleccion !== false) selectedCount++;
                            }

                            if (id === "#GridVistaPreviaDocumento") {
                                var btnDoc = $("#ImpresionEtiquetasController #BtnImprimirDocumento_Etiq").dxButton("instance");
                                if (btnDoc) btnDoc.option("disabled", !(selectedCount > 0 && tienePermisoImprimir()));
                                var btnDelDoc = $("#ImpresionEtiquetasController #BtnEliminarDocumento").dxButton("instance");
                                if (btnDelDoc) btnDelDoc.option("disabled", !(selectedCount > 0));
                            } else if (id === "#GridVistaPreviaManual") {
                                var btnMan = $("#ImpresionEtiquetasController #BtnImprimirManual").dxButton("instance");
                                if (btnMan) btnMan.option("disabled", !(selectedCount > 0 && tienePermisoImprimir()));
                                var btnDelMan = $("#ImpresionEtiquetasController #BtnEliminarManual").dxButton("instance");
                                if (btnDelMan) btnDelMan.option("disabled", !(selectedCount > 0));
                            } else if (id === "#GridVistaPreviaPlano") {
                                var btnDelPl = $("#ImpresionEtiquetasController #BtnEliminarPlano").dxButton("instance");
                                if (btnDelPl) btnDelPl.option("disabled", !(selectedCount > 0));
                            }
                        } catch (_) { }
                    }
                }).dxDataGrid("instance");
            }
        }
    }

    // 8) Actualiza data en una grilla específica y ajusta estados relacionados
    // ------------------------------------------------------------------------
    function setGridData(id, rows) {
        ensureGrid(id);
        var g = Global_gridInstances[id];
        if (!g) return;

        var data = rows || [];

        g.beginUpdate();
        g.option("dataSource", new DevExpress.data.DataSource({
            store: new DevExpress.data.ArrayStore({ key: "Id", data: data }),
            paginate: true,
            pageSize: 50
        }));
        g.endUpdate();

        // Ajustar visibilidad de columnas según contenido
        try {
            var hasDoc = data.some(function (x) { return x && String(x.Documento || '').trim() !== ''; });
            var hasLinea = data.some(function (x) { return x && String(x.Linea || '').trim() !== ''; });
            var hasGrupo = data.some(function (x) { return x && String(x.Grupo || '').trim() !== ''; });

            g.columnOption("Documento", "visible", !!hasDoc);
            g.columnOption("Linea", "visible", !!hasLinea);
            g.columnOption("Grupo", "visible", !!hasGrupo);
        } catch (__) { }

        // Habilitar/deshabilitar botones de impresión por pestaña
        try {
            var selectedCountAll = (data || []).filter(function (x) { return x && x.Seleccion !== false; }).length;

            if (id === "#GridVistaPreviaPlano") {
                var btnImp = $("#ImpresionEtiquetasController #BtnImprimirPlano").dxButton("instance");
                if (btnImp) btnImp.option("disabled", !(data && data.length > 0 && tienePermisoImprimir()));
                var btnDelPlano = $("#ImpresionEtiquetasController #BtnEliminarPlano").dxButton("instance");
                if (btnDelPlano) btnDelPlano.option("disabled", !(selectedCountAll > 0));
            } else if (id === "#GridVistaPreviaDocumento") {
                var btnImpDoc = $("#ImpresionEtiquetasController #BtnImprimirDocumento_Etiq").dxButton("instance");
                if (btnImpDoc) btnImpDoc.option("disabled", !(selectedCountAll > 0 && tienePermisoImprimir()));
                var btnDelDoc = $("#ImpresionEtiquetasController #BtnEliminarDocumento").dxButton("instance");
                if (btnDelDoc) btnDelDoc.option("disabled", !(selectedCountAll > 0));
            } else if (id === "#GridVistaPreviaManual") {
                var btnImpMan = $("#ImpresionEtiquetasController #BtnImprimirManual").dxButton("instance");
                if (btnImpMan) btnImpMan.option("disabled", !(selectedCountAll > 0 && tienePermisoImprimir()));
                var btnDelMan = $("#ImpresionEtiquetasController #BtnEliminarManual").dxButton("instance");
                if (btnDelMan) btnDelMan.option("disabled", !(selectedCountAll > 0));
            }
        } catch (__) { }

        g.refresh();
    }

    // 9) Pestaña Manual: agregar filas rápidamente (producto/cantidad)
    // ------------------------------------------------------------------------
    function addRowManual(codigo, nombre, cantidad) {
        try {
            ensureGrid("#GridVistaPreviaManual");
            var g = Global_gridInstances["#GridVistaPreviaManual"];
            if (!g) return;

            var ds = g.getDataSource && g.getDataSource();
            var items = (ds && ds.items && ds.items()) ? ds.items() : [];

            var row = {
                Id: "manual_" + Date.now() + "_" + (items.length + 1),
                Seleccion: true,
                Documento: "",
                Codigo: codigo || "",
                Nombre: nombre || "",
                Linea: "",
                Grupo: "",
                Cantidad: (Number(cantidad) > 0 ? Number(cantidad) : 1)
            };

            var newItems = items.slice();
            newItems.push(row);
            setGridData("#GridVistaPreviaManual", newItems);
        } catch (_) { }
    }

    // 10) CSV: helpers de parseo/lectura
    // ------------------------------------------------------------------------


    // 11) Normalización de datos del servicio a las columnas de la grilla
    function normalizarRespuesta(resp) {
        // La API suele venir como { Permisos: {...}, Datos: [...] } o directamente un arreglo
        var lista = Array.isArray(resp) ? resp : (resp && resp.Datos) || [];
        if (resp && resp.Permisos) {
            Global_Permisos_ImpresionEtiquetas = resp.Permisos;
        }
        var rows = [];
        for (var i = 0; i < lista.length; i++) {
            var p = lista[i] || {};
            rows.push({
                Id: (p.Id != null ? p.Id : (p.Codigo || p.CodigoProducto || p.StrProducto || ("row_" + i))),
                Seleccion: (p.Seleccion !== false),
                Documento: p.Documento || p.StrDocumento || "",
                Codigo: p.Codigo || p.CodigoProducto || p.StrProducto || "",
                Nombre: p.Nombre || p.StrDescripcion || "",
                Linea: p.Linea || p.StrLinea || "",
                Grupo: p.Grupo || p.StrGrupo || "",
                EAN: p.EAN || p.Strauxiliar || "",
                Precio1: Number(p.Precio1) || 0,
                Precio2: Number(p.Precio2) || 0,
                Precio3: Number(p.Precio3) || 0,
                Precio4: Number(p.Precio4) || 0,
                Precio5: Number(p.Precio5) || 0,
                Precio6: Number(p.Precio6) || 0,
                Precio7: Number(p.Precio7) || 0,
                Precio8: Number(p.Precio8) || 0,
                Cantidad: Number(p.Cantidad) > 0 ? Number(p.Cantidad) : 1
            });
        }
        return rows;
    }

    // Función para verificar permiso de impresión
    function tienePermisoImprimir() {
        return !Global_Permisos_ImpresionEtiquetas || Global_Permisos_ImpresionEtiquetas.Ingresar === true;
    }

    // 12) Cargar filas en grilla de la pestaña activa
    function cargarEnGrids(rows) {
        try {
            var activeIndex = tabPanelInstance.option("selectedIndex") || 0;
            var items = tabPanelInstance.option("items") || [];
            var item = items[activeIndex] || {};
            var id = (item.key === "plano") ? "#GridVistaPreviaPlano"
                    : (item.key === "documento") ? "#GridVistaPreviaDocumento"
                    : "#GridVistaPreviaManual";
            setGridData(id, rows || []);
        } catch (_) {
            // Evitar que un error menor rompa la UI
        }
    }

    // 13) Obtener la data actual de la grilla de la pestaña activa
    function getCurrentData() {
        try {
            var activeIndex = tabPanelInstance.option("selectedIndex") || 0;
            var items = tabPanelInstance.option("items") || [];
            var item = items[activeIndex] || {};
            var id = (item.key === "plano") ? "#GridVistaPreviaPlano"
                    : (item.key === "documento") ? "#GridVistaPreviaDocumento"
                    : "#GridVistaPreviaManual";
            ensureGrid(id);
            var grid = Global_gridInstances[id];
            if (!grid) return [];
            var ds = grid.getDataSource && grid.getDataSource();
            if (ds && ds.items) {
                var itemsArr = ds.items();
                if (Array.isArray(itemsArr)) return itemsArr;
            }
            // Fallback: si se configuró como arreglo simple
            var cfgDs = grid.option("dataSource");
            if (Array.isArray(cfgDs)) return cfgDs;
        } catch (_) { }
        return [];
    }

    // 13.1) Eliminar filas seleccionadas de una grilla específica
    function eliminarSeleccionadosDeGrid(id) {
        try {
            ensureGrid(id);
            var g = Global_gridInstances[id];
            if (!g) return;

            var ds = g.getDataSource && g.getDataSource();
            var store = ds && ds.store && ds.store();

            var items = [];
            if (store && store._array) {
                items = store._array.slice();
            } else if (ds && ds.items) {
                items = ds.items().slice();
            }

            if (!items || items.length === 0) {
                try { DevExpress.ui.notify("No hay filas para eliminar.", "info", 2000); } catch (_) { }
                return;
            }

            var restantes = items.filter(function (it) { return it && it.Seleccion === false; });
            var eliminados = items.length - restantes.length;

            if (eliminados <= 0) {
                try { DevExpress.ui.notify("No hay registros seleccionados.", "warning", 2000); } catch (_) { }
                return;
            }

            var confirmarYEliminar = function () {
                setGridData(id, restantes);
                try { DevExpress.ui.notify("Eliminados " + eliminados + " registro(s).", "success", 2000); } catch (_) { }
            };

            try {
                if (DevExpress && DevExpress.ui && DevExpress.ui.dialog && DevExpress.ui.dialog.confirm) {
                    DevExpress.ui.dialog.confirm("Se eliminarán " + eliminados + " registro(s) seleccionados. ¿Desea continuar?", "Confirmar eliminación")
                        .done(function (res) { if (res) confirmarYEliminar(); });
                    return;
                }
            } catch (_) { }

            if (window.confirm("Se eliminarán " + eliminados + " registro(s) seleccionados. ¿Desea continuar?")) {
                confirmarYEliminar();
            }
        } catch (ex) {
            console.error("Error al eliminar filas:", ex);
            try { DevExpress.ui.notify("No fue posible eliminar los registros.", "error", 3000); } catch (_) { }
        }
    }

    // 14) Actualiza la UI con el nombre del archivo seleccionado en el recuadro CSV
    function setCsvFileName(name) {
        try {
            var has = !!(name && String(name).trim() !== "");
            $("#ImpresionEtiquetasController #CsvFileName").text(has ? name : "");
            $("#ImpresionEtiquetasController #CsvFileNameCenter").text(has ? name : "");
            var $dz = $(".ie-dropzone");
            if (has) {
                $dz.addClass("loaded");
                $dz.find(".ie-dropzone-sub").hide();
                $dz.find(".ie-dropzone-text").css("color", "transparent");
                $("#ImpresionEtiquetasController #CsvFileNameCenter").show();
            } else {
                $dz.removeClass("loaded");
                $dz.find(".ie-dropzone-sub").show();
                $dz.find(".ie-dropzone-text").css("color", "");
                $("#ImpresionEtiquetasController #CsvFileNameCenter").hide();
            }
        } catch (_) { }
    }

    // 15) Confirmación e impresión unificada
    function getFormatoDisplayText() {
        function compose(inst) {
            try {
                if (inst && inst.option) {
                    var id = inst.option("value");
                    var text = inst.option("text");
                    var hasId = (id !== null && id !== undefined && String(id).trim() !== "");
                    var hasText = (text !== null && text !== undefined && String(text).trim() !== "");
                    if (hasId && hasText) return String(id) + " - " + String(text);
                    if (hasText) return String(text);
                    if (hasId) return String(id);
                }
            } catch (_) { }
            return null;
        }

        var result = null;
        try { result = compose($("#ImpresionEtiquetasController #TxtFormatoEtiqueta_Plano").dxLookup("instance")); } catch (_) { }
        if (!result) { try { result = compose($("#ImpresionEtiquetasController #TxtFormatoEtiqueta_Documentos").dxLookup("instance")); } catch (_) { } }
        if (!result) { try { result = compose($("#ImpresionEtiquetasController #TxtFormatoEtiqueta_Manual").dxLookup("instance")); } catch (_) { } }
        if (!result && Global_formato_impresion != null) result = String(Global_formato_impresion);
        return result || "";
    }

    function doReportPrint(listaRegistrosSeleccionados, formato) {
        try {
            $.ajax({
                url: sessionStorage.getItem("RutaServicios") + '/api/ObtenerAutenticacion',
                type: 'GET',
                headers: {
                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                },
                success: function (datos) {
                    OpenNewWindowPost(sessionStorage.getItem("RutaServicios") + "/Views/ReportViewer.aspx", {
                        auth: JSON.stringify(datos),
                        detalle_json: JSON.stringify(listaRegistrosSeleccionados),
                        formato: formato
                    });
                }
            });
        } catch (_) { }
    }

    function showConfirmImpresion(totalEtiquetas, totalProductos, formatoNombre, onConfirm, onCancel) {
        var $popup = $("#ImpresionEtiquetasController #IE_PopupConfirmImpresion");
        if (!$popup.length) { $popup = $('<div id="IE_PopupConfirmImpresion">').appendTo($("#ImpresionEtiquetasController")); }
        var msg = "Se imprimirán " + totalEtiquetas + " etiquetas de " + totalProductos + " productos con el formato '" + (formatoNombre || "") + "'. ¿Desea continuar?";

        var keyHandler = null;
        var popupInst = $popup.dxPopup({
            width: 520,
            height: "auto",
            showTitle: true,
            title: "Confirmar impresión",
            dragEnabled: false,
            closeOnOutsideClick: true,
            contentTemplate: function (contentElement) {
                var $wrap = $('<div>').css({ padding: '16px', display: 'flex', flexDirection: 'column', gap: '16px' });
                $('<div>').text(msg).appendTo($wrap);

                var $btns = $('<div>').css({ display: 'flex', justifyContent: 'flex-end', gap: '8px' }).appendTo($wrap);

                var $btnCancelar = $('<div>').appendTo($btns).dxButton({
                    text: "Cancelar",
                    type: "normal",
                    stylingMode: "outlined",
                    onClick: function () { try { popupInst.hide(); } catch (_) { } if (typeof onCancel === 'function') onCancel(); }
                });

                var $btnImprimir = $('<div>').appendTo($btns).dxButton({
                    text: "Imprimir",
                    type: "success",
                    stylingMode: "contained",
                    onClick: function () { try { popupInst.hide(); } catch (_) { } if (typeof onConfirm === 'function') onConfirm(); }
                });

                try { $btnImprimir.dxButton("instance").focus(); } catch (_) { }

                return $wrap;
            },
            onShown: function () {
                keyHandler = function (ev) {
                    var k = (ev.key || "").toLowerCase();
                    if (k === "enter" || k === "f3") {
                        ev.preventDefault();
                        try { popupInst.hide(); } catch (_) { }
                        if (typeof onConfirm === 'function') onConfirm();
                    } else if (k === "escape" || k === "esc" || k === "f4") {
                        ev.preventDefault();
                        try { popupInst.hide(); } catch (_) { }
                        if (typeof onCancel === 'function') onCancel();
                    }
                };
                $(document).on("keydown.iePrintConfirm", keyHandler);
            },
            onHidden: function () {
                if (keyHandler) $(document).off("keydown.iePrintConfirm", keyHandler);
            }
        }).dxPopup("instance");

        try { popupInst.show(); } catch (_) { }
    }

    // Versión unificada invocable desde cualquier pestaña (si se utiliza)
    function imprimirEtiquetas() {
        var formato = Global_formato_impresion;
        if (!formato) { DevExpress.ui.notify("Seleccione un Formato de etiqueta.", "warning", 3000); return; }
        var data = getCurrentData();
        if (!data || data.length === 0) { DevExpress.ui.notify("No hay datos para imprimir.", "warning", 3000); return; }

        var activeIndex = 0, key = "plano";
        try {
            activeIndex = tabPanelInstance.option("selectedIndex") || 0;
            var items = tabPanelInstance.option("items") || [];
            key = (items[activeIndex] && items[activeIndex].key) || "plano";
        } catch (_) { }

        var seleccionados = data.filter(function (x) { return x.Seleccion !== false; });
        if ((key === "documento" || key === "manual") && seleccionados.length === 0) {
            DevExpress.ui.notify("Seleccione al menos un registro de la grilla.", "warning", 3000);
            return;
        }
        if (key === "plano" && seleccionados.length === 0) {
            seleccionados = data.slice();
        }

        var totalEtiquetas = 0;
        for (var i = 0; i < seleccionados.length; i++) {
            var c = parseFloat(seleccionados[i].Cantidad);
            if (isNaN(c) || c <= 0) c = 1;
            totalEtiquetas += c;
        }

        var formatoNombre = getFormatoDisplayText();
        showConfirmImpresion(totalEtiquetas, seleccionados.length, formatoNombre, function () {
            var listaRegistrosSeleccionados = seleccionados.map(function (item) {
                // Buscar en Global_listaDatos el elemento correspondiente para obtener EAN y precios
                var datosCompletos = Global_listaDatos.find(function (d) { return d.Codigo === item.Codigo; }) || {};
                return {
                    CodigoProducto: item.Codigo,
                    ProductoDes: item.Nombre,
                    Cantidad: item.Cantidad,
                    Linea: item.Linea,
                    Grupo: item.Grupo,
                    EAN: datosCompletos.EAN || "",
                    Precio1: datosCompletos.Precio1 || 0,
                    Precio2: datosCompletos.Precio2 || 0,
                    Precio3: datosCompletos.Precio3 || 0,
                    Precio4: datosCompletos.Precio4 || 0,
                    Precio5: datosCompletos.Precio5 || 0,
                    Precio6: datosCompletos.Precio6 || 0,
                    Precio7: datosCompletos.Precio7 || 0,
                    Precio8: datosCompletos.Precio8 || 0
                };
            });
            doReportPrint(listaRegistrosSeleccionados, formato);
        });
    }

    // 16) Pestaña Manual (línea/grupo/formato + captura producto/cantidad)
    function initHistorialTab() {
        // Asegurar la grilla de Manual
        ensureGrid("#GridVistaPreviaManual");

        // Radio Group: Tipo de lectura (Manual vs Elegir productos)
        $("#ImpresionEtiquetasController #TipoLecturaRadio").dxRadioGroup({
            items: [
                { text: "Manual", value: 0 },
                { text: "Elegir productos", value: 1 }
            ],
            valueExpr: "value",
            value: Manual_TipoLecturaSeleccionada,
            layout: "horizontal",
            onValueChanged: function (e) {
                Manual_TipoLecturaSeleccionada = e.value;
                try {
                    $scope.$applyAsync(function () {
                        $scope.TipoLecturaSeleccionada = e.value;
                    });
                } catch (_) { }
                console.log(Manual_TipoLecturaSeleccionada);
                // Toggle visibility of product input fields
                if (Manual_TipoLecturaSeleccionada === 0) {
                    // Manual: show text box, hide lookup
                    $("#ImpresionEtiquetasController #TxtProducto_Manual").closest('.dx-field').show();
                    $("#ImpresionEtiquetasController #TxtProductoLookup_Manual").closest('.dx-field').hide();
                    // Focus on the text box
                    setTimeout(function() {
                        var txtInst = $("#ImpresionEtiquetasController #TxtProducto_Manual").dxTextBox("instance");
                        if (txtInst) txtInst.focus();
                    }, 100);
                } else {
                    // Elegir producto: hide text box, show lookup
                    $("#ImpresionEtiquetasController #TxtProducto_Manual").closest('.dx-field').hide();
                    $("#ImpresionEtiquetasController #TxtProductoLookup_Manual").closest('.dx-field').show();
                }
            }
        });

        // DropDownBox Línea (múltiple) con "Todos/Algunos"
        $("#ImpresionEtiquetasController #TxtLinea_Manual").dxDropDownBox({
            dataSource: {
                store: DevExpress.data.AspNet.createStore({
                    key: "StrIdLinea",
                    loadUrl: sessionStorage.getItem("RutaServicios") + "api/Lineas/ConsultarNew?valida_permiso=false",
                    onBeforeSend: function (method, ajaxOptions) {
                        ajaxOptions.data = ajaxOptions.data || {};
                        ajaxOptions.data.sort = '[{"selector":"StrDescripcion","desc":false}]';
                        ajaxOptions.headers = {
                            "Authorization": "Bearer " + sessionStorage.getItem("Token")
                        };
                    },
                }),
                paginate: true,
                pageSize: 20
            },
            label: "Linea",
            valueExpr: "StrIdLinea",
            displayExpr: "StrDescripcion",
            value: Array.isArray(Manual_Datos_StrLinea) ? Manual_Datos_StrLinea : [],
            showClearButton: false,
            deferRendering: false,
            fieldTemplate: function (selectedItems, fieldElement) {
                const value = this.option("value");
                function renderText(texto) {
                    fieldElement.empty();
                    return $("<div>")
                        .addClass("dx-texteditor-input")
                        .css({ "padding-left": "6px", "height": "100%", "display": "flex", "align-items": "center" })
                        .text(texto)
                        .appendTo(fieldElement);
                }

                if (!value || (Array.isArray(value) && value.length === 0) || value === "*") {
                    return renderText("Todos");
                }

                if (Array.isArray(value) && value.length === 1) {
                    const store = this.getDataSource().store();
                    const id = value[0];
                    store.byKey(id).done((item) => {
                        renderText(item && item.StrDescripcion ? item.StrDescripcion : String(id));
                    });
                    return $("<div>")
                        .addClass("dx-texteditor-input")
                        .css({ "padding-left": "6px", "height": "100%", "display": "flex", "align-items": "center" })
                        .text("Cargando...");
                }

                return renderText("Algunos");
            },
            contentTemplate: function (e) {
                const $content = $("<div>").css({
                    display: "flex",
                    flexDirection: "column",
                    height: "100%"
                });

                let current = e.component.option("value");
                if (!Array.isArray(current)) current = current ? [current] : [];

                const $list = $("<div>").dxList({
                    dataSource: e.component.getDataSource(),
                    searchEnabled: true,
                    searchExpr: ["StrIdLinea", "StrDescripcion"],
                    searchMode: "contains",
                    selectionMode: "multiple",
                    showSelectionControls: true,
                    selectedItemKeys: current,
                    pageLoadMode: "scrollBottom",
                    height: "100%",
                    onSelectionChanged: function (args) {
                        e._selectedKeys = args.component.option("selectedItemKeys");
                    },
                    itemTemplate: function (datos) {
                        return (datos.StrIdLinea || "") + " - " + (datos.StrDescripcion || "");
                    }
                });

                const $botones = $("<div>").css({
                    display: "flex",
                    justifyContent: "center",
                    gap: "10px",
                    padding: "10px",
                    borderTop: "1px solid #ddd"
                });

                const $btnAceptar = $("<div>").dxButton({
                    text: "Aceptar",
                    type: "normal",
                    stylingMode: "contained",
                    width: 100,
                    onClick: function () {
                        const selectedKeys = e._selectedKeys ? e._selectedKeys : [];
                        const store = e.component.getDataSource().store();
                        store.totalCount().done(function (totalCount) {
                            if (selectedKeys.length === totalCount) {
                                e.component.option("value", []);
                            } else {
                                e.component.option("value", selectedKeys);
                            }
                            e.component.close();
                        });
                    }
                });

                const $btnTodos = $("<div>").dxButton({
                    text: "Todos",
                    type: "normal",
                    stylingMode: "contained",
                    width: 100,
                    onClick: function () {
                        e.component.option("value", []);
                        const list = $list.dxList("instance");
                        list.unselectAll();
                        e._selectedKeys = [];
                        e.component.close();
                    }
                });

                $botones.append($btnAceptar).append($btnTodos);
                $content.append($list).append($botones);
                return $content;
            },
            onValueChanged: function (e) {
                Manual_Datos_StrLinea = e.value;
            }
        });
         
        // DropDownBox Grupo (múltiple) con "Todos/Algunos"
        $("#ImpresionEtiquetasController #TxtGrupo_Manual").dxDropDownBox({
            dataSource: {
                store: DevExpress.data.AspNet.createStore({
                    key: "StrIdGrupo",
                    loadUrl: sessionStorage.getItem("RutaServicios") + "api/Grupos/Obtener?valida_permiso=false",
                    onBeforeSend: function (method, ajaxOptions) {
                        ajaxOptions.data = ajaxOptions.data || {};
                        ajaxOptions.data.sort = '[{"selector":"StrDescripcion","desc":false}]';
                        ajaxOptions.headers = {
                            "Authorization": "Bearer " + sessionStorage.getItem("Token")
                        };
                    },
                }),
                paginate: true,
                pageSize: 20
            },
            label: "Grupo",
            valueExpr: "StrIdGrupo",
            displayExpr: "StrDescripcion",
            value: Array.isArray(Manual_Datos_StrGrupo) ? Manual_Datos_StrGrupo : [],
            showClearButton: false,
            deferRendering: false,
            fieldTemplate: function (selectedItems, fieldElement) {
                const value = this.option("value");
                function renderText(texto) {
                    fieldElement.empty();
                    return $("<div>")
                        .addClass("dx-texteditor-input")
                        .css({ "padding-left": "6px", "height": "100%", "display": "flex", "align-items": "center" })
                        .text(texto)
                        .appendTo(fieldElement);
                }

                if (!value || (Array.isArray(value) && value.length === 0) || value === "*") {
                    return renderText("Todos");
                }

                if (Array.isArray(value) && value.length === 1) {
                    const store = this.getDataSource().store();
                    const id = value[0];
                    store.byKey(id).done((item) => {
                        renderText(item && item.StrDescripcion ? item.StrDescripcion : String(id));
                    });
                    return $("<div>")
                        .addClass("dx-texteditor-input")
                        .css({ "padding-left": "6px", "height": "100%", "display": "flex", "align-items": "center" })
                        .text("Cargando...");
                }

                return renderText("Algunos");
            },
            contentTemplate: function (e) {
                const $content = $("<div>").css({
                    display: "flex",
                    flexDirection: "column",
                    height: "100%"
                });

                let current = e.component.option("value");
                if (!Array.isArray(current)) current = current ? [current] : [];

                const $list = $("<div>").dxList({
                    dataSource: e.component.getDataSource(),
                    searchEnabled: true,
                    searchExpr: ["StrIdGrupo", "StrDescripcion"],
                    searchMode: "contains",
                    selectionMode: "multiple",
                    showSelectionControls: true,
                    selectedItemKeys: current,
                    pageLoadMode: "scrollBottom",
                    height: "100%",
                    onSelectionChanged: function (args) {
                        e._selectedKeys = args.component.option("selectedItemKeys");
                    },
                    itemTemplate: function (datos) {
                        return (datos.StrIdGrupo || "") + " - " + (datos.StrDescripcion || "");
                    }
                });

                const $botones = $("<div>").css({
                    display: "flex",
                    justifyContent: "center",
                    gap: "10px",
                    padding: "10px",
                    borderTop: "1px solid #ddd"
                });

                const $btnAceptar = $("<div>").dxButton({
                    text: "Aceptar",
                    type: "normal",
                    stylingMode: "contained",
                    width: 100,
                    onClick: function () {
                        const selectedKeys = e._selectedKeys ? e._selectedKeys : [];
                        const store = e.component.getDataSource().store();
                        store.totalCount().done(function (totalCount) {
                            if (selectedKeys.length === totalCount) {
                                e.component.option("value", []);
                            } else {
                                e.component.option("value", selectedKeys);
                            }
                            e.component.close();
                        });
                    }
                });

                const $btnTodos = $("<div>").dxButton({
                    text: "Todos",
                    type: "normal",
                    stylingMode: "contained",
                    width: 100,
                    onClick: function () {
                        e.component.option("value", []);
                        const list = $list.dxList("instance");
                        list.unselectAll();
                        e._selectedKeys = [];
                        e.component.close();
                    }
                });

                $botones.append($btnAceptar).append($btnTodos);
                $content.append($list).append($botones);
                return $content;
            },
            onValueChanged: function (e) {
                Manual_Datos_StrGrupo = e.value;
            }
        });

        // Lookup Formato de etiqueta
        try { CargarListaLookup("api/FormatosNet/ConsultarTipoNew?tipo=7", "TxtFormatoEtiqueta_Manual", "", "IntIdFormato", "StrNombre", 10532171); } catch (_) { }
        $("#ImpresionEtiquetasController #TxtFormatoEtiqueta_Manual").dxLookup({
            label: "Formato de etiqueta",
            placeholder: "Seleccione...",
            tabIndex: 10532171,
            dropDownOptions: { hideOnOutsideClick: true, showTitle: true },
            searchEnabled: true,
            onValueChanged: function (e) {
                Global_formato_impresion = e.value;
            }
        });

        // Producto (entrada rápida: Enter llama a ConsultarxProducto con cantidad actual)
        $("#ImpresionEtiquetasController #TxtProducto_Manual").dxTextBox({
            label: "Producto",
            placeholder: "Código/EAN/Alterno",
            showClearButton: true,
            onEnterKey: function (e) {
                var producto = e.component.option("value").trim();
                if (producto) {
                    var qtyInst = $("#ImpresionEtiquetasController #TxtCantidad_Manual").dxNumberBox("instance");
                    var qty = qtyInst ? Number(qtyInst.option("value")) || 1 : 1;
                    var currentData = getCurrentData();
                    var existingIndex = currentData.findIndex(function (r) { return r.Codigo === producto; });
                    if (existingIndex >= 0) {
                        // Increment quantity of existing product
                        currentData[existingIndex].Cantidad = Number(currentData[existingIndex].Cantidad) + qty;
                        setGridData("#GridVistaPreviaManual", currentData);
                        Global_listaDatos = currentData;
                        DevExpress.ui.notify("Cantidad incrementada para el producto existente.", "success", 2000);
                        e.component.option("value", "");
                        return;
                    }
                    var payload = [{
                        CodigoProducto: producto,
                        Cantidad: qty,
                        TipoCodigo: 3
                    }];
                    SrvImpresionEtiquetas.ConsultarxProducto(payload)
                        .then(function (resp) {
                            var rows = normalizarRespuesta(resp);
                            if (rows.length === 0) {
                                DevExpress.ui.notify("No se encontró ningún registro para el código " + producto, "error", 3000);
                            } else {
                                // Append new rows to current data
                                var combinedData = currentData.concat(rows);
                                setGridData("#GridVistaPreviaManual", combinedData);
                                Global_listaDatos = combinedData;
                                // Add to Manual_Datos_StrProducto if not already present
                                if (Manual_Datos_StrProducto.indexOf(producto) === -1) {
                                    Manual_Datos_StrProducto.push(producto);
                                }
                                DevExpress.ui.notify("Producto agregado (" + rows.length + " ítems).", "success", 2000);
                            }
                        })
                        .catch(function (err) {
                            try { ErrorGeneral(err); } catch (_) { }
                            DevExpress.ui.notify("No fue posible consultar el producto.", "error", 3500);
                        })
                        .finally(function () {
                            // Clear the text box
                            e.component.option("value", "");
                        });
                }
            }
        });

        // DropDownBox Producto (para elegir productos)
        $("#ImpresionEtiquetasController #TxtProductoLookup_Manual").dxDropDownBox({
            dataSource: {
                store: DevExpress.data.AspNet.createStore({
                    key: 'StrIdProducto',
                    loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Productos/ConsultarNew?valida_permiso=false',
                    loadParams: { select: "[ 'StrIdProducto','StrDescripcion']" },
                    onBeforeSend: function (method, ajaxOptions) {
                        ajaxOptions.data.sort = '[{"selector":"StrIdProducto","desc":false}]';
                        ajaxOptions.headers = {
                            "Authorization": "Bearer " + sessionStorage.getItem("Token")
                        };
                    },
                }),
                paginate: true,
                pageSize: 20
            },
            label: "Productos",
            valueExpr: "StrIdProducto",
            displayExpr: "StrDescripcion",
            value: Manual_Datos_StrProducto === "*" ? "*" : (Array.isArray(Manual_Datos_StrProducto) ? Manual_Datos_StrProducto : []),
            showClearButton: false,
            deferRendering: false,
            fieldTemplate: function (selectedItems, fieldElement) {
                const value = this.option("value");
                let texto = "";

                if (!value || (Array.isArray(value) && value.length === 0)) {
                    texto = "Seleccione productos";
                } else if (value === "*") {
                    texto = "Todos";
                } else if (Array.isArray(value) && value.length === 1) {
                    const store = this.getDataSource().store();
                    const id = value[0];
                    store.byKey(id).done(function (item) {
                        texto = item.StrDescripcion;
                        fieldElement.empty();
                        return $("<div>")
                            .addClass("dx-texteditor-input")
                            .css({ "padding-left": "6px", "height": "100%", "display": "flex", "align-items": "center" })
                            .text(texto)
                            .appendTo(fieldElement);
                    });
                } else {
                    texto = "Algunos";
                }

                return $("<div>")
                    .addClass("dx-texteditor-input")
                    .css({ "padding-left": "6px", "height": "100%", "display": "flex", "align-items": "center" })
                    .text(texto);
            },
            contentTemplate: function (e) {
                const $content = $("<div>").css({
                    display: "flex",
                    flexDirection: "column",
                    height: "100%"
                });

                const $list = $("<div>").dxList({
                    dataSource: e.component.getDataSource(),
                    searchEnabled: true,
                    searchExpr: ["StrIdProducto", "StrDescripcion"],
                    searchMode: "contains",
                    selectionMode: "multiple",
                    showSelectionControls: true,
                    selectedItemKeys: e.component.option("value"),
                    pageLoadMode: "scrollBottom",
                    applyValueMode: 'useButtons',
                    height: "100%",
                    onSelectionChanged: function (args) {
                        e._selectedKeys = args.component.option("selectedItemKeys");
                    },
                    itemTemplate: function (datos) {
                        return `${datos.StrIdProducto} - ${datos.StrDescripcion}`;
                    }
                });

                const $botones = $("<div>").css({
                    display: "flex",
                    justifyContent: "center",
                    gap: "10px",
                    padding: "10px",
                    borderTop: "1px solid #ddd"
                });

                const $btnAceptar = $("<div>").dxButton({
                    text: "Aceptar",
                    type: "normal",
                    stylingMode: "contained",
                    width: 100,
                    onClick: function () {
                        const selectedKeys = e._selectedKeys ? e._selectedKeys : [];
                        const store = e.component.getDataSource().store();
                        store.totalCount().done(function (totalCount) {
                            if (selectedKeys.length === totalCount) {
                                e.component.option("value", "*");
                            } else {
                                e.component.option("value", selectedKeys);
                            }
                            // Get current data to check for duplicates
                            var currentData = getCurrentData();
                            var currentCodes = currentData.map(function (r) { return r.Codigo; });
                            // Filter selectedKeys to only new products not already in grid
                            var newSelected = selectedKeys.filter(function (code) { return !currentCodes.includes(code); });
                            if (newSelected.length === 0) {
                                DevExpress.ui.notify("Los productos seleccionados ya están en la grilla.", "info", 2000);
                                e.component.close();
                                return;
                            }
                            // Llamar a ConsultarxProducto con los productos seleccionados (solo nuevos)
                            var qtyInst = $("#ImpresionEtiquetasController #TxtCantidad_Manual").dxNumberBox("instance");
                            var qty = qtyInst ? Number(qtyInst.option("value")) || 1 : 1;
                            var payload = newSelected.map(function (id) {
                                return {
                                    CodigoProducto: id,
                                    Cantidad: qty,
                                    TipoCodigo: 0
                                };
                            });
                            SrvImpresionEtiquetas.ConsultarxProducto(payload)
                                .then(function (resp) {
                                    var rows = normalizarRespuesta(resp);
                                    // Append new rows to current data
                                    var combinedData = currentData.concat(rows);
                                    setGridData("#GridVistaPreviaManual", combinedData);
                                    Global_listaDatos = combinedData;
                                    // Store selected products in Manual_Datos_StrProducto (all selected, including existing)
                                    Manual_Datos_StrProducto = selectedKeys.length === totalCount ? "*" : selectedKeys.slice();
                                    DevExpress.ui.notify("Productos agregados (" + rows.length + " ítems).", "success", 2000);
                                    e.component.close();
                                })
                                .catch(function (err) {
                                    try { ErrorGeneral(err); } catch (_) { }
                                    DevExpress.ui.notify("No fue posible consultar los productos.", "error", 3500);
                                    e.component.close();
                                });
                        });
                    }
                });

                const $btnTodos = $("<div>").dxButton({
                    text: "Todos",
                    type: "normal",
                    stylingMode: "contained",
                    width: 100,
                    onClick: function () {
                        // Poner "Todos" en el DropDownBox y enviar un registro con CodigoProducto "Todos"
                        e.component.option("value", "*");
                        var qtyInst = $("#ImpresionEtiquetasController #TxtCantidad_Manual").dxNumberBox("instance");
                        var qty = qtyInst ? Number(qtyInst.option("value")) || 1 : 1;
                        var payload = [{
                            CodigoProducto: "Todos",
                            Cantidad: qty,
                            TipoCodigo: 0
                        }];
                        SrvImpresionEtiquetas.ConsultarxProducto(payload)
                            .then(function (resp) {
                                var rows = normalizarRespuesta(resp);
                                setGridData("#GridVistaPreviaManual", rows);
                                Global_listaDatos = rows;
                                Manual_Datos_StrProducto = "*";
                                DevExpress.ui.notify("Todos los productos cargados (" + rows.length + " ítems).", "success", 2000);
                                e.component.close();
                            })
                            .catch(function (err) {
                                try { ErrorGeneral(err); } catch (_) { }
                                DevExpress.ui.notify("No fue posible consultar los productos.", "error", 3500);
                                e.component.close();
                            });
                    }
                });

                $botones.append($btnAceptar).append($btnTodos);

                $content.append($list).append($botones);
                return $content;
            },
            onValueChanged: function (e) {
            }
        });

        // Cantidad por defecto para agregados manuales
        $("#ImpresionEtiquetasController #TxtCantidad_Manual").dxNumberBox({
            label: "Cantidad",
            value: 1,
            min: 1,
            showSpinButtons: true,
            format: "#"
        });

        // Botón auxiliar: carga por Línea/Grupo
        $("#ImpresionEtiquetasController #BtnCargarLineaGrupo").dxButton({
            text: "Cargar (por Línea/Grupo)",
            type: "normal",
            stylingMode: "outlined",
            onClick: function () {
                try {
                    // Obtener valores de los controles
                    var lineaInst = $("#ImpresionEtiquetasController #TxtLinea_Manual").dxDropDownBox("instance");
                    var grupoInst = $("#ImpresionEtiquetasController #TxtGrupo_Manual").dxDropDownBox("instance");
                    var cantidadInst = $("#ImpresionEtiquetasController #TxtCantidad_Manual").dxNumberBox("instance");

                    var lineas = lineaInst ? lineaInst.option("value") || [] : [];
                    var grupos = grupoInst ? grupoInst.option("value") || [] : [];
                    var cantidad = cantidadInst ? Number(cantidadInst.option("value")) || 1 : 1;

                    // Construir el objeto de solicitud
                    var request = {
                        Cantidad: cantidad,
                        Lineas: lineas,
                        Grupos: grupos
                    };

                    // Llamar al servicio
                    SrvImpresionEtiquetas.ConsultaxLineaGrupo(request)
                        .then(function (resp) {
                            var rows = normalizarRespuesta(resp);
                            setGridData("#GridVistaPreviaManual", rows);
                            Global_listaDatos = rows;
                            DevExpress.ui.notify("Datos cargados (" + rows.length + " ítems).", "success", 2000);
                            // Update Manual_Datos_StrProducto with loaded product codes
                            Manual_Datos_StrProducto = rows.map(function (r) { return r.Codigo; });
                        })
                        .catch(function (err) {
                            try { ErrorGeneral(err); } catch (_) { }
                            DevExpress.ui.notify("No fue posible consultar los productos.", "error", 3500);
                        });
                } catch (ex) {
                    console.error("Error al cargar por Línea/Grupo:", ex);
                    DevExpress.ui.notify("Error al procesar la solicitud.", "error", 3000);
                }
            }
        });

        // Acciones inferiores derechas: eliminar e imprimir etiquetas con los ítems cargados manualmente
        $("#ImpresionEtiquetasController #BtnEliminarManual").dxButton({
            text: "Eliminar seleccionados",
            icon: "trash",
            type: "danger",
            stylingMode: "outlined",
            disabled: true,
            hint: "Eliminar filas seleccionadas",
            onClick: function () { eliminarSeleccionadosDeGrid("#GridVistaPreviaManual"); }
        });

        $("#ImpresionEtiquetasController #BtnImprimirManual").dxButton({
            text: "Imprimir etiquetas",
            type: "success",
            stylingMode: "contained",
            disabled: true,
            onClick: function () { imprimirEtiquetas(); }
        });

        // Set initial visibility based on default radio value
        if (Manual_TipoLecturaSeleccionada === 0) {
            $("#ImpresionEtiquetasController #TxtProducto_Manual").closest('.dx-field').show();
            $("#ImpresionEtiquetasController #TxtProductoLookup_Manual").closest('.dx-field').hide();
        } else {
            $("#ImpresionEtiquetasController #TxtProducto_Manual").closest('.dx-field').hide();
            $("#ImpresionEtiquetasController #TxtProductoLookup_Manual").closest('.dx-field').show();
        }
    }
});