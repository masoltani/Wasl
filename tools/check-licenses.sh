#!/usr/bin/env bash
# Contrôle des licences de toutes les dépendances NuGet (directes et transitives) de chaque projet.
#
# Prérequis : `dotnet restore` déjà exécuté, puis `dotnet tool restore` (outil nuget-license épinglé dans
# .config/dotnet-tools.json). Sous Windows : Git Bash ou WSL.
# Usage    : bash tools/check-licenses.sh
#
# Le contrôle échoue si une dépendance a une licence hors de la liste ci-dessous, ou si sa licence est illisible.
# Dans ce dernier cas (ancien paquet qui ne déclare qu'une adresse de licence), lire la licence à la main, puis
# ajouter -ignore "Nom.Du.Paquet" à l'appel de `run` ci-dessous, avec un commentaire qui dit pourquoi.

set -uo pipefail
cd "$(dirname "$0")/.."

# Licences acceptées : permissives, compatibles avec une commercialisation.
# En ajouter une est une décision à prendre consciemment (voir docs/adr/0006-licences-des-dependances.md).
ALLOWED="MIT;Apache-2.0;BSD-2-Clause;BSD-3-Clause;ISC"

run() { dotnet tool run nuget-license "$@"; }

if ! find src tests -name project.assets.json -path '*/obj/*' | grep -q .; then
  echo "Aucun projet restauré : lancer d'abord « dotnet restore »." >&2
  exit 2
fi

failed=0
while IFS= read -r project; do
  echo "== $project"
  if ! run -i "$project" -t -a "$ALLOWED" -err; then
    echo "ÉCHEC : licence non autorisée ou illisible dans $project" >&2
    failed=1
  fi
done < <(find src tests -name '*.csproj' | sort)

# Autotest : avec une liste volontairement trop stricte, l'outil DOIT échouer (xUnit est sous Apache-2.0).
# Sinon son code de sortie ne signalerait jamais rien et ce contrôle donnerait une fausse assurance.
probe="tests/Wasl.Domain.Tests/Wasl.Domain.Tests.csproj"
echo "== Autotest"
if run -i "$probe" -t -a "MIT" -err >/dev/null 2>&1; then
  echo "ÉCHEC : l'outil ne signale rien avec une liste trop stricte. Son code de sortie n'est pas fiable :" >&2
  echo "lire sa sortie JSON (-o Json) à la place avant de s'y fier." >&2
  exit 2
fi
echo "OK : une licence non autorisée est bien détectée."

if [ "$failed" -ne 0 ]; then
  exit 1
fi
echo "Licences : toutes les dépendances sont dans la liste autorisée."
