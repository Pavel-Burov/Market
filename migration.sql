-- Epic Games Marketplace Database Setup Script
-- This script creates the database and applies the initial migration

-- Create database if it doesn't exist
SELECT 'CREATE DATABASE "EpicGamesMarketplace"'
WHERE NOT EXISTS (SELECT FROM pg_database WHERE datname = 'EpicGamesMarketplace');

-- Connect to the database and create tables
\c EpicGamesMarketplace;

-- Create migration history table
CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
    "MigrationId" character varying(150) NOT NULL,
    "ProductVersion" character varying(32) NOT NULL,
    CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
);

-- Create Tags table
CREATE TABLE IF NOT EXISTS "Tags" (
    "Id" uuid NOT NULL,
    "Name" character varying(100) NOT NULL,
    "Description" character varying(500),
    "CreatedAt" timestamp with time zone NOT NULL,
    "UpdatedAt" timestamp with time zone NOT NULL,
    "IsDeleted" boolean NOT NULL,
    CONSTRAINT "PK_Tags" PRIMARY KEY ("Id")
);

-- Create Users table
CREATE TABLE IF NOT EXISTS "Users" (
    "Id" uuid NOT NULL,
    "Email" character varying(255) NOT NULL,
    "PasswordHash" character varying(255) NOT NULL,
    "Role" text NOT NULL,
    "Balance" numeric(18,2) NOT NULL DEFAULT 0,
    "IsInfluencer" boolean NOT NULL DEFAULT false,
    "CommissionRate" numeric(5,4) NOT NULL DEFAULT 0,
    "CreatedAt" timestamp with time zone NOT NULL,
    "UpdatedAt" timestamp with time zone NOT NULL,
    "IsDeleted" boolean NOT NULL,
    CONSTRAINT "PK_Users" PRIMARY KEY ("Id")
);

-- Create PromoCodes table
CREATE TABLE IF NOT EXISTS "PromoCodes" (
    "Id" uuid NOT NULL,
    "Code" character varying(50) NOT NULL,
    "IsActive" boolean NOT NULL DEFAULT true,
    "ExpiresAt" timestamp with time zone,
    "UsageCount" integer NOT NULL DEFAULT 0,
    "TotalCommissionEarned" numeric(18,2) NOT NULL DEFAULT 0,
    "InfluencerId" uuid NOT NULL,
    "CreatedAt" timestamp with time zone NOT NULL,
    "UpdatedAt" timestamp with time zone NOT NULL,
    "IsDeleted" boolean NOT NULL,
    CONSTRAINT "PK_PromoCodes" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_PromoCodes_Users_InfluencerId" FOREIGN KEY ("InfluencerId") REFERENCES "Users" ("Id") ON DELETE CASCADE
);

-- Create TrackedDomains table
CREATE TABLE IF NOT EXISTS "TrackedDomains" (
    "Id" uuid NOT NULL,
    "Domain" character varying(255) NOT NULL,
    "IsActive" boolean NOT NULL DEFAULT true,
    "ClickCount" integer NOT NULL DEFAULT 0,
    "ConversionCount" integer NOT NULL DEFAULT 0,
    "InfluencerId" uuid NOT NULL,
    "CreatedAt" timestamp with time zone NOT NULL,
    "UpdatedAt" timestamp with time zone NOT NULL,
    "IsDeleted" boolean NOT NULL,
    CONSTRAINT "PK_TrackedDomains" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_TrackedDomains_Users_InfluencerId" FOREIGN KEY ("InfluencerId") REFERENCES "Users" ("Id") ON DELETE CASCADE
);

-- Create AccountListings table
CREATE TABLE IF NOT EXISTS "AccountListings" (
    "Id" uuid NOT NULL,
    "Title" character varying(200) NOT NULL,
    "Description" character varying(2000) NOT NULL,
    "Price" numeric(18,2) NOT NULL,
    "Category" text NOT NULL,
    "Status" text NOT NULL DEFAULT 'Pending',
    "IsNegotiable" boolean NOT NULL DEFAULT false,
    "IsFeatured" boolean NOT NULL DEFAULT false,
    "SellerId" uuid NOT NULL,
    "PromoCodeId" uuid,
    "CreatedAt" timestamp with time zone NOT NULL,
    "UpdatedAt" timestamp with time zone NOT NULL,
    "IsDeleted" boolean NOT NULL,
    CONSTRAINT "PK_AccountListings" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_AccountListings_PromoCodes_PromoCodeId" FOREIGN KEY ("PromoCodeId") REFERENCES "PromoCodes" ("Id") ON DELETE SET NULL,
    CONSTRAINT "FK_AccountListings_Users_SellerId" FOREIGN KEY ("SellerId") REFERENCES "Users" ("Id") ON DELETE RESTRICT
);

-- Create ReferralSources table
CREATE TABLE IF NOT EXISTS "ReferralSources" (
    "Id" uuid NOT NULL,
    "Type" text NOT NULL,
    "SourceValue" character varying(255) NOT NULL,
    "IsActive" boolean NOT NULL DEFAULT true,
    "InfluencerId" uuid NOT NULL,
    "PromoCodeId" uuid,
    "TrackedDomainId" uuid,
    "TotalClicks" integer NOT NULL DEFAULT 0,
    "TotalConversions" integer NOT NULL DEFAULT 0,
    "TotalCommissionEarned" numeric(18,2) NOT NULL DEFAULT 0,
    "CreatedAt" timestamp with time zone NOT NULL,
    "UpdatedAt" timestamp with time zone NOT NULL,
    "IsDeleted" boolean NOT NULL,
    CONSTRAINT "PK_ReferralSources" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_ReferralSources_PromoCodes_PromoCodeId" FOREIGN KEY ("PromoCodeId") REFERENCES "PromoCodes" ("Id") ON DELETE CASCADE,
    CONSTRAINT "FK_ReferralSources_TrackedDomains_TrackedDomainId" FOREIGN KEY ("TrackedDomainId") REFERENCES "TrackedDomains" ("Id") ON DELETE CASCADE,
    CONSTRAINT "FK_ReferralSources_Users_InfluencerId" FOREIGN KEY ("InfluencerId") REFERENCES "Users" ("Id") ON DELETE CASCADE
);

-- Create EpicAccountData table
CREATE TABLE IF NOT EXISTS "EpicAccountData" (
    "Id" uuid NOT NULL,
    "AccountId" character varying(100) NOT NULL,
    "Email" character varying(255) NOT NULL,
    "Password" character varying(255) NOT NULL,
    "EmailPassword" character varying(255),
    "TotalValue" numeric(18,2) NOT NULL DEFAULT 0,
    "TotalGames" integer NOT NULL DEFAULT 0,
    "Games" jsonb NOT NULL DEFAULT '[]'::jsonb,
    "EpicGamesTitles" jsonb NOT NULL DEFAULT '[]'::jsonb,
    "TotalCostRub" numeric(18,2) NOT NULL DEFAULT 0,
    "TotalCostUsd" numeric(18,2) NOT NULL DEFAULT 0,
    "FormattedTotalRub" character varying(50) NOT NULL DEFAULT '',
    "FormattedTotalUsd" character varying(50) NOT NULL DEFAULT '',
    "AccountListingId" uuid NOT NULL,
    "CreatedAt" timestamp with time zone NOT NULL,
    "UpdatedAt" timestamp with time zone NOT NULL,
    "IsDeleted" boolean NOT NULL,
    CONSTRAINT "PK_EpicAccountData" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_EpicAccountData_AccountListings_AccountListingId" FOREIGN KEY ("AccountListingId") REFERENCES "AccountListings" ("Id") ON DELETE CASCADE
);

-- Create FortniteAccountData table
CREATE TABLE IF NOT EXISTS "FortniteAccountData" (
    "Id" uuid NOT NULL,
    "FortniteValue" numeric(18,2) NOT NULL DEFAULT 0,
    "TotalItems" integer NOT NULL DEFAULT 0,
    "OutfitCount" integer NOT NULL DEFAULT 0,
    "BackpackCount" integer NOT NULL DEFAULT 0,
    "PickaxeCount" integer NOT NULL DEFAULT 0,
    "GliderCount" integer NOT NULL DEFAULT 0,
    "WrapCount" integer NOT NULL DEFAULT 0,
    "EmoteCount" integer NOT NULL DEFAULT 0,
    "TypeCounts" jsonb NOT NULL,
    "AccountListingId" uuid NOT NULL,
    "CreatedAt" timestamp with time zone NOT NULL,
    "UpdatedAt" timestamp with time zone NOT NULL,
    "IsDeleted" boolean NOT NULL,
    CONSTRAINT "PK_FortniteAccountData" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_FortniteAccountData_AccountListings_AccountListingId" FOREIGN KEY ("AccountListingId") REFERENCES "AccountListings" ("Id") ON DELETE CASCADE
);

-- Create Screenshots table
CREATE TABLE IF NOT EXISTS "Screenshots" (
    "Id" uuid NOT NULL,
    "Url" character varying(500) NOT NULL,
    "Description" character varying(500),
    "Order" integer NOT NULL DEFAULT 0,
    "AccountListingId" uuid NOT NULL,
    "CreatedAt" timestamp with time zone NOT NULL,
    "UpdatedAt" timestamp with time zone NOT NULL,
    "IsDeleted" boolean NOT NULL,
    CONSTRAINT "PK_Screenshots" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_Screenshots_AccountListings_AccountListingId" FOREIGN KEY ("AccountListingId") REFERENCES "AccountListings" ("Id") ON DELETE CASCADE
);

-- Create Purchases table
CREATE TABLE IF NOT EXISTS "Purchases" (
    "Id" uuid NOT NULL,
    "Amount" numeric(18,2) NOT NULL,
    "Status" text NOT NULL DEFAULT 'Pending',
    "CompletedAt" timestamp with time zone,
    "BuyerId" uuid NOT NULL,
    "AccountListingId" uuid NOT NULL,
    "ReferralSourceId" uuid,
    "CommissionAmount" numeric(18,2),
    "CommissionPaid" boolean NOT NULL DEFAULT false,
    "CommissionPaidAt" timestamp with time zone,
    "TransactionId" character varying(100),
    "PaymentMethod" character varying(50),
    "Notes" character varying(1000),
    "CreatedAt" timestamp with time zone NOT NULL,
    "UpdatedAt" timestamp with time zone NOT NULL,
    "IsDeleted" boolean NOT NULL,
    CONSTRAINT "PK_Purchases" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_Purchases_AccountListings_AccountListingId" FOREIGN KEY ("AccountListingId") REFERENCES "AccountListings" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "FK_Purchases_ReferralSources_ReferralSourceId" FOREIGN KEY ("ReferralSourceId") REFERENCES "ReferralSources" ("Id") ON DELETE SET NULL,
    CONSTRAINT "FK_Purchases_Users_BuyerId" FOREIGN KEY ("BuyerId") REFERENCES "Users" ("Id") ON DELETE RESTRICT
);

-- Create FortniteItems table
CREATE TABLE IF NOT EXISTS "FortniteItems" (
    "Id" uuid NOT NULL,
    "ItemId" character varying(100) NOT NULL,
    "Name" character varying(200) NOT NULL,
    "Rarity" character varying(50) NOT NULL,
    "Type" character varying(50) NOT NULL,
    "IconUrl" character varying(500),
    "Description" character varying(1000),
    "Value" numeric(18,2),
    "FortniteAccountDataId" uuid NOT NULL,
    "CreatedAt" timestamp with time zone NOT NULL,
    "UpdatedAt" timestamp with time zone NOT NULL,
    "IsDeleted" boolean NOT NULL,
    CONSTRAINT "PK_FortniteItems" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_FortniteItems_FortniteAccountData_FortniteAccountDataId" FOREIGN KEY ("FortniteAccountDataId") REFERENCES "FortniteAccountData" ("Id") ON DELETE CASCADE
);

-- Create AccountListingTags junction table
CREATE TABLE IF NOT EXISTS "AccountListingTags" (
    "AccountListingsId" uuid NOT NULL,
    "TagsId" uuid NOT NULL,
    CONSTRAINT "PK_AccountListingTags" PRIMARY KEY ("AccountListingsId", "TagsId"),
    CONSTRAINT "FK_AccountListingTags_AccountListings_AccountListingsId" FOREIGN KEY ("AccountListingsId") REFERENCES "AccountListings" ("Id") ON DELETE CASCADE,
    CONSTRAINT "FK_AccountListingTags_Tags_TagsId" FOREIGN KEY ("TagsId") REFERENCES "Tags" ("Id") ON DELETE CASCADE
);

-- Create indexes for performance
CREATE UNIQUE INDEX IF NOT EXISTS "IX_Users_Email" ON "Users" ("Email");
CREATE INDEX IF NOT EXISTS "IX_Users_Role" ON "Users" ("Role");
CREATE INDEX IF NOT EXISTS "IX_Users_IsInfluencer" ON "Users" ("IsInfluencer");
CREATE INDEX IF NOT EXISTS "IX_Users_Role_IsInfluencer" ON "Users" ("Role", "IsInfluencer");

CREATE UNIQUE INDEX IF NOT EXISTS "IX_PromoCodes_Code" ON "PromoCodes" ("Code");
CREATE INDEX IF NOT EXISTS "IX_PromoCodes_InfluencerId" ON "PromoCodes" ("InfluencerId");

CREATE INDEX IF NOT EXISTS "IX_TrackedDomains_Domain" ON "TrackedDomains" ("Domain");
CREATE UNIQUE INDEX IF NOT EXISTS "IX_TrackedDomains_Domain_InfluencerId" ON "TrackedDomains" ("Domain", "InfluencerId");
CREATE INDEX IF NOT EXISTS "IX_TrackedDomains_InfluencerId" ON "TrackedDomains" ("InfluencerId");

CREATE INDEX IF NOT EXISTS "IX_AccountListings_SellerId" ON "AccountListings" ("SellerId");
CREATE INDEX IF NOT EXISTS "IX_AccountListings_PromoCodeId" ON "AccountListings" ("PromoCodeId");
CREATE INDEX IF NOT EXISTS "IX_AccountListings_FullTextSearch" ON "AccountListings" USING GIN (to_tsvector('english', "Title" || ' ' || "Description"));

CREATE INDEX IF NOT EXISTS "IX_ReferralSources_InfluencerId" ON "ReferralSources" ("InfluencerId");
CREATE INDEX IF NOT EXISTS "IX_ReferralSources_PromoCodeId" ON "ReferralSources" ("PromoCodeId");
CREATE INDEX IF NOT EXISTS "IX_ReferralSources_TrackedDomainId" ON "ReferralSources" ("TrackedDomainId");
CREATE INDEX IF NOT EXISTS "IX_ReferralSources_Type_SourceValue" ON "ReferralSources" ("Type", "SourceValue");

CREATE UNIQUE INDEX IF NOT EXISTS "IX_EpicAccountData_AccountListingId" ON "EpicAccountData" ("AccountListingId");

CREATE UNIQUE INDEX IF NOT EXISTS "IX_FortniteAccountData_AccountListingId" ON "FortniteAccountData" ("AccountListingId");

CREATE INDEX IF NOT EXISTS "IX_Screenshots_AccountListingId_Order" ON "Screenshots" ("AccountListingId", "Order");

CREATE INDEX IF NOT EXISTS "IX_Purchases_BuyerId" ON "Purchases" ("BuyerId");
CREATE INDEX IF NOT EXISTS "IX_Purchases_AccountListingId" ON "Purchases" ("AccountListingId");
CREATE INDEX IF NOT EXISTS "IX_Purchases_ReferralSourceId" ON "Purchases" ("ReferralSourceId");
CREATE INDEX IF NOT EXISTS "IX_Purchases_Status" ON "Purchases" ("Status");
CREATE INDEX IF NOT EXISTS "IX_Purchases_CommissionPaid" ON "Purchases" ("CommissionPaid");
CREATE INDEX IF NOT EXISTS "IX_Purchases_CreatedAt" ON "Purchases" ("CreatedAt");

CREATE INDEX IF NOT EXISTS "IX_FortniteItems_FortniteAccountDataId" ON "FortniteItems" ("FortniteAccountDataId");
CREATE INDEX IF NOT EXISTS "IX_FortniteItems_ItemId" ON "FortniteItems" ("ItemId");
CREATE INDEX IF NOT EXISTS "IX_FortniteItems_Type_Rarity" ON "FortniteItems" ("Type", "Rarity");

CREATE UNIQUE INDEX IF NOT EXISTS "IX_Tags_Name" ON "Tags" ("Name");

CREATE INDEX IF NOT EXISTS "IX_AccountListingTags_TagsId" ON "AccountListingTags" ("TagsId");

-- Insert migration history record
INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20250719204218_InitialCreate', '9.0.7')
ON CONFLICT ("MigrationId") DO NOTHING;

-- Insert default seed data
-- Default Users
INSERT INTO "Users" ("Id", "Email", "PasswordHash", "Role", "Balance", "IsInfluencer", "CommissionRate", "CreatedAt", "UpdatedAt", "IsDeleted")
VALUES 
    (gen_random_uuid(), 'admin@epicmarketplace.com', '$2a$11$rOzJqQqQqQqQqQqQqQqQqOzJqQqQqQqQqQqQqQqQqQqQqQqQqQqQqQ', 'Admin', 0, false, 0, NOW(), NOW(), false),
    (gen_random_uuid(), 'seller@epicmarketplace.com', '$2a$11$rOzJqQqQqQqQqQqQqQqQqOzJqQqQqQqQqQqQqQqQqQqQqQqQqQqQqQ', 'Seller', 0, false, 0, NOW(), NOW(), false),
    (gen_random_uuid(), 'buyer@epicmarketplace.com', '$2a$11$rOzJqQqQqQqQqQqQqQqQqOzJqQqQqQqQqQqQqQqQqQqQqQqQqQqQqQ', 'Buyer', 100, false, 0, NOW(), NOW(), false),
    (gen_random_uuid(), 'influencer@epicmarketplace.com', '$2a$11$rOzJqQqQqQqQqQqQqQqQqOzJqQqQqQqQqQqQqQqQqQqQqQqQqQqQqQ', 'Seller', 0, true, 0.05, NOW(), NOW(), false)
ON CONFLICT ("Email") DO NOTHING;

-- Default Tags
INSERT INTO "Tags" ("Id", "Name", "Description", "CreatedAt", "UpdatedAt", "IsDeleted")
VALUES 
    (gen_random_uuid(), 'Rare Skins', 'Accounts with rare and exclusive skins', NOW(), NOW(), false),
    (gen_random_uuid(), 'High Value', 'High value accounts with premium content', NOW(), NOW(), false),
    (gen_random_uuid(), 'Battle Pass', 'Accounts with completed battle passes', NOW(), NOW(), false),
    (gen_random_uuid(), 'OG Account', 'Original accounts from early seasons', NOW(), NOW(), false),
    (gen_random_uuid(), 'Full Access', 'Full access accounts with email', NOW(), NOW(), false)
ON CONFLICT ("Name") DO NOTHING;

COMMIT;