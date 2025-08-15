# Design Document

## Overview

This design document outlines the approach for cleaning up the Epic Games Marketplace codebase by removing promo code and influencer/referral functionality, migrating configuration from .env to appsettings.json, and improving the .gitignore file.

## Architecture

The cleanup will involve modifications across multiple layers of the application:

1. **Domain Layer**: Remove PromoCode and ReferralSource entities, enums, and interfaces
2. **Infrastructure Layer**: Remove repositories, configurations, and middleware
3. **Application Layer**: Remove service dependencies and references
4. **API Layer**: Remove middleware registration and configuration loading
5. **Configuration**: Migrate from .env to appsettings.json structure
6. **Project Files**: Update .gitignore and remove unnecessary dependencies

## Components and Interfaces

### Files to be Removed

#### Domain Layer
- `src/EpicGamesMarketplace.Domain/Entities/PromoCode.cs`
- `src/EpicGamesMarketplace.Domain/Entities/ReferralSource.cs`
- `src/EpicGamesMarketplace.Domain/Enums/ReferralType.cs`
- `src/EpicGamesMarketplace.Domain/Common/IPromoCodeRepository.cs`

#### Infrastructure Layer
- `src/EpicGamesMarketplace.Infrastructure/Data/Repositories/PromoCodeRepository.cs`
- `src/EpicGamesMarketplace.Infrastructure/Data/Configurations/PromoCodeConfiguration.cs`
- `src/EpicGamesMarketplace.Infrastructure/Data/Configurations/ReferralSourceConfiguration.cs`
- `src/EpicGamesMarketplace.API/Middleware/ReferralTrackingMiddleware.cs`

#### Test Files
- Remove promo code and referral related tests from unit test files

### Files to be Modified

#### Service Layer
- `src/EpicGamesMarketplace.Infrastructure/Services/AccountService.cs`
  - Remove IPromoCodeRepository dependency
  - Remove promo code validation and linking logic
  - Remove promo code usage tracking

#### Configuration
- `src/EpicGamesMarketplace.API/Program.cs`
  - Remove DotNetEnv usage
  - Remove ReferralTrackingMiddleware registration
  - Remove session configuration for referral tracking

#### Project Files
- Remove DotNetEnv package from project references
- Update .gitignore with comprehensive patterns

## Data Models

### Database Schema Changes

The following database fields will need to be removed:

#### AccountListing Entity
- Remove `PromoCodeId` property and foreign key relationship
- Remove navigation property to PromoCode

#### Entity Framework Configurations
- Remove PromoCode and ReferralSource entity configurations from DbContext
- Create migration to drop related tables and columns

## Configuration Migration

### Current .env Structure
```
# Database Configuration
DB_HOST=localhost
DB_PORT=5432
DB_NAME=EpicGamesMarketplace
DB_USER=postgres
DB_PASSWORD=<from_appsettings_json>

# JWT Configuration
JWT_SECRET=GVNi0EKKNWUL8ac0VBgIphlcUpkd1huM
JWT_ISSUER=EpicGamesMarketplace
JWT_AUDIENCE=EpicGamesMarketplace.Users
JWT_EXPIRY_MINUTES=60

# Other settings...
```

### Target appsettings.json Structure
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=EpicGamesMarketplace;Username=postgres;Password=<secure_password>"
  },
  "JwtSettings": {
    "SecretKey": "GVNi0EKKNWUL8ac0VBgIphlcUpkd1huM",
    "Issuer": "EpicGamesMarketplace",
    "Audience": "EpicGamesMarketplace.Users",
    "ExpiryMinutes": 60
  },
  "RedisSettings": {
    "ConnectionString": "localhost:6379",
    "Enabled": true
  },
  "EmailSettings": {
    "SmtpHost": "smtp.gmail.com",
    "SmtpPort": 587,
    "Username": "your-email@gmail.com",
    "Password": "your-app-password",
    "FromEmail": "noreply@epicgamesmarketplace.com"
  },
  "CommissionSettings": {
    "DefaultRate": 0.05,
    "MinimumAmount": 1.00
  },
  "FileUploadSettings": {
    "MaxFileSizeMB": 10,
    "AllowedExtensions": [".jpg", ".jpeg", ".png", ".gif"]
  },
  "RateLimitSettings": {
    "RequestsPerMinute": 60,
    "BurstSize": 10
  }
}
```

### appsettings.Development.json
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=EpicGamesMarketplace_Dev;Username=postgres;Password=<secure_password>"
  }
}
```

## Error Handling

### Migration Considerations
- Ensure all configuration keys are properly mapped
- Validate that no functionality breaks after removing promo code logic
- Ensure database migrations handle the removal of tables and columns gracefully
- Test that the application starts correctly with new configuration structure

## Testing Strategy

### Unit Tests
- Remove promo code related test methods
- Remove referral tracking related test methods
- Update service tests to remove promo code dependencies
- Verify that AccountService tests pass without promo code logic

### Integration Tests
- Update integration tests that may reference promo codes
- Ensure application startup tests pass with new configuration
- Test that API endpoints work correctly without promo code functionality

### Manual Testing
- Verify application starts with new appsettings.json configuration
- Test account creation without promo code fields
- Ensure no broken references or missing dependencies

## Implementation Approach

### Phase 1: Remove Code Dependencies
1. Remove promo code and referral logic from services
2. Remove middleware registration
3. Update dependency injection configuration

### Phase 2: Remove Database Schema
1. Create migration to remove PromoCodeId from AccountListing
2. Drop PromoCode and ReferralSource tables
3. Remove entity configurations

### Phase 3: Remove Files
1. Delete entity classes and interfaces
2. Delete repository implementations
3. Delete configuration classes
4. Delete middleware class

### Phase 4: Configuration Migration
1. Create comprehensive appsettings.json files
2. Remove DotNetEnv dependency
3. Update Program.cs configuration loading
4. Delete .env file

### Phase 5: Update Project Files
1. Update .gitignore with comprehensive patterns
2. Remove unnecessary package references
3. Clean up any remaining references

This approach ensures a clean, systematic removal of unwanted functionality while maintaining the core marketplace features.