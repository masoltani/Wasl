# ADR 0003 — Stockage local d'abord, serveur ensuite

Statut : proposé — 06/12/2026

## Contexte

L'application doit s'ouvrir et fonctionner hors ligne (en magasin, en mode avion) et livrer de la valeur avant tout compte ou serveur.

## Décision

- Release R0 : 100 % local, sans compte. Les données sont dans IndexedDB derrière `IRepository<T>`.
- Chaque entité a un identifiant GUID version 7 créé côté client, une date de création, de modification et de suppression logique.
- Le serveur (Supabase) arrive en R4 comme une **copie** : le local reste la référence en lecture et en écriture, avec une file d'envoi.
- Les champs `user_id` et `household_id` existent dès la première version pour éviter une migration.
- Le schéma local est versionné ; une migration livrée n'est jamais modifiée.

## Conséquences

- Les données peuvent être purgées par le navigateur (notamment iOS) : export JSON dès la R0 (US-009), stockage persistant demandé, installation de la PWA.
- La synchronisation devra gérer les conflits (la modification la plus récente l'emporte) et les suppressions logiques.
