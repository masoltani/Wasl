# ADR 0006 — Dépendances : licences permissives uniquement, contrôlées par la CI

Statut : proposé — 07/12/2026

## Contexte

Wasl peut être commercialisé un jour. Une licence de dépendance qui change (FluentAssertions est passé de l'Apache 2.0 à une licence commerciale avec la version 8) ou qui interdit l'usage commercial peut bloquer ou renchérir ce projet après coup.

## Décision

- Seules les licences **MIT, Apache-2.0, BSD-2-Clause, BSD-3-Clause et ISC** sont acceptées pour les paquets NuGet, y compris les dépendances transitives et celles des tests.
- Le contrôle est automatique : `tools/check-licenses.sh` utilise l'outil `nuget-license` (version épinglée dans `.config/dotnet-tools.json`) et la CI échoue en cas d'écart.
- Le script vérifie lui-même que l'outil signale bien une licence non autorisée (autotest), pour ne pas donner une fausse assurance si son code de sortie n'est pas fiable.
- Ajouter une licence à la liste, ou ignorer un paquet, est une décision écrite ici ou dans le commentaire du script.
- Pour les tests, AwesomeAssertions (Apache-2.0) remplace FluentAssertions 8.

## Conséquences

- Un ancien paquet qui ne déclare qu'une adresse de licence est signalé « illisible » : sa licence se lit à la main avant de l'ignorer.
- Le contrôle ne voit que les paquets NuGet : les scripts JavaScript, polices et images ajoutés à la main restent à vérifier à la main.
- Le contrôle ne remplace pas la lecture des conditions des services externes (hébergement, fournisseurs d'IA).
- Au premier passage de la CI, vérifier que l'autotest réussit ; sinon adapter le script avant de s'y fier.
