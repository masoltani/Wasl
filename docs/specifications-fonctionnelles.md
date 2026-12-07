# Wasl — Spécifications fonctionnelles

Version 0.2 — 06/12/2026
Statut : brouillon à valider

Ce document décrit **ce que fait** Wasl. La façon dont c'est construit est dans `specifications-techniques.md`, et l'ordre de réalisation dans `user-stories.md`.

---

## 1. Objet

Wasl suit les dépenses et les achats à partir des tickets de caisse. L'utilisateur photographie ou importe un ticket ; une IA qu'il a choisie en extrait les données ; Wasl les enregistre, les rend lisibles, en tire des statistiques par enseigne et par article, puis conseille où acheter quoi au meilleur prix.

Wasl s'adresse d'abord à un usage **personnel**, utilisable par **toute la famille**, avec la possibilité de l'ouvrir ensuite à des amis, voire à un public plus large. Chaque utilisateur apporte **sa propre clé d'IA** : le coût d'extraction ne repose pas sur le service.

### 1.1 Parcours principal

```mermaid
flowchart LR
    A[Ticket papier ou PDF] --> B[Photo ou import]
    B --> C[Extraction par l'IA de l'utilisateur]
    C --> D[Relecture et correction]
    D --> E[(Achat enregistré)]
    E --> F[Noms lisibles via le catalogue]
    F --> G[Statistiques]
    F --> H[Liste de courses optimisée]
    I[Achat sans ticket] --> D
```

L'achat sans ticket suit le même chemin à partir de la relecture : il est saisi à la main et compte dans les statistiques comme les autres.

### 1.2 Principes

1. **Hors ligne d'abord.** Tout ce qui ne demande pas l'IA fonctionne sans réseau.
2. **L'utilisateur garde la main.** L'IA propose, l'utilisateur valide. Rien n'entre dans l'historique sans relecture.
3. **Aucune donnée inventée.** Un champ illisible reste vide et signalé.
4. **Chaque fonction est indépendante.** Livrer une fonction ne dépend pas d'avoir commencé la suivante.
5. **Données privées par défaut.** Ce qui est commun, partagé ou privé est explicite (§ 3).

---

## 2. Utilisateurs et rôles

Les rôles sont **contextuels**, pas des types de compte :

| Rôle | Qui | Ce qu'il peut faire en plus |
|---|---|---|
| Utilisateur | Toute personne qui utilise Wasl | Gérer ses achats, son catalogue, sa clé d'IA |
| Acheteur | L'utilisateur qui a fait un achat | Décider de sa visibilité et de son imputation au budget |
| Administrateur de foyer | Celui qui a créé le foyer | Inviter et retirer des membres |
| Membre | Utilisateur d'un foyer | Voir les achats partagés et la liste commune |
| Modérateur du catalogue | Toi seul au départ | Valider les propositions de correction du catalogue commun |

---

## 3. Portées des données

Les données ont trois portées : **commune** à tous les utilisateurs, **partagée** dans un foyer, **privée**.

| Donnée | Portée | Détail |
|---|---|---|
| Produits, familles, alias de noms techniques | Commune à tous | Lecture pour tous ; la confirmation d'un utilisateur profite à tous (R7) |
| Enseignes | Commune (à confirmer) | Nom et code communs ; distance et exclusion propres à chaque utilisateur |
| Tickets, lignes, paiements | Privée ou partagée avec le foyer, au choix de l'acheteur | Chaque achat a un acheteur et une visibilité |
| Imputation au budget | Foyer, personnelle ou hors budget | Cadeaux, dons ou extras individuels peuvent être hors budget familial |
| Liste de courses | Commune au foyer ou personnelle | Une liste de foyer pour les courses alimentaires, une liste personnelle au besoin |
| Garanties et fidélité | Suivent la portée du ticket | Un ticket privé garde ses garanties privées |
| Clé d'IA, préférences, distances | Privée | Jamais visibles des autres |
| Statistiques | Calculées sur les données visibles | Une vue foyer et une vue personnelle |

Règles :

- « Privé » rend un achat invisible des autres membres, **totaux compris**. « Hors budget » reste visible du foyer mais n'est pas compté dans son budget : ce sont deux notions distinctes.
- La visibilité et l'imputation d'un achat sont modifiables après coup par son acheteur seul.
- Un membre qui quitte un foyer conserve ses achats ; ils sortent des statistiques du foyer.
- Le catalogue commun n'expose jamais les achats, les prix ni les statistiques d'un utilisateur.
- Les prix observés viennent des achats que l'utilisateur peut voir. Le partage de prix entre utilisateurs hors foyer n'est pas prévu à ce stade (question ouverte).

Jusqu'à la release R7, tout est privé et local : ces portées préparent le modèle de données sans rien exposer.

---

## 4. Modules

| Code | Module | Rôle | Release |
|---|---|---|---|
| M1 | Paramètres | Point d'accès, modèle et capacités de l'IA, clé, enseignes favorites et distances, préférences (titre-restaurant) | R1, R5 |
| M2 | Capture | Photo, import d'image, import de PDF ; conservation de l'original | R1 |
| M3 | Extraction IA | Envoi du fichier, réception d'un JSON conforme à un schéma, contrôle de cohérence | R1 |
| M4 | Validation | Relecture, correction, mise en évidence des lignes douteuses | R1 |
| M5 | Catalogue | Articles lisibles, correspondances avec les noms techniques, familles, marques, unités | R2, R7 |
| M6 | Historique | Liste et détail des achats, avec ou sans ticket, avec visibilité et imputation | R0 |
| M7 | Statistiques | Indicateurs par enseigne, article et famille ; vue personnelle et vue foyer | R0, R3, R7 |
| M8 | Liste de courses | Envies d'achat, recommandation d'enseigne et gain, liste de foyer ou personnelle | R5, R7 |
| M9 | Fidélité et garanties | Soldes de cagnotte par enseigne, échéances de garantie 2 ans | R6 |
| M10 | Synchronisation | Stockage local puis serveur distant, export des données | R0, R4 |
| M11 | Comptes, foyer et partage | Authentification, foyer, invitations, visibilité des achats, modération du catalogue | R4, R7, R8 |

---

## 5. Données

### 5.1 Données extraites d'un ticket

- **Ticket** : date et heure, enseigne, adresse ou ville, total TTC, total HT, total TVA (par taux si présent), remise totale, nouveau solde de fidélité.
- **Ligne** : nom technique, quantité, unité, prix unitaire, remise, gain de fidélité ou cagnotte, éligibilité titre-restaurant, garantie 2 ans, score de confiance.
- **Paiement** : méthode et montant par méthode.

Ajouts par rapport à la description initiale : l'**unité de vente** (pièce, kg, litre) et le **score de confiance** par champ, nécessaires aux comparaisons de prix et à la relecture ciblée.

### 5.2 Catalogue

La table de correspondance se découpe en deux, car un même article porte plusieurs noms techniques selon l'enseigne :

- **Produit** : nom lisible, marque, unité de mesure, contenance, famille, éligibilité titre-restaurant et garantie par défaut.
- **Alias** : enseigne + nom technique normalisé, rattaché à un produit.
- **Famille** : regroupement de produits équivalents (lait Candia, Vivia, GrandLait) pour les moyennes.

Le catalogue s'enrichit à chaque ticket : chaque confirmation de l'utilisateur crée un alias réutilisé ensuite automatiquement.

---

## 6. Règles de gestion

| N° | Règle |
|---|---|
| RG-01 | Un ticket est unique par couple enseigne, date et heure, total TTC. Un doublon détecté est signalé avant enregistrement. |
| RG-02 | Le total TTC doit égaler la somme des lignes moins les remises, à 0,02 € près ; sinon le ticket est marqué « à vérifier ». |
| RG-03 | Une ligne de remise du ticket est rattachée à l'article qui la précède ; une remise globale reste au niveau du ticket. |
| RG-04 | Un article est identifié par le couple (enseigne, nom technique normalisé). Si le couple est connu, le produit lisible est appliqué automatiquement. |
| RG-05 | Un article inconnu entre dans une file « à identifier » ; l'utilisateur confirme ou corrige la proposition, et la correspondance est enregistrée pour les tickets suivants. |
| RG-06 | Une famille regroupe plusieurs produits équivalents pour calculer des moyennes communes. |
| RG-07 | Les comparaisons de prix utilisent un prix normalisé (€/kg, €/L ou €/unité) net de remise. |
| RG-08 | Le meilleur prix d'une période est le prix normalisé le plus bas observé dans cette période, avec l'enseigne et la date. |
| RG-09 | L'éligibilité titre-restaurant est portée par le produit, modifiable par ligne, et réutilisée à chaque achat. |
| RG-10 | La garantie de 2 ans court à compter de la date d'achat et ne concerne que les articles marqués électriques ou électroniques. |
| RG-11 | Un achat sans ticket est saisi à la main, marqué « sans ticket », et compte dans les statistiques comme les autres. |
| RG-12 | La moyenne par semaine ou par mois se calcule entre le premier achat de l'article et aujourd'hui (règle à confirmer). |
| RG-13 | La liste de courses n'utilise que les prix observés ; chaque recommandation affiche la date de la dernière observation. |
| RG-14 | Rien n'entre dans l'historique tant que l'utilisateur n'a pas validé le brouillon issu de l'extraction. |
| RG-15 | Un champ que l'IA ne lit pas vaut « vide », jamais une valeur devinée. |
| RG-16 | La suppression est logique : elle se propage lors de la synchronisation et peut être annulée juste après. |
| RG-17 | Un achat privé n'entre dans aucun total ni statistique des autres membres du foyer. |
| RG-18 | Un achat « hors budget » n'est compté dans aucun budget, mais reste dans la liste de ses destinataires s'il est partagé. |
| RG-19 | Un utilisateur appartient à un foyer au plus. |
| RG-20 | Une proposition de modification du catalogue commun n'est visible que de son auteur tant qu'elle n'est pas validée. |

---

## 7. Statistiques

### 7.1 Par enseigne

Nombre de passages, dépense totale, panier moyen, part payée en titre-restaurant, sur une période choisie.

### 7.2 Par article

- Nombre d'achats.
- Nombre d'achats moyen par semaine et par mois.
- Nombre d'achats moyen par famille de correspondance (lait Candia, Vivia, GrandLait…).
- Meilleur prix constaté durant le dernier mois et durant la dernière année, avec l'enseigne et la date.
- Éligibilité titre-restaurant.
- Enseigne du dernier meilleur prix.

Un article acheté une seule fois affiche ses valeurs sans moyenne trompeuse. Les articles sans contenance connue sont exclus des comparaisons et signalés.

---

## 8. Liste de courses

L'utilisateur indique ce qu'il veut acheter (produits ou familles du catalogue, ou articles libres). Wasl cherche, pour chaque article, le meilleur prix observé et l'enseigne correspondante, puis indique **quoi acheter où** et **le gain** par rapport à ses prix habituels.

Critères que l'utilisateur peut appliquer :

- favoriser les articles éligibles au titre-restaurant ;
- limiter la distance ;
- imposer une marque ;
- exclure une enseigne ;
- tout acheter dans une seule enseigne.

Chaque critère affiche son coût ou son gain. Les articles sans historique de prix sont listés à part. L'utilisateur peut transformer la liste cochée en achat sans ticket.

---

## 9. Écrans

| Écran | Contenu | Release |
|---|---|---|
| Accueil | Dépenses du mois, derniers achats, éléments à valider | R0 |
| Plus | À propos, paramètres, sauvegarde | R0 |
| Saisie d'un achat | Enseigne, date, montant, paiements, lignes | R0 |
| Historique | Liste filtrable, détail d'un achat | R0 |
| Dépenses du mois | Total et répartition par enseigne | R0 |
| Paramètres de l'IA | Point d'accès, modèle, capacités, clé, test | R1 |
| Scan | Caméra, import, aperçu, lancement de l'extraction | R1 |
| Relecture du ticket | En-tête, lignes, paiements, alertes de cohérence, enregistrer ou rejeter | R1 |
| À extraire | File des photos prises hors ligne | R1 |
| À identifier | File des articles inconnus avec propositions | R2 |
| Catalogue | Recherche, fiche produit, alias, famille, marque, unité | R2 |
| Statistiques enseigne | Fréquentation, dépense, panier moyen | R3 |
| Statistiques article | Fréquence, moyennes, meilleurs prix, éligibilité, dernière meilleure enseigne | R3 |
| Compte et synchronisation | Connexion, état de synchronisation, export, suppression | R4 |
| Liste de courses | Saisie, critères, résultat par enseigne avec gain | R5 |
| Garanties et fidélité | Échéances, soldes par enseigne | R6 |
| Foyer | Membres, invitations, visibilité et imputation par défaut | R7 |
| Catalogue commun | Propositions et modération | R7 |

Un écran n'apparaît dans la navigation que lorsque la release qui le remplit est livrée.

---

## 10. Contraintes non fonctionnelles

- **Hors ligne** : l'application s'ouvre et la saisie, l'historique et les statistiques fonctionnent sans réseau.
- **Mobile d'abord** : écrans pensés pour 360 px de large, cibles tactiles d'au moins 44 px, utilisable au clavier.
- **Installable** : PWA installable sur Android, iOS et ordinateur.
- **Confidentialité** : les paramètres disent clairement que le ticket part chez le fournisseur d'IA choisi ; l'export et la suppression complets sont prévus.
- **Langue** : français au départ ; textes dans des ressources de traduction pour en ajouter (arabe, anglais).
- **Performance** : l'historique reste fluide avec plusieurs centaines d'achats.
- **Données** : sauvegarde et restauration possibles sans compte (export JSON).

---

## 11. Hors périmètre pour l'instant

- Application native (le projet est organisé pour l'accueillir avec .NET MAUI plus tard).
- Récupération automatique des prix en rayon ou des catalogues d'enseignes.
- Connexion aux comptes bancaires.
- Lecture de codes-barres.
- Notifications poussées avant la R6.

---

## 12. Glossaire

| Terme | Sens |
|---|---|
| Ticket | Justificatif d'achat, papier, image ou PDF |
| Achat | Enregistrement dans Wasl, avec ou sans ticket |
| Nom technique | Libellé abrégé imprimé sur le ticket (« LAIT XD2S ») |
| Produit | Article lisible du catalogue (« Lait GrandLait 1L Bouteille ») |
| Alias | Lien entre un nom technique, une enseigne et un produit |
| Famille | Groupe de produits équivalents |
| Foyer | Groupe de personnes qui partagent des achats et une liste de courses |
| Brouillon | Extraction non encore validée par l'utilisateur |
