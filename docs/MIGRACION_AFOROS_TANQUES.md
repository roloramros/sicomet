# Migración: historial de aforos de tanques

Migración `20261129003500_AgregarAforosTanque` (ya incluida en `main`, escrita a mano):

1. Crea la tabla `AforosTanque`.
2. Copia a esa tabla lo que cada tanque tenía en `FechaUltimaCalibracion`, `NumeroCertificadoAforo`,
   `EntidadAforo` y `VigenciaCertificado`: queda como su primer aforo, sin PDF. Si un tanque no tenía
   fecha de aforo se usa la fecha de la migración y se anota en Observaciones.
3. Recién entonces quita esas 4 columnas de `Tanques`.

El `Down` hace lo contrario: recrea las 4 columnas con los datos del aforo más reciente y borra la tabla.

## Cómo aplicarla (en el servidor, desde ~/SiCoMet)

```bash
# 1. Respaldo de la base y de los certificados
sudo -u postgres pg_dump sicomet_dev > ~/respaldo_sicomet_$(date +%F).sql
tar czf ~/certificados_$(date +%F).tar.gz /var/lib/sicomet/certificados 2>/dev/null

# 2. Descargar, compilar y comprobar que la migración coincide con el código
git pull
dotnet build
dotnet ef migrations has-pending-model-changes --project SiCoMet.Web   # debe decir que NO hay cambios pendientes

# 3. Aplicar
dotnet ef database update --project SiCoMet.Web

# 4. Ver los aforos traspasados
sudo -u postgres psql sicomet_dev -c 'SELECT "TanqueId", "FechaAforo", "VigenciaHasta", "CertificadoNumero" FROM "AforosTanque";'
```

Después, reiniciar la aplicación como se haga normalmente.

## Si algo sale mal

- Si el paso 3 da error, PostgreSQL deshace la migración completa y la base queda como estaba.
- Para volver atrás una migración ya aplicada:
  `dotnet ef database update AgregarDetalleAuditoria --project SiCoMet.Web`
- Último recurso: restaurar el respaldo del paso 1.
