// Karma = the test runner. It opens Chrome (headless), loads AngularJS, the app
// and the Jasmine specs, runs them, and prints the results.

var fs = require('fs');
var web = '../../SchoolPortal.Api/wwwroot/part1/';   // AngularJS app is served by the shared API

// Karma's ChromeHeadless launcher works with Google Chrome OR Microsoft Edge (both are Chromium).
// If CHROME_BIN is not set, use the first browser found on this PC.
if (!process.env.CHROME_BIN) {
    var local = process.env.LOCALAPPDATA || '';
    var candidates = [
        'C:/Program Files/Google/Chrome/Application/chrome.exe',
        'C:/Program Files (x86)/Google/Chrome/Application/chrome.exe',
        local + '/Google/Chrome/Application/chrome.exe',
        'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe',
        'C:/Program Files/Microsoft/Edge/Application/msedge.exe'
    ];
    var found = candidates.filter(function (p) { return fs.existsSync(p); })[0];
    if (found) { process.env.CHROME_BIN = found; }
}

module.exports = function (config) {
    var preprocessors = {};
    preprocessors[web + 'views/*.html'] = ['ng-html2js'];

    config.set({
        basePath: '',
        frameworks: ['jasmine'],

        files: [
            'node_modules/angular/angular.js',
            'node_modules/angular-route/angular-route.js',
            'node_modules/angular-mocks/angular-mocks.js',
            web + 'app/app.module.js',      // module must load before the rest
            web + 'app/**/*.js',
            web + 'views/*.html',           // turned into the 'templates' module below
            'specs/helpers.js',
            'specs/**/*.spec.js'
        ],

        preprocessors: preprocessors,

        // Puts the HTML views into $templateCache as 'views/xxx.html'
        ngHtml2JsPreprocessor: {
            moduleName: 'templates',
            cacheIdFromPath: function (filepath) {
                return filepath.replace(/\\/g, '/').replace(/^.*wwwroot\/part1\//, '');
            }
        },

        reporters: ['spec'],
        browsers: ['ChromeHeadless'],
        singleRun: true
    });
};
