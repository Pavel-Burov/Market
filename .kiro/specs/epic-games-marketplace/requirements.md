# Epic Games Marketplace MVP Requirements

## Introduction

The Epic Games and Fortnite account marketplace MVP is a web platform that allows users to buy and sell gaming accounts. The system must provide secure transactions, user management with different roles, and account cataloging with detailed content information. The platform includes an influencer referral system where promo codes and domains track sales for commission payouts to content creators.

## Requirements

### Requirement 1

**User Story:** As a new user, I want to register in the system with email and password, so that I can access marketplace features.

#### Acceptance Criteria

1. WHEN user submits registration form with valid data, THEN system SHALL create new user account
2. WHEN user registers, THEN system SHALL assign "buyer" role by default
3. WHEN user enters already existing email, THEN system SHALL return validation error
4. WHEN user enters password less than 8 characters, THEN system SHALL return validation error

### Requirement 2

**User Story:** As a registered user, I want to login using my credentials, so that I can access my account.

#### Acceptance Criteria

1. WHEN user enters correct email and password, THEN system SHALL issue JWT access token and refresh token
2. WHEN user enters invalid credentials, THEN system SHALL return authentication error
3. WHEN JWT token expires, THEN system SHALL allow refreshing it via refresh token
4. WHEN user logs out, THEN system SHALL invalidate refresh token

### Requirement 3

**User Story:** As a system administrator, I want to manage user roles, so that I can control access to different features.

#### Acceptance Criteria

1. WHEN system is created, THEN it SHALL support roles: buyer, seller, admin
2. WHEN user has "seller" role, THEN they SHALL have access to account listing functions
3. WHEN user has "admin" role, THEN they SHALL have access to all administrative functions
4. IF user doesn't have appropriate role, THEN system SHALL deny access to protected resources

### Requirement 4

**User Story:** As a user, I want to browse account catalog by categories, so that I can find the product I'm interested in.

#### Acceptance Criteria

1. WHEN user opens catalog, THEN system SHALL show accounts divided by Fortnite and Epic Games categories
2. WHEN user selects category, THEN system SHALL filter accounts by selected category
3. WHEN user views account, THEN system SHALL show detailed information: price, currencies, items, screenshots
4. WHEN catalog has no accounts, THEN system SHALL show appropriate message

### Requirement 5

**User Story:** As a seller, I want to add accounts via API endpoint, so that I can automate the product listing process.

#### Acceptance Criteria

1. WHEN seller sends POST request to `/api/add_account` with valid API key, THEN system SHALL create new listing
2. WHEN request contains all required fields, THEN system SHALL save account with "pending" status
3. WHEN API key is invalid or missing, THEN system SHALL return authorization error
4. WHEN account data is invalid, THEN system SHALL return detailed validation errors
5. WHEN account is successfully created, THEN system SHALL return listing ID and viewing URL

### Requirement 6

**User Story:** As a user, I want to have a personal dashboard, so that I can manage my profile and balance.

#### Acceptance Criteria

1. WHEN user enters personal dashboard, THEN system SHALL show profile information and current balance
2. WHEN user is a seller, THEN system SHALL show list of their listings
3. WHEN user is a buyer, THEN system SHALL show purchase history
4. WHEN user updates profile, THEN system SHALL save changes

### Requirement 7

**User Story:** As a user, I want to have balance in the system, so that I can make purchases and receive referral payouts.

#### Acceptance Criteria

1. WHEN user registers, THEN system SHALL create balance with zero value
2. WHEN user tops up balance, THEN system SHALL increase account amount
3. WHEN user makes purchase, THEN system SHALL deduct corresponding amount from balance
4. IF balance is insufficient for purchase, THEN system SHALL prohibit transaction

### Requirement 8

**User Story:** As an influencer, I want my promo code to track sales, so that I can receive commission from account sales.

#### Acceptance Criteria

1. WHEN account listing is created with promo code, THEN system SHALL link sale to influencer for commission tracking
2. WHEN account is sold with promo code, THEN system SHALL calculate commission for associated influencer
3. WHEN promo code is invalid or expired, THEN system SHALL still process sale but without commission tracking
4. WHEN commission is calculated, THEN system SHALL add amount to influencer's balance

### Requirement 9

**User Story:** As an influencer, I want domain-based tracking, so that sales from my website generate commissions.

#### Acceptance Criteria

1. WHEN user visits marketplace from tracked domain, THEN system SHALL associate subsequent purchases with that domain's influencer
2. WHEN purchase is made from tracked session, THEN system SHALL calculate commission for domain owner
3. WHEN domain tracking expires, THEN system SHALL not associate new purchases with influencer
4. WHEN multiple tracking methods exist, THEN system SHALL prioritize promo code over domain tracking

### Requirement 10

**User Story:** As a system, I must store detailed account information, so that I can provide buyers with complete product overview.

#### Acceptance Criteria

1. WHEN account is added, THEN system SHALL save Epic Games data: account ID, email, password
2. WHEN account contains Fortnite data, THEN system SHALL save: value, item count, skin list
3. WHEN account contains Epic Games titles, THEN system SHALL save game list and their value
4. WHEN screenshots are attached to account, THEN system SHALL save image links

### Requirement 11

**User Story:** As an admin, I want to manage influencer commissions, so that I can control referral payouts.

#### Acceptance Criteria

1. WHEN influencer is registered, THEN system SHALL allow setting commission percentage
2. WHEN sale occurs with tracking, THEN system SHALL calculate commission based on set percentage
3. WHEN admin reviews commissions, THEN system SHALL show detailed breakdown of earnings
4. WHEN commission is disputed, THEN system SHALL allow manual adjustment