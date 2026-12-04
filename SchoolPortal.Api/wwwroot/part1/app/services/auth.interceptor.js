(function () {
    'use strict';

    /**
     * HTTP interceptor:
     *  - request: adds "Authorization: Bearer <token>" to every call
     *  - responseError: on 401 (token missing/expired) logs out and goes to the login page
     */
    angular.module('schoolApp').factory('authInterceptor', ['$q', '$injector', '$window',
        function ($q, $injector, $window) {
            var KEY = 'schoolPortal.part1.session';

            return {
                request: function (config) {
                    var raw = $window.localStorage.getItem(KEY);
                    var session = null;
                    try { session = raw ? JSON.parse(raw) : null; } catch (e) { session = null; }

                    if (session && session.token) {
                        config.headers = config.headers || {};
                        config.headers.Authorization = 'Bearer ' + session.token;
                    }
                    return config;
                },

                responseError: function (rejection) {
                    var isLoginCall = rejection.config && rejection.config.url &&
                        rejection.config.url.indexOf('/auth/login') !== -1;

                    if (rejection.status === 401 && !isLoginCall) {
                        $window.localStorage.removeItem(KEY);
                        // $injector avoids a circular dependency ($location -> $http -> interceptor)
                        $injector.get('$location').path('/login');
                    }
                    return $q.reject(rejection);
                }
            };
        }]);
})();
