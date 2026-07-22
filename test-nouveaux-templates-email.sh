#!/bin/bash

# 🧪 TEST DES NOUVEAUX TEMPLATES D'EMAIL
# Ce script teste les nouveaux templates d'email avec le design AWS-like

echo "🧪 TEST DES NOUVEAUX TEMPLATES D'EMAIL"
echo "========================================"
echo ""

# Configuration
BASE_URL="https://localhost:7104"
TIMESTAMP=$(date +%s)
RANDOM_ID=$(shuf -i 1000-9999 -n 1)

# Demander le token JWT
echo "📝 Entrez votre token JWT (ou laissez vide pour ignorer l'auth):"
read -r TOKEN

# Demander l'email de test
echo ""
echo "📧 Entrez l'email de test pour recevoir l'email avec le nouveau design:"
read -r EMAIL_TEST

if [ -z "$EMAIL_TEST" ]; then
    echo "❌ Email requis pour le test !"
    exit 1
fi

# Préparer les headers
HEADERS=(
    -H "Content-Type: application/json"
)

if [ -n "$TOKEN" ]; then
    HEADERS+=(-H "Authorization: Bearer $TOKEN")
fi

# Préparer le body pour créer un utilisateur
BODY=$(cat <<EOF
{
  "nomUtilisateur": "Test",
  "postNomUtilisateur": "Email",
  "prenomUtilisateur": "Template",
  "email": "$EMAIL_TEST",
  "telephone": "+243900000000",
  "motDePasse": "TestPass${RANDOM_ID}",
  "genre": "M",
  "dateNaissance": "1990-01-01",
  "idRole": 2,
  "idUniversite": 1,
  "province": "Kinshasa",
  "ville": "Kinshasa",
  "commune": "Ngaliema",
  "statut": true
}
EOF
)

echo ""
echo "🚀 Envoi de la requête pour créer un utilisateur..."
echo "📧 Email de destination: $EMAIL_TEST"
echo ""

# Envoyer la requête
RESPONSE=$(curl -s -k -X POST "$BASE_URL/api/Utilisateur" \
    "${HEADERS[@]}" \
    -d "$BODY" \
    -w "\n%{http_code}")

# Extraire le code HTTP (dernière ligne)
HTTP_CODE=$(echo "$RESPONSE" | tail -n 1)
BODY_RESPONSE=$(echo "$RESPONSE" | sed '$d')

echo "📊 Réponse HTTP: $HTTP_CODE"
echo ""

if [ "$HTTP_CODE" -eq 200 ] || [ "$HTTP_CODE" -eq 201 ]; then
    echo "✅ Utilisateur créé avec succès !"
    echo ""
    echo "📧 Vérifiez votre boîte de réception ($EMAIL_TEST) pour voir le nouveau design d'email."
    echo ""
    echo "🎨 Éléments à vérifier dans l'email:"
    echo "   - Header gris foncé avec logo 'AKADEMIA' en blanc"
    echo "   - Titre 'Bienvenue sur Akademia' en grand et en gras"
    echo "   - Mot de passe affiché en très grand (32px) et en gras"
    echo "   - Design épuré et professionnel"
    echo "   - Footer avec messages de sécurité"
    echo ""
    echo "📝 Si vous ne voyez pas l'email:"
    echo "   1. Vérifiez le dossier spam"
    echo "   2. Vérifiez les logs de l'application"
    echo "   3. Vérifiez la configuration SMTP dans appsettings.json"
else
    echo "❌ Erreur lors de la création de l'utilisateur"
    echo "Réponse: $BODY_RESPONSE"
    exit 1
fi

echo ""
echo "✅ Test terminé !"








