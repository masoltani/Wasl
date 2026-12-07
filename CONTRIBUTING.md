# Contribuer à Wasl

## Principes

- **Une US à la fois, livrable seule.** Chaque user story laisse l'application utilisable. On peut s'arrêter entre deux US sans rien casser.
- **L'ordre des US** est dans `docs/user-stories.md`. Une US ne dépend que d'US de numéro inférieur.
- **Une décision structurante** (plateforme, stockage, sécurité, format) s'écrit dans `docs/adr/` avant d'être codée.

## Tests

- xUnit, AutoFixture, AwesomeAssertions (fork maintenu de FluentAssertions, même API).
- Chaque test est découpé en trois blocs commentés, dans cet ordre :

```csharp
[Fact]
public async Task DeleteAsync_hides_the_entity_from_reads()
{
    // Arrange
    var (repository, _) = CreateSut();
    var sample = NewSample();
    await repository.AddAsync(sample);

    // Act
    await repository.DeleteAsync(sample.Id);

    // Assert
    (await repository.GetAsync(sample.Id)).Should().BeNull();
}
```

- Un bloc sans contenu garde son commentaire (par exemple `// Arrange` seul quand il n'y a rien à préparer).
- Nom de test : `Methode_ou_sujet_comportement_attendu`, en anglais, sans le mot « should ».
- Un test vérifie un seul comportement. Les données de test viennent d'AutoFixture quand leur valeur n'importe pas.
- Un test ne dépend ni du réseau, ni de l'horloge système (injecter `TimeProvider`), ni de l'ordre d'exécution.

## Code

- Le domaine n'a aucune dépendance. L'application dépend du domaine. Le client dépend de l'application. L'interface ne dépend pas de l'hôte (web ou MAUI).
- Aucun texte en dur dans l'interface : tout passe par `src/Wasl.UI/Resources/Strings.resx` (`L["Cle"]`). Un test le vérifie.
- Écrans pensés pour 360 px de large, cibles tactiles d'au moins 44 px, utilisables au clavier.
- Les versions des paquets sont dans `Directory.Packages.props`, nulle part ailleurs.

## Licences des dépendances

Wasl peut être commercialisé un jour : **toute dépendance doit avoir une licence permissive** (MIT, Apache-2.0, BSD-2-Clause, BSD-3-Clause, ISC). La liste est dans `tools/check-licenses.sh` et la CI échoue si une dépendance (directe ou transitive, y compris de test) sort de cette liste.

- Avant d'ajouter un paquet, lire sa licence. Méfiance envers les paquets passés d'une licence libre à une licence commerciale (cas de FluentAssertions 8) : épingler la dernière version libre ou choisir un fork.
- Ajouter une licence à la liste est une décision à documenter (voir `docs/adr/0006-licences-des-dependances.md`).
- Un ancien paquet qui ne déclare qu'une adresse de licence est signalé comme « illisible » : lire sa licence à la main, puis l'ignorer explicitement avec un commentaire qui dit pourquoi.
- Le contrôle ne couvre que les paquets NuGet : les scripts JavaScript, polices et images ajoutés à la main se vérifient à la main.

## Avant de proposer un changement

```bash
dotnet build
dotnet test
dotnet tool restore && bash tools/check-licenses.sh
```

La CI rejoue le tout et vérifie que la PWA se publie avec son manifeste et son service worker.
