(function () {
    'use strict';

    /**
     * CourseService - all calls to /api/courses go through here.
     * Failures are turned into a readable message string.
     */
    angular.module('schoolApp').factory('CourseService', ['$http', '$q', 'API_BASE',
        function ($http, $q, API_BASE) {
            var url = API_BASE + '/courses';

            function data(response) {
                return response.data;
            }

            function fail(response) {
                var message;
                if (response.status === 403) {
                    message = 'You do not have permission to do that.';
                } else if (response.status === 404) {
                    message = 'That course no longer exists.';
                } else if (response.data && response.data.message) {
                    message = response.data.message;
                } else {
                    message = 'Something went wrong. Please try again.';
                }
                return $q.reject(message);
            }

            return {
                getAll: function () { return $http.get(url).then(data, fail); },
                getById: function (id) { return $http.get(url + '/' + id).then(data, fail); },
                create: function (course) { return $http.post(url, course).then(data, fail); },
                update: function (id, course) { return $http.put(url + '/' + id, course).then(data, fail); },
                remove: function (id) { return $http.delete(url + '/' + id).then(data, fail); }
            };
        }]);
})();
