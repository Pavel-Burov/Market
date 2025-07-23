# Requirements Document

## Introduction

This specification outlines the requirements for cleaning up the Epic Games Marketplace codebase by removing promo code and influencer/referral functionality, migrating from .env to appsettings.json configuration, and improving the .gitignore file.

## Requirements

### Requirement 1: Remove Promo Code Functionality

**User Story:** As a developer, I want to remove all promo code functionality from the codebase, so that the application is simplified and focuses on core marketplace features.

#### Acceptance Criteria

1. WHEN removing promo code functionality THEN the system SHALL delete all PromoCode entity classes and related files
2. WHEN removing promo code functionality THEN the system SHALL remove PromoCode repository interfaces and implementations
3. WHEN removing promo code functionality THEN the system SHALL remove PromoCode database configurations and migrations
4. WHEN removing promo code functionality THEN the system SHALL remove PromoCode references from AccountService and other services
5. WHEN removing promo code functionality THEN the system SHALL remove PromoCode fields from database entities (AccountListing)
6. WHEN removing promo code functionality THEN the system SHALL remove PromoCode related unit tests

### Requirement 2: Remove Influencer/Referral Functionality

**User Story:** As a developer, I want to remove all influencer and referral tracking functionality from the codebase, so that the application is simplified and focuses on core marketplace features.

#### Acceptance Criteria

1. WHEN removing referral functionality THEN the system SHALL delete all ReferralSource entity classes and related files
2. WHEN removing referral functionality THEN the system SHALL remove ReferralType enum and related types
3. WHEN removing referral functionality THEN the system SHALL remove ReferralTrackingMiddleware from the application pipeline
4. WHEN removing referral functionality THEN the system SHALL remove referral database configurations and migrations
5. WHEN removing referral functionality THEN the system SHALL remove referral references from services and controllers
6. WHEN removing referral functionality THEN the system SHALL remove referral related unit tests
7. WHEN removing referral functionality THEN the system SHALL remove session configuration used for referral tracking

### Requirement 3: Migrate from .env to appsettings.json

**User Story:** As a developer, I want to use appsettings.json instead of .env files for configuration, so that the application follows .NET conventions and is easier to deploy.

#### Acceptance Criteria

1. WHEN migrating configuration THEN the system SHALL move all .env settings to appsettings.json and appsettings.Development.json
2. WHEN migrating configuration THEN the system SHALL remove DotNetEnv package dependency from the project
3. WHEN migrating configuration THEN the system SHALL remove Env.Load() call from Program.cs
4. WHEN migrating configuration THEN the system SHALL delete the .env file
5. WHEN migrating configuration THEN the system SHALL ensure all configuration values are properly structured in JSON format
6. WHEN migrating configuration THEN the system SHALL maintain separate development and production configurations

### Requirement 4: Improve .gitignore File

**User Story:** As a developer, I want a comprehensive .gitignore file, so that unnecessary files are not committed to the repository.

#### Acceptance Criteria

1. WHEN updating .gitignore THEN the system SHALL include standard .NET project ignore patterns
2. WHEN updating .gitignore THEN the system SHALL include IDE-specific ignore patterns (Visual Studio, VS Code, JetBrains)
3. WHEN updating .gitignore THEN the system SHALL include build output and temporary file patterns
4. WHEN updating .gitignore THEN the system SHALL include user-specific configuration files
5. WHEN updating .gitignore THEN the system SHALL include database and log file patterns
6. WHEN updating .gitignore THEN the system SHALL remove .env reference since it will no longer exist