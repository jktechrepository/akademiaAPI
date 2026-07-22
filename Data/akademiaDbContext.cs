using akademiaAPI.Models;
using Microsoft.EntityFrameworkCore;
using System.Xml;
using System.Linq;
using System;
using akademiaAPI.Models.DTOs;

namespace akademiaAPI.Data
{
    public class akademiaDbContext : DbContext
    {
        public akademiaDbContext(DbContextOptions<akademiaDbContext> options) : base(options)
        {
        }

        // DbSets for all entities
        public DbSet<AffectationCours> AffectationCours { get; set; }
        public DbSet<AnneeAccademique> AnneeAccademiques { get; set; }
        public DbSet<Cours> Cours { get; set; }
        public DbSet<CoursPromotion> CoursPromotions { get; set; }
        public DbSet<Departement> Departements { get; set; }
        public DbSet<Document> Documents { get; set; }
        public DbSet<Enseignant> Enseignants { get; set; }
        public DbSet<Etudiant> Etudiants { get; set; }
        public DbSet<Evaluation> Evaluations { get; set; }
        public DbSet<Faculte> Facultes { get; set; }
        public DbSet<Frais> Frais { get; set; }
        public DbSet<GroupeMessage> GroupeMessages { get; set; }
        public DbSet<Horaire> Horaires { get; set; }
        public DbSet<Inscription> Inscriptions { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<Note> Notes { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Option> Options { get; set; }
        public DbSet<Paiement> Paiements { get; set; }
        public DbSet<PaiementCrashed> PaiementsCrashed { get; set; }
        public DbSet<PresenceEtudiants> PresenceEtudiants { get; set; }
        public DbSet<Promotion> Promotions { get; set; }
        public DbSet<RessourcePedagogique> RessourcePedagogiques { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Seance> Seances { get; set; }
        public DbSet<Site> Sites { get; set; }
        public DbSet<Universite> Universites { get; set; }
        public DbSet<Utilisateur> Utilisateurs { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<UserDevice> UserDevices { get; set; }
        public DbSet<PasswordResetToken> PasswordResetTokens { get; set; }
        public DbSet<NotificationPreference> NotificationPreferences { get; set; }
        public DbSet<V_Etudiant> V_Etudiants { get; set; }
        public DbSet<V_Utilisateur> V_Utilisateurs { get; set; }
        
        // 🆕 NOUVEAUX MODÈLES: AGENTS ET POINTAGE PERSONNEL
        public DbSet<Agent> Agents { get; set; }
        public DbSet<PresenceAgents> PresenceAgents { get; set; }

        // DTOs for views
        public DbSet<EtudiantParSiteDTO> EtudiantParSite { get; set; }
        public DbSet<VuePaiementsFraisParSiteDTO> VuePaiementsFraisParSite { get; set; }
        public DbSet<VuePointagePresenceParSiteDTO> VuePointagePresenceParSite { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuration des relations et contraintes

            
            modelBuilder.Entity<Etudiant>()
                .HasOne(e => e.Promotion)
                .WithMany(p => p.Etudiants)
                .HasForeignKey(e => e.IdPromotion)
                .OnDelete(DeleteBehavior.Restrict);

            // Configuration des relations CoursPromotion
            modelBuilder.Entity<CoursPromotion>()
                .HasOne(cp => cp.Cours)
                .WithMany(c => c.CoursPromotions)
                .HasForeignKey(cp => cp.IdCours)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CoursPromotion>()
                .HasOne(cp => cp.Promotion)
                .WithMany(p => p.CoursPromotions)
                .HasForeignKey(cp => cp.IdPromotion)
                .OnDelete(DeleteBehavior.Cascade);

            // Index unique pour éviter les doublons
            modelBuilder.Entity<CoursPromotion>()
                .HasIndex(cp => new { cp.IdCours, cp.IdPromotion })
                .IsUnique();

                 modelBuilder.Entity<AffectationCours>()
                     .HasOne(ac => ac.Cours)
                     .WithMany(c => c.AffectationsCours)
                     .HasForeignKey(ac => ac.IdCours)
                     .OnDelete(DeleteBehavior.Restrict);

                 modelBuilder.Entity<AffectationCours>()
                     .HasOne(ac => ac.Enseignant)
                     .WithMany(e => e.AffectationsCours)
                     .HasForeignKey(ac => ac.IdEnseignant)
                     .OnDelete(DeleteBehavior.Restrict);

                 modelBuilder.Entity<AffectationCours>()
                     .HasOne(ac => ac.AnneeAccademique)
                     .WithMany(aa => aa.AffectationsCours)
                     .HasForeignKey(ac => ac.IdAnneeAccademique)
                     .OnDelete(DeleteBehavior.Restrict);

                 // Configuration des relations Document
                 modelBuilder.Entity<Document>()
                     .HasOne(d => d.Utilisateur)
                     .WithMany(u => u.Documents)
                     .HasForeignKey(d => d.IdUtilisateur)
                     .OnDelete(DeleteBehavior.Restrict);

                 modelBuilder.Entity<Document>()
                     .HasOne(d => d.Etudiant)
                     .WithMany(e => e.Documents)
                     .HasForeignKey(d => d.IdEtudiant)
                     .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Faculte>()
                .HasOne(d => d.Site)
                .WithMany(ec => ec.Facultes)
                .HasForeignKey(d => d.IdSite)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Departement>()
                .HasOne(d => d.Faculte)
                .WithMany(f => f.Departements)
                .HasForeignKey(d => d.IdFaculte)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Promotion>()
                .HasOne(cl => cl.Faculte)
                .WithMany(d => d.Promotions)
                .HasForeignKey(cl => cl.IdFaculte)
                .OnDelete(DeleteBehavior.Restrict);

            // Configuration de la relation Cours-Faculte
            modelBuilder.Entity<Cours>()
                .HasOne(c => c.Faculte)
                .WithMany(f => f.Cours)
                .HasForeignKey(c => c.IdFaculte)
                .OnDelete(DeleteBehavior.Restrict);

            // Configuration explicite pour Utilisateur pour éviter les colonnes automatiques
            modelBuilder.Entity<Utilisateur>()
                .HasOne(u => u.Role)
                .WithMany(u => u.Utilisateurs)
                .HasForeignKey(u => u.IdRole)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Utilisateur>()
                .HasOne(u => u.Universite)
                .WithMany(u => u.Utilisateurs)
                .HasForeignKey(u => u.IdUniversite)
                .OnDelete(DeleteBehavior.Restrict);

            // Index unique pour DefaultUsername avec prefix length pour MySQL
            modelBuilder.Entity<Utilisateur>()
                .HasIndex(u => u.DefaultUsername)
                .IsUnique()
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 30 });

            // Configuration de la relation many-to-many Utilisateur <-> Role via UserRole
            modelBuilder.Entity<UserRole>()
                .HasKey(ur => ur.IdUtilisateurRole);

            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.Utilisateur)
                .WithMany(u => u.UserRoles)
                .HasForeignKey(ur => ur.IdUtilisateur)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.Role)
                .WithMany()
                .HasForeignKey(ur => ur.IdRole)
                .OnDelete(DeleteBehavior.Restrict);

            // Contrainte d'unicité : un utilisateur ne peut avoir qu'un seul rôle principal
            modelBuilder.Entity<UserRole>()
                .HasIndex(ur => new { ur.IdUtilisateur, ur.IsPrimary })
                .HasFilter("IsPrimary = 1")
                .IsUnique();

            // Index pour améliorer les performances des requêtes
            modelBuilder.Entity<UserRole>()
                .HasIndex(ur => new { ur.IdUtilisateur, ur.Statut });

            modelBuilder.Entity<UserRole>()
                .HasIndex(ur => ur.IdRole);

        // Configuration des relations Promotion vers Departement et Option
        modelBuilder.Entity<Promotion>()
            .HasOne(p => p.Departement)
            .WithMany(d => d.Promotions)
            .HasForeignKey(p => p.IdDepartement)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Promotion>()
            .HasOne(p => p.Option)
            .WithMany(o => o.Promotions)
            .HasForeignKey(p => p.IdOption)
            .OnDelete(DeleteBehavior.Restrict);

        // Configuration de la relation Option vers Departement
        modelBuilder.Entity<Option>()
            .HasOne(o => o.Departement)
            .WithMany(d => d.Options)
            .HasForeignKey(o => o.IdDepartement)
            .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AnneeAccademique>()
                .HasOne(an => an.Universite)
                .WithMany(u => u.AnneeAccademiques)
                .HasForeignKey(an => an.IdUniversite)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Site>()
                .HasOne(ec => ec.Universite)
                .WithMany(u => u.Sites)
                .HasForeignKey(ec => ec.IdUniversite)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Enseignant>()
                .HasOne(e => e.Universite)
                .WithMany(u => u.Enseignants)
                .HasForeignKey(e => e.IdUniversite)
                .OnDelete(DeleteBehavior.Restrict);

            // Configuration des relations Frais
            modelBuilder.Entity<Frais>()
                .HasOne(f => f.Faculte)
                .WithMany(fa => fa.Frais)
                .HasForeignKey(f => f.IdFaculte)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Frais>()
                .HasOne(f => f.Site)
                .WithMany(s => s.Frais)
                .HasForeignKey(f => f.IdSite)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Frais>()
                .HasOne(f => f.Departement)
                .WithMany(d => d.Frais)
                .HasForeignKey(f => f.IdDepartement)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Frais>()
                .HasOne(f => f.Option)
                .WithMany(o => o.Frais)
                .HasForeignKey(f => f.IdOption)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Frais>()
                .HasOne(f => f.Promotion)
                .WithMany(p => p.Frais)
                .HasForeignKey(f => f.IdPromotion)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Paiement>()
                .HasOne(p => p.Etudiant)
                .WithMany(e => e.Paiements)
                .HasForeignKey(p => p.IdEtudiant)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Paiement>()
                .HasOne(p => p.Frais)
                .WithMany(f => f.Paiements)
                .HasForeignKey(p => p.IdFrais)
                .OnDelete(DeleteBehavior.Restrict);

            // Configuration de la relation Paiement vers Utilisateur
            modelBuilder.Entity<Paiement>()
                .HasOne(p => p.Utilisateur)
                .WithMany(u => u.Paiements)
                .HasForeignKey(p => p.IdUtilisateur)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PresenceEtudiants>()
                .HasOne(p => p.Etudiant)
                .WithMany(e => e.Presences)
                .HasForeignKey(p => p.IdEtudiant)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PresenceEtudiants>()
                .HasOne(p => p.Seance)
                .WithMany(s => s.Presences)
                .HasForeignKey(p => p.IdSeance)
                .OnDelete(DeleteBehavior.Restrict);

                 modelBuilder.Entity<Note>()
                     .HasOne(n => n.Etudiant)
                     .WithMany(e => e.Notes)
                     .HasForeignKey(n => n.IdEtudiant)
                     .OnDelete(DeleteBehavior.Restrict);

                 modelBuilder.Entity<Note>()
                     .HasOne(n => n.Cours)
                     .WithMany(c => c.Notes)
                     .HasForeignKey(n => n.IdCours)
                     .OnDelete(DeleteBehavior.Restrict);

                 modelBuilder.Entity<Note>()
                     .HasOne(n => n.Professeur)
                     .WithMany(u => u.Notes)
                     .HasForeignKey(n => n.IdProfesseur)
                     .OnDelete(DeleteBehavior.Restrict);

                 modelBuilder.Entity<Note>()
                     .HasOne(n => n.AnneeAccademique)
                     .WithMany(aa => aa.Notes)
                     .HasForeignKey(n => n.IdAnneeAccademique)
                     .OnDelete(DeleteBehavior.Restrict);

                 // Configuration des relations Inscription
                 modelBuilder.Entity<Inscription>()
                     .HasOne(i => i.Etudiant)
                     .WithMany(e => e.Inscriptions)
                     .HasForeignKey(i => i.IdEtudiant)
                     .OnDelete(DeleteBehavior.Restrict);

                 modelBuilder.Entity<Inscription>()
                     .HasOne(i => i.Site)
                     .WithMany(s => s.Inscriptions)
                     .HasForeignKey(i => i.IdSite)
                     .OnDelete(DeleteBehavior.Restrict);

                 modelBuilder.Entity<Inscription>()
                     .HasOne(i => i.Promotion)
                     .WithMany(p => p.Inscriptions)
                     .HasForeignKey(i => i.IdPromotion)
                     .OnDelete(DeleteBehavior.Restrict);

                 modelBuilder.Entity<Inscription>()
                     .HasOne(i => i.AnneeAccademique)
                     .WithMany(aa => aa.Inscriptions)
                     .HasForeignKey(i => i.IdAnneeAccademique)
                     .OnDelete(DeleteBehavior.Restrict);

                 modelBuilder.Entity<Evaluation>()
                     .HasOne(ev => ev.Course)
                     .WithMany(c => c.Evaluations)
                     .HasForeignKey(ev => ev.IdCours)
                     .OnDelete(DeleteBehavior.Restrict);

                 modelBuilder.Entity<Evaluation>()
                     .HasOne(ev => ev.Promotion)
                     .WithMany(p => p.Evaluations)
                     .HasForeignKey(ev => ev.IdPromotion)
                     .OnDelete(DeleteBehavior.Restrict);

                 // Configuration des relations GroupeMessage
                 modelBuilder.Entity<GroupeMessage>()
                     .HasOne(gm => gm.Utilisateur)
                     .WithMany(u => u.GroupeMessages)
                     .HasForeignKey(gm => gm.CreePar)
                     .OnDelete(DeleteBehavior.Restrict);

                 modelBuilder.Entity<GroupeMessage>()
                     .HasOne(gm => gm.Site)
                     .WithMany(s => s.GroupesMessages)
                     .HasForeignKey(gm => gm.IdSite)
                     .OnDelete(DeleteBehavior.Restrict);

                 modelBuilder.Entity<Seance>()
                     .HasOne(s => s.Cours)
                     .WithMany(s => s.Seances)
                     .HasForeignKey(s => s.IdCours)
                     .OnDelete(DeleteBehavior.Restrict);

                 modelBuilder.Entity<RessourcePedagogique>()
                     .HasOne(rp => rp.Cours)
                     .WithMany(c => c.RessourcesPedagogiques)
                     .HasForeignKey(rp => rp.IdCours)
                     .OnDelete(DeleteBehavior.Restrict);

                 modelBuilder.Entity<Utilisateur>()
                     .HasOne(u => u.Role)
                     .WithMany(r => r.Utilisateurs)
                     .HasForeignKey(u => u.IdRole)
                     .OnDelete(DeleteBehavior.Restrict);

                 modelBuilder.Entity<Utilisateur>()
                     .HasOne(u => u.Universite)
                     .WithMany(u => u.Utilisateurs)
                     .HasForeignKey(u => u.IdUniversite)
                     .OnDelete(DeleteBehavior.Restrict);

                // Configuration pour Site si nécessaire
                // modelBuilder.Entity<Utilisateur>()
                //     .HasOne(u => u.Site)
                //     .WithMany()
                //     .HasForeignKey(u => u.IdSite)
                //     .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Notification>()
                     .HasOne(n => n.Expediteur)
                     .WithMany(u => u.NotificationsEnvoyees)
                     .HasForeignKey(n => n.IdExpediteur)
                     .OnDelete(DeleteBehavior.Restrict);

                modelBuilder.Entity<Notification>()
                     .HasOne(n => n.Destinataire)
                     .WithMany(u => u.NotificationsRecues)
                     .HasForeignKey(n => n.IdDestinataire)
                     .OnDelete(DeleteBehavior.Restrict);

                // Configuration des autres relations Notification
                modelBuilder.Entity<Notification>()
                     .HasOne(n => n.Site)
                     .WithMany(s => s.Notifications)
                     .HasForeignKey(n => n.IdSite)
                     .OnDelete(DeleteBehavior.Restrict);

                modelBuilder.Entity<Notification>()
                     .HasOne(n => n.Promotion)
                     .WithMany(p => p.Notifications)
                     .HasForeignKey(n => n.IdPromotion)
                     .OnDelete(DeleteBehavior.Restrict);

                modelBuilder.Entity<Notification>()
                     .HasOne(n => n.Etudiant)
                     .WithMany(e => e.Notifications)
                     .HasForeignKey(n => n.IdEtudiant)
                     .OnDelete(DeleteBehavior.Restrict);

                modelBuilder.Entity<Notification>()
                     .HasOne(n => n.Cours)
                     .WithMany(c => c.Notifications)
                     .HasForeignKey(n => n.IdCours)
                     .OnDelete(DeleteBehavior.Restrict);

                modelBuilder.Entity<Notification>()
                     .HasOne(n => n.AnneeAccademique)
                     .WithMany(aa => aa.Notifications)
                     .HasForeignKey(n => n.IdAnneeAccademique)
                     .OnDelete(DeleteBehavior.Restrict);

                 // Configuration de la relation UserDevice
                 modelBuilder.Entity<UserDevice>()
                     .HasOne(ud => ud.Utilisateur)
                     .WithMany(u => u.UserDevices)
                     .HasForeignKey(ud => ud.IdUtilisateur)
                     .OnDelete(DeleteBehavior.Cascade); // Si l'utilisateur est supprimé, ses devices aussi

                // Index pour améliorer les performances de recherche par token
                // Limiter la longueur de l'index pour MySQL (utf8mb4) afin d'éviter "Specified key was too long"
                modelBuilder.Entity<UserDevice>()
                    .HasIndex(ud => ud.FcmToken)
                    .HasDatabaseName("IX_UserDevices_FcmToken");

                 modelBuilder.Entity<Message>()
                     .HasOne(m => m.Expediteur)
                     .WithMany(u => u.MessagesEnvoyes)
                     .HasForeignKey(m => m.IdExpediteur)
                     .OnDelete(DeleteBehavior.Restrict);

                 modelBuilder.Entity<Message>()
                     .HasOne(m => m.Destinateur)
                     .WithMany(u => u.MessagesRecus)
                     .HasForeignKey(m => m.IdDestinateur)
                     .OnDelete(DeleteBehavior.Restrict);

                 modelBuilder.Entity<Message>()
                     .HasOne(m => m.GroupeMessage)
                     .WithMany(gm => gm.Messages)
                     .HasForeignKey(m => m.IdGroupe)
                     .OnDelete(DeleteBehavior.Restrict);

            // 🆕 Configuration des relations Agent
            modelBuilder.Entity<Agent>()
                .HasOne(a => a.Universite)
                .WithMany()
                .HasForeignKey(a => a.IdUniversite)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Agent>()
                .HasOne(a => a.Site)
                .WithMany()
                .HasForeignKey(a => a.IdSite)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Agent>()
                .HasOne(a => a.Utilisateur)
                .WithOne(u => u.Agent)
                .HasForeignKey<Utilisateur>(u => u.IdAgent)
                .OnDelete(DeleteBehavior.Restrict);

            // Index unique sur le matricule des agents
            modelBuilder.Entity<Agent>()
                .HasIndex(a => a.Matricule)
                .IsUnique();

            // 🆕 Configuration des relations PresenceAgents
            modelBuilder.Entity<PresenceAgents>()
                .HasOne(p => p.Enseignant)
                .WithMany(e => e.PresencesPersonnel)
                .HasForeignKey(p => p.IdEnseignant)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PresenceAgents>()
                .HasOne(p => p.Agent)
                .WithMany(a => a.PresencesPersonnel)
                .HasForeignKey(p => p.IdAgent)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PresenceAgents>()
                .HasOne(p => p.Site)
                .WithMany()
                .HasForeignKey(p => p.IdSite)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PresenceAgents>()
                .HasOne(p => p.Validateur)
                .WithMany()
                .HasForeignKey(p => p.IdValidateur)
                .OnDelete(DeleteBehavior.Restrict);

            // Index composite pour améliorer les recherches fréquentes
            modelBuilder.Entity<PresenceAgents>()
                .HasIndex(p => new { p.DatePresence, p.IdEnseignant });

            modelBuilder.Entity<PresenceAgents>()
                .HasIndex(p => new { p.DatePresence, p.IdAgent });

            modelBuilder.Entity<PresenceAgents>()
                .HasIndex(p => new { p.DatePresence, p.IdSite });

            // Note: Les index de performance sont créés via SQL au démarrage (voir Program.cs)
            // pour éviter les conflits avec les migrations EF Core

            // Configure primary keys for views

            modelBuilder.Entity<V_Etudiant>().HasNoKey();
            modelBuilder.Entity<V_Etudiant>().ToView("V_Etudiants");

            modelBuilder.Entity<EtudiantParSiteDTO>().HasNoKey();
            modelBuilder.Entity<EtudiantParSiteDTO>().ToView("Vue_EtudiantParSite");

            modelBuilder.Entity<V_Utilisateur>().HasNoKey();
            modelBuilder.Entity<V_Utilisateur>().ToView("V_Utilisateurs");

            modelBuilder.Entity<VuePaiementsFraisParSiteDTO>().HasNoKey();
            modelBuilder.Entity<VuePaiementsFraisParSiteDTO>().ToView("Vue_PaiementsFraisParSite");

            modelBuilder.Entity<VuePointagePresenceParSiteDTO>().HasNoKey();
            modelBuilder.Entity<VuePointagePresenceParSiteDTO>().ToView("Vue_PointagePresenceParSite");

            // Seed roles
            modelBuilder.Entity<Role>().HasData(
                     new Role { IdRole = 1, Nom = "Super-Admin", DateCreation = DateTime.Now },
                     new Role { IdRole = 2, Nom = "Admin", DateCreation = DateTime.Now },
                     new Role { IdRole = 3, Nom = "Enseignant", DateCreation = DateTime.Now },
                     new Role { IdRole = 4, Nom = "Etudiant", DateCreation = DateTime.Now },
                     new Role { IdRole = 5, Nom = "Parent", DateCreation = DateTime.Now }
                 );

            // Configuration pour TimeOnly dans Horaire (si nécessaire)
            modelBuilder.Entity<Horaire>()
                .Property(h => h.HeureDebut)
                .HasConversion(
                    timeOnly => timeOnly.ToTimeSpan(),
                    timeSpan => TimeOnly.FromTimeSpan(timeSpan)
                );

            modelBuilder.Entity<Horaire>()
                .Property(h => h.HeureFin)
                .HasConversion(
                    timeOnly => timeOnly.ToTimeSpan(),
                    timeSpan => TimeOnly.FromTimeSpan(timeSpan)
                );

            modelBuilder.Entity<Horaire>()
                .Property(h => h.HeureDebutPause)
                .HasConversion(
                    timeOnly => timeOnly.ToTimeSpan(),
                    timeSpan => TimeOnly.FromTimeSpan(timeSpan)
                );

            modelBuilder.Entity<Horaire>()
                .Property(h => h.HeureFinPause)
                .HasConversion(
                    timeOnly => timeOnly.ToTimeSpan(),
                    timeSpan => TimeOnly.FromTimeSpan(timeSpan)
                );

            // Configuration de la relation Horaire vers Promotion
            modelBuilder.Entity<Horaire>()
                .HasOne(h => h.Promotion)
                .WithMany(p => p.Horaires)
                .HasForeignKey(h => h.IdPromotion)
                .OnDelete(DeleteBehavior.Restrict);

        }

        public void CreateViewEtudiantParSite()
        {
            var sql = @"
                CREATE OR REPLACE VIEW Vue_EtudiantParSite AS
                SELECT
                    e.IdEtudiant,
                    e.ReferenceEtudiant,
                    e.NomComplet AS NomCompletEtudiant,
                    e.Genre,
                    e.DateNaissance,
                    TIMESTAMPDIFF(YEAR, e.DateNaissance, CURDATE()) AS Age,
                    e.LieuNaissance,
                    e.PhotoUrl,
                    e.Nationalite,
                    e.Matricule,
                    e.Province AS ProvinceEtudiant,
                    e.Ville AS VilleEtudiant,
                    e.Commune AS CommuneEtudiant,
                    e.Quartier AS QuartierEtudiant,
                    e.Avenue AS AvenueEtudiant,
                    e.Numero AS NumeroEtudiant,
                    e.Commentaire,
                    e.Statut,
                    e.IdPromotion,
                    p.NomPromotion,
                    p.IdFaculte,
                    f.NomFaculte,
                    p.IdOption,
                    o.NomOption,
                    e.NomCompletTuteur,
                    e.TelephoneTuteur,
                    f.IdSite,
                    s.Nom AS NomSite,
                    s.Slogan,
                    s.Longitute,
                    s.Latitude,
                    s.Type,
                    s.Logo AS LogoUrl,
                    s.Telephone AS TelephoneSite,
                    s.EmailContact,
                    s.SiteWeb,
                    s.Description,
                    s.Province AS ProvinceSite,
                    s.Ville AS VilleSite,
                    s.Commune AS CommuneSite,
                    s.Quartier AS QuartierSite,
                    s.Avenue AS AvenueSite,
                    s.Numero AS NumeroSite
                FROM Etudiants e
                INNER JOIN Promotions p ON e.IdPromotion = p.IdPromotion
                INNER JOIN Facultes f ON p.IdFaculte = f.IdFaculte
                INNER JOIN Sites s ON f.IdSite = s.IdSite
                LEFT JOIN Options o ON p.IdOption = o.IdOption
                WHERE e.Statut = 1";
            Database.ExecuteSqlRaw(sql);
        }

        public void CreateViewVuePaiementsFraisParSite()
        {
            var sql = @"
                CREATE OR REPLACE VIEW Vue_PaiementsFraisParSite AS
                SELECT
                    p.IdPaiement,
                    p.DatePaiement,
                    p.Montant,
                    p.Devise,
                    p.ModePaiement,
                    p.Statut AS StatutPaiement,
                    p.ReferenceTransaction,
                    p.JustificatifUrl,
                    p.Commentaire AS CommentairePaiement,
                    p.DateEnregistrement,
                    p.ReferencePaiement,
                    p.DateCreation AS DateCreationPaiement,
                    
                    e.IdEtudiant,
                    e.ReferenceEtudiant,
                    e.Prenom,
                    e.Nom,
                    e.Postnom,
                    CONCAT(e.Prenom, ' ', e.Nom, ' ', IFNULL(e.Postnom, '')) AS NomCompletFormat,
                    e.NomComplet AS NomCompletOriginal,
                    e.Genre,
                    e.DateNaissance,
                    TIMESTAMPDIFF(YEAR, e.DateNaissance, CURDATE()) AS Age,
                    e.LieuNaissance,
                    e.PhotoUrl,
                    e.Nationalite,
                    e.Matricule,
                    e.Province AS ProvinceEtudiant,
                    e.Ville AS VilleEtudiant,
                    e.Commune AS CommuneEtudiant,
                    e.Quartier AS QuartierEtudiant,
                    e.Avenue AS AvenueEtudiant,
                    e.Numero AS NumeroEtudiant,
                    CAST(NULL AS CHAR) AS TelephoneEtudiant,
                    CAST(NULL AS CHAR) AS EmailEtudiant,
                    CAST(e.Statut AS CHAR) AS StatutEtudiant,
                    e.DateCreation AS DateCreationEtudiant,
                    
                    f.IdFrais,
                    f.LibelleFrais,
                    f.Montant AS MontantFrais,
                    CAST(NULL AS DATETIME) AS DateEcheance,
                    f.TypeFrais,
                    CAST(f.Statut AS CHAR) AS StatutFrais,
                    f.DateCreation AS DateCreationFrais,
                    
                    pr.IdPromotion,
                    pr.NomPromotion,
                    CAST(NULL AS CHAR) AS DescriptionPromotion,
                    pr.DateCreation AS DateCreationPromotion,
                    
                    fa.IdFaculte,
                    fa.NomFaculte,
                    CAST(NULL AS CHAR) AS DescriptionFaculte,
                    fa.DateCreation AS DateCreationFaculte,
                    
                    pr.IdDepartement,
                    d.NomDepartement,
                    d.DateCreation AS DateCreationDepartement,
                    
                    pr.IdOption,
                    o.NomOption,
                    o.DateCreation AS DateCreationOption,
                    
                    CAST(NULL AS SIGNED) AS IdTuteur,
                    e.NomCompletTuteur AS NomTuteur,
                    e.TelephoneTuteur AS TelephoneTuteur,
                    CAST(NULL AS CHAR) AS StatutTuteur,
                    CAST(NULL AS DATETIME) AS DateCreationTuteur,
                    
                    s.IdSite,
                    s.Nom AS NomSite,
                    s.Type AS TypeSite,
                    s.Province AS ProvinceSite,
                    s.Ville AS VilleSite,
                    s.Commune AS CommuneSite,
                    s.DateCreation AS DateCreationSite
                    
                FROM Paiements p
                INNER JOIN Etudiants e ON p.IdEtudiant = e.IdEtudiant
                INNER JOIN Frais f ON p.IdFrais = f.IdFrais
                INNER JOIN Promotions pr ON e.IdPromotion = pr.IdPromotion
                INNER JOIN Facultes fa ON pr.IdFaculte = fa.IdFaculte
                INNER JOIN Sites s ON fa.IdSite = s.IdSite
                LEFT JOIN Options o ON pr.IdOption = o.IdOption
                LEFT JOIN Departements d ON pr.IdDepartement = d.IdDepartement
";
            Database.ExecuteSqlRaw(sql);
        }

        public void CreateViewVuePointagePresenceParSite()
        {
            var sql = @"
                CREATE OR REPLACE VIEW Vue_PointagePresenceParSite AS
                SELECT
                    pr.IdPresenceEtudiants AS IdPresence,
                    pr.DateDuJour AS DatePresence,
                    pr.HeureArrivee,
                    pr.StatutPresence,
                    pr.Statut,
                    e.IdEtudiant,
                    e.NomComplet AS NomCompletEtudiant,
                    e.Matricule,
                    s.IdSeance,
                    s.DateSeance,
                    s.HeureDebut,
                    s.HeureFin,
                    c.IdCours,
                    c.NomCours,
                    p.IdPromotion,
                    p.NomPromotion,
                    f.IdFaculte,
                    f.NomFaculte,
                    si.IdSite,
                    si.Nom AS NomSite
                FROM PresenceEtudiants pr
                INNER JOIN Etudiants e ON pr.IdEtudiant = e.IdEtudiant
                INNER JOIN Seances s ON pr.IdSeance = s.IdSeance
                INNER JOIN Cours c ON s.IdCours = c.IdCours
                INNER JOIN CoursPromotions cp ON c.IdCours = cp.IdCours
                INNER JOIN Promotions p ON cp.IdPromotion = p.IdPromotion
                INNER JOIN Facultes f ON p.IdFaculte = f.IdFaculte
                INNER JOIN Sites si ON f.IdSite = si.IdSite";
            Database.ExecuteSqlRaw(sql);
        }

        public void CreateViewV_Utilisateurs()
        {
            var sql = @"
                CREATE OR REPLACE VIEW V_Utilisateurs AS
                SELECT 
                    u.IdUtilisateur,
                    u.ReferenceUtilisateur,
                    u.NomUtilisateur,
                    u.PostNomUtilisateur,
                    u.PrenomUtilisateur,
                    u.Email,
                    u.Telephone AS Telephone,
                    u.PhotoUrl,
                    u.LieuNaissance,
                    u.DateNaissance,
                    u.Genre,
                    u.Statut,
                    u.DateCreation,
                    u.IsConnecte,
                    
                    u.Province,
                    u.Ville,
                    u.Commune,
                    u.Quartier,
                    u.Avenue,
                    u.Numero,
                    
                    r.IdRole,
                    r.Nom AS NomRole,
                    r.DateCreation AS DateCreationRole,
                    
                    u.IdUniversite,
                    un.NomUniversite,
                    un.Description AS DescriptionUniversite,
                    un.Logo AS LogoUrl,
                    un.Telephone AS TelephoneUniversite,
                    un.EmailContact AS EmailContactUniversite,
                    un.SiteWeb AS SiteWebUniversite,
                    un.DateCreation AS DateCreationUniversite
                    
                FROM Utilisateurs u
                LEFT JOIN Roles r ON u.IdRole = r.IdRole
                LEFT JOIN Universites un ON u.IdUniversite = un.IdUniversite";
            Database.ExecuteSqlRaw(sql);
        }

        // 🚀 OPTIMISATION: Créer les index de performance
        public void CreatePerformanceIndexes()
        {
            try
            {
                // Lire et exécuter le script SQL d'index
                var sqlScript = System.IO.File.ReadAllText("Scripts/AjouterIndexPerformance.sql");
                
                // Diviser par les commandes SQL (chaque CREATE INDEX est une commande)
                var commands = sqlScript.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                
                foreach (var command in commands)
                {
                    var trimmedCommand = command.Trim();
                    if (!string.IsNullOrWhiteSpace(trimmedCommand) && 
                        !trimmedCommand.StartsWith("--") && 
                        !trimmedCommand.StartsWith("USE"))
                    {
                        try
                        {
                            Database.ExecuteSqlRaw(trimmedCommand);
                        }
                        catch (Exception ex)
                        {
                            // Ignorer les erreurs si l'index existe déjà
                            Console.WriteLine($"Info: {ex.Message}");
                        }
                    }
                }
                
                Console.WriteLine("✅ Index de performance créés avec succès");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Erreur lors de la création des index: {ex.Message}");
            }
        }
    }
}
