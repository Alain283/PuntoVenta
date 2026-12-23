#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
ROOT_DIR="$(cd "$SCRIPT_DIR/.." && pwd)"
CSPROJ="$ROOT_DIR/PuntoVenta.csproj"

VERSION="${1:-$(grep -oPm1 '(?<=<Version>)[^<]+' "$CSPROJ" || echo "1.0.0")}"
VERSION="${VERSION:-1.0.0}"
PKG_NAME="puntoventa"
ARCH="amd64"
RID="linux-x64"

STAGE_DIR="$ROOT_DIR/packaging/build/${PKG_NAME}_${VERSION}_${ARCH}"
PUBLISH_DIR="$ROOT_DIR/packaging/build/publish"
DIST_DIR="$ROOT_DIR/dist"
DEB_FILE="$DIST_DIR/${PKG_NAME}_${VERSION}_${ARCH}.deb"

echo "==> Limpiando compilaciones previas..."
rm -rf "$STAGE_DIR" "$PUBLISH_DIR"
mkdir -p "$DIST_DIR"

echo "==> Publicando $PKG_NAME v$VERSION ($RID, self-contained)..."
dotnet publish "$CSPROJ" \
    -c Release \
    -r "$RID" \
    --self-contained true \
    --no-restore \
    -p:DebugType=None \
    -p:DebugSymbols=false \
    -o "$PUBLISH_DIR"

echo "==> Preparando estructura del paquete en $STAGE_DIR..."
mkdir -p \
    "$STAGE_DIR/DEBIAN" \
    "$STAGE_DIR/opt/$PKG_NAME" \
    "$STAGE_DIR/usr/bin" \
    "$STAGE_DIR/usr/share/applications" \
    "$STAGE_DIR/usr/share/icons/hicolor/256x256/apps" \
    "$STAGE_DIR/usr/share/icons/hicolor/scalable/apps"

cp -a "$PUBLISH_DIR/." "$STAGE_DIR/opt/$PKG_NAME/"

cat > "$STAGE_DIR/usr/bin/$PKG_NAME" << 'EOF'
#!/bin/sh
exec /opt/puntoventa/PuntoVenta "$@"
EOF

install -m 644 "$SCRIPT_DIR/deb/puntoventa.desktop" "$STAGE_DIR/usr/share/applications/$PKG_NAME.desktop"
install -m 644 "$ROOT_DIR/Assets/Icon.png" "$STAGE_DIR/usr/share/icons/hicolor/256x256/apps/$PKG_NAME.png"
install -m 644 "$ROOT_DIR/Assets/Icon.svg" "$STAGE_DIR/usr/share/icons/hicolor/scalable/apps/$PKG_NAME.svg"

INSTALLED_SIZE=$(du -sk "$STAGE_DIR" | awk '{print $1}')

cat > "$STAGE_DIR/DEBIAN/control" << EOF
Package: $PKG_NAME
Version: $VERSION
Section: utils
Priority: optional
Architecture: $ARCH
Installed-Size: $INSTALLED_SIZE
Maintainer: Refaccionaria POS <soporte@refaccionariapos.local>
Depends: libc6, libgcc-s1, libstdc++6, libx11-6, libice6, libsm6, libfontconfig1, libfreetype6, libgl1, zlib1g
Description: Sistema de Punto de Venta e Inventario
 Aplicación de escritorio para gestión de inventario y punto de venta
 desarrollada con Avalonia UI y SQLite.
EOF
chmod 644 "$STAGE_DIR/DEBIAN/control"

cat > "$STAGE_DIR/DEBIAN/postinst" << 'EOF'
#!/bin/sh
set -e
if command -v update-desktop-database >/dev/null 2>&1; then
    update-desktop-database -q /usr/share/applications || true
fi
if command -v gtk-update-icon-cache >/dev/null 2>&1; then
    gtk-update-icon-cache -q -t -f /usr/share/icons/hicolor || true
fi
EOF

cat > "$STAGE_DIR/DEBIAN/postrm" << 'EOF'
#!/bin/sh
set -e
if command -v update-desktop-database >/dev/null 2>&1; then
    update-desktop-database -q /usr/share/applications || true
fi
if command -v gtk-update-icon-cache >/dev/null 2>&1; then
    gtk-update-icon-cache -q -t -f /usr/share/icons/hicolor || true
fi
EOF

echo "==> Ajustando permisos..."
find "$STAGE_DIR" -type d -exec chmod 755 {} +
chmod 755 "$STAGE_DIR/opt/$PKG_NAME/PuntoVenta"
chmod 755 "$STAGE_DIR/usr/bin/$PKG_NAME"
chmod 755 "$STAGE_DIR/DEBIAN/postinst" "$STAGE_DIR/DEBIAN/postrm"

echo "==> Construyendo $DEB_FILE..."
dpkg-deb --build --root-owner-group "$STAGE_DIR" "$DEB_FILE"

echo "==> Paquete generado correctamente:"
ls -lh "$DEB_FILE"
dpkg-deb --info "$DEB_FILE"
