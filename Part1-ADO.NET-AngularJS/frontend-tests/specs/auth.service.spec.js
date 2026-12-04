describe('AuthService', function () {
    var AuthService, $httpBackend;

    beforeEach(module('schoolApp', 'templates'));

    beforeEach(inject(function (_AuthService_, _$httpBackend_) {
        AuthService = _AuthService_;
        $httpBackend = _$httpBackend_;
        clearSession();
    }));

    afterEach(function () {
        $httpBackend.verifyNoOutstandingExpectation();
        $httpBackend.verifyNoOutstandingRequest();
        clearSession();
    });

    it('stores the JWT and role after a successful login', function () {
        // Arrange
        $httpBackend.expectPOST('/api/ado/auth/login', { email: 'teacher@school.com', password: 'Teacher@123' })
            .respond(200, {
                token: 'jwt-abc', name: 'Asha', email: 'teacher@school.com', role: 'Teacher',
                expiresAt: new Date(Date.now() + 3600000).toISOString()
            });

        // Act
        AuthService.login('teacher@school.com', 'Teacher@123');
        $httpBackend.flush();

        // Assert
        expect(AuthService.getToken()).toBe('jwt-abc');
        expect(AuthService.isLoggedIn()).toBe(true);
        expect(AuthService.isTeacher()).toBe(true);
    });

    it('rejects with the server message and stores nothing when login fails', function () {
        var error;
        $httpBackend.expectPOST('/api/ado/auth/login').respond(401, { message: 'Invalid email or password.' });

        AuthService.login('x@school.com', 'wrong').catch(function (msg) { error = msg; });
        $httpBackend.flush();

        expect(error).toBe('Invalid email or password.');
        expect(AuthService.getToken()).toBeNull();
        expect(AuthService.isLoggedIn()).toBe(false);
    });

    it('uses a fallback message when the server is unreachable', function () {
        var error;
        $httpBackend.expectPOST('/api/ado/auth/login').respond(-1);   // network failure

        AuthService.login('a@b.com', 'x').catch(function (msg) { error = msg; });
        $httpBackend.flush();

        expect(error).toBe('Login failed. Please try again.');
    });

    it('reports a Student as not a Teacher', function () {
        loginAs('Student');
        expect(AuthService.getRole()).toBe('Student');
        expect(AuthService.isTeacher()).toBe(false);
    });

    it('treats an expired token as logged out', function () {
        window.localStorage.setItem(SESSION_KEY, JSON.stringify({
            token: 'old', role: 'Teacher', expiresAt: new Date(Date.now() - 1000).toISOString()
        }));
        expect(AuthService.isLoggedIn()).toBe(false);
    });

    it('clears the session on logout', function () {
        loginAs('Teacher');
        AuthService.logout();
        expect(AuthService.getToken()).toBeNull();
    });
});
