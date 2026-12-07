# Wasl — Spécifications techniques

Version 0.2 — 06/12/2026
Statut : brouillon à valider

Ce document décrit **comment** Wasl est construit. Ce qu'il fait est dans `specifications-fonctionnelles.md`, l'ordre de réalisation dans `user-stories.md`, les décisions structurantes dans `adr/`.

---

## 1. Plateforme

### 1.1 .NET 10 (LTS) pour démarrer, .NET 11 plus tard

| | .NET 10 | .NET 11 |
|---|---|---|
| Statut | Support à long terme (LTS) | Support standard (STS), environ deux ans |
| Sortie | Novembre 2025 | Novembre 2026 (annoncé avec .NET Conf) |
| Choix pour Wasl | **Oui** | Non pour l'instant |

Raisons de rester sur .NET 10 :

- C'est la version à support long : pas de migration forcée avant l'arrivée de la prochaine version LTS.
- .NET 11 est sorti il y a moins d'un mois. Il apporte des changements qui touchent directement Wasl : le paquet `Microsoft.Maui.Controls.Compatibility` n'est plus livré, **CoreCLR devient le runtime par défaut de MAUI**, ASP.NET Core 11 génère des documents OpenAPI 3.2 par défaut (changement cassant) et EF Core 11 exige .NET 11.
- Wasl vise MAUI Blazor Hybrid plus tard : mieux vaut attendre que ces changements soient digérés par les bibliothèques tierces.
- La migration est peu coûteuse car la plateforme est centralisée : `TargetFramework` dans `Directory.Build.props`, `sdk.version` dans `global.json`, versions dans `Directory.Packages.props`.

À réévaluer au premier correctif de .NET 11 ou à la sortie de la prochaine LTS, selon le calendrier annuel de Microsoft.

### 1.2 SDK et outillage

- SDK épinglé dans `global.json` (`10.0.100`, `rollForward: latestFeature`).
- `Directory.Build.props` : `net10.0`, `Nullable` activé, `ImplicitUsings`, `AnalysisLevel` à `latest`, build déterministe.
- Versions des paquets centralisées (`ManagePackageVersionsCentrally`) dans `Directory.Packages.props`. Les versions actuelles sont reprises du dépôt AlFariq et **sont à aligner sur le dernier correctif de .NET 10 au premier build**.
- Fichier solution au format `.slnx`.

---

## 2. Architecture

### 2.1 Vue d'ensemble

```mermaid
flowchart TB
    subgraph Hotes["Hôtes (un par plateforme)"]
        Web["Wasl.Web<br/>PWA Blazor WebAssembly"]
        Maui["Wasl.Maui (plus tard)<br/>MAUI Blazor Hybrid : Windows, macOS, Android, iOS"]
    end
    UI["Wasl.UI<br/>Bibliothèque Razor : toute l'interface"]
    Client["Wasl.Client.Core<br/>Stockage local, synchronisation, appels à l'IA"]
    App["Wasl.Application<br/>Cas d'usage et interfaces"]
    Dom["Wasl.Domain<br/>Entités, règles, algorithmes"]
    Web --> UI
    Web --> Client
    Maui --> UI
    Maui --> Client
    UI --> App
    Client --> App
    App --> Dom
```

Règles de dépendance :

- Le **domaine** n'a aucune dépendance (ni paquet, ni plateforme).
- L'**application** dépend du domaine. Elle définit les interfaces dont elle a besoin (`IRepository<T>`, extraction, synchronisation).
- Le **client** implémente ces interfaces. Il n'a pas d'interface graphique.
- L'**interface** (`Wasl.UI`) dépend de l'application et du domaine, jamais d'un hôte.
- Un **hôte** compose les services et fournit ce qui dépend de la plateforme.

### 2.2 Projets

| Projet | Contenu | Réutilisable par |
|---|---|---|
| `Wasl.Domain` | `Entity`, `AppInfo`, puis achats, lignes, produits, alias, familles, règles (cohérence, normalisation), algorithmes (rapprochement flou, optimiseur de courses) | Tous |
| `Wasl.Application` | `IRepository<T>`, puis cas d'usage (saisir un achat, valider un brouillon, calculer des statistiques), interfaces `IReceiptExtractor`, `ISyncRemote`, `ISecretStore` | Tous |
| `Wasl.Client.Core` | `InMemoryRepository<T>`, puis dépôt IndexedDB, file d'envoi, synchronisation, adaptateurs des fournisseurs d'IA | Web, Desktop, MAUI |
| `Wasl.UI` | Pages, composants, mise en page, ressources de traduction, CSS | Web, MAUI Blazor Hybrid |
| `Wasl.Web` | `Program.cs`, `index.html`, manifeste, icônes, service worker | — |
| `Wasl.Maui` (à créer) | Hôte natif et implémentations propres à la plateforme | — |

### 2.3 Ce que chaque hôte fournit

Certains services dépendent de la plateforme. Ils sont définis comme interfaces dans `Wasl.Application` et implémentés par l'hôte.

| Interface | Web (PWA) | MAUI |
|---|---|---|
| `IRepository<T>` (stockage) | IndexedDB par interopérabilité JavaScript | SQLite |
| `ISecretStore` (clé d'IA) | WebCrypto, clé dérivée d'une phrase secrète | `SecureStorage` |
| `IFilePicker` | `<InputFile>` | `FilePicker` de MAUI |
| `ICameraService` | `<InputFile capture="environment">` | `MediaPicker` de MAUI |
| `IShareService` | API Web Share, repli par téléchargement | `Share` de MAUI |
| `IConnectivity` | `navigator.onLine` et événements | `Connectivity` de MAUI |

Tant qu'un seul hôte existe, seules les interfaces réellement utilisées sont créées : on ne les ajoute pas par avance.

---

## 3. Pile technique

| Besoin | Choix | Raison |
|---|---|---|
| Interface | Blazor WebAssembly, composants Razor | Un seul langage (C#), logique réutilisable sur tous les hôtes |
| PWA | Modèle PWA de Blazor : manifeste, service worker, `service-worker-assets.js` | Installation, hors ligne, mise à jour à la demande |
| Stockage local | IndexedDB derrière `IRepository<T>`, par un petit module JavaScript maison | Pas de dépendance tierce ; même approche que AlFariq |
| Sérialisation | `System.Text.Json` | Intégré, schéma JSON dérivé des types avec `JsonSchemaExporter` |
| Validation de l'extraction | `System.Text.Json` en mode strict (membres inconnus refusés, annotations de nullabilité respectées) puis règles du domaine | Aucune dépendance ; le schéma envoyé à l'IA et la validation viennent des mêmes types |
| Appels à l'IA | `HttpClient` et une interface `IReceiptExtractor` ; un adaptateur par famille d'API | Aucun fournisseur imposé |
| Chiffrement de la clé | WebCrypto par interopérabilité JavaScript (PBKDF2 puis AES-GCM) | Disponible dans tous les navigateurs ; pas de clé en clair au repos |
| Réduction d'image | `canvas` par interopérabilité JavaScript | Blazor ne manipule pas les images nativement |
| PDF | Envoi direct si le modèle le lit ; sinon rendu en images avec pdf.js chargé à la demande | N'alourdit pas le démarrage |
| Rapprochement flou | Algorithme maison dans le domaine (trigrammes ou Jaro-Winkler) | Quelques dizaines de lignes ; fonctionne hors ligne |
| Serveur distant | Supabase : Postgres, authentification, stockage de fichiers, règles d'accès par ligne | Offre gratuite au départ ; pas de serveur à maintenir |
| Accès à Supabase | `HttpClient` direct (REST) derrière `ISyncRemote` ; le client C# communautaire est à évaluer | Limite la dépendance à un paquet non officiel |
| Statistiques | Calcul local à partir des données locales | Quelques milliers de lignes par an : pas de vue serveur nécessaire |
| Graphiques | HTML et SVG générés en Razor au début ; bibliothèque seulement si le besoin le justifie | Pas de dépendance prématurée |

### 3.1 Outils de test

| Outil | Rôle | Remarque |
|---|---|---|
| xUnit 2 | Tests unitaires | Version 2.9.x, compatible avec `AutoFixture.Xunit2` |
| AutoFixture | Données de test | Pour les valeurs dont le contenu n'importe pas |
| **AwesomeAssertions** | Assertions `.Should()` | Voir ci-dessous |
| bUnit (plus tard) | Tests de composants Razor | À ajouter avec les premières pages riches |
| Playwright (plus tard) | Parcours dans un vrai navigateur (hors ligne, installation, IndexedDB) | À ajouter avec US-004 |

**FluentAssertions ou AwesomeAssertions.** Tu as demandé FluentAssertions. Depuis la version 8, FluentAssertions est sous licence commerciale pour un usage professionnel. AwesomeAssertions en est un fork maintenu sous licence Apache 2.0, avec la même API (seul l'espace de noms change : `using AwesomeAssertions;`). Comme Wasl peut s'ouvrir à d'autres et que AlFariq l'utilise déjà, **la solution utilise AwesomeAssertions**. Passer à FluentAssertions demande de changer le paquet dans `Directory.Packages.props` et les `using` des tests ; les assertions restent identiques. À vérifier : les conditions de licence en vigueur de FluentAssertions pour ton cas.

### 3.2 Licences des dépendances

Wasl peut être commercialisé : seules les licences permissives sont acceptées (MIT, Apache-2.0, BSD-2-Clause, BSD-3-Clause, ISC). Un contrôle automatique (`tools/check-licenses.sh`, outil `nuget-license` épinglé) tourne dans la CI sur toutes les dépendances, transitives et de test comprises. Décision : `adr/0006-licences-des-dependances.md`.

Vérifié à la source le 07/12/2026 :

| Composant | Licence | Livré dans l'application ? |
|---|---|---|
| ASP.NET Core et Blazor | MIT | Oui |
| xUnit | Apache-2.0 | Non (tests) |
| AutoFixture | MIT | Non (tests) |
| AwesomeAssertions 9.4.0 | Apache-2.0 | Non (tests) |
| nuget-license 4.0.19 | Apache-2.0 | Non (outil de CI) |

Non vérifié à la source : `Microsoft.Extensions.*`, SDK de test, lanceur de tests xUnit (attendus MIT), Pillow (génération des icônes, non livré), pdf.js et MAUI (prévus, pas encore utilisés). Le contrôle de la CI les couvre tous sauf pdf.js, qui n'est pas un paquet NuGet.

Hors bibliothèques : les conditions de l'offre Supabase et celles des fournisseurs d'IA s'appliquent à l'exploitation commerciale et sont à lire avant toute vente.

### 3.3 Convention de test

Chaque test est découpé en trois blocs commentés, dans cet ordre, même quand un bloc est vide :

```csharp
[Fact]
public async Task UpdateAsync_changes_the_stored_values_and_the_modification_date_only()
{
    // Arrange
    var (repository, clock) = CreateSut();
    var sample = NewSample();
    await repository.AddAsync(sample);
    clock.Advance(TimeSpan.FromHours(1));
    var edited = new Sample { Id = sample.Id, Label = "Nouveau libellé" };

    // Act
    await repository.UpdateAsync(edited);
    var stored = await repository.GetAsync(sample.Id);

    // Assert
    stored!.Label.Should().Be("Nouveau libellé");
    stored.UpdatedAt.Should().Be(_start.AddHours(1));
}
```

Règles : un test vérifie un comportement ; l'horloge s'injecte (`TimeProvider`) ; pas de réseau ni d'ordre d'exécution imposé ; nom `Methode_ou_sujet_comportement_attendu`.

---

## 4. Extraction par l'IA

### 4.1 Pipeline

1. **Capture** : photo (`<InputFile capture>`) ou import. L'image est réduite à environ 1 600 px sur le grand côté avant envoi pour limiter le coût et le délai.
2. **PDF** : envoyé tel quel si le modèle déclare lire les PDF, sinon rendu en images page par page.
3. **Appel** à l'IA avec un prompt fixe et un schéma JSON strict.
4. **Validation** : lecture stricte du JSON, puis règles du domaine (RG-02 cohérence des totaux). En cas d'échec, **une seule relance** avec l'erreur renvoyée au modèle.
5. **Rapprochement** avec le catalogue (§ 6).
6. **Relecture** par l'utilisateur, enregistrement local, mise en file pour la synchronisation.

### 4.2 Aucun modèle imposé

L'utilisateur saisit le point d'accès, le nom du modèle et ses **capacités** :

```csharp
public sealed record ModelCapabilities(bool ReadsImages, bool ReadsPdf, bool StructuredOutput);
```

| Capacité absente | Comportement |
|---|---|
| Sortie structurée | Le schéma est donné dans le prompt, la réponse est extraite puis validée, avec une relance en cas d'échec |
| Lecture de PDF | Les pages sont rendues en images avant envoi |
| Lecture d'images | Le modèle ne convient pas tel quel (une reconnaissance de texte locale serait une option à étudier plus tard) |

Un test de configuration (US-011) vérifie ces capacités avec un ticket d'exemple. La qualité d'extraction varie d'un modèle à l'autre : le modèle et la version du prompt sont enregistrés sur chaque ticket.

### 4.3 Appels depuis le navigateur

L'appel part du navigateur vers le fournisseur choisi, avec la clé de l'utilisateur. Points à vérifier fournisseur par fournisseur : **CORS**, et l'éventuel en-tête exigé pour autoriser l'accès depuis un navigateur. Si un fournisseur refuse les appels navigateur, une **fonction Edge Supabase** peut relayer l'appel sans conserver la clé ; la clé transite alors par ce relais, ce qui doit être dit à l'utilisateur.

### 4.4 Format de sortie

Je retiens le **JSON avec schéma strict** : les tickets sont imbriqués (ticket, lignes, paiements), ce que les sorties structurées gèrent nativement et que CSV ou YAML représentent mal. Le schéma est dérivé des types C# (`JsonSchemaExporter`) : un seul endroit à maintenir.

Conventions : montants en **centimes entiers**, dates en **ISO 8601**, quantités en décimal ; un champ illisible vaut `null` avec un score de confiance, jamais une valeur inventée.

```json
{
  "ticket": {
    "date_achat": "2026-12-05T17:42:00+01:00",
    "enseigne": "Carrefour",
    "ville": "Lyon",
    "total_ttc_cts": 4870,
    "total_ht_cts": 4365,
    "total_tva_cts": 505,
    "remise_totale_cts": 320,
    "solde_fidelite_cts": 1240
  },
  "lignes": [
    {
      "nom_technique": "LAIT XD2S 1L",
      "quantite": 6,
      "unite": "piece",
      "prix_unitaire_cts": 105,
      "remise_cts": 0,
      "gain_fidelite_cts": 12,
      "eligible_titre_resto": true,
      "garantie_2_ans": false,
      "confiance": 0.92
    }
  ],
  "paiements": [
    { "methode": "Carte bancaire", "montant_cts": 3870 },
    { "methode": "Titre-restaurant", "montant_cts": 1000 }
  ]
}
```

---

## 5. Modèle de données

Chaque entité hérite de `Entity` : identifiant GUID version 7 créé côté client (triable par date, définitif même hors ligne), `CreatedAt`, `UpdatedAt`, `DeletedAt` (suppression logique), tous en UTC.

| Table | Portée | Champs principaux | Remarque |
|---|---|---|---|
| `stores` | Commune | nom, code, ville | Distance et exclusion vont dans `user_store_prefs` |
| `products` | Commune | nom lisible, marque, unité de mesure, contenance, `family_id`, éligibilité par défaut, garantie par défaut, statut (proposé ou validé), `created_by` | Articles du catalogue |
| `product_families` | Commune | nom | Regroupement pour les moyennes |
| `product_aliases` | Commune | `store_id`, nom technique normalisé, `product_id`, nombre de confirmations, statut | Unique sur (`store_id`, nom normalisé) |
| `receipts` | Privée ou foyer | `buyer_id`, `household_id`, `store_id`, `purchased_at`, totaux HT, TVA et TTC, remise, solde de fidélité, source (ticket ou manuel), `image_path`, statut (à vérifier ou validé), `visibility` (privé ou foyer), `budget_scope` (foyer, personnel ou hors budget), modèle et version du prompt | Un enregistrement par achat |
| `receipt_items` | Suit le ticket | `receipt_id`, `alias_id`, `product_id`, nom brut, quantité, unité, prix unitaire, remise, gain de fidélité, éligibilité titre-restaurant, fin de garantie | `product_id` vide tant que l'article n'est pas identifié |
| `payments` | Suit le ticket | `receipt_id`, méthode, montant | Plusieurs par ticket |
| `households` | Foyer | nom | Un foyer par utilisateur au plus |
| `household_members` | Foyer | `household_id`, `user_id`, rôle | Invitations et départs |
| `shopping_lists`, `shopping_list_items` | Foyer ou privée | `owner_id`, `household_id` (vide si personnelle), `product_id` ou `family_id`, quantité, contraintes | Liste de courses en cours |
| `user_store_prefs` | Privée | `user_id`, `store_id`, distance, favori, exclu | Préférences par enseigne |
| `settings` | Privée | fournisseur, point d'accès, modèle, capacités, préférences | **La clé d'IA reste locale** |

**Dès la V1, chaque donnée privée porte `user_id` et, si elle peut être partagée, `household_id`** (vide au départ) : les ajouter plus tard imposerait une migration pénible.

**Schéma local versionné.** Chaque évolution passe par une **nouvelle migration** ; une migration déjà livrée n'est jamais modifiée.

---

## 6. Rapprochement des articles

1. **Normalisation** du nom technique : minuscules, accents et ponctuation retirés, espaces unifiés.
2. **Recherche exacte** sur (enseigne, nom normalisé) dans les alias.
3. **Recherche floue** en cas d'échec, dans le domaine (hors ligne).
4. Pour les articles encore inconnus, **un seul appel groupé** à l'IA par ticket (enseigne, ligne brute, prix) qui propose nom lisible, marque, unité et famille.
5. **L'utilisateur confirme ou corrige** : chaque confirmation crée un alias, donc le catalogue s'enrichit à chaque ticket.

---

## 7. Statistiques et optimiseur de courses

- Les statistiques se calculent **localement** à partir des données locales.
- Prix comparés : **prix normalisé** (€/kg, €/L, €/unité) net de remise, avec la date de l'observation.
- Pour chaque article de la liste, l'optimiseur prend le dernier prix normalisé observé dans chaque enseigne.
- **Mode une seule enseigne** : total de la liste par enseigne, puis classement.
- **Mode plusieurs enseignes** : prix le plus bas par article, avec un coût réglable par enseigne supplémentaire (distance, temps).
- Les **contraintes** (enseigne exclue, marque imposée, titre-restaurant, distance) filtrent les candidats avant le calcul. Avec quelques enseignes, un calcul exhaustif simple suffit.
- Le calcul vit dans le **domaine** : testable sans interface ni stockage.

---

## 8. Synchronisation

- **Local d'abord** : les écritures vont d'abord en local, puis dans une file d'envoi rejouée dès que le réseau revient.
- Lecture **incrémentale** par `updated_at`.
- Conflit entre deux modifications : **la plus récente l'emporte** (suffisant pour un utilisateur seul ; à revoir si plusieurs appareils écrivent en parallèle).
- Les suppressions sont **logiques** (`deleted_at`) pour se propager.
- Les **tables communes** se lisent de façon incrémentale et se mettent en cache local. Une écriture concurrente sur le catalogue commun passe par une **proposition validée**, pas par la dernière modification, pour qu'une erreur ne se propage pas à tous.
- Les images partent en différé vers un **bucket privé**, rangé par `user_id`.
- Reprise sans doublon après une coupure en cours d'envoi (identifiants créés côté client).

---

## 9. Sécurité et confidentialité

- **Clé d'IA** : stockée chiffrée (WebCrypto, phrase secrète) dans IndexedDB ; jamais envoyée à Supabase, jamais écrite dans les journaux.
- **Règles d'accès par ligne** (Postgres) selon la portée :
  - tables communes : lisibles par tout utilisateur connecté, écriture limitée aux ajouts et propositions ;
  - tables privées : limitées à `user_id = auth.uid()` ;
  - tables de foyer : lisibles par les membres du foyer.
  Un achat privé n'entre jamais dans les statistiques du foyer.
- **Politique de contenu stricte** (CSP), aucun script tiers, dépendances verrouillées : c'est la défense principale contre un vol de clé par injection de script.
- Les paramètres indiquent que **le ticket est envoyé au fournisseur d'IA choisi**. Un ticket peut révéler un numéro de carte de fidélité ou les derniers chiffres d'une carte bancaire.
- **Export et suppression complets** des données, locales et distantes.
- Compte : authentification par e-mail ; l'application reste utilisable sans compte.

---

## 10. PWA

- **Manifeste** : nom, couleurs, affichage autonome, icônes 192, 512 et maskable (un test les vérifie).
- **Service worker** :
  - en développement : vide, pour ne jamais servir de fichiers périmés ;
  - publié : met l'application en cache après la première visite, sert `index.html` pour toute navigation interne, ne met en cache que les requêtes de même origine (les appels à l'IA et à Supabase passent toujours par le réseau).
- **Mise à jour à la demande** : la nouvelle version attend que l'utilisateur accepte (`SKIP_WAITING`), pour ne pas s'activer pendant une saisie (US-010).
- **Sous-dossier** : adapter `<base href>` dans `index.html` **et** la constante `base` de `service-worker.published.js`.
- **iOS** : le stockage d'un site non installé peut être purgé après une période d'inactivité (à vérifier sur la version ciblée). Installer l'application sur l'écran d'accueil, demander le stockage persistant et proposer l'export régulier (US-009). Les notifications exigent l'application installée.

---

## 11. Qualité et tests

| Niveau | Ce qui est testé | Où |
|---|---|---|
| Unitaire | Règles du domaine, dépôts, normalisation, optimiseur | `tests/Wasl.Domain.Tests`, `tests/Wasl.Client.Core.Tests` |
| Statique | Manifeste, icônes, service worker, clés de traduction | `tests/Wasl.Web.Tests` |
| Composants | Pages et formulaires | bUnit, à ajouter |
| Navigateur | Hors ligne, installation, IndexedDB réel | Playwright, à ajouter avec US-004 |
| Qualité d'extraction | 20 à 30 tickets réels contre une saisie de référence | À la demande, hors CI (US-013) |
| Licences | Toutes les dépendances NuGet sont sous licence permissive | `tools/check-licenses.sh`, dans la CI |

**Jalon de faisabilité (US-013).** Mesures : lignes exactes, totaux exacts, tickets sans correction, durée et coût par ticket, pour deux ou trois modèles. Proposition de seuil, à confirmer : **90 % de lignes exactes et moins de 2 minutes par ticket**. Le coût par ticket est à mesurer avant de promettre quoi que ce soit.

CI (`.github/workflows/ci.yml`) : restauration, contrôle des licences, build en Release, tests, publication de la PWA, contrôle de la présence du manifeste et du service worker.

---

## 12. Risques

| Risque | Effet | Parade |
|---|---|---|
| Extraction imparfaite (abréviations, poids variables, remises sur ligne séparée, consignes, plusieurs TVA) | Statistiques fausses | Relecture obligatoire, contrôle de cohérence, confiance par ligne, jalon US-013 |
| Normalisation des articles | Partie la plus longue du produit | Catalogue construit par confirmations, alias par enseigne, file « à identifier » |
| « Meilleur prix » = meilleur prix payé, pas prix en rayon | Conseil vieillissant | Afficher la date de la dernière observation |
| Périmètre large (scan, catalogue, statistiques, courses) | Dispersion | Livraison par US indépendantes, points de contrôle |
| Clé d'IA dans le navigateur | Vol de clé | Chiffrement, CSP stricte, aucune dépendance tierce |
| Fournisseur qui refuse les appels navigateur | Extraction impossible | Relais Edge, ou autre fournisseur |
| Purge du stockage sur iOS | Perte de données | Installation, stockage persistant, export régulier, synchronisation |
| Ouverture à d'autres utilisateurs | Coût d'hébergement (images) | Compression, plafonds (US-060) |
| Catalogue commun | Doublons, erreurs, détournement | Statut proposé ou validé, historique, annulation |
| Règles d'accès par foyer | Fuite entre membres | Tests de cas précis (achat privé, hors budget, départ d'un membre) avant d'ouvrir le partage |
| Changements de .NET 11 pour MAUI | Migration difficile | Rester en .NET 10 LTS (§ 1.1) |

---

## 13. Points ouverts

- Client C# communautaire pour Supabase, ou `HttpClient` direct ?
- Bibliothèque de graphiques, ou SVG maison ?
- Détecter la capacité des modèles automatiquement, ou la laisser déclarer ?
- Lecture locale des tickets (reconnaissance de texte) pour les modèles sans lecture d'images ?
- Hébergement de la PWA (GitHub Pages, Azure Static Web Apps, Cloudflare Pages ou autre) et nom de domaine.
- Choix de la licence avant ouverture.

---

## 14. Sources

- [InfoQ — .NET 11 : sortie, support standard de deux ans, changements pour MAUI, ASP.NET Core et EF Core](https://infoq.com/news/2026/11/dotnet-11-release)
- Dépôt de référence : `github.com/masoltani/alfariq` (structure de la solution, fichiers PWA, CI).
