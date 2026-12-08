#!/usr/bin/env bash
set -euo pipefail

repo_root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$repo_root"

plantuml_version="1.2026.10"
plantuml_sha256="e9bc9e6b2eb715e8c0c929f3dcb5fc1923be13f37599b09c293c66d354e88686"
cache_dir="$repo_root/.docs-cache"
plantuml_jar="$cache_dir/plantuml-$plantuml_version.jar"

mkdir -p "$cache_dir" docs/assets/diagrams docs/api

if [[ ! -f "$plantuml_jar" ]]; then
  curl -fLsS \
    "https://github.com/plantuml/plantuml/releases/download/v$plantuml_version/plantuml-$plantuml_version.jar" \
    -o "$plantuml_jar"
fi

if command -v sha256sum >/dev/null 2>&1; then
  actual_sha256="$(sha256sum "$plantuml_jar" | cut -d' ' -f1)"
else
  actual_sha256="$(shasum -a 256 "$plantuml_jar" | cut -d' ' -f1)"
fi
if [[ "$actual_sha256" != "$plantuml_sha256" ]]; then
  echo "PlantUML checksum mismatch for $plantuml_jar" >&2
  exit 1
fi

if command -v mise >/dev/null 2>&1; then
  java_command=(mise exec -- java)
elif command -v java >/dev/null 2>&1; then
  java_command=(java)
else
  echo "Java 21 is required. Install it with 'mise install' or provide java on PATH." >&2
  exit 1
fi

python3 -m venv "$cache_dir/venv"
"$cache_dir/venv/bin/python" -m pip install --disable-pip-version-check -q -r docs/requirements.txt

dotnet tool restore
dotnet restore StravaSDK/StravaSDK.csproj --locked-mode
dotnet build StravaSDK/StravaSDK.csproj --configuration Release --no-restore

"${java_command[@]}" -jar "$plantuml_jar" -tsvg \
  -output "$repo_root/docs/assets/diagrams" "$repo_root/docs/diagrams/"*.puml

dotnet defaultdocumentation --ConfigurationFilePath docs/defaultdocumentation.json

# DefaultDocumentation uses directory index pages. Add explicit titles so Zensical
# does not label every namespace and type page "Index".
while IFS= read -r -d '' api_file; do
  if [[ "$api_file" == "docs/api/index.md" ]]; then
    title="API reference"
  else
    title="$(grep -m 1 '^## ' "$api_file" | cut -c4-)"
    for suffix in Namespace Interface Class Struct Enum Delegate; do
      title="${title% $suffix}"
    done
    title="${title//\\/}"
  fi

  temporary_file="$api_file.frontmatter"
  {
    printf -- "---\ntitle: '%s'\n---\n\n" "$title"
    cat "$api_file"
  } > "$temporary_file"
  mv "$temporary_file" "$api_file"
done < <(find docs/api -type f -name '*.md' -print0)

if [[ "${1:-}" == "--serve" ]]; then
  exec "$cache_dir/venv/bin/zensical" serve --strict "${@:2}"
elif [[ $# -gt 0 ]]; then
  echo "Usage: $0 [--serve [zensical serve options]]" >&2
  exit 2
else
  exec "$cache_dir/venv/bin/zensical" build --strict
fi
