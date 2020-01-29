

app.controller('DemoController', function DemoController($scope, $rootScope, $location, SrvComboTabla) {

	$('#lbltituloPagina').text("Maestro de Demos");
	$('#lblRutaPagina').text("Demo");


	$scope.Tabs = [
	{ id: "1", des: "Maestro de Unidades", pages: "../../../Views/Pages/General/ImpuestosUnidades/UnidadesConsulta.html" },
	{ id: "2", des: "Maestro de Productos", pages: "../../../Views/Pages/Administrativo/Productos/ProductosConsulta.html" }];


	//SrvComboTabla.ObtenerFiltro(
	//{
	//	Nombre: 'Terceros',
	//	urlapi: '/api/Terceros/Consultar?valida_permiso=false',
	//	ValidarVacio: true,
	//	index: 0,
	//	Campo_Seguridad: "IdSeguridad",
	//	LargoCodigo: 3,
	//	LargoTexto: 9
	//}
	//	).then(function (Datos) {
	//		$scope.CboUnidades = Datos;
	//		setTimeout(function () {
	//			$("#txt_filtro_Unidades").focus();
	//		}, 1000);
	//	});

	//$("#simple").dxTextBox({
	//	value: "",
	//	tabIndex: 1
	//});

	//$("#simple2").dxTextBox({
	//	value: "",
	//	tabIndex: 2
	//});

	//SrvComboTabla.ObtenerFiltro(
	//{
	//	Titulo: 'Unidades 2',
	//	Nombre: 'Empresas',
	//	urlapi: '/api/Empresas/Consultar?valida_permiso=false',
	//	ValidarVacio: true,
	//	index: 3,
	//	LargoCodigo: 3,
	//	LargoTexto: 9
	//}
	//	).then(function (Datos) {
	//		$scope.CboUnidades2 = Datos;
	//	});

	//$("#simple3").dxTextBox({
	//	value: "",
	//	tabIndex: 4,
	//	onValueChanged: function (data) {
	//		validarcampoRequerido(data, "Debe seleccionar la unidad");
	//	}
	//});


	//var validarcampoRequerido = function (params, mensaje) {

	//	if (params.value === "" || params.value === undefined) {
	//		params.component.option({
	//			validationError: { message: mensaje },
	//			isValid: false
	//		});
	//		return;
	//	}
	//	params.component.option("isValid", true);
	//}

	//Formulario que envia datos al servidor luego de validar campos requeridos
	//$("#frmDemo").on("submit", function (e) {
	//	alert("Formulario enviado");
	//	e.preventDefault();
	//});
	//Botoón guardar
	$("#Guardar").dxButton({
		tabIndex: 7,
		text: "Guardar",
		type: "default",
		//useSubmitBehavior: true
		onClick: function (e) {

			$scope.add();
		}
	});


	$scope.add = function () {
		$(".nav-link.border-left-0.ng-binding.active").removeClass("active");
		$(".tab-pane.p-0.ng-scope.active").removeClass("active");
		$scope.Tabs.push({ id: "3", des: "Maestro de Productos", pages: "../../../Views/Pages/Administrativo/Documentos/DocumentosGestion.html" });
		$scope.$digest();		
	}


	$scope.CerrarTab = function (data) {
		alert(data);
		$scope.$digest();
	};

	$scope.addItem = function (item) {
		$scope.Tabs.push(item);
		$scope.$digest();
	}

	$scope.removeItem = function (index) {
		$scope.Tabs.splice(index, 1);
		$scope.$digest();
	}



});




//********************************
/*
        <html>
<head>
    <script src="https://ajax.googleapis.com/ajax/libs/angularjs/1.3.8/angular.min.js">
    </script>
    <style>
        h3 {
            margin: 10px 0;
        }

        ul {
            display: inline;
            list-style-type: none;
            padding: 0;
        }
    </style>

   
    <script src="index.js"></script>
    <script src="vista1.js"></script>
    <script src="Vista2.js"></script>
</head>
<body style="font:17px Consolas;">

    <!--THE VIEW.-->
    <div ng-app="myApp"
         ng-init="list=[
               
               ]"
         ng-controller="myController">

        <div style="float:left;padding:10px;margin:0 auto;">

            <h3>Books & Prices</h3>



            <!-- LOOP.-->
            <div ng-repeat="a in list">
                <div ng-include="a.name">
                    <p>Prueba</p>
                </div>
            </div>
        </div>

        <div style="float:left;margin:30px;">
            <input type="text" ng-model="name" placeholder="Enter the Book" /> -
            <input type="text" ng-model="price" placeholder="Enter a Price" />

            <p><button ng-click="add()">Add the Book</button></p>
        </div>
    </div>


    <script>
        var myApp = angular.module('myApp', []);
        myApp.controller('myController', ['$scope', function ($book) {

            $book.add = function () {
                if (angular.isDefined($book.name) && $book.name != '' && $book.price != '') {
                    // ADD A NEW ELEMENT.
                    $book.list.push({ name: $book.name, price: $book.price });

                    // CLEAR THE FIELDS.
                    $book.name = '';
                    $book.price = '';
                }
            }
        }]
        );
    </script>
</body>

</html>
*/