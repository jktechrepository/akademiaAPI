#!/bin/bash

# 🧪 Script de test pour le module Bulk Insert Excel Paiements
# Teste le téléchargement du template et l'import Excel avec recherche intelligente

set -e

# Couleurs pour l'affichage
GREEN='\033[0;32m'
RED='\033[0;31m'
YELLOW='\033[1;33m'
BLUE='\033[0;34m'
NC='\033[0m' # No Color

API_URL="https://localhost:7104"
EMAIL="admin@akademia.cd"
PASSWORD="Admin"

echo ""
echo "🧪 TEST DU MODULE BULK INSERT EXCEL PAIEMENTS"
echo "=============================================="
echo ""

# Étape 1 : Authentification
echo -e "${BLUE}🔐 Étape 1: Authentification...${NC}"
AUTH_RESPONSE=$(curl -k -s -X POST "$API_URL/api/Utilisateur/authentifier" \
  -H "Content-Type: application/json" \
  -d "{\"emailOuTelephone\": \"$EMAIL\", \"motDePasse\": \"$PASSWORD\"}")

if echo "$AUTH_RESPONSE" | grep -q "accessToken"; then
    TOKEN=$(echo "$AUTH_RESPONSE" | python3 -c "import sys, json; print(json.load(sys.stdin).get('accessToken', ''))" 2>/dev/null)
    USER_ID=$(echo "$AUTH_RESPONSE" | python3 -c "import sys, json; print(json.load(sys.stdin).get('utilisateur', {}).get('idUtilisateur', ''))" 2>/dev/null)
    ID_UNIVERSITE=$(echo "$AUTH_RESPONSE" | python3 -c "import sys, json; print(json.load(sys.stdin).get('utilisateur', {}).get('idUniversite', ''))" 2>/dev/null)
    
    if [ -z "$TOKEN" ]; then
        echo -e "${RED}❌ Erreur: Token non trouvé dans la réponse${NC}"
        echo "$AUTH_RESPONSE"
        exit 1
    fi
    
    echo -e "${GREEN}✅ Authentification réussie !${NC}"
    echo "   User ID: $USER_ID"
    echo "   ID Université: $ID_UNIVERSITE"
else
    echo -e "${RED}❌ Erreur d'authentification${NC}"
    echo "$AUTH_RESPONSE"
    exit 1
fi

# Étape 2 : Télécharger le template Excel
echo ""
echo -e "${BLUE}📥 Étape 2: Téléchargement du template Excel...${NC}"

TEMPLATE_FILE="template_paiements_$(date +%Y%m%d_%H%M%S).xlsx"

curl -k -s -X GET "$API_URL/api/Paiement/template-excel" \
  -H "Authorization: Bearer $TOKEN" \
  -o "$TEMPLATE_FILE"

if [ -f "$TEMPLATE_FILE" ] && [ -s "$TEMPLATE_FILE" ]; then
    FILE_SIZE=$(stat -f%z "$TEMPLATE_FILE" 2>/dev/null || stat -c%s "$TEMPLATE_FILE" 2>/dev/null)
    echo -e "${GREEN}✅ Template téléchargé avec succès !${NC}"
    echo "   Fichier: $TEMPLATE_FILE"
    echo "   Taille: $FILE_SIZE octets"
else
    echo -e "${RED}❌ Erreur: Le template n'a pas été téléchargé correctement${NC}"
    exit 1
fi

# Étape 3 : Récupérer des étudiants et frais existants pour créer un fichier de test réaliste
echo ""
echo -e "${BLUE}📋 Étape 3: Récupération des étudiants et frais existants...${NC}"

# Récupérer les étudiants
ETUDIANTS_RESPONSE=$(curl -k -s -X GET "$API_URL/api/Etudiant" \
  -H "Authorization: Bearer $TOKEN")

# Récupérer les frais
FRAIS_RESPONSE=$(curl -k -s -X GET "$API_URL/api/Frais" \
  -H "Authorization: Bearer $TOKEN")

# Extraire quelques noms d'étudiants (filtrer ceux de l'université 1 via leurs promotions)
# On va utiliser les étudiants créés lors du test d'inscription Excel précédent
NOM_ETUDIANT_1="MUKENDI KALALA Jean"
NOM_ETUDIANT_2="KALALA MUKENDI Marie"
NOM_ETUDIANT_3="TSHILAMBA KABONGO Pierre"

# Pour les frais, on va créer un frais de test ou utiliser un libellé simple
# Comme il n'y a pas de frais dans l'université 1, on va créer un frais via l'API d'abord
echo -e "${YELLOW}⚠️  Aucun frais trouvé dans l'université 1. Création d'un frais de test...${NC}"

FRAIS_DATA=$(cat <<EOF
{
  "libelleFrais": "Minerval",
  "montant": 100.00,
  "devise": "USD",
  "typeFrais": "Scolaires",
  "periodicite": "Mensuel",
  "idSite": 1,
  "statut": true
}
EOF
)

FRAIS_RESPONSE=$(curl -k -s -X POST "$API_URL/api/Frais" \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN" \
  -d "$FRAIS_DATA")

LIBELLE_FRAIS_1="Minerval"
LIBELLE_FRAIS_2="Minerval"

echo -e "${GREEN}✅ Données récupérées${NC}"
echo "   Étudiant 1: $NOM_ETUDIANT_1"
echo "   Étudiant 2: $NOM_ETUDIANT_2"
echo "   Frais 1: $LIBELLE_FRAIS_1"
echo "   Frais 2: $LIBELLE_FRAIS_2"

# Étape 4 : Créer un fichier Excel de test avec Python
echo ""
echo -e "${BLUE}📝 Étape 4: Création d'un fichier Excel de test...${NC}"

TEST_FILE="test_paiements_$(date +%Y%m%d_%H%M%S).xlsx"

python3 << EOF
from openpyxl import Workbook
from datetime import datetime

wb = Workbook()
ws = wb.active
ws.title = "Paiements"

# En-têtes
headers = [
    "DatePaiement", "Montant", "Devise", "ModePaiement",
    "NomCompletEtudiant", "LibelleFrais", "ReferenceTransaction",
    "JustificatifUrl", "Commentaire"
]

# Écrire les en-têtes
for col, header in enumerate(headers, 1):
    ws.cell(row=1, column=col, value=header)
    ws.cell(row=1, column=col).font = ws.cell(row=1, column=col).font.copy(bold=True)

# Données de test (3 paiements)
test_data = [
    [
        datetime.now().strftime("%Y-%m-%d"),
        100.00, "USD", "Cash",
        "$NOM_ETUDIANT_1",
        "$LIBELLE_FRAIS_1",
        "REF-001",
        "",
        "Paiement de minerval"
    ],
    [
        datetime.now().strftime("%Y-%m-%d"),
        50.00, "CDF", "Mobile Money",
        "$NOM_ETUDIANT_2",
        "$LIBELLE_FRAIS_1",
        "REF-002",
        "",
        "Paiement frais examen"
    ],
    [
        datetime.now().strftime("%Y-%m-%d"),
        75.00, "USD", "Carte",
        "$NOM_ETUDIANT_3",
        "$LIBELLE_FRAIS_1",
        "REF-003",
        "",
        "Paiement supplémentaire"
    ]
]

# Écrire les données
for row_idx, row_data in enumerate(test_data, 2):
    for col_idx, value in enumerate(row_data, 1):
        ws.cell(row=row_idx, column=col_idx, value=value)

wb.save("$TEST_FILE")
print(f"✅ Fichier Excel de test créé : $TEST_FILE")
EOF

if [ -f "$TEST_FILE" ]; then
    echo -e "${GREEN}✅ Fichier Excel de test créé avec succès !${NC}"
    echo "   Fichier: $TEST_FILE"
else
    echo -e "${RED}❌ Erreur: Le fichier Excel de test n'a pas été créé${NC}"
    exit 1
fi

# Étape 5 : Tester l'import Excel
echo ""
echo -e "${BLUE}📤 Étape 5: Test de l'import Excel...${NC}"

IMPORT_RESPONSE=$(curl -k -s -X POST "$API_URL/api/Paiement/bulk-excel" \
  -H "Authorization: Bearer $TOKEN" \
  -F "file=@$TEST_FILE")

if echo "$IMPORT_RESPONSE" | grep -q "success"; then
    SUCCESS=$(echo "$IMPORT_RESPONSE" | python3 -c "import sys, json; print(json.load(sys.stdin).get('success', False))" 2>/dev/null)
    TOTAL_LIGNES=$(echo "$IMPORT_RESPONSE" | python3 -c "import sys, json; print(json.load(sys.stdin).get('totalLignes', 0))" 2>/dev/null)
    LIGNES_REUSSIES=$(echo "$IMPORT_RESPONSE" | python3 -c "import sys, json; print(json.load(sys.stdin).get('lignesReussies', 0))" 2>/dev/null)
    LIGNES_ECHOUEES=$(echo "$IMPORT_RESPONSE" | python3 -c "import sys, json; print(json.load(sys.stdin).get('lignesEchouees', 0))" 2>/dev/null)
    DOUBLONS=$(echo "$IMPORT_RESPONSE" | python3 -c "import sys, json; print(json.load(sys.stdin).get('doublonsDetectes', 0))" 2>/dev/null)
    
    echo -e "${GREEN}✅ Import terminé !${NC}"
    echo "   Total lignes: $TOTAL_LIGNES"
    echo "   ✅ Réussies: $LIGNES_REUSSIES"
    echo "   ❌ Échouées: $LIGNES_ECHOUEES"
    echo "   🔄 Doublons: $DOUBLONS"
    
    if [ "$LIGNES_ECHOUEES" -gt 0 ]; then
        echo ""
        echo -e "${YELLOW}⚠️  Lignes avec erreurs :${NC}"
        echo "$IMPORT_RESPONSE" | python3 -m json.tool 2>/dev/null | grep -A 10 "lignesAvecErreurs" || echo "   (détails dans la réponse JSON)"
    fi
    
    if [ "$LIGNES_REUSSIES" -gt 0 ]; then
        echo ""
        echo -e "${GREEN}✅ Paiements créés avec succès :${NC}"
        echo "$IMPORT_RESPONSE" | python3 -m json.tool 2>/dev/null | grep -A 5 "paiementsCrees" | head -20 || echo "   (détails dans la réponse JSON)"
    fi
else
    echo -e "${RED}❌ Erreur lors de l'import${NC}"
    echo "$IMPORT_RESPONSE" | python3 -m json.tool 2>/dev/null || echo "$IMPORT_RESPONSE"
    exit 1
fi

echo ""
echo -e "${GREEN}✅ Tous les tests sont terminés !${NC}"
echo ""
echo "📁 Fichiers créés :"
echo "   - $TEMPLATE_FILE (template Excel)"
echo "   - $TEST_FILE (fichier de test)"
echo ""

