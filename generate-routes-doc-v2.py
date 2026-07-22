#!/usr/bin/env python3
"""
Script amélioré pour générer la documentation complète de toutes les routes API
"""
import re
from pathlib import Path
from collections import defaultdict

def extract_routes_from_controller(controller_file):
    """Extrait toutes les routes d'un contrôleur avec détails complets"""
    with open(controller_file, 'r', encoding='utf-8') as f:
        content = f.read()
    
    controller_name = controller_file.stem.replace("Controller", "")
    routes = []
    
    # Extraire la route de base
    route_match = re.search(r'\[Route\("([^"]+)"\)\]', content)
    base_route = route_match.group(1) if route_match else f"api/{controller_name}"
    # Remplacer [controller] par le nom réel
    base_route = base_route.replace("[controller]", controller_name)
    
    # Extraire l'autorisation au niveau du contrôleur
    controller_auth = None
    if '[Authorize]' in content:
        auth_match = re.search(r'\[Authorize(?:\([^)]+\))?\]', content)
        if auth_match:
            roles_match = re.search(r'Roles\s*=\s*"([^"]+)"', auth_match.group(0))
            controller_auth = roles_match.group(1) if roles_match else "Authentifié"
    
    # Extraire les commentaires XML (summary)
    comments = {}
    comment_pattern = r'///\s*<summary>\s*(.*?)\s*</summary>'
    for match in re.finditer(comment_pattern, content, re.DOTALL):
        # Trouver la méthode suivante
        method_start = match.end()
        method_match = re.search(r'\[Http(Get|Post|Put|Delete|Patch)', content[method_start:method_start+200])
        if method_match:
            method_type = method_match.group(1).upper()
            # Extraire le nom de la méthode
            method_name_match = re.search(r'public\s+(?:async\s+)?Task<[^>]+>\s+(\w+)', content[method_start:method_start+500])
            if method_name_match:
                method_key = f"{method_type}_{method_name_match.group(1)}"
                comments[method_key] = match.group(1).strip()
    
    # Extraire toutes les méthodes HTTP avec leurs routes
    # Pattern amélioré pour capturer les routes et l'autorisation
    method_pattern = r'(\[Http(Get|Post|Put|Delete|Patch)(?:\(["\']?([^"\']*)["\']?\))?\](?:\s*\[Authorize(?:\([^)]+\))?\])?(?:\s*\[AllowAnonymous\])?)\s*(?:///.*?)?\s*public\s+(?:async\s+)?Task<[^>]+>\s+(\w+)\s*\([^)]*\)'
    
    for match in re.finditer(method_pattern, content, re.DOTALL):
        method = match.group(2).upper()
        route_suffix = match.group(3) if match.group(3) else ""
        method_name = match.group(4)
        
        # Extraire l'autorisation spécifique
        method_auth = controller_auth
        full_match = match.group(0)
        if '[AllowAnonymous]' in full_match:
            method_auth = "Public"
        elif '[Authorize' in full_match:
            auth_match = re.search(r'\[Authorize(?:\([^)]+\))?\]', full_match)
            if auth_match:
                roles_match = re.search(r'Roles\s*=\s*"([^"]+)"', auth_match.group(0))
                method_auth = roles_match.group(1) if roles_match else "Authentifié"
        
        # Construire la route complète
        if route_suffix:
            if route_suffix.startswith('/'):
                full_route = route_suffix
            else:
                full_route = f"{base_route}/{route_suffix}".replace("//", "/")
        else:
            full_route = base_route
        
        # Remplacer [controller] dans la route
        full_route = full_route.replace("[controller]", controller_name)
        
        # Extraire les paramètres de route
        params = re.findall(r'\{(\w+)\}', full_route)
        
        # Extraire les paramètres de la signature de méthode
        method_signature_start = match.end()
        method_signature = content[method_signature_start:method_signature_start+500]
        
        # Paramètres de requête
        query_params = []
        query_matches = re.finditer(r'\[FromQuery\]\s+(?:\w+\s+)?(\w+)\s+(\w+)', method_signature)
        for qm in query_matches:
            query_params.append(f"{qm.group(2)} ({qm.group(1)})")
        
        # Corps de la requête
        body_param = None
        body_match = re.search(r'\[FromBody\]\s+(\w+)\s+(\w+)', method_signature)
        if body_match:
            body_param = f"{body_match.group(2)} ({body_match.group(1)})"
        
        # FormFile
        form_file = None
        if 'IFormFile' in method_signature:
            form_file_match = re.search(r'IFormFile(?:\?)?\s+(\w+)', method_signature)
            if form_file_match:
                form_file = form_file_match.group(1)
        
        # Extraire la description depuis les commentaires
        description = comments.get(f"{method}_{method_name}", "")
        if not description:
            # Générer une description basée sur le nom de la méthode
            description = method_name.replace('Get', 'Récupérer').replace('Create', 'Créer').replace('Post', 'Créer').replace('Update', 'Mettre à jour').replace('Put', 'Mettre à jour').replace('Delete', 'Supprimer').replace('Toggle', 'Basculer').replace('Reset', 'Réinitialiser')
        
        routes.append({
            'controller': controller_name,
            'method': method,
            'route': full_route,
            'method_name': method_name,
            'params': params,
            'query_params': query_params,
            'body_param': body_param,
            'form_file': form_file,
            'auth': method_auth or "Non spécifié",
            'description': description
        })
    
    return routes

def generate_documentation():
    """Génère la documentation complète"""
    controllers_dir = Path("Controllers")
    all_routes = []
    
    # Extraire toutes les routes
    for controller_file in sorted(controllers_dir.glob("*Controller.cs")):
        try:
            routes = extract_routes_from_controller(controller_file)
            all_routes.extend(routes)
        except Exception as e:
            print(f"Erreur lors du traitement de {controller_file}: {e}")
    
    # Grouper par contrôleur
    routes_by_controller = defaultdict(list)
    for route in all_routes:
        routes_by_controller[route['controller']].append(route)
    
    # Générer la documentation Markdown
    doc = []
    doc.append("# 📚 Documentation Complète des Routes API - Akademia")
    doc.append("")
    doc.append("**Date de génération :** 18 Décembre 2025")
    doc.append("**Total de routes :** " + str(len(all_routes)))
    doc.append("**Total de contrôleurs :** " + str(len(routes_by_controller)))
    doc.append("")
    doc.append("## 🌐 URL de base")
    doc.append("")
    doc.append("- **Développement :** `http://localhost:5500` ou `https://localhost:7104`")
    doc.append("- **Production :** `https://mombongo.asdc-rdc.org/`")
    doc.append("")
    doc.append("## 🔐 Authentification")
    doc.append("")
    doc.append("La plupart des endpoints nécessitent une authentification JWT. Pour obtenir un token :")
    doc.append("")
    doc.append("```bash")
    doc.append("POST /api/Utilisateur/authentifier")
    doc.append("Content-Type: application/json")
    doc.append("")
    doc.append("{")
    doc.append('  "emailOuTelephone": "admin@akademia.cd",')
    doc.append('  "motDePasse": "Admin"')
    doc.append("}")
    doc.append("```")
    doc.append("")
    doc.append("Le token doit être inclus dans les requêtes suivantes :")
    doc.append("```")
    doc.append("Authorization: Bearer <token>")
    doc.append("```")
    doc.append("")
    doc.append("---")
    doc.append("")
    doc.append("## 📋 Table des matières")
    doc.append("")
    
    # Générer la table des matières
    for controller in sorted(routes_by_controller.keys()):
        route_count = len(routes_by_controller[controller])
        doc.append(f"- [{controller}](#{controller.lower()}) ({route_count} routes)")
    
    doc.append("")
    doc.append("---")
    doc.append("")
    
    # Générer la documentation pour chaque contrôleur
    for controller in sorted(routes_by_controller.keys()):
        routes = routes_by_controller[controller]
        doc.append(f"## {controller}")
        doc.append("")
        doc.append(f"**Contrôleur :** `{controller}Controller`")
        doc.append(f"**Nombre de routes :** {len(routes)}")
        doc.append("")
        doc.append("| Méthode | Route | Paramètres | Auth | Description |")
        doc.append("|---------|-------|------------|------|-------------|")
        
        for route in sorted(routes, key=lambda x: (x['method'], x['route'])):
            params_str = ", ".join(route['params']) if route['params'] else "-"
            auth_str = route['auth']
            desc = route['description'] or route['method_name']
            
            # Formater la route pour l'affichage
            route_display = f"`{route['route']}`"
            
            doc.append(f"| {route['method']} | {route_display} | {params_str} | {auth_str} | {desc} |")
        
        doc.append("")
        doc.append("### Détails des routes")
        doc.append("")
        
        for route in sorted(routes, key=lambda x: (x['method'], x['route'])):
            doc.append(f"#### {route['method']} `{route['route']}`")
            doc.append("")
            if route['description']:
                doc.append(f"**{route['description']}**")
                doc.append("")
            doc.append(f"- **Méthode HTTP :** `{route['method']}`")
            doc.append(f"- **Route complète :** `{route['route']}`")
            doc.append(f"- **Contrôleur :** `{route['controller']}Controller`")
            doc.append(f"- **Méthode C# :** `{route['method_name']}`")
            doc.append(f"- **Authentification :** {route['auth']}")
            
            if route['params']:
                doc.append(f"- **Paramètres de route :** {', '.join(route['params'])}")
            if route['query_params']:
                doc.append(f"- **Paramètres de requête :** {', '.join(route['query_params'])}")
            if route['body_param']:
                doc.append(f"- **Corps de la requête :** `{route['body_param']}`")
            if route['form_file']:
                doc.append(f"- **Fichier (FormData) :** `{route['form_file']}`")
            
            doc.append("")
            doc.append("**Exemple de requête :**")
            doc.append("```bash")
            if route['method'] == 'GET':
                example_route = route['route']
                if route['params']:
                    example_route = example_route.replace('{id}', '1').replace('{idEtudiant}', '1')
                doc.append(f"curl -X GET \"https://localhost:7104{example_route}\" \\")
            elif route['method'] == 'POST':
                doc.append(f"curl -X POST \"https://localhost:7104{route['route']}\" \\")
                if route['body_param']:
                    doc.append("  -H \"Content-Type: application/json\" \\")
                    doc.append("  -d '{}'")
                elif route['form_file']:
                    doc.append(f"  -F \"file=@fichier.xlsx\"")
            elif route['method'] == 'PUT':
                doc.append(f"curl -X PUT \"https://localhost:7104{route['route']}\" \\")
                doc.append("  -H \"Content-Type: application/json\" \\")
                doc.append("  -d '{}'")
            elif route['method'] == 'DELETE':
                example_route = route['route']
                if route['params']:
                    example_route = example_route.replace('{id}', '1')
                doc.append(f"curl -X DELETE \"https://localhost:7104{example_route}\"")
            
            if route['auth'] != 'Public':
                doc.append("  -H \"Authorization: Bearer <token>\"")
            doc.append("```")
            doc.append("")
        
        doc.append("---")
        doc.append("")
    
    # Ajouter un index par méthode HTTP
    doc.append("## 📊 Index par méthode HTTP")
    doc.append("")
    for method in ['GET', 'POST', 'PUT', 'DELETE', 'PATCH']:
        method_routes = [r for r in all_routes if r['method'] == method]
        if method_routes:
            doc.append(f"### {method} ({len(method_routes)} routes)")
            doc.append("")
            for route in sorted(method_routes, key=lambda x: x['route']):
                doc.append(f"- `{route['route']}` - {route['controller']}")
            doc.append("")
    
    return "\n".join(doc)

if __name__ == "__main__":
    doc = generate_documentation()
    with open("DOCUMENTATION_ROUTES_COMPLETE.md", "w", encoding="utf-8") as f:
        f.write(doc)
    print(f"✅ Documentation générée : DOCUMENTATION_ROUTES_COMPLETE.md")
    route_count = len(re.findall(r'^\| (GET|POST|PUT|DELETE|PATCH)', doc, re.MULTILINE))
    print(f"   Total routes documentées: {route_count}")

