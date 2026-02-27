Risk Management in the Cloud using BSI C5 and IT-Grundschutz

Project Overview

This project implements a Risk Management and Compliance Assessment Framework for hybrid cloud SMEs based on BSI Criteria Catalogue C5 and the IT-Grundschutz-Kompendium.

The system is developed using ASP.NET MVC architecture and provides:

Asset inventory management using Json Data File

Automated compliance rule evaluation

Quantitative risk scoring (Impact × Likelihood)

Risk classification (Low, Medium, High, Critical)

Audit-style reporting

Dashboard visualization

The system operationalizes BSI-aligned security controls and produces verifiable evidence through logs, reports, and computed risk results.

Architecture

The application follows the MVC (Model–View–Controller) pattern.

Models:

Asset

RiskResult

ComplianceFinding

Vulnerability

Services:

RiskCalculationService – Calculates impact, likelihood, and total risk score

ComplianceService – Evaluates assets against BSI-aligned compliance rules

Controllers:

Load asset data from JSON

Call risk and compliance services

Pass results to Views

Views:

Risk dashboard

Asset list

Compliance report

System Requirements

.NET SDK 6.0 or later

Visual Studio 2022 (recommended)
OR

Visual Studio Code with C# extension

Windows, Linux, or macOS

How to Run the Project (Visual Studio)

Open Visual Studio.

Select "Open a Project or Solution".

Choose the .sln file.

Restore NuGet packages if prompted.

Press F5 or click Run.

The browser will open automatically at https://localhost:xxxx

How to Run the Project (.NET CLI)

Open terminal in the project root folder.

Run: dotnet restore

Run: dotnet build

Run: dotnet run

Open the URL shown in the terminal (usually https://localhost:5001
)

Risk Calculation Logic

Risk is calculated using:

Risk = Impact × Likelihood

Impact is based on:

Business Criticality

Data Sensitivity

Likelihood is based on:

Network Exposure

MFA status

Encryption status

Logging status

Backup configuration

High-severity vulnerabilities

The result is normalized to a 0–100 scale and classified as:

0–25 Low
26–50 Medium
51–75 High
76–100 Critical

BSI Alignment

The compliance checks reflect requirements from BSI C5 and IT-Grundschutz, including:

MFA enforcement (Access Control)

Encryption validation (Data Protection)

Logging verification (Monitoring and Detection)

Backup validation (Availability and Resilience)

Network exposure control (Infrastructure Security)

The system generates audit-style evidence through calculated risk scores and compliance findings.

Testing the Workflow

To test the system:

Modify asset properties (e.g., disable MFA).

Run the application.

Observe changes in compliance findings.

Verify updated risk scores and classification.

Review dashboard and reports.