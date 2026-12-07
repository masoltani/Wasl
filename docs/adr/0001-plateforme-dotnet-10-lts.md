# ADR 0001 — Plateforme : .NET 10 (LTS)

Statut : proposé — 06/12/2026

## Contexte

.NET 11 est sorti en novembre 2026 en support standard (environ deux ans). .NET 10 est la version à support long. Wasl vise une PWA Blazor puis un hôte MAUI Blazor Hybrid. .NET 11 apporte des changements qui touchent ces deux cibles : disparition du paquet de compatibilité MAUI, CoreCLR par défaut dans MAUI, OpenAPI 3.2 par défaut, EF Core 11 exigeant .NET 11.

## Décision

Démarrer en **.NET 10**. La plateforme est centralisée (`global.json`, `Directory.Build.props`, `Directory.Packages.props`) pour que la migration reste un changement de quelques lignes.

## Conséquences

- Pas de migration forcée avant la prochaine version à support long.
- On se prive des nouveautés de .NET 11 pendant quelques mois.
- Réévaluer au premier correctif de .NET 11 ou à la sortie de la prochaine LTS.
