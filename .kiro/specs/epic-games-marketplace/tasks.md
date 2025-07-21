# Implementation Plan

- [x] 1. Set up project structure and core interfaces





  - Create Clean Architecture solution structure with Domain, Application, Infrastructure, and API layers
  - Define base entity classes and common interfaces
  - Set up dependency injection container configuration
  - _Requirements: 1.1, 2.1, 3.1_

- [x] 2. Implement domain entities and value objects





- [x] 2.1 Create core domain entities


  - Implement User entity with roles, balance, and influencer properties
  - Create AccountListing entity with Epic/Fortnite data relationships
  - Build PromoCode and TrackedDomain entities for referral tracking
  - _Requirements: 1.1, 1.2, 8.1, 9.1_

- [x] 2.2 Implement Epic Games and Fortnite data models


  - Create EpicAccountData entity with account credentials and game list
  - Build FortniteAccountData entity with items and type counts
  - Implement FortniteItem entity with rarity and type information
  - _Requirements: 9.1, 9.2, 9.3_

- [x] 2.3 Create referral tracking entities


  - Implement Purchase entity with commission tracking fields
  - Create ReferralSource entity for promo code and domain tracking
  - Build relationships between entities for referral attribution
  - _Requirements: 8.1, 8.2, 9.1, 9.2_

- [x] 3. Set up database infrastructure with Entity Framework





- [x] 3.1 Configure Entity Framework DbContext


  - Create ApplicationDbContext with all entity configurations
  - Set up connection string management and database provider
  - Configure entity relationships and constraints
  - _Requirements: 1.1, 9.1_



- [x] 3.2 Implement Entity Framework configurations





  - Create configuration classes for all entities with proper mappings
  - Set up JSON serialization for complex properties (Games list, TypeCounts)


  - Configure PostgreSQL full-text search indexes
  - _Requirements: 4.1, 4.3, 9.2, 9.3_

- [x] 3.3 Create and run initial database migration





  - Generate initial migration with all tables and relationships
  - Set up database seeding for default roles and test data
  - Verify database schema matches domain model requirements
  - _Requirements: 1.2, 3.1, 3.2_

- [x] 4. Implement repository pattern and data access





- [x] 4.1 Create base repository interface and implementation


  - Implement generic IRepository<T> interface with CRUD operations
  - Create BaseRepository<T> with common database operations
  - Set up unit of work pattern for transaction management
  - _Requirements: 1.1, 4.1, 5.2_

- [x] 4.2 Implement specific repository interfaces and classes


  - Create IUserRepository with email lookup and role management methods
  - Build IAccountListingRepository with category filtering and search
  - Implement IPromoCodeRepository for referral code validation
  - _Requirements: 1.1, 1.3, 4.1, 4.2, 5.1, 8.1_

- [x] 4.3 Add PostgreSQL full-text search functionality


  - Implement SearchAsync method using PostgreSQL FTS functions
  - Create search ranking and relevance scoring
  - Add search result caching for performance optimization
  - _Requirements: 4.1, 4.2, 4.3_

- [x] 5. Build authentication and authorization system










- [x] 5.1 Implement JWT token service


  - Create JwtService for access token and refresh token generation
  - Build token validation and claims extraction logic
  - Implement token refresh mechanism with security checks
  - _Requirements: 2.1, 2.3, 2.4_

- [x] 5.2 Create API key authentication system


  - Implement ApiKeyService for API key validation
  - Build ApiKeyAuthenticationHandler for middleware integration
  - Create API key management functionality for sellers
  - _Requirements: 5.1, 5.3_

- [x] 5.3 Set up role-based authorization


  - Create authorization policies for buyer, seller, and admin roles
  - Implement role checking middleware and attributes
  - Build user role management functionality
  - _Requirements: 3.1, 3.2, 3.3, 3.4_

- [x] 6. Implement user management features





- [x] 6.1 Create user registration and login functionality


  - Build RegisterAsync method with email validation and password hashing
  - Implement LoginAsync with credential verification and token generation
  - Create user profile management with balance tracking
  - _Requirements: 1.1, 1.2, 1.3, 1.4, 2.1, 2.2, 7.1_

- [x] 6.2 Build user dashboard functionality


  - Create dashboard service to aggregate user data
  - Implement seller dashboard with listing management
  - Build buyer dashboard with purchase history
  - _Requirements: 6.1, 6.2, 6.3, 6.4_




- [x] 6.3 Implement user balance management





  - Create balance update methods for deposits and purchases
  - Build transaction history tracking
  - Implement insufficient balance validation
  - _Requirements: 7.1, 7.2, 7.3, 7.4_

- [x] 7. Build account listing management system




- [x] 7.1 Implement account creation service


  - Create AccountService with CreateListingAsync method
  - Build validation for account data and seller permissions
  - Implement promo code linking for referral tracking
  - _Requirements: 5.1, 5.2, 5.5, 8.1_

- [x] 7.2 Create account catalog functionality


  - Implement GetCatalogAsync with category filtering
  - Build account detail retrieval with full data loading
  - Create account status management (pending, active, sold)
  - _Requirements: 4.1, 4.2, 4.3, 4.4_

- [x] 7.3 Add account search and filtering


  - Implement search functionality using PostgreSQL FTS
  - Create category-based filtering system
  - Build sorting and pagination for large result sets
  - _Requirements: 4.1, 4.2, 4.3_

- [ ] 8. Implement referral tracking system
- [ ] 8.1 Create referral service for promo code tracking
  - Build TrackReferralAsync method for promo code validation
  - Implement referral source creation and management
  - Create commission calculation logic based on influencer rates
  - _Requirements: 8.1, 8.2, 8.4, 11.1, 11.2_

- [ ] 8.2 Implement domain-based referral tracking
  - Create ReferralTrackingMiddleware for automatic domain detection
  - Build session-based referral attribution system
  - Implement priority logic (promo code over domain tracking)
  - _Requirements: 9.1, 9.2, 9.3, 9.4_

- [ ] 8.3 Build commission calculation and payout system
  - Create CalculateCommissionAsync method for purchase processing
  - Implement commission payout to influencer balances
  - Build commission dispute and manual adjustment functionality
  - _Requirements: 8.2, 8.4, 11.2, 11.3, 11.4_

- [x] 9. Create API controllers and endpoints





- [x] 9.1 Implement authentication API endpoints


  - Create AuthController with register, login, and refresh endpoints
  - Build logout functionality with token invalidation
  - Add password reset and email verification endpoints
  - _Requirements: 1.1, 1.2, 1.3, 1.4, 2.1, 2.2, 2.3, 2.4_

- [x] 9.2 Build account management API endpoints


  - Create AccountsController with catalog and detail endpoints
  - Implement /api/add_account endpoint with exact specified format
  - Build seller account management endpoints
  - _Requirements: 4.1, 4.2, 4.3, 5.1, 5.2, 5.3, 5.4, 5.5_

- [x] 9.3 Create user dashboard API endpoints


  - Build UserController with profile and balance endpoints
  - Implement dashboard data aggregation endpoints
  - Create balance management endpoints for deposits
  - _Requirements: 6.1, 6.2, 6.3, 6.4, 7.1, 7.2, 7.3_

- [x] 10. Add caching and performance optimization





- [x] 10.1 Implement Redis caching for catalog data


  - Create CachedAccountService decorator pattern
  - Build cache invalidation strategy for new listings
  - Implement cache warming for popular categories
  - _Requirements: 4.1, 4.2_



- [x] 10.2 Add database query optimization






  - Implement eager loading for related entities
  - Create database indexes for frequently queried fields
  - Build query result pagination for large datasets
  - _Requirements: 4.1, 4.2, 4.3_

- [x] 11. Implement global error handling and validation





- [x] 11.1 Create global exception middleware


  - Build GlobalExceptionMiddleware for centralized error handling
  - Implement custom exception types for business logic errors
  - Create consistent error response format
  - _Requirements: 1.3, 1.4, 2.2, 5.3, 5.4_

- [x] 11.2 Add request validation with FluentValidation


  - Create validators for all API request models
  - Implement CreateAccountListingValidator with all field validations
  - Build validation error response formatting
  - _Requirements: 1.3, 1.4, 5.4_

- [x] 12. Set up application configuration and startup





- [x] 12.1 Configure dependency injection and services


  - Register all services, repositories, and middleware in DI container
  - Set up database connection and Entity Framework configuration
  - Configure JWT authentication and API key authentication
  - _Requirements: All requirements_

- [x] 12.2 Add application middleware pipeline


  - Configure authentication and authorization middleware
  - Add referral tracking middleware for domain detection
  - Set up global exception handling and request validation
  - _Requirements: 2.1, 3.4, 5.1, 9.1_

- [x] 13. Create comprehensive test suite





- [x] 13.1 Write unit tests for core business logic


  - Test user registration and authentication flows
  - Create tests for account creation and referral tracking
  - Build tests for commission calculation logic
  - _Requirements: 1.1, 1.2, 2.1, 5.1, 8.1, 8.2_

- [x] 13.2 Implement integration tests for API endpoints


  - Test /api/add_account endpoint with various scenarios
  - Create tests for authentication and authorization flows
  - Build tests for catalog and search functionality
  - _Requirements: 4.1, 5.1, 5.5_

- [x] 14. Final integration and system testing





- [x] 14.1 Test complete user workflows


  - Verify user registration, login, and dashboard access
  - Test account creation with promo code referral tracking
  - Validate commission calculation and payout processes
  - _Requirements: All requirements_



- [x] 14.2 Performance and load testing





  - Test catalog performance with large datasets
  - Verify caching effectiveness and cache invalidation
  - Test concurrent user access and API rate limiting
  - _Requirements: 4.1, 4.2, 4.3_