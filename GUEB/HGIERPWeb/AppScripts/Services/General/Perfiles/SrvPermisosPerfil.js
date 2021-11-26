app.config(function ($httpProvider) {
    $httpProvider.interceptors.push(myInterceptorToken);
})

app.service('SrvPermisosPerfil', function ($http, $location, $q) {






});