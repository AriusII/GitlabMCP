# GitlabMCP

[![CI](https://github.com/AriusII/GitlabMCP/actions/workflows/ci.yml/badge.svg)](https://github.com/AriusII/GitlabMCP/actions/workflows/ci.yml)
[![Release](https://github.com/AriusII/GitlabMCP/actions/workflows/release.yml/badge.svg)](https://github.com/AriusII/GitlabMCP/actions/workflows/release.yml)

GitLabMCP is a developer-facing MCP server for GitLab REST v4 and GraphQL workflows.
It is implemented with C# 15, .NET 11, Native AOT, and profile-gated tools, prompts, and resources.
The underlying GitLab client package is `GitLab.Client` 19.6.4.

## MCP tool surfaces

- `gitlab_*` exposes GitLab REST v4 operations.
- `gitlab_graphql_*` exposes GraphQL operations, currently for epic and work-item workflows.

Both surfaces use the same configured GitLab instance and the same authentication input.

## Runtime inputs

- `GITLAB_TOKEN` (required): A GitLab token (personal or project). It is the only supported authentication input and is sent through the `PRIVATE-TOKEN` header for both REST and GraphQL requests. OAuth, username/password, and other auth modes are not accepted.
- `BASE_URL` (optional): The GitLab instance URL. Leave it empty or omit it to use `https://gitlab.com`.
- `GitLabMcp__Profile` (optional): `Maintainer`, `Developer`, `DevOps`, or `FullPermission`. Defaults to `Maintainer`.

Examples of `BASE_URL`:

- GitLab.com: `""`
- GitLab.com API base: `https://gitlab.com/api/v4/`
- Self-hosted: `https://gitlab.example.com`
- Path-prefixed self-hosted: `https://example.com/gitlab`

Set `BASE_URL` to a GitLab instance base URL, not the MCP server URL.
The server normalizes the value to `/api/v4/` for REST and derives `/api/graphql` (or the equivalent path beneath a path-prefixed instance) for GraphQL.
For example, `https://gitlab.example.com` becomes `https://gitlab.example.com/api/v4/` and `https://example.com/gitlab` becomes `https://example.com/gitlab/api/v4/`.
The GitLab token is never read from build arguments or baked into the image.

## Quick start (Docker)

```bash
export DOCKER_IMAGE="<dockerhub-user>/gitlabmcp:latest-amd64"
docker run -d --name gitlabmcp -p 9080:9080 \
  -e GitLabMcp__Profile=Developer \
  -e ASPNETCORE_ALLOWEDHOSTS="*" \
  -e GITLAB_TOKEN="$YOUR_GITLAB_TOKEN" \
  "$DOCKER_IMAGE"
```

Set `DOCKER_IMAGE` to a published image tag, for example `<dockerhub-user>/gitlabmcp:latest-amd64`.

The container listens on `0.0.0.0:9080`. For a remote Docker host, publish port `9080` and configure your MCP client with the host's HTTP base URL, for example `http://gitlabmcp.example.com:9080`.
Restrict port `9080` at the firewall or place the service behind HTTPS reverse proxy/TLS termination when exposing it outside a trusted network.

To use a self-hosted GitLab instance, set `-e BASE_URL="https://gitlab.example.com"` on the container.
`BASE_URL` controls the GitLab API destination and is independent of the MCP listener URL; the container does not need a public URL for GitLab API calls.

To keep the token out of process environment inspection, use `compose.yaml`:

```bash
printf '%s' "$YOUR_GITLAB_TOKEN" > gitlab_token.txt
export DOCKER_IMAGE="<dockerhub-user>/gitlabmcp:latest-amd64"
docker compose up -d
```

The Compose secret is mounted as `/run/secrets/GITLAB_TOKEN`; do not include a trailing newline in the file.
For remote Docker Compose deployment, set `BASE_URL` in `compose.yaml` to the reachable GitLab instance base URL and publish `9080` through the host firewall or a trusted reverse proxy.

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
- `release.yml`: on tag `vX.Y.Z`, publishes Linux amd64 Docker images and creates a GitHub release.

Required repository secrets for release publishing:

- `DOCKERHUB_USERNAME`
- `DOCKERHUB_TOKEN`
