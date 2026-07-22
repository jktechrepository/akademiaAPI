# Akademia — Descriptif pour la fiche Google Play Store

**Document généré le :** 19 juin 2025  
**Source :** Analyse de l'API Akademia (AkademiaAPI)  
**Usage :** Remplir la fiche Play Store (titres, descriptions, catégorie, confidentialité, etc.)

---

## 1. Identité de l'application

| Champ Play Store | Proposition |
|------------------|-------------|
| **Nom de l'application** | Akademia |
| **Développeur / Éditeur** | Kansa Consulting |
| **Package Android** | `akademia.app` (projet Firebase : `akademia-app-5834b`) |
| **Site web** | https://akademia.kansaconsulting.com |
| **E-mail de contact** | kansaakademia@gmail.com |
| **Pays cible principal** | République Démocratique du Congo (RDC) |
| **Langue de la fiche** | Français |

### Positionnement

**Akademia** est l'application mobile officielle de la plateforme de gestion universitaire **Akademia**. Elle connecte étudiants, enseignants et personnels administratifs à leur établissement d'enseignement supérieur : notes, présences, paiements, emploi du temps, documents et notifications en temps réel.

La plateforme gère des universités multi-sites (campus, facultés, départements, promotions) et centralise l'ensemble du parcours académique sur mobile.

---

## 2. Textes prêts à copier-coller

### Titre court (max. 30 caractères)

```
Akademia
```

### Titre complet (max. 80 caractères)

```
Akademia — Gestion universitaire pour étudiants et enseignants
```

### Description courte (max. 80 caractères)

```
Suivez vos notes, présences, paiements et cours depuis votre université.
```

### Description courte — variante 2

```
Votre université dans votre poche : notes, cours, paiements et alertes.
```

---

## 3. Description complète (fiche Play Store)

> Limite Google Play : 4 000 caractères. Texte ci-dessous : ~2 400 caractères.

```
Akademia est la plateforme mobile de gestion universitaire qui rapproche les étudiants, les enseignants et les administrations de leur établissement d'enseignement supérieur.

Que vous soyez étudiant, professeur ou membre du personnel, Akademia vous donne un accès sécurisé à toutes les informations académiques essentielles, directement depuis votre smartphone.

📚 PARCOURS ACADÉMIQUE
• Consultez vos notes et résultats d'évaluations par cours et par session
• Suivez votre assiduité et vos présences aux cours
• Accédez à votre emploi du temps et aux séances programmées
• Téléchargez les ressources pédagogiques et documents de cours
• Visualisez votre inscription, votre promotion et votre année académique

💰 GESTION FINANCIÈRE
• Consultez l'historique de vos frais universitaires
• Suivez l'état de vos paiements et reçus
• Recevez une notification dès qu'un paiement est enregistré ou confirmé

🔔 NOTIFICATIONS EN TEMPS RÉEL
• Alertes push instantanées (nouvelles notes, paiements, séances, messages)
• Centre de notifications intégré avec historique
• Personnalisation des préférences de notification

💬 COMMUNICATION
• Messagerie interne entre membres de la communauté universitaire
• Groupes de discussion par promotion ou par cours
• Notifications ciblées par rôle, site ou promotion

🔐 SÉCURITÉ ET ACCÈS PERSONNALISÉ
• Connexion sécurisée par e-mail, identifiant ou téléphone
• Authentification JWT avec gestion des rôles (Étudiant, Enseignant, Admin…)
• Changement de mot de passe obligatoire à la première connexion
• Récupération de mot de passe par e-mail

👨‍🏫 POUR LES ENSEIGNANTS
• Gestion des cours et affectations
• Saisie et publication des notes
• Pointage des présences des étudiants
• Communication avec les promotions

🏫 POUR LES ADMINISTRATEURS
• Vue consolidée par site, faculté et université
• Suivi des inscriptions et des effectifs
• Tableaux de bord de présences et de paiements

Akademia s'adresse aux universités et instituts supérieurs en République Démocratique du Congo et en Afrique centrale. L'application fonctionne en lien avec la plateforme web Akademia et nécessite un compte fourni par votre établissement.

Téléchargez Akademia et gardez le lien avec votre université, où que vous soyez.
```

---

## 4. « Quoi de neuf » — modèle pour les mises à jour

```
• Amélioration des notifications push (notes, paiements, séances)
• Connexion simplifiée avec enregistrement automatique de l'appareil
• Récupération de mot de passe par e-mail
• Corrections de stabilité et performances améliorées
```

---

## 5. Fonctionnalités détaillées (par module API)

Cette section décrit ce que l'API met à disposition de l'application mobile. Elle peut servir de base pour les captures d'écran, la vidéo de présentation ou la section « Sécurité des données » de la Play Console.

### 5.1 Authentification et compte utilisateur

| Fonctionnalité | Description |
|----------------|-------------|
| Connexion | E-mail, identifiant (`DefaultUsername`) ou numéro de téléphone + mot de passe |
| JWT | Token sécurisé pour toutes les requêtes API |
| Refresh token | Renouvellement de session sans reconnexion |
| Changement de mot de passe | Obligatoire à la première connexion pour les comptes créés automatiquement |
| Réinitialisation MDP | Code à 6 chiffres envoyé par e-mail |
| Multi-appareils | Enregistrement du token FCM à la connexion (Android, iOS, Web) |
| Rôles | Super-Admin, Admin, Directeur, Enseignant, Étudiant, Agent, etc. |

### 5.2 Vie académique

| Module | Ce que l'utilisateur peut faire |
|--------|--------------------------------|
| **Notes** | Consulter les notes par étudiant, cours, professeur, année académique et session |
| **Évaluations** | Voir les types d'évaluations et résultats associés |
| **Présences** | Suivre les pointages par étudiant, cours, date, site ou université |
| **Séances** | Consulter les cours programmés ; notifications automatiques à la création |
| **Cours** | Accéder aux matières, affectations enseignant-cours et ressources |
| **Inscription** | Voir le statut d'inscription, la promotion et l'année académique |
| **Documents** | Accéder aux documents administratifs et pédagogiques |

### 5.3 Gestion financière

| Module | Ce que l'utilisateur peut faire |
|--------|--------------------------------|
| **Frais** | Consulter les frais applicables à sa promotion ou son site |
| **Paiements** | Historique des paiements, statut, mode de paiement, reçus |
| **Notifications** | Alerte automatique à l'enregistrement ou à la confirmation d'un paiement |

### 5.4 Communication et alertes

| Canal | Usage |
|-------|-------|
| **Notifications push (FCM)** | Alertes sur mobile : notes, paiements, séances, messages système |
| **Notifications in-app** | Historique, compteur de non-lues, marquage lu/non lu |
| **Messagerie** | Messages directs entre utilisateurs |
| **Groupes** | Discussions par promotion ou groupe de cours |
| **Préférences** | Activation/désactivation par type et par canal (push, BDD, temps réel) |

Types de notifications automatiques détectés dans l'API :
- Publication ou modification d'une **note**
- Enregistrement ou confirmation d'un **paiement**
- Création d'une **séance** de cours
- Messages et annonces **système**

### 5.5 Structure organisationnelle

L'application s'adapte à la hiérarchie de l'établissement :

```
Université
 └── Site (campus)
      └── Faculté
           └── Département
                └── Option
                     └── Promotion (classe / niveau)
```

Chaque utilisateur voit les données filtrées selon son rôle et son rattachement (site, promotion, université).

---

## 6. Public cible et cas d'usage

### Public principal

- **Étudiants** du supérieur (licence, master, instituts)
- **Enseignants** et chargés de cours
- **Parents / tuteurs** (suivi via compte lié à l'étudiant, selon configuration)
- **Personnel administratif** (inscriptions, finances, présences)

### Cas d'usage typiques

1. Un étudiant consulte sa note de Mathématiques dès sa publication et reçoit une notification push.
2. Un étudiant vérifie si son paiement de frais académiques a bien été enregistré.
3. Un enseignant consulte la liste de présence de sa promotion après un cours.
4. Un administrateur diffuse une annonce à toute une promotion ou un site.
5. Un nouvel inscrit reçoit ses identifiants par e-mail et se connecte pour la première fois.

---

## 7. Paramètres Play Store recommandés

| Paramètre | Valeur suggérée |
|-----------|-----------------|
| **Catégorie principale** | Éducation |
| **Catégorie secondaire** | Outils |
| **Classification du contenu** | Tous publics (ou 3+ si contenu institutionnel uniquement) |
| **Contient des annonces** | Non |
| **Achats intégrés** | Non (sauf si ajout futur de paiement in-app) |
| **Application gratuite** | Oui (accès réservé aux comptes institutionnels) |

### Mots-clés SEO (à intégrer naturellement dans la description)

```
université, étudiant, notes, bulletins, présence, assiduité, frais scolaires,
paiement, inscription, cours, emploi du temps, RDC, Congo, éducation supérieure,
campus, faculté, enseignant, gestion scolaire, e-learning
```

---

## 8. Données collectées — section Confidentialité (Play Console)

> À adapter selon ce que l'app mobile collecte réellement côté client. Basé sur l'API et Firebase.

### Données personnelles traitées par la plateforme

| Type de donnée | Finalité | Obligatoire |
|----------------|----------|-------------|
| Nom, prénom, genre | Identification de l'utilisateur | Oui |
| Date et lieu de naissance | Dossier étudiant | Oui (étudiants) |
| Adresse (province, ville, commune…) | Dossier administratif | Oui (étudiants) |
| E-mail | Connexion, notifications, récupération MDP | Oui |
| Numéro de téléphone | Connexion alternative, contact | Optionnel |
| Identifiant / matricule | Identification académique | Oui |
| Notes et résultats scolaires | Suivi académique | Oui |
| Présences / assiduité | Suivi pédagogique | Oui |
| Historique de paiements | Gestion financière | Oui |
| Token FCM (appareil) | Notifications push | Optionnel |
| Modèle d'appareil, OS | Support technique multi-devices | Optionnel |

### Mesures de sécurité (à mentionner dans la politique de confidentialité)

- Mots de passe hashés (BCrypt)
- Communications chiffrées (HTTPS)
- Authentification par token JWT
- Accès restreint par rôles et permissions
- Hébergement sécurisé des données institutionnelles

### Politique de confidentialité

Une URL de politique de confidentialité est **obligatoire** sur le Play Store. Exemples d'URLs à configurer :

- https://akademia.kansaconsulting.com/politique-confidentialite
- ou page dédiée sur le site de l'université partenaire

---

## 9. Permissions Android probables

| Permission | Justification |
|------------|---------------|
| `INTERNET` | Communication avec l'API |
| `POST_NOTIFICATIONS` (Android 13+) | Notifications push |
| `RECEIVE_BOOT_COMPLETED` | Réception des notifications après redémarrage (FCM) |
| `ACCESS_NETWORK_STATE` | Vérifier la connectivité |

Permissions **non requises** par l'API (à ne pas demander sans raison) :
- Localisation GPS
- Caméra / Microphone
- Contacts du téléphone
- Stockage externe (sauf si téléchargement de documents prévu)

---

## 10. Captures d'écran suggérées (ordre recommandé)

1. **Écran d'accueil / tableau de bord** — Vue synthétique après connexion
2. **Notes et résultats** — Liste des notes par cours
3. **Présences** — Historique d'assiduité
4. **Paiements / frais** — État financier de l'étudiant
5. **Notifications** — Centre d'alertes avec badge non-lu
6. **Emploi du temps / séances** — Planning des cours
7. **Profil** — Informations du compte et paramètres

### Conseils visuels

- Utiliser des données fictives (pas de vraies informations d'étudiants)
- Afficher l'interface en français
- Montrer une université partenaire avec son logo (avec autorisation)
- Format : 1080 × 1920 px minimum (portrait)

---

## 11. Résumé technique de l'API (référence interne)

| Élément | Détail |
|---------|--------|
| **Framework** | ASP.NET Core 6 / 7, API REST |
| **Base de données** | MySQL (MariaDB) |
| **Authentification** | JWT Bearer |
| **Notifications push** | Firebase Cloud Messaging (FCM) |
| **Temps réel (web)** | SignalR |
| **E-mails** | AWS SES / SMTP (bienvenue, réinitialisation MDP) |
| **Compression** | Gzip + Brotli |
| **Documentation technique** | Swagger (`/swagger`) |
| **URL production** | https://mombongo.asdc-rdc.org/ |
| **URL développement** | https://dev-akademia.netinfoscenter.com |
| **Nombre de contrôleurs** | 39 |
| **Endpoints** | 400+ |

### Principaux groupes d'endpoints

| Préfixe API | Domaine |
|-------------|---------|
| `/api/Utilisateur` | Authentification, profil, MDP |
| `/api/Etudiant` | Dossier étudiant |
| `/api/Enseignant` | Dossier enseignant |
| `/api/Inscription` | Inscriptions |
| `/api/Note` | Notes et résultats |
| `/api/Presence` | Présences |
| `/api/Paiement` | Paiements |
| `/api/Frais` | Frais scolaires |
| `/api/Cours` | Cours et matières |
| `/api/Seance` | Séances / emploi du temps |
| `/api/Notification` | Notifications in-app |
| `/api/NotificationPush` | Envoi push |
| `/api/UserDevice` | Gestion des appareils |
| `/api/Message` | Messagerie |
| `/api/Document` | Documents |
| `/api/RessourcePedagogique` | Ressources de cours |
| `/api/Universite` | Structure universitaire |

> Documentation technique complète des routes : voir `DOCUMENTATION_ROUTES_COMPLETE.md`

---

## 12. Checklist avant publication Play Store

- [ ] Icône 512 × 512 px
- [ ] Feature graphic 1024 × 500 px
- [ ] Minimum 2 captures d'écran (recommandé : 8)
- [ ] Description courte et complète en français
- [ ] URL politique de confidentialité accessible
- [ ] E-mail de contact développeur valide
- [ ] Formulaire « Sécurité des données » rempli dans Play Console
- [ ] Compte de test fourni à Google (étudiant + enseignant si possible)
- [ ] APK/AAB signé en release
- [ ] Version `versionCode` et `versionName` cohérentes

---

## 13. Compte de démonstration (pour la revue Google)

> À créer et communiquer dans les notes de soumission Play Console.

```
Type : Étudiant
E-mail : [compte-test-etudiant@akademia.cd]
Mot de passe : [mot de passe de test]

Type : Enseignant
E-mail : [compte-test-enseignant@akademia.cd]
Mot de passe : [mot de passe de test]
```

**Note pour le reviewer :** L'application nécessite un compte institutionnel. Les identifiants ci-dessus donnent accès à un environnement de démonstration avec des données fictives.

---

*Document produit à partir de l'analyse du code source AkademiaAPI — Kansa Consulting.*
