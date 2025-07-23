# Implementation Plan

- [x] 1. Remove promo code logic from services






  - Remove IPromoCodeRepository dependency from AccountService constructor
  - Remove promo code validation and linking logic from CreateListingAsync method
  - Remove promo code usage tracking logic
  - _Requirements: 1.4, 1.5_

- [x] 2. Remove referral tracking middleware from application pipeline





  - Remove ReferralTrackingMiddleware registration from Program.cs
  - Remove session configuration used for referral tracking
  - _Requirements: 2.3, 2.7_

- [x] 3. Create comprehensive appsettings.json configuration files





  - Create structured appsettings.json with all configuration sections
  - Create appsettings.Development.json for development-specific settings
  - Map all .env variables to appropriate JSON structure
  - _Requirements: 3.1, 3.5, 3.6_

- [x] 4. Remove DotNetEnv dependency and configuration loading





  - Remove DotNetEnv package reference from API project
  - Remove Env.Load() call from Program.cs
  - _Requirements: 3.2, 3.3_

- [x] 5. Create database migration to remove promo code schema





  - Create migration to remove PromoCodeId column from AccountListing table
  - Create migration to drop PromoCode table
  - Create migration to drop ReferralSource table
  - _Requirements: 1.5, 2.4_

- [x] 6. Remove promo code and referral entity classes





  - Delete PromoCode.cs entity class
  - Delete ReferralSource.cs entity class
  - Delete ReferralType.cs enum
  - _Requirements: 1.1, 2.1, 2.2_

- [x] 7. Remove promo code and referral repository interfaces and implementations





  - Delete IPromoCodeRepository.cs interface
  - Delete PromoCodeRepository.cs implementation
  - _Requirements: 1.2, 2.1_

- [x] 8. Remove entity framework configurations





  - Delete PromoCodeConfiguration.cs
  - Delete ReferralSourceConfiguration.cs
  - Remove configurations from DbContext
  - _Requirements: 1.3, 2.4_

- [x] 9. Delete referral tracking middleware file





  - Delete ReferralTrackingMiddleware.cs file
  - _Requirements: 2.3_

- [x] 10. Remove promo code and referral related unit tests





  - Remove promo code validation tests from CommissionCalculationTests
  - Remove referral tracking tests from integration tests
  - Update AccountService tests to remove promo code dependencies
  - _Requirements: 1.6, 2.6_

- [x] 11. Update .gitignore file with comprehensive patterns





  - Add standard .NET project ignore patterns
  - Add IDE-specific ignore patterns (Visual Studio, VS Code, JetBrains)
  - Add build output and temporary file patterns
  - Add user-specific configuration and database file patterns
  - Remove .env reference
  - _Requirements: 4.1, 4.2, 4.3, 4.4, 4.5, 4.6_

- [x] 12. Delete .env file and verify application startup





  - Delete .env file from project root
  - Test application startup with new appsettings.json configuration
  - Verify all configuration values are properly loaded
  - _Requirements: 3.4_