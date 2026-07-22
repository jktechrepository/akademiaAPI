#!/bin/bash

echo "📧 TEST EMAIL - TEMPLATE AWS"
echo "============================================"
echo ""

# Configuration
BASE_URL="https://localhost:7104"
EMAIL_TEST="kangudjaobed66@gmail.com"
EMAIL_ADMIN="kangudjaobed66@gmail.com"
PASSWORD="12345678"

# Ignorer les erreurs SSL
CURL_OPTS="-k"

echo "🔐 Étape 1: Authentification..."
AUTH_RESPONSE=$(curl $CURL_OPTS -s -X POST "$BASE_URL/api/Utilisateur/Authentifier" \
  -H "Content-Type: application/json" \
  -d "{
    \"emailOuTelephone\": \"$EMAIL_ADMIN\",
    \"motDePasse\": \"$PASSWORD\"
  }")

# Extraire le token
TOKEN=$(echo $AUTH_RESPONSE | grep -o '"accessToken":"[^"]*' | cut -d'"' -f4)
ID_USER=$(echo $AUTH_RESPONSE | grep -o '"idUtilisateur":[0-9]*' | cut -d':' -f2)

if [ -z "$TOKEN" ]; then
  echo "❌ Échec de l'authentification"
  echo "Réponse: $AUTH_RESPONSE"
  exit 1
fi

echo "✅ Authentification réussie !"
echo "   ID Utilisateur: $ID_USER"
echo ""

echo "📤 Étape 2: Création d'un utilisateur de test (déclenche l'envoi d'email)..."
echo ""

# Générer un email unique
TIMESTAMP=$(date +%s)
EMAIL_TEST_USER="test-aws-$TIMESTAMP@akademia-test.cd"

# Créer un utilisateur de test
CREATE_RESPONSE=$(curl $CURL_OPTS -s -X POST "$BASE_URL/api/Utilisateur" \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN" \
  -d "{
    \"prenomUtilisateur\": \"Test\",
    \"nomUtilisateur\": \"AWS\",
    \"postNomUtilisateur\": \"Template\",
    \"email\": \"$EMAIL_TEST_USER\",
    \"telephone\": \"+243900000000\",
    \"dateNaissance\": \"1990-01-01\",
    \"genre\": \"M\",
    \"idRole\": 2,
    \"idUniversite\": 1
  }")

if echo "$CREATE_RESPONSE" | grep -q "IdUtilisateur"; then
  echo "✅ Utilisateur créé avec succès !"
  echo "   Email de test: $EMAIL_TEST_USER"
  echo ""
  echo "📧 Un email de bienvenue devrait avoir été envoyé avec le NOUVEAU TEMPLATE AWS !"
  echo ""
  echo "💡 Vérifiez votre boîte mail pour voir le nouveau template !"
  echo ""
  echo "📋 Caractéristiques du nouveau template AWS:"
  echo "   ✅ Fond gris clair (#F8F8F8) comme AWS"
  echo "   ✅ Header sombre (#232F3E) avec logo AKADEMIA"
  echo "   ✅ Liste à puces des avantages"
  echo "   ✅ Section d'identifiants dans une boîte blanche"
  echo "   ✅ Bouton d'action centré 'Connexion à Akademia'"
  echo "   ✅ Style épuré et professionnel inspiré d'AWS"
  echo ""
  echo "⚠️  NOTE: Si vous voyez encore l'ancien template texte brut,"
  echo "   c'est que votre client email affiche la version texte brut."
  echo "   Essayez de forcer l'affichage HTML dans votre client email."
else
  echo "❌ Échec de la création de l'utilisateur"
  echo "Réponse: $CREATE_RESPONSE"
  exit 1
fi

echo ""
echo "✅ Test terminé !"
