# 📚 Documentation : Module Bulk Insert Excel pour les Paiements

## 🎯 Vue d'ensemble

Le module **Bulk Insert Excel Paiements** permet d'importer en masse des paiements depuis un fichier Excel avec une **recherche intelligente** d'étudiants et de frais par nom. Ce module est conçu pour faciliter l'importation de grandes quantités de paiements sans avoir besoin de connaître les IDs exacts des étudiants et frais.

---

## ✨ Fonctionnalités principales

### 🔍 Recherche intelligente
- **Recherche exacte** : Correspondance exacte après normalisation (suppression accents, espaces, caractères spéciaux)
- **Recherche par mots** : Si la recherche exacte échoue, recherche par mots individuels (tous les mots doivent être présents)
- **Normalisation automatique** : Gestion des accents, espaces multiples, caractères spéciaux

### 📊 Traitement en masse
- **Traitement par lots** : Traitement par lots de 50 paiements pour optimiser les performances
- **Validation en deux passes** : Validation du fichier puis validation des données
- **Déduplication** : Détection automatique des doublons dans le fichier

### 💾 Gestion des erreurs
- **Sauvegarde des paiements échoués** : Les paiements qui ne peuvent pas être créés sont sauvegardés dans la table `PaiementCrashed` pour correction ultérieure
- **Rapport détaillé** : Rapport complet avec les lignes réussies, échouées, et les erreurs détaillées

---

## 📋 Format Excel

### Colonnes obligatoires
| Colonne | Type | Description | Exemple |
|---------|------|-------------|---------|
| `DatePaiement` | Date | Date du paiement | `2025-12-18` |
| `Montant` | Nombre | Montant du paiement | `100.00` |
| `Devise` | Texte | Devise (USD, CDF, EUR) | `USD` |
| `ModePaiement` | Texte | Mode de paiement | `Cash` |
| `NomCompletEtudiant` | Texte | Nom complet de l'étudiant | `MUKENDI KALALA Jean` |
| `LibelleFrais` | Texte | Libellé du frais | `Minerval` |

### Colonnes optionnelles
| Colonne | Type | Description | Exemple |
|---------|------|-------------|---------|
| `ReferenceTransaction` | Texte | Référence de la transaction | `REF-001` |
| `JustificatifUrl` | Texte | URL du justificatif | `https://...` |
| `Commentaire` | Texte | Commentaire | `Paiement de minerval` |

### Exemple de fichier Excel

| DatePaiement | Montant | Devise | ModePaiement | NomCompletEtudiant | LibelleFrais | ReferenceTransaction | JustificatifUrl | Commentaire |
|--------------|---------|--------|--------------|-------------------|--------------|---------------------|----------------|-------------|
| 2025-12-18 | 100.00 | USD | Cash | MUKENDI KALALA Jean | Minerval | REF-001 | | Paiement de minerval |
| 2025-12-18 | 50.00 | CDF | Mobile Money | KALALA MUKENDI Marie | Minerval | REF-002 | | Paiement frais examen |
| 2025-12-18 | 75.00 | USD | Carte | TSHILAMBA KABONGO Pierre | Minerval | REF-003 | | Paiement supplémentaire |

---

## 🔌 API Endpoints

### 1. Télécharger le template Excel

**Endpoint** : `GET /api/Paiement/template-excel`

**Authentification** : Requise (Admin, Super-Admin, Directeur)

**Réponse** : Fichier Excel `.xlsx` avec les colonnes pré-remplies et un exemple de données

**Exemple d'utilisation** :
```bash
curl -k -X GET "https://localhost:7104/api/Paiement/template-excel" \
  -H "Authorization: Bearer YOUR_TOKEN" \
  -o template_paiements.xlsx
```

---

### 2. Importer les paiements depuis Excel

**Endpoint** : `POST /api/Paiement/bulk-excel`

**Authentification** : Requise (Admin, Super-Admin, Directeur)

**Paramètres** :
- `file` (FormData) : Fichier Excel `.xlsx`

**Réponse** : `BulkPaiementResult`

**Exemple d'utilisation** :
```bash
curl -k -X POST "https://localhost:7104/api/Paiement/bulk-excel" \
  -H "Authorization: Bearer YOUR_TOKEN" \
  -F "file=@paiements.xlsx"
```

**Réponse JSON** :
```json
{
  "success": true,
  "message": "Traitement terminé : 3 paiement(s) réussi(s) sur 3 ligne(s)",
  "totalLignes": 3,
  "lignesReussies": 3,
  "lignesEchouees": 0,
  "doublonsDetectes": 0,
  "dateTraitement": "2025-12-18T08:47:31.264176Z",
  "lignesAvecErreurs": [],
  "paiementsCrees": [
    {
      "idPaiement": 13,
      "datePaiement": "2025-12-18T10:47:36.375305+02:00",
      "montant": 100,
      "devise": "USD",
      "modePaiement": "Cash",
      "idEtudiant": 12,
      "idFrais": 15,
      "referencePaiement": "REF-001"
    }
  ]
}
```

---

## 🔄 Flux de traitement

### Étape 1 : Validation du fichier
- Vérification de la taille (max 10 MB)
- Vérification du format (.xlsx uniquement)
- Vérification que le fichier n'est pas vide

### Étape 2 : Chargement en mémoire
- Chargement de tous les étudiants de l'université en mémoire
- Chargement de tous les frais de l'université en mémoire
- Création de dictionnaires pour recherche rapide (exacte et par mots)

### Étape 3 : Lecture du fichier Excel
- Lecture des en-têtes
- Vérification des colonnes obligatoires
- Lecture des données ligne par ligne

### Étape 4 : Conversion et recherche intelligente
- Conversion des données brutes en DTOs
- Recherche intelligente des étudiants par nom
- Recherche intelligente des frais par libellé

### Étape 5 : Validation des données
- Validation des champs obligatoires
- Validation des formats (devise, mode de paiement)
- Vérification que les étudiants et frais ont été trouvés

### Étape 6 : Déduplication
- Détection des doublons dans le fichier
- Marquage des doublons comme invalides

### Étape 7 : Séparation des lignes valides/invalides
- Séparation des lignes valides (sans erreurs)
- Séparation des lignes invalides (avec erreurs)

### Étape 8 : Sauvegarde des paiements échoués
- Sauvegarde des paiements échoués dans `PaiementCrashed`
- Permet de corriger les erreurs et réimporter plus tard

### Étape 9 : Traitement par lots
- Traitement des lignes valides par lots de 50
- Création des paiements dans la base de données

### Étape 10 : Génération du rapport
- Génération du message de résultat
- Retour du rapport complet avec les détails

---

## 🔍 Recherche intelligente

### Normalisation des noms

La normalisation supprime :
- Les accents (é → e, à → a, etc.)
- Les caractères spéciaux
- Les espaces multiples
- Tous les espaces
- Convertit en majuscules

**Exemple** :
- `"Jean-Pierre MUKENDI"` → `"JEANPIERRMUKENDI"`
- `"Marie KALALA  "` → `"MARIEKALALA"`

### Recherche exacte

1. Normalisation du nom recherché
2. Recherche dans le dictionnaire des noms normalisés
3. Si trouvé, retour de l'ID

### Recherche par mots

Si la recherche exacte échoue et que le nom contient au moins 2 mots :
1. Extraction des mots individuels du nom recherché
2. Pour chaque étudiant/frais chargé :
   - Vérification si tous les mots recherchés sont présents
   - Si oui, retour de l'ID
3. Si plusieurs correspondances, utilisation de la première

**Exemple** :
- Recherche : `"Jean MUKENDI"`
- Étudiant en BDD : `"MUKENDI KALALA Jean"`
- Mots recherchés : `["JEAN", "MUKENDI"]`
- Mots de l'étudiant : `["MUKENDI", "KALALA", "JEAN"]`
- ✅ Tous les mots présents → Trouvé !

---

## ⚠️ Gestion des erreurs

### Types d'erreurs

1. **Erreurs de validation du fichier** :
   - Fichier trop volumineux (> 10 MB)
   - Format incorrect (pas .xlsx)
   - Fichier vide

2. **Erreurs de validation des données** :
   - Champs obligatoires manquants
   - Formats incorrects (devise, mode de paiement)
   - Étudiant introuvable
   - Frais introuvable

3. **Erreurs de déduplication** :
   - Doublons détectés dans le fichier

4. **Erreurs de création** :
   - Erreurs lors de la création dans la base de données

### Sauvegarde des paiements échoués

Les paiements échoués sont sauvegardés dans la table `PaiementCrashed` avec :
- Les données originales du fichier Excel
- La liste des erreurs (sérialisée en JSON)
- Le numéro de ligne
- Le nom du fichier
- La date d'échec

Permet de :
- Corriger les erreurs
- Réimporter les paiements corrigés
- Analyser les erreurs récurrentes

---

## 🚀 Optimisations

### Chargement en mémoire
- Tous les étudiants et frais sont chargés en mémoire au début
- Recherche ultra-rapide via dictionnaires
- Pas de requêtes SQL pour chaque ligne

### Traitement par lots
- Traitement par lots de 50 paiements
- Réduction de la charge sur la base de données
- Meilleure gestion des erreurs

### Normalisation optimisée
- Normalisation effectuée une seule fois par étudiant/frais
- Réutilisation des résultats de normalisation

---

## 📝 Exemples d'utilisation

### Exemple 1 : Import simple

```bash
# 1. Télécharger le template
curl -k -X GET "https://localhost:7104/api/Paiement/template-excel" \
  -H "Authorization: Bearer $TOKEN" \
  -o template.xlsx

# 2. Remplir le template avec vos données

# 3. Importer les paiements
curl -k -X POST "https://localhost:7104/api/Paiement/bulk-excel" \
  -H "Authorization: Bearer $TOKEN" \
  -F "file=@paiements.xlsx"
```

### Exemple 2 : Script de test complet

Voir le fichier `test-excel-paiement.sh` pour un exemple complet de test automatisé.

---

## 🔧 Configuration

### Taille maximale du fichier
- **Par défaut** : 10 MB
- **Configuration** : `TAILLE_MAX_FICHIER` dans `ExcelPaiementService.cs`

### Taille des lots
- **Par défaut** : 50 paiements par lot
- **Configuration** : `TAILLE_LOT` dans `ExcelPaiementService.cs`

### Colonnes obligatoires
- **Configuration** : `_colonnesObligatoires` dans `ExcelPaiementService.cs`

---

## 📊 Modèle de données

### PaiementCrashed

Table pour sauvegarder les paiements échoués :

```csharp
public class PaiementCrashed
{
    public int IdPaiementCrashed { get; set; }
    public DateTime? DatePaiement { get; set; }
    public double? Montant { get; set; }
    public string? Devise { get; set; }
    public string? ModePaiement { get; set; }
    public string NomCompletEtudiantOriginal { get; set; }
    public string LibelleFraisOriginal { get; set; }
    public string ErreursJson { get; set; }
    public int NumeroLigne { get; set; }
    public string NomFichier { get; set; }
    public int? IdUtilisateur { get; set; }
    public int? IdUniversite { get; set; }
    public DateTime DateEchec { get; set; }
    public bool EstCorrige { get; set; }
    public DateTime? DateCorrection { get; set; }
}
```

---

## 🐛 Dépannage

### Problème : Aucun étudiant trouvé

**Cause** : Les étudiants ne sont pas dans l'université de l'utilisateur connecté

**Solution** : Vérifier que les étudiants appartiennent bien à l'université via leurs promotions

### Problème : Aucun frais trouvé

**Cause** : Les frais ne sont pas liés à l'université de l'utilisateur

**Solution** : Créer des frais liés à un Site de l'université

### Problème : Erreur "JustificatifUrl cannot be null"

**Cause** : La colonne `JustificatifUrl` est non-nullable dans la base de données

**Solution** : Le module gère automatiquement ce cas en initialisant avec une chaîne vide

### Problème : Recherche par mots ne fonctionne pas

**Cause** : Le nom contient moins de 2 mots

**Solution** : Utiliser la recherche exacte ou ajouter plus de mots au nom

---

## ✅ Tests

Le module a été testé avec succès :
- ✅ Import de 3 paiements avec recherche intelligente
- ✅ Gestion des erreurs (étudiants/frais introuvables)
- ✅ Sauvegarde des paiements échoués
- ✅ Déduplication des doublons
- ✅ Traitement par lots

---

## 📚 Fichiers du module

- `Services/ExcelPaiementService.cs` : Service principal
- `Models/DTOs/PaiementExcelRaw.cs` : DTO pour données brutes Excel
- `Models/DTOs/PaiementExcelDto.cs` : DTO pour données enrichies
- `Models/DTOs/BulkPaiementResult.cs` : DTO pour résultat
- `Models/PaiementCrashed.cs` : Modèle pour paiements échoués
- `Controllers/PaiementController.cs` : Endpoints API
- `test-excel-paiement.sh` : Script de test

---

## 🎉 Conclusion

Le module **Bulk Insert Excel Paiements** est maintenant opérationnel et permet d'importer facilement de grandes quantités de paiements avec une recherche intelligente d'étudiants et de frais par nom. Le module gère automatiquement les erreurs, sauvegarde les paiements échoués pour correction ultérieure, et fournit un rapport détaillé du traitement.

