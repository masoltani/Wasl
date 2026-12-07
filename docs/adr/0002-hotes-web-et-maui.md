# ADR 0002 — Un hôte par plateforme autour d'une interface partagée

Statut : proposé — 06/12/2026

## Contexte

Wasl démarre en PWA. Desktop et applications natives viendront plus tard avec .NET MAUI. L'interface ne doit pas être réécrite.

## Décision

- Toute l'interface vit dans `Wasl.UI`, une bibliothèque Razor qui ne dépend d'aucun hôte.
- `Wasl.Web` (Blazor WebAssembly) est l'hôte de la PWA : composition, manifeste, icônes, service worker.
- Un futur `Wasl.Maui` (MAUI Blazor Hybrid : Windows, macOS, Android, iOS) référencera les mêmes projets.
- Ce qui dépend de la plateforme (stockage, caméra, fichiers, coffre à secrets, partage) est défini par des interfaces dans `Wasl.Application` et implémenté par chaque hôte. Une interface n'est créée que quand elle sert.

## Conséquences

- Une page écrite une fois fonctionne sur tous les hôtes.
- Le code de l'interface ne doit pas appeler directement le JavaScript du navigateur : il passe par une interface.
- Le projet MAUI n'est pas créé maintenant : ses outils (workloads) ne servent à rien tant qu'aucune US ne le demande.
