var mensaje_sin_conexion_internet = "Sin conexión a Internet. Por favor verifique su conexión e inténtelo nuevamente.";

var imagen_de_carga = true;
var Interceptor = function ($q) {
	return {
		//Inicia Proceso
		request: function (config) {
			config.headers = config.headers || {};
			//if ($localStorage.token) {
			//config.headers["Unidad"]="123456";
			if (imagen_de_carga) {
				$('#wait').show();
			}
			return config;
		},
		//Termina correctamente
		response: function (result) {
			imagen_de_carga = true;
			$('#wait').hide();
			return result;
		},
		responseError: function (rejection) {

			if (!navigator.onLine)
				rejection.data = mensaje_sin_conexion_internet;

			imagen_de_carga = true;
			$('#wait').hide();
			return $q.reject(rejection);
		}
	}
}

var myInterceptorToken = function ($q) {
	return {
		//Inicia Proceso
		request: function (config) {

			if (imagen_de_carga) {
				$('#wait').show();
			}

			//selecciona token
			var token = "";

			if (sessionStorage.getItem("Token_add")) {
				token = sessionStorage.getItem("Token_add")
			} else {
				token = sessionStorage.getItem("Token")
			}

			//Se anexa codigo para la administracion del token.
			config.headers = config.headers || {};
			//if ($localStorage.token) {
			config.headers.Authorization = 'Bearer ' + token;
			//}

			return config;
		},
		//Termina correctamente
		response: function (result) {
			imagen_de_carga = true;
			$('#wait').hide();

			if (result == undefined) {
			} else {
				//Se anexa codigo para la administracion del token.
				if (result.status === 401 || result.status === 403) {
					//$location.path('/signin');
				}
				return result;
			}

		},
		//Error en el proceso
		responseError: function (rejection) {
			imagen_de_carga = true;
			$('#wait').hide();

			if (!navigator.onLine) {
				rejection.data = mensaje_sin_conexion_internet;
				return $q.reject(rejection);
			}

			if (rejection.data == undefined || rejection.data == null || rejection.data == "") {
				var mensaje_desconexion = "No fue posible establecer conexión con el sitio " + sessionStorage.getItem("RutaServicios") + ".<br>Esto puede deberse a un problema con el servidor o con su conexión a Internet.<br>Por favor, intente nuevamente o verifique la conexión.";

				if (rejection.data == "")
					sesionexpiro(mensaje_desconexion);
				else
					rejection.data = mensaje_desconexion;

				return $q.reject(rejection);
			} else {
				if (rejection.data.ExceptionMessage == "No se encontraron los datos de autenticación en la sesión; ingrese nuevamente.") {
					sesionexpiro("No se encontraron los datos de autenticación en la sesión; por favor ingrese nuevamente.");
				}
				if (rejection.data == "Se ha iniciado sesión desde otra ubicación.") {
					sesionexpiro("Se ha iniciado sesión desde otra ubicación, por favor ingrese nuevamente.");
				}
				if (rejection.statusText == "Invalid token") {
					rejection.data = rejection.statusText;
				}

				if (rejection.data == "Otro usuario lo ha desconectado") {
					sesionexpiro("Otro usuario lo ha desconectado.");
				}
			}
			return $q.reject(rejection);
		}
	};
};


var Interceptor2 = function ($q) {
	return {
		//Inicia Proceso
		request: function (config) {
			config.headers = config.headers || {};
			return config;
		},
		//Termina correctamente
		response: function (result) {
			return result;
		},
		responseError: function (rejection) {

			if (!navigator.onLine)
				rejection.data = mensaje_sin_conexion_internet;

			return $q.reject(rejection);
		}
	}
}
