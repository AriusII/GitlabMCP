# GitlabMCP

[![CI](https://github.com/AriusII/GitlabMCP/actions/workflows/ci.yml/badge.svg)](https://github.com/AriusII/GitlabMCP/actions/workflows/ci.yml)
[![Release](https://github.com/AriusII/GitlabMCP/actions/workflows/release.yml/badge.svg)](https://github.com/AriusII/GitlabMCP/actions/workflows/release.yml)

GitLabMCP is a developer-focused MCP server for GitLab.
It exposes a REST v4 tool surface and a GraphQL tool surface, powered by `.NET 11` and `GitLab.Client 19.6.4`.

## MCP tool surfaces

| Surface | Prefix | Purpose |
|---|---|---|
| REST v4 | `gitlab_*` | Projects, merge requests, pipelines, repository operations, and admin workflows |
| GraphQL | `gitlab_graphql_*` | Epic and work-item workflows |

Use REST for broad API coverage and GraphQL for epic/work-item flows.

## Authentication and runtime inputs

- `GITLAB_TOKEN` (**required**): the only supported authentication input. It is sent through `PRIVATE-TOKEN` for both REST and GraphQL calls.
- `BASE_URL` (optional): GitLab instance base URL. Defaults to `https://gitlab.com`.
- `GitLabMcp__Profile` (optional): `Maintainer`, `Developer`, `DevOps`, or `FullPermission` (default: `Maintainer`).

Unsupported authentication modes: OAuth, username/password, and any non-token mode.

Examples for `BASE_URL`:

- GitLab.com: `""`
- GitLab.com API base: `https://gitlab.com/api/v4/`
- Self-hosted: `https://gitlab.example.com`
- Path-prefixed self-hosted: `https://example.com/gitlab`

Set `BASE_URL` to the GitLab target, not the MCP server URL.
The server normalizes REST calls to `/api/v4/` and derives `/api/graphql` from the same instance.
The GitLab token is never read from build arguments or baked into the image.

## Docker quick start (HTTP)

```bash
export DOCKER_IMAGE="<dockerhub-user>/gitlabmcp:latest-amd64"
docker run -d --name gitlabmcp -p 9080:9080 \
  -e GitLabMcp__Profile=Developer \
  -e ASPNETCORE_ALLOWEDHOSTS="*" \
  -e GITLAB_TOKEN="$YOUR_GITLAB_TOKEN" \
  "$DOCKER_IMAGE"
```

Set `DOCKER_IMAGE` to a published image tag, for example `<dockerhub-user>/gitlabmcp:latest-amd64`.

The default listener is `http://0.0.0.0:9080`.
For remote access, publish `9080` and use `http://<host>:9080` in your MCP client.

To use a self-hosted GitLab instance, set `-e BASE_URL="https://gitlab.example.com"` on the container.

## Optional container HTTPS (9443)

Enable direct HTTPS by setting a certificate and dual-protocol URLs:

```bash
docker run -d --name gitlabmcp \
  -p 9080:9080 -p 9443:9443 \
  -e ASPNETCORE_URLS="http://0.0.0.0:9080;https://0.0.0.0:9443" \
  -e ASPNETCORE_Kestrel__Certificates__Default__Path="/https/server.pfx" \
  -e ASPNETCORE_Kestrel__Certificates__Default__Password="<password>" \
  -v "$PWD/certs:/https:ro" \
  -e GITLAB_TOKEN="$YOUR_GITLAB_TOKEN" \
  "$DOCKER_IMAGE"
```

If certificate variables are not set, runtime behavior stays HTTP-only.

To keep the token out of process environment inspection, use `compose.yaml`:

```bash
printf '%s' "$YOUR_GITLAB_TOKEN" > gitlab_token.txt
export DOCKER_IMAGE="<dockerhub-user>/gitlabmcp:latest-amd64"
docker compose up -d
```

The Compose secret is mounted as `/run/secrets/GITLAB_TOKEN`; do not include a trailing newline in the file.
To enable HTTPS with Compose, set:
- `ASPNETCORE_URLS=http://0.0.0.0:9080;https://0.0.0.0:9443`
- `HTTPS_CERT_PATH=/https/server.pfx`
- `HTTPS_CERT_PASSWORD=<password>`

For internet-facing deployments, protect `9080/9443` with firewall rules and/or a reverse proxy.

## Local development

```bash
dotnet restore GitlabMCP.slnx
dotnet build GitlabMCP.slnx
dotnet test GitlabMCP.slnx
dotnet run --project src/GitlabMCP
```

Set environment variables before `dotnet run`:

- Bash: `export GITLAB_TOKEN="..."` and optional `export BASE_URL="https://gitlab.example.com"`
- PowerShell: `$env:GITLAB_TOKEN = "..."` and optional `$env:BASE_URL = "https://gitlab.example.com"`

## Docker image build

```bash
docker build -t gitlabmcp:latest-amd64 .
```

## CI/CD

- `ci.yml`: restore, build, test, and Docker validation build.
- `release.yml`: on tag `vX.Y.Z`, publishes Linux amd64 Docker images to GitHub Container Registry and creates a GitHub release.

The release workflow uses `${{ github.token }}` with the `packages: write` permission, so no registry secrets are required. The image is published as:

```text
ghcr.io/<repository-owner>/gitlabmcp:<version>
```

For example:

```bash
docker pull ghcr.io/ariusii/gitlabmcp:latest
```
