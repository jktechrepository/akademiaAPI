#!/bin/bash

# 📧 TEST D'ENVOI D'EMAIL - VÉRIFICATION DU NOUVEAU TEMPLATE
# Ce script envoie un email de test pour vérifier le nouveau template

BASE_URL="https://localhost:7104"
EMAIL="kangudjaobed66@gmail.com"
MOT_DE_PASSE="12345678"

echo "📧 TEST D'ENVOI D'EMAIL - NOUVEAU TEMPLATE"
echo "============================================"
echo ""

# Vérifier que l'API est en cours d'exécution
if ! curl -k -s -o /dev/null -w "%{http_code}" "$BASE_URL/api/Utilisateur" | grep -q "200\|401"; then
    echo "❌ L'API n'est pas accessible sur $BASE_URL"
    echo "   Veuillez démarrer l'API avec: dotnet run"
    exit 1
fi

echo "✅ API accessible"
echo ""

# Étape 1: Authentification
echo "🔐 Étape 1: Authentification..."
AUTH_RESPONSE=$(curl -k -s -X POST "$BASE_URL/api/Utilisateur/authentifier" \
    -H "Content-Type: application/json" \
    -d "{\"emailOuTelephone\":\"$EMAIL\",\"motDePasse\":\"$MOT_DE_PASSE\"}")

TOKEN=$(echo "$AUTH_RESPONSE" | sed -n 's/.*"accessToken":"\([^"]*\)".*/\1/p')

if command -v jq &> /dev/null; then
    TOKEN=$(echo "$AUTH_RESPONSE" | jq -r '.accessToken // empty' 2>/dev/null)
    USER_ID=$(echo "$AUTH_RESPONSE" | jq -r '.idUtilisateur // empty' 2>/dev/null)
fi

if [ -z "$TOKEN" ] || [ "$TOKEN" = "null" ] || [ "$TOKEN" = "" ]; then
    echo "❌ Échec de l'authentification !"
    exit 1
fi

echo "✅ Authentification réussie !"
echo "   ID Utilisateur: ${USER_ID:-3}"
echo ""

# Étape 2: Créer un utilisateur de test pour déclencher l'envoi d'email
echo "📤 Étape 2: Création d'un utilisateur de test (déclenche l'envoi d'email)..."
echo ""

# Générer un email unique pour le test
TEST_EMAIL="test-template-$(date +%s)@akademia-test.cd"
TEST_USERNAME="testuser$(date +%s)"

BODY_USER=$(cat <<EOF
{
  "nomUtilisateur": "Test",
  "postNomUtilisateur": "Template",
  "prenomUtilisateur": "Email",
  "email": "$TEST_EMAIL",
  "telephone": "+243900000000",
  "motDePasse": "Test123456",
  "idRole": 2,
  "idUniversite": 2
}
EOF
)

RESPONSE=$(curl -k -s -w "\n%{http_code}" -X POST "$BASE_URL/api/Utilisateur" \
    -H "Content-Type: application/json" \
    -H "Authorization: Bearer $TOKEN" \
    -d "$BODY_USER")

HTTP_CODE=$(echo "$RESPONSE" | tail -n 1)
BODY_RESPONSE=$(echo "$RESPONSE" | sed '$d')

if [ "$HTTP_CODE" -eq 200 ] || [ "$HTTP_CODE" -eq 201 ]; then
    echo "✅ Utilisateur créé avec succès !"
    echo "   Email de test: $TEST_EMAIL"
    echo ""
    echo "📧 Un email de bienvenue devrait avoir été envoyé à: $TEST_EMAIL"
    echo ""
    echo "💡 Vérifiez votre boîte mail pour voir le nouveau template !"
    echo ""
    echo "📋 Caractéristiques du nouveau template:"
    echo "   ✅ Header sombre avec logo AKADEMIA"
    echo "   ✅ Mot de passe affiché en grand (32px, gras)"
    echo "   ✅ Style AWS-like (couleurs #232f3e, #f8f9fa)"
    echo "   ✅ Section d'identifiants bien structurée"
    echo "   ✅ Warning box jaune pour le changement de mot de passe"
else
    echo "❌ Erreur lors de la création de l'utilisateur"
    echo "   Code HTTP: $HTTP_CODE"
    echo "   Réponse: $BODY_RESPONSE"
fi

echo ""
echo "✅ Test terminé !"


