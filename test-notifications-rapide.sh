#!/bin/bash

# 🔔 TEST RAPIDE DES NOTIFICATIONS AKADEMIA
# Script simplifié pour tester les notifications

echo "🔔 TEST RAPIDE - SYSTÈME DE NOTIFICATIONS"
echo "=========================================="
echo ""

BASE_URL="https://localhost:7104"

# Option d'authentification automatique
echo "🔐 AUTHENTIFICATION"
echo "-------------------"
echo ""
echo "Choisissez une option:"
echo "  1) Utiliser un token JWT existant"
echo "  2) S'authentifier automatiquement (email/mot de passe)"
echo ""
read -p "Votre choix (1 ou 2, défaut: 1): " CHOIX_AUTH
CHOIX_AUTH=${CHOIX_AUTH:-1}

if [ "$CHOIX_AUTH" = "2" ]; then
    echo ""
    echo "📧 Entrez votre email ou nom d'utilisateur:"
    read -r EMAIL
    echo "🔒 Entrez votre mot de passe:"
    read -rs MOT_DE_PASSE
    echo ""
    
    echo "⏳ Authentification en cours..."
    AUTH_RESPONSE=$(curl -k -s -X POST "$BASE_URL/api/Utilisateur/authentifier" \
        -H "Content-Type: application/json" \
        -d "{\"emailOuTelephone\":\"$EMAIL\",\"motDePasse\":\"$MOT_DE_PASSE\"}")
    
    TOKEN=$(echo "$AUTH_RESPONSE" | grep -o '"accessToken":"[^"]*' | cut -d'"' -f4)
    
    if [ -z "$TOKEN" ]; then
        echo "❌ Échec de l'authentification !"
        echo "   Réponse: $AUTH_RESPONSE"
        exit 1
    fi
    
    echo "✅ Authentification réussie !"
else
    echo ""
    echo "🔑 Entrez votre token JWT:"
    read -r TOKEN
    
    if [ -z "$TOKEN" ]; then
        echo "❌ Token requis !"
        exit 1
    fi
fi

# Demander l'ID du destinataire
echo ""
echo "👤 Entrez l'ID de l'utilisateur destinataire (ou appuyez sur Entrée pour utiliser l'ID 1):"
read -r ID_DESTINATAIRE

if [ -z "$ID_DESTINATAIRE" ]; then
    ID_DESTINATAIRE=1
fi

echo ""
echo "🚀 Test des notifications..."
echo ""

# Test 1: Créer une notification en BDD
echo "📝 Test 1: Création d'une notification en base de données..."
echo ""

BODY_NOTIF=$(cat <<EOF
{
  "titre": "Test de notification",
  "contenu": "Ceci est un test de notification depuis le script de test rapide",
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
  "titre": "Test Push Notification",
  "corps": "Ceci est un test de notification push",
  "donnees": {
    "type": "test",
    "action": "open_notification"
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

# Résumé
echo "═══════════════════════════════════════════════════════════"
echo "📊 RÉSUMÉ DES TESTS"
echo "═══════════════════════════════════════════════════════════"
echo ""
echo "✅ Test 1: Création notification BDD - $([ "$HTTP_CODE1" -eq 200 ] || [ "$HTTP_CODE1" -eq 201 ] && echo "SUCCÈS" || echo "ÉCHEC")"
echo "✅ Test 2: Récupération notifications - $([ "$HTTP_CODE2" -eq 200 ] && echo "SUCCÈS" || echo "ÉCHEC")"
echo "✅ Test 3: Notification push FCM - $([ "$HTTP_CODE3" -eq 200 ] && echo "SUCCÈS" || echo "ÉCHEC (normal si pas de device)")"
if [ -n "$NOTIF_ID" ]; then
    echo "✅ Test 4: Marquage comme lue - $([ "$HTTP_CODE4" -eq 200 ] || [ "$HTTP_CODE4" -eq 204 ] && echo "SUCCÈS" || echo "ÉCHEC")"
fi
echo ""
echo "💡 Pour tester SignalR (temps réel), utilisez un client web"
echo "   Hub URL: wss://localhost:7104/hubs/notifications"
echo ""
echo "✅ Tests terminés !"







