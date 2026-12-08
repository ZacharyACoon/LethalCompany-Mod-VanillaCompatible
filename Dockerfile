
# Build the BepInEx mod:
#   docker build --target bepinex-mod --output type=local,dest=build\bepinex .
# No game files are needed: game, Unity and BepInEx assemblies come from NuGet.

FROM mcr.microsoft.com/dotnet/sdk:11.0@sha256:65f3c7c6a25a239ab3e6719f2896147e7b68242ff2d8818dd70498bde6ef8bea AS build
WORKDIR /app
# The whole folder, .git included, so the version can come from git tags.
COPY . ./
RUN command -v git >/dev/null || (apt-get update && apt-get install -y --no-install-recommends git)
# Compare like Windows git does, so CRLF line endings or file modes from a Windows checkout
# don't count as uncommitted changes (-dev).
RUN git config --global core.autocrlf true && git config --global core.fileMode false
# BepInEx mod -> out/mod_zacharyacoon_vanilla-compatible_v*.dll
RUN dotnet publish VanillaCompatible.csproj -o out

# Export stage: only the built file, so `docker build --output` writes just that.
FROM scratch AS bepinex-mod
COPY --from=build /app/out/mod_zacharyacoon_vanilla-compatible_*.dll /
