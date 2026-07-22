#!/bin/bash

# 🧪 Script de test pour le module Bulk Insert Excel
# Teste le téléchargement du template et l'import Excel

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
echo "🧪 TEST DU MODULE BULK INSERT EXCEL"
echo "===================================="
echo ""

# Étape 1 : Authentification
echo -e "${BLUE}🔐 Étape 1: Authentification...${NC}"
AUTH_RESPONSE=$(curl -k -s -X POST "$API_URL/api/Utilisateur/authentifier" \
  -H "Content-Type: application/json" \
  -d "{\"emailOuTelephone\": \"$EMAIL\", \"motDePasse\": \"$PASSWORD\"}")

if echo "$AUTH_RESPONSE" | grep -q "accessToken"; then
    TOKEN=$(echo "$AUTH_RESPONSE" | python3 -c "import sys, json; data=json.load(sys.stdin); print(data.get('accessToken', ''))" 2>/dev/null)
    USER_ID=$(echo "$AUTH_RESPONSE" | python3 -c "import sys, json; data=json.load(sys.stdin); print(data.get('utilisateur', {}).get('idUtilisateur', ''))" 2>/dev/null)
    ID_UNIVERSITE=$(echo "$AUTH_RESPONSE" | python3 -c "import sys, json; data=json.load(sys.stdin); print(data.get('utilisateur', {}).get('idUniversite', ''))" 2>/dev/null)
    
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

# Étape 2 : Récupérer les informations nécessaires (Site, Promotion, Année académique)
echo ""
echo -e "${BLUE}📋 Étape 2: Récupération des informations (Site, Promotion, Année académique)...${NC}"

# Récupérer les sites de l'université
SITES_RESPONSE=$(curl -k -s -X GET "$API_URL/api/Site/universite/$ID_UNIVERSITE" \
  -H "Authorization: Bearer $TOKEN")

ID_SITE=$(echo "$SITES_RESPONSE" | python3 -c "import sys, json; data=json.load(sys.stdin); print(data[0].get('idSite', '') if isinstance(data, list) and len(data) > 0 else '')" 2>/dev/null)
NOM_SITE=$(echo "$SITES_RESPONSE" | python3 -c "import sys, json; data=json.load(sys.stdin); print(data[0].get('nom', '') if isinstance(data, list) and len(data) > 0 else '')" 2>/dev/null)

if [ -z "$ID_SITE" ]; then
    echo -e "${RED}❌ Erreur: Aucun site trouvé pour l'université $ID_UNIVERSITE${NC}"
    exit 1
fi

echo -e "${GREEN}✅ Site trouvé : $NOM_SITE (ID: $ID_SITE)${NC}"

# Récupérer les promotions du site
PROMOTIONS_RESPONSE=$(curl -k -s -X GET "$API_URL/api/Promotion/site/$ID_SITE" \
  -H "Authorization: Bearer $TOKEN")

ID_PROMOTION=$(echo "$PROMOTIONS_RESPONSE" | python3 -c "import sys, json; data=json.load(sys.stdin); print(data[0].get('idPromotion', '') if isinstance(data, list) and len(data) > 0 else '')" 2>/dev/null)

if [ -z "$ID_PROMOTION" ]; then
    echo -e "${RED}❌ Erreur: Aucune promotion trouvée pour le site $ID_SITE${NC}"
    exit 1
fi

echo -e "${GREEN}✅ Promotion trouvée (ID: $ID_PROMOTION)${NC}"

# Récupérer les années académiques de l'université
ANNEES_RESPONSE=$(curl -k -s -X GET "$API_URL/api/AnneeAccademique/universite/$ID_UNIVERSITE" \
  -H "Authorization: Bearer $TOKEN")

ID_ANNEE=$(echo "$ANNEES_RESPONSE" | python3 -c "import sys, json; data=json.load(sys.stdin); print(data[0].get('idAnneeAccademique', '') if isinstance(data, list) and len(data) > 0 else '')" 2>/dev/null)

if [ -z "$ID_ANNEE" ]; then
    echo -e "${RED}❌ Erreur: Aucune année académique trouvée pour l'université $ID_UNIVERSITE${NC}"
    exit 1
fi

echo -e "${GREEN}✅ Année académique trouvée (ID: $ID_ANNEE)${NC}"

# Étape 3 : Télécharger le template Excel
echo ""
echo -e "${BLUE}📥 Étape 3: Téléchargement du template Excel...${NC}"

TEMPLATE_FILE="template_inscriptions_$(date +%Y%m%d_%H%M%S).xlsx"

curl -k -s -X GET "$API_URL/api/Inscription/template-excel" \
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

# Étape 4 : Créer un fichier Excel de test avec Python
echo ""
echo -e "${BLUE}📝 Étape 4: Création d'un fichier Excel de test...${NC}"

TEST_FILE="test_inscriptions_$(date +%Y%m%d_%H%M%S).xlsx"

python3 << EOF
from openpyxl import Workbook
from datetime import datetime, date

wb = Workbook()
ws = wb.active
ws.title = "Inscriptions"

# En-têtes
headers = [
    "DateInscription", "NomEtudiant", "PostnomEtudiant", "PrenomEtudiant",
    "GenreEtudiant", "DateNaissanceEtudiant", "LieuNaissanceEtudiant",
    "NationaliteEtudiant", "NomCompletTuteur", "GenreTuteur",
    "EmailTuteur", "TelephoneTuteur", "ProvinceEtudiant", "VilleEtudiant",
    "CommuneEtudiant", "QuartierEtudiant", "AvenueEtudiant", "NumeroEtudiant",
    "EmailEtudiant", "MatriculeEtudiant", "CommentaireEtudiant", "PhotoEtudiantUrl"
]

# Écrire les en-têtes
for col, header in enumerate(headers, 1):
    ws.cell(row=1, column=col, value=header)
    ws.cell(row=1, column=col).font = ws.cell(row=1, column=col).font.copy(bold=True)

# Données de test (3 étudiants)
test_data = [
    [
        datetime.now().strftime("%Y-%m-%d"),  # DateInscription
        "MUKENDI", "KALALA", "Jean", "M",
        date(2010, 5, 15), "Kinshasa", "Congolaise",
        "MUKENDI Pierre", "M", "pierre.mukendi@email.com", "+243900000000",
        "Kinshasa", "Kinshasa", "Gombe", "Centre-ville", "Avenue X", "123",
        "jean.mukendi@student.akademia.cd", "", "Allergie aux arachides", ""
    ],
    [
        datetime.now().strftime("%Y-%m-%d"),
        "KALALA", "MUKENDI", "Marie", "F",
        date(2011, 3, 20), "Kinshasa", "Congolaise",
        "KALALA Paul", "M", "paul.kalala@email.com", "+243900000001",
        "Kinshasa", "Kinshasa", "Lingwala", "Quartier Y", "Avenue Y", "456",
        "marie.kalala@student.akademia.cd", "", "", ""
    ],
    [
        datetime.now().strftime("%Y-%m-%d"),
        "TSHILAMBA", "KABONGO", "Pierre", "M",
        date(2009, 8, 10), "Lubumbashi", "Congolaise",
        "TSHILAMBA Joseph", "M", "joseph.tshilamba@email.com", "+243900000002",
        "Haut-Katanga", "Lubumbashi", "Commune Z", "Quartier Z", "Avenue Z", "789",
        "pierre.tshilamba@student.akademia.cd", "", "", ""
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

IMPORT_RESPONSE=$(curl -k -s -X POST "$API_URL/api/Inscription/bulk-excel?idSite=$ID_SITE&idPromotion=$ID_PROMOTION&idAnneeAccademique=$ID_ANNEE&typeInscription=Inscription" \
  -H "Authorization: Bearer $TOKEN" \
  -F "file=@$TEST_FILE")

if echo "$IMPORT_RESPONSE" | grep -q "success"; then
    SUCCESS=$(echo "$IMPORT_RESPONSE" | python3 -c "import sys, json; data=json.load(sys.stdin); print(data.get('success', False))" 2>/dev/null)
    TOTAL_LIGNES=$(echo "$IMPORT_RESPONSE" | python3 -c "import sys, json; data=json.load(sys.stdin); print(data.get('totalLignes', 0))" 2>/dev/null)
    LIGNES_REUSSIES=$(echo "$IMPORT_RESPONSE" | python3 -c "import sys, json; data=json.load(sys.stdin); print(data.get('lignesReussies', 0))" 2>/dev/null)
    LIGNES_ECHOUEES=$(echo "$IMPORT_RESPONSE" | python3 -c "import sys, json; data=json.load(sys.stdin); print(data.get('lignesEchouees', 0))" 2>/dev/null)
    DOUBLONS=$(echo "$IMPORT_RESPONSE" | python3 -c "import sys, json; data=json.load(sys.stdin); print(data.get('doublonsDetectes', 0))" 2>/dev/null)
    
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
        echo -e "${GREEN}✅ Inscriptions créées avec succès :${NC}"
        echo "$IMPORT_RESPONSE" | python3 -m json.tool 2>/dev/null | grep -A 5 "inscriptionsCrees" | head -20 || echo "   (détails dans la réponse JSON)"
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

