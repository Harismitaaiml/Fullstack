// Copies AngularJS from node_modules into the API's wwwroot/part1/lib folder,
// so Part 1 works without internet access to a CDN.
// Runs automatically after `npm install`, or manually with `npm run copy-angular`.
const fs = require('fs');
const path = require('path');

const dest = path.join(__dirname, '..', '..', 'SchoolPortal.Api', 'wwwroot', 'part1', 'lib');
fs.mkdirSync(dest, { recursive: true });

[['angular', 'angular.min.js'], ['angular-route', 'angular-route.min.js']].forEach(([pkg, file]) => {
    const src = path.join(__dirname, 'node_modules', pkg, file);
    fs.copyFileSync(src, path.join(dest, file));
    console.log('Copied ' + file + ' -> ' + path.relative(process.cwd(), dest));
});
