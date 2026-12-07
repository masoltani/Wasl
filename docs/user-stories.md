# Wasl — User stories

Version 0.2 — 06/12/2026
Statut : brouillon à valider

---

## 1. Comment lire ce document

### 1.1 Principes de découpage

- Les user stories (US) sont **numérotées dans l'ordre de développement prévu**. Une US ne dépend que d'US de numéro inférieur.
- **Chaque US est livrable seule.** Elle laisse l'application utilisable et n'oblige pas à commencer la suivante : on peut s'arrêter plusieurs jours entre deux US sans rien casser et sans bloquer l'utilisateur.
- **Pas de fonction à moitié visible.** Un menu ou un écran n'apparaît que lorsque l'US qui le remplit est livrée : jamais d'entrée de menu qui mène à une page vide.
- Le développement avance par **releases (R0 à R8)**. Chaque release est utilisable seule et apporte de la valeur.
- **On commence par ce qu'on peut voir et toucher** : R0 donne une application installable et un suivi de dépenses manuel, sans compte, sans serveur, sans IA.
- **La PWA est installable dès l'US-002**, avant toute fonction métier, pour ne plus passer par le navigateur et l'adresse à chaque utilisation.
- **La faisabilité de l'extraction par IA se vérifie tôt** (US-012 puis US-013), sans attendre la fin du catalogue : si l'extraction est mauvaise, mieux vaut le savoir avant d'avoir construit le reste.
- Les US de R0 et R1 sont détaillées avec critères d'acceptation. Les releases suivantes sont volontairement plus courtes : elles seront détaillées juste avant leur développement.
- Les US marquées **[Enabler]** sont techniques. Elles ne sont pas visibles par l'utilisateur mais conditionnent les suivantes.

### 1.2 Format

> **US-xxx — Titre**
> En tant que *[rôle]*, je veux *[action]* afin de *[bénéfice]*.
> Priorité : M (Must) / S (Should) / C (Could) — Taille : S / M / L — Complexité — Impact — Dépend de : US-xxx
> Critères d'acceptation : liste de comportements vérifiables.

**Taille** (un seul développeur) : **S** = environ 1 à 2 jours, **M** = 3 à 5 jours, **L** = plus d'une semaine (à redécouper avant de commencer).

**Complexité** : *faible* = on sait faire, peu d'inconnues ; *moyenne* = plusieurs cas limites ou une intégration ; *élevée* = risque technique ou règles nombreuses.

**Impact** : *élevé* = sans cette US le produit n'a pas de valeur, ou des données sont en danger ; *moyen* = améliore nettement l'usage ; *faible* = confort.

### 1.3 Définition de « terminé » (DoD)

Une US est terminée quand :
1. Les critères d'acceptation sont vérifiés (manuellement ou par test).
2. Le comportement **hors ligne** est vérifié lorsque l'US touche des données (en mode avion).
3. Les textes sont en français via les ressources de traduction (pas de texte en dur).
4. L'écran est utilisable sur mobile (360 px de large) et au clavier.
5. Les tests automatisés pertinents sont écrits (xUnit, AutoFixture, AwesomeAssertions, blocs Arrange / Act / Assert) et la CI est verte.
6. Le déploiement sur l'environnement de test fonctionne et l'application installée se met à jour.
7. Le journal des changements (`CHANGELOG.md`) est à jour.

### 1.4 Rôles

Les rôles sont **contextuels**, pas des types de compte :

- **Utilisateur** : toute personne qui utilise l'application, avec sa propre clé d'IA.
- **Acheteur** : l'utilisateur qui a fait un achat (il décide de sa visibilité et de son imputation).
- **Administrateur de foyer** : l'utilisateur qui a créé le foyer et gère ses membres.
- **Membre** : un utilisateur qui appartient à un foyer.
- **Modérateur du catalogue** : celui qui valide les propositions de correction du catalogue commun (toi seul au départ).

---

## 2. Vue d'ensemble : le backlog dans l'ordre

| Ordre | US | Titre | Taille | Complexité | Impact | Dépend de |
|---|---|---|---|---|---|---|
| **R0 — Je vois et je touche (hors ligne, sans IA)** | | | | | | |
| 1 | US-001 | [Enabler] Solution, CI et premier déploiement | S | Faible | Élevé | — |
| 2 | US-002 | Installer l'application sur mon appareil | S | Faible | Élevé | US-001 |
| 3 | US-003 | Naviguer dans l'application | S | Faible | Moyen | US-002 |
| 4 | US-004 | [Enabler] Garder mes données sur l'appareil | M | Moyenne | Élevé | US-003 |
| 5 | US-005 | Saisir un achat | S | Faible | Élevé | US-004 |
| 6 | US-006 | Consulter l'historique de mes achats | S | Faible | Élevé | US-005 |
| 7 | US-007 | Détailler un achat article par article | M | Moyenne | Élevé | US-005 |
| 8 | US-008 | Voir mes dépenses du mois | S | Faible | Élevé | US-005 |
| 9 | US-009 | Sauvegarder et restaurer mes données | S | Moyenne | Élevé | US-005 |
| 10 | US-010 | Être prévenu d'une nouvelle version | S | Moyenne | Moyen | US-002 |
| **R1 — Scan et IA** | | | | | | |
| 11 | US-011 | Configurer mon IA et la tester | M | Moyenne | Élevé | US-003 |
| 12 | US-012 | Extraire les données d'un ticket (image) | M | Élevée | Élevé | US-011 |
| 13 | US-013 | [Enabler] Mesurer la qualité d'extraction (jalon de faisabilité) | S | Moyenne | Élevé | US-012 |
| 14 | US-014 | Créer un achat à partir de l'extraction | M | Moyenne | Élevé | US-007, US-012 |
| 15 | US-015 | Être averti quand le ticket est incohérent | S | Faible | Élevé | US-014 |
| 16 | US-016 | Repérer les lignes douteuses | S | Moyenne | Moyen | US-014 |
| 17 | US-017 | Prendre un ticket en photo | S | Moyenne | Élevé | US-012 |
| 18 | US-018 | Importer un PDF | M | Élevée | Moyen | US-012 |
| 19 | US-019 | Conserver l'original du ticket | S | Moyenne | Élevé | US-014 |
| 20 | US-020 | Éviter les doublons | S | Faible | Moyen | US-014 |
| 21 | US-021 | Scanner hors ligne, extraire plus tard | M | Élevée | Moyen | US-014, US-004 |
| **R2 — Catalogue des articles** | | | | | | |
| 22 | US-022 | Gérer le catalogue de produits | M | Moyenne | Élevé | US-004 |
| 23 | US-023 | Relier un article d'achat à un produit | S | Faible | Élevé | US-007, US-022 |
| 24 | US-024 | Reconnaître automatiquement les noms déjà vus | S | Faible | Élevé | US-023 |
| 25 | US-025 | Identifier les articles inconnus avec une proposition | M | Moyenne | Élevé | US-024 |
| 26 | US-026 | Obtenir un nom lisible proposé par l'IA | M | Moyenne | Moyen | US-025, US-011 |
| 27 | US-027 | Regrouper des produits par famille | S | Faible | Moyen | US-022 |
| 28 | US-028 | Fusionner deux produits en double | S | Moyenne | Moyen | US-022 |
| 29 | US-029 | Comparer au kilo, au litre ou à l'unité | M | Moyenne | Élevé | US-022 |
| **R3 — Statistiques** | | | | | | |
| 30 | US-030 | Statistiques d'une enseigne | S | Faible | Moyen | US-005 |
| 31 | US-031 | Fréquence d'achat d'un article | S | Faible | Moyen | US-024 |
| 32 | US-032 | Meilleurs prix d'un article | M | Moyenne | Élevé | US-029, US-024 |
| 33 | US-033 | Statistiques d'une famille | S | Faible | Moyen | US-027, US-031 |
| 34 | US-034 | Suivre mes titres-restaurant | S | Faible | Moyen | US-007 |
| **R4 — Compte et synchronisation** | | | | | | |
| 35 | US-035 | Créer un compte et me connecter | M | Moyenne | Élevé | US-003 |
| 36 | US-036 | Synchroniser mes achats | L | Élevée | Élevé | US-035, US-005 |
| 37 | US-037 | Synchroniser mon catalogue | M | Élevée | Élevé | US-036, US-022 |
| 38 | US-038 | Synchroniser les originaux de tickets | M | Moyenne | Moyen | US-036, US-019 |
| 39 | US-039 | Voir l'état de la synchronisation | S | Faible | Moyen | US-036 |
| 40 | US-040 | Exporter et supprimer mes données en ligne | S | Moyenne | Moyen | US-036 |
| **R5 — Liste de courses** | | | | | | |
| 41 | US-041 | Régler mes enseignes (distance, exclusion) | S | Faible | Moyen | US-005 |
| 42 | US-042 | Constituer ma liste de courses | S | Faible | Élevé | US-022 |
| 43 | US-043 | Savoir où acheter chaque article et le gain | M | Élevée | Élevé | US-032, US-042 |
| 44 | US-044 | Orienter la recommandation avec mes critères | M | Élevée | Élevé | US-043, US-041 |
| 45 | US-045 | Transformer mes courses en achat | S | Faible | Moyen | US-042, US-005 |
| **R6 — Garanties et fidélité** | | | | | | |
| 46 | US-046 | Suivre mes garanties | S | Faible | Moyen | US-007 |
| 47 | US-047 | Retrouver la preuve d'achat d'une garantie | S | Faible | Moyen | US-019, US-046 |
| 48 | US-048 | Être rappelé avant la fin d'une garantie | M | Élevée | Faible | US-046 |
| 49 | US-049 | Suivre mes soldes de fidélité | S | Faible | Faible | US-007 |
| **R7 — Foyer, partage et catalogue commun** | | | | | | |
| 50 | US-050 | Profiter du catalogue commun | M | Élevée | Élevé | US-037 |
| 51 | US-051 | Proposer une correction du catalogue commun | M | Moyenne | Moyen | US-050 |
| 52 | US-052 | Modérer le catalogue commun | M | Moyenne | Moyen | US-051 |
| 53 | US-053 | Créer un foyer et inviter des membres | M | Moyenne | Élevé | US-035 |
| 54 | US-054 | Choisir la visibilité d'un achat | M | Élevée | Élevé | US-053, US-036 |
| 55 | US-055 | Imputer un achat au budget | S | Moyenne | Élevé | US-054 |
| 56 | US-056 | Voir les statistiques du foyer et les miennes | M | Moyenne | Élevé | US-055 |
| 57 | US-057 | Partager la liste de courses du foyer | M | Moyenne | Moyen | US-053, US-042, US-036 |
| 58 | US-058 | Quitter un foyer sans perdre mes données | S | Moyenne | Moyen | US-053 |
| **R8 — Ouverture à d'autres utilisateurs** | | | | | | |
| 59 | US-059 | Inviter un ami à utiliser Wasl | S | Faible | Moyen | US-035 |
| 60 | US-060 | Limiter l'usage et le stockage par utilisateur | M | Moyenne | Moyen | US-036 |
| 61 | US-061 | Afficher les conditions d'utilisation et la confidentialité | S | Faible | Moyen | US-035 |

### Estimation par release

Ordre de grandeur pour un seul développeur, en jours de travail (S = 1 à 2, M = 3 à 5, L = 6 à 10, tests et documentation compris). À affiner : elle sert à choisir où s'arrêter, pas à planifier.

| Release | US | Effort | Ce qu'on obtient |
|---|---|---|---|
| R0 | 10 | 14 à 26 j (dont 3 à 6 j déjà faits : US-001 à US-003) | Application installée, suivi de dépenses manuel, sauvegarde |
| R1 | 11 | 21 à 37 j | Du ticket à l'achat détaillé, sans saisie |
| R2 | 8 | 16 à 28 j | Noms lisibles, catalogue qui s'enrichit |
| R3 | 5 | 7 à 13 j | Statistiques par enseigne, article, famille |
| R4 | 6 | 17 à 29 j | Compte, sauvegarde en ligne, plusieurs appareils |
| R5 | 5 | 9 à 16 j | Liste de courses et conseil d'achat |
| R6 | 4 | 6 à 11 j | Garanties et fidélité |
| R7 | 9 | 23 à 39 j | Foyer, partage, catalogue commun |
| R8 | 3 | 5 à 9 j | Ouverture à d'autres utilisateurs |
| **Total** | **61** | **118 à 208 j** | |

Pour un usage personnel, **R0 à R3 suffisent** (environ 58 à 104 j) : suivi, scan, catalogue et statistiques, sans compte ni serveur. R4 devient utile dès qu'on veut plusieurs appareils ou une sauvegarde en ligne ; R7 et R8 ne concernent que le partage et l'ouverture.

Cette estimation remplace celle du document d'analyse (43 à 65 j), qui comptait moins de fonctions et des US plus grosses.

### Points de contrôle

| Après | Ce qu'on a | Question à se poser |
|---|---|---|
| **US-003** | Une PWA installée sur le téléphone, qui s'ouvre hors ligne | L'installation se passe-t-elle bien sur mes appareils (Android, iOS, ordinateur) ? |
| **US-009** | Un suivi de dépenses manuel complet, sauvegardable | Est-ce que je saisis vraiment mes achats ? À quelle fréquence ? |
| **US-013** | L'extraction d'un ticket et sa mesure sur des tickets réels | Faisabilité : proposition de seuil, à confirmer : au moins 90 % des lignes exactes sans correction et moins de 2 minutes par ticket. Sinon changer de modèle ou de prompt avant d'aller plus loin. |
| **US-021** | Le scan complet de bout en bout | Est-ce plus rapide que saisir à la main ? |
| **US-032** | Les meilleurs prix par article | Les prix observés sont-ils assez nombreux pour conseiller ? |
| **US-037** | Données sauvegardées en ligne | Faut-il vraiment ouvrir aux autres (R7, R8) ? |

---

## 3. R0 — Je vois et je touche

Objectif : une application installée sur le téléphone, qui suit les dépenses à la main. Aucune IA, aucun compte, aucun serveur. Les données restent sur l'appareil.

### US-001 — [Enabler] Solution, CI et premier déploiement

En tant que développeur, je veux une solution .NET en projets séparés avec une chaîne d'intégration continue afin de livrer chaque US en confiance.

Priorité : M — Taille : S — Complexité : faible — Impact : élevé — Dépend de : —

Critères d'acceptation :
- La solution compile et ses tests passent avec `dotnet build` et `dotnet test`.
- La CI exécute le build, les tests et la publication de la PWA à chaque modification.
- La CI échoue si le manifeste ou le service worker manque dans la publication.
- Une version déployée est accessible à une adresse HTTPS.
- Le `README.md` explique comment démarrer.

Statut : **fait dans la solution fournie** (le déploiement HTTPS reste à brancher selon l'hébergeur choisi).

### US-002 — Installer l'application sur mon appareil

En tant qu'utilisateur, je veux installer Wasl sur l'écran d'accueil afin de l'ouvrir comme une application, sans passer par le navigateur ni l'adresse.

Priorité : M — Taille : S — Complexité : faible — Impact : élevé — Dépend de : US-001

Critères d'acceptation :
- Le navigateur propose l'installation (Chrome, Edge) ou l'installation manuelle fonctionne (Safari iOS, « Sur l'écran d'accueil »).
- L'application installée s'ouvre en plein écran, avec son nom et son icône.
- Après une première visite en ligne, l'application s'ouvre en mode avion.
- Le manifeste déclare un nom, une couleur, un mode d'affichage autonome et des icônes 192, 512 et maskable.

Statut : **fait dans la solution fournie.**

### US-003 — Naviguer dans l'application

En tant qu'utilisateur, je veux une barre de navigation et un écran d'accueil afin de me repérer dans l'application.

Priorité : M — Taille : S — Complexité : faible — Impact : moyen — Dépend de : US-002

Critères d'acceptation :
- Une barre de navigation en bas propose Accueil et Plus.
- L'écran « Plus » affiche le nom et la version de l'application.
- Une adresse inconnue affiche une page « introuvable » avec un retour à l'accueil.
- Tous les textes viennent des ressources de traduction.
- Chaque nouvelle US ajoute son entrée de navigation quand elle est livrée, pas avant.

Statut : **fait dans la solution fournie.**

### US-004 — [Enabler] Garder mes données sur l'appareil

En tant qu'utilisateur, je veux que mes données restent sur mon appareil après avoir fermé l'application afin de ne rien perdre entre deux usages.

Priorité : M — Taille : M — Complexité : moyenne — Impact : élevé — Dépend de : US-003

Critères d'acceptation :
- Les données sont stockées dans IndexedDB derrière `IRepository<T>` ; l'implémentation en mémoire reste disponible pour les tests.
- Chaque entité a un identifiant créé côté client, une date de création, de modification et de suppression logique.
- Le schéma est versionné ; chaque évolution passe par une nouvelle migration, jamais en modifiant une migration livrée.
- L'application demande au navigateur de ne pas effacer les données (stockage persistant) et fonctionne si la demande est refusée.
- Si le stockage est indisponible, un message clair s'affiche au lieu d'un écran vide.

### US-005 — Saisir un achat

En tant qu'utilisateur, je veux enregistrer un achat avec son enseigne, sa date et son montant afin de suivre mes dépenses, même sans ticket.

Priorité : M — Taille : S — Complexité : faible — Impact : élevé — Dépend de : US-004

Critères d'acceptation :
- Un formulaire demande l'enseigne (saisie libre avec suggestions des enseignes déjà utilisées), la date et l'heure (par défaut maintenant) et le montant TTC.
- Un moyen de paiement peut être indiqué (carte, espèces, titre-restaurant, autre) ; plusieurs montants par moyen sont possibles.
- L'achat est marqué « sans ticket » : aucune pièce jointe n'est demandée.
- Un montant vide, négatif ou une date dans le futur sont refusés avec un message.
- L'achat enregistré apparaît immédiatement dans l'historique (US-006) dès qu'elle est livrée ; sinon un message confirme l'enregistrement.
- Fonctionne en mode avion.

### US-006 — Consulter l'historique de mes achats

En tant qu'utilisateur, je veux parcourir mes achats afin de retrouver ce que j'ai acheté, où et quand.

Priorité : M — Taille : S — Complexité : faible — Impact : élevé — Dépend de : US-005

Critères d'acceptation :
- La liste affiche les achats du plus récent au plus ancien avec enseigne, date et montant.
- Elle se filtre par enseigne, par période et par montant.
- Le détail d'un achat affiche tous ses champs.
- Je peux modifier ou supprimer un achat ; la suppression demande une confirmation et peut être annulée juste après.
- Fonctionne avec plusieurs centaines d'achats sans ralentissement visible.

### US-007 — Détailler un achat article par article

En tant qu'utilisateur, je veux saisir les articles d'un achat afin de suivre ce que j'achète et à quel prix.

Priorité : M — Taille : M — Complexité : moyenne — Impact : élevé — Dépend de : US-005

Critères d'acceptation :
- Un achat peut avoir zéro, une ou plusieurs lignes : nom, quantité, prix unitaire, remise éventuelle.
- Les champs « éligible titre-restaurant », « gain de fidélité » et « garantie 2 ans » existent par ligne et sont facultatifs.
- Le total des lignes s'affiche en direct à côté du total de l'achat, avec l'écart éventuel.
- Un achat sans ligne reste valide : les US précédentes continuent de fonctionner.
- Les lignes se modifient et se suppriment.

### US-008 — Voir mes dépenses du mois

En tant qu'utilisateur, je veux voir combien j'ai dépensé ce mois-ci afin de suivre mon budget.

Priorité : M — Taille : S — Complexité : faible — Impact : élevé — Dépend de : US-005

Critères d'acceptation :
- L'écran affiche le total du mois et la répartition par enseigne.
- Je peux passer au mois précédent ou suivant.
- Les achats sans ticket sont inclus.
- Un mois sans achat affiche un état vide explicite, pas un écran blanc.

### US-009 — Sauvegarder et restaurer mes données

En tant qu'utilisateur, je veux exporter et importer mes données afin de ne pas les perdre si le navigateur les efface ou si je change d'appareil.

Priorité : M — Taille : S — Complexité : moyenne — Impact : élevé — Dépend de : US-005

Critères d'acceptation :
- L'export produit un fichier JSON versionné contenant achats, lignes et paiements.
- L'import accepte ce fichier, signale les incompatibilités de version et ne détruit rien avant confirmation.
- Un import fusionne par identifiant : la modification la plus récente l'emporte.
- L'application rappelle de sauvegarder après un délai réglable sans export.
- Le fichier peut être partagé ou enregistré selon ce que l'appareil permet.

### US-010 — Être prévenu d'une nouvelle version

En tant qu'utilisateur, je veux savoir qu'une nouvelle version est disponible et choisir quand l'appliquer afin de ne pas perdre une saisie en cours.

Priorité : S — Taille : S — Complexité : moyenne — Impact : moyen — Dépend de : US-002

Critères d'acceptation :
- Quand une nouvelle version est prête, une bannière propose de recharger.
- La nouvelle version ne s'active qu'après mon acceptation (message `SKIP_WAITING` au service worker).
- Je peux ignorer la bannière ; elle réapparaît au prochain démarrage.
- Un journal des nouveautés résume les changements de la version (alimenté par `CHANGELOG.md`).

---

## 4. R1 — Scan et IA

Objectif : transformer un ticket en achat détaillé sans rien saisir. Chaque utilisateur utilise sa propre clé d'IA.

### US-011 — Configurer mon IA et la tester

En tant qu'utilisateur, je veux saisir ma clé d'IA et mon modèle afin d'extraire mes tickets avec mon propre compte.

Priorité : M — Taille : M — Complexité : moyenne — Impact : élevé — Dépend de : US-003

Critères d'acceptation :
- Aucun fournisseur ni modèle n'est imposé : je saisis le point d'accès, le nom du modèle et ses capacités (lecture d'images, lecture de PDF, sortie structurée).
- Des préréglages proposent les fournisseurs courants sans les imposer.
- La clé est enregistrée chiffrée sur l'appareil (WebCrypto, phrase secrète) et n'apparaît jamais en clair après saisie.
- Un bouton de test envoie une requête minimale et affiche le succès ou la cause de l'échec (clé refusée, réseau, quota, accès navigateur refusé).
- Je peux modifier ou supprimer la clé à tout moment.
- La clé n'est jamais écrite dans les journaux ni envoyée à un autre service que le fournisseur choisi.

### US-012 — Extraire les données d'un ticket (image)

En tant qu'utilisateur, je veux importer l'image d'un ticket et obtenir ses données afin de voir ce que l'IA lit.

Priorité : M — Taille : M — Complexité : élevée — Impact : élevé — Dépend de : US-011

Critères d'acceptation :
- Je choisis une image ; elle est réduite (environ 1 600 px sur le grand côté) avant envoi.
- L'IA reçoit un prompt fixe et un schéma JSON strict ; la réponse est validée par le schéma.
- Les données extraites sont : date et heure, enseigne, adresse ou ville, totaux TTC / HT / TVA, remise totale, lignes (nom technique, quantité, prix unitaire, remise, gain de fidélité, éligibilité titre-restaurant, garantie 2 ans), paiements (méthode et montant), nouveau solde de fidélité.
- Les montants sont en centimes entiers, les dates en ISO 8601 ; un champ illisible vaut `null`, jamais une valeur inventée.
- En cas de réponse invalide, une seule relance automatique est faite avec l'erreur renvoyée ; ensuite l'erreur est affichée.
- Le résultat s'affiche (brut ou résumé) sans encore créer d'achat : on peut juger la qualité avant d'aller plus loin.
- Le modèle et la version du prompt utilisés sont conservés avec le résultat.

### US-013 — [Enabler] Mesurer la qualité d'extraction (jalon de faisabilité)

En tant que développeur, je veux mesurer l'extraction sur des tickets réels afin de décider si l'approche tient avant de construire la suite.

Priorité : M — Taille : S — Complexité : moyenne — Impact : élevé — Dépend de : US-012

Critères d'acceptation :
- Un jeu de 20 à 30 tickets réels (trois ou quatre enseignes, avec tickets longs, froissés, remises, plusieurs taux de TVA) est constitué avec la saisie correcte faite à la main.
- Un test automatisé, exécuté à la demande et hors CI, compare l'extraction à la saisie et calcule : lignes exactes, totaux exacts, tickets sans correction, durée et coût par ticket.
- Le résultat est comparé pour deux ou trois modèles ; le défaut est choisi sur ces mesures.
- Les tickets de test ne sont jamais versionnés dans un dépôt public (informations personnelles).
- Le seuil de décision est écrit dans `docs/specifications-techniques.md` (proposition : 90 % de lignes exactes, moins de 2 minutes par ticket).

### US-014 — Créer un achat à partir de l'extraction

En tant qu'utilisateur, je veux relire et corriger l'extraction avant de l'enregistrer afin de garantir l'exactitude de mes données.

Priorité : M — Taille : M — Complexité : moyenne — Impact : élevé — Dépend de : US-007, US-012

Critères d'acceptation :
- L'extraction ouvre un brouillon sur l'écran de saisie détaillée (US-007), prérempli.
- Je peux modifier l'en-tête, chaque ligne et chaque paiement, ajouter ou supprimer une ligne.
- Les totaux se recalculent pendant la correction.
- Rien n'est compté dans l'historique tant que je n'ai pas validé ; je peux abandonner le brouillon.
- L'achat enregistré est marqué « avec ticket ».

### US-015 — Être averti quand le ticket est incohérent

En tant qu'utilisateur, je veux être averti quand les montants ne concordent pas afin d'éviter des statistiques fausses.

Priorité : M — Taille : S — Complexité : faible — Impact : élevé — Dépend de : US-014

Critères d'acceptation :
- Si le total TTC diffère de la somme des lignes moins les remises de plus de 0,02 €, le brouillon passe en « à vérifier ».
- L'écart est affiché en euros sur l'écran de relecture.
- Les totaux HT, TVA et TTC sont aussi comparés entre eux.
- Je peux enregistrer malgré l'alerte ; l'achat reste marqué « à vérifier » tant que l'écart n'est pas résolu.

### US-016 — Repérer les lignes douteuses

En tant qu'utilisateur, je veux voir les champs peu fiables afin de ne relire que l'essentiel.

Priorité : S — Taille : S — Complexité : moyenne — Impact : moyen — Dépend de : US-014

Critères d'acceptation :
- L'IA renvoie un score de confiance par ligne ; les champs sous un seuil réglable sont signalés visuellement.
- Je peux passer d'un champ douteux au suivant.
- Un champ corrigé n'est plus signalé.

### US-017 — Prendre un ticket en photo

En tant qu'utilisateur, je veux photographier un ticket depuis l'application afin de l'enregistrer en quelques secondes.

Priorité : M — Taille : S — Complexité : moyenne — Impact : élevé — Dépend de : US-012

Critères d'acceptation :
- Un bouton ouvre l'appareil photo ; un aperçu propose refaire ou valider.
- Je peux ajouter une deuxième photo pour un ticket long ; les images sont envoyées ensemble.
- Si la caméra est refusée, l'import de fichier reste proposé.
- Fonctionne sur Android et iOS dans la PWA installée.

### US-018 — Importer un PDF

En tant qu'utilisateur, je veux importer un ticket exporté d'une application d'enseigne afin de ne pas ressaisir un ticket déjà numérique.

Priorité : S — Taille : M — Complexité : élevée — Impact : moyen — Dépend de : US-012

Critères d'acceptation :
- Les formats image courants et le PDF sont acceptés.
- Le PDF est envoyé tel quel si le modèle le lit (capacité déclarée en US-011), sinon ses pages sont rendues en images.
- Un PDF de plusieurs pages est traité en entier.
- Un fichier illisible ou d'un autre type est refusé avec un message clair.

### US-019 — Conserver l'original du ticket

En tant qu'utilisateur, je veux garder l'image ou le PDF d'origine afin de disposer d'une preuve d'achat, notamment pour la garantie.

Priorité : M — Taille : S — Complexité : moyenne — Impact : élevé — Dépend de : US-014

Critères d'acceptation :
- L'original est stocké localement et rattaché à l'achat enregistré, consultable depuis son détail.
- La taille stockée est limitée (compression), avec un indicateur de l'espace utilisé.
- Supprimer l'achat supprime son original.
- L'export (US-009) peut inclure ou exclure les originaux.

### US-020 — Éviter les doublons

En tant qu'utilisateur, je veux être prévenu si un ticket existe déjà afin de ne pas compter un achat deux fois.

Priorité : S — Taille : S — Complexité : faible — Impact : moyen — Dépend de : US-014

Critères d'acceptation :
- Si un achat a la même enseigne, la même date et heure et le même total TTC, un avertissement propose d'annuler ou de conserver quand même.
- La comparaison tolère l'écart de lecture d'une minute sur l'heure.

### US-021 — Scanner hors ligne, extraire plus tard

En tant qu'utilisateur, je veux prendre un ticket sans réseau afin de ne pas perdre une photo en magasin.

Priorité : S — Taille : M — Complexité : élevée — Impact : moyen — Dépend de : US-014, US-004

Critères d'acceptation :
- Une photo prise hors ligne est conservée dans une file « à extraire ».
- L'extraction démarre au retour du réseau, ou à la demande ; la file se voit et se vide.
- Un brouillon prêt est signalé sur l'accueil.
- Une extraction qui échoue reste dans la file avec la cause.

---

## 5. R2 à R8 — Aperçu (à détailler avant développement)

### R2 — Catalogue des articles

Objectif : rendre lisibles les noms techniques (« LAIT XD2S » devient « Lait GrandLait 1L Bouteille ») et préparer des statistiques fiables.

| US | Portée | Critères principaux |
|---|---|---|
| US-022 | Créer, modifier, rechercher des produits : nom lisible, marque, unité, contenance, éligibilité titre-restaurant et garantie par défaut | Recherche tolérante aux accents et à la casse. La suppression d'un produit utilisé est refusée ou demande un remplacement. |
| US-023 | Dans le détail d'un achat, relier une ligne à un produit, ou en créer un | La liaison crée un alias (enseigne + nom technique normalisé). Un achat sans lien reste valide. |
| US-024 | À l'extraction ou à la saisie, un nom déjà vu devient automatiquement lisible | Correspondance exacte sur (enseigne, nom normalisé). Le nom technique d'origine reste consultable. |
| US-025 | File « à identifier » : articles non reconnus avec une proposition issue de la recherche floue locale | Je peux accepter, modifier ou rattacher à un produit existant. Ma confirmation s'applique aux lignes passées du même nom. |
| US-026 | Pour les articles sans proposition locale, un seul appel groupé à l'IA par ticket propose nom, marque, unité et famille | L'IA propose, je confirme : rien n'est enregistré sans ma validation. |
| US-027 | Familles de produits équivalents (lait Candia, Vivia, GrandLait) | Un produit appartient à une famille au plus. |
| US-028 | Fusionner deux produits en double | L'historique, les alias et les familles sont reportés sur le produit conservé. |
| US-029 | Prix normalisé : €/kg, €/L ou €/unité, net de remise | Un article sans contenance connue est exclu des comparaisons et signalé. |

### R3 — Statistiques

| US | Portée | Critères principaux |
|---|---|---|
| US-030 | Par enseigne : passages, dépense totale, panier moyen | Période au choix. Achats sans ticket inclus. |
| US-031 | Par article : nombre d'achats, moyenne par semaine et par mois | Moyenne calculée entre le premier achat et aujourd'hui (règle à confirmer). Un article acheté une seule fois n'affiche pas de moyenne trompeuse. |
| US-032 | Meilleur prix du dernier mois et de la dernière année, avec enseigne et date ; enseigne du dernier meilleur prix | Prix normalisés. Chaque prix affiche la date de la dernière observation. |
| US-033 | Par famille : moyennes d'achat, répartition entre produits, meilleur prix de la famille | Le produit et l'enseigne du meilleur prix sont indiqués. |
| US-034 | Part des achats payée en titre-restaurant, articles éligibles | Respecte la portée « privé » une fois R7 livrée. |

### R4 — Compte et synchronisation

Objectif : sauvegarder en ligne et retrouver ses données sur plusieurs appareils. Le stockage local reste la référence en lecture et en écriture ; le serveur est une copie.

| US | Portée | Critères principaux |
|---|---|---|
| US-035 | Création de compte et connexion par e-mail, session persistante | Chaque utilisateur ne voit que ses données (règles d'accès par ligne). L'application reste utilisable sans compte. |
| US-036 | Envoi automatique des achats et de leurs lignes, lecture incrémentale par date de modification | File d'envoi rejouée au retour du réseau, sans doublon après une coupure. Suppressions logiques propagées. En cas de modification concurrente, la plus récente l'emporte. **À redécouper avant de commencer.** |
| US-037 | Synchronisation du catalogue personnel (produits, familles, alias) | Même mécanisme que US-036. |
| US-038 | Envoi différé des images et PDF vers un stockage privé | Rangés par utilisateur. Compression préalable. |
| US-039 | État de synchronisation visible : à jour, en attente, erreur | La cause d'une erreur est affichée avec une action. |
| US-040 | Exporter et supprimer toutes mes données en ligne | Suppression complète après confirmation explicite : données, images, compte. |

### R5 — Liste de courses

Objectif : dire quoi acheter où et combien on gagne, à partir des prix observés dans mes propres tickets.

| US | Portée | Critères principaux |
|---|---|---|
| US-041 | Distance et exclusion par enseigne | Valeurs propres à chaque utilisateur. |
| US-042 | Liste de courses : produits ou familles du catalogue, quantité, articles libres | Un article libre est signalé « sans historique de prix ». |
| US-043 | Enseigne conseillée par article, prix retenu avec sa date, total estimé, gain par rapport à mes prix habituels | Articles sans historique listés à part. |
| US-044 | Critères : favoriser le titre-restaurant, limiter la distance, imposer une marque, exclure une enseigne, tout acheter dans une seule enseigne | Recalcul à chaque changement. Le surcoût ou le gain de chaque critère est affiché. |
| US-045 | Transformer la liste cochée en achat | Crée un achat sans ticket prérempli, ou le rattache au ticket scanné ensuite. |

### R6 — Garanties et fidélité

| US | Portée | Critères principaux |
|---|---|---|
| US-046 | Liste des articles marqués garantie 2 ans par échéance | Échéance à 24 mois après la date d'achat. Marquage modifiable. |
| US-047 | Ouvrir le ticket d'origine depuis une garantie | Téléchargement et partage du justificatif. |
| US-048 | Rappel avant l'échéance | Délai réglable. Sur iOS, les notifications exigent la PWA installée : à valider avant de s'engager. |
| US-049 | Dernier solde de fidélité par enseigne | Solde du ticket le plus récent de l'enseigne. |

### R7 — Foyer, partage et catalogue commun

Objectif : utiliser Wasl en famille, avec des données communes, partagées dans le foyer ou privées.

| US | Portée | Critères principaux |
|---|---|---|
| US-050 | Les produits et alias confirmés par un utilisateur sont reconnus dans les tickets de tous | Lecture seule pour moi, sauf pour proposer. Mes prix et mes achats ne sont jamais exposés. |
| US-051 | Proposer la correction d'un nom, d'une marque ou d'une unité | La proposition reste en attente, visible de moi seul, jusqu'à validation. |
| US-052 | Valider, refuser ou fusionner les propositions | Historique des modifications et annulation possible. Modérateur : toi seul au départ (vote ou nombre de confirmations à décider). |
| US-053 | Créer un foyer, inviter par lien ou e-mail, retirer un membre | Un utilisateur appartient à un foyer au plus. |
| US-054 | Achat privé ou partagé avec le foyer | Modifiable après coup par l'acheteur seul. Un achat privé n'apparaît dans aucune liste, total ni statistique des autres membres. |
| US-055 | Imputation : budget du foyer, personnel ou hors budget | « Hors budget » reste visible du foyer si partagé, mais n'est compté dans aucun budget (cadeaux, dons, extras). |
| US-056 | Vue foyer et vue personnelle | La vue foyer additionne les achats partagés imputés au foyer ; la vue personnelle ajoute mes achats privés et personnels. |
| US-057 | Liste de courses commune au foyer | Tous les membres la voient et la modifient ; ma liste personnelle reste privée. |
| US-058 | Quitter un foyer en gardant mes achats | Mes achats sortent des statistiques du foyer ; ce que d'autres ont créé reste au foyer. |

### R8 — Ouverture à d'autres utilisateurs

| US | Portée | Critères principaux |
|---|---|---|
| US-059 | Inscription sur invitation | Pas d'inscription libre au départ. |
| US-060 | Limites par utilisateur : nombre d'images, espace de stockage, fréquence des synchronisations | Message clair à l'approche de la limite. L'hébergement croît avec les utilisateurs, surtout par les images. |
| US-061 | Conditions d'utilisation et page de confidentialité | Dit ce qui part chez le fournisseur d'IA choisi, ce qui reste sur l'appareil, comment tout supprimer. Choisir la licence avant d'ouvrir (voir `LICENSE`). |

---

## 6. Questions ouvertes

- Un enfant ou un proche peut-il saisir des achats dans le foyer d'un parent sans compte propre, ou chacun doit-il avoir son compte ?
- Qui valide les modifications du catalogue commun : toi seul au départ, ou les utilisateurs par vote ou par nombre de confirmations ?
- Les prix observés restent-ils propres à chaque foyer, ou peuvent-ils alimenter un prix commun anonymisé entre utilisateurs ?
- Un achat privé peut-il être partagé ensuite avec le foyer, et un achat partagé repassé en privé ?
- Les enseignes sont-elles communes à tous, avec des fiches par ville ou par adresse ?
- Le titre-restaurant est-il un critère de tri ou une contrainte (plafond journalier à respecter) ?
- Faut-il saisir à la main les prix vus en rayon, en plus des prix issus des tickets ?
- Les images originales sont-elles conservées sans limite de durée ?
- Quelle licence pour le code, avant une éventuelle ouverture ?
