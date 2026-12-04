(function () {
    'use strict';

    /**
     * AuthService - talks to /api/auth and keeps the JWT + user info in localStorage.
     */
    angular.module('schoolApp').factory('AuthService', ['$http', '$q', '$window', 'API_BASE',
        function ($http, $q, $window, API_BASE) {
            var KEY = 'schoolPortal.part1.session';

            function readSession() {
                try {
                    return JSON.parse($window.localStorage.getItem(KEY)) || null;
                } catch (e) {
                    return null;
                }
            }

            function saveSession(data) {
                $window.localStorage.setItem(KEY, JSON.stringify({
                    token: data.token,
                    name: data.name,
                    email: data.email,
                    role: data.role,
                    expiresAt: data.expiresAt
                }));
            }

            function errorMessage(response, fallback) {
                return (response && response.data && response.data.message) || fallback;
            }

            return {
                login: function (email, password) {
                    return $http.post(API_BASE + '/auth/login', { email: email, password: password })
                        .then(function (response) {
                            saveSession(response.data);
                            return response.data;
                        }, function (response) {
                            return $q.reject(errorMessage(response, 'Login failed. Please try again.'));
                        });
                },

                register: function (account) {
                    return $http.post(API_BASE + '/auth/register', account)
                        .then(function (response) {
                            return response.data;
                        }, function (response) {
                            return $q.reject(errorMessage(response, 'Registration failed. Please try again.'));
                        });
                },

                logout: function () {
                    $window.localStorage.removeItem(KEY);
                },

                getToken: function () {
                    var s = readSession();
                    return s ? s.token : null;
                },

                getUser: function () {
                    return readSession();
                },

                getRole: function () {
                    var s = readSession();
                    return s ? s.role : null;
                },

                isLoggedIn: function () {
                    var s = readSession();
                    if (!s || !s.token) { return false; }
                    if (s.expiresAt && new Date(s.expiresAt) <= new Date()) { return false; }
                    return true;
                },

                isTeacher: function () {
                    return this.getRole() === 'Teacher';
                }
            };
        }]);
})();
