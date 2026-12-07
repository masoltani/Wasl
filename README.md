# Wasl

Application de suivi des dépenses à partir des tickets de caisse (PWA en Blazor WebAssembly, .NET 10).

On photographie ou on importe un ticket, une IA choisie par l'utilisateur en extrait les données, et Wasl en tire un historique, des statistiques par enseigne et par article, puis des conseils pour faire les courses au meilleur prix.

> **Statut : démarrage.** La solution contient la coquille installable (US-001 à US-003). Les fonctions arrivent US par US, dans l'ordre de `docs/user-stories.md`.

## Documents de référence

| Document | Contenu |
|---|---|
| [`docs/user-stories.md`](docs/user-stories.md) | Backlog ordonné par releases, avec complexité, impact et dépendances |
| [`docs/specifications-fonctionnelles.md`](docs/specifications-fonctionnelles.md) | Ce que fait l'application : modules, règles de gestion, écrans, portées des données |
| [`docs/specifications-techniques.md`](docs/specifications-techniques.md) | Comment elle est construite : architecture, pile, modèle de données, extraction IA, sécurité |
| [`docs/adr/`](docs/adr/) | Décisions d'architecture |
| [`CONTRIBUTING.md`](CONTRIBUTING.md) | Conventions de code et de test |
| [`CHANGELOG.md`](CHANGELOG.md) | Journal des changements |

## Prérequis

- SDK .NET **10** (version épinglée dans `global.json`).
- Python 3 + Pillow, uniquement pour régénérer les icônes (`python3 tools/generate-icons.py`).

## Démarrer

```bash
dotnet restore
dotnet run --project src/Wasl.Web      # http://localhost:5080
dotnet test
dotnet tool restore && bash tools/check-licenses.sh   # licences des dépendances (Git Bash ou WSL sous Windows)
```

En développement, le service worker ne met rien en cache. Pour essayer le mode hors ligne et l'installation, publier puis servir le résultat :

```bash
dotnet publish src/Wasl.Web -c Release -o artifacts/web
# servir artifacts/web/wwwroot avec n'importe quel serveur statique (le chemin de base doit être "/")
```

Sur le navigateur, ouvrir l'adresse puis utiliser « Installer l'application » (Chrome, Edge) ou « Sur l'écran d'accueil » (Safari iOS).

## Structure

| Projet | Rôle | Réutilisable par |
|---|---|---|
| `Wasl.Domain` | Entités, règles métier, algorithmes. Aucune dépendance externe. | Tous |
| `Wasl.Application` | Cas d'usage, interfaces (dépôts, services externes). | Tous |
| `Wasl.Client.Core` | Services du client : stockage local, synchronisation, appels à l'IA. Sans interface. | Web, Desktop, MAUI |
| `Wasl.UI` | Bibliothèque Razor : toute l'interface. | Web (Blazor WebAssembly), MAUI Blazor Hybrid |
| `Wasl.Web` | Hôte de la PWA : composition, manifeste, icônes, service worker. | — |
| `tests/Wasl.Domain.Tests` | Tests unitaires du domaine. | — |
| `tests/Wasl.Client.Core.Tests` | Tests des dépôts et de l'enregistrement des services. | — |
| `tests/Wasl.Web.Tests` | Contrôles du manifeste, du service worker et des traductions. | — |

Dépendances : `Web → UI, Client.Core → Application → Domain`. L'interface ne connaît pas l'hôte.

### Ajouter plus tard Desktop et applications natives

Un hôte **.NET MAUI Blazor Hybrid** (`Wasl.Maui`) référencera `Wasl.UI`, `Wasl.Client.Core`, `Wasl.Application` et `Wasl.Domain`, comme `Wasl.Web`. Il fournira ses propres implémentations des services dépendants de la plateforme (stockage SQLite, caméra, fichiers). Voir `docs/adr/0002-hotes-web-et-maui.md`.

## Conventions

- Aucun texte en dur dans l'interface : tout passe par `src/Wasl.UI/Resources/Strings.resx` (`L["Cle"]`). Un test le vérifie.
- Écrans pensés pour 360 px de large, cibles tactiles d'au moins 44 px.
- Hébergement dans un sous-dossier : adapter `<base href>` dans `index.html` **et** la constante `base` de `service-worker.published.js`.
- Versions des paquets centralisées dans `Directory.Packages.props`.

## Licence

Voir [`LICENSE`](LICENSE) (provisoire : tous droits réservés).
