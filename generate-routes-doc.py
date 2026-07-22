#!/usr/bin/env python3
"""
Script pour générer la documentation complète de toutes les routes API
"""
import re
import os
from pathlib import Path
from collections import defaultdict

def extract_routes_from_controller(controller_file):
    """Extrait toutes les routes d'un contrôleur"""
    with open(controller_file, 'r', encoding='utf-8') as f:
        content = f.read()
    
    controller_name = controller_file.stem.replace("Controller", "")
    routes = []
    
    # Extraire la route de base
    route_match = re.search(r'\[Route\("([^"]+)"\)\]', content)
    base_route = route_match.group(1) if route_match else f"api/{controller_name}"
    
    # Extraire l'autorisation au niveau du contrôleur
    controller_auth = None
    if '[Authorize]' in content:
        auth_match = re.search(r'\[Authorize(?:\([^)]+\))?\]', content)
        if auth_match:
            roles_match = re.search(r'Roles\s*=\s*"([^"]+)"', auth_match.group(0))
            controller_auth = roles_match.group(1) if roles_match else "Authentifié"
    
    # Extraire toutes les méthodes HTTP
    pattern = r'\[Http(Get|Post|Put|Delete|Patch)(?:\(["\']?([^"\']*)["\']?\))?\](?:\s*\[Authorize(?:\([^)]+\))?\])?(?:\s*\[AllowAnonymous\])?'
    http_methods = list(re.finditer(pattern, content))
    
    for i, method_match in enumerate(http_methods):
        method = method_match.group(1).upper()
        route_suffix = method_match.group(2) if method_match.group(2) else ""
        
        # Trouver le contenu de la méthode
        method_start = method_match.end()
        next_match = http_methods[i+1] if i+1 < len(http_methods) else None
        next_start = next_match.start() if next_match else len(content)
        method_content = content[method_start:next_start]
        
        # Extraire le nom de la méthode
        method_name_match = re.search(r'public\s+(?:async\s+)?Task<[^>]+>\s+(\w+)', method_content)
        method_name = method_name_match.group(1) if method_name_match else "Unknown"
        
        # Extraire l'autorisation spécifique à la méthode
        method_auth = controller_auth
        if '[AllowAnonymous]' in method_content:
            method_auth = "Public"
        elif '[Authorize' in method_content:
            auth_match = re.search(r'\[Authorize(?:\([^)]+\))?\]', method_content)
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
        
        # Extraire les paramètres
        params = re.findall(r'\{(\w+)\}', full_route)
        
        # Extraire les paramètres de requête
        query_params = []
        if '[FromQuery]' in method_content:
            query_matches = re.finditer(r'\[FromQuery\]\s+(\w+)\s+(\w+)', method_content)
            for qm in query_matches:
                query_params.append(qm.group(2))
        
        # Extraire le corps de la requête
        body_param = None
        if '[FromBody]' in method_content:
            body_match = re.search(r'\[FromBody\]\s+(\w+)\s+(\w+)', method_content)
            if body_match:
                body_param = body_match.group(1)
        
        routes.append({
            'controller': controller_name,
            'method': method,
            'route': full_route,
            'method_name': method_name,
            'params': params,
            'query_params': query_params,
            'body_param': body_param,
            'auth': method_auth or "Non spécifié"
        })
    
    return routes

def generate_documentation():
    """Génère la documentation complète"""
    controllers_dir = Path("Controllers")
    all_routes = []
    
    # Extraire toutes les routes
    for controller_file in sorted(controllers_dir.glob("*Controller.cs")):
        routes = extract_routes_from_controller(controller_file)
        all_routes.extend(routes)
    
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
    doc.append("---")
    doc.append("")
    doc.append("## 📋 Table des matières")
    doc.append("")
    
    # Générer la table des matières
    for controller in sorted(routes_by_controller.keys()):
        doc.append(f"- [{controller}](#{controller.lower()})")
    
    doc.append("")
    doc.append("---")
    doc.append("")
    
    # Générer la documentation pour chaque contrôleur
    for controller in sorted(routes_by_controller.keys()):
        routes = routes_by_controller[controller]
        doc.append(f"## {controller}")
        doc.append("")
        doc.append(f"**Nombre de routes :** {len(routes)}")
        doc.append("")
        doc.append("| Méthode | Route | Paramètres | Authentification | Description |")
        doc.append("|---------|-------|------------|------------------|-------------|")
        
        for route in sorted(routes, key=lambda x: (x['method'], x['route'])):
            params_str = ", ".join(route['params']) if route['params'] else "-"
            auth_str = route['auth']
            desc = route['method_name'].replace('Get', 'Récupérer').replace('Create', 'Créer').replace('Update', 'Mettre à jour').replace('Delete', 'Supprimer')
            
            doc.append(f"| {route['method']} | `{route['route']}` | {params_str} | {auth_str} | {desc} |")
        
        doc.append("")
        doc.append("### Détails des routes")
        doc.append("")
        
        for route in sorted(routes, key=lambda x: (x['method'], x['route'])):
            doc.append(f"#### {route['method']} `{route['route']}`")
            doc.append("")
            doc.append(f"- **Méthode :** `{route['method']}`")
            doc.append(f"- **Route :** `{route['route']}`")
            doc.append(f"- **Contrôleur :** `{route['controller']}Controller`")
            doc.append(f"- **Méthode C# :** `{route['method_name']}`")
            doc.append(f"- **Authentification :** {route['auth']}")
            
            if route['params']:
                doc.append(f"- **Paramètres de route :** {', '.join(route['params'])}")
            if route['query_params']:
                doc.append(f"- **Paramètres de requête :** {', '.join(route['query_params'])}")
            if route['body_param']:
                doc.append(f"- **Corps de la requête :** `{route['body_param']}`")
            
            doc.append("")
        
        doc.append("---")
        doc.append("")
    
    return "\n".join(doc)

if __name__ == "__main__":
    doc = generate_documentation()
    with open("DOCUMENTATION_ROUTES_COMPLETE.md", "w", encoding="utf-8") as f:
        f.write(doc)
    print(f"✅ Documentation générée : DOCUMENTATION_ROUTES_COMPLETE.md")
    print(f"   Total routes: {len(re.findall(r'^\| (GET|POST|PUT|DELETE|PATCH)', doc, re.MULTILINE))}")

