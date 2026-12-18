# GitlabMCP

[![CI](https://github.com/AriusII/GitlabMCP/actions/workflows/ci.yml/badge.svg)](https://github.com/AriusII/GitlabMCP/actions/workflows/ci.yml)
[![Release](https://github.com/AriusII/GitlabMCP/actions/workflows/release.yml/badge.svg)](https://github.com/AriusII/GitlabMCP/actions/workflows/release.yml)

GitlabMCP is a GitLab MCP server for REST v4 and GraphQL workflows.
It uses C# 15, .NET 11, Native AOT, and profile-gated tools, prompts, and resources.
The GitLab client is `GitLab.Client` 19.6.4.

## Runtime inputs

- `GITLAB_TOKEN` (required): GitLab personal or project access token (PAT). The server sends it through `PRIVATE-TOKEN`.
- `BASE_URL` (optional): GitLab instance URL. Leave it empty or omit it to use `https://gitlab.com`.
- `GitLabMcp__Profile` (optional): `Maintainer`, `Developer`, `DevOps`, or `FullPermission`. Defaults to `Maintainer`.

Examples of `BASE_URL`:

- GitLab.com: `""`
- GitLab.com API base: `https://gitlab.com/api/v4/`
- Self-hosted: `https://gitlab.example.com`
- Path-prefixed self-hosted: `https://example.com/gitlab`

The server normalizes the base URL to the REST v4 API and derives the GraphQL endpoint from it.
The GitLab token is never read from build arguments or baked into the image.

## Quick start (Docker)

```bash
docker run -d --name gitlabmcp -p 127.0.0.1:9080:9080 \
  -e GitLabMcp__Profile=Developer \
  -e GITLAB_TOKEN="$YOUR_GITLAB_TOKEN" \
  gitlabmcp:latest-amd64
```

To use a self-hosted GitLab instance, add `-e BASE_URL="https://gitlab.example.com"` to the command.

To keep the token out of process environment inspection, use `compose.yaml`:

```bash
printf '%s' "$YOUR_GITLAB_TOKEN" > gitlab_token.txt
docker compose up -d
```

The Compose secret is mounted as `/run/secrets/GITLAB_TOKEN`; do not include a trailing newline in the file.

## Local development

```bash
dotnet restore GitlabMCP.slnx
dotnet build GitlabMCP.slnx
dotnet test GitlabMCP.slnx
GITLAB_TOKEN="$YOUR_GITLAB_TOKEN" dotnet run --project src/GitlabMCP
```

On Windows PowerShell, set the equivalent with `$env:GITLAB_TOKEN = "..."` before `dotnet run`.
Set `BASE_URL` only for a GitLab instance other than GitLab.com.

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
