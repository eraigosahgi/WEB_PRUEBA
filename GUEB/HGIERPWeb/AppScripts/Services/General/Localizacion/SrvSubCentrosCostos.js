
app.config(function ($httpProvider) {
    $httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvSubCentrosCostos', function ($http, $location, $q) {

    //Obtener todos los SubCentrosCostos
    this.Obtener = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/SubCentrosCostos/Consultar').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Ontener todos los SubCentrosCostos sin permisos
    this.ObtenerSinPermiso = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/SubCentrosCostos/Consultar?valida_permiso=false').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Consultar por código
    this.ObtenerPorCodigo = function (codigo_objeto) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/SubCentrosCostos/ConsultarPorCodigo?codigo_objeto=' + codigo_objeto + '&valida_permiso=false').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }



    //Guardar Clase
    this.Guardar = function (datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/SubCentrosCostos/Insertar/', data: datos, method: 'Post' }).then(function (response) {
            //DevExpress.ui.notify("Producto Creado con exito", 'success', 3000);
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Editar  SubCentrosCostos
    this.Editar = function (datos, codigo) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/SubCentrosCostos/Actualizar?codigo=' + codigo, data: datos, method: 'Put' }).then(function (response) {
            //DevExpress.ui.notify("Producto Actualizado con exito", 'success', 3000);
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Eliminar SubCentrosCostos
    this.Eliminar = function (codigo) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/SubCentrosCostos/Eliminar?codigo=' + codigo, method: 'DELETE' }).then(function (response) {
            //DevExpress.ui.notify("Producto Eliminado con exito", 'success', 3000);
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

});

