#!/bin/bash

# 🧪 TEST RAPIDE DES NOUVEAUX TEMPLATES D'EMAIL
# Script simplifié pour tester rapidement

echo "🧪 TEST RAPIDE - NOUVEAUX TEMPLATES D'EMAIL"
echo "==========================================="
echo ""

BASE_URL="https://localhost:7104"
TIMESTAMP=$(date +%s)
RANDOM_ID=$(shuf -i 1000-9999 -n 1)

# Demander l'email de test
echo "📧 Entrez votre email pour recevoir l'email de test:"
read -r EMAIL_TEST

if [ -z "$EMAIL_TEST" ]; then
    echo "❌ Email requis !"
    exit 1
fi

# Demander le token (optionnel)
echo ""
echo "🔑 Entrez votre token JWT (ou appuyez sur Entrée pour ignorer):"
read -r TOKEN

echo ""
echo "🚀 Création d'un utilisateur de test..."
echo ""

# Préparer le body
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

# Préparer les headers
HEADERS=(-H "Content-Type: application/json")
if [ -n "$TOKEN" ]; then
    HEADERS+=(-H "Authorization: Bearer $TOKEN")
fi

# Envoyer la requête
RESPONSE=$(curl -k -s -w "\n%{http_code}" -X POST "$BASE_URL/api/Utilisateur" \
    "${HEADERS[@]}" \
    -d "$BODY")

HTTP_CODE=$(echo "$RESPONSE" | tail -n 1)
BODY_RESPONSE=$(echo "$RESPONSE" | sed '$d')

echo "📊 Code HTTP: $HTTP_CODE"
echo ""

if [ "$HTTP_CODE" -eq 200 ] || [ "$HTTP_CODE" -eq 201 ]; then
    echo "✅ Utilisateur créé avec succès !"
    echo ""
    echo "📧 Vérifiez votre boîte de réception: $EMAIL_TEST"
    echo ""
    echo "🎨 Éléments à vérifier dans l'email:"
    echo "   ✓ Header gris foncé avec logo 'AKADEMIA' en blanc"
    echo "   ✓ Titre 'Bienvenue sur Akademia' en grand et en gras"
    echo "   ✓ Mot de passe affiché en TRÈS GRAND (32px) et en gras"
    echo "   ✓ Design épuré et professionnel (style AWS)"
    echo "   ✓ Footer avec messages de sécurité"
    echo ""
    echo "💡 Si vous ne voyez pas l'email:"
    echo "   1. Vérifiez le dossier spam"
    echo "   2. Attendez quelques secondes (envoi asynchrone)"
    echo "   3. Vérifiez les logs: tail -f logs/log-*.txt"
else
    echo "❌ Erreur lors de la création"
    echo "Réponse: $BODY_RESPONSE"
    echo ""
    echo "💡 Si erreur 401 (Unauthorized), vous devez fournir un token JWT valide"
    echo "   Obtenez un token avec:"
    echo "   curl -k -X POST $BASE_URL/api/Utilisateur/authentifier \\"
    echo "     -H 'Content-Type: application/json' \\"
    echo "     -d '{\"emailOuTelephone\":\"votre.email@example.com\",\"motDePasse\":\"votre.mot.de.passe\"}'"
fi

echo ""
echo "✅ Test terminé !"








