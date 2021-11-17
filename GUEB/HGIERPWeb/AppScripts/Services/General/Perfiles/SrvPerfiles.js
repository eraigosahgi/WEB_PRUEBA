app.config(function ($httpProvider) {
    $httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvPerfiles', function ($http, $location, $q) {

    //Obtener todos los Perfiles
    this.Obtener = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Perfiles/Consultar').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Ontener todos los Perfiles sin permisos
    this.ObtenerSinPermiso = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Perfiles/Consultar?valida_permiso=false').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Guardar Clase
    this.Guardar = function (datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Perfiles/Insertar/', data: datos, method: 'Post' }).then(function (response) {
            //DevExpress.ui.notify("Producto Creado con exito", 'success', 3000);
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Editar  Perfiles
    this.Editar = function (datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Perfiles/Actualizar/', data: datos, method: 'Put' }).then(function (response) {
            //DevExpress.ui.notify("Producto Actualizado con exito", 'success', 3000);
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Eliminar Perfiles
    this.Eliminar = function (codigo_perfil) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Perfiles/Eliminar?codigo_perfil=' + codigo_perfil, method: 'DELETE' }).then(function (response) {
            //DevExpress.ui.notify("Producto Eliminado con exito", 'success', 3000);
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

});

