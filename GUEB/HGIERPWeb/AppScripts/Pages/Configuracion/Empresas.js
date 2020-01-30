
DevExpress.localization.locale(navigator.language);

var Empresas = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoProductoGlobal;

Empresas_Storage = [];
AlmacenEmpresas = new DevExpress.data.ArrayStore({
	key: "IntIdEmpresa",
	data: Empresas_Storage
});


var Datos_IntIdEmpresa,
	Datos_StrEmpresa,
	Datos_StrEAN,
	Datos_StrFax,
	Datos_StrMail,
	Datos_StrNit,
	Datos_StrSerialCloudServices,
	Datos_StrSerialFacturaE,
	Datos_StrTelefono,
	Datos_StrWeb,
	Proceso = "Nuevo";

app.controller('ConsultaEmpresasController', function ConsultaEmpresasController($scope, $rootScope, $location, SrvEmpresas) {

	//Se definen titulos para la pagina y su ubicación
	$('#lbltituloPagina').text("Maestro de Empresas");
	$('#lblRutaPagina').text("Empresas");

	obtener();

	function obtener() {
		Empresas_Storage = [];
		AlmacenEmpresas = new DevExpress.data.ArrayStore({
			key: "IntIdEmpresa",
			data: Empresas_Storage
		});

		SrvEmpresas.Obtener().then(function (response) {
			$rootScope.consultarEmpresas(response);
		});
	}
	

});