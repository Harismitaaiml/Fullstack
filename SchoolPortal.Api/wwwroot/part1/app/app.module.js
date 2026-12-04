(function () {
    'use strict';

    angular.module('schoolApp', ['ngRoute'])

        .constant('API_BASE', '/api/ado')   // Part 1 uses the ADO.NET endpoints of the shared API

        .config(['$routeProvider', '$httpProvider', function ($routeProvider, $httpProvider) {
            $routeProvider
                .when('/login', { templateUrl: 'views/login.html', controller: 'LoginController', controllerAs: 'vm' })
                .when('/register', { templateUrl: 'views/register.html', controller: 'RegisterController', controllerAs: 'vm' })
                .when('/courses', { templateUrl: 'views/courses.html', controller: 'CoursesController', controllerAs: 'vm', requiresLogin: true })
                .otherwise({ redirectTo: '/courses' });

            // Attach the JWT to every API call.
            $httpProvider.interceptors.push('authInterceptor');
        }])

        // Send anonymous users to the login page.
        .run(['$rootScope', '$location', 'AuthService', function ($rootScope, $location, AuthService) {
            $rootScope.$on('$routeChangeStart', function (event, next) {
                if (next && next.$$route && next.$$route.requiresLogin && !AuthService.isLoggedIn()) {
                    $location.path('/login');
                }
            });
        }]);
})();
