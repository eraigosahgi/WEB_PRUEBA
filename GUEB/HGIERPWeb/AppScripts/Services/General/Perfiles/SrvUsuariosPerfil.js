app.config(function ($httpProvider) {
    $httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvUsuariosPerfil', function ($http, $location, $q) {

    //Obtener todos los UsuariosPerfil
    this.Obtener = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/UsuariosPerfil/Consultar').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }


    this.ObtenerPerfil = function (codigo) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/UsuariosPerfil/ConsultarPerfil?codigo=' + codigo).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.ObtenerUsuario = function (codigo) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/UsuariosPerfil/ConsultarUsuario?codigo=' + codigo).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }


    this.ObtenerPerfilAdmin = function (codigo) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/UsuariosPerfil/ConsultarPerfilAdmin?codigo=' + codigo).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }


    //Guardar Usuario
    this.Guardar = function (datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/UsuariosPerfil/Insertar/', data: datos, method: 'Post' }).then(function (response) {
            //DevExpress.ui.notify("Producto Creado con exito", 'success', 3000);
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }


    //Guardar Perfil
    this.GuardarPerfil = function (datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/UsuariosPerfil/InsertarPerfil/', data: datos, method: 'Post' }).then(function (response) {
            //DevExpress.ui.notify("Producto Creado con exito", 'success', 3000);
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Editar  UsuariosPerfil
    this.Editar = function (IdSeguridad, datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/UsuariosPerfil/Actualizar?IdSeguridad=' + IdSeguridad, data: datos, method: 'Put' }).then(function (response) {
            //DevExpress.ui.notify("Producto Actualizado con exito", 'success', 3000);
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Eliminar UsuariosPerfil
    this.Eliminar = function (identificacion) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/UsuariosPerfil/Eliminar?identificacion=' + identificacion, method: 'DELETE' }).then(function (response) {
            //DevExpress.ui.notify("Producto Eliminado con exito", 'success', 3000);
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }



});