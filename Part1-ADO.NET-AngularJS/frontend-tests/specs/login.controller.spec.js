describe('LoginController', function () {
    var $controller, $httpBackend, $location, vm;

    beforeEach(module('schoolApp', 'templates'));

    beforeEach(inject(function (_$controller_, _$httpBackend_, _$location_) {
        $controller = _$controller_;
        $httpBackend = _$httpBackend_;
        $location = _$location_;
        clearSession();
        vm = $controller('LoginController');
    }));

    afterEach(function () {
        $httpBackend.verifyNoOutstandingExpectation();
        $httpBackend.verifyNoOutstandingRequest();
        clearSession();
    });

    it('goes to the courses page after a successful login', function () {
        $httpBackend.expectPOST('/api/ado/auth/login').respond(200, {
            token: 'jwt', name: 'Ravi', email: 'student@school.com', role: 'Student',
            expiresAt: new Date(Date.now() + 3600000).toISOString()
        });

        vm.credentials = { email: 'student@school.com', password: 'Student@123' };
        vm.login();
        $httpBackend.flush();

        expect(vm.error).toBeNull();
        expect(vm.busy).toBe(false);
        expect($location.path()).toBe('/courses');
    });

    it('shows the error message and stays on the page when login fails', function () {
        $httpBackend.expectPOST('/api/ado/auth/login').respond(401, { message: 'Invalid email or password.' });

        vm.credentials = { email: 'student@school.com', password: 'nope' };
        vm.login();
        $httpBackend.flush();

        expect(vm.error).toBe('Invalid email or password.');
        expect(vm.busy).toBe(false);
        expect($location.path()).not.toBe('/courses');
    });
});
