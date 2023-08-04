// Inicializar variables globables
//let Datos_DispersionFondo_IntGeneral = 0, Datos_DispersionFondo_IntVacaciones = 0, Datos_DispersionFondo_IntRetirados = 0, txt_hgi_DispersionFondo_Banco,
//    Datos_DispersionFondo_MatricularCuentas = false, Datos_DispersionFondo_EditarArchivo = false, Datos_DispersionFondo_FechaAplica = new Date(),
//    Datos_DispersionFondo_FechaElaboracion = new Date();
//dispersionFondo_lista_Entidades = [];
let txt_hgi_PlanillaUnica_Muestra = 1, txt_hgi_PlanillaUnica_Planilla = 1;

// Controlador Planilla Única
//app.controller('PlanillaUnicaController', function PlanillaUnicaController($scope, $rootScope, $location, SrvPlanillaUnica, SrvComboTabla, SrvListaGenerica) {
app.controller('PlanillaUnicaController', function PlanillaUnicaController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica) {

    //var ValidarDispersionFondos = "ValidarDispersionFondos";
    //$("#summary_DispersionFondos").dxValidationSummary({
    //    validationGroup: ValidarDispersionFondos
    //});

    PlanillaUnica_Storage = [];
    AlmacenPlanillaUnica = new DevExpress.data.ArrayStore({
        key: "IntId",
        data: PlanillaUnica_Storage
    });

    // Sucursal
    CargarListaLookupGen("/api/Sucursales/ObtenerLista/?valida_permiso=false", "PlanillaUnica_Sucursal", "Sucursales", "StrIdSucursal", "StrDescripcion", 1, "", "", "TODOS");
    $("#txt_lista_PlanillaUnica_Sucursal").dxLookup({
        showClearButton: true,
        //clearButtonText: 'Limpiar',
        onValueChanged: function (e) {
            // A function that is executed after slecct is changed.
            txt_hgi_PlanillaUnica_Sucursal = e.value ? e.value : '*';

            console.log('Refrescar datos grid...');
        },
    });

    // Centro de costo
    CargarListaLookupGen("/api/CentrosCostos/ObtenerLista/?valida_permiso=false", "PlanillaUnica_cCosto", "Centros de costo", "StrIdCCosto", "StrDescripcion", 2, "", "", "TODOS");
    $("#txt_lista_PlanillaUnica_cCosto").dxLookup({
        showClearButton: true,
        //clearButtonText: 'Limpiar',
        onValueChanged: function (e) {
            // A function that is executed after slecct is changed.
            txt_hgi_PlanillaUnica_cCosto = e.value ? e.value : '*';

            console.log('Refrescar datos grid...');
        },
    });

    // Subcentro de costo
    CargarListaLookupGen("/api/SubCentrosCostos/ObtenerLista/?valida_permiso=false", "PlanillaUnica_subcCosto", "Subcentros de costo", "StrIdSubCCosto", "StrDescripcion", 3, "", "", "TODOS");
    $("#txt_lista_PlanillaUnica_subcCosto").dxLookup({
        showClearButton: true,
        //clearButtonText: 'Limpiar',
        onValueChanged: function (e) {
            // A function that is executed after slecct is changed.
            txt_hgi_PlanillaUnica_subcCosto = e.value ? e.value : '*';

            console.log('Refrescar datos grid...');
        },
    });

    // Empleado
    CargarListaLookupGen("/api/Empleados/ConsultarNew/?valida_permiso=false", "PlanillaUnica_Empleado", "Empleados", "StrIdEmpleado", "StrNombre", 4, "", "", "TODOS");
    $("#txt_lista_PlanillaUnica_Empleado").dxLookup({
        showClearButton: true,
        //clearButtonText: 'Limpiar',
        onValueChanged: function (e) {
            // A function that is executed after slecct is changed.
            txt_hgi_PlanillaUnica_Empleado = e.value ? e.value : '*';

            console.log('Refrescar datos grid...');
        },
    });

    // Planilla
    const puPlanillas = [
        {
            Codigo: 1,
            Descripcion: 'E Planilla Empleados Empresas',
        },
        {
            Codigo: 2,
            Descripcion: 'Planilla Estudiantes',
        }
    ];
    //$("#lista_PlanillaUnica_Planilla").dxLookup({
    //    tabIndex: 5,
    //    //value: false,
    //    onValueChanged: function (e) {
    //        // A function that is executed after slecct is changed.
    //        txt_hgi_PlanillaUnica_Planilla = e.value ? e.value : '*';
    //        console.log('Refrescar datos grid...');
    //    },
    //});
    $("#lista_PlanillaUnica_Planilla").dxSelectBox({
        dataSource: new DevExpress.data.ArrayStore({
            data: puPlanillas,
            key: 'Codigo',
        }),
        tabIndex: 5,
        searchEnabled: false,
        //inputAttr: { 'aria-label': 'Product ID' },        
        displayExpr: 'Descripcion',
        valueExpr: 'Codigo',
        value: puPlanillas[0].Codigo,
        onValueChanged: function (e) {
            // A function that is executed after slecct is changed.
            txt_hgi_PlanillaUnica_Planilla = e.value ? e.value : 1;

            console.log('Refrescar dataGrid...');
        },
    });
    //SrvDatosFijos.ConsultarTiposEmpleados().then(function (Datos) {
    //    $("#lista_PlanillaUnica_Planilla").dxSelectBox({
    //        tabIndex: 5,
    //        dataSource: Datos,
    //        displayExpr: "Descripcion",
    //        valueExpr: "Codigo",
    //        value: 0,
    //        searchEnabled: true,
    //        onValueChanged: function (data) {
    //            Datos_PlanillaUnica_Planilla = data.value;
    //        }
    //    });
    //});

    // Muestra
    const puMuestras = [
        {
            Codigo: 1,
            Descripcion: 'Empleados',
        },
        {
            Codigo: 2,
            Descripcion: 'EPS',
        },
        {
            Codigo: 3,
            Descripcion: 'ARP',
        }
    ];
    $("#lista_PlanillaUnica_Muestra").dxSelectBox({
        dataSource: new DevExpress.data.ArrayStore({
            data: puMuestras,
            key: 'Codigo',
        }),
        tabIndex: 6,
        searchEnabled: true,  
        displayExpr: 'Descripcion',
        valueExpr: 'Codigo',
        value: puMuestras[0].Codigo,
        onValueChanged: function (e) {
            // A function that is executed after slecct is changed.
            txt_hgi_PlanillaUnica_Muestra = e.value ? e.value : 1;

            console.log('Refrescar dataGrid...');
        },
    });

    //// Botón Consultar
    //$("#BtnConsultarDispersionFondos").dxButton({
    //    icon: "search",
    //    tabIndex: 10,
    //    text: "Consultar",
    //    //type: "normal",
    //    type: 'default',
    //    validationGroup: ValidarDispersionFondos,
    //    onClick: function (e) {
    //        // Obtener index campo Banco
    //        var indexBanco = $("#txt_lista_DispersionFondo_Banco").dxLookup("instance").option().tabIndex;
    //        var result = e.validationGroup.validate();
    //        if (result.isValid) {
    //            // Obtener dispersión de fondos
    //            ObtenerDispersionFondos();
    //        } else {
    //            // Enfocar campo Banco
    //            indexBanco = indexBanco - 1;
    //            envia_foco_al_siguiente_campo(indexBanco);
    //            //// Mostrar mensaje requerido
    //            //$('#resumen_validacion_campos_DispersionFondos p').show();
    //            DevExpress.ui.notify("Los campos resaltados son obligatorios.", 'error', 3000);
    //        }
    //    }
    //});

    // Grid planilla única
    $("#gridPlanillaUnica").dxDataGrid({
        dataSource: {
            store: AlmacenPlanillaUnica,
            reshapeOnPush: true,
            pushAggregationTimeout: 100,
        },
        //"export": {
        //    enabled: true,
        //    fileName: "ConceptosNom",
        //    id: "BtnExportar",
        //    allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
        //},
        tabIndex: 7,
        rowAlternationEnabled: true,
        showRowLines: true,
        showColumnLines: true,
        showBorders: true,
        focusedRowEnabled: true,
        noDataText: "Sin datos",
        keyboardNavigation: {
            enterKeyAction: 'startEdit',
            enterKeyDirection: 'row',
            editOnKeyPress: true,
        },
        editing: {
            mode: "row",
            //mode: 'batch',
            allowUpdating: true,
            allowAdding: true,
            allowDeleting: true,
            useIcons: true,
            newRowPosition: 'pageBottom',
            startEditAction: 'dblClick',
            "texts": {
                addRow: "Agregar fila",
                cancelAllChanges: "Descartar cambios",
                cancelRowChanges: "Cancelar",
                confirmDeleteMessage: "¿Está seguro que quiere eliminar este registro?",
                deleteRow: "Eliminar",
                editRow: "Editar",
                saveAllChanges: "Guardar todos los cambios",
                saveRowChanges: "Guardar cambios",
                undeleteRow: "Recuperar",
                validationCancelChanges: "Cancelar cambios"
            },
        },
        filterRow: {
            visible: true,
            applyFilter: "auto"
        },
        headerFilter: {
            visible: true
        },
        paging: {
            pageSize: 10
        },
        pager: {
            showPageSizeSelector: true,
            allowedPageSizes: [10, 15, 20],
            showInfo: true
        },
        columnChooser: {
            enabled: true,
            mode: "select",
            title: "Selector de columnas"
        },
        //allowColumnReordering: true,
        allowColumnResizing: true,
        columnAutoWidth: false,
        columnFixing: {
            enabled: true,
        },
        onContentReady: function (e) { },
        //onToolbarPreparing: function (e) {
        //    var dataGrid = e.component;
        //    e.toolbarOptions.items.unshift(
        //	    //{
        //	    //    location: 'after',
        //	    //    widget: 'dxButton',
        //	    //    options:
        //		//	    {
        //		//	        icon: 'sortup',
        //		//	        text: 'Cargar',
        //		//	        onClick: function () {
        //		//	            SrvConceptosNom.CargarDefecto().then(function (data) {
        //		//	                Maestro_ConceptosNom_Obtener();
        //		//	            });
        //		//	        }
        //		//	    },
        //	    //},
        //        //{
        //	    //    location: "after",
        //	    //    widget: "dxButton",
        //	    //    options: {
        //	    //        icon: "refresh", elementAttr: { title: "Actualizar" },
        //	    //        onClick: function () {
        //	    //            Maestro_ConceptosNom_Obtener();
        //	    //        }
        //	    //    }
        //	    //},
        //	    //{
        //	    //    location: "after",
        //	    //    widget: "dxButton",
        //	    //    visible: Agregar,
        //	    //    options: {
        //	    //        icon: "add", elementAttr: { title: "Nuevo" },
        //	    //        onClick: function () {
        //	    //            ConceptosNomIrAGestion();
        //	    //            $rootScope.NuevoConceptoNom();
        //	    //        }
        //	    //    }
        //	    //}
        //    )
        //},
        onFocusedRowChanged: function (e) {
            //try {
            //    CodigoConceptoNomGlobal = e.row.key;
            //} catch (e) {
            //    $("#dispersionFondo_GridConsignacionElectronica").dxDataGrid("instance").refresh();
            //}
        },
        columns: [
            //Consecutivo
			{
			    caption: "ID",
			    width: 30,
			    fixed: true,
			    visible: true,
			    allowFiltering: false,
			    allowSorting: false,
			    alignment: 'center',
			    cellTemplate: function (container, options) {
                    if (!options.row.isNewRow) {
			            // Obtener consecutivo
			            consecutivoPago = (options.row.loadIndex + 1);

			            // Mostrar consecutivo
			            $('<span>' + (consecutivoPago) + '</span>').appendTo(container);
			        }
			    },			    
			    cssClass: "centrarTextoVerticalmente"
			},
            //{
            //    dataField: "IntId",
            //    caption: "ID",
            //    dataType: "int",
            //    visible: false,
            //    cssClass: "centrarTextoVerticalmente"
            //},
            //{
            //    dataField: "StrUsuario",
            //    caption: "Usuario",
            //    dataType: "string",
            //    visible: false,
            //    cssClass: "centrarTextoVerticalmente"
            //},
            {
                dataField: "StrEmpleado",
                caption: "Empleado",
                dataType: "string",
                width: 90,
                fixed: true,
                cssClass: "centrarTextoVerticalmente"
            },
    	    {
    	        dataField: "StrNombre",
    	        caption: "Nombre",
    	        dataType: "string",
    	        width: 150,
    	        fixed: true,
    	        cssClass: "centrarTextoVerticalmente"
    	    },
            //{
            //    dataField: "StrEntidad",
            //    caption: "Entidad",
            //    //dataType: "int",
            //    dataType: "string",
            //    //width: "10%",
            //    placeholder: "Seleccione una entidad",
            //    validationRules: [{ type: "required", message: 'Entidad requerida.', }],
            //    lookup: {
            //        dataSource: DevExpress.data.AspNet.createStore({
            //            key: 'StrIdEntidad',
            //            loadUrl: sessionStorage.getItem("RutaServicios") + '/api/EntidadesFinancieras/ConsultarNew/?valida_permiso=false',
            //            onBeforeSend: function (method, ajaxOptions) {
            //                ajaxOptions.data.sort = '[{"selector":' + "'StrDescripcion'" + ',"desc":false}]'
            //                ajaxOptions.headers = {
            //                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
            //                };
            //            }
            //        }),
            //        displayExpr: "StrDescripcion",
            //        valueExpr: "StrIdEntidad"
            //    },
            //    cssClass: "centrarTextoVerticalmente"
            //},
    	    //{
    	    //    dataField: "IntTipoCuenta",
    	    //    caption: "Tipo de cuenta",
    	    //    dataType: "string",
    	    //    //dataType: "int",
    	    //    placeholder: "Seleccione el tipo de cuenta",
    	    //    validationRules: [{ type: "required", message: 'Tipo de cuenta requerido.', }],
    	    //    lookup: {
    	    //        dataSource: lista_tipos_cuenta,
    	    //        displayExpr: "Descripcion",
    	    //        valueExpr: "Codigo"
    	    //    },
    	    //    cssClass: "centrarTextoVerticalmente"
    	    //},
            {
                dataField: "StrEPPF",
                caption: "EPPF",
                dataType: "string",
                width: 65,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "StrING",
                caption: "ING",
                dataType: "string",
                width: 65,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "StrRET",
                caption: "RET",
                dataType: "string",
                width: 65,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "TDE",
                dataType: "string",
                width: 65,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "TAE",
                dataType: "string",
                width: 65,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "TDP",
                dataType: "string",
                width: 65,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "TAP",
                dataType: "string",
                width: 65,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "VSP",
                dataType: "string",
                width: 65,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "VTE",
                dataType: "string",
                width: 65,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "VST",
                dataType: "string",
                width: 65,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "SLN",
                dataType: "string",
                width: 65,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "IGE",
                dataType: "string",
                width: 65,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "LMA",
                dataType: "string",
                width: 65,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "VAC-LR",
                dataType: "number",
                width: 65,
                format: "#,##0.00",
                //format: { 
                //    style: "currency",
                //    currency: "COP",
                //},
                editorOptions: {
                    format: "#,##0.00",
                },
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "AVP",
                dataType: "string",
                width: 65,
                //visible: false,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "VCP",
                dataType: "string",
                width: 65,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "IRP",
                dataType: "string",
                width: 65,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "COD AFP",
                dataType: "string",
                width: 70,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "COD AFPT",
                dataType: "string",
                width: 70,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "COD EPS",
                dataType: "string",
                width: 65,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "COD EPST",
                dataType: "string",
                width: 65,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "COD CCF",
                dataType: "string",
                width: 65,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "DÍAS COT P",
                dataType: "string",
                width: 80,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "DÍAS COT S",
                dataType: "string",
                width: 80,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "DÍAS COT RP",
                dataType: "string",
                width: 85,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "DÍAS COT CCF",
                dataType: "string",
                width: 90,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "Básico",
                dataType: "string",
                width: 85,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "IBCP",
                dataType: "string",
                width: 85,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "IBCS",
                dataType: "string",
                width: 85,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "IBCRP",
                dataType: "string",
                width: 85,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "IBCCCF",
                dataType: "string",
                width: 85,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "IBCPF",
                dataType: "string",
                width: 85,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "IBC otros",
                dataType: "string",
                width: 85,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "TAR P",
                dataType: "string",
                width: 85,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "CotP",
                caption: "COT P",
                dataType: "string",
                width: 85,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "APO VOL COT P",
                dataType: "string",
                width: 85,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "APO VOL EMP P",
                dataType: "string",
                width: 85,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "APOFSPSSOL",
                caption: "APO FSP SSOL",
                dataType: "string",
                width: 85,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "APOFSPSSUB",
                caption: "APO FSP SSUB",
                dataType: "string",
                width: 85,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "APO VR NO RET",
                dataType: "string",
                width: 85,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "Tarifa de aportes salud",
                dataType: "string",
                width: 85,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "ValorApoSalud",
                caption: "Valor de aportes salud",
                dataType: "string",
                width: 85,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "UPC adicional",
                dataType: "string",
                width: 85,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "AutIntEg",
                caption: "AUT INT EG",
                dataType: "string",
                width: 85,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "VR INT EG",
                dataType: "string",
                width: 85,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "AUT INT LM",
                dataType: "string",
                width: 85,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "VR INT LM",
                dataType: "string",
                width: 85,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "TAR RP",
                dataType: "string",
                width: 85,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "COTRP",
                caption: "COT RP",
                dataType: "string",
                width: 85,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "TAR CC",
                dataType: "string",
                width: 85,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "COTCC",
                caption: "COT CC",
                dataType: "string",
                width: 85,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "TAR SENA",
                dataType: "string",
                width: 85,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "COTSENA",
                caption: "COT SENA",
                dataType: "string",
                width: 85,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "TAR ICBF",
                dataType: "string",
                width: 85,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "COTICBF",
                caption: "COT ICBF",
                dataType: "string",
                width: 85,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "TAR ESAP",
                dataType: "string",
                width: 85,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "COTESAP",
                caption: "COT ESAP",
                dataType: "string",
                width: 85,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "TAR MEN",
                dataType: "string",
                width: 85,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "COTMEN",
                caption: "COT MEN",
                dataType: "string",
                width: 85,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "Novedad",
                dataType: "string",
                width: 85,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "Fecha de ingreso",
                dataType: "string",
                width: 85,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "Fecha de retiro",
                dataType: "string",
                width: 85,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "Fecha de inicio VSP",
                dataType: "string",
                width: 85,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "Fecha de inicio SLN",
                dataType: "string",
                width: 85,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "Fecha fin SLN",
                dataType: "string",
                width: 85,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "Fecha de inicio IGE",
                dataType: "string",
                width: 85,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "Fecha fin IGE",
                dataType: "string",
                width: 85,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "Fecha de inicio LMA",
                dataType: "string",
                width: 85,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "Fecha fin LMA",
                dataType: "string",
                width: 85,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "Fecha de inicio VAC_LR",
                dataType: "string",
                width: 85,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "Fecha fin VAC_LR",
                dataType: "string",
                width: 85,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "Fecha de inicio VCT",
                dataType: "string",
                width: 85,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "Fecha fin VCT",
                dataType: "string",
                width: 85,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "Fecha de inicio IRL",
                dataType: "string",
                width: 85,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "Fecha fin IRL",
                dataType: "string",
                width: 85,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "",
                caption: "Horas laboradas",
                dataType: "string",
                width: 85,
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "TOTAL",
                caption: "TOTAL",
                dataType: "string",
                width: 85,
                fixed: true,
                fixedPosition: 'right',
                cssClass: "centrarTextoVerticalmente"
            },
        ],
        summary: {
            recalculateWhileEditing: true,
            totalItems: [
                //{
                //    column: 'StrCuenta',
                //    summaryType: 'count',
                //    alignment: 'right',
                //    customizeText(data) {
                //        return `${data.value}`;
                //    },
                //},
                {
                    column: 'CotP',
                    summaryType: 'sum',
                    alignment: 'right',
                    //valueFormat: 'currency',
                    //displayFormat: "Total: {0}",
                    customizeText(data) {
                        return `${new Intl.NumberFormat('es-CO', { style: 'currency', currency: 'COP' }).format(data.value)}`;
                    },
                },
                {
                    column: 'APOFSPSSOL',
                    summaryType: 'sum',
                    alignment: 'right',
                    customizeText(data) {
                        return `${new Intl.NumberFormat('es-CO', { style: 'currency', currency: 'COP' }).format(data.value)}`;
                    },
                },
                {
                    column: 'APOFSPSSUB',
                    summaryType: 'sum',
                    alignment: 'right',
                    customizeText(data) {
                        return `${new Intl.NumberFormat('es-CO', { style: 'currency', currency: 'COP' }).format(data.value)}`;
                    },
                },
                {
                    column: 'ValorApoSalud',
                    summaryType: 'sum',
                    alignment: 'right',
                    customizeText(data) {
                        return `${new Intl.NumberFormat('es-CO', { style: 'currency', currency: 'COP' }).format(data.value)}`;
                    },
                },
                {
                    column: 'COTRP',
                    summaryType: 'sum',
                    alignment: 'right',
                    customizeText(data) {
                        return `${new Intl.NumberFormat('es-CO', { style: 'currency', currency: 'COP' }).format(data.value)}`;
                    },
                },
                {
                    column: 'COTCC',
                    summaryType: 'sum',
                    alignment: 'right',
                    customizeText(data) {
                        return `${new Intl.NumberFormat('es-CO', { style: 'currency', currency: 'COP' }).format(data.value)}`;
                    },
                },
                {
                    column: 'COTSENA',
                    summaryType: 'sum',
                    alignment: 'right',
                    customizeText(data) {
                        return `${new Intl.NumberFormat('es-CO', { style: 'currency', currency: 'COP' }).format(data.value)}`;
                    },
                },
                {
                    column: 'COTICBF',
                    summaryType: 'sum',
                    alignment: 'right',
                    customizeText(data) {
                        return `${new Intl.NumberFormat('es-CO', { style: 'currency', currency: 'COP' }).format(data.value)}`;
                    },
                },
                {
                    column: 'COTESAP',
                    summaryType: 'sum',
                    alignment: 'right',
                    customizeText(data) {
                        return `${new Intl.NumberFormat('es-CO', { style: 'currency', currency: 'COP' }).format(data.value)}`;
                    },
                },
                {
                    column: 'COTMEN',
                    summaryType: 'sum',
                    alignment: 'right',
                    customizeText(data) {
                        return `${new Intl.NumberFormat('es-CO', { style: 'currency', currency: 'COP' }).format(data.value)}`;
                    },
                },
                {
                    column: 'TOTAL',
                    summaryType: 'sum',
                    alignment: 'right',
                    customizeText(data) {
                        return `${new Intl.NumberFormat('es-CO', { style: 'currency', currency: 'COP' }).format(data.value)}`;
                    },
                },
            ],
        },
        // Insertar registro
        onRowInserting: function (e) {
            /*
            // Objeto con datos registro a insertar
            objPagoNuevo = {
                //'IntId': e.data.IntId,
                'StrUsuario': e.data.StrUsuario,
                "StrTercero": e.data.StrTercero,
                "StrNombre": e.data.StrNombre,
                "StrEntidad": e.data.StrEntidad,
                "IntTipoCuenta": e.data.IntTipoCuenta,
                "StrCuenta": e.data.StrCuenta,
                "IntValor": e.data.IntValor,
                "StrDocumento": e.data.StrDocumento,
                "StrObservaciones": e.data.StrObservaciones,
                "StrTransaccion": e.data.StrTransaccion,
                "IntDocumento": e.data.IntDocumento,
                "IntEmpresa": e.data.IntEmpresa,
                'IntOrigen': 2,
                "StrArchivo": e.data.StrArchivo,
            }
            console.log('objDatosPagoInsertar: ', objPagoNuevo);

            // Invocar servicio para agregar pago Dispersión de Fondos
            SrvDispersionFondos.Insertar(objPagoNuevo).then(function (respuesta) {
                // Armar objeto de respuesta
                var pagoDispersionFondoAgregado = {
                    IntId: respuesta.IntId,
                    StrUsuario: respuesta.StrUsuario,
                    StrTercero: respuesta.StrTercero,
                    StrNombre: respuesta.StrNombre,
                    StrEntidad: respuesta.StrEntidad,
                    IntTipoCuenta: respuesta.IntTipoCuenta,
                    StrCuenta: respuesta.StrCuenta,
                    IntValor: respuesta.IntValor,
                    StrDocumento: respuesta.StrDocumento,
                    StrObservaciones: respuesta.StrObservaciones,
                    StrTransaccion: respuesta.StrTransaccion,
                    IntDocumento: respuesta.IntDocumento,
                    IntEmpresa: respuesta.IntEmpresa,
                    IntOrigen: respuesta.IntOrigen,
                    StrArchivo: respuesta.StrArchivo,
                }

                //enfocorRegistroGrid(respuesta.IntId);
                //$("#dispersionFondo_GridConsignacionElectronica").dxDataGrid("instance").refresh();
                //$("#dispersionFondo_GridConsignacionElectronica").dxDataGrid("instance").focus();

                console.log('pagoDispersionFondoAgregado: ', pagoDispersionFondoAgregado);
            });
            */
        },
        // Actualizar registro
        onRowUpdating: function (e) {
            /*
            // Objeto con datos registro a actualizar
            objDatosPago = {
                //'IntId': e.data.IntId,                
                'StrUsuario': (e.newData.StrUsuario == undefined) ? e.oldData.StrUsuario : e.newData.StrUsuario,
                "StrTercero": (e.newData.StrTercero == undefined) ? e.oldData.StrTercero : e.newData.StrTercero,
                "StrNombre": (e.newData.StrNombre == undefined) ? e.oldData.StrNombre : e.newData.StrNombre,
                "StrEntidad": (e.newData.StrEntidad == undefined) ? e.oldData.StrEntidad : e.newData.StrEntidad,
                "IntTipoCuenta": (e.newData.IntTipoCuenta == undefined) ? e.oldData.IntTipoCuenta : e.newData.IntTipoCuenta,
                "StrCuenta": (e.newData.StrCuenta == undefined) ? e.oldData.StrCuenta : e.newData.StrCuenta,
                "IntValor": (e.newData.IntValor == undefined) ? e.oldData.IntValor : e.newData.IntValor,
                "StrDocumento": (e.newData.StrDocumento == undefined) ? e.oldData.StrDocumento : e.newData.StrDocumento,
                "StrObservaciones": (e.newData.StrObservaciones == undefined) ? e.oldData.StrObservaciones : e.newData.StrObservaciones,
                "StrTransaccion": (e.newData.StrTransaccion == undefined) ? e.oldData.StrTransaccion : e.newData.StrTransaccion,
                "IntDocumento": (e.newData.IntDocumento == undefined) ? e.oldData.IntDocumento : e.newData.IntDocumento,
                "IntEmpresa": (e.newData.IntEmpresa == undefined) ? e.oldData.IntEmpresa : e.newData.IntEmpresa,
                'IntOrigen': 2,
                "StrTransaccion": (e.newData.StrTransaccion == undefined) ? e.oldData.StrTransaccion : e.newData.StrTransaccion,
                "StrArchivo": (e.newData.StrArchivo == undefined) ? e.oldData.StrArchivo : e.newData.StrArchivo,
            }
            console.log('objDatosPagoActualizar: ', objDatosPago);

            // Obtener ID pago
            let intIdPago = e.key;

            // Invocar servicio para actualizar pago Dispersión de Fondos
            SrvDispersionFondos.Actualizar(intIdPago, objDatosPago).then(function (respuesta) {
                console.log('respuesta: ', respuesta);

                // 
                var pagoDispersionFondoActualizado = {
                    IntId: respuesta.IntId,
                    IntDocumento: respuesta.IntDocumento,
                    IntOrigen: respuesta.IntOrigen,
                    IntTipoCuenta: respuesta.IntTipoCuenta,
                    IntValor: respuesta.IntValor,
                    StrArchivo: respuesta.StrArchivo,
                    StrDocumento: respuesta.StrDocumento,
                    StrEntidad: respuesta.StrEntidad,
                    StrNombre: respuesta.StrNombre,
                    StrObservaciones: respuesta.StrObservaciones,
                    StrTercero: respuesta.StrTercero,
                    StrTransaccion: respuesta.StrTransaccion,
                    StrUsuario: respuesta.StrUsuario,
                }

                //enfocorRegistroGrid(respuesta.IntId);

                console.log('pagoDispersionFondoActualizado: ', pagoDispersionFondoActualizado);
            });
            */
        },
        // Eliminar registro
        onRowRemoved: function (e) {

            /*
            // Obtener ID pago
            let intIdPago = e.key;

            // Invocar función para eliminar pago Dispersión de Fondos
            SrvDispersionFondos.Eliminar(intIdPago).then(function (respuesta) {
                AlmacenDispersionFondo.push([{
                    type: "remove",
                    key: respuesta.IdSeguridad
                }]);

                //LoadSwalBasic('success', 'Notificación', 'Registro eliminado correctamente.', 'btn btn-success', 'Aceptar');
                //$("#gridEmpleados").dxDataGrid("instance").refresh();
            })

            */
        },
        //// Botón Actualizar
        //onToolbarPreparing: function (e) {
        //    var dataGrid = e.component;
        //    e.toolbarOptions.items.unshift({
        //        location: "after",
        //        widget: "dxButton",
        //        options: {
        //            icon: "refresh", elementAttr: { title: "Actualizar" },
        //            onClick: function () {
        //                ObtenerContratos(Datos_Empleado_Codigo);
        //            }
        //        }
        //    })
        //},
    });

    // Botón Actualizar datos UGPP
    $("#planillaUnica_BtnActualizarUGPP").dxButton({
        tabIndex: 8,
        icon: 'save',
        text: "Actualizar datos UGPP",
        type: "default",
        onClick: function (e) {
            console.log('Actualizar datos UGPP');

            //generarArchivoPlanoDispersionFondo();
        }
    });

    // Botón Cargar
    $("#planillaUnica_BtnCargar").dxButton({
        tabIndex: 9,
        icon: 'upload',
        text: "Cargar",
        type: "normal",
        //validationGroup: GrupoValidarEmpleadoGestion,
        onClick: function (e) {
            //var result = e.validationGroup.validate();
            //if (result.isValid) {
            //    GuardarEmpleado();
            //}

            console.log('Cargar...');
        }
    });

    // Botón Liquidar
    $("#planillaUnica_BtnLiquidar").dxButton({
        tabIndex: 10,
        icon: 'upload',
        text: "Liquidar",
        type: "normal",
        //validationGroup: GrupoValidarEmpleadoGestion,
        onClick: function (e) {
            //var result = e.validationGroup.validate();
            //if (result.isValid) {
            //    GuardarEmpleado();
            //}

            console.log('Liquidar...');
        }
    });

    // Botón Generar
    $("#planillaUnica_BtnGenerar").dxButton({
        tabIndex: 11,
        icon: 'upload',
        text: "Generar",
        type: "normal",
        stylingMode: 'contained',
        //width: 120,
        //validationGroup: GrupoValidarEmpleadoGestion,
        onClick: function (e) {
            //var result = e.validationGroup.validate();
            //if (result.isValid) {
            //    GuardarEmpleado();
            //}

            console.log('Generar...');
        }
    });

    //// Función para obtener la dispersión de fondo
/*
    //function ObtenerDispersionFondos() {

    //    PlanillaUnica_Storage = [];
    //    AlmacenDispersionFondo = new DevExpress.data.ArrayStore({
    //        key: "IntId",
    //        data: PlanillaUnica_Storage
    //    });

    //    // Objeto para consulta de dispersión de fondo
    //    objConsultarDispersionFondos = {
    //        'Origen': 2,
    //        'Banco': txt_hgi_DispersionFondo_Banco,
    //        'Entidad': txt_hgi_DispersionFondo_Entidad,
    //        'Tercero': txt_hgi_DispersionFondo_Empleado,
    //        'Sucursal': txt_hgi_DispersionFondo_Sucursal,
    //        'CCosto': txt_hgi_DispersionFondo_cCosto,
    //        'SubCCosto': txt_hgi_DispersionFondo_subcCosto,
    //        'Transaccion': '',

    //        'PintForPago': '*',
    //        'DatFechaI': '',
    //        'FechaF': '',
    //        'PintDoci': '*',
    //        'PintDocf': '*',

    //        'PGeneral': Datos_DispersionFondo_IntGeneral,
    //        'PVacaciones': Datos_DispersionFondo_IntVacaciones,
    //        'PRetirados': Datos_DispersionFondo_IntRetirados,

    //        'PStrNomina': '*',
    //        'PParametro1': '*'
    //    };

    //    SrvDispersionFondos.Obtener(objConsultarDispersionFondos).then(function (response) {
    //        $rootScope.consultarDispersionFondos(response);
    //    });
    //}
*/

    //// Consultar Dispersión de Fondos
    //$rootScope.consultarDispersionFondos = function (consignacionesElectronicas) {
    //    console.log('consignacionesElectronicas: ', consignacionesElectronicas);
    //    $rootScope.cargarDispersionFondos(consignacionesElectronicas);
    //    $("#dispersionFondo_GridConsignacionElectronica").dxDataGrid({
    //        dataSource: {
    //            store: AlmacenDispersionFondo,
    //            reshapeOnPush: true
    //        }
    //    });
    //    $("#dispersionFondo_GridConsignacionElectronica").dxDataGrid("instance").refresh();
    //    //// Obtener y guardar lista Entidades
    //    /* ////let dataSource_DispersionFondo_Entidad = $("#txt_lista_DispersionFondo_Entidad").data("dxLookup");
    //    //const dataSource_DispersionFondo_Entidad = $("#txt_lista_DispersionFondo_Entidad").dxLookup("getDataSource");
    //    //dataSource_DispersionFondo_Entidad.load();
    //    //let dispersionFondo_lista_Entidades = dataSource_DispersionFondo_Entidad.items();
    //    //console.log('dispersionFondo_lista_Entidades: ', dispersionFondo_lista_Entidades);
    //    //$("#dispersionFondo_GridConsignacionElectronica").dxDataGrid('instance').columnOption('StrEntidad', 'lookup.dataSource', dispersionFondo_lista_Entidades);
    //    //$("#StrEntidad").dxLookup({
    //    //    dataSource: new DevExpress.data.ArrayStore({
    //    //        data: dispersionFondo_lista_Entidades,
    //    //        onLoaded: function () {
    //    //            // Event handling commands go here
    //    //            console.log('onLoaded...');
    //    //        }
    //    //    }),
    //    //    displayExpr: "StrDescripcion",
    //    //    valueExpr: "StrIdEntidad"
    //    //});
    //    */
    //}

    //// Cargar datos al grid
    //$rootScope.cargarDispersionFondos = function (data) {
    //    if (data != "") {
    //        data.forEach(function (d) {
    //            PlanillaUnica_Storage = d;
    //            AlmacenDispersionFondo.push([{ type: "insert", data: PlanillaUnica_Storage }]);
    //        });
    //    }
    //}

    //// Enfocar registro grid
    //function enfocorRegistroGrid(registro) {
    //    setTimeout(function () {
    //        $("#dispersionFondo_GridConsignacionElectronica").dxDataGrid({ focusedRowKey: registro });
    //    }, 500);
    //}

    ////Boton actualizar
    //$("#BtnActualizarEmpleado").dxButton({
    //    icon: "refresh", elementAttr: { title: "Actualizar" },
    //    onClick: function (e) {
    //        ObtenerEmpleados();
    //    }
    //});

    //function generarArchivoPlanoDispersionFondo() {
    //    // Objeto con datos para el archivo plano
    //    objDatosArchivoPlano = {
    //        'Banco': txt_hgi_DispersionFondo_Banco,
    //        'POrigen': 2,
    //        'PBanco': txt_hgi_DispersionFondo_Entidad,
    //        'PbolMatricula': Datos_DispersionFondo_MatricularCuentas,
    //        //'PbolMatricula': 0,
    //        'PEditar': Datos_DispersionFondo_EditarArchivo,
    //        //'PEditar': 0,            
    //        'PArchivo': '',
    //        'PFechaElab': Datos_DispersionFondo_FechaElaboracion,
    //        'PFechaApl': Datos_DispersionFondo_FechaAplica,
    //    }
    //    //objDatosArchivoPlano = AlmacenDispersionFondo._array;

    //    // Invocar servicio para generar plano para la Dispersión de Fondos
    //    SrvDispersionFondos.GenerarArchivoPlano(objDatosArchivoPlano).then(function (respuesta) {
    //        window.open(respuesta);
    //        DevExpress.ui.notify("Archivo plano generado exitosamente.", 'success', 3000);

    //    });
    //}

});

//// Lista desplegable Tipos de cuenta.
//var lista_tipos_cuenta = [
//    { Codigo: 1, Descripcion: 'Ahorros', },
//    { Codigo: 0, Descripcion: 'Corriente', },
//    { Codigo: 2, Descripcion: 'Virtual', },
//];


