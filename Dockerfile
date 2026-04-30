# Unity CI build image — 2022.3.62f3 LTS
# Usage: see docker-compose.yml or README for license activation steps.
#
# Build targets available via UNITY_BUILD_TARGET arg:
#   StandaloneLinux64 (default) | StandaloneWindows64 | WebGL | Android

ARG UNITY_VERSION=2022.3.62f3
ARG UNITY_BUILD_TARGET=StandaloneLinux64

FROM unityci/editor:ubuntu-${UNITY_VERSION}-base-1.0 AS builder

ARG UNITY_BUILD_TARGET

WORKDIR /project

# Copy only what Unity needs to build (Library is regenerated)
COPY Assets/       ./Assets/
COPY Packages/     ./Packages/
COPY ProjectSettings/ ./ProjectSettings/

# Unity requires a valid license. Provide one of:
#   - Personal:  set UNITY_LICENSE env var (XML content from ulf file)
#   - Pro/Plus:  set UNITY_LICENSE_FILE to a mounted ulf path
#
# The activate step is handled by the unity-builder GitHub Action in CI.
# For local Docker builds, pre-activate with:
#   docker run --rm -v "$PWD":/project \
#     -e UNITY_USERNAME -e UNITY_PASSWORD \
#     unityci/editor:ubuntu-2022.3.62f3-base-1.0 \
#     unity-editor -batchmode -quit -logFile /dev/stdout \
#     -username "$UNITY_USERNAME" -password "$UNITY_PASSWORD" \
#     -serial "$UNITY_SERIAL"

RUN unity-editor \
      -batchmode \
      -quit \
      -logFile /dev/stdout \
      -projectPath /project \
      -buildTarget ${UNITY_BUILD_TARGET} \
      -executeMethod BuildScript.BuildFromCommandLine \
    || (cat /project/Logs/Editor.log 2>/dev/null; exit 1)

# ── Export stage ─────────────────────────────────────────────────────────────
FROM scratch AS export
COPY --from=builder /project/Build/ /
