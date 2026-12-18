# syntax=docker/dockerfile:1

ARG SDK_IMAGE=mcr.microsoft.com/dotnet/sdk:11.0-alpine-aot
ARG RUNTIME_IMAGE=mcr.microsoft.com/dotnet/runtime-deps:11.0-alpine

FROM ${SDK_IMAGE} AS build
ARG RID=linux-musl-x64
ARG BUILD_CONFIGURATION=Release
ARG APP_VERSION=0.0.0-dev
WORKDIR /src

COPY Directory.Build.props Directory.Build.targets Directory.Packages.props ./
COPY src/GitlabMCP.Abstractions/GitlabMCP.Abstractions.csproj src/GitlabMCP.Abstractions/
COPY src/GitlabMCP.Contracts/GitlabMCP.Contracts.csproj       src/GitlabMCP.Contracts/
COPY src/GitlabMCP.Mapping/GitlabMCP.Mapping.csproj           src/GitlabMCP.Mapping/
COPY src/GitlabMCP.GraphQL/GitlabMCP.GraphQL.csproj           src/GitlabMCP.GraphQL/
COPY src/GitlabMCP.Profiles/GitlabMCP.Profiles.csproj         src/GitlabMCP.Profiles/
COPY src/GitlabMCP.Prompts/GitlabMCP.Prompts.csproj           src/GitlabMCP.Prompts/
COPY src/GitlabMCP.Resources/GitlabMCP.Resources.csproj       src/GitlabMCP.Resources/
COPY src/GitlabMCP.Tools/GitlabMCP.Tools.csproj               src/GitlabMCP.Tools/
COPY src/GitlabMCP/GitlabMCP.csproj                           src/GitlabMCP/

RUN --mount=type=cache,target=/root/.nuget/packages \
    dotnet restore src/GitlabMCP/GitlabMCP.csproj --runtime "$RID"

COPY src/ src/

RUN --mount=type=cache,target=/root/.nuget/packages \
    dotnet publish src/GitlabMCP/GitlabMCP.csproj \
        --configuration "$BUILD_CONFIGURATION" \
        --runtime "$RID" \
        --no-restore \
        --output /app \
        -p:Version="$APP_VERSION" -p:InformationalVersion="$APP_VERSION"

FROM ${RUNTIME_IMAGE} AS final
ARG APP_VERSION=0.0.0-dev

USER $APP_UID
WORKDIR /app
COPY --from=build --chown=$APP_UID:$APP_UID /app/GitlabMCP ./GitlabMCP

ENV ASPNETCORE_URLS=http://0.0.0.0:9080
ENV ASPNETCORE_Kestrel__Certificates__Default__Path=""
ENV ASPNETCORE_Kestrel__Certificates__Default__Password=""
ENV ASPNETCORE_ALLOWEDHOSTS="*"
ENV GitlabMcp__Version=$APP_VERSION
ENV BASE_URL=""
EXPOSE 9080
EXPOSE 9443

ENTRYPOINT ["/app/GitlabMCP"]
