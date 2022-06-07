app.config(function ($httpProvider) {
    $httpProvider.interceptors.push(myInterceptorToken);
})

app.service('SrvLiquidacionNom', function ($http, $location, $q) {

    //Obtener todo
    this.Obtener = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/LiquidacionNom/Consultar?valida_permiso=false').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //ObtenerEmpleado
    this.ObtenerPorEmpleado = function (txt_hgi_NominaEmpleado, anyo, periodo) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/LiquidacionNom/ConsultarEmpleados?empleado=' + txt_hgi_NominaEmpleado + '&anyo=' + anyo + '&periodo=' + periodo).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }


    this.ObtenerEmpleado = function (txt_hgi_NominaEmpleado, anyo, periodo) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/LiquidacionNom/ConsultarEmpleado?codigo_empleado=' + txt_hgi_NominaEmpleado + '&anyo=' + anyo + '&periodo=' + periodo).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);

            if (response.data == "El empleado que seleccionó no tiene información.") {

                Set_Concepto("");
            } 

            return $q.reject(response.data);
        });
    }

    //ObtenerNeto
    this.ObtenerNeto = function (empleado, anyo, periodo) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/LiquidacionNom/ConsultarNeto?empleado=' + empleado + '&anyo=' + anyo + '&periodo=' + periodo).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

});