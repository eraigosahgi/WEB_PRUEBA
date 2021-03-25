var AppSrvEmpleadosContratos = angular.module('AppSrvEmpleadosContratos', ['dx'])
.config(function ($httpProvider) {
    $httpProvider.interceptors.push(myInterceptorToken);
})
.service('SrvEmpleadosContratos', function ($http, $location, $q) {

    //Obtener todo
    this.Obtener = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/EmpleadosContratos/Consultar').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //ObtenerEmpleado
    this.ObtenerPorEmpleado = function (empleado) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/EmpleadosContratos/ConsultarEmpleado?empleado=' + empleado).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }
 

    //Obtener todo
    //this.ObtenerSinPermiso = function () {
    //    return $http.get(sessionStorage.getItem("RutaServicios") + '/api/EmpleadosContratos/Consultar?valida_permiso=false').then(function (response) {
    //        return response.data;
    //    }, function (response) {
    //        ErrorGeneral(response.data);
    //        return $q.reject(response.data);
    //    });
    //}

    ////Insertar registro
    //this.Guardar = function (datos) {
    //    return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/EmpleadosContratos/Insertar/', data: datos, method: 'Post' }).then(function (response) {
    //        //DevExpress.ui.notify("EmpleadosContratos Creada con exito", 'success', 3000);
    //        return response.data;
    //    }, function (response) {
    //        ErrorGeneral(response.data);
    //        return $q.reject(response.data);
    //    });
    //}

    ////Actualizar registro
    //this.Editar = function (data, Banco) {
    //    return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/EmpleadosContratos/Actualizar?StrIdBanco=' + Banco, data: data, method: 'Put' }).then(function (response) {
    //        return response.data;
    //    }, function (response) {
    //        ErrorGeneral(response.data);
    //        return $q.reject(response.data);
    //    });
    //}

    ////Eliminar registro
    //this.Eliminar = function (data) {
    //    return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/EmpleadosContratos/Eliminar?StrIdBanco=' + data, method: 'DELETE' }).then(function (response) {
    //        //DevExpress.ui.notify("EmpleadosContratos Eliminada con exito", 'success', 3000);
    //        return response.data;
    //    }, function (response) {
    //        ErrorGeneral(response.data);
    //        return $q.reject(response.data);
    //    });
    //}

});