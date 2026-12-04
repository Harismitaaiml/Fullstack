describe('authInterceptor', function () {
    var $http, $httpBackend, $location;

    beforeEach(module('schoolApp', 'templates'));

    beforeEach(inject(function (_$http_, _$httpBackend_, _$location_) {
        $http = _$http_;
        $httpBackend = _$httpBackend_;
        $location = _$location_;
    }));

    afterEach(function () {
        $httpBackend.verifyNoOutstandingExpectation();
        $httpBackend.verifyNoOutstandingRequest();
        clearSession();
    });

    it('does not add an Authorization header when nobody is logged in', function () {
        clearSession();
        $httpBackend.expectGET('/api/ado/courses', function (headers) {
            return headers.Authorization === undefined;
        }).respond(200, []);

        $http.get('/api/ado/courses');
        $httpBackend.flush();
    });

    it('logs out and redirects to /login when the API answers 401', function () {
        loginAs('Student');
        $httpBackend.expectGET('/api/ado/courses').respond(401);

        $http.get('/api/ado/courses').catch(angular.noop);
        $httpBackend.flush();

        expect(window.localStorage.getItem(SESSION_KEY)).toBeNull();
        expect($location.path()).toBe('/login');
    });
});
