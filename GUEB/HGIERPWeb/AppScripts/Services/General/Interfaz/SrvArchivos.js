app.config(function ($httpProvider) {
    $httpProvider.interceptors.push(myInterceptorToken);
})


app.service('SrvArchivos', function ($http, $location, $q) {


});