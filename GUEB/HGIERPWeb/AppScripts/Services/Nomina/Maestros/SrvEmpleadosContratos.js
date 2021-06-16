var AppSrvEmpleadosContratos = angular.module('AppSrvEmpleadosContratos', ['dx'])
.config(function ($httpProvider) {
    $httpProvider.interceptors.push(myInterceptorToken);
})
.service('SrvEmpleadosContratos', function ($http, $location, $q) {

    //Obtener todo
    this.Obtener = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/EmpleadosContratos/Consultar?valida_permiso=false').then(function (response) {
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


    //ConsultarPorCodigo
    this.ObtenerPorCodigo = function (codigo_Contrato, empleado) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Contratos/ConsultarPorCodigo?codigo_Contrato=' + codigo_Contrato + '&empleado=' + empleado).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }



    //Insertar un nuevo contrato
    this.Guardar = function (datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/EmpleadosContratos/Insertar', data: datos, method: 'Post' }).then(function (response) {
            //DevExpress.ui.notify("Producto Creado con exito", 'success', 3000);
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }


    //Editar  EmpleadosContratos
    this.Editar = function (codigo_contrato, datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/EmpleadosContratos/Actualizar?codigo_contrato=' + codigo_contrato, data: datos, method: 'Put' }).then(function (response) {
            //DevExpress.ui.notify("Producto Actualizado con exito", 'success', 3000);
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Eliminar EmpleadosContratos
    this.Eliminar = function (codigo_contrato, empleado) {
        return $http({
            url: sessionStorage.getItem("RutaServicios") + '/api/EmpleadosContratos/Eliminar?codigo_contrato=' + codigo_contrato + '&empleado=' + empleado, method: 'DELETE'
        }).then(function (response) {
            //DevExpress.ui.notify("Producto Eliminado con exito", 'success', 3000);
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }





});