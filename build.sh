#!/bin/sh
set -e
cd "$(dirname "$0")"
RID="${1:-linux-x64}"
dotnet publish src/ZapretGui/ZapretGui.csproj -c Release -r "$RID" --self-contained true \
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=none \
  -o "dist/$RID"
cp packaging/linux/install.sh packaging/linux/uninstall.sh "dist/$RID/"
cp src/ZapretGui/Assets/app.png "dist/$RID/zapret-gui.png"
chmod +x "dist/$RID/ZapretGUI" "dist/$RID/install.sh" "dist/$RID/uninstall.sh"
echo "Готово: dist/$RID/ZapretGUI"
