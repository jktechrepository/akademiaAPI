#!/bin/bash

# Script de test pour vérifier la création d'une université avec le nouveau mot de passe "Admin"
# Identifiants Super-Admin fournis par l'utilisateur

echo "🎓 TEST DE CRÉATION D'UNIVERSITÉ - VÉRIFICATION MOT DE PASSE 'Admin'"
echo "===================================================================="
echo ""

# Configuration
API_URL="https://localhost:7104"
EMAIL="superadmin@akademia.cd"
MOT_DE_PASSE="Super-Admin"

# Couleurs
GREEN='\033[0;32m'
RED='\033[0;31m'
YELLOW='\033[1;33m'
NC='\033[0m' # No Color

echo "🔐 Étape 1: Authentification Super-Admin..."
AUTH_RESPONSE=$(curl -k -s -X POST "$API_URL/api/Utilisateur/Authentifier" \
  -H "Content-Type: application/json" \
  -d "{
    \"emailOuTelephone\": \"$EMAIL\",
    \"motDePasse\": \"$MOT_DE_PASSE\"
  }")

if echo "$AUTH_RESPONSE" | grep -q "accessToken"; then
    TOKEN=$(echo "$AUTH_RESPONSE" | grep -o '"accessToken":"[^"]*' | cut -d'"' -f4)
    USER_ID=$(echo "$AUTH_RESPONSE" | grep -o '"idUtilisateur":[0-9]*' | cut -d':' -f2)
    echo -e "${GREEN}✅ Authentification réussie !${NC}"
    echo "   Token: ${TOKEN:0:20}..."
    echo "   User ID: $USER_ID"
else
    echo -e "${RED}❌ Échec de l'authentification${NC}"
    echo "Réponse: $AUTH_RESPONSE"
    exit 1
fi

echo ""
echo "📤 Étape 2: Création d'une université de test..."
UNIVERSITE_NOM="Université Test Admin $(date +%s)"
UNIVERSITE_DATA=$(cat <<EOF
{
  "nomUniversite": "$UNIVERSITE_NOM",
  "description": "Université de test pour vérifier le mot de passe Admin",
  "emailContact": "test-admin-$(date +%s)@akademia-test.cd",
  "telephone": "+243000000000",
  "siteWeb": "https://test.cd",
  "logo": "https://example.com/logo.png"
}
EOF
)

CREATE_RESPONSE=$(curl -k -s -X POST "$API_URL/api/Universite" \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN" \
  -d "$UNIVERSITE_DATA")

if echo "$CREATE_RESPONSE" | grep -q "universite"; then
    echo -e "${GREEN}✅ Université créée avec succès !${NC}"
    
    # Extraire les informations avec Python (méthode fiable)
    if command -v python3 &> /dev/null; then
        MOT_DE_PASSE_ADMIN=$(echo "$CREATE_RESPONSE" | python3 -c "import sys, json; data=json.load(sys.stdin); print(data.get('adminUser', {}).get('motDePasse', '') or '')" 2>/dev/null)
        EMAIL_ADMIN=$(echo "$CREATE_RESPONSE" | python3 -c "import sys, json; data=json.load(sys.stdin); print(data.get('adminUser', {}).get('email', '') or '')" 2>/dev/null)
        USERNAME_ADMIN=$(echo "$CREATE_RESPONSE" | python3 -c "import sys, json; data=json.load(sys.stdin); print(data.get('adminUser', {}).get('defaultUsername', '') or '')" 2>/dev/null)
    else
        # Fallback avec grep (moins fiable)
        MOT_DE_PASSE_ADMIN=$(echo "$CREATE_RESPONSE" | grep -oP '"motDePasse"\s*:\s*"\K[^"]*')
        EMAIL_ADMIN=$(echo "$CREATE_RESPONSE" | grep -oP '"email"\s*:\s*"\K[^"]*')
        USERNAME_ADMIN=$(echo "$CREATE_RESPONSE" | grep -oP '"defaultUsername"\s*:\s*"\K[^"]*')
    fi
    
    echo ""
    echo "📋 Informations de l'Admin créé automatiquement:"
    echo "   Email: $EMAIL_ADMIN"
    echo "   Username: $USERNAME_ADMIN"
    echo -e "   ${YELLOW}Mot de passe: $MOT_DE_PASSE_ADMIN${NC}"
    echo ""
    
    if [ "$MOT_DE_PASSE_ADMIN" = "Admin" ]; then
        echo -e "${GREEN}✅ SUCCÈS: Le mot de passe est bien 'Admin' comme attendu !${NC}"
    else
        echo -e "${RED}❌ ERREUR: Le mot de passe est '$MOT_DE_PASSE_ADMIN' au lieu de 'Admin'${NC}"
        exit 1
    fi
    
    echo ""
    echo "🧪 Étape 3: Test de connexion avec le nouveau compte Admin..."
    ADMIN_AUTH=$(curl -k -s -X POST "$API_URL/api/Utilisateur/Authentifier" \
      -H "Content-Type: application/json" \
      -d "{
        \"emailOuTelephone\": \"$EMAIL_ADMIN\",
        \"motDePasse\": \"$MOT_DE_PASSE_ADMIN\"
      }")
    
    if echo "$ADMIN_AUTH" | grep -q "accessToken"; then
        echo -e "${GREEN}✅ Connexion réussie avec le mot de passe 'Admin' !${NC}"
        
        # Vérifier si le changement de mot de passe est requis
        if echo "$ADMIN_AUTH" | grep -q "doitChangerMotDePasse"; then
            echo -e "${YELLOW}⚠️  Le système demande de changer le mot de passe (comme prévu)${NC}"
        fi
    else
        echo -e "${RED}❌ Échec de la connexion avec le mot de passe 'Admin'${NC}"
        echo "Réponse: $ADMIN_AUTH"
        exit 1
    fi
    
    echo ""
    echo "📊 Résumé complet de la réponse API:"
    if command -v python3 &> /dev/null; then
        echo "$CREATE_RESPONSE" | python3 -m json.tool 2>/dev/null || echo "$CREATE_RESPONSE"
    else
        echo "$CREATE_RESPONSE"
    fi
    
else
    echo -e "${RED}❌ Échec de la création de l'université${NC}"
    echo "Réponse: $CREATE_RESPONSE"
    exit 1
fi

echo ""
echo -e "${GREEN}✅ Test terminé avec succès !${NC}"
echo ""
echo "📝 Résumé:"
echo "   - Université créée: $UNIVERSITE_NOM"
echo "   - Admin créé automatiquement avec email: $EMAIL_ADMIN"
echo "   - Mot de passe utilisé: $MOT_DE_PASSE_ADMIN ✅"
echo "   - Connexion testée et fonctionnelle ✅"

