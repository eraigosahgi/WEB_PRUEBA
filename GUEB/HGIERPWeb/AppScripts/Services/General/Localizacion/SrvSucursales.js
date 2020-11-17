
app.config(function ($httpProvider) {
    $httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvSucursales', function ($http, $location, $q) {

    //Obtener todos los Sucursales
    this.Obtener = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Sucursales/Consultar').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Ontener todos los Sucursales sin permisos
    this.ObtenerSinPermiso = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Sucursales/Consultar?valida_permiso=false').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Guardar Sucursales
    this.Guardar = function (datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Sucursales/Insertar/', data: datos, method: 'Post' }).then(function (response) {
            //DevExpress.ui.notify("Producto Creado con exito", 'success', 3000);
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Editar  Sucursales
    this.Editar = function (datos, codigo) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Sucursales/Actualizar?codigo='+ codigo, data: datos, method: 'Put' }).then(function (response) {
            //DevExpress.ui.notify("Producto Actualizado con exito", 'success', 3000);
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Eliminar Sucursales
    this.Eliminar = function (codigo) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Sucursales/Eliminar?codigo=' + codigo, method: 'DELETE' }).then(function (response) {
            //DevExpress.ui.notify("Producto Eliminado con exito", 'success', 3000);
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

});


























































