# Migración: historial de aforos de tanques

La rama `aforos-tanques` agrega la tabla `AforosTanque` y quita de `Tanques` las columnas
`FechaUltimaCalibracion`, `NumeroCertificadoAforo`, `EntidadAforo` y `VigenciaCertificado`.
Los datos actuales de esas columnas se convierten en el primer aforo de cada tanque.

La migración no viene generada porque hay que resolver antes el paso 0.

## Paso 0 — Migraciones de calibraciones que faltan en el repositorio

El snapshot de migraciones (`ApplicationDbContextModelSnapshot.cs`) quedó en el estado del
25/09: no incluye los cambios del modelo `Calibracion` del 24/10 (`FechaEnvioTaller`, resultado
opcional) ni del 04/11 (`CertificadoArchivoNombre/Ruta/Tamano/Fecha`, se quitó `CertificadoArchivoUrl`).
Si no se resuelve, la próxima migración que se genere arrastrará esos cambios.

1. En tu PC, en la rama `main`, revisa si tienes migraciones sin subir:
   `git status SiCoMet.Web/Migrations`
   - **Si las hay**: súbelas a `main` y salta al paso 1.
2. Si no las hay, mira qué tiene la base de desarrollo:
   ```
   dotnet ef migrations list --project SiCoMet.Web
   psql -d sicomet_dev -c '\d "Calibraciones"'
   ```
3. Genera la migración de alineación en `main`:
   `dotnet ef migrations add AlinearCalibraciones --project SiCoMet.Web`
   - **Si la tabla `Calibraciones` YA tiene** `FechaEnvioTaller` y `CertificadoArchivoRuta`
     (se cambió a mano): borra el contenido de los métodos `Up` y `Down` de la migración
     generada (deja los métodos vacíos) y aplícala con `dotnet ef database update`. Así queda
     registrada sin tocar la base, y el snapshot queda al día.
   - **Si NO los tiene**: revisa la migración generada y aplícala normalmente.
     Ojo: `FechaEnvioTaller` es obligatoria; si hay calibraciones existentes, conviene darle un
     valor por defecto (por ejemplo, copiar `FechaCalibracion`) antes de marcarla NOT NULL.
4. Sube esa migración a `main`.

## Paso 1 — Generar la migración de aforos

```
git checkout aforos-tanques
git merge main
dotnet ef migrations add AgregarAforosTanque --project SiCoMet.Web
```

Abre el archivo generado. Debe contener **solo** operaciones sobre `Tanques` (4 `DropColumn`)
y `AforosTanque` (`CreateTable` y 2 `CreateIndex`). Si aparece algo de `Calibraciones`, el paso 0
no quedó bien.

## Paso 2 — Reordenar y agregar el traspaso de datos

EF pone los `DropColumn` **antes** del `CreateTable`: si se aplica así, se pierden los datos.
Deja el método `Up` en este orden:

1. `migrationBuilder.CreateTable(name: "AforosTanque", ...)` y los `CreateIndex`.
2. El traspaso de datos:
   ```csharp
   migrationBuilder.Sql("""
       INSERT INTO "AforosTanque"
           ("TanqueId", "FechaAforo", "VigenciaHasta", "CertificadoNumero", "EntidadAforo",
            "Observaciones", "FechaRegistro")
       SELECT "Id",
              COALESCE("FechaUltimaCalibracion", CURRENT_DATE),
              "VigenciaCertificado",
              "NumeroCertificadoAforo",
              "EntidadAforo",
              CASE WHEN "FechaUltimaCalibracion" IS NULL
                   THEN 'Migrado del registro anterior del tanque (no tenía fecha de aforo; se usó la fecha de la migración).'
                   ELSE 'Migrado del registro anterior del tanque.' END,
              NOW()
       FROM "Tanques"
       WHERE "FechaUltimaCalibracion" IS NOT NULL
          OR "NumeroCertificadoAforo" IS NOT NULL
          OR "EntidadAforo" IS NOT NULL
          OR "VigenciaCertificado" IS NOT NULL;
       """);
   ```
3. Los 4 `migrationBuilder.DropColumn(... table: "Tanques")`.

En el método `Down`, después de los `AddColumn` y **antes** del `DropTable("AforosTanque")`:

```csharp
migrationBuilder.Sql("""
    UPDATE "Tanques" t
    SET "FechaUltimaCalibracion" = a."FechaAforo",
        "VigenciaCertificado"    = a."VigenciaHasta",
        "NumeroCertificadoAforo" = a."CertificadoNumero",
        "EntidadAforo"           = a."EntidadAforo"
    FROM (
        SELECT DISTINCT ON ("TanqueId") *
        FROM "AforosTanque"
        ORDER BY "TanqueId", "FechaAforo" DESC, "Id" DESC
    ) a
    WHERE a."TanqueId" = t."Id";
    """);
```

## Paso 3 — Verificar

```
dotnet build
dotnet ef migrations has-pending-model-changes --project SiCoMet.Web   # debe decir que no hay cambios
dotnet ef database update --project SiCoMet.Web                        # en la base de DESARROLLO
psql -d sicomet_dev -c 'SELECT "TanqueId", "FechaAforo", "VigenciaHasta", "CertificadoNumero" FROM "AforosTanque";'
```

Prueba en la aplicación: listado de tanques (estado y filtros), ficha de un tanque, registrar un
aforo con PDF, reemplazar el PDF, intentar eliminar un tanque con aforos, y la sección Tanques de
Inicio.

## Paso 4 — Producción

1. Respaldo de la base **y** de la carpeta de certificados (`/var/lib/sicomet/certificados`).
2. Unir `aforos-tanques` a `main` y desplegar.
3. `dotnet ef database update` (o el script: `dotnet ef migrations script --idempotent`).
