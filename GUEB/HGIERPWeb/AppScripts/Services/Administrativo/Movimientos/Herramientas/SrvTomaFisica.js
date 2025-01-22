app.config(function ($httpProvider) {
    $httpProvider.interceptors.push(myInterceptorToken);
})
.service('SrvTomaFisica', function ($http, $location, $q) {

    //Obtener todos la información de Toma fisica sin permiso
    this.ObtenerSinPermiso = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/TomaFisica/Consultar?valida_permiso=false').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Obtener la bodega
    this.ObtenerBodega = function ( codigo_bodega, anyo, periodo) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/TomaFisica/ConsultarBodega?codigo_bodega=' + codigo_bodega + '&anyo=' + anyo + '&periodo=' + periodo).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Insertar registro
    this.Guardar = function (datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/TomaFisica/Insertar/', data: datos, method: 'Post' }).then(function (response) {
            //DevExpress.ui.notify("Bancos Creada con exito", 'success', 3000);
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Actualizar registro
    this.Editar = function (datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/TomaFisica/Actualizar', data: datos, method: 'Put' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Eliminar Individual

    this.Eliminar = function (IdSeguridad) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/TomaFisica/Eliminacion_Individual?IdSeguridad=' + IdSeguridad, method: 'DELETE' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }


    //Eliminar información completa
    this.EliminarInfo = function (codigo_bodega, anyo, periodo) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/TomaFisica/Eliminar?codigo_bodega=' + codigo_bodega + '&anyo=' + anyo + '&periodo=' + periodo, method: 'DELETE' }).then(function (response) {
            //DevExpress.ui.notify("Bancos Eliminada con exito", 'success', 3000);
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }


    //Importar
    this.ImportarArchivos = function (tabla, transaccion, documento, bodega, ruta_archivo) {
        var datos = {
            tabla: tabla,
            transaccion: transaccion,
            documento: documento,
            bodega: bodega,
            ruta_archivo: ruta_archivo,
        }
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/TomaFisica/Importar', data: datos, method: 'Post' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Generar Diferencias Fisico
    this.DiferenciasFisico = function (PDiferencias, PSoloFisico1) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/TomaFisica/DiferenciasFisico?PDiferencias=' + PDiferencias + '&PSoloFisico1=' + PSoloFisico1, method: 'Put' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

});