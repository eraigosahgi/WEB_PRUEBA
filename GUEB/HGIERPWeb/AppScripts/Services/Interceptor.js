var Interceptor = function ($q) {
	return {
		//Inicia Proceso
		request: function (config) {
			//$('#wait').hide();
			return config;
		},
		//Termina correctamente
		response: function (result) {
			//$('#wait').hide();
			return result;
		}
	}
}