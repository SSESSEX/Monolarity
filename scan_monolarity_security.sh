#!/bin/bash

# Monolarity Security Scanner
# Scans C# scripts for potential security issues before GitHub upload

echo "🔍 MONOLARITY SECURITY SCANNER"
echo "================================"
echo ""

# Color codes
RED='\033[0;31m'
YELLOW='\033[1;33m'
GREEN='\033[0;32m'
NC='\033[0m' # No Color

# Set the Assets directory path
# USAGE: Run this from your MonolarityFINAL root directory
ASSETS_DIR="./Assets"

if [ ! -d "$ASSETS_DIR" ]; then
    echo -e "${RED}❌ Error: Assets directory not found!${NC}"
    echo "Please run this script from your MonolarityFINAL project root directory."
    exit 1
fi

echo -e "${GREEN}✅ Found Assets directory${NC}"
echo ""

# Counter for issues found
ISSUES_FOUND=0

echo "📂 Scanning C# scripts for security issues..."
echo ""

# Function to search for pattern
search_pattern() {
    local pattern=$1
    local description=$2
    local severity=$3
    
    echo "Checking for: $description"
    
    results=$(find "$ASSETS_DIR" -name "*.cs" -type f -exec grep -Hn "$pattern" {} \; 2>/dev/null)
    
    if [ ! -z "$results" ]; then
        if [ "$severity" = "HIGH" ]; then
            echo -e "${RED}⚠️  HIGH SEVERITY - Found matches:${NC}"
        else
            echo -e "${YELLOW}⚡ WARNING - Found matches:${NC}"
        fi
        echo "$results"
        echo ""
        ((ISSUES_FOUND++))
    else
        echo -e "${GREEN}✓ Clear${NC}"
    fi
    echo ""
}

# Search for common security issues
echo "1️⃣  API KEYS AND TOKENS"
echo "------------------------"
search_pattern "apiKey\s*=\s*\"" "Hardcoded API keys (apiKey = \"...\")" "HIGH"
search_pattern "API_KEY\s*=\s*\"" "Hardcoded API keys (API_KEY = \"...\")" "HIGH"
search_pattern "api_key\s*=\s*\"" "Hardcoded API keys (api_key = \"...\")" "HIGH"
search_pattern "token\s*=\s*\"" "Hardcoded tokens" "HIGH"
search_pattern "accessToken\s*=\s*\"" "Hardcoded access tokens" "HIGH"

echo "2️⃣  PASSWORDS AND SECRETS"
echo "------------------------"
search_pattern "password\s*=\s*\"" "Hardcoded passwords" "HIGH"
search_pattern "secret\s*=\s*\"" "Hardcoded secrets" "HIGH"
search_pattern "privateKey\s*=\s*\"" "Hardcoded private keys" "HIGH"

echo "3️⃣  AUTHENTICATION CREDENTIALS"
echo "------------------------------"
search_pattern "username\s*=\s*\".*\".*password\s*=\s*\"" "Username/password pairs" "HIGH"
search_pattern "clientId\s*=\s*\"" "OAuth client IDs" "MEDIUM"
search_pattern "clientSecret\s*=\s*\"" "OAuth client secrets" "HIGH"

echo "4️⃣  SERVER AND DATABASE"
echo "------------------------"
search_pattern "connectionString\s*=\s*\"" "Database connection strings" "HIGH"
search_pattern "mongodb://" "MongoDB connection strings" "HIGH"
search_pattern "mysql://" "MySQL connection strings" "HIGH"
search_pattern "Server=.*Password=" "SQL Server credentials" "HIGH"

echo "5️⃣  FIREBASE AND GOOGLE SERVICES"
echo "--------------------------------"
search_pattern "firebase" "Firebase references" "MEDIUM"
search_pattern "AIzaSy" "Google API keys (starts with AIzaSy)" "HIGH"

echo "6️⃣  AWS CREDENTIALS"
echo "-------------------"
search_pattern "AKIA[0-9A-Z]{16}" "AWS Access Key IDs" "HIGH"
search_pattern "aws_secret_access_key" "AWS secret access keys" "HIGH"

echo "7️⃣  PAYMENT AND SENSITIVE SERVICES"
echo "----------------------------------"
search_pattern "stripe" "Stripe payment references" "MEDIUM"
search_pattern "sk_live_" "Stripe live secret keys" "HIGH"
search_pattern "pk_live_" "Stripe live public keys" "MEDIUM"

echo "8️⃣  EMAIL AND SMTP"
echo "------------------"
search_pattern "smtp\." "SMTP server references" "MEDIUM"
search_pattern "smtpPassword\s*=\s*\"" "SMTP passwords" "HIGH"

echo ""
echo "================================"
echo "📊 SCAN SUMMARY"
echo "================================"
echo ""

if [ $ISSUES_FOUND -eq 0 ]; then
    echo -e "${GREEN}✅ EXCELLENT! No obvious security issues found.${NC}"
    echo ""
    echo "Your code appears clean, but remember to:"
    echo "  • Double-check any config files"
    echo "  • Review the full audit checklist"
    echo "  • Check for any custom credential storage"
else
    echo -e "${RED}⚠️  Found $ISSUES_FOUND potential security issue(s)${NC}"
    echo ""
    echo "REQUIRED ACTIONS:"
    echo "  1. Review each flagged line above"
    echo "  2. Move sensitive data to environment variables"
    echo "  3. Create config templates for required credentials"
    echo "  4. Update .gitignore to exclude credential files"
    echo "  5. Re-run this scanner to verify"
fi

echo ""
echo "================================"
echo "📋 NEXT STEPS"
echo "================================"
echo ""
echo "1. Review the security_audit.md file for complete checklist"
echo "2. Check for Resources and StreamingAssets folders"
echo "3. Verify .env files are gitignored"
echo "4. Create README.md with setup instructions"
echo "5. Run 'git status' to see what will be committed"
echo ""

# Check for common sensitive file types
echo "🔎 Checking for common sensitive file types..."
echo ""

if find . -name ".env" -type f | grep -q .; then
    echo -e "${RED}❌ Found .env file(s) - Ensure these are in .gitignore!${NC}"
    find . -name ".env" -type f
    echo ""
fi

if find . -name "secrets.json" -type f | grep -q .; then
    echo -e "${RED}❌ Found secrets.json file(s) - Ensure these are in .gitignore!${NC}"
    find . -name "secrets.json" -type f
    echo ""
fi

if find . -name "*.pem" -type f | grep -q .; then
    echo -e "${RED}❌ Found .pem file(s) - Ensure these are in .gitignore!${NC}"
    find . -name "*.pem" -type f
    echo ""
fi

echo "Scan complete! 🎉"
echo ""
