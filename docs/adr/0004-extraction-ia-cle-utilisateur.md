# ADR 0004 — Extraction par une IA choisie par l'utilisateur, JSON à schéma strict

Statut : proposé — 06/12/2026

## Contexte

Chaque utilisateur apporte sa propre clé d'IA : le service ne paie pas l'extraction. Aucun modèle n'est imposé. Les tickets sont des documents imbriqués (ticket, lignes, paiements).

## Décision

- Le fichier est envoyé du navigateur au fournisseur choisi, avec la clé de l'utilisateur, derrière une interface `IReceiptExtractor`.
- Le format de sortie est du **JSON à schéma strict**, dérivé des types C# (`JsonSchemaExporter`). Montants en centimes entiers, dates ISO 8601, champ illisible à `null`.
- L'utilisateur déclare les capacités du modèle (images, PDF, sortie structurée) ; l'application prévoit un repli pour chaque capacité absente.
- La réponse est validée (lecture stricte puis règles du domaine) avec **une seule relance** en cas d'échec.
- La clé est chiffrée au repos (WebCrypto) et ne quitte jamais l'appareil, sauf vers le fournisseur choisi.
- L'extraction est un brouillon : rien n'entre dans l'historique sans relecture.

## Conséquences

- La qualité varie selon le modèle : modèle et version du prompt sont conservés avec chaque ticket, et le jalon US-013 mesure la qualité avant de bâtir la suite.
- Certains fournisseurs peuvent refuser les appels depuis un navigateur : prévoir un relais (fonction Edge) sans conservation de clé.
- Le ticket part chez le fournisseur : à dire clairement dans les paramètres.
