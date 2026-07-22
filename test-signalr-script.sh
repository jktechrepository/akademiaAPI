#!/bin/bash

# 🔔 SCRIPT DE TEST SIGNALR - AKADEMIA
# Ce script teste l'envoi de notifications via SignalR

BASE_URL="https://localhost:7104"
EMAIL="kangudjaobed66@gmail.com"
MOT_DE_PASSE="12345678"

echo "🔔 TEST SIGNALR - ENVOI DE NOTIFICATIONS"
echo "=========================================="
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

ID_DESTINATAIRE=${USER_ID:-3}

# Étape 2: Envoyer une notification (qui sera envoyée via SignalR)
echo "📤 Étape 2: Envoi d'une notification..."
echo ""

BODY_NOTIF=$(cat <<EOF
{
  "titre": "Test SignalR - $(date '+%H:%M:%S')",
  "contenu": "Cette notification est envoyée via SignalR en temps réel ! Si vous êtes connecté au hub, vous devriez la recevoir instantanément.",
  "typeNotification": "info",
  "idDestinataire": $ID_DESTINATAIRE,
  "icone": "🔔",
  "lienAction": "/notifications"
}
EOF
)

RESPONSE=$(curl -k -s -w "\n%{http_code}" -X POST "$BASE_URL/api/Notification" \
    -H "Content-Type: application/json" \
    -H "Authorization: Bearer $TOKEN" \
    -d "$BODY_NOTIF")

HTTP_CODE=$(echo "$RESPONSE" | tail -n 1)
BODY_RESPONSE=$(echo "$RESPONSE" | sed '$d')

if [ "$HTTP_CODE" -eq 200 ] || [ "$HTTP_CODE" -eq 201 ]; then
    echo "✅ Notification créée avec succès !"
    NOTIF_ID=$(echo "$BODY_RESPONSE" | grep -o '"idNotification":[0-9]*' | grep -o '[0-9]*' | head -1)
    echo "   ID Notification: $NOTIF_ID"
    echo ""
    echo "💡 Si vous êtes connecté au hub SignalR, vous devriez recevoir cette notification en temps réel !"
    echo ""
    echo "📋 Pour tester:"
    echo "   1. Ouvrez test-signalr-complet.html dans votre navigateur"
    echo "   2. Authentifiez-vous avec les mêmes identifiants"
    echo "   3. Connectez-vous à SignalR"
    echo "   4. Exécutez ce script à nouveau pour envoyer une nouvelle notification"
else
    echo "❌ Erreur lors de la création de la notification"
    echo "   Code HTTP: $HTTP_CODE"
    echo "   Réponse: $BODY_RESPONSE"
fi

echo ""
echo "✅ Test terminé !"


