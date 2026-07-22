# Documentation - Cascade de Désactivation Université

## Vue d'ensemble

La fonctionnalité de cascade de désactivation pour les universités implémente une logique métier importante : **quand une université est désactivée, tous les utilisateurs et sites associés sont automatiquement désactivés**.

## Fonctionnement

### Logique de Cascade

Quand la méthode `ToggleStatutAsync` est appelée sur une université :

1. **Si l'université passe de `true` à `false` (désactivation)** :
   - Tous les utilisateurs de cette université (`IdUniversite == id`) sont désactivés
   - Tous les sites de cette université (`IdUniversite == id`) sont désactivés

2. **Si l'université passe de `false` à `true` (activation)** :
   - Seule l'université est réactivée
   - Les utilisateurs et sites restent dans leur état actuel

### Code Implémenté

```csharp
public async Task<bool> ToggleStatutAsync(int id)
{
    var universite = await _context.Universites.FindAsync(id);
    if (universite == null)
        return false;

    // Sauvegarder le nouveau statut
    var nouveauStatut = !universite.Statut;
    universite.Statut = nouveauStatut;

    // Si on désactive l'université, désactiver aussi tous les utilisateurs et sites associés
    if (!nouveauStatut)
    {
        // Désactiver tous les utilisateurs de cette université
        var utilisateurs = await _context.Utilisateurs
            .Where(u => u.IdUniversite == id)
            .ToListAsync();
        
        foreach (var utilisateur in utilisateurs)
        {
            utilisateur.Statut = false;
        }

        // Désactiver tous les sites de cette université
        var sites = await _context.Sites
            .Where(s => s.IdUniversite == id)
            .ToListAsync();
        
        foreach (var site in sites)
        {
            site.Statut = false;
        }
    }

    await _context.SaveChangesAsync();
    return true;
}
```

## Endpoints Affectés

### Endpoint Principal
- **PUT** `/api/Universite/toggle-statut/{id}` - Bascule le statut d'une université avec cascade

### Endpoints de Vérification
- **GET** `/api/Universite` - Liste des universités (filtrées par `Statut = true`)
- **GET** `/api/Utilisateur` - Liste des utilisateurs (filtrées par `Statut = true`)
- **GET** `/api/Site` - Liste des sites (filtrées par `Statut = true`)

## Cas d'Usage

### Scénario 1 : Désactivation d'une Université
1. Une université a 5 utilisateurs et 3 sites associés
2. L'administrateur désactive l'université via `PUT /api/Universite/toggle-statut/1`
3. **Résultat** : L'université + 5 utilisateurs + 3 sites sont tous désactivés
4. Les endpoints `GET` ne retournent plus ces entités (filtrage par `Statut = true`)

### Scénario 2 : Réactivation d'une Université
1. Une université désactivée est réactivée via `PUT /api/Universite/toggle-statut/1`
2. **Résultat** : Seule l'université est réactivée
3. Les utilisateurs et sites restent désactivés (ils doivent être réactivés individuellement)

## Avantages

1. **Cohérence des données** : Évite les incohérences (utilisateurs actifs d'une université inactive)
2. **Sécurité** : Empêche l'accès aux ressources d'une université désactivée
3. **Simplicité** : Une seule action désactive toute la hiérarchie
4. **Contrôle granulaire** : Possibilité de réactiver individuellement les entités

## Tests

Utilisez le fichier `test-universite-cascade.http` pour tester la fonctionnalité :

1. Récupérer l'état initial des universités, utilisateurs et sites
2. Désactiver une université
3. Vérifier que tous les utilisateurs et sites associés sont désactivés
4. Réactiver l'université
5. Vérifier que seuls les utilisateurs et sites explicitement réactivés sont visibles

## Notes Techniques

- **Transaction** : Toutes les modifications sont sauvegardées en une seule transaction
- **Performance** : Utilise des requêtes LINQ optimisées avec `ToListAsync()`
- **Sécurité** : Vérification de l'existence de l'université avant modification
- **Logique unidirectionnelle** : La cascade ne fonctionne que lors de la désactivation, pas de l'activation
