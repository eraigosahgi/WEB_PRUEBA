app.config(function ($httpProvider) {
    $httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvPlantillasReportes', function ($http, $location, $q) {

    //Obtener todos los Reportes
    this.ObtenerPlantillaReportes = function (reporte) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/PlantillaReportes/ConsultarReportesPlantillas?reporte=' + reporte).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.ObtenerPlantillaVisor = function (reporte) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/PlantillaReportes/ConsultarReportesPVisor?reporte=' + reporte).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }


    this.ConsultarCamposPlantilla = function (reporte, plantilla_usuario) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/PlantillaReportes/Storage?reporte=' + reporte + '&plantilla_usuario=' + plantilla_usuario).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.ConsultarCamposPlantilla = function (reporte, plantilla_usuario, tipo,visor_reporte) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/PlantillaReportes/Storage?reporte=' + reporte + '&plantilla_usuario=' + plantilla_usuario + '&tipo=' + tipo +'&visor='+visor_reporte).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Guardar Clase
    this.Guardar = function (datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/PlantillaReportes/GuardarReportesPlantillas/', data: datos, method: 'Post' }).then(function (response) {
            //DevExpress.ui.notify("Producto Creado con exito", 'success', 3000);
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Editar  Reportes
    this.Editar = function (datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Reportes/Actualizar/', data: datos, method: 'Put' }).then(function (response) {
            //DevExpress.ui.notify("Producto Actualizado con exito", 'success', 3000);
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Eliminar Reportes
    this.Eliminar = function (codigo) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/PlantillaReportes/EliminarReportesPlantillas?codigo=' + codigo, method: 'DELETE' }).then(function (response) {
            //DevExpress.ui.notify("Producto Eliminado con exito", 'success', 3000);
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }


    //Guardar Clase
    this.CopiarPlantilla = function (reporte, plantilla_usuario, usuario) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/PlantillaReportes/CopiarPlantilla?reporte=' + reporte + '&plantilla_usuario=' + plantilla_usuario + '&usuario=' + usuario, method: 'Post' }).then(function (response) {
            //DevExpress.ui.notify("Producto Creado con exito", 'success', 3000);
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

});

