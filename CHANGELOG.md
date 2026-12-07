# Journal des changements

Le format suit [Keep a Changelog](https://keepachangelog.com/fr/1.1.0/) et le versionnement [SemVer](https://semver.org/lang/fr/).
La version courante est définie dans `Directory.Build.props`.

## [Non publié]

### Ajouté

- Solution .NET 10 : `Wasl.Domain`, `Wasl.Application`, `Wasl.Client.Core`, `Wasl.UI` (bibliothèque Razor), `Wasl.Web` (hôte PWA).
- PWA installable avec manifeste, icônes et service worker hors ligne (US-002).
- Coquille de l'application : navigation, écran d'accueil, écran « Plus » avec la version (US-003).
- Dépôt en mémoire `InMemoryRepository<T>` et contrat `IRepository<T>` (suppression logique, dates gérées).
- Tests xUnit avec AutoFixture et AwesomeAssertions, structurés en Arrange / Act / Assert.
- Documentation : user stories, spécifications fonctionnelles et techniques, décisions d'architecture.
- Contrôle des licences de toutes les dépendances (`tools/check-licenses.sh`, exécuté par la CI) : seules les licences permissives sont acceptées.
