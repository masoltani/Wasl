# ADR 0005 — Trois portées de données : commune, foyer, privée

Statut : proposé — 06/12/2026

## Contexte

L'usage est personnel mais toute la famille peut s'en servir, avec des achats communs et des achats individuels qui ne doivent pas entrer dans le budget familial. Le catalogue d'articles profite à tous.

## Décision

- Données **communes** : produits, familles, alias de noms techniques, enseignes (à confirmer).
- Données **de foyer ou privées** : achats, lignes, paiements, listes de courses, garanties, fidélité. L'acheteur choisit la visibilité (privé ou foyer).
- Données **privées** : clé d'IA, préférences, distances.
- **Privé** et **hors budget** sont deux notions distinctes : privé masque l'achat aux autres, hors budget le laisse visible mais l'exclut du budget.
- Les règles d'accès sont appliquées côté serveur par des règles par ligne (Postgres) ; le catalogue commun passe par des propositions validées.

## Conséquences

- Le modèle de données porte `user_id` et `household_id` dès la première version.
- Les règles d'accès se testent sur des cas précis (achat privé, hors budget, départ d'un membre) avant d'ouvrir le partage.
- Un modérateur du catalogue commun est nécessaire (toi seul au départ).
