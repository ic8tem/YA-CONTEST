#!/usr/bin/env bash
# Sui computer di GitHub ci sono già molti .NET SDK, e senza global.json si compila col più nuovo, che cambia da un giorno all'altro.
# Qui si scrive un global.json con la versione fissata in tools/strumenti.sh. Non sta nel repository: ognuno sul suo PC usa l'SDK che ha.
# GPL-3.0-or-later.
set -euo pipefail
cd "$(dirname "$0")/.."
. tools/strumenti.sh
printf '{ "sdk": { "version": "%s", "rollForward": "disable" } }\n' "$DOTNET8" > global.json
printf 'DOTNET8=%s\nDOTNET6=%s\n' "$DOTNET8" "$DOTNET6" >> "${GITHUB_ENV:?}"
