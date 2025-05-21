Archivos_Storage = [];
AlmacenArchivos = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: Archivos_Storage
});

var
Datos_Archivos_tabla_afectar,
Datos_Archivos_Actualizar,
Datos_Archivos_Ruta

app.controller('ArchivosController', function ArchivosController($scope, $rootScope, $location, SrvArchivos) {

    var datos_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));

    var lista_modulos = JSON.parse(sessionStorage.getItem("ListadoModulos"));
    if (lista_modulos != undefined || lista_modulos != null) {

        for (var i = 0; i < lista_modulos.length; i++) {
            if (lista_modulos[i].AplicacionCodigo == sessionStorage.getItem("AplicacionCodigo")) {
                $rootScope.Edicion = lista_modulos[i].EdicionAplicativo;
                break;
            }
        }
    }

    var ValidarGestionArchivos = "ValidarGestionArchivos";
    $("#summary_Archivos").dxValidationSummary({
        validationGroup: ValidarGestionArchivos
    });

    // Tabla
    $("#txtTabla").dxSelectBox({
        label: "Tabla",
        tabIndex: 0,
        placeholder: "Seleccione el maestro",
        items: Maestro_opciones(),
        onValueChanged: function (data) {
            Datos_Archivos_tabla_afectar = data.value;
            Maestros_Tablas(Datos_Archivos_tabla_afectar);
        },
    }).dxValidator({
        validationGroup: ValidarGestionArchivos,
        validationRules: [{
            type: "required",
            message: "Es obligatorio seleccionar el maestro."
        }]
    });

    // Operación
    $("#TxtArchivos_Operacion").dxRadioGroup({
        items: datos_operacion,
        value: datos_operacion[0],
        layout: "vertical",
        tabIndex: 1,
        onValueChanged: function (data) {
            Datos_tabla_afectar = data.value;
        },
        onContentReady: function (e) {
            $('#TxtArchivos_Operacion').keydown(function (data) {
                if (data.keyCode == 13 || data.keyCode == 113) {
                    $("#TxtArchivos_Actualizar").focus();
                }
            });
        }
    });

    // Campo INACTIVO
    $("#TxtArchivos_Formato").dxRadioGroup({
        visible: false,
        items: datos_formato,
        value: datos_formato[0],
        layout: "vertical",
        tabIndex: 3,
    });

    // Actualizar
    $("#TxtArchivos_Actualizar").dxCheckBox({
        tabIndex: 2,
        text: 'Actualizar',
        onValueChanged: function (data) {
            Datos_Archivos_Actualizar = (data.value) ? true : false;
        }
    });

    // Archivo happgi
    $('#BtnRuta1').dxFileUploader({
        multiple: false,
        allowedFileExtensions: [".xls"],
        uploadMode: "form",
        readyToUploadMessage: "Listo para subir",
        selectButtonText: "Elija archivo excel",
        uploadAbortedMessage: "Carga cancelada",
        uploadButtonText: "Subir",
        uploadedMessage: "Subido",
        uploadFailedMessage: "Subida fallida",
        labelText: "",
        invalidFileExtensionMessage: "El tipo de archivo no es permitido",
        onValueChanged: function (e) {
            var files = e.value;
            if (files.length > 0) {
                var reader = new FileReader();
                reader.onloadend = function () {
                    Datos_Archivos_Ruta = reader.result;
                }

                if (files) {
                    reader.readAsDataURL(files[0]);
                }
            }
        },
        onUploaded: function (e) {
            Datos_Archivos_Ruta = e.request.response;
        },


        onFocusOut: function (data) {
            $("#txtRuta").dxTextBox({
                value: Datos_Archivos_Ruta,
            });

        },
    });

    // Archivo erp web
    $('#BtnRuta2').dxFileUploader({
        multiple: false,
        allowedFileExtensions: [".xls", ".xlsx"],
        uploadMode: "form",
        readyToUploadMessage: "Listo para subir",
        selectButtonText: "Elija archivo excel",
        uploadAbortedMessage: "Carga cancelada",
        uploadButtonText: "Subir",
        uploadedMessage: "Subido",
        uploadFailedMessage: "Subida fallida",
        labelText: "",
        invalidFileExtensionMessage: "El tipo de archivo no es permitido",
        onValueChanged: function (e) {
            var files = e.value;
            if (files.length > 0) {
                var reader = new FileReader();
                reader.onloadend = function () {
                    Datos_Archivos_Ruta = reader.result;
                }

                if (files) {
                    reader.readAsDataURL(files[0]);
                }
            }
        },
        onUploaded: function (e) {
            Datos_Archivos_Ruta = e.request.response;
        },
        onFocusOut: function (data) {
            $("#txtRuta").dxTextBox({
                value: Datos_Archivos_Ruta,
            });
        },
    });

    // Campo INACTIVO
    $("#txtRuta").dxTextBox({
        tabIndex: 4,
        visible: false,
        onValueChanged: function (data) {
            Datos_Archivos_Ruta = data.value;
        },
    });

    $("#invisibleGrid").dxDataGrid({});

    $("#BtnDescargar_Estructura").dxButton({
        tabIndex: 5,
        text: "Descargar",
        icon: "arrowdown",
        validationGroup: ValidarGestionArchivos,
        onClick: function (e) {
            // Tabla
            $("#txtTabla").dxSelectBox({}).dxValidator({
                validationGroup: ValidarGestionArchivos,
                validationRules: [{
                    type: "required",
                    message: "Es obligatorio seleccionar el maestro."
                }]
            });

            var result = e.validationGroup.validate();

            if (result.isValid) {
                if ($rootScope.Edicion > 1) {
                    SrvArchivos.Exportar(Datos_Archivos_tabla_afectar).then(function (resp) {
                        const columns = Object.keys(resp[0]).map(key => ({
                            dataField: key,
                            caption: key
                        }));

                        const grid = $("#invisibleGrid").dxDataGrid({
                            dataSource: resp,
                            columns: columns,
                            "export": {
                                enabled: true,
                                allowExportSelectedData: false,
                            },
                            onExporting: function (e) {
                                const workbook = new ExcelJS.Workbook();
                                const worksheet = workbook.addWorksheet(Datos_Archivos_tabla_afectar);

                                DevExpress.excelExporter.exportDataGrid({
                                    component: e.component,
                                    worksheet: worksheet,
                                    autoFilterEnabled: false
                                }).then(() => {

                                    worksheet.columns.forEach(column => {
                                        column.width = 20;
                                    });

                                    workbook.xlsx.writeBuffer().then(function (buffer) {
                                        saveAs(
                                            new Blob([buffer], { type: "application/octet-stream" }),
                                            Datos_Archivos_tabla_afectar + "_ArchivoInterfaz.xlsx"
                                        );
                                    });
                                });

                                e.cancel = true;
                            },
                            showBorders: true,
                            onToolbarPreparing: function (e) {
                                setTimeout(function () {
                                    const exportButton = e.toolbarOptions.items.find(item => item.name === "exportButton");
                                    if (exportButton.options.onClick) {
                                        exportButton.options.onClick();
                                    }
                                }, 500);
                            }
                        }).dxDataGrid("instance");
                    });
                } else {
                    var link_manual = document.getElementById("BtnDescargar_Estructura");

                    console.log(Datos_Archivos_tabla_afectar)


                    if (Datos_Archivos_tabla_afectar == "TblTerceros") {
                        link_manual.href = "../../EstructuraArchivos/EstructuraTerceros.xls";
                    } else if (Datos_Archivos_tabla_afectar == "TblProductos") {
                        link_manual.href = "../../EstructuraArchivos/EstructuraArchivoPlanoProductos.xls";
                    }
                    else if (Datos_Archivos_tabla_afectar == "TblComprobantes") {
                        link_manual.href = "../../EstructuraArchivos/Comprobantes.xls";
                    }
                    else if (Datos_Archivos_tabla_afectar == "TblPlanContablePCGA") {
                        link_manual.href = "../../EstructuraArchivos/EstructuraPlandeCuentasPCGA.xls";
                    }
                    else if (Datos_Archivos_tabla_afectar == "TblPlanContableNIIF") {
                        link_manual.href = "../../EstructuraArchivos/EstructuraPlandeCuentasNIIF.xls";
                    }
                    else if (Datos_Archivos_tabla_afectar == "TblEmpleados") {
                        link_manual.href = "../../EstructuraArchivos/EstructuraEmpleados.xls";
                    }
                    else if (Datos_Archivos_tabla_afectar == "TblConceptosNom") {
                        link_manual.href = "../../EstructuraArchivos/ConceptosNom.xls";
                    }

                    const ruta = link_manual.href;

                    const linkTemp = document.createElement("a");
                    linkTemp.href = ruta;
                    linkTemp.download = "";
                    linkTemp.target = "_blank";
                    document.body.appendChild(linkTemp);
                    linkTemp.click();
                    document.body.removeChild(linkTemp);
                }
            }
        }
    });

    // Botón Generar
    $("#BtnArchivos_Generar").dxButton({
        tabIndex: 5,
        text: "Generar",
        icon: "save",
        type: "default",
        validationGroup: ValidarGestionArchivos,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                {

                    if (Datos_Archivos_Actualizar == undefined) {
                        Datos_Archivos_Actualizar = false
                    }

                    if (Datos_Archivos_Ruta == "El tipo de archivo no es permitido") {
                        LoadSwalBasic('error', 'Notificación', 'No se puede realizar la importación, elija el archivo excel con la extensión correcta. ', 'btn btn-error', 'Aceptar');
                    } else {
                        SrvArchivos.Importar(Datos_Archivos_Actualizar, Datos_Archivos_tabla_afectar, Datos_Archivos_Ruta).then(function (data) {
                            //Respuesta de la importación del archivo
                            var datos = data.replaceAll("Nro", "<br> Nro");

                            datos = datos.replaceAll("Resultado de la importación", "<br>");
                            LoadSwalConfirm('success', 'Resultado de la importación', datos + '<br> <br>  <b> ¿Desea descargar el archivo?  ', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.Buscarerrores);
                        });
                    }
                }
            }
        }
    })

    $rootScope.Buscarerrores = function () {
        SrvArchivos.getfile().then(function (data) {
            LoadSwalBasic('success', 'Notificación', 'El archivo que se descargó contiene el resultado de la importación. ', 'btn btn-success', 'Aceptar');

            var ArchivoDescargado = datos_usuario[0].StrIdUsuario;

            var blob = new Blob([data]); var link = document.createElement('a'); link.href = window.URL.createObjectURL(blob); link.download = ArchivoDescargado + "Log.txt"; link.click();

            $('#BtnRuta1').dxFileUploader({ value: [] });
            $('#BtnRuta2').dxFileUploader({ value: [] });

        });
    }

});


var datos_operacion = ["Importar"];
var datos_formato = ["Excel (.xls"];


function Maestro_opciones() {
    var Maestro_opciones = [];

    if (sessionStorage.getItem("AplicacionCodigo") == "23") {
        Maestro_opciones = ["Terceros", "Productos", "PlanContable"];
    } else if (sessionStorage.getItem("AplicacionCodigo") == "24") {
        Maestro_opciones = ["Terceros", "Comprobantes", "PlanContable"];
    } else if (sessionStorage.getItem("AplicacionCodigo") == "25") {
        Maestro_opciones = ["Empleados", "Conceptos Nom"];
    } else if (sessionStorage.getItem("AplicacionCodigo") == "26") {
        Maestro_opciones = ["Terceros", "Productos", "PlanContable"];
    }

    return Maestro_opciones;
}



function Maestros_Tablas(Maestro_opciones) {

    var datos_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));

    switch (Maestro_opciones) {
        case "Terceros":
            Datos_Archivos_tabla_afectar = "TblTerceros"
            break;

        case "Productos":
            Datos_Archivos_tabla_afectar = "TblProductos"
            break;

        case "Empleados":
            Datos_Archivos_tabla_afectar = "TblEmpleados"
            break;

        case "Conceptos Nom":
            Datos_Archivos_tabla_afectar = "TblConceptosNom"
            break;

        case "Comprobantes":
            Datos_Archivos_tabla_afectar = "TblComprobantes"
            break;

        case "PlanContable":
            if (datos_usuario[0].IntModoCo == 0) {

                Datos_Archivos_tabla_afectar = "TblPlanContablePCGA"
            } else if (datos_usuario[0].IntModoCo == 1) {
                Datos_Archivos_tabla_afectar = "TblPlanContableNIIF"
            }
            break;

        default:
            if (Datos_Archivos_tabla_afectar == undefined)
                LoadSwalBasic('error', 'Notificación', 'Debe seleccionar el maestro. ', 'btn btn-error', 'Aceptar');
            break;
    }

}