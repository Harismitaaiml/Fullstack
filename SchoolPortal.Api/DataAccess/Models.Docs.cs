// This file only documents how the models fit together; it contains no code.
//
//   SchoolPortal.Api.Models.Course / User          <- shared API models (what controllers and tests use)
//        ^                ^                ^
//        |                |                |
//   AdoNet repos     CodeFirst repos   DbFirst repos  <- each repository maps its own types to the shared models
//   (SqlDataReader)  (Entities.*)      (scaffolded Models.*)
//        |                |                |
//   SchoolPortalDb   SchoolPortalEfDb  SchoolPortalDbFirstDb
