# OfficeReservation Project Context

## Purpose

This project is being developed as a learning project to become a Junior .NET Backend Developer specializing in ASP.NET Core Web API.

The goal is not only to build a CRUD application but to simulate a real company project using Jira-like tasks and code reviews.

---

# Architecture

Architecture: Clean Architecture

Projects:

- OfficeReservation.API
- OfficeReservation.Application
- OfficeReservation.Domain
- OfficeReservation.Infrastructure

Dependencies:

API
    -> Application
    -> Infrastructure

Application
    -> Domain

Infrastructure
    -> Application
    -> Domain

Domain
    -> (none)

---

# Current Sprint

Sprint 2 completed.

---

# Completed Tasks

## TASK-1

- Solution created
- Project structure created

Status: Done

---

## TASK-2

Project References configured.

Status: Done

---

## TASK-3

NuGet packages installed.

Infrastructure

- EntityFrameworkCore
- EntityFrameworkCore.SqlServer
- EntityFrameworkCore.Design

Application

- AutoMapper
- FluentValidation

Status: Done

---

## TASK-4

Domain model completed.

Entities:

- Building
- Department
- Employee
- Room
- Reservation

Relationships:

Building
    -> Departments
    -> Rooms

Department
    -> Employees

Employee
    -> Reservations

Room
    -> Reservations

Reservation
    -> Employee
    -> Room

Foreign Keys added.

Navigation Properties added.

Status: Approved

---

# Next Task

Sprint 3

TASK-5

Create EF Core Infrastructure.

To do:

- Persistence folder
- Context folder
- Configurations folder
- Migrations folder
- AppDbContext
- DbSets
- Empty OnModelCreating

No Migration.
No Fluent API.
No Repository.

---

# Working Rules

ChatGPT acts as a Tech Lead.

Do NOT provide complete solutions.

Work exactly like Jira.

Every task must have:

- User Story
- Acceptance Criteria
- Code Review
- Approval

The goal is to learn like working in a real software company.