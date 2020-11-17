
app.config(function ($httpProvider) {
    $httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvGrupos', function ($http, $location, $q) {

    //Obtener todos los Grupos
    this.Obtener = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Grupos/Consultar').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Obtener todos los Grupos de Productos sin permisos
    this.ObtenerSinPermiso = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Grupos/Consultar?valida_permiso=false').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Guardar Grupo
    this.Guardar = function (datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Grupos/Insertar/', data: datos, method: 'Post' }).then(function (response) {
            //DevExpress.ui.notify("Producto Creado con exito", 'success', 3000);
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Editar Grupos
    this.Editar = function (datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Grupos/Actualizar', data: datos, method: 'Put' }).then(function (response) {
            //DevExpress.ui.notify("Producto Actualizado con exito", 'success', 3000);
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Eliminar Grupos
    this.Eliminar = function (datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Grupos/Eliminar?codigo_producto=' + datos, method: 'DELETE' }).then(function (response) {
            //DevExpress.ui.notify("Producto Eliminado con exito", 'success', 3000);
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

});







