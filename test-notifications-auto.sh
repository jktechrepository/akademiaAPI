#!/bin/bash

# 🔔 TEST AUTOMATISÉ DES NOTIFICATIONS AKADEMIA
# Avec authentification automatique

BASE_URL="https://localhost:7104"
EMAIL="kangudjaobed66@gmail.com"
MOT_DE_PASSE="12345678"

echo "🔔 TEST AUTOMATISÉ - SYSTÈME DE NOTIFICATIONS"
echo "=============================================="
echo ""

# Étape 1: Authentification
echo "🔐 Étape 1: Authentification..."
echo "   Email: $EMAIL"
echo ""

AUTH_RESPONSE=$(curl -k -s -X POST "$BASE_URL/api/Utilisateur/authentifier" \
    -H "Content-Type: application/json" \
    -d "{\"emailOuTelephone\":\"$EMAIL\",\"motDePasse\":\"$MOT_DE_PASSE\"}")

# Extraire le token JWT (méthode plus robuste)
TOKEN=$(echo "$AUTH_RESPONSE" | sed -n 's/.*"accessToken":"\([^"]*\)".*/\1/p')
USER_ID=$(echo "$AUTH_RESPONSE" | sed -n 's/.*"idUtilisateur":\([0-9]*\).*/\1/p' | head -1)

# Si jq est disponible, utiliser jq pour une extraction plus fiable
if command -v jq &> /dev/null; then
    TOKEN=$(echo "$AUTH_RESPONSE" | jq -r '.accessToken // empty' 2>/dev/null)
    USER_ID=$(echo "$AUTH_RESPONSE" | jq -r '.idUtilisateur // empty' 2>/dev/null)
fi

if [ -z "$TOKEN" ] || [ "$TOKEN" = "null" ] || [ "$TOKEN" = "" ]; then
    echo "❌ Échec de l'authentification !"
    echo "   Réponse (premiers 500 caractères): $(echo "$AUTH_RESPONSE" | head -c 500)..."
    exit 1
fi

echo "✅ Authentification réussie !"
echo "   ID Utilisateur: $USER_ID"
echo ""

# Utiliser l'ID de l'utilisateur connecté comme destinataire
ID_DESTINATAIRE=${USER_ID:-1}

echo "🚀 Démarrage des tests..."
echo ""

# Test 1: Créer une notification en BDD
echo "📝 Test 1: Création d'une notification en base de données..."
echo ""

BODY_NOTIF=$(cat <<EOF
{
  "titre": "Test de notification automatique",
  "contenu": "Ceci est un test de notification depuis le script automatisé - $(date '+%Y-%m-%d %H:%M:%S')",
  "typeNotification": "info",
  "idDestinataire": $ID_DESTINATAIRE,
  "icone": "🔔",
  "lienAction": "/notifications"
}
EOF
)

RESPONSE1=$(curl -k -s -w "\n%{http_code}" -X POST "$BASE_URL/api/Notification" \
    -H "Content-Type: application/json" \
    -H "Authorization: Bearer $TOKEN" \
    -d "$BODY_NOTIF")

HTTP_CODE1=$(echo "$RESPONSE1" | tail -n 1)
BODY_RESPONSE1=$(echo "$RESPONSE1" | sed '$d')

if [ "$HTTP_CODE1" -eq 200 ] || [ "$HTTP_CODE1" -eq 201 ]; then
    echo "✅ Notification créée en BDD avec succès"
    NOTIF_ID=$(echo "$BODY_RESPONSE1" | grep -o '"idNotification":[0-9]*' | grep -o '[0-9]*' | head -1)
    echo "   ID Notification: $NOTIF_ID"
else
    echo "❌ Erreur lors de la création de la notification"
    echo "   Code HTTP: $HTTP_CODE1"
    echo "   Réponse: $BODY_RESPONSE1"
    NOTIF_ID=""
fi

echo ""

# Test 2: Récupérer les notifications non lues
echo "📬 Test 2: Récupération des notifications non lues..."
echo ""

RESPONSE2=$(curl -k -s -w "\n%{http_code}" -X GET "$BASE_URL/api/Notification/destinataire/$ID_DESTINATAIRE/non-lues" \
    -H "Authorization: Bearer $TOKEN")

HTTP_CODE2=$(echo "$RESPONSE2" | tail -n 1)
BODY_RESPONSE2=$(echo "$RESPONSE2" | sed '$d')

if [ "$HTTP_CODE2" -eq 200 ]; then
    echo "✅ Notifications non lues récupérées"
    COUNT=$(echo "$BODY_RESPONSE2" | grep -o '"idNotification"' | wc -l | tr -d ' ')
    echo "   Nombre de notifications non lues: $COUNT"
    if [ "$COUNT" -gt 0 ]; then
        echo "   Aperçu: $(echo "$BODY_RESPONSE2" | head -c 200)..."
    fi
else
    echo "❌ Erreur lors de la récupération"
    echo "   Code HTTP: $HTTP_CODE2"
fi

echo ""

# Test 3: Envoyer une notification push (si FCM configuré)
echo "📱 Test 3: Envoi d'une notification push (Firebase FCM)..."
echo ""

BODY_PUSH=$(cat <<EOF
{
  "titre": "Test Push Notification Automatique",
  "corps": "Ceci est un test de notification push - $(date '+%H:%M:%S')",
  "donnees": {
    "type": "test",
    "action": "open_notification",
    "timestamp": "$(date +%s)"
  }
}
EOF
)

RESPONSE3=$(curl -k -s -w "\n%{http_code}" -X POST "$BASE_URL/api/NotificationPush/utilisateur/$ID_DESTINATAIRE" \
    -H "Content-Type: application/json" \
    -H "Authorization: Bearer $TOKEN" \
    -d "$BODY_PUSH")

HTTP_CODE3=$(echo "$RESPONSE3" | tail -n 1)
BODY_RESPONSE3=$(echo "$RESPONSE3" | sed '$d')

if [ "$HTTP_CODE3" -eq 200 ]; then
    echo "✅ Notification push envoyée"
    echo "   Réponse: $BODY_RESPONSE3"
else
    echo "⚠️  Notification push non envoyée (peut être normal si aucun device enregistré)"
    echo "   Code HTTP: $HTTP_CODE3"
    echo "   Réponse: $BODY_RESPONSE3"
fi

echo ""

# Test 4: Marquer une notification comme lue (si une notification existe)
if [ -n "$NOTIF_ID" ]; then
    echo "✅ Test 4: Marquage d'une notification comme lue..."
    echo ""
    
    RESPONSE4=$(curl -k -s -w "\n%{http_code}" -X PUT "$BASE_URL/api/Notification/$NOTIF_ID/marquer-lue" \
        -H "Authorization: Bearer $TOKEN")
    
    HTTP_CODE4=$(echo "$RESPONSE4" | tail -n 1)
    
    if [ "$HTTP_CODE4" -eq 200 ] || [ "$HTTP_CODE4" -eq 204 ]; then
        echo "✅ Notification marquée comme lue"
    else
        echo "❌ Erreur lors du marquage"
        echo "   Code HTTP: $HTTP_CODE4"
    fi
    echo ""
fi

# Test 5: Récupérer toutes les notifications du destinataire
echo "📋 Test 5: Récupération de toutes les notifications..."
echo ""

RESPONSE5=$(curl -k -s -w "\n%{http_code}" -X GET "$BASE_URL/api/Notification/destinataire/$ID_DESTINATAIRE" \
    -H "Authorization: Bearer $TOKEN")

HTTP_CODE5=$(echo "$RESPONSE5" | tail -n 1)
BODY_RESPONSE5=$(echo "$RESPONSE5" | sed '$d')

if [ "$HTTP_CODE5" -eq 200 ]; then
    TOTAL_COUNT=$(echo "$BODY_RESPONSE5" | grep -o '"idNotification"' | wc -l | tr -d ' ')
    echo "✅ Toutes les notifications récupérées"
    echo "   Nombre total de notifications: $TOTAL_COUNT"
else
    echo "❌ Erreur lors de la récupération"
    echo "   Code HTTP: $HTTP_CODE5"
fi

echo ""

# Résumé
echo "═══════════════════════════════════════════════════════════"
echo "📊 RÉSUMÉ DES TESTS"
echo "═══════════════════════════════════════════════════════════"
echo ""
echo "✅ Test 1: Création notification BDD - $([ "$HTTP_CODE1" -eq 200 ] || [ "$HTTP_CODE1" -eq 201 ] && echo "✅ SUCCÈS" || echo "❌ ÉCHEC")"
echo "✅ Test 2: Récupération notifications non lues - $([ "$HTTP_CODE2" -eq 200 ] && echo "✅ SUCCÈS" || echo "❌ ÉCHEC")"
echo "✅ Test 3: Notification push FCM - $([ "$HTTP_CODE3" -eq 200 ] && echo "✅ SUCCÈS" || echo "⚠️  ÉCHEC (normal si pas de device)")"
if [ -n "$NOTIF_ID" ]; then
    echo "✅ Test 4: Marquage comme lue - $([ "$HTTP_CODE4" -eq 200 ] || [ "$HTTP_CODE4" -eq 204 ] && echo "✅ SUCCÈS" || echo "❌ ÉCHEC")"
fi
echo "✅ Test 5: Récupération toutes notifications - $([ "$HTTP_CODE5" -eq 200 ] && echo "✅ SUCCÈS" || echo "❌ ÉCHEC")"
echo ""
echo "💡 Pour tester SignalR (temps réel), utilisez un client web"
echo "   Hub URL: wss://localhost:7104/hubs/notifications"
echo "   Token: $TOKEN"
echo ""
echo "✅ Tests terminés !"
