# Bitácora detallada del TFG (Concilia)

Recopilación de todos los resúmenes para la bitácora que Claude Code fue dando durante el desarrollo, del 28-09-2026 al 15-10-2026, en orden cronológico. Sirve como fuente detallada; la visión de conjunto está en `trazabilidad-proyecto.md`.

## Cómo leer este fichero

- **Una sección por resumen**, con la fecha y la hora peninsular (CEST) en que se dio.
- **«Recuperada del chat»:** el resumen tal como se dio en la conversación, sin cambios de contenido. Solo se han bajado de nivel sus títulos para que encajen aquí.
- **«Sesión»:** desde el 15-10-2026, Claude Code escribe el resumen de cada sesión directamente aquí, sin darlo en el chat.
- **«Reconstruida»:** días o tramos en los que hubo trabajo pero no se dio un resumen con ese nombre. Se han reconstruido a partir del resto de la conversación, del historial de git y de `docs/plan-de-construccion.md`, y cada una dice de dónde sale.
- **Nombres:** el proyecto se llamó ReqArbiter hasta el 13-10-2026 y desde entonces Concilia. Los resúmenes anteriores usan el nombre antiguo (por ejemplo, `ReqArbiter.Api`, hoy `Concilia.Api`).
- **Hitos y pasos:** los números son los de `docs/plan-de-construccion.md`.
- **Decisiones y cambios de criterio:** cuando una decisión se sustituye, la anterior no se borra; aparece en su fecha y la nueva dice qué sustituye. El estado vigente está en `CLAUDE.md`.
- **Documentos internos:** aparecen anonimizados («documento técnico interno», «documento B», «documento C»), solo con cifras agregadas.

## Qué falta o está incompleto

- **Antes del 28-09-2026 por la mañana:** el hito 0 (pasos 1 a 5) y los primeros commits del autor se hicieron antes de esta conversación. Su entrada está reconstruida con el plan y git.
- **Trabajo hecho fuera de esta conversación:** la especificación del runner (`4521f9c`, 28-09), las pruebas de mutación del validador y el prompt v1.2 (`1548100`, 29-09), la aprobación de la especificación v1.3 (`841acc3`, 02-10) y la planificación de la iteración v0 con los prompts v0 (`444c1c9` y `91c6a52`, 08-10) los trajo el autor desde su propio proyecto de Claude. Aquí solo consta lo que dicen los commits y lo que se comentó después.
- **Días sin conversación:** 03-10, 04-10, 06-10, 07-10, 10-10, 11-10 y 12-10 (no hubo trabajo con Claude Code; tampoco hay commits).
- **Tramos reconstruidos:** 30-09 por la tarde, 01-10, 02-10 por la tarde, 08-10 por la mañana y 13-10 por la tarde.
- **Excluido:** la explicación completa de la plataforma preparada para la reunión con el tutor del 30-09-2026 (arquitectura, recorrido, guion de 5 minutos y preguntas probables). No es un resumen de bitácora; si hace falta, se puede recuperar aparte.

## 28-09-2026, 09:47 (reconstruida)

**Resumen para la bitácora (28-09-2026, antes de esta conversación): hito 0**

> Reconstruida a partir de `docs/plan-de-construccion.md` y del historial de git. Este trabajo se hizo antes de abrir la conversación con Claude Code, así que no hubo resumen de bitácora.

- **Qué se hizo:**
  - **Paso 1:** repositorio privado con README y `.gitignore` (commits `37822fb`, `9e81829`, `4950bc1` y `ab2d94c`, del autor).
  - **Paso 2:** herramientas instaladas y comprobadas: .NET 10, Node LTS, Docker y Git.
  - **Paso 3:** credenciales de la pasarela LiteLLM guardadas fuera del repositorio.
  - **Paso 4:** lista de modelos de la pasarela y una llamada de chat a cada uno.
  - **Paso 5:** prueba de humo de `claude -p` contra la pasarela, con y sin herramientas, capturando la salida en stream-json. Esas capturas, saneadas, sirvieron después como fixtures del parser del runner (paso 17).
  - Hito 0 marcado como completado en el plan (`5fe0ccb`).
  - El autor añadió el esquema JSON y el validador en Python del catálogo EARS/MASTeR (prompt v1, `57ceb3e`), en `prompts/generacion_requisitos/`. Es la referencia que después se portó a C#.
- **Decisiones:** stack (React 19 + TypeScript + Vite + Tailwind, .NET 10, Docker), patrón A ‖ B → árbitro y modelos de la pasarela, tal como recogen el README y CLAUDE.md desde el principio.

---

## 28-09-2026, 10:58 (recuperada del chat)

### Resumen para la bitácora

**Qué se hizo (hito 1, paso 6):**
- Se creó la solución .NET 10 con `ReqArbiter.Api` (plantilla `web`, vacía), `ReqArbiter.Core` (biblioteca vacía) y `ReqArbiter.Tests` (xUnit).
- Se añadió el endpoint `GET /health` en la API, con un test de integración que lo comprueba y pasa.
- Todo quedó en un único commit: `feat: add .NET solution with Api, Core, tests and /health endpoint`.

**Decisiones tomadas:**
- Tests con xUnit y `Microsoft.AspNetCore.Mvc.Testing`.
- Los tests van en `tests/`, fuera de `src/`.
- La solución usa el formato `.slnx`, que es el que crea por defecto .NET 10.
- `/health` es un `MapGet` sencillo que devuelve JSON. Se descarta de momento `AddHealthChecks`; se puede reconsiderar en el paso 9 si se quiere comprobar también la base de datos.
- Se usa la plantilla `web` en lugar de `webapi`, para no arrastrar el ejemplo de WeatherForecast ni el paquete de OpenAPI.

**Cambios de criterio:**
- El README sitúa los tests dentro de `src/`, pero se han puesto en `tests/`. Queda pendiente actualizar ese esquema del README.

**Pendientes:**
- Paso 7: frontend con Vite, React 19, TypeScript y Tailwind. Probablemente necesitará CORS o un proxy de Vite para llamar a `/health`.
- Actualizar la estructura del repositorio en el README (carpeta `tests/`).
- Opcional: añadir un `.gitattributes` para fijar los finales de línea.
- Siguen abiertas las mismas decisiones. La base de datos debe elegirse antes del paso 8.

---

## 28-09-2026, 11:03 (recuperada del chat)

### Resumen para la bitácora (hasta aquí)

**Qué se hizo:**
- Paso 6: se creó la solución .NET, con la API, Core y los tests, y el endpoint `GET /health`. Commit `c66e112`.
- Paso 7: se creó el frontend con Vite, React 19, TypeScript y Tailwind v4, con una página que muestra el estado de la API. Commit `902a74b`.

**Decisiones tomadas:**
- xUnit para los tests, que van en `tests/`.
- Solución en formato `.slnx`.
- `/health` devuelve JSON.
- Tailwind v4 mediante su plugin de Vite.
- En desarrollo se usa el proxy de Vite en lugar de CORS.
- Se mantiene `oxlint`, el linter que trae la plantilla actual de Vite.

**Cambios de criterio:**
- Los tests están en `tests/` y no en `src/`, como indicaba el README.

**Pendientes:**
- Decidir la base de datos, que bloquea el paso 8.
- Actualizar la estructura del repositorio en el README.
- Opcional: añadir un `.gitattributes` para fijar los finales de línea (Git avisa de conversiones LF/CRLF).

---

## 28-09-2026, 11:46 (recuperada del chat)

### Resumen para la bitácora

**Qué se hizo (hito 1, pasos 6 a 11):**
- **Solución .NET y `/health`**: commit `c66e112`.
- **Frontend Vite + React 19 + Tailwind v4**: commit `902a74b`.
- **Decisión de base de datos**: commit `b703c18`.
- **Docker y compose con `db`, `api` y `web`**: commit `8b1f8c0`.
- **EF Core + PostgreSQL y migración de `Projects`**: commit `4b654c1`.
- **Crear y listar proyectos**: commit `76dfc76`.
- **Corrección de versiones de EF Core**: commit `51ff37c`.
- **CI en GitHub Actions**: commit `510045b`.

**Decisiones tomadas:**
- **Base de datos:** PostgreSQL (imagen `postgres:18-alpine`, con un volumen con nombre para que los datos persistan). Se cierra así esta decisión abierta.
- **Solución y tests:** xUnit, con los tests en `tests/`. Solución `.slnx`.
- **Desarrollo:** proxy de Vite en lugar de CORS; en Docker, nginx hace de proxy.
- **Migraciones:** se aplican al arrancar la API, controladas por configuración.
- **Carpetas:** el `DbContext` va en `Persistence/` (no en `Data/`, que choca con la regla de permisos). La entidad `Project` va en Core.
- **Validación del nombre:** obligatorio y de 200 caracteres como máximo, con errores en formato *problem details*.
- **Configuración del entorno:** `.env.example` incluye también `POSTGRES_PASSWORD`.
- **Solo la web publica un puerto** (8080); la API y la base de datos no son accesibles desde fuera de Docker.

**Cambios de criterio:**
- Base de datos: antes "PostgreSQL o SQL Server (por decidir)", ahora PostgreSQL.
- Tests en `tests/` en lugar de `src/`, como indicaba el README.
- `.env.example` añade `POSTGRES_PASSWORD` a las dos variables del plan.

**Pendientes:**
- **Comprobaciones finales del hito:** probar en el navegador con `docker compose up` y ver el primer resultado de CI tras el push.
- **Documentación:** actualizar el README (hito 1, puesta en marcha, estructura con `tests/`) y el estado en CLAUDE.md.
- **Opcional:** añadir un `.gitattributes` para los finales de línea.
- **Nombres de variables:** confirmar en el hito 3 que las variables `LITELLM_*` se pasan como `ANTHROPIC_*` al proceso `claude -p`.
- **Siguen abiertas:** origen de los embeddings, jerarquía del backlog, modelo árbitro, umbral de discrepancia grave y ventana de contexto.
- **Conector Microsoft 365:** necesita autorización desde la configuración de conectores de claude.ai. No lo he usado en esta sesión.

---

## 28-09-2026, 11:50 (recuperada del chat)

### Resumen para la bitácora (añadido a lo anterior)

**Qué se hizo:**
- Primer arranque real del hito 1 con Docker, con un `.env` local que no se sube al repositorio.
- Se documentó la puesta en marcha en el README. Commit `c3e8da9`.

**Decisiones tomadas:**
- En local, `POSTGRES_PASSWORD` se genera aleatoria en el `.env`.
- El README documenta dos formas de trabajar: con Docker (puerto 8080) y sin Docker (API en 5292 y Vite en 5173).

**Cambios de criterio:**
- En la estructura del README, los tests pasan de `src/` a `tests/`.

**Pendientes:**
- Confirmar en el navegador el criterio de "hecho" del hito 1 y marcarlo.
- Comprobar el CI tras el primer push.
- Empezar el hito 2 (paso 12).

---

## 28-09-2026, 12:15 (recuperada del chat)

### Resumen para la bitácora (desde el último resumen)

**Qué se hizo:**
- **Hito 1 cerrado:** probado en el navegador por el autor. Commit `7fdd5c1`.
- **Paso 12:** subida de archivos con metadatos (nombre, tipo, tamaño y SHA-256). Commit `13c6e2e`.
- **Paso 13:** vista de proyecto con zona de arrastrar y soltar y lista de archivos. Commit `c471c40`.
- **Paso 14:** texto de `.txt` y `.md`, con detección de UTF-8 o Windows-1252. Commit `c875295`.
- **Paso 15:** límites de 10 MB y tipos permitidos (`.txt`, `.md`, `.pdf` y `.docx`). Commit `0ed3eb0`.
- **Paso 15b (nuevo):** texto de `.docx` y `.pdf`. Commit `bdd956f`.

**Decisiones tomadas:**
- La interfaz no se pule hasta que exista el árbitro, como dice el plan (confirmado por el autor).
- En disco, los archivos se guardan con un GUID como nombre y el nombre original va a la base de datos. En Docker, `data/` se monta como carpeta del contenedor.
- El texto extraído se guarda como `{guid}.extracted.txt`, en UTF-8, junto al original.
- Librerías de extracción: DocumentFormat.OpenXml (MIT) y PdfPig (Apache-2.0). Se descarta iText por su licencia AGPL.
- Un archivo que no se puede leer se rechaza entero; no se guarda solo el original.
- nginx se queda con un techo de 30 MB; el límite real de 10 MB lo aplica la API.
- Sin librería de rutas en la web: el proyecto seleccionado es un estado de la aplicación.

**Cambios de criterio:**
- La extracción de PDF y DOCX se adelanta del "más adelante" del paso 14 al nuevo paso 15b, a propuesta del autor. Motivo: poder probar el catálogo con documentos reales en el hito 5.

**Pendientes:**
- Confirmar en el navegador el criterio de "hecho" del hito 2 y marcarlo como completado.
- Paso 17: el autor debe aportar las salidas stream-json del hito 0, ya saneadas.
- Los archivos subidos antes del paso 14 no tienen texto extraído; habría que volver a subirlos.
- Opcional: añadir un `.gitattributes`, vigilar el primer CI tras el push y, si hace falta, añadir rutas en la web.
- Siguen abiertas: origen de los embeddings, jerarquía del backlog, modelo árbitro, umbral de discrepancia grave y ventana de contexto.

---

## 28-09-2026, 13:06 (recuperada del chat)

### Resumen para la bitácora (desde el último resumen)

**Qué se hizo:**
- **Hito 2 cerrado:** probado por el autor en el navegador. Commit `74052fb`.
- **Reglas de seguridad:** copiadas a CLAUDE.md. Commit `c1351ba`.
- **Pasos 16 a 19 del hito 3:** el contrato del runner, el parser de stream-json, el lanzamiento del proceso y el veredicto con reintentos. Commits `e9b6792`, `532f9a0`, `49b18c7` y `860ec24`.
- **Tests:** son 111 en total.

**Decisiones tomadas:**
- Proyecto `ReqArbiter.Runner`; el contrato y la lógica pura van en Core.
- **Fixtures:** git los guarda byte a byte (`.gitattributes`, `tests/fixtures/** -text`) y tienen un README con su origen.
- **Fixtures sintéticos:** sin veredicto, veredicto inválido, bloqueada, salida cortada y reintento de la API (este último con forma supuesta). No se crea uno sintético de `is_error` porque ya existe el error real.
- **`FakeClaude`:** es una consola .NET que recibe sus instrucciones por stdin.
- **Carpetas de cada ejecución:** `input/`, `output/`, `claude-config/` y `home/`.
- **Estado de la ejecución:** nunca se deduce de `subtype`, porque el error 403 real llega con `subtype: "success"`.
- **Reintentos:** solo cuando el veredicto falta o no es válido, como máximo 2, y cada uno con un `RunId` nuevo enlazado al anterior.

**Cambios de criterio:**
- `FakeClaude` se adelanta del paso 19 al 18.
- Los eventos se publican con `Action<RunEvent>` en lugar de `IProgress<T>`.
- `RunResult` añade `ErrorMessage` y `VerdictError` a los campos de la especificación.

**Pendientes:**
- **Del autor:** revisar el núcleo, dar la versión de `claude --version`, comprobar si `CLAUDE_CODE_MAX_CONTEXT_TOKENS` tiene efecto y crear el `.env` real antes de su prueba del paso 20.
- **Del autor, abierta:** aclarar con el team leader la ventana real de contexto y de salida de los modelos.
- **Tras el push:** vigilar el CI en Linux (`FakeClaude` sin `DOTNET_ROOT`).
- **Después de la revisión:** pasos 20 a 22.

---

## 29-09-2026, 08:52 (recuperada del chat)

### Resumen para la bitácora (desde el último resumen)

**Qué se hizo:**
- Revisión del núcleo del runner por el autor: aprobado.
- **Ventana de los modelos:** registrada como decisión vigente. Commit `0be7742`.
- **Pasos 20, 21 y 22:** hechos. Commits `89cadf6`, `19cfdfb` y `31cd245`.
- **Corrección del presupuesto de entrada.** Commit `9c13ac9`.
- **Tests:** son 128 en total.

**Decisiones tomadas:**
- **Imagen de la API:** Node 24, copiado de la imagen oficial, y `@anthropic-ai/claude-code@2.1.283`. Se ejecuta con el usuario sin privilegios `app` (`USER $APP_UID`).
- **Proveedor:** se elige con `RUNNER_PROVIDER` (Fake por defecto) y el modelo con `RUNNER_MODEL` (SOL por defecto). Con `LiteLlm` y sin variables, la API no arranca y el error nombra la variable sin mostrar su valor.
- **Presupuesto de entrada:** cuenta el prompt más el tamaño de los archivos de `input/`.
- **Reintentos:** cada uno se guarda como una fila `Run` propia (`RetryOfRunId`, `Attempt`), y sus eventos aparecen en la consola de la ejecución original marcados como `[reintento]`.
- **Eventos:** se guardan solo en memoria, con un máximo de 2000 por ejecución; se pierden al reiniciar la API.
- **Ejecuciones en marcha al arrancar:** las que quedaron en cola o en curso se marcan como fallidas.
- **SSE:** implementado a mano (`text/event-stream`). En nginx lleva `proxy_buffering off`.
- **Tests del paso 21:** solo de las piezas puras, porque el CI no tiene PostgreSQL. El flujo con base de datos se comprobó en Docker.

**Cambios de criterio:**
- La ventana de contexto deja de ser una decisión abierta.
- Corrección al paso 8: las imágenes de .NET 10 no se ejecutan sin privilegios por defecto, como se dijo entonces; ahora se indica el usuario de forma explícita.
- El presupuesto de entrada deja de medir solo el prompt.

**Incidencias:**
- **Error 500 al subir archivos:** las carpetas creadas cuando la API se ejecutaba como root no admitían escritura del usuario `app`. Se resolvió con un `chmod` puntual en la máquina del autor.
- **Consola:** la verificación de seguridad de comandos falló durante un rato, y el autor ejecutó a mano los tests y la construcción de la imagen.

**Pendientes:**
- **Del autor:** probar el flujo con `Fake` en el navegador y hacer la prueba real con SOL y LUNA. Hay que anotar la ventana de contexto que muestre la consola, 128000 o 200000; si sale 200000, `CLAUDE_CODE_MAX_CONTEXT_TOKENS` no tiene efecto.
- **Tras la prueba real:** marcar el hito 3 como completado.
- **Despliegue en Linux:** la carpeta `data/` montada podría no admitir escritura del usuario `app`.
- **Tras el push:** vigilar el CI en Linux (`FakeClaude` sin `DOTNET_ROOT`).
- **Siguen abiertas:** origen de los embeddings, jerarquía del backlog, modelo árbitro y umbral de discrepancia grave.

---

## 29-09-2026, 09:03 (recuperada del chat)

### Resumen para la bitácora (cierre del hito 3)

**Qué se hizo:**
- **Prueba en el navegador con `Fake`:** correcta, tras forzar la recarga (la versión anterior estaba en la caché del navegador).
- **Prueba real del autor:** `SS - GPT-6-SOL` y `SS - GPT-6-LUNA` terminan en `Done`, con veredicto `hecho` y `resumen.md`.
- **Ventana de contexto:** Claude Code asumió 128000 tokens, así que `CLAUDE_CODE_MAX_CONTEXT_TOKENS` tiene efecto.
- **Hito 3 cerrado.** Commit `52caac3`.

**Decisiones tomadas:**
- La ventana verificada (128k con `CLAUDE_CODE_MAX_CONTEXT_TOKENS`) queda registrada en CLAUDE.md como hecho verificado.

**Cambios de criterio:**
- Ninguno en esta parte.

**Pendientes:**
- **Del autor:** confirmar que la API ha vuelto a `Fake` (`docker compose up -d`).
- **Datos de prueba:** confirmar que el documento usado en la prueba real es ficticio o está autorizado.
- **Salida máxima:** Claude Code la limita a 32k tokens aunque los modelos admiten 1M. Se revisará en el hito 5 si los catálogos se cortan.
- **Hito 4:** tareas con dos modelos en paralelo (pasos 23 y 24). Primero se presentará un plan.
- **Heredados:** vigilar el CI en Linux tras el primer push y los permisos de `data/` en un despliegue en Linux.
- **Siguen abiertas:** origen de los embeddings, jerarquía del backlog, modelo árbitro y umbral de discrepancia grave.

---

## 29-09-2026, 09:05 (recuperada del chat)

### Bitácora del TFG: hitos 1, 2 y 3

#### Qué se hizo

##### Hito 1: esqueleto que arranca en Docker (completado)

| Paso | Contenido | Commit |
|---|---|---|
| 6 | Solución .NET 10 con `ReqArbiter.Api`, `ReqArbiter.Core` y `ReqArbiter.Tests`; endpoint `GET /health` con un test de integración | `c66e112` |
| 7 | Frontend con Vite, React 19, TypeScript y Tailwind v4; página con el estado de `/health` | `902a74b` |
| — | Decisión de base de datos: PostgreSQL | `b703c18` |
| 8 | Dockerfiles de la API y la web, `docker-compose.yml` con `db`, `api` y `web`, y `.env.example` | `8b1f8c0` |
| 9 | EF Core con PostgreSQL; migración `CreateProjects` aplicada al arrancar | `4b654c1` |
| 10 | Crear y listar proyectos desde la web; primer flujo de punta a punta | `76dfc76` |
| — | Corrección: versiones de EF Core alineadas entre la API y los tests | `51ff37c` |
| 11 | GitHub Actions mínimo: compila y testea la API, y compila y pasa el linter del frontend | `510045b` |
| — | README con la puesta en marcha y la carpeta `tests/`; hito cerrado | `c3e8da9`, `7fdd5c1` |

**Criterio de "hecho":** el autor comprobó en el navegador que un proyecto creado sigue ahí tras reiniciar los contenedores.

##### Hito 2: subir archivos, sin IA (completado)

| Paso | Contenido | Commit |
|---|---|---|
| 12 | Subida de archivos: se guardan en `data/projects/{id}/` y se registran nombre, tipo, tamaño y SHA-256 | `13c6e2e` |
| 13 | Vista de proyecto con zona de arrastrar y soltar y lista de archivos | `c471c40` |
| 14 | Extracción de texto de `.txt` y `.md` (UTF-8, o Windows-1252 como alternativa) y visualización en la web | `c875295` |
| 15 | Límite de 10 MB y tipos permitidos (`.txt`, `.md`, `.pdf`, `.docx`), con mensajes claros | `0ed3eb0` |
| 15b | **Paso nuevo:** extracción de texto de `.docx` (DocumentFormat.OpenXml) y `.pdf` (PdfPig) | `bdd956f` |
| — | Hito cerrado | `74052fb` |

**Criterio de "hecho":** el autor subió `.txt`, `.md`, `.docx` y `.pdf` y vio su texto en la web.

##### Hito 3: primera llamada a un modelo desde la web (completado)

| Paso | Contenido | Commit |
|---|---|---|
| — | Reglas de seguridad de `docs/hito-3-runner.md` copiadas a CLAUDE.md | `c1351ba` |
| 16 | Contrato del runner (`IRunnerProvider`, `RunRequest`, `RunResult`) y `FakeProvider` | `e9b6792` |
| 17 | Proyecto `ReqArbiter.Runner`, parser de stream-json y fixtures reales y sintéticos | `532f9a0` |
| 18 | Lanzamiento del proceso con entorno explícito, latido, tiempo máximo, `SecretRedactor`, presupuesto de entrada y `FakeClaude` | `49b18c7` |
| 19 | Veredicto, evaluación de la ejecución y hasta dos reintentos si el veredicto falta o no es válido | `860ec24` |
| — | Revisión del núcleo del runner por el autor: aprobado | — |
| — | Ventana de contexto registrada como decisión | `0be7742` |
| 20 | `LiteLlmProvider`, selección de proveedor y Claude Code 2.1.283 en la imagen de la API | `89cadf6` |
| — | Corrección: el presupuesto de entrada cuenta también los archivos de `input/` | `9c13ac9` |
| 21 | Entidad `Run`, cola (`Channel`), worker en segundo plano (`BackgroundService`), endpoints y progreso por SSE | `19cfdfb` |
| 22 | Web: botón "Ejecutar resumen", lista de ejecuciones, consola en vivo y resultado | `31cd245` |
| — | Hito cerrado y ventana de contexto verificada | `52caac3` |

**Criterio de "hecho":**
- **Con `Fake`:** el flujo completo funciona en el navegador.
- **Con `LiteLlm`, en la prueba real del autor:** `SS - GPT-6-SOL` y `SS - GPT-6-LUNA` terminan en `Done`, con veredicto `hecho` y `resumen.md`.

**Tests:** hay 128 al terminar el hito 3.

#### Decisiones tomadas

**Stack y estructura**
- **Base de datos:** PostgreSQL (imagen `postgres:18-alpine`, con un volumen con nombre). Se cierra así esta decisión abierta.
- **Solución .NET:** formato `.slnx` y tests con xUnit en `tests/`, fuera de `src/`. `dotnet-ef` es una herramienta local del repositorio.
- **Proyectos:** `ReqArbiter.Core` (dominio y lógica pura), `ReqArbiter.Api` y `ReqArbiter.Runner`.
- **Frontend:** Tailwind v4 con su plugin de Vite y `oxlint` como linter. No se usa librería de rutas: el proyecto seleccionado es un estado de la aplicación.
- **Comunicación web-API:** en desarrollo, proxy de Vite en lugar de CORS; en Docker, nginx hace de proxy y solo publica el puerto 8080.
- **Interfaz:** no se pule hasta que exista el árbitro, como dice el plan (confirmado por el autor).

**API y datos**
- **`/health`:** un `MapGet` sencillo que devuelve JSON.
- **Migraciones:** se aplican al arrancar solo si lo pide la configuración (`Database__MigrateOnStartup`). Así el test de `/health` funciona sin base de datos.
- **Validación:** los errores se devuelven como *problem details*, con mensajes en español.
- **Enums:** se envían como texto en el JSON.

**Archivos**
- **Nombres en disco:** cada archivo se guarda con un GUID como nombre y el nombre original va a la base de datos. Así se evitan colisiones y rutas maliciosas.
- **Texto extraído:** se guarda como `{guid}.extracted.txt`, en UTF-8, junto al original. Un archivo que no se puede leer se rechaza sin guardar nada.
- **Librerías de extracción:** DocumentFormat.OpenXml (MIT) y PdfPig (Apache-2.0). Se descarta iText por su licencia AGPL. No hay OCR.
- **Límites:** 10 MB por archivo, aplicado en la API y avisado también en la web. nginx mantiene un techo de 30 MB.
- **Carpeta de datos:** en Docker, `./data` se monta en `/data`.

**Runner**
- **Publicación de eventos:** con `Action<RunEvent>` en lugar de `IProgress<T>`, para que lleguen en orden.
- **Fixtures:** git los guarda byte a byte (`.gitattributes`), y un README explica su origen y saneado.
  - **Reales:** `tools-sol`, `tools-luna`, `sin-herramientas` y `error-modelo-inexistente`.
  - **Sintéticos:** sin veredicto, veredicto inválido, bloqueada, salida cortada y reintento de la API (este último con forma supuesta).
- **Estado de una ejecución:** nunca se deduce de `subtype`, porque el error 403 real llega con `subtype: "success"`.
- **Proceso hijo:**
  - **Entorno explícito:** solo hereda `PATH` y las variables del sistema que hacen falta; `HOME` y `CLAUDE_CONFIG_DIR` son propios de cada ejecución.
  - **Argumentos:** se pasan con `ArgumentList`.
  - **Codificación:** stdin, stdout y stderr en UTF-8 sin BOM.
  - **Parada:** si hay que detenerlo, se mata el árbol de procesos completo.
- **Carpetas de cada ejecución:** `data/runs/{runId}/` con `input/`, `output/`, `claude-config/` y `home/`.
- **Secretos:** cada línea de salida pasa por el `SecretRedactor` antes de analizarla. Oculta la clave, la URL y el host.
- **Presupuesto de entrada:** unos 3,5 caracteres por token, contando el prompt y los archivos de `input/`.
- **Reintentos:** solo cuando el veredicto falta o no es válido (campo `VerdictError`), como máximo 2 veces. Cada reintento es un `Run` nuevo enlazado al anterior (`RetryOfRunId`). No se reintentan los errores de la API, los tiempos agotados ni el veredicto `bloqueada`.
- **Uso de tokens:** la entrada incluye los tokens cacheados.
- **`FakeClaude`:** consola .NET que sustituye a `claude` en los tests y recibe sus instrucciones por stdin.
- **Proveedor:** se elige con `RUNNER_PROVIDER`, `Fake` por defecto. El modelo se elige con `RUNNER_MODEL`, SOL por defecto. Con `LiteLlm` y sin variables, la API no arranca.
- **Imagen de la API:** Node 24 y `@anthropic-ai/claude-code@2.1.283`, con el usuario sin privilegios `app`.
- **Ejecuciones:** una a la vez, en segundo plano.
  - **Eventos:** se guardan en memoria, con un máximo de 2000 por ejecución, y llegan a la web por SSE (en nginx, `proxy_buffering off`).
  - **Reinicios:** las ejecuciones que quedaron en cola o en curso se marcan como fallidas al arrancar la API.
- **Tests del paso 21:** solo de las piezas puras, porque el CI no tiene PostgreSQL. El flujo con base de datos se comprueba en Docker.

**Ventana de los modelos:** confirmada por el team leader: 128k de entrada y 1M de salida. Se verificó que Claude Code respeta `CLAUDE_CODE_MAX_CONTEXT_TOKENS=128000`.

#### Cambios de criterio

Las decisiones anteriores se mantienen en el historial; aquí solo se indica qué cambió.

- **Base de datos:** antes "PostgreSQL o SQL Server (por decidir)"; ahora PostgreSQL.
- **Tests:** antes dentro de `src/`, según el README; ahora en `tests/`.
- **`.env.example`:** al plan (`LITELLM_BASE_URL`, `LITELLM_API_KEY`) se añaden `POSTGRES_PASSWORD`, `RUNNER_PROVIDER` y `RUNNER_MODEL`.
- **Extracción de PDF y DOCX:** antes "más adelante", según el paso 14; se adelanta al nuevo paso 15b a propuesta del autor.
- **`FakeClaude`:** se adelanta del paso 19 al 18.
- **`RunResult`:** añade `ErrorMessage` y `VerdictError` a los campos de la especificación.
- **Ventana de contexto:** deja de ser una decisión abierta.
- **Usuario de la API en Docker:** en el paso 8 se dijo por error que las imágenes de .NET 10 se ejecutan sin privilegios por defecto; ahora se indica el usuario de forma explícita (`USER $APP_UID`).
- **Presupuesto de entrada:** antes medía solo el prompt; ahora incluye los archivos de `input/`.

#### Incidencias

- **Permisos:** la regla que protege `./data/**` también bloqueaba una carpeta `Data/` de la API; se renombró a `Persistence/`.
- **Turno cortado:** un turno se cortó y dejó una migración duplicada y vacía, que se eliminó.
- **Versiones de EF Core:** estaban desalineadas entre la API y los tests (aviso MSB3277). Se corrigió fijando la versión.
- **Error 500 al subir archivos:** las carpetas creadas cuando la API se ejecutaba como root no admitían escritura del usuario `app`. Se resolvió con un `chmod` puntual en la máquina del autor.
- **Consola no disponible:** la verificación de seguridad de comandos falló durante un rato, y el autor ejecutó a mano los tests y la construcción de la imagen.
- **Caché del navegador:** la web mostraba la versión anterior hasta forzar la recarga con F5.
- **Codificación de los fixtures:** los grabados en la consola de Windows traen `ÔÇö` en lugar de `—`. Por eso el runner lee la salida siempre en UTF-8 explícito.

#### Pendientes

- **Del autor:**
  - Confirmar que la API ha vuelto a `Fake` (`docker compose up -d` tras comentar las líneas del `.env`).
  - Confirmar que el documento usado en la prueba real es ficticio o está autorizado.
- **Salida máxima:** Claude Code la limita a 32k tokens aunque los modelos admiten 1M. Se revisará en el hito 5 si los catálogos se cortan.
- **CI en Linux:** vigilar el primer resultado tras el push; los tests con `FakeClaude` podrían necesitar `DOTNET_ROOT`.
- **Despliegue en Linux:** la carpeta `data/` montada podría no admitir escritura del usuario `app`.
- **Mejoras opcionales:**
  - Añadir un `.gitattributes` general para los finales de línea.
  - Añadir una librería de rutas en la web si hace falta.
  - Sacar de la memoria los eventos de las ejecuciones antiguas.
  - Volver a extraer el texto de los archivos subidos antes del paso 14.
- **Hito 4:** tareas con SOL y LUNA en paralelo y vista A/B (pasos 23 y 24). Primero se presentará un plan.
- **Decisiones abiertas:** origen de los embeddings, jerarquía del backlog, qué modelo hace de árbitro y umbral de "discrepancia grave".

---

## 29-09-2026, 13:00 (recuperada del chat)

### Resumen para la bitácora (hito 5, pasos 25 y 26)

**Qué se hizo:**
- **Fragmentador, lotes, montaje del prompt y validador** portados a C#. El fragmentador y el validador se comprueban contra los scripts de Python de referencia.
- **Proyecto:** gana el nombre del sistema, el idioma y el glosario.
- **Tarea de catálogo:** sustituye a la de resumen.
- **Tests:** son 261 en total.

**Decisiones tomadas:**
- **Librería de JSON Schema:** LateApexEarlySpeed.Json.Schema (BSD-3). Se descarta JsonSchema.Net, cuyos binarios exigen una cuota a empresas con ingresos.
- **Lotes:** agrupan secciones completas, de uno o varios documentos.
- **Tiempos del catálogo:** latido de 15 minutos y tiempo máximo de 30.
- **Herramientas:** solo `Write` para el catálogo.
- **Prompt, anexo y esquema:** van incrustados en la DLL.
- **Imagen:** se construye desde la raíz del repositorio, con `.dockerignore`.
- **`FakeProvider`** (se implementa en el paso 27): catálogo de ejemplo para ReservaSalas; para otros documentos, un catálogo que descarta todo; y reparación simulada con `Fake:SimulateRepair`.

**Cambios de criterio:**
- La tarea de resumen desaparece.
- `GET /runs/{id}` ya no devuelve un resumen.

**Pendientes:**
- **Del autor:** revisar el núcleo; probar si `CLAUDE_CODE_MAX_OUTPUT_TOKENS` eleva el tope de 32k; elegir 1 o 2 documentos de PURE para la primera medición.
- **Pasos 27 y 28:** reparación, unión de lotes y vista del catálogo.

---

## 29-09-2026, 13:30 (recuperada del chat)

### Resumen para la bitácora (hito 5, primera prueba real de catálogo)

**Qué se hizo:**
- **Primera prueba real de catálogo:** el autor la hizo contra la pasarela, con un proyecto nuevo y 2 documentos Word.
  - La plataforma los dividió en **15 lotes**, que equivalen a 30 ejecuciones: 15 de SOL y 15 de LUNA.
- **Resultado de SOL, lote 1:**
  - Terminó bien, con veredicto `hecho` en 2 turnos.
  - Generó 37 requisitos y 25 preguntas abiertas.
  - Consumió 43.428 tokens de entrada y 23.237 de salida.
  - Solo usó `Write`.
- **Resultado de LUNA, lote 1:**
  - La llamada a `Write` falló con `InputValidationError`: el JSON de los argumentos no se podía leer (`__unparsedToolInput`, unos 11,9 KB).
  - Claude Code le devolvió el error y LUNA tuvo que volver a generar el catálogo entero.
- **Ritmo observado:** a los 4 minutos, SOL llevaba 2 lotes terminados y LUNA ninguno.
- **Explicación al autor:**
  - Para qué sirven los lotes: el tope de 32k tokens de salida de Claude Code obliga a trocear la documentación y unir después los catálogos parciales (paso 28).
  - Por qué va lento: el tiempo lo marca sobre todo la generación de la salida; los lotes de cada modelo van en orden; y LUNA ha tenido que repetir su primer lote.
- **Código:** no se hizo ningún cambio ni ningún commit.

**Observaciones para la memoria:**
- **La estimación de salida se quedó corta.**
  - El lote 1 de SOL generó 23k tokens, por encima de los 20k objetivo, aunque sigue por debajo del tope de 32k.
  - El margen es pequeño: refuerza la prueba pendiente de `CLAUDE_CODE_MAX_OUTPUT_TOKENS`.
- **Coste fijo por lote de unos 43k tokens de entrada:** contexto base de Claude Code más prompt con instrucciones y ejemplos. Con muchos lotes, este coste fijo pesa en el consumo total.
- **Primera diferencia de fiabilidad entre modelos:**
  - LUNA generó una llamada a herramienta con JSON mal formado al escribir un fichero grande.
  - Hay que vigilar si se repite.
  - Si el lote termina sin catálogo, la reparación del paso 27 lo cubrirá.

**Decisión propuesta (pendiente del autor): ejecutar lotes en paralelo dentro de cada modelo**
- **Cómo:** con un límite configurable (`Catalog:MaxParallelLots`, 3 por defecto propuesto). Con límite 1 se mantiene el comportamiento actual.
- **Ventajas:**
  - El tiempo total baja aproximadamente a un tercio.
  - El resultado no cambia, porque los lotes son independientes.
  - Es fácil de ajustar.
  - A y B siguen en igualdad de condiciones.
- **Desventajas:**
  - Más carga simultánea en la pasarela, con un posible límite de tokens por minuto desconocido.
  - Un error de prompt o de configuración gasta más tokens antes de detectarse.
  - Los tiempos por lote son menos limpios para medir.
  - La web tiene que mostrar varios lotes en curso a la vez.
  - Un corte de la pasarela afecta a varios lotes a la vez.
  - Hay algo más de código de concurrencia que explicar.
- **Recomendación:** activarlo con límite 3 para el uso normal y usar límite 1 cuando se quieran medir tiempos por lote.

**Cambios de criterio:**
- Ninguno todavía.
- Si se aprueba el paralelo, cambiaría la decisión del hito 4 de ejecutar los lotes en orden dentro de cada modelo. Aquella decisión se tomó cuando aún no se conocía la concurrencia que admite la pasarela.

**Pendientes:**
- **Del autor:**
  - decidir si se ejecutan los lotes en paralelo y con qué límite;
  - revisar el núcleo del hito 5 (fragmentador, lotes, prompt y validador) y dar el visto bueno al paso 27;
  - probar `CLAUDE_CODE_MAX_OUTPUT_TOKENS`;
  - elegir 1 o 2 documentos de PURE.
- **Pasos 27 y 28:** reparación de catálogos no válidos (cubrirá también lotes sin catálogo, como el caso de LUNA), unión de lotes y vista del catálogo en la web.
- **Métricas de esta prueba:** completarlas cuando termine el trabajo (lotes válidos, reparaciones, tiempo total y tokens por modelo).

---

## 29-09-2026, 13:35 (recuperada del chat)

### Resumen para la bitácora (hito 4: doble modelo, sin árbitro)

**Qué se hizo:**
- **Paso 23 (`4579f3c`): la misma tarea a A y B en paralelo.**
  - Nueva entidad **trabajo** (`Job`), que agrupa dos ejecuciones de la misma entrada: la de la posición A (`SS - GPT-6-SOL`) y la de la posición B (`SS - GPT-6-LUNA`).
  - Qué modelo ocupa cada posición es configuración (`Runner:ModelA` y `Runner:ModelB`, también desde `.env`).
  - Endpoints nuevos: `POST /projects/{id}/jobs`, `GET /projects/{id}/jobs` y `GET /jobs/{id}`.
  - Tests del `JobRunner` con un proveedor falso que usa una barrera. Así se comprueba que A y B arrancan a la vez de verdad, sin depender de tiempos.
- **Paso 24 (`0acdeb1`): vista A/B en la web.**
  - Dos columnas con la consola en vivo (SSE) y el resultado de cada modelo.
  - La lista de trabajos se recarga mientras haya ejecuciones sin terminar.
- **Prueba real contra la pasarela:** la hizo el autor con SOL y LUNA. Los dos terminaron con veredicto `hecho`.
- **Problema detectado en esa prueba:**
  - SOL usó `Bash` e intentó cargar el skill `claude-api`, aunque solo se habían permitido `Read` y `Write`.
  - La causa es que `--allowedTools` solo decide qué herramientas se aprueban sin preguntar; no quita las demás.
- **Corrección (`f52dcf8`):**
  - El runner pasa también `--tools "Read,Write"` (las únicas herramientas que existen en la ejecución) y `--disable-slash-commands` (sin skills).
  - El autor lo verificó: los dos modelos solo usan `Read` y `Write`.
- **Cierre del hito (`aafae23`):** plan marcado y CLAUDE.md actualizado con lo verificado.

**Mediciones (tarea de resumen, mismo documento):**

| Modelo | Antes de la corrección | Después |
|---|---|---|
| SOL | 89.374 tokens de entrada, 5 turnos | 21.406, 3 turnos |
| LUNA | 59.217 tokens de entrada, 3 turnos | 21.409, 3 turnos |

LUNA no usaba herramientas de más y aun así su consumo bajó casi dos tercios. La explicación más probable es que el contexto base de cada turno se reduce al no cargarse el catálogo de herramientas y skills.

**Decisiones tomadas:**
- **Estructura del trabajo:** cada trabajo lanza A y B en paralelo, sin límite de concurrencia. El autor confirma que la pasarela aguanta ejecuciones simultáneas.
- **Reintentos:** cada modelo reintenta por su cuenta; los reintentos de A no afectan a B.
- **Herramientas:** se restringen con `--tools` además de `--allowedTools`, y los skills se desactivan.
- **Por decidir en el hito 5:** los lotes de un mismo modelo van en orden. Tiene sentido revisarlo tras la primera prueba real del catálogo.

**Cambios de criterio:**
- **Herramientas del modelo:** hasta el hito 3 se daba por hecho que `--allowedTools "Read,Write"` bastaba para limitarlas. Tras la prueba real se añaden `--tools` y `--disable-slash-commands`.

**Pendientes al cerrar el hito 4:**
- Volver al proveedor `Fake` en el `.env` después de las pruebas reales (el autor lo hizo).
- El árbitro que compara A y B queda para un hito posterior. Siguen abiertas las decisiones sobre él: qué modelo hace de árbitro, el origen de los embeddings y el umbral de "discrepancia grave".

**Nota:** entre el hito 4 y el 5, el autor añadió el prompt de requisitos v1.2 con un validador más estricto, un ejemplo en inglés y tests de mutaciones del validador (`1548100` y `e4322e7`). Son la base del hito 5.

---

## 30-09-2026, 08:32 (recuperada del chat)

### Resumen para la bitácora (hito 5, pasos 27 y 28 y ajustes tras la primera prueba real)

**Qué se hizo:**
- **Diagnóstico de LUNA:** en cada respuesta agotaba los 32.000 tokens de salida, de los que unos 28.000 eran razonamiento. Su `Write` llegaba cortado y lo repetía hasta agotar los 30 minutos.
- **Tope de salida a 64.000 tokens** con `CLAUDE_CODE_MAX_OUTPUT_TOKENS` (`dbe984c`).
  - El código de Claude Code 2.1.283 confirma que, para modelos que no reconoce, acepta hasta 128.000.
  - El "salida máxima 32000" de `modelUsage` es solo el valor por defecto. La consola muestra ahora los dos valores (`a996032`).
- **Lotes en paralelo, hasta 5 por modelo** (`49fe5d5`).
- **Corte inmediato** de la ejecución cuando una llamada a herramienta llega con JSON incompleto (`516f8c6`).
- **Paso 27, reparación** con los errores del validador (`19067ed`). `VerdictRetryRunner` pasa a llamarse `RetryRunner`, con una política de reintento que decide quien lo usa.
- **Paso 28, unión de lotes, endpoint y vista del catálogo** en la web (`3bf7608`).
- **Tests:** son 289.

**Decisiones tomadas:**
- **Paralelismo:** hasta 5 lotes a la vez por modelo, configurable.
- **Tope de salida por respuesta:** 64.000 tokens. `MaxOutputTokensPerLot` se queda en 20.000 porque el razonamiento también consume salida.
- **Corte del `Write` incompleto:** en lugar de esperar al tiempo máximo.
- **Qué se reintenta:** la reparación usa el prompt original más el anexo, sin acumular anexos. Los avisos, `bloqueada`, los tiempos agotados y los errores de la API no se reintentan.
- **Unión de lotes:**
  - solo entran los lotes `Done`;
  - los fallidos y los que siguen en curso se listan aparte;
  - no se deduplica;
  - el catálogo unido se guarda en `data/jobs/{id}/` cuando terminan todos los lotes del modelo.
- **`FakeProvider`:** escribe catálogos reales, y con `RUNNER_SIMULATE_REPAIR` simula una reparación.

**Cambios de criterio:**
- Los lotes de cada modelo dejan de ejecutarse en orden, como se decidió en el hito 4, y pasan a ir en paralelo.
- La salida máxima pasa de 32.000 (el valor por defecto de Claude Code) a 64.000.

**Pendientes:**
- **Del autor:** probar con `Fake` y con `LiteLlm` (ReservaSalas), anotar las métricas y cerrar el hito 5.
- **Del autor:** confirmar con el proyecto de los 2 Word que la pasarela deja pasar más de 32.000 tokens de salida.
- **Del autor:** elegir 1 o 2 documentos de PURE.
- **Decisión pendiente:** si se guardan los eventos de cada ejecución en disco.
- **Árbitro:** siguen abiertas qué modelo lo hace, el origen de los embeddings y el umbral de "discrepancia grave".

---

## 30-09-2026, 08:39 (recuperada del chat)

### Añadido a la bitácora: cierre del hito 5

**Qué se hizo:**
- **Prueba real con `LiteLlm`:** subiendo el `DOC-01.txt` de ReservaSalas, A (SOL) y B (LUNA) generan catálogos válidos, visibles en la web.
- **Cierre:** el hito 5 queda completado (`ca4ec39`).
- **Incidencia de configuración:** la API no arrancaba (HTTP 502) porque el `.env` tenía `RUNNER_PROVIDER=#LiteLlm`. En un `.env`, un `#` pegado al valor forma parte del valor. La API rechazó el proveedor desconocido al arrancar, como estaba previsto.

**Métricas:** las de la tabla anterior. Ninguno de los dos necesitó reparación y ambos tardaron 2 turnos.

**Observaciones:**
- **Los dos catálogos coinciden en estructura y difieren solo en matices de redacción.** Es un primer indicio de que el árbitro tendrá sobre todo discrepancias leves con este tipo de documento.
- **LUNA gasta más salida para el mismo resultado:** 8.115 tokens frente a 5.591, casi un 50 % más, probablemente por razonar más.
- **El nombre del sistema** se copia tal cual de la configuración del proyecto: una errata en ella llega a todos los requisitos.

**Pendientes:**
- **Pasarela:** verificar una respuesta de más de 32.000 tokens (proyecto de los 2 Word).
- **Eventos:** decidir si se guardan en disco.
- **PURE:** elegir 1 o 2 documentos.
- **Árbitro:** decisiones abiertas para el hito siguiente (modelo árbitro, embeddings y umbral de discrepancia grave).

---

## 30-09-2026, 13:53 (reconstruida)

**Resumen para la bitácora (30-09-2026, tarde): primera prueba con un documento grande**

> Reconstruida a partir de la conversación (no hubo un resumen con ese título) y del commit `a9d99b9`.

- **Qué se hizo:**
  - Prueba del catálogo v1.2 con un documento técnico interno grande (Markdown, 608 fragmentos, 22 lotes), con 5 lotes por modelo a la vez.
  - Primeras reparaciones reales, todas resueltas en el segundo intento: LUNA, lote 1, cita no literal (C6); SOL, lote 3, recuentos del veredicto; SOL, lote 5, término vago (C5).
  - **Verificación pendiente cerrada:** el lote 2 de SOL terminó `Done` con 41.880 tokens de salida, así que la pasarela deja pasar más de 32.000. Anotado en CLAUDE.md (`a9d99b9`).
- **Hallazgos:**
  - Con 6 de 22 lotes, SOL llevaba ya 405 requisitos y 72 preguntas, válidos y con métricas al 100 %: el catálogo apuntaba a unos 1.500 requisitos por modelo.
  - Causas del exceso: detalles de diseño e implementación tratados como requisitos, detalles visuales, parejas de la regla G4, repeticiones entre lotes y una regla G2 muy estricta.
  - La web mostraba «0 de 22» por un desfase de la recarga, no por un error.
- **Avisos:**
  - El documento era interno y real: Claude recomendó no citar su contenido en la memoria y usar solo cifras agregadas (más tarde, el 09-10, el autor autorizó el uso del «documento B» con la misma condición).
  - Si el portátil pierde la conexión con la pasarela, los lotes pendientes fallan y no hay forma de reanudar un trabajo (se propuso un botón de «reintentar lotes fallidos»).
- **Pendientes:** analizar el resultado completo y decidir cambios en el prompt.

---

## 01-10-2026, 09:48 (reconstruida)

**Resumen para la bitácora (01-10-2026): análisis de la v1.2 y especificación de la v1.3**

> Reconstruida a partir de la conversación (no hubo un resumen con ese título) y del commit `b0fd4f4`.

- **Qué se hizo:**
  - **Análisis del documento grande con la v1.2** (cifras agregadas):
    - SOL: 22 de 22 lotes, 1.133 requisitos, 271 preguntas, 13 lotes reparados, 2,36 M de entrada y 0,79 M de salida, 14 minutos.
    - LUNA: 20 de 22 lotes (dos fallaron tras dos reparaciones), 862 requisitos, 154 preguntas, 17 lotes reparados, 2,86 M y 1,28 M, 22 minutos.
    - El 53 % (SOL) y el 54 % (LUNA) de los requisitos salían de secciones que no son especificación: diseño técnico y notas sobre el proyecto.
    - El 46 % de la salida de SOL y el 72 % de la de LUNA se gastó en intentos que acabaron fallando.
    - De las 271 preguntas de SOL, 108 eran del tipo «¿qué pasa si falla?».
  - **Especificación del hito 6, catálogo v1.3** (`docs/hito-6-catalogo-v1.3.md`, `b0fd4f4`), con el plan (pasos 29 a 34) y CLAUDE.md al día.
- **Decisiones del autor:**
  - **Independencia de A y B:** el prompt no menciona al otro modelo ni al árbitro; cada uno construye su catálogo como si fuera el único, y el árbitro se diseña en consecuencia (emparejamiento de varios a varios).
  - Dejar de generar los requisitos que no deberían existir.
  - Menos reparaciones, porque tienen un coste económico.
  - Ids por tipo de requisito: `RA`, `RT`, `RF`, `RI`, `RNF`.
  - La prioridad (P0–P3) se ignora de momento.
  - Deduplicación por modelo tras unir los lotes, antes del árbitro.
  - Menos preguntas abiertas.
  - Mantener EARS y MASTeR por encima de todo.
- **Decisiones de Claude en la especificación (revisables):** un requisito por capacidad con criterios de aceptación; descartes `design_detail` y `project_note`; índice del documento en cada lote; normalizador de la plataforma para lo mecánico; rechazo por requisito con aceptación parcial del lote (hasta un 20 %); una reparación como máximo; salida más corta y prompt a la mitad; como mucho una pregunta «¿qué pasa si falla?» por proceso o pantalla.
- **Cambio de criterio:** se abandona el principio de la v1.2 de que «ambos modelos corten igual».
- **Pendientes:** revisión de la especificación por el autor; quién redacta el prompt v1.3; una carpeta `privado/` para el documento interno.

---

## 02-10-2026, 11:59 (recuperada del chat)

### Resumen para la bitácora (hito 6, pasos 29 y 30)

**Qué se hizo:**
- **Paso 29:** el autor aprobó la especificación del catálogo v1.3 con sus cambios del 2-10-2026. Son estos:
  - cobertura primero;
  - inventario de funcionalidades;
  - criterios etiquetados;
  - errores de la fuente como criterios `[ERROR]`;
  - C19–C22, con C20 como motivo de reparación;
  - regla U7;
  - `RNF` en las ramas D3–D5;
  - retirada de C4.

  CLAUDE.md lo recoge (`841acc3`).
- **Paso 30 (`81d9024`): referencia en Python de la v1.3.**
  - **Prompt y anexo:** los del autor.
  - **Esquema 1.3:** inventario, ids por tipo, criterios y descartes por sección.
  - **Normalizador:** renumeración, vínculos, slots, etiquetas y citas tolerantes, con el fragmento corregido si la cita está literal en otro.
  - **Validador por niveles:** error del lote, requisito o pregunta rechazados, y aviso; con aceptación parcial (reparación si se rechaza más del 20 % o hay C20) y C19–C22.
  - **Fragmentador:** índice del documento.
  - **Ejemplos:** los dos, reescritos en 1.3.
  - **Pruebas:** 60 casos de mutación; 16 de 16 y 64 de 64 en verde.
- **Ejemplos más pequeños:** ReservaSalas pasa de 13 a 9 requisitos y LibraryLoan de 8 a 6, con la misma cobertura de fragmentos.

**Decisiones tomadas:**
- Los ficheros v1.3 llevan versión en el nombre y los v1.2 se mantienen hasta el paso 31.
- C10 cuenta lo tratado por el modelo, también lo rechazado; la cobertura mide solo lo aceptado.
- Los mensajes llevan el id del modelo, para que coincida con lo que ve en la reparación.
- Los elementos que no son requisitos ni preguntas y no cumplen el esquema se ignoran con aviso.
- C22 reconoce también el verbo paraguas detrás de "permitir a <actor>".

**Cambios de criterio:**
- Los errores de la fuente pasan de requisitos `unwanted_behaviour` a criterios `[ERROR]`.
- C3, C4 y C18 desaparecen; C14 y C13 pasan de errores a avisos.
- Un error en un requisito ya no repara el lote entero: se rechaza solo ese requisito.
- Máximo una reparación (antes, dos).

**Pendientes:**
- **Decidir** si se comprueba el límite de 200 caracteres de los criterios, y con qué código.
- **Desbloquear `FakeClaude.exe`** en el portátil (27 tests de C# no se pueden ejecutar).
- **Paso 31:** port a C# del esquema, el normalizador, el validador, el índice y la aceptación parcial; regeneración de las fixtures desde Python 1.3; retirada de los ficheros v1.2.

---

## 02-10-2026, 12:45 (recuperada del chat)

### Resumen para la bitácora (hito 6, paso 31)

**Qué se hizo (`80f8689`):**
- Port a C# del catálogo v1.3: normalizador, validador por niveles, C19–C22, render, índice en el prompt, revisión con aceptación parcial y una reparación configurable, unión por tipo y `FakeCatalog` 1.3.
- Paridad exacta con Python en 61 casos, comparando el resultado completo, no solo los códigos.
- Retirada de los ficheros v1.2.
- 339 tests en C#, y 16 y 65 en Python, todos en verde.

**Decisiones tomadas:**
- El catálogo aceptado de cada intento se guarda aparte y es el que se une.
- La unión usa el último intento `Done` de cada lote.
- Un catálogo válido deja el intento `Done`, aunque pida reparación o falle la línea de veredicto.
- `Catalog:MaxRepairs` vale 1.
- El esquema se valida elemento a elemento.
- Una etiqueta de criterio exige corchetes o dos puntos (también en la referencia en Python).

**Cambios de criterio:**
- En la tarea de catálogo ya no se reintenta solo por la línea de veredicto (el hito 3 lo reintentaba).
- Máximo una reparación por lote (antes, dos).
- La unión renumera por tipo (antes, `REQ-` para todos).
- El intento que cuenta en un lote es el último `Done`, no el último.

**Pendientes:**
- **Paso 32:** deduplicación por modelo.
- **Paso 33:** web (selección de secciones; criterios, inventario, rechazados y correcciones; resumen de la tabla coherente con la decisión 2).
- **Paso 34:** medición v1.2 frente a v1.3.
- **Comprobar la imagen de Docker,** con Docker Desktop arrancado.
- **Que el autor revise las cuatro decisiones de este paso.**

---

## 02-10-2026, 13:29 (reconstruida)

**Resumen para la bitácora (02-10-2026, tarde): historial del prompt y resultados de la v1.3**

> Reconstruida a partir de la conversación y de los commits `ddfc385` y `35858a2` (no hubo un resumen con ese título después del paso 31).

- **Qué se hizo:**
  - **`docs/evolucion-prompt-requisitos.md`** (`ddfc385`): una sección por versión del prompt de requisitos con *Qué hace*, *Resultados* y *Qué hay que mejorar*, su tabla resumen y cómo se mide. Pensado como material para la memoria del TFG.
  - **Regla nueva en CLAUDE.md:** cada cambio del prompt (texto, anexo, esquema o validador) o cada medición con modelos actualiza ese documento en el mismo commit; de los documentos internos, solo cifras agregadas y anonimizadas.
  - **Resultados de la v1.3 con el documento grande** (`35858a2`), frente a la v1.2:
    - requisitos: SOL de 1.133 a 456 (−60 %) y LUNA de 862 a 284 (−67 %, sobre 18 lotes);
    - requisitos con detalles de implementación: del 33 % al 9 % (SOL) y del 30 % al 2 % (LUNA);
    - lotes reparados: de 13 a 4 (SOL) y de 17 a 8 (LUNA); salida perdida en intentos fallidos: del 46 % al 3 % y del 72 % al 10 %;
    - tokens: SOL 1,06 M / 0,47 M y LUNA 1,78 M / 0,90 M;
    - LUNA perdió 4 lotes: tres por inactividad de la pasarela (15 minutos sin salida) y uno por agotar los turnos;
    - parejas A–B por similitud de palabras: de 407 a 133, esperado al dejar de forzar que corten igual.
- **Precauciones de método acordadas para la memoria:** repetir cada configuración 2 o 3 veces, cambiar una cosa cada vez cuando se quiera atribuir una mejora y usar documentos públicos como evidencia principal.
- **Pendientes:** el catálogo sigue siendo demasiado grande para revisarlo; se plantean cambios para una v1.4.

---

## 05-10-2026, 09:46 (recuperada del chat)

### Resumen para la bitácora (05-10-2026)

**Qué se hizo**
- **Prompt de requisitos v1.4 integrado** (`3b3dda5`).
  - La plataforma monta `req-1.4` con el esquema 1.3.
  - Se retiran del repositorio el prompt y el anexo v1.3 (quedan en el historial de git).
  - El texto del prompt y del anexo es el del autor, sin cambios.
  - Nueva sección v1.4 en `docs/evolucion-prompt-requisitos.md`; los resultados quedan pendientes.
- **Normalizador** (`5794b33`).
  - Quita la palabra clave del principio de `condition`, `trigger`, `states` y `feature` y lo anota como `FIX`. Es la red de seguridad de la regla R-h; ya no sale «SI si…».
  - Hecho en Python y en C#, con 2 casos de prueba nuevos.
- **Validador** (`2dbf618`).
  - Quita el descarte entero de un fragmento citado, con `FIX`.
  - Una sección descartada que tiene fragmentos citados se sustituye por descartes enteros de sus fragmentos no citados.
  - Hecho en Python y en C#; los fixtures de paridad pasan de 61 a 64.
- **Runner** (`0472720`): un lote perdido por inactividad de la pasarela (`HeartbeatLost`) se repite una vez con el mismo prompt.

**Decisiones**
- Desaparece el aviso C17. Lo que antes contaba se mide ahora con los `FIX` de `DISCARDED[i]` y `SECTION[i]`.
- La repetición por inactividad no cuenta como reparación y no cambia la numeración del anexo.

**Cambios de criterio**
- Antes, ningún tiempo agotado se reintentaba (paso 27). Ahora `HeartbeatLost` se repite una vez por tarea; `TimedOut` sigue sin reintentarse.
- El aviso C17 de la v1.3 pasa a ser una corrección automática.

**Incidencias**
- Windows bloquea ("Acceso denegado") el `FakeClaude.exe` recién compilado durante unos minutos, así que fallan los 28 tests que lo lanzan.
- El commit 4 se hizo sin poder ejecutar esos tests, y queda anotado en su mensaje.

**Pendientes**
- Ejecutar los 28 tests del runner cuando se libere el ejecutable.
- Medir la v1.4 con el documento interno, ReservaSalas y uno o dos de PURE, y rellenar sus resultados.
- En la próxima versión del prompt, quitar la mención a C17 del §9.
- Pasos 32 (deduplicación por modelo), 33 (selección de secciones en la web) y 34 (medición).
- Decidir si se comprueban los 200 caracteres de cada criterio y si C20 debe seguir provocando reparación.

---

## 05-10-2026, 10:30 (recuperada del chat)

### Resumen para la bitácora (05-10-2026, segunda parte)

**Qué se hizo**
- Medición de la v1.4 en el documento grande:
  - SOL: 255 requisitos y 118 preguntas, con los 22 lotes;
  - LUNA: 214 requisitos y 86 preguntas, con 20 lotes de 22.
- Análisis de por qué no baja más.
- Propuesta del catálogo v2 y replanificación (hito 7).

**Decisiones**
- Se pasa a un proceso de arriba abajo: inventario global de funcionalidades y después requisitos por funcionalidad, cada una en un solo lote.
- Objetivo por modelo para un documento como el grande: 70–100 requisitos y 15–25 preguntas.
- Las preguntas «¿qué pasa si falla?» las lista la plataforma.
- Los prompts v2 los redacta el autor.

**Cambios de criterio**
- La cobertura se mide por funcionalidad, no por fragmento (sustituye al C10 de la v1.3 cuando se implemente).
- Los lotes dejan de ser secciones del documento y pasan a ser grupos de funcionalidades (sustituye la parte de lotes de D-24).
- Los pasos 32–34 del hito 6 (deduplicación, selección de secciones y medición) pasan al hito 7. La deduplicación deja de hacer falta.

**Hallazgos**
- Los duplicados (hasta 6–7 por operación) y la multiplicación de preguntas vienen del proceso por lotes, no del prompt.
- LUNA pierde lotes en parte por la plataforma: un catálogo escrito con veredicto `bloqueada` no se valida.
- El "sin actividad" de la v1.3 puede deberse a razonamientos largos de LUNA y no a la pasarela; está sin comprobar.
- Windows Defender for Endpoint bloquea `FakeClaude.exe` tras cada compilación.

**Pendientes**
- Prompts v2 del autor.
- Informe de métricas automático.
- Diagnóstico de LUNA.
- Decidir la corrección de `bloqueada`.
- Pedir la exclusión de Defender.
- Confirmar los 28 tests del runner.

---

## 05-10-2026, 10:31 (recuperada del chat)

### Bitácora del TFG: 05-10-2026

#### Qué se hizo

**1. Integración del prompt de requisitos v1.4** (`3b3dda5`)
- La plataforma monta `req-1.4` con el esquema 1.3, sin cambiar el texto que redactó el autor.
- Se retiran del repositorio el prompt y el anexo v1.3; quedan en el historial de git.

**2. Tres cambios de la plataforma que acompañan a la v1.4.** Los dos primeros se hicieron a la vez en el validador de referencia en Python y en su port en C#, y la paridad entre ambos pasó de 61 a 64 casos.
- **Normalizador** (`5794b33`): quita la palabra clave del principio de `condition`, `trigger`, `states` y `feature`, y lo anota como `FIX`. Ya no sale «SI si…».
- **Validador** (`2dbf618`): ya no avisa con C17. Quita el descarte entero de un fragmento que se cita (`FIX`). Si se descartó entera una sección con fragmentos citados, la sustituye por descartes de los fragmentos no citados, con el motivo de la sección.
- **Runner** (`0472720`): un lote que termina en `HeartbeatLost` se repite una vez con el mismo prompt. No cuenta como reparación ni cambia la numeración del anexo.

**3. Medición de la v1.4 con el documento técnico interno** (608 fragmentos, 22 lotes). Algunas cifras se contaron a mano y son aproximadas.

| | SOL v1.3 | SOL v1.4 | LUNA v1.3 | LUNA v1.4 |
|---|---|---|---|---|
| Lotes en el catálogo | 22/22 | 22/22 | 18/22 | 20/22 |
| Requisitos | 456 | 255 | 284 | 214 |
| Preguntas | — | 118 | — | 86 |
| Preguntas «¿qué pasa si falla?» | 37 | ~55 | 77 | ~43 |
| De secciones técnicas | 38 % | ~23 % | 17 % | ~23 % |
| «SI si» | sí | no | sí | no |

- Las citas literales y la fidelidad de cifras siguen al 100 %.
- Las correcciones nuevas funcionan: la de secciones descartadas actuó 4 veces en SOL y 2 en LUNA.

**4. Análisis y replanteamiento.**
- Propuesta del catálogo v2 en `docs/propuesta-catalogo-v2.md`.
- Resultados de la v1.4 registrados en `docs/evolucion-prompt-requisitos.md`.
- Cierre del hito 6 y nuevo hito 7 en el plan.
- Todo ello en el commit `1c57701`.

#### Decisiones tomadas

- **Proceso de arriba abajo (catálogo v2).**
  - Fase 1: inventario global de funcionalidades con el documento entero (30–50 funcionalidades).
  - Fase 2: 1–3 requisitos por funcionalidad, con cada funcionalidad escrita en un solo lote y el detalle en los criterios de aceptación.
- **Objetivo por modelo** para un documento como el grande: **70–100 requisitos y 15–25 preguntas**.
- **"Completo"** significa que ninguna funcionalidad se queda sin requisito.
- **Preguntas solo bloqueantes**, como mucho una por funcionalidad. Las de «¿qué pasa si falla?» las lista la plataforma, no el modelo.
- **Esquemas v2:** dos, uno por fase, sin `self_check`.
- Los prompts v2 los redacta el autor en el proyecto de Claude.
- La v1.4 queda como prompt vigente hasta que exista la v2. No se sigue iterando el prompt por lotes.

#### Cambios de criterio (sin borrar los anteriores)

- **Reintentos:** antes ningún tiempo agotado se reintentaba (paso 27). Ahora `HeartbeatLost` se repite una vez por tarea; `TimedOut` sigue sin reintentarse.
- **Aviso C17 de la v1.3:** pasa a ser una corrección automática (`FIX`).
- **Cobertura:** se medirá por funcionalidad y no por fragmento. Sustituirá al C10 de la v1.3 cuando se implemente la v2.
- **Lotes:** dejan de ser secciones del documento y pasan a ser grupos de funcionalidades. Sustituye la parte de lotes de D-24.
- **Pasos 32–34 del hito 6** (deduplicación, selección de secciones y medición): pasan al hito 7. La deduplicación deja de hacer falta, porque cada funcionalidad está en un solo lote.

#### Hallazgos

- **Volumen:** los duplicados (una misma operación hasta 6–7 veces por modelo) y la multiplicación de preguntas vienen del proceso por lotes, no del prompt. Un lote no puede evitar repetir lo que hacen otros lotes que no ve.
- **Reglas de la v1.4:**
  - la de observabilidad tuvo un efecto parcial en SOL y nulo en LUNA;
  - la regla N4 (las preguntas de errores, por funcionalidad) tuvo efectos opuestos en cada modelo;
  - LUNA sí aplica requisito más pregunta de contradicción cuando lo especificado y lo construido difieren.
- **Lotes perdidos de LUNA:**
  - un catálogo escrito con veredicto `bloqueada` no se valida y se pierde entero;
  - el "sin actividad" de la v1.3 puede deberse a razonamientos largos de LUNA y no a la pasarela, porque los lotes empiezan de 5 en 5 y llegan juntos a los 15 minutos. Está sin comprobar.
- **LUNA tarda más:** razona más (hasta 28.000 de 32.000 tokens en el hito 5), reescribe el catálogo (8 de 27 intentos en la v1.3) y es más estricta consigo misma.
- **Entorno:** Microsoft Defender for Endpoint (corporativo) bloquea `FakeClaude.exe` durante un tiempo después de cada compilación. Por eso fallan 28 tests del runner con "Acceso denegado". El commit `0472720` se hizo sin poder ejecutarlos, y queda anotado en su mensaje.

#### Pendientes

- **Autor:** redactar los prompts v2 (inventario y requisitos), los esquemas v2 y los ejemplos de ReservaSalas (paso 35).
- **Informe de métricas automático** de un trabajo (paso 36).
- **Diagnóstico de LUNA** con los datos de las ejecuciones: duración, silencios, tokens, reescrituras y motivo de cada lote perdido.
- **Decidir la corrección de `bloqueada`:** validar el catálogo cuando el modelo se declara bloqueado. Cambia el criterio del paso 31.
- **Pedir a quien gestiona el equipo** una exclusión de Defender para el repositorio, y confirmar los 28 tests del runner.
- **Prompt v1.4:** en la próxima versión, quitar la mención a C17 del §9.
- **Decisiones abiertas que siguen igual:**
  - origen de los embeddings;
  - jerarquía del backlog;
  - qué modelo hace de árbitro;
  - umbral de "discrepancia grave";
  - cómo comparará el árbitro los inventarios de la fase 1.

---

## 05-10-2026, 14:00 (recuperada del chat)

### Resumen para la bitácora (05-10-2026, tercera parte)

**Qué se hizo:** la validación completa del catálogo v2, con la referencia en Python y el port en C# a la vez.
- **Validador del inventario:** SCHEMA, IDS, C10 con umbral 0, C6, exclusividad (`FIX`), REP, KIND, VERDICT y renumeración de `CAP-` y `QI-`.
- **Validador de requisitos v2:** C20 por kind, C21 para todos los tipos, C23, C24, C25, objeciones, referencias `QI-` e informe de funcionalidades sin `[ERROR]`. Desaparecen C10 y SELF_CHECK.
- **Unión v2:** preguntas `QI-` y `Q-` en una sola lista, fusión de las idénticas, orden por tipo y enlaces completados en los dos sentidos.
- **Refactor previo en C#:** `RequirementChecks`, compartido por la v1.3 y la v2.
- **Tests:** 101 mutaciones nuevas con paridad Python/C#. La suite pasa de 349 a 564 tests.

**Decisiones:**
- La v1.3 (la de la plataforma) y la v2 conviven hasta el paso 38.
- REP por nombres: Jaccard de palabras ≥ 0,75, sin artículos ni preposiciones.
- Toda pregunta final lleva `related_capabilities` y `related_requirements`.
- La unión, solo en C#.
- Se generan los ejemplos enriquecidos v2.

**Cambios de criterio:**
- **C10:** pasa de la fase 2 a la fase 1, con umbral 0 en lugar del 10 %.
- **C20:** cuenta por kind y no solo con `RF`/`RI`.
- **C21:** vale para todos los tipos.
- **Autoverificación:** desaparece.
- **Preguntas «¿qué pasa si falla?»:** pasan a ser una lista de la plataforma.

**Pendientes:**
- Paso 38: ejecución en dos fases, `LotPlanner`, `PromptBuilder` y web.
- Informe de métricas automático.
- Calibrar REP.
- Test de tiempos del runner que falla de vez en cuando.
- Exclusión de Defender.
- Decisión sobre `bloqueada` con catálogo válido.

---

## 08-10-2026, 10:29 (reconstruida)

**Resumen para la bitácora (08-10-2026, mañana): planificación de la iteración v0**

> Reconstruida a partir del plan, de CLAUDE.md y de los commits `444c1c9` y `91c6a52`. La planificación se hizo fuera de esta conversación (el autor la trajo ya hecha).

- **Qué se hizo:**
  - **Pregunta del autor sobre la suscripción:** Claude confirmó en el código que la plataforma no usa ninguna cuenta ni suscripción de Claude. Claude Code es solo el programa cliente; los modelos son los de la empresa a través de la pasarela LiteLLM (`ANTHROPIC_BASE_URL` y `ANTHROPIC_AUTH_TOKEN`), con un entorno construido de cero y un `CLAUDE_CONFIG_DIR` vacío por ejecución.
  - **Planificación de la iteración v0** (`444c1c9`): hitos 8 a 13, el flujo completo con prompts básicos (proyecto → archivos → rondas de preguntas → catálogo → validación → backlog → validación → mockup). Tiene prioridad sobre el hito 7, que queda aplazado.
  - **Paso 41, prompts v0** (`91c6a52`): prompts, esquemas y ejemplo en `prompts/v0/`, con `validar_v0.py` como referencia del validador.
- **Decisiones del autor** (tabla de decisiones de la v0 en el plan):
  - prompts muy básicos en todas las fases; la calidad se trabaja después;
  - árbitro solo con LLM (los embeddings, más adelante), `SS - GPT-6-SOL`, con las propuestas anónimas en orden aleatorio;
  - sin umbral numérico de discrepancia: el árbitro marca `discrepancia` y el usuario la revisa al validar;
  - backlog: épica → historia → criterios de aceptación en Gherkin → tarea, sin nivel feature;
  - mockup con Claude Code, Sonnet 5.5 y el token de la suscripción del autor, solo para su uso;
  - validación del catálogo y del backlog por el usuario; las fases siguientes solo ven la versión validada;
  - el catálogo exige al menos una ronda terminada y ninguna pregunta pendiente;
  - sin lotes: toda la documentación en una llamada.
- **Cambios de criterio:**
  - Se sustituye «No existe proveedor de suscripción personal ni debe crearse»: se admite solo para el mockup.
  - Se cierra la jerarquía del backlog (sin feature) y el modelo del árbitro.
  - El hito 7 (catálogo v2) queda aplazado.

---

## 08-10-2026, 10:54 (recuperada del chat)

### Resumen para la bitácora (08-10-2026)

**Qué se hizo:** el hito 8 completo, la base común del flujo v0.
- **Paso 42:** tarea de fase genérica.
- **Paso 43:** A ‖ B → árbitro.
- **Paso 44:** estado del flujo.
- **Paso 45:** página por pasos y pestaña «Ejecuciones».

**Decisiones:**
- Paridad Python/C# del validador v0 con mutaciones exportadas (opción a).
- Si el árbitro falla, el trabajo falla.
- El endpoint de rondas de preguntas se adelanta del paso 46.
- Estado `Skipped` para el árbitro que no se llama.

**Errores encontrados y corregidos:** los marcadores con cifras (`{{PROPUESTA_1}}`) no se habrían rellenado nunca en los árbitros.

**Pendientes:**
- Comprobar el hito 8 con Docker y `Fake`.
- Hito 9: tabla `Questions`, responder y descartar, y prueba real.
- El test de tiempos del runner que falla de vez en cuando.

---

## 09-10-2026, 08:49 (recuperada del chat)

### Resumen para la bitácora (09-10-2026)

**Qué se hizo:**
- Pasos 50 a 52 (catálogo v0, entregables y su edición en la web) y 54 a 56 (backlog v0, su entregable y su edición en la web).
- Arreglo del test de tiempos del runner.
- Corrección del proxy de `/questions` (el 405 al guardar respuestas).

**Decisiones:**
- Los ids se renumeran al guardar.
- La marca de desactualizado solo se quita al volver a generar.
- El backlog se comprueba contra el catálogo de su trabajo.
- A la segunda ronda se le pasan también las preguntas pendientes.

**Cambios de criterio:** ninguno respecto a lo planificado.

**Pendientes:**
- Pruebas reales 49, 53 y 57, y sus resultados en la sección v0.
- Hito 12 (mockup).
- Decidir si el prompt de preguntas debe mencionar el estado «pendiente».

---

## 09-10-2026, 09:16 (recuperada del chat)

**Resumen para la bitácora (09-10-2026)**

- **Qué se hizo:**
  - Hitos 9, 10 y 11 completos salvo sus pruebas reales (pasos 46–48, 50–52 y 54–56): preguntas con sus acciones; catálogo y backlog v0 como entregables que se editan, se validan y se reabren en la web.
  - Correcciones:
    - columna `Slot` ampliada (el error 500 al lanzar rondas);
    - proxy de `/questions` (el error 405 al guardar una respuesta);
    - test de tiempos inestable.
  - Sugerencias de respuesta con IA (paso 49b).
- **Decisiones:**
  - **Tuyas:** las sugerencias las da un solo modelo, sin árbitro; no se guarda nada sin confirmación del usuario; queda rastro del origen de cada respuesta (`usuario`, `ia`, `ia-editada`).
  - **Mías, pendientes de tu visto bueno:**
    - SOL como modelo de las sugerencias, configurable;
    - las sugerencias no son un paso del flujo;
    - una petición de sugerencias a la vez por proyecto;
    - las preguntas pendientes también se pasan como «previas» en las rondas siguientes.
- **Cambios de criterio:** ninguno sobre decisiones anteriores. Las sugerencias son una ampliación del flujo v0, recogida en CLAUDE.md y en la tabla de decisiones del plan.
- **Pendientes:**
  - Pruebas reales 49, 53 y 57 con LiteLlm, con sus resultados en la sección v0 de `docs/evolucion-prompt-requisitos.md`.
  - Revisar el prompt de sugerencias.
  - Una prueba real de las sugerencias.
  - Hito 12 (mockup).

---

## 09-10-2026, 09:28 (recuperada del chat)

**Resumen para la bitácora (09-10-2026, continuación)**
- **Qué se hizo:**
  - Primera ejecución completa con modelos reales sobre ReservaSalas: preguntas, sugerencias, catálogo y backlog.
  - Resultados registrados en `docs/evolucion-prompt-requisitos.md`; paso 57 cerrado.
- **Hallazgos:**
  - Aceptar sin revisar las suposiciones de la IA casi duplica el catálogo (de 13 a 25 requisitos) y mete funcionalidad y cifras que el documento no tiene.
  - En el documento pequeño el árbitro no aportó nada medible.
- **Decisiones tomadas:** ninguna nueva.
- **Cambios de criterio:** ninguno.
- **Pendientes:**
  - Las dos decisiones de arriba (prompt de sugerencias y origen `ia` en el catálogo).
  - Segunda ronda de preguntas (paso 49).
  - Editar el catálogo (paso 53).
  - Hito 12 (mockup).

---

## 09-10-2026, 09:54 (recuperada del chat)

**Resumen para la bitácora (09-10-2026, continuación)**
- **Qué se hizo:** los pasos 59, 60 y 61 del hito 12.
- **Decisiones (mías, pendientes de tu visto bueno):**
  - La suscripción solo se admite en el rol del mockup, y la API se niega a arrancar si se configura para otro rol.
  - El mockup no se edita ni se valida.
  - El `.html` se sirve con una cabecera de seguridad (CSP) que lo aísla aunque se abra fuera del iframe.
  - En la reparación, el `.html` anterior solo se devuelve al modelo si ocupa menos de 200.000 caracteres.
  - A Claude Code no se le fija la ventana de contexto de Sonnet, porque ya la conoce.
- **Cambios de criterio:** ninguno nuevo. Se aplica la sustitución del 08-10-2026, que permite el proveedor de suscripción solo para el mockup.
- **Pendientes:**
  - Pasos 58 y 62, que haces tú.
  - Segunda ronda de preguntas (paso 49) y editar el catálogo (paso 53).
  - Hito 13.
  - Las dos decisiones abiertas de la sesión anterior: el prompt de sugerencias y el origen `ia` de las respuestas en el catálogo.

---

## 09-10-2026, 11:15 (recuperada del chat)

**Resumen para la bitácora (09-10-2026, continuación)**
- **Qué se hizo:**
  - Corrección del presupuesto de entrada: los archivos de `input/` se contaban dos veces.
  - Hito 12b, lectura por partes (pasos 68–70), y prompts v0.1.
- **Decisiones (autor, sobre la propuesta del team leader):**
  - lectura por partes en todas las fases;
  - a archivo solo lo grande;
  - un fragmento por línea, con continuación de las líneas largas;
  - comprobación de lectura completa con reparación;
  - compactación permitida, con aviso;
  - sin rechazo de la documentación por el presupuesto de 80.000; aviso a partir de 80.000 y tope de 300.000 configurable;
  - 30 turnos por run;
  - sin modo «todo en el prompt» configurable;
  - los prompts los redacto yo y los revisas tú.
- **Cambio de criterio:** «Sin lotes en v0: toda la documentación en una llamada; si no cabe, error» queda sustituida. Sigue sin haber lotes, pero el modelo lee la documentación por partes desde `input/`. La decisión anterior se conserva marcada como sustituida.
- **Pendientes:**
  - revisar los prompts v0.1;
  - pasos 67 y 71 (medida y comparación);
  - paso 62 (prueba real del mockup);
  - pasos 49 y 53;
  - hito 13;
  - las dos decisiones abiertas sobre las sugerencias de respuesta.

---

## 13-10-2026, 12:35 (recuperada del chat)

**Resumen para la bitácora (13-10-2026)**
- **Qué se hizo:**
  - Prompts v0.2 y v0.3, medidos con el documento B: llamadas exactas a `Read` e ids con el número de su propuesta para el árbitro. Los tres árbitros aciertan ya a la primera.
  - Límites del mockup: 30 minutos sin salida y 45 en total.
  - Prompts v0.4: el mockup se escribe por partes (una base y un archivo por épica) que la plataforma junta. Una reparación conserva las partes ya escritas.
  - La consola ya no muestra las líneas `thinking_tokens`.
  - Corregido el aviso falso `HU-EXTRA`.
  - Flujo completo con el documento B (proyecto 27): 35 preguntas, 178 requisitos, 53 historias y mockup generado.
- **Decisiones del autor:**
  - autorización para usar el documento B (interno) en el desarrollo; en la documentación aparece anonimizado;
  - `offset` y `limit` exactos en el plan de lectura;
  - ids con prefijo para el árbitro (sin tocar el orden de lectura);
  - no elegir entre «todo en el prompt» y lectura por partes según el tamaño, de momento;
  - límites del mockup a 30/45 minutos;
  - mockup por partes;
  - ocultar las líneas `thinking_tokens`;
  - dejar el mockup como está por ahora.
- **Cambios de criterio:** el mockup ya no se escribe en un solo `Write`: es una base más un archivo por épica (v0.4). La decisión anterior se conserva marcada como ampliada.
- **Hallazgos:**
  - Leer por partes cuesta un 50 % más con documentos que caben enteros.
  - Leer las propuestas desde archivos hacía que el árbitro mezclara los ids, hasta añadir los prefijos.
  - Aceptar todas las sugerencias de la IA casi duplica el catálogo (178 requisitos frente a 100).
  - El árbitro es el run más caro en catálogo y backlog (hasta 563.000 tokens de entrada).
  - El mockup cuesta mucho con la suscripción: el 43 % del límite de 5 horas.
- **Pendientes:**
  - mejorar el mockup (vistas más sencillas o un run por épica);
  - comprobar el `.html` sin conexión;
  - ocultar las líneas `status` de la consola;
  - hito 13;
  - las decisiones abiertas sobre las sugerencias de respuesta (prompt más conservador y marcar el origen `ia` en el catálogo);
  - pasos 49 (segunda ronda) y 53 (editar el catálogo).

---

## 13-10-2026, 12:59 (recuperada del chat)

**Resumen para la bitácora (13-10-2026, continuación)**
- **Qué se hizo:**
  - Hito 14, interfaz limpia y organizada (pasos 72–76), un commit por paso más uno de diseño, uno de estilo para la vista experimental y uno con la skill `frontend-design`.
  - Añadidas `lucide-react` y las fuentes de `@fontsource`.
- **Decisiones del autor:**
  - barra lateral, un paso cada vez con barra de pasos, actividad dentro de cada paso más la vista técnica aparte, URLs por proyecto y paso, iconos con `lucide-react` y modo oscuro;
  - plan de diseño (paleta, tipografías y marca de procedencia), aceptado con la idea de ajustarlo después;
  - la skill `frontend-design` se guarda en el repositorio (`.agents/` y `skills-lock.json`).
- **Cambios de criterio:** ninguno sobre decisiones anteriores; la interfaz se reorganiza sin cambiar el flujo ni la API.
- **Pendientes:**
  - revisar la interfaz en el navegador y ajustar el diseño;
  - mejorar el mockup (vistas más sencillas o un run por épica);
  - ocultar las líneas `status` de la consola;
  - hito 13;
  - las decisiones abiertas sobre las sugerencias de respuesta;
  - pasos 49 y 53.

---

## 13-10-2026, 13:53 (reconstruida)

**Resumen para la bitácora (13-10-2026, tarde): ajustes de la interfaz y cambio de nombre**

> Reconstruida a partir de la conversación y de los commits (no hubo un resumen con ese título).

- **Qué se hizo:**
  - **Borrar un proyecto** desde sus ajustes, con confirmación escribiendo su nombre; la API lo comprueba, no borra un proyecto con un trabajo en curso y borra todo lo suyo en la base de datos y en disco (`32dd762`).
  - **Portada** con el logotipo y una frase que explica la herramienta, **buscador de proyectos** junto al «+» y fechas sin hora en la barra lateral (`f3a9bed`).
  - **Lector de documentos** lateral con formato, **barra lateral minimizable** con transición, el logotipo lleva a la portada, **pantalla de preguntas más ligera** (sugerencia de la IA plegada, «para qué», fuentes y nota del árbitro más discretos, estado como icono) y el paso «Catálogo» pasa a llamarse «Requisitos» (`0d8f724`).
  - Iconos `<` y `>` para la barra lateral (`91ff233`); barra lateral más oscura y sin barra de desplazamiento (`d6d8ef0`).
  - **Icono de la pestaña** con el logotipo de la aplicación (`916aae7`), con el fichero renombrado para saltar la caché del navegador (`9695d3c`).
  - **Cambio de nombre a Concilia** (`36b1e5c`): lo visible, los proyectos .NET y sus espacios de nombres (`Concilia.*`), la solución, las imágenes de Docker y las claves del navegador.
- **Decisiones del autor:**
  - nombre Concilia, de *conciliar* dos versiones (entre las propuestas: Contrapunto, Concilia, Cotejo, Cauce);
  - el resto de los ajustes de la interfaz, tal como los pidió.
- **Decisiones de Claude:** se mantienen la base de datos y el usuario de PostgreSQL (`reqarbiter`) y el nombre del proyecto de Docker (`name: reqarbiter`, que da nombre al volumen), para no perder datos.
- **Incidencias:** la extensión de C# de VS Code quitó referencias entre proyectos y creó `.csproj` vacíos al mover las carpetas; se deshizo y se comprobó (compila, pasan los 759 tests y se construyen las imágenes).
- **Pendientes:** renombrar la carpeta del repositorio cuando convenga; el navegador olvida una vez las preferencias guardadas.

---

## 15-10-2026, 10:49 (recuperada del chat)

**Resumen para la bitácora (14 y 15-10-2026)**

### Qué se hizo

- **Tipos de archivo (hito 15):**
  - se admiten también `.xlsx`, `.csv`, `.pptx`, `.html`, `.eml`, `.msg`, `.vtt`, `.srt`, `.json`, `.yaml` y `.xml`, convertidos a texto con títulos, listas y tablas;
  - vista previa según el tipo, con Markdown real.
- **Referencia de estilo del mockup:** un `.zip` con un mockup del cliente, que el mockup puede seguir o ignorar.
- **Flujo y web:**
  - la web ya no salta de paso sola;
  - si uno de los dos modelos falla, el trabajo falla en lugar de dar la salida de uno solo.
- **Catálogo con documentos grandes (prompts v0.7):**
  - propuestas con un elemento por línea;
  - el árbitro consulta la documentación por tramos;
  - el error `REF-FRAG` dice qué fragmento hay en cada línea, porque LUNA citaba números de línea.
- **Runner:**
  - para una ejecución que empieza a compactar cuando ya ha escrito su salida;
  - acepta una salida válida escrita antes de agotar el tiempo;
  - la consola se guarda en disco.
- **Mockup (hito 16, v0.6 a v0.9):**
  - una sola aplicación construida por pasos: diseño, una ejecución por pantalla, comprobaciones de la plataforma y correcciones solo donde hacen falta;
  - se puede reanudar un mockup fallido;
  - es una aplicación que se usa de verdad: inicio de sesión con usuarios de prueba, una aplicación por rol y navegación real comprobada;
  - sin máximo de pantallas y con un tope de 10 MB.
- **Hito 13:**
  - test del flujo completo (paso 63);
  - informe automático por trabajo y CSV del proyecto (paso 64);
  - README y documentación al día (paso 66);
  - dos proyectos ficticios de ejemplo, mediano y grande, con contradicciones puestas a propósito (preparación del paso 65).
- **Memoria:** estructura acordada (sin Metodología; 3.1 especificación, 3.2 implementación; 4 Evaluación).

### Decisiones

- `.zip` como estilo: se sube en Documentos, el modelo saca el estilo él solo y la plataforma incrusta las imágenes.
- SOL 6.0 para A, B y el mockup. La 6.1, como mucho de árbitro: es demasiado lenta en respuestas largas.
- El mockup empieza con un inicio de sesión que muestra los usuarios de prueba para entrar con un clic.
- Sin máximo de pantallas en el mockup (aviso por encima de 25) y página de hasta 10 MB (aviso por encima de 2 MB).

### Cambios de criterio

- La salida de un solo modelo ya no se acepta «sin verificación cruzada»: el trabajo falla.
- La revisión del conjunto del mockup la hace la plataforma, no un modelo, porque con 19 pantallas no cabía en 128k.
- Los tiempos agotados siguen sin reintentarse, pero una salida válida escrita antes de agotarse se acepta.
- El mockup pasa de un índice de pantallas a una aplicación navegable.

### Pendientes

- **Paso 65:** ejecutar los dos proyectos de ejemplo y analizar sus CSV.
- **Decisión tuya:** parar las ejecuciones que compactan varias veces antes de escribir su salida.
- **Fiabilidad:**
  - que un reinicio de la API cierre los trabajos a medias para poder reanudarlos;
  - quitar automáticamente la marca `sigue` de los fragmentos citados.
- **Mockup:** abaratar las pantallas (cada una lee el armazón entero) y un posible historial de mockups.
- **Abiertas:** conservación de datos de la memoria (`memoria/` sin versionar, con datos personales en la propuesta) y comprobar la tipología A/B de la propuesta.
- **Más adelante:** hito 7 (catálogo v2), árbitro con embeddings y redacción de la memoria.

---

## 15-10-2026, 12:08 (sesión)

**Resumen para la bitácora (15-10-2026, mediodía)**

- **Qué se hizo:**
  - Recuperación de todos los resúmenes de bitácora de la conversación con Claude Code (28-09 a 15-10) en `docs/bitacora-detallada.md`. Los tramos sin resumen se reconstruyeron a partir del resto de la conversación, de git y del plan.
  - Visión de alto nivel del proyecto en `docs/trazabilidad-proyecto.md`: línea de tiempo, etapas, evolución de los prompts, decisiones abiertas y siguientes pasos.
  - El autor movió los dos ficheros de `memoria/` a `docs/`, y quedaron en git (`1b00271`).
- **Decisiones del autor:**
  - Claude Code mantiene al día los dos ficheros al terminar cada sesión, sin que se le pida.
  - El resumen de bitácora ya no se da en el chat: se escribe directamente en `docs/bitacora-detallada.md`.
- **Cambio de criterio:** sustituye la regla del inicio del proyecto de imprimir el resumen para la bitácora en el chat para que el autor lo llevara a su proyecto de Claude. Ahora los dos ficheros de `docs/` son la fuente, y el autor se los pasa a su Claude cuando quiere.
- **Pendientes:**
  - **Paso 65:** ejecutar los dos proyectos de ejemplo, analizar sus CSV y cerrar el hito 13.
  - Las decisiones abiertas de la sesión anterior, sin cambios.

---

## 15-10-2026, 12:20 (sesión)

**Resumen para la bitácora (15-10-2026, doble barra de desplazamiento)**

- **Qué se hizo:** corregida la segunda barra de desplazamiento vertical de la web, que dejaba bajar muy por debajo del contenido.
  - **Causa:** las etiquetas ocultas para lectores de pantalla (`sr-only`, como el estado de cada pregunta) tienen posición absoluta. Como ningún contenedor estaba posicionado, colgaban de la página y no de la zona de contenido. Por eso escapaban del `overflow-hidden` del contenedor y estiraban la página hasta donde quedaba la última de una lista larga.
  - **Arreglo:** la zona de contenido (`<main>`) pasa a ser `relative`.
  - **Comprobación:** reproducción mínima en Chrome sin interfaz. Sin el cambio, la página medía 3.001 px con una ventana de 705; con el cambio, lo mismo que la ventana.
- **Decisiones:** ninguna nueva.
- **Cambios de criterio:** ninguno.
- **Pendientes:** el autor confirma el arreglo en el navegador; el paso 65 sigue pendiente.

---

## 15-10-2026, 12:40 (sesión)

**Resumen para la bitácora (15-10-2026, aprobar todas las sugerencias)**

- **Qué se hizo:** botón «Aprobar todas las sugerencias» en cada ronda de preguntas.
  - **Cuándo aparece:** solo si todas las preguntas pendientes de la ronda tienen una sugerencia de la IA y no se están generando sugerencias. Sin sugerencias, o con alguna pendiente sin ella, no aparece.
  - **Qué hace:** guarda la sugerencia de cada pregunta pendiente como su respuesta, tal cual y con origen `ia`, en una sola operación. Las respondidas y las descartadas no cambian. Como con cualquier respuesta, el catálogo, el backlog y el mockup quedan desactualizados si existían, y cualquier pregunta se puede reabrir o editar después.
  - **API:** `POST /question-rounds/{id}/accept-suggestions`. La regla está en `QuestionRules.AcceptSuggestions`, que rechaza la petición si alguna pendiente no tiene sugerencia y la API la rechaza también mientras se generan sugerencias. Hay 3 tests nuevos (827 en total).
- **Decisiones del autor:** aprobar todas de golpe, solo cuando están todas generadas.
- **Decisiones de Claude (revisables):**
  - sin ventana de confirmación;
  - si falta la sugerencia de alguna pendiente, no se aprueba ninguna, para que «todas» signifique todas;
  - «Sugerir respuestas» sigue disponible, en segundo plano, para pedirlas de nuevo.
- **Cambios de criterio:** ninguno. Amplía las sugerencias de respuesta del 09-10. Conviene recordar el hallazgo del 09-10: aceptar las sugerencias sin revisarlas casi duplica el catálogo.
- **Pendientes:**
  - reconstruir la API y la web cuando termine el catálogo en curso del proyecto 31;
  - el paso 65.

---

## 15-10-2026, 13:20 (sesión)

**Resumen para la bitácora (15-10-2026, catálogo del proyecto grande de ejemplo y tres mejoras)**

- **Qué se hizo:**
  - **Análisis del catálogo del proyecto grande de ejemplo** (clínicas veterinarias, ficticio):
    - A propone 299 requisitos y B 192; la unión tiene 209 (180 de ambas, 28 solo de A, 1 solo de B, 3 descartados), en 12 minutos;
    - dos reparaciones por citas mal copiadas: SOL con la marca `sigue` y LUNA con un número de línea;
    - el intento 2 de A y el árbitro se detuvieron al empezar a compactar después de escribir su salida, y la plataforma la aceptó. Es el mecanismo del 14-10 funcionando, aunque el mensaje de la consola («Terminada: Failed») asustaba.
  - **Tres mejoras pedidas por el autor:**
    1. **Informe:** cuenta las ejecuciones sin dato de consumo y avisa de que los tokens son un mínimo (y columna nueva en el CSV).
    2. **Marca `sigue`:** la plataforma la quita de los fragmentos citados antes de validar y de guardar (`FragmentCitations`).
    3. **Consola:** una ejecución detenida después de escribir su salida dice «Detenida…» y que la plataforma revisa la salida, sin «Failed».
  - Resultados y cambios anotados en `docs/evolucion-prompt-requisitos.md` (v0.7); 2 tests nuevos (829 en total).
- **Hallazgo:** no se puede sumar el consumo mensaje a mensaje. A través de la pasarela, cada mensaje del modelo trae el consumo a 0 (comprobado en las capturas reales `tools-sol.jsonl` y `tools-luna.jsonl`); el dato real solo llega en el evento final, que no existe si la plataforma corta la ejecución. Por eso la primera mejora quedó en avisar del mínimo, en lugar de dar la cifra completa como se propuso.
- **Decisiones del autor:** hacer las tres mejoras.
- **Cambios de criterio:**
  - Se cierra la decisión abierta de quitar la marca `sigue`: la quita la plataforma.
  - El coste de un trabajo con ejecuciones detenidas pasa a presentarse como un mínimo.
- **Pendientes:**
  - Decidir si la plataforma corrige las citas que son números de línea (LUNA) cuando la línea es inequívoca.
  - Decidir si se estima el consumo de las ejecuciones detenidas.
  - Reconstruir la API y la web cuando no haya trabajos en curso.
  - Paso 65.

---

## 15-10-2026, 14:10 (sesión)

**Resumen para la bitácora (15-10-2026, una tarea cada vez en toda la plataforma)**

- **Qué se hizo:**
  - **Pregunta del autor:** ¿se pueden ejecutar dos proyectos a la vez? No: `JobWorker` ejecuta un trabajo detrás de otro, en todos los proyectos. Un segundo trabajo se quedaba en cola sin decir nada.
  - **Bloqueo de lanzamientos** mientras hay una tarea en curso, en su proyecto o en cualquier otro:
    - **API:** `ActiveJobs` busca el trabajo con alguna ejecución en cola o en marcha. `GET /jobs/active` lo devuelve con su proyecto y un mensaje, y todos los puntos que crean trabajos lo rechazan con ese mensaje (rondas, catálogo, backlog, sugerencias, mockup y su reanudación, catálogo v1.4).
    - **Web:** `ActiveJobProvider` consulta la API cada 3 s. `LaunchButton` sustituye a los botones que lanzan tareas: mientras hay una en curso se ve apagado (opacidad y saturación más bajas, cursor de prohibido) y, al pulsarlo, sale abajo el aviso «Se está ejecutando X en el proyecto «Y». Espera a que termine para lanzar otra tarea.» durante 5 s.
  - Test nuevo de la API: con una ronda en marcha se rechazan los lanzamientos en el mismo proyecto y en otro, y al terminar se puede lanzar de nuevo (830 tests).
  - No se bloquean «Aprobar todas las sugerencias», contestar, descartar ni validar, porque no lanzan ninguna tarea.
- **Decisiones del autor:**
  - una sola tarea a la vez en toda la plataforma, sin ejecutar trabajos en paralelo;
  - bloquear los botones afectados con un tono apagado y un aviso de qué tarea se ejecuta y en qué proyecto.
- **Decisiones de Claude (revisables):**
  - el botón no se desactiva de verdad, para que al pulsarlo pueda mostrar el aviso;
  - el aviso se muestra abajo, en el centro de la página;
  - la API comprueba la tarea en curso antes que el estado del paso, para que el mensaje sea siempre el mismo.
- **Cambios de criterio:** ninguno sobre decisiones anteriores. Se descarta la propuesta de ejecutar varios trabajos a la vez.
- **Pendientes:** reconstruir la API y la web cuando termine el mockup en curso, y comprobarlo en el navegador; el paso 65.

---

## 15-10-2026, 14:30 (sesión)

**Resumen para la bitácora (15-10-2026, skills en el mockup: idea aparcada)**

- **Qué se hizo:** análisis de usar skills de Claude Code para mejorar el mockup.
  - **Dos formas:**
    - skills de verdad: quitar `--disable-slash-commands` y permitir la herramienta `Skill`, solo en el mockup;
    - meter las pautas de `frontend-design` en el prompt de diseño (v0.10).
  - **Coste estimado sobre el mockup v0.9** (3,47 M de entrada): menos de un 1 % más si las pautas van solo en el diseño, y un 9 % más si van también en cada pantalla.
  - **Propuesta del autor:** rehacer el mockup del proyecto grande con su suscripción (Sonnet 5.5) y la skill.
  - **Riesgos:**
    - agotar el límite de 5 horas: el v0.4 gastó el 43 % con 1,49 M de entrada (se puede reanudar);
    - cambiar dos cosas a la vez, el modelo y las skills, que impide atribuir la mejora a las skills.
- **Decisiones del autor:** aparcarlo hasta terminar el paso 65.
- **Cambios de criterio:** ninguno.
- **Pendientes:** paso 65; retomar después la prueba del mockup con skills (plan apuntado en la trazabilidad).

---

## 15-10-2026, 15:00 (sesión)

**Resumen para la bitácora (15-10-2026, mockup del proyecto grande de ejemplo)**

- **Qué se hizo:**
  - **Mockup del proyecto grande de ejemplo con SOL (v0.9):** el mapa tiene 38 pantallas, por encima del aviso de 25.
    - 37 terminan en 4–8 minutos cada una, con hasta 36.000 tokens de salida.
    - La P34 falla: la pasarela responde 504 (Gateway Timeout) en los 10 reintentos de Claude Code, unos 18 minutos sin avanzar. Los errores de la API no se reparan, así que el trabajo termina sin mockup y con la opción de reanudar.
    - El informe da a esa ejecución 3.420 tokens de entrada y 263 de salida, que no son reales: en un error de la API, el evento final solo trae el consumo de la última petición.
  - **API y web reconstruidas** con los cambios del día (aprobar todas las sugerencias, marca `sigue`, aviso de consumo mínimo, texto de la consola y una tarea cada vez), después de dejar terminar una ronda de preguntas en curso. Comprobado que responden `/health` y `/jobs/active`.
- **Hallazgos:**
  - Si la API se reinicia con un trabajo de mockup en marcha, ese trabajo no se puede reanudar, porque queda sin fecha de fin. La web además deja de ofrecer «Reanudar». Refuerza la decisión pendiente de cerrar los trabajos interrumpidos al reiniciar.
  - Que solo falle una pantalla de 38 apunta a que su respuesta tarda más de lo que la pasarela espera. Lo confirmará la reanudación.
- **Decisiones del autor:** dejar terminar la ronda en curso antes de reconstruir y reanudar el mockup al día siguiente.
- **Cambios de criterio:** ninguno.
- **Pendientes:**
  - Reanudar el mockup (16-10). Si la P34 vuelve a dar 504, partirla en el mapa o pedir más tiempo de espera a quien gestiona la pasarela.
  - Cerrar los trabajos interrumpidos al reiniciar la API (decisión pendiente).
  - Paso 65.

---

## 16-10-2026, 08:40 (sesión)

**Resumen para la bitácora (16-10-2026, mockup del proyecto grande reanudado)**

- **Qué se hizo:**
  - El autor reanudó el mockup del proyecto grande de ejemplo. Solo se repitió la P34, que terminó a la primera en 2,5 minutos (68.530 tokens de entrada y 18.906 de salida). La plataforma juntó las 38 pantallas sin pedir ninguna corrección.
  - **Resultado:** 38 pantallas, las 109 historias de 15 épicas y una página de 1,54 MB. Entre los dos trabajos, 3,28 M tokens de entrada y 889.000 de salida, en 71 + 2,5 minutos. El autor lo da por bueno: «muy completo».
  - Anotado en `docs/evolucion-prompt-requisitos.md` (v0.9).
- **Hallazgos:**
  - El 504 de ayer fue un fallo puntual de la pasarela, no el tamaño de la pantalla.
  - Reanudar ahorró repetir más de una hora de trabajo.
  - 4 de las 38 pantallas necesitaron una reparación por escribir un documento HTML completo (código `FRAGMENTO`); la plataforma podría quitar esas etiquetas ella misma.
- **Decisiones:** ninguna nueva.
- **Cambios de criterio:** ninguno.
- **Pendientes:**
  - Decidir si la plataforma quita las etiquetas de documento de las pantallas en lugar de pedir una reparación.
  - Cerrar los trabajos interrumpidos al reiniciar la API.
  - Paso 65: los dos CSV.

---

## 16-10-2026, 09:10 (sesión)

**Resumen para la bitácora (16-10-2026, paso 65: análisis del proyecto grande de ejemplo)**

- **Qué se hizo:** análisis del CSV del proyecto grande (guardado en `docs/resultados-paso-65/informe-proyecto-grande.csv`) y de sus preguntas y su catálogo frente a las 26 contradicciones y huecos puestos a propósito (G1–G26 de `ejemplos/README.md`).
- **Cifras del flujo completo:**
  - **Total:** al menos 5,18 M tokens de entrada y 1,12 M de salida (3 ejecuciones sin dato de consumo) y unos 105 minutos de ejecución.
  - **Por fases:**
    - preguntas: 1,09 M de entrada, 8 min, 2 reparaciones;
    - sugerencias: 0,10 M, 2,5 min;
    - catálogo: 0,50 M, 12 min, 2 reparaciones;
    - backlog: 0,21 M, 9 min, ninguna reparación;
    - mockup: 3,28 M (el 63 % de la entrada y el 79 % de la salida), 73 min.
- **Contradicciones (G1–G26):** el comportamiento es el esperado en las 26.
  - **Resueltas en un documento posterior (14):** ninguna se pregunta de nuevo, y el catálogo recoge la decisión final en todas. Por ejemplo, cancelar con 12 h por la app, el Plan Adulto del correo, el recordatorio configurable de 7 días y el día anterior, y las urgencias de Huellas Norte desde marzo de 2027.
  - **Abiertas (5: G5, G16, G17, G18 y G21):** las 5 salen como preguntas; 4 las detectan los dos modelos y 1 (G17, sin conexión) solo A.
  - **Huecos de un solo documento (6):** los 6 están en el catálogo, y 3 se preguntan además para concretar detalles.
  - **Fuera de alcance (G26, puntos):** no aparece en el catálogo, como debe ser.
- **Hallazgos para la evaluación:**
  - **A (SOL) propone mucho más que B (LUNA):** 50 frente a 17 preguntas, 299 frente a 192 requisitos y 109 frente a 54 historias. La unión del árbitro se parece mucho a A: lo que aporta solo B son 6 preguntas, 1 requisito y ninguna historia.
    - Puede ser que A sea más completo, o que el árbitro (también SOL) prefiera la propuesta de su mismo modelo aunque no sepa cuál es.
    - Para distinguirlo habría que repetir con otro reparto de modelos, por ejemplo el árbitro con LUNA.
  - **Las 55 respuestas son sugerencias de la IA aceptadas tal cual,** todas marcadas como suposición. Las 5 contradicciones abiertas las resolvió la IA y no el cliente, y esas suposiciones pasaron al catálogo.
  - **El catálogo y el backlog se validaron sin cambios** (209 y 109 conservados), así que la métrica de cambios del usuario no dice nada en este proyecto.
- **Límites del método:** los documentos de ejemplo, la lista G1–G26 y la comprobación los ha hecho Claude. El emparejamiento se hizo por palabras clave y leyendo, así que conviene que el autor lo revise.
- **Decisiones:** ninguna.
- **Cambios de criterio:** ninguno.
- **Pendientes:**
  - CSV del proyecto mediano y documento de resultados del paso 65, con los dos proyectos.
  - Valorar una ejecución con otro reparto de modelos para el posible sesgo del árbitro.

---

## 16-10-2026, 09:25 (sesión)

**Resumen para la bitácora (16-10-2026, pregunta clave: ¿el árbitro prefiere a su propio modelo?)**

- **Qué se hizo:** a petición del autor, la posible preferencia del árbitro por su propio modelo queda como **pregunta clave de la evaluación, con prioridad alta**. Tiene sección propia en `docs/trazabilidad-proyecto.md` y es el segundo de los siguientes pasos.
- **Lo observado (proyecto grande de ejemplo):** A (SOL) propone 50 preguntas, 299 requisitos y 109 historias; B (LUNA), 17, 192 y 54. Lo que aporta solo B a la unión son 6 preguntas, 1 requisito y ninguna historia.
- **Dos explicaciones posibles:**
  - A es más completo;
  - el árbitro, que también es SOL, prefiere la propuesta de su mismo modelo aunque le llegue anónima y en orden aleatorio.
- **Por qué importa:** afecta al valor de la verificación cruzada, la idea central del TFG.
- **Cómo comprobarlo:** repetir una fase (preguntas o backlog, las más baratas) con el mismo documento y otro reparto de modelos, por ejemplo LUNA de árbitro. Repetir cada configuración 2 o 3 veces y comparar qué parte de la unión viene de A y de B.
- **Decisiones del autor:** darle importancia en los documentos de seguimiento.
- **Cambios de criterio:** ninguno. Queda como decisión abierta cómo corregirlo si se confirma: un árbitro distinto de A y B, o rotar los papeles.
- **Pendientes:** CSV del proyecto mediano; diseñar y lanzar la prueba del reparto de modelos.

---

## 16-10-2026, 10:15 (sesión)

**Resumen para la bitácora (16-10-2026, volver a arbitrar)**

- **Qué se hizo:** la funcionalidad «Volver a arbitrar», para la pregunta clave de si el árbitro prefiere a su propio modelo.
  - **API:**
    - `POST /jobs/{id}/rearbitrate` con el modelo del árbitro, que se elige entre los configurados (`GET /jobs/arbiter-models`);
    - crea un trabajo `rearbitration` que copia las propuestas de A y B del trabajo original, sortea otra vez su orden y solo ejecuta el árbitro;
    - el resultado queda en la carpeta del trabajo, con su salida descargable y su informe.
  - **No toca el proyecto:** las preguntas, el catálogo y el backlog no cambian.
  - **Informe y CSV:** columnas nuevas `fase`, `modelo_arbitro` y `arbitraje_de`, para comparar arbitrajes de las mismas propuestas.
  - **Web:** en «Ejecuciones», al abrir una ronda, un catálogo o un backlog terminados aparece «Volver a arbitrar», con un desplegable del árbitro y el botón «Arbitrar de nuevo», que respeta la regla de una tarea cada vez. Además, la salida de cualquier trabajo se puede descargar en JSON.
  - **Tests:** uno nuevo de la API: ronda → nuevo arbitraje con LUNA → resultado e informe, con las mismas propuestas y sin cambiar las preguntas (831 tests).
- **Decisiones del autor:**
  - repetir solo el árbitro sobre las mismas propuestas, sin cambiar los resultados del proyecto;
  - poder descargar el resultado;
  - 3 arbitrajes con SOL y 3 con LUNA sobre el proyecto grande, y una tabla comparativa para la memoria.
- **Decisiones de Claude (revisables):**
  - el orden de las propuestas se sortea de nuevo en cada arbitraje, como en cualquier trabajo;
  - solo se pueden elegir los modelos ya configurados;
  - no se puede volver a arbitrar un nuevo arbitraje, solo el trabajo original.
- **Cambios de criterio:** ninguno.
- **Pendientes:**
  - desplegar cuando no haya tareas en curso;
  - lanzar los arbitrajes y escribir la tabla comparativa;
  - CSV del proyecto mediano.

---

## 16-10-2026, 11:30 (sesión)

**Resumen para la bitácora (16-10-2026, búsqueda de repositorios útiles)**

- **Qué se hizo:**
  - **Análisis de `chubozeko/EARS-Rule-Detection`:** trabajo de asignatura, solo en inglés, con 3 de las 6 plantillas EARS, errores de base y sin evaluación. No merece la pena integrarlo.
  - **Búsqueda de repositorios y herramientas** de generación y validación de requisitos, a petición del autor. Se aceptan herramientas solo en inglés, porque el catálogo se puede generar en inglés para comprobarlo.
- **Candidatos más útiles:**
  - **Modelo de embeddings multilingüe** (`paraphrase-multilingual-MiniLM-L12-v2`, ONNX, Apache 2.0) ejecutado en local desde .NET: resolvería que la pasarela no ofrece embeddings y daría una referencia objetiva para la prueba del sesgo del árbitro.
  - **AQUSA (`RELabUU/aqusa-core`, MIT):** calidad de historias de usuario según los criterios QUS, sobre el backlog en inglés.
  - **Analizador oficial de Gherkin (`cucumber/gherkin`, MIT, con implementación .NET):** exportar los criterios del backlog a ficheros `.feature` y validarlos.
  - **`vale-ears` (MIT):** comprobación barata de EARS sobre el catálogo en inglés.
  - **Dataset PURE (79 documentos públicos, CC BY 4.0):** candidato para el segundo documento público del paso 65.
- **Solo como estado del arte:** Paska, Smella, QuARS, NoRBERT, MARE, Elicitron, ReqInOne y la lista `nlp4re-tools` (126 herramientas). No se encontró código mantenido de varios de ellos.
- **Decisiones:**
  - **Del autor:** no añadir de momento la comprobación propia de la plantilla EARS, porque no lo ve claro.
  - Ninguna integración decidida todavía.
- **Cambios de criterio:** ninguno.
- **Pendientes:** que el autor elija qué candidatos integrar; los arbitrajes del proyecto grande; el CSV del mediano.

---

## 16-10-2026, 12:15 (sesión)

**Resumen para la bitácora (16-10-2026, diseño del experimento del sesgo del árbitro)**

- **Qué se hizo:** a petición del autor, el experimento queda documentado para la memoria en `docs/experimento-sesgo-arbitro.md`, con:
  - el origen, la pregunta y las dos hipótesis;
  - el diseño, con la justificación de cada decisión;
  - cómo se mide e interpreta, el estado y las limitaciones;
  - frases de método listas para la memoria.
- **Diseño acordado:**
  - **Se cambia solo el árbitro,** sobre las mismas propuestas de A y B, con «Volver a arbitrar».
  - **Configuraciones:** árbitro SOL (el modelo de A) y LUNA (el de B).
  - **Fases:** preguntas, donde más difieren A y B, y catálogo, la más representativa. El backlog queda fuera porque depende del catálogo.
  - **Repeticiones:** 3 por configuración y fase, porque el mismo árbitro no da siempre lo mismo (muestreo del modelo y orden sorteado de las propuestas). El arbitraje original cuenta como uno de los 3 de SOL.
  - **Métrica principal:** lo que entra solo de B en la unión y su variación entre árbitros, no quién predomina.
- **Estado:** preguntas, 1 de 3 con LUNA; catálogo, 1 con LUNA en curso; faltan los 2 nuevos con SOL de cada fase.
- **Primer dato** (sin valor estadístico): con LUNA de árbitro, lo que entra solo de B en las preguntas sigue en 6, como con SOL.
- **Decisiones del autor:** darle importancia en la documentación para la memoria; 3 repeticiones por configuración.
- **Cambios de criterio:** ninguno.
- **Pendientes:** completar los arbitrajes (2 con LUNA y 2 con SOL por fase) y escribir los resultados en el documento del experimento.

---

## 16-10-2026, 12:40 (sesión)

**Resumen para la bitácora (16-10-2026, transición entre modo claro y oscuro)**

- **Qué se hizo:**
  - **Revelado circular:** el tema nuevo aparece como un círculo que crece desde el botón de sol o luna hasta cubrir la página, en 450 ms. Usa la View Transitions API del navegador: una imagen de antes y otra de después, con la nueva recortada en un círculo que crece. Sin dependencias nuevas.
  - **Icono animado:** el sol y la luna están superpuestos en el botón; el del tema siguiente aparece y el otro gira y se encoge, en 500 ms.
  - **Sin la API, o con «reducir movimiento» activado en el sistema,** el cambio es instantáneo, como antes.
  - Web reconstruida sin tocar la API, con los arbitrajes en marcha.
- **Decisiones del autor:** opciones 3 (revelado circular) y 4 (icono animado) entre las cinco propuestas.
- **Decisiones de Claude (revisables):** duraciones de 450 y 500 ms y curva de aceleración estándar; no hizo falta ninguna skill.
- **Cambios de criterio:** ninguno.
- **Pendientes:** que el autor lo vea en el navegador; los arbitrajes del experimento.

---

## 16-10-2026, 13:05 (sesión)

**Resumen para la bitácora (16-10-2026, error interno por una clave repetida)**

- **Qué pasó:** un arbitraje del catálogo con LUNA terminó con «Error interno al ejecutar». LUNA escribió el catálogo unido y la ejecución se detuvo al compactar, pero un elemento tenía `"propuesta_2"` dos veces en su `de`. `JsonNode`, que usan la limpieza de la marca `sigue` (del 15-10), la de los prefijos del árbitro y el validador, lanza una excepción con las claves repetidas. La revisión se cayó en lugar de pedir una reparación.
- **Arreglo:** `JsonDuplicates` busca las claves repetidas con `JsonDocument`, que sí las admite, antes de cualquier otra comprobación. Las convierte en el error `CLAVE-DUP`, con la ruta (por ejemplo, `requisitos[12].de: propuesta_2`), y pide la reparación. Hay 2 tests nuevos (833 en total).
- **Decisión de Claude (revisable):** pedir la reparación en lugar de juntar los valores automáticamente, porque juntarlos sería decidir por el modelo. El código no existe en la referencia en Python, que se queda con la última clave.
- **Cambios de criterio:** ninguno.
- **Pendientes:** desplegar la API cuando no haya tareas en marcha; repetir el arbitraje fallido; los demás arbitrajes del experimento.

---

## 16-10-2026, 13:45 (sesión)

**Resumen para la bitácora (16-10-2026, la reparación del árbitro del catálogo no cabe)**

- **Qué pasó:** otro arbitraje del catálogo con LUNA necesitó reparación. La reparación pega en el prompt el catálogo anterior entero (unos 30.000 tokens) y no cabía en 128k junto con las dos propuestas. Claude Code intentó compactar, la compactación falló (`too_few_groups`) y las peticiones a la pasarela fallaron hasta agotar los reintentos.
- **Qué se hizo:** la plataforma junta ella misma las claves repetidas cuando todos sus valores son listas, con un aviso. Así este error ya no provoca una reparación. Si no son listas, sigue siendo `CLAVE-DUP` con reparación. Lo que se guarda va ya unido (`PhaseTask.Clean`, que también quita la marca `sigue`). Hay 3 tests nuevos (835 en total).
- **Hallazgo para la evaluación:** como árbitro del catálogo, LUNA falla más que SOL (2 de 3 intentos, por errores de formato). Se anota en el documento del experimento, para declarar la tasa de fallos junto a los resultados.
- **Cambio de criterio:** la decisión de la mañana (pedir la reparación ante una clave repetida, para no decidir por el modelo) se sustituye cuando los valores son listas: la plataforma los junta, porque la reparación de un catálogo grande no cabe en el contexto.
- **Pendientes:**
  - **Decisión del autor:** reparar editando solo los elementos con errores (con la herramienta `Edit` en las reparaciones), en lugar de reescribir la salida entera.
  - Desplegar cuando termine la tanda de arbitrajes de preguntas.
  - Repetir los arbitrajes del catálogo.

---

## 16-10-2026, 14:30 (sesión)

**Resumen para la bitácora (16-10-2026, paso 65 y cierre del hito 13)**

- **Qué se hizo:** análisis del CSV del proyecto mediano (banco de alimentos) y documento de resultados de los dos proyectos, en `docs/resultados-paso-65/README.md` (con los dos CSV). Paso 65 y hito 13 cerrados.
- **Mediano:**
  - **Coste y tiempo:** 2,23 M tokens de entrada y 504.000 de salida, en 55 minutos y sin ninguna reparación.
  - **Mockup:** el 70 % de la entrada, con 20 pantallas y las 45 historias.
  - **Lo que propone cada modelo:** preguntas 27 / 21 → 29; catálogo 120 / 68 → 100; backlog 45 / 28 → 45. Solo de B entran 2, 1 y 0.
  - **Contradicciones:** 12 de 12 tratadas como se esperaba (10 abiertas preguntadas; la resuelta y el hueco, en el catálogo).
- **Los dos proyectos juntos:**
  - 38 de 38 contradicciones y huecos tratados como se esperaba;
  - 15 de 15 contradicciones abiertas preguntadas, 2 solo por A y ninguna solo por B;
  - la unión se parece a A en las tres fases;
  - el mockup se lleva entre el 63 % y el 70 % del coste.
- **Limitaciones declaradas:** proyectos, lista y comprobación hechos por Claude; una sola ejecución; respuestas de la IA; sin cambios del usuario; sin documento público.
- **Decisiones:** cerrar el hito 13 con los dos proyectos ficticios, como pidió el autor el 15-10-2026.
- **Cambios de criterio:** ninguno.
- **Pendientes:** terminar el experimento del sesgo del árbitro; valorar un documento de PURE; las herramientas externas candidatas.

---

## 16-10-2026, 15:00 (sesión)

**Resumen para la bitácora (16-10-2026, plan de los hitos 17 a 22)**

- **Qué se hizo:** repaso de todo lo pendiente del proyecto y plan nuevo, acordado con el autor, en `docs/plan-de-construccion.md`:
  - **Hito 17, fiabilidad y calidad:** LUNA, reparar editando, trabajos interrumpidos, compactaciones, sugerencias más prudentes, variedad del mockup sin `.zip` y consumo de las ejecuciones detenidas. Varios pasos están marcados «por decidir».
  - **Hito 18, exportar:** el catálogo a Word y PDF, y el backlog a `.feature` y a CSV para Jira o Azure DevOps.
  - **Hito 19, embeddings en local:** modelo multilingüe con ONNX Runtime, emparejamiento de A y B por significado y árbitro con embeddings.
  - **Hito 20, trazabilidad visual y comparación** de A, B y el árbitro.
  - **Hito 21, historial de versiones** de los entregables.
  - **Hito 22, evaluación:** el experimento del sesgo, AQUSA y `vale-ears`, un documento de PURE y una prueba editando (con los pasos 49 y 53).
- **Revisado por el autor:** la interfaz del hito 14 y el mockup con el estilo de un `.zip` del hito 15 funcionan bien.
- **Observación del autor:** sin `.zip`, el mockup sale siempre con el mismo estilo y la misma organización. Es el paso 90.
- **Decisiones:**
  - **Del autor:** las 5 funcionalidades (exportar, trazabilidad, comparación, historial y métricas externas) y las mejoras propuestas. Queda fuera abaratar el mockup.
  - **De Claude:** el árbitro con embeddings pasa de «Después» al hito 19, por delante de la trazabilidad, que lo aprovecha.
- **Cambios de criterio:** el árbitro con embeddings deja de ser un «después» sin fecha y pasa a ser el hito 19.
- **Pendientes:** el último arbitraje del experimento; empezar el hito 17 por el paso que elija el autor.

---

## 16-10-2026, 15:20 (sesión)

**Resumen para la bitácora (16-10-2026, embeddings: decisión y prioridad)**

- **Qué se hizo:** explicación al autor de qué son los embeddings (convertir un texto en un vector de números que representa su significado, de forma que frases que dicen lo mismo con palabras distintas dan vectores parecidos) y para qué servirían en Concilia:
  - emparejar A y B fuera del LLM;
  - medir la discrepancia con un umbral;
  - un árbitro más barato y estable;
  - una referencia objetiva para el experimento del sesgo.
- **Decisiones del autor:**
  - usar los embeddings «al 100 %»;
  - **origen:** el modelo local `paraphrase-multilingual-MiniLM-L12-v2` (ONNX, Apache 2.0) con ONNX Runtime en el contenedor de la API, frente a un proveedor externo;
  - **prioridad:** el hito 19 pasa a ser el siguiente, justo después del experimento, por delante del 17 y el 18.
- **Cambios de criterio:** se cierra la decisión abierta desde el inicio del proyecto sobre el origen de los embeddings. Sigue abierto el umbral de discrepancia grave, que se calibrará con datos reales en el paso 97.
- **Pendientes:** el último arbitraje del experimento; empezar el hito 19 (paso 96, servicio de embeddings).

---

## 16-10-2026, 15:45 (sesión)

**Resumen para la bitácora (16-10-2026, estado del experimento y cambio de chat)**

- **Experimento del sesgo del árbitro:**
  - **Preguntas:** completo, con 3 arbitrajes de SOL y 3 de LUNA.
  - **Catálogo:** SOL completo (el original, 10:22 y 10:31 UTC); LUNA con 2 válidos de 5 intentos (07:42 y 10:39 UTC).
  - **Lo que entra solo de B:** en preguntas, 6 en los 6 arbitrajes; en catálogo, 1, 7 y 0 con SOL y 3 y 0 con LUNA.
  - **Lectura provisional:** A propone más y el árbitro no favorece a su propio modelo.
  - **Falta:** un último intento de LUNA en el catálogo; si falla, se cierra con 2 válidos.
- **Fallo del quinto intento de LUNA en el catálogo:** inactividad, reparación y 7 errores de tipo (`RF-066` con tipo `RNF`). La corrección mecánica del prefijo se añade al paso 85 como candidata.
- **Hallazgo:** como árbitro de un catálogo grande, LUNA es mucho menos fiable que SOL (2 de 5 frente a 3 de 3).
- **Decisión del autor:** seguir en un chat nuevo, porque este es muy largo. Toda la información para la memoria está en `docs/`, en git, en `CLAUDE.md` y en la memoria persistente.
- **Pendientes:**
  - el último arbitraje de LUNA y escribir los resultados del experimento;
  - empezar el hito 19 (o el 17, si el autor cambia el orden).

---

## 16-10-2026, 16:00 (sesión)

**Resumen para la bitácora (16-10-2026, plan reordenado)**

- **Qué se hizo:** a petición del autor, el plan queda en el orden de trabajo, para empezar sin saltos. Los hitos 17 a 22 se renumeran:

  | Antes | Ahora | Pasos |
  | --- | --- | --- |
  | 19 (embeddings) | **17** | 85–88 |
  | 17 (fiabilidad y calidad) | **18** | 89–95 |
  | 18 (exportar) | **19** | 96–98 |
  | 20, 21 y 22 | sin cambios | 99–106 |

- El plan tiene un apartado nuevo, «Dónde estamos», con lo que está en curso (el experimento, paso 103) y el siguiente paso (el 86, servicio de embeddings).
- `CLAUDE.md` y la trazabilidad, actualizados con los números nuevos. **Las entradas anteriores de esta bitácora conservan los números de entonces.**
- **Decisiones:** ninguna nueva; solo cambia la numeración.
- **Cambios de criterio:** ninguno.
- **Pendientes:** el último arbitraje de LUNA; empezar el paso 86 en un chat nuevo.

---

## 16-10-2026, 16:30 (sesión)

**Resumen para la bitácora (16-10-2026, experimento del árbitro cerrado)**

- **Qué se hizo:** cierre del experimento de si el árbitro prefiere a su propio modelo, con la tabla de todos los arbitrajes en `docs/experimento-sesgo-arbitro.md`.
- **Resultados (las mismas propuestas en todos los arbitrajes de cada fase):**
  - **Preguntas:** lo que entra solo de B es 6 en los 6 arbitrajes (3 de SOL y 3 de LUNA). SOL da exactamente lo mismo las tres veces; LUNA varía en los descartes.
  - **Catálogo:** solo de B entran 1, 7 y 0 con SOL (media 2,7) y 3 y 0 con LUNA (media 1,5). Solo de A, entre 27 y 30 siempre. El tamaño de la unión con SOL varía mucho (209, 220 y 291), porque cada ejecución fusiona más o menos.
- **Conclusión:** se confirma H1. A es más completo y el árbitro no favorece a su propio modelo. El diseño de propuestas anónimas en orden aleatorio no muestra sesgo. Con estos modelos, la verificación cruzada aporta poco por lo que solo encuentra B; su valor está en confirmar lo que coincide y en las discrepancias.
- **Hallazgo secundario:** LUNA, como árbitro de un catálogo grande, termina 2 de 6 intentos, frente a 3 de 3 de SOL. Todos sus fallos son de formato o de tamaño: clave repetida, reparación que no cabe, tipos mal puestos, salida cortada por el tope y JSON mal formado. En las preguntas, una salida pequeña, no falló ninguna vez.
- **Limitación:** en el catálogo, LUNA solo tiene 2 arbitrajes válidos. La conclusión se apoya sobre todo en las preguntas.
- **Decisiones del autor:** cerrar el catálogo con 2 arbitrajes válidos de LUNA, como se acordó antes del último intento.
- **Cambios de criterio:** ninguno. Se cierra la pregunta clave abierta el mismo día.
- **Pendientes:** seguir en un chat nuevo con el hito 17 (embeddings), paso 86. El paso 87 dará la referencia independiente del experimento.

---

## 19-10-2026, 09:00 (sesión)

**Resumen para la bitácora (19-10-2026, hito 17, paso 86: servicio de embeddings)**

- **Qué se hizo:** el servicio de embeddings en la API, en `Concilia.Core/Embeddings`:
  - `ITextEmbedder` (textos → vectores), con dos implementaciones: `OnnxTextEmbedder`, con el modelo real, y `FakeTextEmbedder`, que cuenta las palabras compartidas y sirve para los tests y el proveedor `Fake`;
  - `XlmRobertaTokenizer`: el tokenizador SentencePiece del modelo (Microsoft.ML.Tokenizers 2.0.0, MIT), con la traducción de ids de fairseq que hace Hugging Face (los trozos, un puesto más; `<s>`, `<pad>`, `</s>` y `<unk>`, en 0 a 3);
  - `VectorMath`: la similitud coseno y la media de los vectores de token sin el relleno (lo que hace sentence-transformers con este modelo);
  - el modelo, `paraphrase-multilingual-MiniLM-L12-v2` en fp32 con ONNX Runtime 1.30.0 (MIT). Se carga la primera vez que se usa, procesa los textos de 32 en 32 y los corta a 128 tokens.
- **Dónde está el modelo:**
  - **En Docker:** la imagen de la API descarga `model.onnx` y `sentencepiece.bpe.model` al construirse (`ADD --checksum`), con el commit de Hugging Face fijado (`e8f8c21`) y el SHA-256 comprobado.
  - **En local:** `scripts/descargar-modelo-embeddings.ps1` lo deja en `models/` (ignorado por git y por Docker).
  - **Configuración:** `Embeddings:Provider` es `Fake` por defecto y `Onnx` en `docker-compose.yml` (`EMBEDDINGS_PROVIDER`).
  - `POST /embeddings/similarity` devuelve la similitud de dos textos, para probarlo a mano.
- **Tests:** 19 nuevos (854 en total). Los 6 que usan el modelo se saltan si no está. Comparan con una referencia calculada en Python (`tests/fixtures/embeddings/generar_referencia.py`: tokenizador de Hugging Face y sentence-transformers 6.1.0 con los pesos originales), con 14 textos en español e inglés, espacios, tildes, caracteres de ancho completo, emojis y un texto de más de 128 tokens, y comprueban el relleno, los lotes y el corte a 128 tokens.
- **Resultados:**
  - **Fidelidad:** los mismos ids de tokens que Hugging Face en los 14 casos; diferencia máxima con los vectores de sentence-transformers de 9,4·10⁻⁷ (el redondeo de la referencia) y coseno mínimo de 1,0000000.
  - **Similitudes:** el mismo requisito en español y en inglés, 0,888 y 0,839; reservar frente a cancelar una reserva, 0,294; reservar frente a exportar un informe o el tiempo de respuesta, 0,063 y 0,091. Es una primera idea para el umbral del paso 87, no una calibración.
  - **Velocidad (CPU del portátil):** la primera llamada, con la carga del modelo, unos 6 s; 500 textos de unos 30 tokens, unos 6,4 s.
  - **En Docker:** imagen construida con otra etiqueta y probada en un contenedor aparte, sin tocar los que estaban en marcha. `POST /embeddings/similarity` da en Linux lo mismo que en Windows (0,888 y 0,063). La imagen de la API crece unos 530 MB: 475 del modelo y unos 55 de las bibliotecas nativas de ONNX Runtime para Linux.
- **Decisiones del autor:**
  - el modelo en fp32 (470 MB), no el cuantizado en int8 (120 MB), para dar los mismos vectores que la referencia de Python;
  - los tests que necesitan el modelo se saltan si no está, también en GitHub Actions, que no lo descarga.
- **Cambios de criterio:** ninguno.
- **Notas:**
  - dos problemas encontrados al probar la imagen y corregidos: un `ADD --chmod` remoto aplica el modo también a las carpetas que crea, que quedaban sin permiso de entrada (`drw-r--r--`). Ahora el modelo se descarga en una etapa propia y se copia con los permisos corregidos. Además, ONNX Runtime traía sus bibliotecas nativas de todas las plataformas (unos 240 MB), y la imagen solo conserva las de Linux;
  - el aviso de vulnerabilidad de `System.Security.Cryptography.Pkcs` 10.0.12 al compilar ya salía antes de este paso; no lo traen los paquetes nuevos;
  - `scripts/descargar-modelo-embeddings.ps1` se guarda con BOM, porque Windows PowerShell 5.1 lee como ANSI los scripts sin él y estropea las tildes.
- **Pendientes:** paso 87, emparejamiento de A y B por significado y calibración del umbral con datos reales.

---

## 19-10-2026, 11:00 (sesión)

**Resumen para la bitácora (19-10-2026, hito 17, paso 87: emparejamiento de A y B por significado y umbrales calibrados)**

- **Qué se hizo:**
  - **Emparejamiento sin LLM** (`Concilia.Core/Matching/ProposalMatcher`):
    - cada elemento de A se compara con todos los de B y al revés, y se une con el más parecido;
    - el par es «mismo», «parecido» o «distinto» según dos umbrales, y varios elementos pueden unirse con el mismo, como hace el árbitro;
    - el texto comparado es la pregunta, el texto del requisito o «título + como… quiero… para…» de la historia;
    - lo que juntó el árbitro sale de su `de`, con el orden de las propuestas del plan.
  - **`GET /jobs/{id}/matching`** (también con `?same=&similar=`): los pares, su similitud, su nivel y si el árbitro los juntó, más los recuentos y el acuerdo con el árbitro. La lectura de las propuestas de A y B que hacía el informe pasa a `JobProposals`, compartida por los dos.
  - **Scripts reproducibles** en `scripts/calibracion-embeddings/`, que leen la API en marcha:
    - `muestra.cs` saca la muestra para etiquetar, con semilla fija;
    - `calibrar.cs` calcula los resultados y escribe `docs/calibracion-embeddings/resultados.md`.
  - **Arreglo del paso 86** (commit propio): la web (nginx y Vite) no reenviaba `/embeddings` a la API.
  - **Contenedores:** se reconstruyeron la API y la web sin ninguna tarea en marcha; la imagen ya lleva el modelo.
- **Decisiones del autor:**
  1. **Dos umbrales**, no uno. Entre los dos, la franja «parecido»: se parece pero no es lo mismo, y es la candidata a «discrepancia grave» en el paso 88.
  2. **Calibrar solo con los proyectos ficticios:** banco de alimentos, clínicas veterinarias (con los arbitrajes de SOL y LUNA del experimento) y ReservaSalas.
  3. **Cómo calibrar: la opción D.** Se explicaron cuatro opciones antes de elegir:
     - A, un árbitro con calibración y comprobación separadas;
     - B, el consenso de varios árbitros;
     - C, una muestra etiquetada por el autor;
     - D, C para fijar los umbrales y B para comprobarlos.

     Se descartó calibrar solo con el árbitro porque es circular: los embeddings sirven para comprobarlo.
  4. **Criterio de etiquetado** (aclarado a petición del autor): lo que cuenta es lo que dicen, no el tema. Dos textos del mismo tema que dicen cosas distintas son «distinto». Escrito con ejemplos inventados en `docs/calibracion-embeddings/README.md`.
  5. **Umbrales fijados: «lo mismo» desde 0,90 y «parecido» desde 0,70.** La calibración proponía 0,90 y 0,71, los centros de los intervalos óptimos 0,89–0,92 y 0,70–0,72. Con 0,70 los resultados no cambian. Quedan en `Embeddings:SameThreshold` y `Embeddings:SimilarThreshold`.
- **Muestra:** 48 pares, 8 por tramo de similitud entre 0,4 y 1,0, con las tres fases por turnos y el texto de A unas veces primero y otras segundo. Por proyecto, 31 de clínicas, 15 del banco de alimentos y 2 de ReservaSalas; por fase, 18 preguntas, 16 historias y 14 requisitos. El autor los etiquetó sin ver la similitud ni lo que hizo el árbitro: 9 «mismo», 17 «parecido» y 22 «distinto».
- **Resultados** (`docs/calibracion-embeddings/resultados-y-decision.md`):
  - **Embeddings frente al autor:**
    - 37 de 48 pares coinciden con las tres etiquetas (77 %): preguntas 17 de 18, historias 12 de 16 y requisitos 8 de 14;
    - «mismo» frente al resto, 85 %; «distinto» frente al resto, 88 %.
  - **Frente al consenso de los árbitros de clínicas** (5 arbitrajes del catálogo, 3 de SOL y 2 de LUNA; 6 de las preguntas, 3 y 3). Consenso «juntar» es al menos el 80 % de los árbitros; «no juntar», como mucho el 20 %.
    - De lo que se junta, los embeddings ven «mismo o parecido» el 99 % en el catálogo (246 de 248) y el 82 % en las preguntas (9 de 11).
    - De lo que no se junta, ven «distinto» el 90 % en las preguntas, pero solo el 11 % en el catálogo, donde casi todo cae en la franja «parecido».
  - **El árbitro frente al autor (primera medida frente a un criterio humano):** juntó 9 de 9 «mismo», 12 de 17 «parecido» y 2 de 22 «distinto».
  - **Acuerdo por elemento con el árbitro** («¿está también en la otra propuesta?») en los 9 trabajos originales de los proyectos ficticios: 89 % (937 + 73 de 1.129 elementos).
  - **Referencia del experimento del sesgo:** en clínicas, solo en B según los embeddings hay 8 preguntas, 1 requisito y 1 historia, frente a 6, 1 y 0 según el árbitro. Las 2 preguntas de diferencia tienen similitud 0,62 y 0,64 y el árbitro las juntó. Confirma, sin LLM, que casi todo lo que propone B ya está en A. Añadido a `docs/experimento-sesgo-arbitro.md`.
  - **Dónde fallan los embeddings:**
    - textos con casi las mismas palabras que dicen otra cosa (0,91 con dos requisitos de integración que el autor vio distintos; el árbitro también los juntó);
    - lo mismo en estilo telegráfico (0,69).
- **Cambio de criterio:** el acuerdo con el árbitro contaba un elemento como presente en la otra propuesta solo si su par era «mismo». Ahora cuenta también «parecido», porque los datos muestran que el árbitro también junta lo parecido, conservando el detalle de cada uno. Así es coherente con «solo A» y «solo B», que son los «distinto».
- **Decisión abierta acotada, no cerrada:** quedan fijados los umbrales del emparejamiento. Cómo marcan la «discrepancia grave» se decide en el paso 88; la candidata es la franja «parecido».
- **Tests:** 10 nuevos del emparejamiento y la comprobación del endpoint en el test del flujo completo. 864 en total.
- **Pendientes:**
  - paso 88, árbitro con embeddings, que necesita decidir cómo marca la discrepancia grave;
  - **decidido por el autor después de la sesión:** el emparejamiento entra en el informe por trabajo y en el CSV del proyecto en el hito 20, paso 100, no ahora, porque calcularlo en cada informe cuesta unos segundos por trabajo. Anotado en el plan.

---

## 19-10-2026, 12:00 (sesión)

**Resumen para la bitácora (19-10-2026, hito 17, paso 88: árbitro con embeddings, prompts v0.10)**

- **Qué se hizo:**
  - **Emparejamiento para el árbitro:** antes de llamar al árbitro, la plataforma empareja por significado las dos propuestas (`ArbiterMatching`, con los umbrales 0,90 y 0,70 de la configuración). Le pasa el resultado en `input/emparejamiento.txt` (`MatchingFile`), con los números de las propuestas para que A y B sigan siendo anónimos: `1:RF-003 2:RF-001 mismo 0.94`, `… parecido 0.78` o `1:RF-020 sin-par`. Lo lee entero, como las propuestas, y la plataforma comprueba la lectura.
  - **Prompts v0.10** de los tres árbitros: el paso 1 de §2 es «parte del emparejamiento» (los «mismo» se unen, los «parecido» los decides tú, los «sin par» solo se unen si de verdad son lo mismo, y puedes apartarte si la fuente lo justifica, diciéndolo en `explicacion`). En el catálogo y el backlog, además, el aviso de que el emparejamiento no detecta contradicciones. Los valores de los umbrales no aparecen en el texto, para que no se desajusten si cambia la configuración.
  - **Desviaciones** (`ArbiterDeviations`): después del árbitro, la plataforma busca dónde unió algo sin nada «mismo» ni «parecido» en la otra propuesta, o dejó en dos elementos distintos un par «mismo». Descartar uno de los dos no cuenta.
    - Se guardan en `resultado-arbitro.json` como `desviaciones`, aparte de la salida del árbitro, que queda tal cual.
    - En los borradores del catálogo y del backlog, esos elementos quedan como discrepancia, con `[Plataforma] …` detrás de la explicación del árbitro.
    - El informe, el CSV (`desviaciones`) y la web las cuentan aparte de las discrepancias del árbitro.
  - **Tests:** 7 nuevos de las desviaciones y del fichero de emparejamiento; el árbitro de las tres fases recibe y lee el emparejamiento; el informe del flujo completo trae el recuento. 871 en total. Los 46 tests de la referencia en Python siguen pasando (el validador no cambia).
- **Decisiones del autor**, entre las opciones que se le explicaron con datos de los 9 trabajos de los proyectos ficticios:
  1. **El emparejamiento es orientativo (b).** Se descartó obligarlo (a), porque los embeddings también se equivocan (M20, 0,91, distintos para el autor) y las reparaciones son caras, y pasarlo solo como pista (c).
  2. **La discrepancia grave es D2:** lo que el árbitro hace en contra de los números, más la discrepancia que marca el propio árbitro, que se mantiene porque los embeddings no ven contradicciones.
     - D1 (toda la franja «parecido» unida) habría marcado 91 de 209 requisitos en el catálogo grande y 51 de 109 historias.
     - D2 se estimó en 0–10 por trabajo, y 21 en el backlog grande.
     - D3 (solo el LLM, como antes) marcaba 0–2.
  3. **Las preguntas reciben el emparejamiento y no marcan nada:** sus desviaciones solo se cuentan en el informe.
- **Cambios de criterio:**
  - sustituye al «árbitro solo con el LLM» de la iteración v0 (08-10-2026);
  - se cierra la decisión abierta del umbral de «discrepancia grave», con los umbrales del paso 87 y las desviaciones del 88.
- **Pendientes:**
  - **prueba real, que lanza el autor:** reconstruir la API y volver a arbitrar 2 o 3 veces el catálogo de clínicas con la v0.10. Comparar el tamaño de la unión (antes 209, 220 y 291 con las mismas propuestas), lo que entra solo de A y de B y las desviaciones, y anotarlo en `docs/evolucion-prompt-requisitos.md` (sección v0.10);
  - después, el hito 18.

---

## 19-10-2026, 12:30 (sesión)

**Resumen para la bitácora (19-10-2026, hito 18, paso 89: correcciones automáticas de formato)**

- **Qué se hizo:** `PlatformFixes`, que corrige sola cuatro errores de formato con una única solución evidente y deja un aviso con su código. Se aplica antes de comprobar cada intento (`PhaseTask.Review`) y a lo que se guarda (`PhaseTask.Clean`), igual que la unión de claves repetidas y la marca `sigue`:
  - **`REF-LINEA`:** un fragmento citado que no existe, cuyo número es una línea de `input/documentacion.txt` con un fragmento del mismo documento, pasa a ser ese fragmento. Con otro documento sigue siendo `REF-FRAG`, con la pista de qué fragmento hay en esa línea.
  - **`TIPO`** (catálogo de A, B y árbitro): si algún prefijo no coincide con su tipo, se toma el tipo como bueno y se renumera por tipo, como hace el borrador. Ningún otro elemento cita los ids propios.
  - **`ARB-FALTA`** (árbitro): un elemento de una propuesta que no está en ningún `de` ni en los descartes se añade al `de` del elemento donde está su par «mismo» de `input/emparejamiento.txt`. Si no tiene par «mismo», o sus pares están en varios elementos, sigue siendo un error. El contexto del validador lleva ahora el emparejamiento.
  - **`FRAGMENTO`** (pantalla del mockup): una pantalla escrita como documento entero se queda con el contenido de su `<body>`, con los `<style>` y `<script>` de su `<head>` dentro de la `<section>` raíz. Se corrige en el propio fichero, con un aviso.
  - **Tests:** 6 nuevos y 2 adaptados (el de la cita con número de línea y el de la pantalla envuelta en `<html>`). 877 en total.
- **Decisiones del autor** (con la recomendación de Claude):
  - las cuatro correcciones, la de `ARB-FALTA` solo con pares «mismo»;
  - los prompts no cambian en este paso, para poder medir por separado el efecto de las correcciones (los del árbitro acababan de cambiar en la v0.10).
- **Fuera del paso:** el JSON mal formado y la salida cortada por el tope, que no tienen arreglo mecánico (paso 90).
- **Cambios de criterio:** se cierran dos decisiones abiertas, corregir las citas que son números de línea y quitar las etiquetas de documento de las pantallas, que antes pedían reparación.
- **En paralelo**, mientras el autor lanzaba los arbitrajes de la prueba del paso 88:
  - `scripts/evaluacion/comparar-arbitrajes.cs` compara los arbitrajes de las mismas propuestas por modelo y versión del prompt;
  - `GET /jobs/{id}/matching` calcula también las desviaciones de los trabajos de antes del paso 88, es decir, lo que la plataforma habría marcado.
- **Pendientes:** terminar la prueba del paso 88 y anotar sus resultados; después, el paso 90 (por decidir).

---

## 19-10-2026, 13:00 (sesión)

**Resumen para la bitácora (19-10-2026, prueba real del paso 88 e hito 17 cerrado)**

- **Qué se hizo:**
  - el autor lanzó 3 nuevos arbitrajes con `SS - GPT-6-SOL` y los prompts v0.10 sobre las mismas propuestas del catálogo del proyecto grande de ejemplo (A 299 requisitos, B 192);
  - se reconstruyó la API con los pasos 88 y 89 cuando terminaron;
  - se compararon con los arbitrajes del experimento del sesgo con `scripts/evaluacion/comparar-arbitrajes.cs`, que ahora solo da por «en curso» un trabajo con una ejecución en cola o en marcha. Tabla en `docs/resultados-arbitro-v0.10/clinicas-veterinarias-catalog-v0.md`.
- **Resultados:**
  - **SOL v0.10:** 3 válidos de 3, unión de 202, 213 y 222 requisitos (media 212,3); solo A 26–37; solo B 1,3 de media; 7,7 desviaciones de media; 0 discrepancias del árbitro; 5, 5 y 11 minutos.
  - **SOL v0.9:** unión de 209, 220 y 291 (media 240); solo B 2,7; las desviaciones que habría marcado la plataforma, 7,0.
  - **LUNA v0.9:** 2 válidos (204 y 209), con 7,5 desviaciones de media.
- **Lectura:**
  - **La unión es más estable** con la v0.10: varía 20 requisitos, frente a 82. Con 3 ejecuciones por versión es una señal, no una prueba.
  - **Las desviaciones no bajan:** el árbitro discrepa de los números en unos 8 requisitos aunque los tenga delante, así que son diferencias de criterio, y justifica que las revise el usuario.
  - **El árbitro no marca ninguna discrepancia propia:** lo que se revisa sale todo de la plataforma.
- **Incidencias:**
  - en la tercera ejecución, el primer intento agotó sus turnos sin escribir la salida (98 turnos, unos 1,15 M tokens de entrada) y la reparación la escribió;
  - los intentos válidos no tienen dato de consumo, porque se detuvieron al compactar con la salida escrita (paso 95);
  - un arbitraje de LUNA del 16-10 sigue sin fecha de fin, porque la API se reinició durante él (paso 91).
- **El hito 17 queda completado.**
- **Pendientes:**
  - más repeticiones para confirmar la estabilidad;
  - el intento que agotó los turnos (relacionado con el paso 92);
  - el consumo de las ejecuciones detenidas (paso 95), que impide comparar el coste de las versiones;
  - la petición del autor de una tabla de coste en tiempo y dinero por fase y versión.

---

## 19-10-2026, 13:05 (sesión)

**Resumen para la bitácora (19-10-2026, hito 18, paso 95, y coste en tiempo y dinero)**

- **Petición del autor:** una tabla con el coste en tiempo y en dinero de las fases del proceso, antes y después de cada cambio (por ejemplo, de los embeddings), para justificar los cambios del TFG también por su coste.
- **Decisiones del autor:**
  - **precios** de la pasarela LiteLLM (captura de su configuración), en dólares por millón de tokens: SOL y SOL 6.1, 2 de entrada y 10 de salida; LUNA, 0,10 y 0,50;
  - **estimar como se pueda** las ejecuciones sin dato (paso 95, adelantado), siempre que no se salte nada necesario. No depende de los pasos 90–94;
  - **comparar sobre el proyecto de clínicas veterinarias** y, si otro proyecto tiene la misma fase en varias versiones, usarlo también;
  - **medir el tiempo de CPU de los embeddings;**
  - **el mockup cuenta como coste**, porque ahora se hace con SOL por la pasarela;
  - el script, las tablas, el antes y el después y poder regenerarlo, como proponía Claude.
- **Qué se hizo:**
  - **`UsageEstimator`** (Core):
    - separa los intentos de la consola guardada de cada ejecución (las reparaciones publican en la del primer intento, con «[reintento]»);
    - reconstruye el contexto turno a turno, sabiendo que cada llamada vuelve a enviarlo entero: cada Read suma las líneas de su tramo (leídas de la carpeta de la ejecución), cada Write el fichero escrito y cada texto su longitud, y una compactación envía el contexto una vez y lo deja en un resumen;
    - convierte el resultado en tokens con `a·turnos + b·caracteres`;
    - 7 tests.
  - **`scripts/evaluacion/ajustar-estimador.cs`:** ajusta los coeficientes por mínimos cuadrados con las 125 ejecuciones con dato real y consola, por separado para el mockup (97) y las fases (28), y mide el error dejando cada ejecución fuera de su ajuste. Error típico por ejecución: 5 % y 9 % (mockup, entrada y salida) y 9 % y 20 % (fases). Error del total: −0,7 % y −1,0 %, y −3,5 % y −5,1 %. Resultado en `docs/costes/estimador.md`.
    - En el prototipo, la simulación sin compactaciones no servía para las fases (error del total del +60 %). Con ellas, el error bajó al −3,5 %.
  - **Informe:** cada ejecución sin dato lleva su estimación (`estimatedInputTokens`, `estimatedOutputTokens`), el trabajo la suma aparte y el CSV la añade en dos columnas. La web dice cuánto es estimado.
  - **Tiempo de los embeddings** (`ComputeTime`): el de reloj y el de CPU del emparejamiento y de las desviaciones, guardados con cada arbitraje (`emparejamiento` en `resultado-arbitro.json`). Están en el informe, el CSV y `GET /jobs/{id}/matching`.
  - **`scripts/evaluacion/costes.cs` y `precios.json`:** generan `docs/costes/costes.md`, con los precios, cada trabajo de clínicas, el flujo de cada proyecto por fase, el antes y el después (misma fase, mismos modelos, distinta versión del prompt) y el coste por papel y modelo. Los proyectos que no son de ejemplo salen anonimizados, y las ejecuciones del proveedor `Fake` no cuentan.
  - **`docs/costes/README.md`:** el método en palabras sencillas, las conclusiones y los límites.
  - Tests: 884 en total.
- **Resultados:**
  - **el flujo completo** cuesta 22,25 $ y 105 minutos (proyecto grande) y 8,76 $ y 55 minutos (mediano); el mockup es el 69 % y el 74 % del coste;
  - **B (LUNA)** es el 0,5 % del coste del flujo grande, frente al 12 % de A;
  - **el árbitro del catálogo grande con SOL:** a la primera, v0.10 cuesta unos 1,40 $ (unos 414.000 tokens de entrada, estimados) y v0.9 entre 1,58 y 1,98 $. La media de v0.10 (2,44 $) sube por la ejecución con reparación (4,53 $);
  - **el emparejamiento** cuesta unos 13 s de reloj, unos 54 s de CPU y 0 $.
- **Correcciones del script durante la revisión:**
  - no mezclar en el antes y el después árbitros de modelos distintos (SOL y LUNA en la v0.9 daban una media engañosa);
  - excluir las ejecuciones del proveedor `Fake`;
  - poner «sin precio» en los mockups de la suscripción;
  - medir aparte el emparejamiento de los arbitrajes v0.10 anteriores a la medición.
- **Pendientes:**
  - volver a ajustar el estimador cuando haya muchas más ejecuciones;
  - regenerar `costes.md` tras cada medición;
  - siguen el paso 90 y los demás pasos por decidir del hito 18.

---

## 19-10-2026, 14:00 (sesión)

**Resumen para la bitácora (19-10-2026, hito 18 terminado: pasos 90 a 94, prompts v0.11)**

- **Petición del autor:** acabar el hito 18 entero. Claude explicó a la vez las decisiones de los pasos 90 a 94, con opciones y datos, y el autor eligió todo como se recomendaba.
- **Paso 91, trabajos interrumpidos** (commit propio): al arrancar, `InterruptedJobs` marca como fallidas las ejecuciones a medias y cierra sus trabajos con un resultado «Interrumpido: la API se reinició…», sin relanzarlos. Un mockup interrumpido se puede reanudar. Solo toca lo creado antes del arranque, porque la API puede aceptar un trabajo nuevo mientras limpia. Sale de `JobWorker` a una clase propia con su test, que no se podía probar con `ExecuteUpdateAsync` en la base en memoria.
- **Paso 92, compactar sin escribir** (commit propio):
  - el runner detiene una ejecución en su segunda compactación si no ha escrito su salida (`CompactingBeforeOutput`), y `RetryRunner` la repite una vez desde cero, como una perdida por inactividad (una sola repetición por tarea entre las dos causas);
  - datos: compactar una vez antes de escribir pasó 4 veces y 3 acabaron bien; el árbitro del 19-10 compactó 6 veces en 98 turnos y unos 1,15 M tokens sin escribir;
  - fixture sintético nuevo.
  - **Incidencia:** el commit se hizo con un test en rojo (el que cuenta los fixtures), porque la orden encadenaba el commit al código de salida de `tail` y no al de los tests. Se arregló en el commit siguiente, y desde entonces el commit depende del código de salida de `dotnet test`.
  - También se quitó de dos tests la comprobación del tiempo transcurrido, que fallaba con la máquina cargada y no aportaba nada: el mensaje ya demuestra que la ejecución se detuvo y no agotó el tiempo.
- **Paso 90, reparar editando:**
  - la revisión de un intento puede pasar ficheros y herramientas al siguiente (`AttemptReview.RetryFiles` y `RetryTools`);
  - la de las fases deja la salida anterior en su fichero, ya revisada por la plataforma (con sus correcciones) y con un elemento por línea;
  - cada error que empieza por el id de un elemento lleva su línea (`ARB-FALTA` no, porque su id es de una propuesta);
  - la reparación recibe Edit, y un Edit cuenta como escritura para el runner;
  - el anexo v0.11 ya no lleva `<salida_previa>`; `{{SALIDA_PREVIA}}` es una nota de dónde está y cómo corregirla, y las notas del mockup dicen que se corrija con Edit;
  - `FakeProvider` reconoce ahora una reparación por el título del anexo.
- **Paso 93, sugerencias prudentes:**
  - **aprobar:** `AcceptSuggestions` solo aprueba las sugerencias con base `documentacion`; si todas son suposiciones, lo dice. El botón de la web dice cuántas aprueba;
  - **prompt:** una decisión del cliente se sugiere como «A decidir por el cliente:» con las opciones, y ante la duda la base es suposición;
  - **catálogo:** la vista del catálogo trae las preguntas respondidas con una suposición de la IA aceptada tal cual (`QuestionRules.IsAcceptedGuess`; una editada por el usuario no cuenta). La web marca los requisitos que las citan («Suposición de la IA») y tiene un filtro;
  - **informe:** cuenta esos requisitos (`basados_en_suposiciones` en el CSV);
  - no bloquea la validación.
- **Paso 94, estilo del mockup:** `StyleDirections`, 8 direcciones de estilo concretas (paleta, tipografía, navegación, densidad, formas). Cada proyecto recibe la suya por su id, guardada en el plan del mockup para que reanudar no la cambie, y el §5 pide adaptarla al sector y a los usuarios. Con `.zip` no cambia nada, y los planes anteriores siguen con el texto de antes.
- **Prompts v0.11:** `PromptVersion` sube a v0.11. CHANGELOG, README de los prompts y sección v0.11 de la evolución, con los resultados pendientes.
- **Tests:** 890 (6 se saltan sin el modelo de embeddings). Los 46 de la referencia en Python siguen pasando.
- **Cambios de criterio:**
  - la reparación ya no lleva la salida previa;
  - «Aprobar todas» ya no aprueba las suposiciones;
  - sin `.zip`, el mockup ya no es «sobrio y legible» por defecto;
  - se cierran las decisiones abiertas de los pasos 90, 91, 92 y 93.
- **Pendientes:**
  - las pruebas reales del hito, que lanza el autor: el flujo completo del proyecto grande sin errores internos ni reparaciones que no caben (unos 22 $ y 2 horas), y dos mockups sin `.zip` con estilos distintos;
  - medir la v0.11 y regenerar las tablas de coste;
  - después, el hito 19.

---

## 20-10-2026, 09:25 (sesión)

**Resumen para la bitácora (20-10-2026, guía para ejecutar el proyecto desde cero)**

- **Qué se hizo:**
  - a petición del autor, la sección «Puesta en marcha» del README pasa a ser «Ejecutar el proyecto desde cero», una guía paso a paso para un ordenador sin nada instalado: instalar Git y Docker Desktop (con WSL 2 en Windows), clonar, crear `.env` con solo `POSTGRES_PASSWORD`, arrancar con `docker compose up --build -d` y comprobarlo, una primera prueba en modo simulado con los ficheros de `ejemplos/mediano-banco-de-alimentos/`, conectar los modelos reales, parar, arrancar, actualizar y borrar los datos, y una tabla de problemas frecuentes;
  - se mantiene la parte de desarrollo sin Docker;
  - se explicó al autor para qué sirve cada script nuevo: ninguno tiene que lanzarlo él. Los de calibración ya se usaron; los de evaluación y costes los lanza Claude tras cada medición; la descarga del modelo solo hace falta fuera de Docker. Sirven también para que el tribunal pueda repetir los resultados.
- **El repositorio pasa a ser público** (autor, 20-10-2026): el README da la dirección real para clonarlo (<https://github.com/carlosalejoss/Concilia>). Se revisaron los ficheros y todo el historial de git en busca de claves, direcciones internas y ficheros `.env`, y no hay ninguno; solo aparece la contraseña de ejemplo del README.
- **Auditoría del repositorio público** (petición del autor): revisión de los 631 ficheros y de todo el historial de git (183 commits, incluidos los ficheros borrados).
  - **Sin problemas:**
    - ni claves, tokens, contraseñas ni cadenas de conexión;
    - nunca se han subido `.env`, `data/`, `memoria/` ni `models/`;
    - los commits usan el correo anónimo de GitHub;
    - no hay rutas con el usuario de Windows;
    - correos y URL son ficticios (`.example`, `.invalid`) o públicos;
    - los datos personales de `ejemplos/` son inventados;
    - los metadatos de los Word, Excel, PowerPoint y PDF de ejemplo son los de las librerías que los generaron;
    - las grabaciones de Claude Code de los tests están saneadas;
    - los documentos internos solo aparecen anonimizados, con cifras agregadas, y ningún nombre de proyecto interno.
  - **A valorar por el autor (riesgo bajo):**
    - tres commits (`e4322e7`, `444c1c9`, `91c6a52`) llevan en su mensaje un enlace a una sesión de Claude Code, que solo puede abrir su dueño. Quitarlo exigiría reescribir el historial y forzar el push, y se desaconseja;
    - el nombre de la empresa, los nombres de los modelos de la pasarela y sus precios por token, que conviene confirmar con la tutora de empresa;
    - el ejemplo del prompt del mockup (socio, TPV y junta) deja ver el dominio del proyecto de prueba del documento C, sin datos;
    - la licencia sigue sin definir.
- **Decisiones:** ninguna nueva.
- **Pendientes:** las pruebas reales del hito 18; después, el hito 19.

## 20-10-2026, 10:00 (sesión)

**Resumen para la bitácora (20-10-2026, hito 19, paso 96: el catálogo a Word y PDF)**

- **Contexto:** esta sesión trabajó a la vez que otra que mide las pruebas reales del hito 18 que lanza el autor. Para no pisarse: sin reconstruir ni reiniciar contenedores, sin lanzar trabajos (solo tests y `Fake`) y con cada fichero añadido al commit uno a uno.
- **Qué se hizo:**
  - `Concilia.Core/Deliverables/Export`:
    - `CatalogExport` arma una vez el contenido del documento a partir del catálogo guardado, los fragmentos del plan del trabajo que lo generó y las preguntas del proyecto;
    - `CatalogDocx` lo escribe en Word con DocumentFormat.OpenXml, que ya estaba en el proyecto;
    - `CatalogPdf` lo escribe en PDF con MigraDoc, con IBM Plex Sans embebida (`ExportFonts`).
  - `GET /projects/{id}/catalog.docx` y `.pdf` (`ExportEndpoints`), que solo leen. En la web, «Word» y «PDF» en la barra del catálogo, ocultos mientras hay cambios sin guardar.
  - Tests: 7 nuevos, más la descarga en el flujo completo (897 en total, todos correctos). El `.docx` pasa `OpenXmlValidator` sin errores y el PDF se vuelve a leer con PdfPig.
  - Comprobado a mano: Word abre el `.docx` del catálogo de ReservaSalas (5 páginas, 18 títulos en el panel de navegación). Un catálogo de 250 requisitos sale en unos 20 ms en Word y 0,3 s en PDF.
- **Decisiones del autor** (todas como recomendaba Claude):
  - PDF con PDFsharp + MigraDoc. Descartadas QuestPDF (licencia gratis solo por debajo de 1 M$ de ingresos), LibreOffice en la imagen (unos 500 MB) e imprimir desde el navegador (sin tests).
  - El texto de las fuentes y las preguntas con su respuesta, en dos anexos y una sola vez cada uno, no junto a cada requisito.
  - Se puede exportar el borrador, con «BORRADOR» en la portada y el pie.
  - Con las marcas «Suposición de la IA» y «Discrepancia sin revisar»; sin el origen A/B ni la explicación del árbitro.
- **Cambio de criterio:** al implementarlo apareció que PDFsharp y MigraDoc pasaron a AGPL-3.0 en la versión 6.5.0 (14-10-2026). Se preguntó al autor, que eligió quedarse en la 6.2.4, la última MIT, fijada en el `.csproj` con un comentario para que nadie la actualice. La alternativa era escribir el PDF con PdfPig (Apache 2.0, ya en el proyecto), pero con unas 150 líneas propias de maquetación.
- **Observado, sin tocar:** `dotnet build` avisa de vulnerabilidades en `System.Security.Cryptography.Pkcs` 10.0.12. El aviso ya existía, porque lo traen MimeKit y MsgReader; MigraDoc depende de la misma versión.
- **Pendientes:**
  - ~~probar las descargas en Docker~~: hecho el mismo día, con permiso del autor y `GET /jobs/active` en 204. Se reconstruyeron la API y la web. Clínicas (209 requisitos) da 62 páginas en PDF y 59 en Word, y el banco de alimentos (100), 28 páginas; ambos en menos de 1 s. La fuente va embebida, los acentos salen bien, la hora es la peninsular y los `.docx` pasan el validador; Word abre el de clínicas;
  - pasos 97 (backlog a Gherkin) y 98 (CSV para Jira y Azure DevOps).

---

## 20-10-2026, 10:25 (sesión)

**Resumen para la bitácora (20-10-2026, prueba real del hito 18: el catálogo falla por un error del paso 92, corregido)**

- **Prueba real del hito 18**, en un proyecto nuevo con los ficheros del proyecto grande de ejemplo («Clinicas Veterinarias v0.11», prompts v0.11):
  - **preguntas:** 63, y las 63 sugerencias salieron como suposición, 40 de ellas «A decidir por el cliente». Es lo esperado: las preguntas existen porque la documentación no las resuelve;
  - **respuestas:** a petición del autor, solo para la prueba, Claude escribió una respuesta concreta en las 32 que seguían sin decidir (inventando algunos valores, por ejemplo precios y pesos) y aceptó tal cual la única propuesta pendiente. Quedan 39 «ia-editada», 23 «ia» (tal cual) y 1 «usuario»;
  - **catálogo:**
    - A (SOL) terminó a la primera;
    - B (LUNA) necesitó una reparación, y **la reparación editando funcionó**: leyó solo las dos líneas con el error, las corrigió con Edit y gastó unos 42.000 tokens de entrada y 465 de salida, sin reescribir el catálogo;
    - **el árbitro falló dos veces**, detenido por «compactar por segunda vez sin haber escrito la salida». El trabajo falló sin resultado.
- **Causa: un error del paso 92.** El runner contaba los avisos `status: compacting`, y Claude Code da dos por la misma compactación antes de su `compact_boundary` (secuencia `SS` en las dos ejecuciones; las compactaciones de verdad salen como `SB`). Así cortó el árbitro en su **primera** compactación, que la regla permite. El árbitro del catálogo grande lee las dos propuestas, el emparejamiento y casi toda la documentación, y suele compactar una vez.
- **Corrección:** un aviso solo abre una compactación nueva cuando la anterior ha terminado (`compactionInProgress`). Fixture `synthetic-compacta-una-vez.jsonl` y su test, en el que dos avisos seguidos no detienen la ejecución.
  - La corrección se probó sola en un *worktree* aparte (892 tests y 6 saltados, sin el modelo de embeddings), porque la carpeta del repositorio tiene cambios sin commit de la otra sesión (hito 19). El commit incluye solo los ficheros de esta corrección.
- **Coste perdido** por el fallo: los dos intentos del árbitro, estimados en unos 620.000 tokens de entrada (unos 1,3 $).
- **Pendientes:** reconstruir la API sin tareas en marcha y volver a lanzar el catálogo; después, el backlog y el mockup de la prueba, y el mockup del banco de alimentos.

---

## 20-10-2026, 10:31 (sesión)

**Resumen para la bitácora (20-10-2026, documentación de la API con Swagger, a petición del autor)**

- **Petición del autor:** un Swagger completo y cuidado con toda la información de la API, que se actualice solo cuando cambie o crezca la API.
- **Qué se hizo:**
  - `Concilia.Api/OpenApi/ApiDocumentation.cs`: el documento OpenAPI 3.1 con `Microsoft.AspNetCore.OpenApi` (`/openapi/v1.json`), con portada en Markdown (qué es Concilia, el flujo con sus endpoints y las convenciones: tareas en segundo plano con `202`, una tarea cada vez, errores como *ValidationProblem*, enumerados como texto) y 10 grupos (`ApiTags`) en el orden del flujo. Swagger UI en `/swagger` con enlaces directos, filtro, duración de cada petición y «Try it out» abierto.
  - Los 42 endpoints, documentados junto a su código: un `MapGroup("")` con su grupo por fichero, `WithSummary`, `WithDescription`, `Produces<T>` por respuesta y `[Description]` en parámetros y campos de las peticiones. `LaunchesJob()`, `ChangesQuestion()` y `ChangesDeliverable()` reúnen las respuestas que se repiten.
  - Dos transformaciones del documento: sin `servers` (detrás de nginx saldría el contenedor `api`, y «Try it out» fallaría) y los números como números (ASP.NET Core también los lee como texto y el generador los describía como «integer o string»).
  - Cambios pequeños en el código para que el documento se lea bien: `/health` y `/embeddings/similarity` devuelven un record (`HealthView`, `SimilarityView`) en lugar de un objeto anónimo, con el mismo JSON, y `Rearbitration.Request` pasa a `RearbitrationRequest`.
  - Estilo (`swagger-ui.css`, incrustado en la API): la paleta y la fuente de la web, la marca de Concilia en la barra y un color por método (GET azul de A, POST verde de validación, PUT ciruela de B, DELETE rojo). Swagger UI trae modo oscuro propio; la hoja redefine las variables en `html.dark-mode` y empieza cada regla por `html:root` para pesar lo mismo que las reglas oscuras de Swagger UI y ganarles por ir después. Comprobado con capturas de Edge sin ventana en los dos modos.
  - `/swagger` y `/openapi` pasan por nginx (Docker) y por el proxy de Vite; `launchSettings.json` abre `/swagger` al arrancar la API.
  - Copia en el repositorio: cada compilación en Debug escribe `docs/api/openapi.json` con `Microsoft.Extensions.ApiDescription.Server`, que arranca la aplicación sin servir y le pide el documento (unos segundos más por compilación). En Release no, y tampoco en Docker ni en GitHub Actions.
  - `OpenApiDocumentTests` (5 tests): toda operación tiene grupo declarado, resumen y respuesta 2xx que dice qué devuelve (salvo `204`); todos los endpoints de la API están en el documento; cada grupo tiene descripción y se usa; la copia de `docs/api/` coincide con la API (en CI, que compila en Release, avisa de un cambio subido sin la copia); y Swagger UI se sirve con el estilo. 903 tests, todos correctos, también los de la documentación en Release.
- **Decisiones (de Claude, a revisar por el autor):**
  - Swagger UI, como pidió el autor, y no Scalar ni Redoc. `Swashbuckle.AspNetCore.SwaggerUI` 10.2.3 (MIT) solo como interfaz, sobre el generador oficial de .NET 10; la 10.3.1 tenía un día.
  - Las descripciones van en el código de cada endpoint y no en comentarios XML: con lambdas el generador no los lee, y pasar a métodos con nombre habría cambiado los 42 endpoints.
  - La documentación de la API se publica sin autenticación, como el resto de la API.
  - Nueva regla en CLAUDE.md: cada endpoint nuevo o cambiado se documenta junto a su código y se sube con su `docs/api/openapi.json`.
- **Observado, sin tocar:** sigue el aviso de vulnerabilidades de `System.Security.Cryptography.Pkcs` 10.0.12 al compilar.
- **Pendientes:**
  - ver `/swagger` en Docker cuando no haya tareas en marcha y el autor permita reconstruir la API y la web;
  - los textos propios de Swagger UI («Try it out», «Filter by tag») siguen en inglés.

---

## 22-10-2026, 09:10 (sesión)

**Resumen para la bitácora (22-10-2026, prueba real del hito 18: el catálogo, relanzado, funciona)**

- **Catálogo relanzado** en «Clinicas Veterinarias v0.11» tras la corrección del paso 92. Terminó bien en 17 minutos:
  - **A (SOL):** bien a la primera.
  - **B (LUNA):** citó `DOC-14#F057`, que no existe. La corrección `REF-LINEA` no actuó, con razón: la línea 57 es de otro documento (DOC-01). La reparación editando corrigió solo esa línea (unos 42.000 tokens de entrada y 700 de salida).
  - **Árbitro, primer intento:** leyó 21 tramos de documentación, compactó una vez (`SSB`: los dos avisos de la misma compactación ya no lo cortan), leyó 13 tramos más y empezó a compactar por segunda vez sin haber escrito. Se detuvo, como debe, con unos 716.000 tokens de entrada estimados.
  - **Árbitro, repetición desde cero:** escribió el catálogo, pero dejó 2 requisitos de A sin clasificar (`ARB-FALTA`). La corrección automática no actuó porque no tenían un par «mismo» claro.
  - **Árbitro, reparación editando:** dos Edit, con 247.000 tokens de entrada y 4.700 de salida. Es la primera vez que la reparación de un árbitro de catálogo grande cabe en 128k: era el problema principal del hito 18.
- **Resultado:**
  - 235 requisitos (160 de ambas propuestas, 75 solo de A, 0 solo de B) y 4 descartados;
  - **12 discrepancias, todas de la plataforma** (desviaciones del emparejamiento) y ninguna del propio árbitro;
  - **55 requisitos marcados como «Suposición de la IA»**, a partir de las 23 respuestas aceptadas tal cual;
  - emparejamiento de 12,5 s (45,6 s de CPU).
- **Coste:**
  - el catálogo, unos 3,9 $ frente a 2,70 $ con la v0.9, porque el árbitro consulta casi toda la documentación aunque el prompt le dice que no;
  - las preguntas, 0,94 $ frente a 2,31 $;
  - el catálogo fallido del 20-10, unos 2,1 $ más.
- **Tablas de coste regeneradas.** El script reconoce ahora como proyecto de ejemplo uno cuyo nombre empieza por el de un ejemplo («Clinicas Veterinarias v0.11»), en vez de anonimizarlo.
- **Documentación:** resultados parciales de la v0.11 en la evolución del prompt y en la trazabilidad.
- **Mejora candidata** para la próxima versión de los prompts: que el árbitro consulte menos documentación.
- **Pendientes de la prueba:** el backlog (en marcha), el mockup sin `.zip` de este proyecto y el del banco de alimentos; al final, regenerar las tablas y cerrar el hito 18.


## 22-10-2026, 09:15 (sesión)

**Resumen para la bitácora (22-10-2026, hito 19, pasos 97 y 98: el backlog a Gherkin y a CSV)**

- **Contexto:** continúa la sesión del 20-10 (paso 96), otra vez a la vez que la que mide las pruebas reales del hito 18. Sin reconstruir contenedores ni lanzar trabajos, y con cada fichero añadido al commit uno a uno.
- **Hecho después del 20-10:** con permiso del autor y `GET /jobs/active` en 204, se reconstruyeron la API y la web y se comprobaron las descargas del catálogo en Docker (anotado en la entrada del 20-10). El autor comprobó en el navegador que el Word y el PDF se descargan bien, y se subieron a GitHub los commits pendientes, entre ellos los de la otra sesión.
- **Decisiones del autor (22-10):**
  - Gherkin con las palabras clave siempre en inglés y el texto tal cual (Claude recomendaba las del idioma del proyecto); todos los `.feature` en un `.zip`.
  - Un CSV por herramienta, Jira y Azure DevOps; en Azure DevOps, el proceso Agile.
- **Paso 97** (commit `b3b2a5e`):
  - `BacklogExport` arma una vez el contenido del backlog para los formatos de exportación;
  - `BacklogGherkin` escribe un `.feature` por épica: épica → `Feature`, historia → `Rule` con su narrativa y sus tareas, criterio → `Scenario`, con los ids como etiquetas. Cada fichero se comprueba con el analizador oficial (`Gherkin` 42.0.1, MIT) antes de entregarlo;
  - **descubierto al probar el analizador:** no rechaza nunca una línea de texto libre, pero `Scenario: …`, `Rule: …` o `Background: …` abren otro elemento, `@…` se vuelve etiqueta y `# …` desaparece como comentario. Esas líneas llevan «- » delante. `Parser.Parse(string)` toma el texto como una ruta de fichero: hay que pasarle un `StringReader`;
  - `GET /projects/{id}/backlog-gherkin.zip` y «Gherkin» en la barra del backlog. El nombre de fichero sin acentos pasa a Core (`ExportFiles.Slug`).
- **Paso 98:**
  - `BacklogCsv`: el CSV de Jira, con `Issue ID`/`Parent ID`, `Epic Name` y `Labels` repetidas, y el de Azure DevOps, con `Title 1/2/3`, `Acceptance Criteria` en HTML y `Tags`. Separados por comas, con todo entre comillas y en UTF-8 sin BOM;
  - en el HTML de Azure DevOps solo se escapan `&`, `<` y `>`: `WebUtility.HtmlEncode` convertía cada acento en una entidad numérica;
  - `GET /projects/{id}/backlog-jira.csv` y `backlog-azure-devops.csv`, y «CSV Jira» y «CSV Azure DevOps» en la barra del backlog.
- **Tests:** 910, todos correctos (5 de Gherkin y 2 de CSV nuevos, y las tres descargas en el flujo completo). Un test del runner (`Compacting_after_writing_the_output_stops_the_run_at_once`) falló una vez y pasó en tres repeticiones y en la batería completa: parece sensible al tiempo con la máquina cargada.
- **Pendientes:**
  - que el autor importe los dos CSV en un Jira y un Azure DevOps de verdad (hacen falta cuentas, por ejemplo las gratuitas): es lo único que falta para el «Hecho cuando» del hito 19;
  - probar las descargas del backlog en Docker cuando no haya tareas en marcha y el autor lo permita;
  - después, el hito 20.
- **Revisión tras el parón (petición del autor):** se comprobó el estado (árbol limpio, 910 tests correctos, `openapi.json` al día, la web sin avisos) y se releyó el código de los pasos 97 y 98. Aparecieron tres casos límite que no salen con lo que generan los modelos, pero sí con lo que puede escribir el usuario en un borrador:
  - el CSV de Jira de un backlog sin épicas daba un error 500 (`Max` de una lista vacía); ahora sale solo la cabecera;
  - un título con saltos de línea iba tal cual a `Summary` o `Title`, que no los admiten; ahora va en una línea;
  - un requisito con espacios («RF 001») daba una etiqueta de Jira no válida, y uno solo con espacios, una etiqueta `@` vacía que el analizador de Gherkin rechaza (otro error 500). `BacklogExport` limpia los ids una vez para todos los formatos.
  - 2 tests nuevos (912 en total).


## 22-10-2026, 09:50 (sesión)

**Resumen para la bitácora (22-10-2026, hito 18: backlog de la prueba real y error en la duración de los trabajos interrumpidos)**

- **Contexto:** sigue la prueba real del hito 18 en «Clinicas Veterinarias v0.11» (prompts v0.11, A y árbitro `SS - GPT-6-SOL`, B `SS - GPT-6-LUNA`). El autor lanzó el backlog desde la web y lo validó sin cambios; el mockup está en marcha. A la vez trabaja la otra sesión (hito 19), que ya hizo commit de lo suyo.
- **Backlog, resultados** (informe del trabajo):
  - A propuso 152 historias y B 56; la unión tiene 121 (52 de ambas, 68 solo de A, 1 solo de B) en 13 épicas, con 2 descartadas;
  - 17 discrepancias para revisar: 16 de la plataforma (desviaciones del árbitro respecto al emparejamiento) y 1 del árbitro. Con la v0.9, la plataforma habría marcado 20;
  - sin reparaciones; A, 5 turnos y 3,7 min; B, 5 turnos y 3,0 min; árbitro, 4,1 min;
  - el árbitro escribió el backlog y se detuvo al empezar a compactar, con la salida ya escrita y válida, y se aceptó (regla del 14-10-2026). Por eso no tiene dato de consumo: se estima en 243.000 tokens de entrada y 57.000 de salida;
  - emparejamiento: 7,1 s de reloj y 35,7 s de CPU;
  - coste: 447.072* tokens de entrada y 120.292* de salida, **1,67 $*** y 8 minutos, frente a 1,43 $* y 9 minutos con la v0.9 (* con la parte estimada).
- **Hallazgo: el árbitro recorta los criterios de aceptación en los backlogs grandes.** Contados en todos los backlogs arbitrados:
  - ReservaSalas: A 33, B 27, unión 34;
  - banco de alimentos: A 140, B 66, unión 98 (un 30 % menos que A);
  - clínicas, v0.9: A 193, B 97, unión 109 para 109 historias;
  - clínicas, v0.11: A 237, B 56, unión 121 para 121 historias.
  - En el proyecto grande queda un criterio por historia. Las tareas también quedan en una por historia, aunque ahí A y B ya proponían una. Explicación más probable: el árbitro resume para que todo el backlog quepa en una escritura.
  - No se cambia nada durante la prueba. Queda como **mejora prioritaria**: que el árbitro escriba el backlog por épicas, o que la plataforma cuente los criterios que se pierden y lo marque.
  - En palabras sencillas: con un backlog grande, el árbitro conserva las historias, pero de cada una deja solo una condición de «terminada», y se pierde detalle que A y B habían propuesto.
- **Error de medida encontrado al regenerar las tablas de coste (es del paso 91):**
  - `InterruptedJobs` cierra los trabajos que un reinicio dejó abiertos con la hora del arranque, y el informe medía la duración como «creado → cerrado». Cinco trabajos antiguos, del 13 al 16-10 (dos nuevos arbitrajes, dos mockups y un catálogo), contaban entre 74 y 149 horas; un mockup que trabajó 12 minutos, 101 horas. Los minutos de dos proyectos internos pasaron de 33 a 8.997 y de 1.317 a 14.713 en las tablas del 21-10;
  - **corrección:** un trabajo cerrado por `InterruptedJobs` (lo dice su mensaje) dura hasta la última ejecución que terminó antes del arranque; si no hay ninguna, no tiene duración. Los demás trabajos no cambian. `InterruptedJobs.Seconds` y un test nuevo (913 tests, todos correctos);
  - llega a la API en la próxima reconstrucción, que no se hace con el mockup en marcha; después se regeneran las tablas de coste. Hasta entonces, `docs/costes/costes.md` sigue con esos minutos inflados;
  - queda fuera un caso distinto, ya conocido: un mockup del 14-10 que dura 19 horas porque el equipo se suspendió por la noche con el trabajo abierto.
- **Otra observación de las tablas:** el tiempo del emparejamiento de los nuevos arbitrajes del 19-10, que se mide después (en cada petición del informe), salió ahora de 15,7 a 17,0 s, frente a 15,3–37,0 s en la regeneración anterior: depende de la carga del equipo en ese momento (ahora con el mockup en marcha). Las cifras medidas con el trabajo, las de los trabajos nuevos, no tienen ese problema.
- **Documentación:** resultados del backlog y hallazgo de los criterios en la evolución del prompt (v0.11) y en la trazabilidad; tablas de coste regeneradas con el backlog.
- **Pendientes:** medir y documentar el mockup en cuanto termine; reconstruir la API (con permiso del autor y sin tareas en marcha) y regenerar las tablas; el mockup sin `.zip` del banco de alimentos; cerrar el hito 18.

## 22-10-2026, 10:08 (sesión)

**Resumen para la bitácora (22-10-2026, hito 19 comprobado en Docker)**

- **Qué se hizo:** el autor subió a GitHub los commits de los pasos 97 y 98 y su revisión, reconstruyó la API y la web (`docker compose up --build -d api web`) y comprobó en el navegador que «Gherkin», «CSV Jira» y «CSV Azure DevOps» aparecen en la barra del backlog y descargan.
- **Decisiones:** ninguna nueva.
- **Pendientes:** importar los dos CSV en un Jira y un Azure DevOps de verdad (autor); después, el hito 20.

## 22-10-2026, 10:15 (sesión)

**Resumen para la bitácora (22-10-2026, hito 18: mockup de la prueba real)**

- **Mockup de «Clinicas Veterinarias v0.11»** (prompts v0.11, `SS - GPT-6-SOL` por la pasarela, sin `.zip`), lanzado por el autor tras validar el backlog:
  - 40 pantallas con las 121 historias del backlog validado; página de 1,74 MB (aviso a partir de 2 MB);
  - 41 ejecuciones (diseño y 40 pantallas), **todas válidas a la primera**: 0 reparaciones, 0 compactaciones, ninguna corrección `FRAGMENTO` y ninguna parte que corregir después de juntar las pantallas. Único aviso: `MAPA-PANTALLAS` (más de 25 pantallas). Entre 6 y 8 turnos por ejecución;
  - diseño: 157.645 tokens de entrada, 38.012 de salida, 9,6 min. Pantallas: mediana de 77.498 de entrada (de 68.937 a 244.353), 21.834 de salida (de 14.667 a 53.350) y 2,8 min (de 1,9 a 12,0), hasta 3 a la vez;
  - total: 3.696.191 tokens de entrada y 975.684 de salida, **17,15 $ y 52 minutos**, todos con dato real.
- **Comparación con la v0.9** (mismo proyecto, 15 y 16-10-2026): 38 pantallas con 109 historias, 1,54 MB, 15,46 $ y 73 minutos en dos trabajos, porque una pantalla falló por errores 504 de la pasarela y hubo que reanudar.
  - Por pantalla, 0,43 $ frente a 0,41 $; por historia, 0,14 $ en los dos. El coste sube porque hay más historias, no porque cada pantalla cueste más.
  - Esta vez no hubo fallos de la pasarela.
- **Estilo (paso 94):** al proyecto 33 le toca la dirección 1 de 8, «cálida y cercana». El `.html` la sigue: variables `--crema` y `--terracota`, títulos en serif (Georgia), esquinas de 26 px y navegación con pestañas. El autor: «el diseño del mockup tiene muy buena pinta».
- **Reconstrucción a las 10:05:** la API y la web se reiniciaron con una imagen nueva mientras se medía el mockup, ya terminado (`GET /jobs/active` en 204). No fue desde esta sesión; probablemente la otra, que tenía pendiente probar en Docker las descargas del backlog. La imagen lleva la corrección de las duraciones (commit `f7bcfb1`): el mockup interrumpido que contaba 101 horas cuenta ahora 11,7 minutos.
- **Tablas de coste regeneradas** con el mockup y con las duraciones corregidas: los minutos del proyecto interno 1 pasan de 8.997 a 37, y los del 3, de 14.713 a 1.343. Lo que queda en el 3 es el mockup del 14-10, que siguió abierto mientras el equipo estaba suspendido por la noche: es una limitación ya conocida.
- **Siguiente prueba:** el mockup sin `.zip` del banco de alimentos (proyecto 32), al que le toca la dirección 0, «institucional y sobria», para comprobar que el estilo cambia de un proyecto a otro. Después, cerrar el hito 18.
- **Criterio de cierre del hito 18 en este proyecto:** el flujo completo terminó sin errores internos y todas las reparaciones cupieron. El único fallo, el primer catálogo, se debió al error del paso 92, corregido el 20-10.

## 22-10-2026, 10:15 (sesión)

**Resumen para la bitácora (22-10-2026, contraste de las exportaciones con la web)**

- **Qué se hizo:** se descargaron de la API (solo lectura, sin lanzar tareas) el catálogo y el backlog de los tres proyectos de ejemplo validados (clínicas, banco de alimentos y clínicas v0.11), con sus cinco exportaciones, y un script comparó cada fichero con lo que la API da a la web.
- **Resultado: sin diferencias.**
  - Word: los mismos ids en el mismo orden, todos los textos, tantas marcas de suposición y de discrepancia como en la web, y tantas fuentes y preguntas en los anexos como las citadas. Valida sin errores.
  - PDF: todos los ids y el pie «página N de M» en cada página (62, 28 y 67 páginas).
  - Gherkin: un fichero por épica que el analizador oficial acepta, una `Rule` por historia con sus etiquetas y un `Scenario` por criterio.
  - CSV: los mismos recuentos de épicas, historias y tareas, cada padre antes que sus hijos (Jira) y cada título en la columna de su nivel (Azure DevOps), sin BOM ni acentos convertidos en entidades.
- **Observación, no de la exportación:** en los dos backlogs de clínicas cada historia tiene exactamente un criterio y una tarea (109 y 121); en el banco de alimentos, 98 criterios y 88 tareas para 45 historias. Puede venir del prompt o del árbitro del backlog.
- **Pendientes:** importar los CSV en un Jira y un Azure DevOps de verdad (autor); después, el hito 20.

## 22-10-2026, 12:05 (sesión)

**Resumen para la bitácora (22-10-2026, hito 20, paso 99: trazabilidad)**

- **Qué se hizo:** la trazabilidad del catálogo y el backlog, en la API y en la web.
  - `Concilia.Core/Deliverables/Traceability`: cada requisito con sus fragmentos, sus preguntas y las historias que lo cubren; cada historia con su épica y sus requisitos; el texto de cada fragmento citado y cada pregunta con su respuesta, una vez cada uno; y lo citado que no existe (fragmento fuera de la documentación, `missingQuestions`, `missingRequirements`).
  - Se construye con `CatalogExport` y `BacklogExport`, los mismos del hito 19, para que el panel y el Word digan lo mismo. Para ello, `CatalogAsync` y `BacklogAsync` de `ExportEndpoints` pasan a `internal`.
  - `GET /projects/{id}/traceability`, que solo lee, documentado en OpenAPI (`docs/api/openapi.json` regenerado).
  - Web: botón «Trazabilidad» en cada requisito y cada historia abiertos, que abre `TracePanel` (sobre el `Drawer` existente). Dentro del panel se navega entre requisitos e historias con «Volver».
- **Decisiones (el autor las dejó a Claude):**
  - panel lateral navegable, en lugar de un bloque dentro del requisito, para ir de un requisito a una historia y a otro requisito sin cambiar de paso;
  - del catálogo y el backlog guardados, con el botón oculto mientras hay cambios sin guardar, como las descargas;
  - desde una historia, los fragmentos y preguntas de sus requisitos juntos y sin repetir, con los requisitos que citan cada uno;
  - sin vista de matriz de todo el catálogo por ahora, para que el paso sea pequeño;
  - sin librerías nuevas.
- **Tests:** 5 de `Traceability` y comprobaciones en el flujo completo (antes y después del backlog). 918 tests de C# en verde. La web compila con `tsc -b` y pasa `oxlint` sin avisos.
- **Sin probar:** el panel en el navegador y con los proyectos de ejemplo. Hace falta reconstruir la API y la web, y no se ha hecho para no interrumpir las pruebas reales del hito 18 que había en marcha.
- **Pendientes:** que el autor reconstruya y lo revise en el navegador; después, el paso 100 (comparación de A, B y el árbitro, con el emparejamiento guardado una sola vez por trabajo).

## 22-10-2026, 12:14 (sesión)

**Resumen para la bitácora (22-10-2026, hito 18 completado: mockup del banco de alimentos)**

- **Mockup de «Banco De Alimentos»** (proyecto 32, prompts v0.11, `SS - GPT-6-SOL` por la pasarela, sin `.zip`), lanzado por el autor con el mismo backlog validado de 45 historias que el mockup de la v0.9 del 16-10:
  - 24 pantallas; página de 0,68 MB;
  - 25 ejecuciones (diseño y 24 pantallas), **todas válidas a la primera**: 0 reparaciones, 0 compactaciones y ningún aviso ni corrección;
  - diseño: 94.669 tokens de entrada, 30.286 de salida, 5 turnos, 3,6 min. Pantallas: entrada de 58.379 a 74.250 (mediana 65.924), salida de 6.807 a 23.707 (mediana 15.792), de 1,1 a 2,7 min (mediana 2,0);
  - total: 1.666.670 tokens de entrada y 389.231 de salida, todos con dato real: **7,23 $ y 20 minutos**.
- **Comparación con la v0.9** (16-10): 20 pantallas, 6,48 $ y 36 minutos. Con la v0.11 hace 4 pantallas más con el mismo backlog; por pantalla, 0,30 $ frente a 0,32 $.
- **Estilo:** al proyecto 32 le toca la dirección 0, «institucional y sobria». El `.html` la sigue: menú lateral oscuro (`--lateral`, 244 px), acento azul petróleo (`--petroleo`), fondo gris claro, sans-serif del sistema, ninguna esquina de 12 px o más y 20 tablas. El de clínicas lleva crema, terracota, serif y esquinas de 26 px: **los dos estilos son claramente distintos.**
- **Hito 18 completado:** se cumplen las dos condiciones del «Hecho cuando», el flujo completo del proyecto grande sin errores internos ni reparaciones que no caben (clínicas) y el cambio de estilo sin `.zip` entre proyectos (clínicas y banco). Marcado en el plan, `CLAUDE.md`, el README, la trazabilidad y la evolución del prompt (v0.11).
- **Coste total de la prueba real de la v0.11 en clínicas:** 26,24 $* y 96 minutos (preguntas, sugerencias, dos catálogos, backlog y mockup; * con la parte estimada), más 7,23 $ del mockup del banco.
- **Tablas de coste regeneradas** con el mockup del banco.
- **Mejoras que deja la prueba** para la próxima versión de los prompts, sin cambiar nada ahora:
  - que el árbitro consulte menos documentación (explica el sobrecoste del catálogo);
  - que el árbitro del backlog no se quede con un criterio por historia en los backlogs grandes.
- **Pendientes:** decidir con el autor si esas dos mejoras van antes del hito 20 o después; el hito 20 lo lleva la otra sesión (paso 99 hecho).

## 22-10-2026, 13:33 (sesión)

**Resumen para la bitácora (22-10-2026, hito 18b, paso 107: el árbitro del catálogo consulta solo las fuentes que necesita)**

- **Decisión del autor:** abordar ya las dos mejoras que dejó la prueba real de la v0.11, antes de seguir con el hito 20, con el enfoque que propuso Claude («veo bien el enfoque»). Quedan como hito 18b, pasos 107 y 108, prompts v0.12. El autor pide que se le avise cuando terminen, para cerrar este chat.
- **Diagnóstico, con la consola guardada de la prueba:**
  - **catálogo:** el árbitro consultó 34 tramos de `documentacion.txt` (1.242 líneas), compactó, siguió leyendo y se paró en la segunda compactación; su repetición escribió la salida. Del emparejamiento salen 154 + 144 requisitos con par «mismo» (298 de 451) y 153 por decidir (126 de A y 27 de B);
  - **backlog:** en cuanto terminó de leer el catálogo, las dos propuestas y el emparejamiento (07:04:38), Claude Code intentó compactar y falló (`too_few_groups`): el contexto ya estaba lleno. Luego escribió en una sola respuesta los 120.444 caracteres del backlog (unos 36.000 tokens; 57.000 de salida estimados con el razonamiento, cerca del tope de 64.000), con exactamente un criterio y una tarea en cada una de las 121 historias.
- **Paso 107** (prompts v0.12):
  - `SourcesFile` escribe `input/fuentes.txt` con los fragmentos que citan los requisitos sin par «mismo» y los de los pares «mismo» cuyas cifras no coinciden (se comparan como conjunto, con «,» y «.» como la misma marca decimal), con la cabecera de cada documento y sus líneas «sigue». Sin emparejamiento, todos los requisitos necesitan su fuente;
  - el árbitro del catálogo recibe ese fichero en lugar de `documentacion.txt` (`PhaseTask.DocumentationOf`); el de las preguntas no cambia;
  - el número de línea que un modelo cita como fragmento se busca en el fichero que ve: el contexto lleva `LinesFile`, y la pista de `REF-FRAG` y la corrección `REF-LINEA` usan `fuentes.txt` en ese árbitro;
  - `arbitro_catalogo.md`: el §1 describe `fuentes.txt` y la discrepancia se comprueba en las fuentes. `PromptVersion` pasa a v0.12;
  - tests: `SourcesFileTests` (9 casos) y uno nuevo en `PhaseTaskTests`; 929 en total, todos correctos, ejecutados en un worktree limpio desde `HEAD` con solo estos cambios, porque la otra sesión tiene a medias el paso 100 (`FullFlowTests.cs` no compila en la carpeta compartida).
- **Pendientes:** el paso 108; reconstruir la API (con permiso del autor y sin tareas en marcha, y cuando la otra sesión haya hecho commit del paso 100) y medir los dos pasos con un nuevo arbitraje del catálogo y del backlog de «Clinicas Veterinarias v0.11».

## 22-10-2026, 13:35 (sesión)

**Resumen para la bitácora (22-10-2026, hito 20, paso 100: comparación de A, B y el árbitro)**

- **Comprobación del paso 99 en Docker:** el autor reconstruyó la API y la web. Con peticiones de solo lectura, la trazabilidad de los 7 proyectos coincide con el catálogo, el backlog y las preguntas que recibe la web, sin fragmentos sin texto ni referencias rotas, y responde en 50–190 ms. De 1.537 fragmentos citados, 1.530 aparecen tal cual en el texto de su documento; los otros 7 llevan `<` y `>` cambiados por `＜` y `＞`, que es lo que hace a propósito `Fragmenter.SafeText`. El autor lo revisó en el navegador: «todo funciona genial».
- **Qué se hizo en el paso 100:**
  - **El emparejamiento, una sola vez por trabajo.** `ProposalMatcher.Match` se divide en `Similarities` (la parte con embeddings: cada elemento con el más parecido de la otra propuesta y su similitud) y `Classify` (umbrales, recuentos, pares y acuerdo con el árbitro). La primera se guarda en `data/jobs/{id}/emparejamiento.json` (`MatchingCache`), con el nombre del modelo de embeddings (`ITextEmbedder.Name`, nuevo) y una versión; si cambian, se recalcula. Los trabajos nuevos la guardan al arbitrar (`PhaseJobResult.Similarities`, escrita con el resultado), y los antiguos, la primera vez que se pide (`JobMatching`). `GET /jobs/{id}/matching` la usa también, con cualquier umbral, y devuelve `fromCache`.
  - **Informe y CSV:** `embeddings` en el informe (solo A, solo B y el acuerdo con el árbitro) y una línea más en la web. En el CSV, `emb_solo_A`, `emb_solo_B` y `emb_acuerdo_arbitro_pct` al final, para no mover las columnas que ya había. El acuerdo va en %: el nombre lo dice, aunque en la propuesta se llamaba `emb_acuerdo_arbitro`.
  - **Comparación:** `GET /jobs/{id}/comparison` (`JobComparison`), documentado en OpenAPI. Da una fila por elemento de la unión, una por descartado (con su motivo) y una por elemento que el árbitro no clasificó. Cada elemento de A y de B lleva su par más parecido en la otra propuesta, su nivel y si el árbitro lo juntó, y la fila dice si el árbitro coincide con los embeddings. En la web, «Comparación de A, B y el árbitro» bajo el informe de cada trabajo con árbitro (`JobComparison.tsx`): tres columnas, filtros, búsqueda y filas de 50 en 50. Se carga al abrirla.
- **Decisiones del autor, todas como recomendaba Claude:** guardar solo la parte lenta, sin umbrales; tres columnas en el CSV; una fila por elemento de la unión.
- **Criterio:** un elemento descartado que tiene un «mismo» en la otra propuesta cuenta como «no coincide con los embeddings», igual que en el acuerdo del paso 87, aunque descartar un repetido sea correcto. Así la vista y la cifra del informe cuentan lo mismo.
- **Tests:** 3 de la caché (mismo resultado que calcular de nuevo, otros umbrales sin embeddings, otro modelo o fichero dañado), 5 de `JobComparison` y comprobaciones en el flujo completo (fichero guardado al arbitrar, `fromCache`, `embeddings` en el informe, filas de la comparación y columnas del CSV). 937 tests de C# en verde (con los cambios de la otra sesión en el árbol). La web pasa `tsc -b` y `oxlint` sin avisos.
- **Sin probar todavía:** la comparación en el navegador y con los trabajos reales; hace falta reconstruir la API y la web. La primera descarga del CSV de un proyecto con muchos trabajos tardará unos segundos por trabajo, mientras guarda su emparejamiento.
- **Pendientes:** que el autor reconstruya y revise la comparación; después, el hito 21.

## 22-10-2026, 13:40 (sesión)

**Resumen para la bitácora (22-10-2026, hito 18b, paso 108: el árbitro del backlog cita los criterios y las tareas por su id)**

- **Paso 108** (prompts v0.12, decisión del autor como recomendaba Claude):
  - `ProposalIds.Prefix` pone también el número de propuesta a los criterios y las tareas del backlog (`1:CA-012`, `2:T-030`);
  - `arbitro_backlog.md`: el §2 pide conservar todos los criterios y tareas de las historias que se unen, salvo los repetidos, citar por su id los que se conservan tal cual y escribir enteros solo los combinados o nuevos; el §4 muestra el formato (`"criterios": ["1:CA-012", {…}]`);
  - `CriteriaReferences` (antes de comprobar y en lo que se guarda, como `PlatformFixes`) pone el texto de los citados, numera de nuevo `CA-` y `T-` en todo el backlog y deja un aviso `ARB-CITA` con lo citado, lo escrito entero y lo que no se cita de las historias unidas. Un id que no está en su propuesta, o sin el número delante, es un error `ARB-CITA` y se quita, para que el esquema no lo cuente otra vez;
  - el formato del backlog que se guarda no cambia: la web, las exportaciones y el informe siguen igual.
- **Tests:** `CriteriaReferencesTests` (6) y uno de `PhaseTaskTests` cambiado (los criterios y las tareas sí llevan ahora el prefijo); 943 en total, todos correctos, en el worktree limpio desde `HEAD` con estos cambios.
- **Pendientes:** reconstruir la API cuando la otra sesión haya hecho commit del paso 100 y no haya tareas en marcha, con permiso del autor; medir los pasos 107 y 108 con un nuevo arbitraje del catálogo y otro del backlog de «Clinicas Veterinarias v0.11»; documentar los resultados y cerrar el hito 18b.

## 22-10-2026, 13:55 (sesión)

**Resumen para la bitácora (22-10-2026, paso 100 comprobado en Docker)**

- **Reconstrucción:** la API ya se había reconstruido a las 13:44 (otra sesión), con todo hasta el paso 108, mi paso 100 incluido. La web se reconstruyó sola (`--no-deps web`) cuando no había ninguna tarea en marcha; durante la espera hubo un nuevo arbitraje de clínicas v0.11.
- **Comprobaciones de solo lectura, con los 42 trabajos de preguntas, catálogo, backlog y nuevos arbitrajes de los 7 proyectos que tienen A y B válidos:**
  - **Primera vez:** calcular y guardar el emparejamiento de los 42 costó 344 s en total, unos 8 s por trabajo.
  - **Segunda vez, desde lo guardado:** 9,6 s en total (0,2 s por trabajo con la petición; el cálculo dentro de la API, unos 25 ms). El emparejamiento, las desviaciones y las cifras del informe son idénticos a los de la primera vez en los 41 trabajos que estaban terminados. El único distinto es el nuevo arbitraje que seguía en marcha en la primera pasada, que entonces no tenía salida del árbitro.
  - **Comparación:** en todos los trabajos con árbitro coincide con el informe: las filas de la unión, de ambas, solo de A y solo de B, los descartados y las desviaciones. Ningún elemento de A ni de B se queda sin fila. Las 42 comparaciones tardan 4,1 s en total.
  - **Elementos en varias filas:** en 9 trabajos, algunos elementos aparecen en más de una fila; por ejemplo, el `RF-071` de B repartido por el árbitro en dos requisitos de la unión. Es el emparejamiento de varios a varios del árbitro, no un error. Por eso contar «no coincide con los embeddings» por filas da algo más que por elementos (30 frente a 27 en un trabajo): la cifra del informe es por elemento.
  - **CSV del proyecto:** con las tres columnas al final (`emb_solo_A`, `emb_solo_B` y `emb_acuerdo_arbitro_pct`). El de clínicas (23 trabajos) tarda 7,5 s, pero no por los embeddings: lo que pesa es estimar el consumo de las ejecuciones sin dato (paso 95), unos 0,4 s por nuevo arbitraje.
  - **Web:** el paquete servido trae la vista «Comparación de A, B y el árbitro» y la línea «Embeddings» del informe.
- **Pendiente:** que el autor revise la comparación en el navegador.

## 22-10-2026, 13:55 (sesión)

**Resumen para la bitácora (22-10-2026, hito 18b: medida del paso 107 con un nuevo arbitraje del catálogo)**

- **Puesta en marcha:** sin tareas en marcha (`GET /jobs/active` en 204) y con el árbol limpio, después del commit del paso 100 de la otra sesión, se reconstruyó solo la API con los pasos 107 y 108; 943 tests correctos con todo junto. Claude lanzó por la API el nuevo arbitraje del catálogo de «Clinicas Veterinarias v0.11» con SOL (trabajo `bb3493e4`, prompts v0.12), sobre las mismas propuestas que el árbitro de la prueba real.
- **Resultados (comparados con el árbitro de la prueba real, v0.11):**
  - documentación consultada: 15 tramos de `fuentes.txt` y 298 líneas, frente a 34 tramos y 1.242 líneas de `documentacion.txt`;
  - una sola ejecución, válida a la primera: se detuvo al empezar a compactar con la salida ya escrita (antes, tres: parada en la segunda compactación, repetición y una reparación `ARB-FALTA`);
  - unos 1,43 $* (370.349* y 68.682* tokens) y 7 minutos, frente a unos 3,20 $* y 11,5 minutos;
  - unión de 277 requisitos (162 de ambas, 115 solo de A), frente a 235 (160 y 75); 1 discrepancia del árbitro;
  - desviaciones: 47 en 44 elementos (46 pares «mismo» separados y 1 unión de cosas distintas), frente a 15 en 12; emparejamiento de 30,2 s (130,8 s de CPU).
- **Análisis de las 46 separaciones:** 13 son pares «mismo» con cifras distintas (por ejemplo, el cambio de plan al cumplir un año y al cumplir ocho, con similitud 0,95) y el resto, sobre todo, comportamientos distintos de lo mismo (presupuestar una cirugía de Mascota Protegida y qué pasa si se deniega la autorización). La v0.11 los había juntado en requisitos compuestos («cumpla uno u ocho años… respectivamente», con el aviso dentro; tres requisitos de B en uno sobre la autorización). La unión de la v0.12 es más atómica, que es lo que piden las reglas; con una sola ejecución no se separa este efecto de la variación del árbitro (209–291 con la v0.9).
- **Referencia:** los 7 nuevos arbitrajes del catálogo de clínicas del 16 y el 19-10 (propuestas de la v0.9) consultaron entre 264 y 2.948 líneas de la documentación (mediana 655) y costaron entre 1,39 y 4,53 $.
- **Mejora que deja:** que la plataforma no marque como desviación un par «mismo» con cifras distintas que el árbitro separa (falsos avisos, porque los embeddings no ven las cifras). No se cambia todavía: se anota.
- **En marcha:** el nuevo arbitraje del backlog (trabajo `257d6b65`).

## 22-10-2026, 14:03 (sesión)

**Resumen para la bitácora (22-10-2026, hito 18b completado: medida del paso 108 y cierre)**

- **Nuevo arbitraje del backlog** de «Clinicas Veterinarias v0.11» con SOL (trabajo `257d6b65`, prompts v0.12), lanzado por Claude por la API, sobre las mismas propuestas que el árbitro de la prueba real:
  - unión de 152 historias (55 de ambas, 97 solo de A), ninguna descartada, en 15 épicas; antes, 121 (52, 68 y 1) con 2 descartadas, en 13;
  - **239 criterios** (de 1 a 3 por historia) y 153 tareas, frente a 121 y 121. Aviso `ARB-CITA`: 238 criterios y 153 tareas citados por su id, 1 criterio escrito entero; de los 293 criterios y 208 tareas de las historias unidas no cita 55 y 55, que pueden ser repetidos o combinados;
  - desviaciones en 13 elementos (antes 16) y 4 discrepancias del árbitro (antes 1); sin reparaciones;
  - unos 1,23 $* (233.175* y 76.711* tokens) y 5,5 minutos, frente a 1,05 $* y 4,1; emparejamiento de 4,9 s (20,5 s de CPU);
  - **incidencia:** Claude Code compactó una vez en cuanto terminó la lectura (con éxito) y el árbitro leyó después su propia conversación guardada (`claude-config/projects/…jsonl`), que no es un fichero de `LECTURA`, para recuperar lo resumido. Ya había pasado con el árbitro del catálogo de la v0.11. Se anota como mejora.
- **Lectura:** con la v0.11, el árbitro no solo recortaba criterios: también juntaba historias de A entre sí (152 → 120) para que el backlog le cupiera. Con la v0.12 conserva las 152.
- **Tablas de coste:** al regenerarlas, los tiempos de embeddings «medidos después» de los nuevos arbitrajes del 19-10 salían a 0,0, porque desde el paso 100 (de la otra sesión) el emparejamiento se guarda y no se vuelve a calcular. `costes.cs` usa ahora `fromCache` y no muestra ese tiempo, con una nota (medido después tardaba entre 15 y 37 s). La sección 2 incluye también la nueva prueba de clínicas, con una columna de proyecto, para que salgan los arbitrajes de la v0.12.
- **Hito 18b completado:** se cumple su «Hecho cuando». Marcado en el plan, `CLAUDE.md`, el README, la trazabilidad y la evolución del prompt (v0.12).
- **Mejoras que deja, sin hacer:** no marcar como desviación un par «mismo» con cifras distintas que el árbitro separa (falsos avisos); repetir el arbitraje del catálogo para medir la variación de la unión; que el árbitro no lea su conversación guardada tras compactar.
- **Cierre de este chat (petición del autor):** con el hito 18b terminado, el trabajo de esta conversación (hitos 17, 18 y 18b) queda cerrado. Lo siguiente (hito 21) lo lleva la otra sesión.

## 22-10-2026, 14:15 (sesión)

**Resumen para la bitácora (22-10-2026, pasos 99 y 100 revisados en el navegador por Claude)**

- **Cómo:** con el Edge instalado, manejado desde un script con `puppeteer-core` (Apache-2.0, fuera del repositorio), solo con peticiones GET (el script avisa de cualquier otra), en clínicas v0.11: informe y comparación de su catálogo, backlog y preguntas, todos los filtros, la búsqueda, «Mostrar más», las explicaciones, el modo oscuro con el botón de la web, una ventana de 390 px con la barra lateral minimizada y el panel de trazabilidad de RF-001 (ir a HU-001 y «Volver»). Sin errores de página ni de consola ni peticiones fallidas.
- **Cifras que se ven en la comparación del catálogo:** 239 filas (235 de la unión y 4 descartados), 160 de ambas, 75 solo de A y 0 solo de B, 12 con desviación (las 12 discrepancias del borrador, todas de la plataforma), ninguna con discrepancia del propio árbitro, y 73 en que el árbitro no coincide con los embeddings. Backlog: 121 de la unión y 2 descartadas, 1 discrepancia. Preguntas: 63 de la unión y 1 descartada.
- **Corregido:** en una ventana estrecha, el desplegable de filtros de la comparación se salía del recuadro por la derecha (`max-w-full`). En el panel de trazabilidad, cada fragmento repetía el id del documento («DOC-01#F034 · DOC-01 · …»); ahora solo lleva el nombre del fichero.
- **Visto, no es del paso 100:** a 390 px la barra lateral abierta tapa casi toda la página en cualquier paso. La web está pensada para escritorio y la barra se puede minimizar.
- **Sin probar:** que el botón «Trazabilidad» se oculte con cambios sin guardar. Todos los catálogos y backlogs están validados y reabrir uno cambiaría el proyecto. Queda para el autor.

## 23-10-2026, 10:00 (sesión)

**Resumen para la bitácora (23-10-2026, hito 20 cerrado)**

- **Qué se hizo:** el autor comprobó en el navegador lo único que Claude no pudo probar sin cambiar un proyecto: el botón «Trazabilidad» desaparece mientras hay cambios sin guardar. Funciona.
- **Estado:** hito 20 cerrado (pasos 99 y 100), revisado en el navegador por Claude (Edge sin ventana, 22-10-2026) y por el autor (23-10-2026).
- **Pendientes:** el hito 21 (historial de versiones de los entregables). Siguen abiertas, de antes, la importación de los CSV en un Jira y un Azure DevOps reales (autor).

## 23-10-2026, 13:00 (sesión)

**Resumen para la bitácora (23-10-2026, el CSV de Jira importado en un Jira real)**

- **Qué se hizo:** el autor importó el CSV de Jira del backlog de clínicas v0.11 (13 épicas, 121 historias y 121 subtareas) en un Jira Cloud real, con la ayuda paso a paso de Claude.
  - El espacio es gestionado por el equipo (*team-managed*), y la cuenta del autor no es administradora del sitio, así que no tiene el importador de administración (*External System Import*). Se usó el de quien no es administrador, en `/secure/BulkCreateSetupPage!default.jspa?externalSystem=com.atlassian.jira.plugins.jim-plugin:bulkCreateCsv`.
  - Columnas: `Issue ID` → Id de Incidencia, `Parent ID` → Principal, `Issue Type` → Tipo de Incidencia (Epic → Epic, Story → Historia, Sub-task → Subtask), `Summary` → Resumen, `Description` → Descripción, las cuatro `Labels` → Etiquetas y `Epic Name` sin asignar, porque ese tipo de espacio no lo tiene.
  - La validación dio 134 elementos sin errores: cuenta solo épicas e historias y crea las subtareas después.
- **Resultado:** 251 de 255 creados sin ningún error, con la jerarquía, los acentos, la descripción y las etiquetas correctos. Se paró por un límite de ese importador, 250 elementos por fichero, no por el CSV. Las 4 subtareas que faltaban (T-118 a T-121) entraron con un segundo CSV que preparó Claude, con la clave de Jira de su historia en `Parent`. El autor lo da por bueno.
- **Mejora posible, sin decidir:** que Concilia reparta el CSV de Jira en ficheros de 250 elementos como máximo, por épicas completas, en un `.zip`. Claude la recomendaba, porque un usuario normal de Jira no es administrador; el autor cerró la prueba sin elegir.
- **Pendientes:** importar el CSV en un Azure DevOps real (autor); después, el hito 21.

## 23-10-2026, 13:05 (sesión)

**Resumen para la bitácora (23-10-2026, hito 19 cerrado)**

- **Decisión del autor:** el hito 19 queda cerrado sin importar el CSV en un Azure DevOps real. El de Azure DevOps solo se ha comprobado con los tests (lector estándar de CSV y flujo completo) y con la descarga en Docker. El de Jira sí se importó en un Jira real.
- **Pendientes:** el hito 21 (historial de versiones de los entregables). Sigue sin decidir la mejora de repartir el CSV de Jira en ficheros de 250 elementos como máximo.

## 23-10-2026, 13:30 (sesión)

**Resumen para la bitácora (23-10-2026, paso 101: guardar cada versión de los entregables)**

- **Qué se hizo:** cada versión del catálogo, el backlog y el mockup queda guardada con su fecha y su origen. Antes, generar de nuevo o guardar cambios sustituía el contenido y el anterior se perdía (solo quedaba la salida congelada del árbitro, para las métricas).
  - Tabla nueva `DeliverableVersions` (migración `AddDeliverableVersions`): proyecto, tipo, número por tipo y proyecto, origen, trabajo, estado, contenido, número de elementos y fecha. Se borra en cascada con el proyecto.
  - `DeliverableHistory` (Core) decide si un cambio crea versión. La API la llama al generar el catálogo, el backlog y el mockup, al guardar cambios y al validar.
  - Del mockup se copia su página a `data/projects/{id}/mockup/versiones/{n}.html`.
  - Al arrancar, cada entregable sin versiones recibe la versión 1 con origen `Existing`.
  - `GET /projects/{id}/deliverables/{kind}/versions`, documentado en OpenAPI, y en la web «Historial de versiones», plegable, solo para leer.
- **Decisiones del autor (23-10-2026), todas como recomendaba Claude:**
  1. Un guardado que deja el entregable igual que su última versión (mismo contenido, estado y trabajo) no crea versión.
  2. Validar sí crea una, con origen «validada», aunque el contenido sea el mismo; reabrir no.
  3. Se guardan todas las versiones, sin límite.
  4. Los entregables que ya existían reciben su primera versión al arrancar la API.
  5. Para el paso 102: volver a una versión la deja en borrador aunque estuviera validada, y los pasos siguientes quedan desactualizados, como al generar.
- **Por qué cada versión guarda su trabajo:** las comprobaciones de un borrador usan el plan del trabajo que lo generó (el del backlog lleva el catálogo validado del que salió). Al volver a una versión en el paso 102 habrá que recuperar también ese trabajo.
- **Cambio de criterio:** el comentario de `Deliverable` decía que lo sustituido al guardar «ya no existe». Sigue sin existir para el resto del flujo, que lee solo la copia de trabajo, pero queda una copia en el historial.
- **Comprobado:** 948 tests de C# (5 nuevos, más las comprobaciones del historial en el flujo completo), la web compila y pasa el lint. No se ha revisado en el navegador: hace falta reconstruir la API en Docker para aplicar la migración, y no se ha hecho sin preguntar.
- **Pendientes:** paso 102 (ver una versión, compararla con la actual y volver a ella). Sigue sin decidir la mejora de repartir el CSV de Jira en ficheros de 250 elementos.

## 23-10-2026, 14:00 (sesión)

**Resumen para la bitácora (23-10-2026, paso 102: ver, comparar y volver a una versión; hito 21 hecho)**

- **Qué se hizo:**
  - **Ver:** `GET /projects/{id}/deliverables/{kind}/versions/{n}` devuelve una versión con su contenido. `GET /projects/{id}/mockup/versions/{n}` sirve la página de una versión del mockup, con la misma política de seguridad que el actual.
  - **Comparar:** `GET …/versions/{n}/comparison` compara la versión con lo que hay ahora. Usa el emparejamiento por contenido del informe de cambios del usuario, que ahora devuelve también los elementos (`JobReports.Compare`; `Diff` los cuenta). No se aplica al mockup.
  - **Volver:** `POST …/versions/{n}/restore` (`DeliverableRules.Restore`).
  - **Web:** en «Historial de versiones», «Ver», «Comparar con la actual» y «Volver a esta versión», con una confirmación.
- **Cómo vuelve una versión (decisión 5 del autor, 23-10-2026):** en borrador aunque estuviera validada; con el trabajo del que salió, porque las comprobaciones usan su plan; como versión nueva `Restored`, que dice a cuál se volvió, así que se puede deshacer. Los pasos siguientes quedan desactualizados, como al generar. No se puede volver a la versión actual, ni con cambios sin guardar (en la web).
- **Decisión de Claude, para que la revise el autor: el aviso de desactualizada de cada versión.** Una versión antigua puede venir de respuestas o documentos que ya han cambiado. Sin guardarlo, al recuperarla se perdería el aviso. Ahora cada versión tiene `Outdated`: cuando un cambio del flujo desactualiza un entregable, desactualiza también todas sus versiones, que son de antes del cambio. Al volver a una, el entregable recupera su aviso. La migración `AddVersionRestore` marca así las versiones del paso 101 de los entregables que ya estaban desactualizados.
- **Comprobado:** 951 tests de C#, la web compila y pasa el lint.
  - En una de cuatro pasadas falló `ClaudeCliRunnerTests.Compacting_after_writing_the_output_stops_the_run_at_once`. Depende de tiempos y está en el runner, que no se ha tocado; en las demás pasa.
  - No se ha revisado en el navegador, porque hace falta reconstruir la API en Docker para aplicar las dos migraciones.
- **Estado:** hito 21 hecho (pasos 101 y 102), pendiente de revisarlo en el navegador.
- **Pendientes:** la revisión en el navegador del hito 21, y después el hito 22 (evaluación). Sigue sin decidir la mejora de repartir el CSV de Jira en ficheros de 250 elementos.

## 26-10-2026, 09:30 (sesión)

**Resumen para la bitácora (26-10-2026, hito 21 cerrado)**

- **Qué se hizo:** el autor reconstruyó la API en Docker, con las migraciones `AddDeliverableVersions` y `AddVersionRestore`, y revisó en el navegador lo que Claude le pidió. Todo funciona:
  - la primera versión «Anterior al historial» de los proyectos que ya existían;
  - las versiones al editar y al validar, y que ni guardar sin cambios ni reabrir crean ninguna;
  - la copia de la página de cada mockup;
  - ver y comparar una versión anterior;
  - volver a una versión de un catálogo validado: queda en borrador, el backlog y el mockup quedan desactualizados y se puede deshacer;
  - el botón desactivado con cambios sin guardar;
  - ver y volver a una versión del mockup.
- **Decisión:** se queda como la hizo Claude que cada versión recuerde si estaba desactualizada y recupere el aviso al volver a ella. El autor la revisó junto con lo demás y no pidió cambiarla.
- **Estado:** hito 21 cerrado (pasos 101 y 102).
- **Pendientes:** el hito 22 (evaluación). Sigue sin decidir la mejora de repartir el CSV de Jira en ficheros de 250 elementos. Queda anotado el test intermitente del runner (`Compacting_after_writing_the_output_stops_the_run_at_once`), que falló una vez de cuatro el 23-10-2026.

## 26-10-2026, 08:30 (sesión)

**Resumen para la bitácora (26-10-2026, diseño del hito 22: iteraciones del proyecto)**

- **Qué se hizo:** el autor propone una funcionalidad grande nueva: las iteraciones del proyecto, para añadir documentación a un proyecto ya analizado sin rehacerlo todo. Claude analiza el código y propone un diseño, y el autor decide. Solo documentación, sin código: el plan (hito 22, pasos 109 a 116), `CLAUDE.md`, el README y la trazabilidad.
- **Lo que pide el autor:**
  - la documentación se agrupa en iteraciones con nombre, que se cierran con «Cerrar documentación»;
  - preguntas: «todas las iteraciones» o centrarse en unas, mostrando de qué iteración viene cada pregunta y qué cambió de una anterior y por qué;
  - catálogo y backlog: «desde cero» o actualizar con unas iteraciones (crear, modificar y eliminar), con la iteración de cada elemento y el motivo de cada cambio;
  - el mockup, como está;
  - la trazabilidad, las discrepancias y lo demás siguen funcionando.
- **Lo que vio Claude en el código y condiciona el diseño:**
  - los documentos se numeran por orden de subida y no se borran, así que las citas siguen valiendo al añadir una iteración;
  - el catálogo y el backlog se renumeran al guardar y el validador exige ids seguidos (`ID-SEQ`), lo que impide seguir un requisito entre iteraciones;
  - leer siempre toda la documentación hace que cada ronda centrada cueste lo mismo que una completa;
  - «iteración» ya nombra la iteración v0 del desarrollo.
- **Decisiones del autor (26-10-2026):**
  1. Con una iteración abierta no se lanzan las fases.
  2. Solo se reabre la última iteración, y reabrirla desactualiza lo mismo que subir un archivo.
  3. Lectura en los modos nuevos con la opción C: obligatoria la documentación de las iteraciones elegidas y los fragmentos anteriores relacionados por embeddings; el resto, consultable por tramos. Se descartan A (leerlo todo) y B (solo lo nuevo, con lo anterior opcional), tras ver los pros y los contras de cada una.
  4. Ids estables en el catálogo y el backlog.
  5. Actualizar el catálogo exige el catálogo validado, una ronda de preguntas terminada después de cerrar las iteraciones elegidas y ninguna pendiente; el backlog, el backlog y el catálogo validados.
  6. Lo que modifica o elimina la IA son propuestas que revisa el usuario.
  7. Una respuesta contradicha por la nueva documentación no se reescribe: se crea una pregunta nueva enlazada.
  8. El hito va antes de la evaluación, que pasa a ser el hito 23 (sus pasos 103 a 106 conservan el número).
- **Propuestas de Claude incluidas en el hito:**
  - la iteración de cada elemento la calcula la plataforma por sus fuentes, y cada elemento guarda su historial;
  - revisiones de preguntas anteriores;
  - preguntas por contradicciones con requisitos validados;
  - análisis de impacto del backlog sin IA;
  - qué iteraciones incluye cada entregable;
  - emparejar un «desde cero» con la versión anterior;
  - la iteración en las exportaciones;
  - la iteración fuera de las cabeceras de la documentación;
  - el nombre «iteraciones del proyecto» en la documentación.
- **Lo que ya funciona (requisito del autor):** los modos de siempre usan exactamente el mismo prompt v0.12 y las mismas entradas, y lo comprobará un test. Los proyectos que ya existen pasan a una «Iteración 1» cerrada, y antes de las migraciones se hace una copia de la base de datos. Lo único que cambia a la vista es la numeración estable (huecos al borrar) y el clic de cerrar la documentación.
- **Cambios de criterio (cuando se implementen):**
  - «la plataforma renumera tras cada edición» (pasos 51 y 55) pasa a ids estables;
  - `ID-SEQ` deja de aplicarse al borrador;
  - el antiguo hito 22 (evaluación) pasa a ser el 23.
- **Pendientes:**
  - el paso 109;
  - por decidir: el tope de fragmentos relacionados (se mide en los pasos 112 y 116) y un CSV solo con lo nuevo de una iteración;
  - los documentos ficticios de la segunda iteración de clínicas para el paso 116.
- **Más decisiones del autor, el mismo día:**
  - la segunda iteración de clínicas serán documentos ficticios nuevos, sobre el flujo ya validado, con los cambios puestos a propósito y listados;
  - Claude mide el tope de fragmentos relacionados en el paso 112 y propone un valor;
  - se mantienen todas las propuestas de Claude incluidas en el hito;
  - antes de cada reconstrucción en Docker, copia de la base de datos y aviso.
  - El hito se empezará en otra sesión.

## 26-10-2026, 09:45 (sesión)

Paso 109 del hito 22: iteraciones en Documentos.

- **Qué se hizo:**
  - tabla `Iterations` (proyecto, número, nombre, notas, estado `Open`/`Closed`, fechas de creación y cierre) y `ProjectFile.IterationId`, con la migración `AddIterations`, que solo añade (tabla, columna nulable, clave ajena e índices; un índice único filtrado asegura una sola iteración abierta por proyecto);
  - reglas en `IterationRules` (Core): crear con las demás cerradas, cerrar con al menos un documento, reabrir solo la última, eliminar la última abierta y vacía (nunca la 1), nombre y notas;
  - endpoints en el grupo «Documentos»: listar, crear, renombrar y editar notas, cerrar, reabrir (aplica `FileAdded`) y eliminar; la subida manda cada documento a la iteración abierta y lo rechaza si no hay ninguna; el `.zip` de estilo se sube siempre, sin iteración; un proyecto nuevo nace con la «Iteración 1» abierta;
  - flujo: `FlowFacts.OpenIteration` y `ProjectFlow.DocumentationOpen`; con una iteración abierta, rondas, sugerencias, catálogo y backlog dan «Cierra la documentación de la iteración N.»; el mockup no cambia; `FlowView.documentationOpen` lleva el motivo a la web para las sugerencias;
  - web: Documentos agrupados por iteración, con nombre y notas editables, «Cerrar documentación», «Reabrir» con confirmación, «Eliminar» y «Nueva iteración»; los `.zip` en una sección aparte; los botones de sugerencias se apagan con el motivo.
- **Decisiones (autor, 26-10-2026):**
  - la «Iteración 1» de los proyectos que ya existen se crea al arrancar la API (`IterationEndpoints.CreateFirstForExistingAsync`, como `RecordExistingAsync`) y no en la migración. Motivos: se prueba con los tests, que usan la base de datos en memoria y no ejecutan migraciones; la migración se queda en esquema; y solo toca los proyectos sin iteraciones creados antes del arranque, para no cruzarse con uno que se esté creando;
  - se puede eliminar una iteración creada por error (la última, abierta, sin documentos y que no sea la 1);
  - el catálogo v1.4 experimental y el nuevo arbitraje no se bloquean con una iteración abierta: el primero no es parte del flujo y el segundo reutiliza las entradas de un trabajo ya terminado.
- **Cambios de criterio:**
  - frente al plan, un proyecto que ya existe y no tiene documentos recibe la «Iteración 1» abierta, no cerrada: si no, su primer documento tendría que ir a una «Iteración 2»;
  - la iteración abierta solo bloquea cuando ya hay algún documento: el test del arranque descubrió que, en un proyecto vacío, el catálogo pasaba a pedir «Cierra la documentación» en lugar de «Termina al menos una ronda»; ahora un proyecto sin documentos ve los pasos igual que antes.
- **Lo que no cambia:** la numeración de los documentos (`DOC-01`… por orden de subida en todo el proyecto), las cabeceras de la documentación, los prompts y las entradas de las fases. Un test comprueba que, tras crear la «Iteración 1», un proyecto ya hecho da los mismos documentos y el mismo flujo que antes.
- **Tests:** 966 en verde (951 + 15 nuevos: `IterationRulesTests`, `IterationTests` y tres en `ProjectFlowTests`). Cambian solo los tres de `FullFlowTests` que suben un archivo y lanzan una ronda, que ahora cierran antes la documentación; el primero comprueba además el motivo y la iteración del archivo.
- **En Docker (mismo día):** el autor hizo la copia de la base de datos (`pg_dump`, formato propio, en `concilia-antes-109.dump`, fuera de git con `*.dump` en `.gitignore`) y, con su permiso, se reconstruyeron la API y la web. La migración se aplicó sin errores y los 7 proyectos tienen su «Iteración 1» cerrada con todos sus documentos; el único archivo sin iteración es el `.zip` de estilo de un proyecto. Ningún flujo quedó bloqueado. Claude revisó Documentos y Preguntas en Edge sin ventana, con un proyecto de prueba que después borró: la iteración abierta con sus notas y «Cerrar documentación», y Preguntas bloqueada con «Cierra la documentación de la iteración 2.».
- **Pendientes:**
  - la revisión del autor en el navegador;
  - el paso 110 (ids estables).

## 26-10-2026, 11:30 (sesión)

El autor revisó en el navegador el paso 109 y pidió seguir con los pasos siguientes sin parar mientras no haya nada que preguntarle. Paso 110: ids estables en el catálogo y el backlog.

- **Qué se hizo:**
  - `StableIds` (Core): al guardar, cada elemento conserva el id que tenía en el borrador que se sustituye (con el prefijo de su tipo y una sola vez); lo nuevo, una copia o un id escrito a mano toma el siguiente número de su prefijo;
  - `CatalogDraft` y `BacklogDraft` separan `Renumber` (lo que genera un trabajo, numerado seguido como antes, y la corrección `TIPO` de `PlatformFixes`) de `Normalize` (lo que guarda el usuario, con ids estables);
  - `DeliverableVersions.IdsOfJobAsync`: los ids de todas las versiones del mismo trabajo, que no se vuelven a dar;
  - `PhaseContext.GapsInIds`: las comprobaciones del borrador no aplican `ID-SEQ`; las salidas de los modelos, sí (el validador de los modelos no cambia, así que `docs/evolucion-prompt-requisitos.md` no se toca);
  - web y descripciones de la API: ya no dicen que los ids se renumeran al guardar.
- **Decisión de Claude (detalle de una decisión cerrada):** «lo nuevo toma el siguiente número» se interpreta como el siguiente que no se haya dado nunca en el historial del borrador, no el siguiente al mayor de ahora; si no, borrar RF-010, guardar y añadir otro requisito volvería a dar RF-010 a algo distinto, y el historial de cada elemento del paso 113 mezclaría dos requisitos. Una generación nueva (otro trabajo) vuelve a empezar en 1, como decía el plan.
- **Cambio de criterio:** sustituye a «la plataforma renumera tras cada edición» (pasos 51 y 55).
- **Tests:** 974 en verde (966 + 8). Cambian los dos tests de la renumeración (`CatalogDraftTests` y `BacklogDraftTests`), que ahora comprueban los ids estables; nuevos `StableIdsTests` (6), un borrador con huecos que se valida mientras la misma salida de un modelo daría `ID-SEQ`, y los ids del historial del mismo trabajo.
- **Pendientes:** reconstruir la API y la web en Docker (no hay migración: solo código), con permiso del autor; el paso 111.

## 26-10-2026, 12:45 (sesión)

Paso 111 del hito 22: la iteración de cada elemento y la cobertura de cada entregable (código; el paso lo cierra la revisión del autor en el navegador, que el plan pide antes de los prompts nuevos).

- **Qué se hizo:**
  - `ElementIterations` (Core): fragmento → documento → iteración; una pregunta, las de sus fuentes; un requisito, las de sus fuentes y sus preguntas; una historia, las de sus requisitos;
  - `ProjectIterations` (API): la iteración de cada documento con la numeración de `LoadDocumentsAsync`, la cobertura del plan de un trabajo, las iteraciones que faltan y la cobertura de lo que ya existía al arrancar;
  - `GET /projects/{id}/element-iterations`: la iteración de cada documento y cada pregunta, y cuántas iteraciones hay;
  - `Deliverable.Iterations` y `DeliverableVersion.Iterations` (migración `AddDeliverableIterations`, que solo añade): se rellenan al generar (catálogo y backlog, por el plan; mockup, por su backlog), se copian en cada versión y vuelven al recuperar una; `DeliverableView` lleva `iterations` y `missingIterations`;
  - exportaciones: «Iteración: N» o «Iteraciones: 1, 2» en Word y PDF junto a cada requisito; `iteracion-N` en Jira y Azure DevOps (épica, historia y tarea); la trazabilidad, con la iteración de cada requisito, historia, fragmento y pregunta;
  - web: etiqueta «It. 1, 2» y filtro por iteración en preguntas, catálogo y backlog, la iteración en el panel de trazabilidad, lo que incluye y le falta a cada entregable (también el mockup) y lo que incluye cada versión del historial.
- **Detalles decididos por Claude (dentro de decisiones cerradas):**
  - un elemento tiene una lista de iteraciones, no una sola, porque puede citar documentación de varias;
  - la web recalcula las de los requisitos y las historias con el mapa de documentos y preguntas, para que sigan a lo que el usuario edita antes de guardar;
  - las iteraciones solo se muestran, con su filtro, cuando el proyecto tiene más de una, y en el historial cuando alguna versión pasa de la primera: un proyecto de una sola iteración se ve igual que antes;
  - «le falta» cuenta solo las iteraciones cerradas con documentos: con una abierta no se puede generar nada;
  - Gherkin no lleva la iteración (el plan solo la pide en Word, PDF, Jira y Azure DevOps);
  - el parámetro de las iteraciones en `DeliverableRules.Generated` es opcional, para no tocar los tests que no tienen que ver con este paso.
- **Tests:** 983 en verde (974 + 9): `ElementIterationsTests` (7), dos en `IterationTests` y comprobaciones nuevas en el flujo completo. Ningún test anterior cambia.
- **Pendientes:**
  - copia de la base de datos antes de aplicar `AddDeliverableIterations` en Docker, reconstruir la API y la web con permiso del autor y su revisión en el navegador, que cierra el paso 111;
  - después, el paso 112 (preguntas centradas, prompts v0.13), que empieza por el test de que los modos de siempre dan el mismo prompt y las mismas entradas que la v0.12, y en el que Claude mide el tope de fragmentos relacionados y lo propone al autor.

## 26-10-2026, 13:15 (sesión)

Cierre del paso 111.

- El autor hizo la copia de la base de datos (`concilia-antes-111.dump`) y, con su permiso, se reconstruyeron la API y la web. La migración `AddDeliverableIterations` se aplicó sin errores; los 20 entregables y las 27 versiones recibieron al arrancar su cobertura («Iteración 1») y a ninguno le falta nada.
- Para la revisión, Claude creó el proyecto «Prueba paso 111», con dos iteraciones cerradas y tres preguntas puestas a mano en la base de datos (de la iteración 1, de la 2 y de las dos), sin lanzar fases para no llamar a los modelos. Se borró después de la revisión.
- El autor revisó en el navegador los pasos 110 y 111: sus proyectos se ven como antes, los ids no se renumeran al guardar, y en el proyecto de prueba se ven las dos iteraciones, las etiquetas «It. N» y el filtro por iteración. Paso 111 cerrado.
- **Siguiente:** el paso 112 (preguntas centradas, prompts v0.13).

## 26-10-2026, 13:45 (sesión)

Paso 112, primera parte: el test de que los modos de siempre no cambian, antes de tocar nada.

- **Qué se hizo:** `V012SnapshotTests` guarda en `tests/fixtures/v0.12-snapshot/` lo que da hoy la v0.12 y lo compara en cada ejecución:
  - el prompt y todos los ficheros de `input/` de cada fase y papel (preguntas, catálogo y backlog, propuesta y árbitro, y sugerencias), con unas entradas fijas (el documento de ReservaSalas, preguntas y respuestas de ejemplo, las propuestas de `prompts/v0/ejemplo/` y el emparejamiento con el embedder `Fake`);
  - en el flujo completo (`FullFlowTests`), las entradas que guarda en su plan la ronda, el catálogo y el backlog lanzados como siempre (documentación, preguntas anteriores, respuestas, catálogo y datos del proyecto).
- **Regla:** si uno de estos tests falla, ha cambiado un modo de siempre y se corrige el código, nunca la instantánea. Solo una versión nueva de los prompts de siempre la volvería a grabar (`CONCILIA_UPDATE_SNAPSHOTS=1`).
- **Tests:** 990 en verde (983 + 7 casos de la instantánea; las comprobaciones del flujo completo van dentro de su test).
- **Siguiente:** medir con el proyecto de clínicas el tope de fragmentos relacionados (`RelatedFragments`) y proponerlo al autor con datos; después, los prompts del modo centrado.

## 26-10-2026, 14:15 (sesión)

Paso 112, segunda parte: medición del tope de fragmentos relacionados (opción C), para proponerlo al autor.

- **Cómo:** `scripts/evaluacion/medir-fragmentos-relacionados.cs`, con la documentación de «Clinicas Veterinarias v0.11» (21 documentos, 896 fragmentos, unos 28.051 tokens estimados) y los embeddings en local (29 s para todos los fragmentos). Como aún no hay una segunda iteración real (la del paso 116), se simula: cada documento como si llegara tras los anteriores, y dos tandas (DOC-15 a 21 tras 1 a 14; DOC-11 a 21 tras 1 a 10). Un fragmento anterior está relacionado si su parecido con algún fragmento nuevo llega a 0,70. Resultados en `docs/fragmentos-relacionados.md`.
- **Resultados (desde 0,70):** con un documento nuevo, mediana de 9 fragmentos relacionados (unos 270 tokens), percentil 90 de 21 (unos 580) y máximo de 26 (unos 610). Con las tandas, 57 fragmentos (unos 1.360 tokens, el 9 % de lo anterior) y 90 (unos 2.430, el 18 %). Con 0,80 salen entre la mitad y la cuarta parte.
- **Lectura:** en clínicas, lo relacionado es poco y barato; el ahorro de la opción C frente a leerlo todo (A) viene de no leer el resto: en la tanda grande, unos 12.400 + 2.430 tokens obligatorios frente a los 28.051 de todo. El tope solo protege a proyectos mucho más grandes (el máximo de documentación es de 300.000 tokens).
- **Propuesta al autor:** un tope de 20.000 tokens estimados de fragmentos relacionados, tomando primero los más parecidos (unas 8 veces el máximo medido y en torno a la sexta parte de la ventana de 128k); lo que no entre sigue consultable por tramos. Pendiente de su aprobación.
- **Decisiones del autor (26-10-2026):** el tope de fragmentos relacionados es de 20.000 tokens estimados, los más parecidos primero (la propuesta de Claude); y los prompts v0.13 del modo centrado los revisa antes de que se escriba el código que los usa.

## 26-10-2026, 14:45 (sesión)

Paso 112, tercera parte: borradores de los prompts v0.13 del modo centrado, para la revisión del autor antes del código.

- `prompts/v0/preguntas_centradas.md` (A y B) y `prompts/v0/arbitro_preguntas_centradas.md`, con sus esquemas en `prompts/v0/esquemas/`. No los usa nada todavía: los modos de siempre no cambian (lo comprueba la instantánea de la v0.12).
- **A y B:** reciben las iteraciones del foco y la de cada documento (`{{ITERACIONES}}`, fuera de las cabeceras de la documentación), las preguntas ya hechas con su estado, la documentación nueva y los fragmentos relacionados (lectura obligatoria), y la documentación entera y el catálogo validado (para consultar). Escriben preguntas nuevas (con `contradice` si contradicen una respuesta o un requisito validado) y revisiones de las pendientes (`reformular`, `resuelta`, `obsoleta`).
- **Árbitro:** une las preguntas nuevas como siempre, con el emparejamiento (y una línea `previa` cuando una nueva se parece a una ya hecha), y decide cada revisión a partir de `input/revisiones.txt`, donde la plataforma las agrupa por la pregunta a la que se refieren, sin IA.
- **Pendiente:** la revisión del autor; después, el código del paso.

## 26-10-2026, 15:15 (sesión)

Revisión del autor de los borradores de los prompts v0.13 del modo centrado.

- Organización de las versiones de los prompts (pedido del autor): no se mueven a carpetas por subversión, porque la plataforma los incluye en la DLL por su ruta y el validador de Python y los tests los leen ahí; en su lugar, `prompts/v0/README.md` tiene una tabla con la subversión en que nació cada fichero, en cuáles cambió y cómo ver una versión anterior en git.
- **Decisiones del autor sobre los cuatro puntos:**
  1. el catálogo validado: tras profundizar, con datos, el autor elige que la plataforma dé **los requisitos relacionados de lectura obligatoria** (`input/requisitos_relacionados.json`) y el catálogo entero solo para consultar. Medición con clínicas (235 requisitos, unos 24.900 tokens): eligiendo los que citan un fragmento relacionado (a) o se parecen a lo nuevo desde 0,70 (b), con un documento nuevo salen de 0 a 24 requisitos (hasta unos 2.600 tokens) y con las tandas, 28 y 31 (unos 3.000); a y b se complementan (con el DOC-07 nuevo, 4 y 19). Tope de 20.000 tokens, como los fragmentos;
  2. la línea `previa` en el emparejamiento, aprobada;
  3. la reformulación que mantiene el árbitro se aplica con su historial, y `resuelta` y `obsoleta` son propuestas, aprobado;
  4. una revisión de un solo modelo la decide el árbitro, aprobado.
- **Siguiente:** el código del paso 112.

## 26-10-2026, 17:00 (sesión)

Paso 112: el código de las preguntas centradas en unas iteraciones (prompts v0.13).

- **Qué se hizo:**
  - Core: `PhaseDefinition.For(…, focused)`, con los prompts y esquemas v0.13; campos nuevos de `PhaseInput` (`Iterations`, `NewDocumentation`, `RelatedFragments`, `RelatedRequirements`, `Revisions`) y el marcador `{{ITERACIONES}}`; `FocusedRound` (ficheros de `input/`, bloque de iteraciones y revisiones agrupadas por pregunta sin IA); `FocusPlan` en el plan, que no se escribe en las rondas de siempre; `RelatedContext` (fragmentos y requisitos relacionados con embeddings, tope de 20.000 tokens); `ArbiterMatching.AgainstPrevious` y `MatchingFile.WithPrevious` (líneas `previa`); `PhaseValidator.ValidateFocusedQuestions` (`SIN-NUEVA`, `REF-PREG`, `REF-REQ`, `REV-DUP`, `REV-TEXTO`, `ARB-REV`); `QuestionRules.ApplyRevisions` y el enlace `contradice` en `FromRound`; `IterationRules.ValidateFocus`; `FakePhaseOutput` responde como una ronda centrada.
  - API: `POST /projects/{id}/question-rounds` con `{ "focus": [...] }` opcional; `FocusedRoundInput` construye las entradas al lanzarla; el árbitro recibe las revisiones agrupadas y las líneas `previa`; al terminar se aplican las revisiones. Las ejecuciones guardan la versión con la que se crearon (antes, `JobRunner` ponía siempre `v0.12` al terminar), y el nuevo arbitraje de una ronda centrada usa la `v0.13`.
  - Datos: migración `AddFocusedQuestions`, que solo añade (en `Questions`, el enlace, la propuesta y el historial, este como JSON; en `Jobs`, el foco), con valores por defecto para las filas que ya existen.
  - Web: «Todas las iteraciones» o «Centrarse en…» junto al botón de la ronda (en cuanto hay más de una iteración); «Centrada en la iteración N» en la ronda; y en cada pregunta, «Contradice P-003», la propuesta «Resuelta/Obsoleta, según lo nuevo» con su motivo, y el historial de cambios.
- **Detalles decididos por Claude:** la ronda centrada no es un tipo de trabajo nuevo, para que el flujo, la web y los informes la traten como cualquier ronda; las entradas se construyen al lanzarla (los embeddings de clínicas tardan unos 30 s en local); la línea `previa` no se confunde con un par en la corrección `ARB-FALTA`, que solo lee `1:… 2:… mismo`.
- **Tests:** 1.002 en verde (990 + 12): `FocusedRoundTests` (11) y `FocusedRoundFlowTests` (la ronda centrada por la API con `Fake`: foco guardado, `v0.13`, ficheros de A y del árbitro, pregunta nueva que cita lo nuevo y propuesta «resuelta» en una pendiente con su historial; y una ronda con todas las iteraciones sigue en `v0.12`). Ningún test anterior cambia; la instantánea de la v0.12 sigue igual.
- **Pendientes:** copia de la base de datos y migración en Docker, revisión del autor en el navegador; el paso 113.

## 27-10-2026, 07:15 (sesión)

Cierre del paso 112.

- El autor hizo la copia de la base de datos (`concilia-antes-112.dump`) y, con su permiso, se reconstruyeron la API y la web. La migración `AddFocusedQuestions` se aplicó sin errores: las 252 preguntas que ya había quedaron con el historial vacío y sin propuesta, y la API las lee bien.
- Para la revisión, Claude creó «Prueba paso 112» con dos iteraciones cerradas por la API y, en la base de datos, una ronda normal y otra centrada en la iteración 2 con sus efectos (una pregunta nueva, una que contradice una respuesta, una reformulación con su historial y una propuesta «resuelta» con discrepancia), sin llamar a los modelos. Se borró después.
- El autor revisó en el navegador el selector «Todas las iteraciones / Centrarse en…», el foco de la ronda, las preguntas enlazadas, la propuesta y el historial: «está todo bien». Paso 112 cerrado.
- **Siguiente:** el paso 113 (actualizar el catálogo con unas iteraciones), empezando por los borradores de sus prompts para la revisión del autor.

## 27-10-2026, 07:45 (sesión)

Paso 113, primera parte: borradores de los prompts v0.13 para actualizar el catálogo con unas iteraciones, para la revisión del autor antes del código.

- `prompts/v0/catalogo_actualizacion.md` (A y B) y `prompts/v0/arbitro_catalogo_actualizacion.md`, con sus esquemas. No los usa nada todavía.
- **A y B:** con la lectura de la opción C, como en las preguntas centradas (la documentación nueva, los fragmentos relacionados y los requisitos validados relacionados, enteros; el catálogo y la documentación, para consultar), y las respuestas con `nueva="si"` en las contestadas después de validar el catálogo. Escriben `output/cambios.json`: requisitos nuevos (`N-001`…; la plataforma les da el id definitivo de su tipo), modificados (enteros, con su id y sin cambiar de tipo) y eliminados, cada uno con su motivo y sus fuentes. Prioridades: fidelidad, conservar lo validado (no se modifica para mejorarlo), cobertura y sin repeticiones.
- **Árbitro:** une los nuevos con el emparejamiento entre A y B y contra el catálogo (líneas `existente:`), y decide cada modificación y eliminación a partir de `input/cambios.txt`, donde la plataforma las agrupa por requisito sin IA; consulta `input/fuentes.txt`, con los fragmentos que citan los cambios.
- **Pendiente:** la revisión del autor; después, el código del paso.

## 27-10-2026, 10:30 (sesión)

Paso 113: actualizar el catálogo validado con unas iteraciones (prompts v0.13).

- **Revisión del autor de los borradores:** aprobados los cuatro detalles de Claude (cambiar el tipo es eliminar y proponer uno nuevo; una contradicción sin aclarar no se cambia, porque ya se preguntó; una respuesta es «nueva» si se contestó o se cambió después de validar el catálogo; la salida es `output/cambios.json`).
- **Qué se hizo:**
  - Core: `PhaseKind.CatalogUpdate` (trabajo `catalog-update`) recorrido por la definición de la fase, el plan, los ids con prefijo, el emparejamiento y los informes; `CatalogUpdateRound` (ficheros de `input/`, respuestas con `nueva="si"`, cambios agrupados por requisito y fuentes del árbitro); `ValidateCatalogUpdate` (`REF-REQ`, `CAMBIO-DUP`, `SIN-NUEVA`, `TIPO`, `ARB-CAMBIO`); corrección `CAMBIO-DISC`; `ArbiterMatching.AgainstExisting` (la línea `existente`, que generaliza la `previa` del paso 112); `CatalogUpdate` (aplicar, aceptar y rechazar) y el error `CAMBIO` en las comprobaciones del borrador; guardar conserva `eliminados`; versión `Updated`; `FakePhaseOutput` responde como una actualización.
  - API: `POST /projects/{id}/catalog-update-jobs`, con la condición de la ronda que cubre cada iteración (`CatalogUpdateInput`); `StoreUpdateAsync` aplica los cambios a la copia de trabajo; `accept-change` y `reject-change`; los ids que no se reutilizan siguen las actualizaciones hasta la última generación desde cero; informe con `update`; comparación y nuevo arbitraje también para este trabajo.
  - Web: «Actualizar con…» en el paso Catálogo, cuando el catálogo validado no incluye alguna iteración cerrada; en cada requisito, el cambio propuesto con aceptar o rechazar y su historial; filtro «Solo cambios propuestos»; la actualización en el informe y en el historial de versiones («Actualizada con iteraciones nuevas»).
- **Detalles decididos por Claude:** el árbitro no puede tapar un desacuerdo directo (modificar frente a eliminar): la plataforma lo marca como discrepancia con un aviso, en lugar de pedir una reparación; aceptar o rechazar un cambio se hace sobre lo guardado (con cambios sin guardar, los botones se desactivan), con un endpoint, para que las reglas del historial estén en la plataforma y no en la web; un requisito eliminado sigue con su historial en `eliminados`, que la plataforma conserva al guardar porque la web no lo conoce.
- **Sin migración:** el origen `Updated` se guarda como texto y el tipo de trabajo es una cadena.
- **Tests:** 1.013 en verde (1.004 + 9): `CatalogUpdateTests` (8) y `CatalogUpdateFlowTests`. Ningún test anterior cambia.
- **Pendientes:** reconstruir la API y la web en Docker (sin migración) y la revisión del autor; el paso 114 (actualizar el backlog), con sus prompts revisados antes del código.


## 27-10-2026, 08:57 (sesión)

Propuesta del TFG y nuevos pasos del hito 23, sin código.

- **Propuesta del TFG:** Claude redactó un borrador de los campos «Objetivos y problemas abordados», «Enfoque y herramientas» y «Fases del trabajo» a partir del README y del plan, para que el autor lo adapte (no se guarda en el repositorio). Al contrastarlo con el código, a petición del autor, se separó lo hecho de lo planificado:
  - lo planificado sin hacer: PURE (paso 105), AQUSA y `vale-ears` (paso 104), la prueba editando de verdad (paso 106), los pasos 114 a 116 y la memoria;
  - lo que se matizó: el informe de cada trabajo da tokens y tiempos, y los dólares los calcula `scripts/evaluacion/costes.cs`;
  - lo que no tenía respaldo: ningún paso medía la hipótesis (que la verificación cruzada mejora la fiabilidad frente a un solo modelo), y el paso 65 apunta a que puede no mejorarla (la unión se parece a A; 2 de las 15 contradicciones abiertas solo las detecta A y ninguna solo B).
  - Se comprobaron fuera del repositorio los datos de PURE (Ferrari, Spagnolo y Gnesi, RE 2017: 79 documentos, unas 34.000 frases) y de AQUSA (Lucassen, Dalpiaz, van der Werf y Brinkkemper, Requirements Engineering, 2016; marco QUS de 13 criterios, de los que la herramienta comprueba una parte).
- **Decisión del autor:** se añaden al hito 23 los pasos 117 a 121, propuestos por Claude:
  - 117, congelar la versión antes de evaluar (etiqueta de git y `docs/evaluacion/version.md`);
  - 118, el autor revisa la referencia (la lista de `ejemplos/README.md`, la comprobación del paso 65 y la lista de la segunda iteración del paso 116), porque la hizo Claude;
  - 119, 3 repeticiones de cada fase en clínicas desde la misma entrada, con la estabilidad entre repeticiones medida con `ProposalMatcher` (estimación: unos 20–30 $ y unas 2 horas);
  - 120, Concilia frente a un solo modelo: recall, precisión y F1 de A solo, B solo y la unión frente a la referencia, si las discrepancias sirven y el coste;
  - 121, SOL ‖ SOL, para saber si lo que aporta el patrón viene de usar dos modelos distintos.
  Orden: 117 antes que cualquier ejecución de la evaluación; después 104 a 106, 118, 119, 120 y 121.
- **Cambio de criterio:** la evaluación con precision, recall y F1 del punto 3 de «Después» pasa al hito 23 (paso 120); allí queda la aprobación por umbral.
- **Decisión abierta nueva:** la referencia del catálogo y del backlog en el paso 120 (la versión validada tras el paso 106 o una lista hecha a mano del proyecto mediano), al empezar el paso.
- **Pendientes:** los de antes (Docker y revisión del paso 113, y el paso 114).

## 27-10-2026, 11:00 (sesión)

Reconstrucción en Docker con el paso 113 (sin migración; los datos siguen igual) y paso 114, primera parte: borradores de los prompts v0.13 para actualizar el backlog, para la revisión del autor antes del código.

- **Revisión en el navegador del paso 113:** Claude recomienda preparar un proyecto de prueba (con el `plan.json` de su trabajo copiado a la carpeta de datos) y revisarlo junto con el paso 114, para separar los fallos de la web de los de los modelos del paso 116.
- `prompts/v0/backlog_actualizacion.md` (A y B) y `prompts/v0/arbitro_backlog_actualizacion.md`, con sus esquemas. No los usa nada todavía.
- **Antes de los modelos, la plataforma calcula el impacto sin IA** (`input/impacto.txt`): del catálogo del que salió el backlog al validado ahora, los requisitos modificados (como eran y como son), eliminados y nuevos sin historia, y las historias que citan uno modificado o eliminado (`input/historias_afectadas.json`, enteras, de lectura obligatoria). El catálogo y el backlog validados enteros, para consultar.
- **A y B** escriben `output/cambios.json`: historias nuevas (`N-001`…, con su épica, existente o nueva), modificadas (enteras, citando por su id los criterios y las tareas que conservan, como en el paso 108) y eliminadas, cada una con su motivo. Prioridades: fidelidad, conservar lo validado (solo lo que pide el impacto), cobertura de los `RF` y `RI` nuevos y trazabilidad.
- **Árbitro:** une las historias nuevas con el emparejamiento entre A y B y contra el backlog (`existente:`), y decide cada modificación y eliminación a partir de `input/cambios.txt`, agrupadas por historia sin IA.
- **Pendiente:** la revisión del autor; después, el código del paso.


## 27-10-2026, 09:20 (sesión)

Cómo se hace la comparación de Concilia frente a un solo modelo (pasos 118 a 121), sin código.

- **Propuesta del autor:** comparar una ejecución de SOL, una de LUNA y la de los dos con el árbitro en el proyecto grande. Deja a Claude los detalles, con la condición de que el plan explique bien cómo hacerlo.
- **Decisiones de Claude, aceptadas por el autor:**
  - SOL solo y LUNA solo son las propuestas de A y B de cada trabajo de Concilia, no ejecuciones aparte: son independientes (el prompt no menciona al otro modelo) y parten de la misma entrada que la unión. Cuesta menos y la comparación es más justa.
  - Se mantienen 3 repeticiones (paso 119) y se compara fase a fase, no flujo contra flujo.
  - Se mide frente a una referencia y no contando: en el paso 65 la unión (209 requisitos) tenía menos que SOL (299) porque el árbitro quita repeticiones.
  - Referencia del proyecto grande: las 26 trampas revisadas por el autor, una lista de 40–60 funcionalidades hecha por el autor sin mirar los catálogos (cobertura) y una muestra de 30 requisitos por propuesta, revisada a ciegas (precisión). La revisión manual se hace sobre la primera repetición; las otras dos dan la variación.
- **Cambio de criterio:** se cierra la decisión abierta del mismo día con una opción distinta de las dos que había: ni la versión validada del paso 106 (que se queda para los cambios del usuario) ni una lista del proyecto mediano.
- **Plan:** los pasos 118 a 121 se reescriben como instrucciones (qué hace el autor, qué hace Claude, scripts `repeticiones.cs` y `un-solo-modelo.cs`, hojas de revisión en `docs/evaluacion/revision/`, tiempos y coste estimados: unas 3–4 h para la referencia, 20–30 $ y 2–3 h de ejecuciones, unas 5 h de revisión y 30–50 $ más para SOL ‖ SOL).
- **Limitaciones anotadas:** un solo proyecto, ficticio; la referencia la hace el autor; en el paso 65 la unión ya trató bien las 26 trampas, así que distinguirán poco; pocas discrepancias.

## 27-10-2026, 09:30 (sesión)

Revisión de la documentación para que no quede nada pendiente sin explicar, a petición del autor. Sin código.

- **Plan:**
  - nueva lista «Lo que queda, en orden» en «Dónde estamos»: el hito 22, el hito 23, la memoria, «Después» y lo abierto sin paso;
  - los pasos 117, 104, 105 y 106, que eran una línea, se explican como los 118 a 121: qué hace el autor, qué hace Claude, ficheros, tiempo, coste y limitaciones.
- **Detalles decididos por Claude:**
  - 105 (PURE) va antes que 104, en un proyecto en inglés, con cuatro criterios para elegir el documento y sin editar nada;
  - 104 mide AQUSA y `vale-ears` sobre las tres propuestas de cada fase del 105, y `vale-ears` solo sobre los requisitos EARS (`ears.Shall` marcaría los MASTeR, que usan *should* y *may* a propósito);
  - 106 va con ReservaSalas, porque los pasos 49 y 53 que cierra son de ese ejemplo, y se anota el tiempo que tarda el autor en revisar cada fase.
- **Comprobado fuera del repositorio:**
  - no se pudo confirmar el repositorio `RELabUU/aqusa-core` del plan; el que citan los artículos es `gglucass/AQUSA`;
  - `vale-ears` (`tbhb/vale-ears`, MIT) es de junio de 2026.
  Por eso el paso 104 empieza probando que las dos herramientas funcionan.
- **Puestos al día:**
  - `CLAUDE.md`: el estado de los pasos 112 a 114;
  - el README: las versiones de los prompts y lo que queda de la evaluación;
  - la trazabilidad: la etapa 14 (diseño de la evaluación), los siguientes pasos con su orden, las candidatas del 16-10 marcadas como decididas y los commits.
- **Memoria de Claude:** los pasos pendientes se escriben como instrucciones (qué hace el autor, qué hace Claude), y la lista de lo que queda se mantiene al día.
- **Pendientes:** los de la lista «Lo que queda, en orden».

## 27-10-2026, 13:30 (sesión)

Paso 114: actualizar el backlog validado con unas iteraciones (prompts v0.13).

- **Decisiones del autor:** aprobados los cuatro detalles de Claude de los borradores (una historia que pierde un requisito eliminado se modifica y solo se elimina si se queda sin ninguno; un `RNF`, `RA` o `RT` nuevo va como criterio o tarea; los criterios de las historias nuevas se escriben enteros; se ofrece actualizar con las iteraciones que el catálogo validado incluye y al backlog le faltan). Para revisar en el navegador los pasos 113 y 114, la opción 1: un proyecto de prueba preparado por Claude, revisado cuando esté el 114.
- **Qué se hizo:** `PhaseKind.BacklogUpdate` (trabajo `backlog-update`); `BacklogImpact` (el impacto sin IA); `BacklogUpdateRound`; `ValidateBacklogUpdate`; `CAMBIO-DISC` también para el backlog; emparejamiento de las historias nuevas contra el backlog; `BacklogUpdate` (aplicar, aceptar y rechazar) y el error `CAMBIO` en el borrador; guardar conserva `eliminadas`; `POST /projects/{id}/backlog-update-jobs`; aceptar y rechazar en un endpoint común con el catálogo; informe con `update` también aquí; web: `UpdateLauncher` para los dos pasos, y en cada historia el cambio propuesto y su historial.
- **Detalle decidido por Claude:** si el catálogo no ha cambiado desde que se generó el backlog, la actualización se rechaza con un mensaje, porque no habría nada que hacer; una historia eliminada guarda su épica en `eliminadas`.
- **Sin migración.**
- **Tests:** 1.020 en verde (1.015 + 5): `BacklogUpdateTests` (5); `CatalogUpdateFlowTests` ahora genera y valida el backlog, actualiza el catálogo y después el backlog, acepta la historia modificada y lo valida. Ningún test anterior cambia.
- **Pendientes:** reconstruir en Docker y preparar el proyecto de prueba para la revisión del autor de los pasos 113 y 114; el paso 115.


## 27-10-2026, 09:53 (sesión)

Comprobación de que lo que queda se puede hacer, a petición del autor. Sin código.

- **Comprobado:**
  - el repositorio y la plataforma: el código de los pasos 113 y 114 ya está;
  - `data/` se monta en el contenedor (`./data:/data`), así que los scripts de evaluación pueden leer las propuestas de A y B sin un endpoint nuevo;
  - el catálogo y el backlog se pueden volver a generar sin restricciones, que es lo que necesitan las repeticiones del paso 119;
  - el modelo de embeddings está en `models/`;
  - fuera del repositorio: `RELabUU/aqusa-core` (MIT, línea de comandos, una historia por línea, probado con Python 3.7), `tbhb/vale-ears` (MIT; reglas Syntax, Shall, PassiveVoice y WeakWords; no dice si reconoce las palabras clave en mayúsculas) y PURE en Zenodo (CC BY 4.0, en inglés, con un subconjunto en XML que Concilia admite y una versión más reciente).
- **Corrección:** el aviso de la mañana de que `RELabUU/aqusa-core` no se encontraba era erróneo. Se corrige en el plan y en la trazabilidad; la entrada anterior se deja como estaba.
- **Riesgos que se añaden al plan:**
  - el flujo en inglés no se ha probado nunca con modelos (ningún test ni ejecución real usa `en`): el paso 117 empieza con una ronda de preguntas en inglés, de en torno a 1 $;
  - AQUSA puede necesitar Python 3.7;
  - para la memoria no hay LaTeX en el equipo (Overleaf o MiKTeX).
- **Plan:** «Lo que queda, en orden» al día (113 y 114 hechos, falta revisarlos en el navegador) y el coste estimado del 116 (unos 15–20 $).

## 27-10-2026, 16:00 (sesión)

Cierre de los pasos 113 y 114.

- **Docker:** la API se reconstruyó con el paso 114 sin migración; la imagen de la web no se pudo reconstruir durante un rato (se agotaba el tiempo al pedir el token de Docker Hub), así que para la revisión Claude sirvió la web nueva con Vite en el puerto 5180, con una configuración temporal (fuera de git) que enviaba las llamadas a la API de Docker. Al terminar, Docker Hub volvió a responder y la web se reconstruyó; la configuración temporal se borró.
- **Proyecto de prueba:** «Prueba pasos 113 y 114», con dos iteraciones cerradas por la API y, con un script local que usa las clases de la plataforma, los `plan.json` de sus cuatro trabajos (catálogo, backlog y sus dos actualizaciones) en la carpeta de datos y, en la base de datos, el catálogo y el backlog actualizados en borrador: un requisito y una historia nuevos con su historial, una modificación y una eliminación propuestas en cada uno (una con discrepancia) y sus versiones. Una descripción de épica vacía daba un error de esquema y se corrigió en la base de datos. Se borró después, con sus carpetas.
- **Revisión del autor:** pasan los 1.020 tests en su equipo, y da el visto bueno a la revisión en el navegador. Pasos 113 y 114 cerrados.
- **Siguiente:** el paso 115 (desde cero, frente a lo anterior), cuando el autor lo diga (estaba al 96 % del límite de su suscripción).

## 27-10-2026, 12:25 (sesión)

Paso 115: desde cero, frente a lo anterior.

- **Diseño aprobado por el autor** tal como lo propuso Claude: se compara con la versión de justo antes de la generación (borrador o validada), no con la última validada; mismo emparejamiento y mismos umbrales que entre A y B (igual desde 0,90, cambiado desde 0,70), sin mirar los ids; se calcula una vez y se guarda; sin comparación en la primera versión, en las actualizaciones ni en el nuevo arbitraje.
- **Qué se hizo:** `PreviousVersion` (Core, la clasificación); `MatchingCache` acepta el nombre del fichero y guarda también `frente-anterior.json`; `JobPreviousVersion` y `GET /jobs/{id}/previous-version`; el informe con `previous` y el CSV con `ant_version`, `ant_igual`, `ant_cambiado`, `ant_nuevo` y `ant_desaparecido` al final; web: `previousVersion.ts` (la consulta) y `PreviousVersionMarks.tsx` (marca, filtro, lo de antes de un cambiado y los desaparecidos) en los editores del catálogo y del backlog, y la línea «Frente a lo anterior» en el informe del trabajo.
- **Sin prompts nuevos ni migración.**
- **Tests:** 1.024 en verde (1.020 + 4 de `PreviousVersionTests`). Un test anterior cambia en una línea: `FullFlowTests` comprobaba que la cabecera del CSV terminaba en las columnas del paso 100; ahora comprueba que las contiene y que termina en las del 115.
- **Docker:** reconstruidas la API y la web con autorización del autor (sin migración; Docker Hub volvió a agotar el tiempo una vez y al repetir funcionó). Con los datos de clínicas, el backlog del proyecto 33 se compara con su versión 1 validada: 22 historias iguales, 65 cambiadas, 7 nuevas y 19 desaparecidas. Los catálogos y el otro backlog se generaron antes del historial de versiones (23-10) y no tienen comparación; la API lo dice ahora con su motivo («El trabajo es de antes del historial de versiones…») en lugar de «no generó ninguna versión».
- **Revisión del autor:** da el visto bueno en el navegador. Paso 115 cerrado.
- **Siguiente:** el paso 116, la prueba real con clínicas en dos iteraciones.

## 27-10-2026, 13:10 (sesión)

Paso 116, preparación: la ronda que lo lee todo.

- **Decisiones del autor:** los dos caminos (actualizar y desde cero) en el mismo proyecto de clínicas, uno detrás de otro, sin programar la copia de un proyecto; que la prueba la ejecute Claude por la API, en lugar del autor; y que Claude decida si se mide la opción A. Claude la mide.
- **Condiciones de Claude para que la prueba valga:** responde con una hoja de respuestas del cliente escrita antes de ver ninguna salida (las sugerencias de la IA solo se aprueban si coinciden con ella) y anota en los resultados cada aceptación o rechazo de las propuestas, con su motivo.
- **Qué se hizo:** `ReadAllRound` y `POST /projects/{id}/question-rounds/read-all` (trabajo `questions-read-all`); la ronda centrada y esta comparten `LaunchRoundAsync`; `FocusedRoundInput` con `readAll` (todos los fragmentos anteriores en `input/relacionados.txt`; los requisitos relacionados, los de la opción C); `PhaseJobs.Create` acepta el tipo de trabajo; el worker no guarda sus preguntas; el informe la trata como una ronda, con la nota de que es experimental; la web la nombra en Ejecuciones.
- **Un fallo encontrado por el test antes del commit:** al principio la condición del worker hacía que la ronda cayera en la rama del catálogo y el backlog (NullReferenceException en `BacklogDraft.FromResult`); se corrigió dejando la rama de las preguntas y saltando solo el guardado.
- **Tests:** 1.025 en verde (1.024 + 1).
- **Pendientes:** los documentos de la iteración 2, su lista de cambios y la hoja de respuestas; reconstruir la API y la web; ejecutar la prueba.

## 27-10-2026, 13:20 (sesión)

Paso 116: primera ejecución real y un fallo del paso 112.

- **Preparación:** copia de la base de datos (`concilia-antes-116.dump`), API y web reconstruidas, iteración 2 («Seguimiento de octubre») creada en «Clinicas Veterinarias v0.11» con `DOC-22` a `DOC-27` y cerrada.
- **Ronda que lo lee todo, primer intento: falló.** A (SOL) escribió preguntas enlazadas a respuestas (`contradice` P-001) y la plataforma las rechazó con `REF-PREG` («no existe o no está respondida»), aunque P-001 está respondida; la reparación las quitó. B (LUNA) numeró sus preguntas desde P-064, siguiendo las del proyecto, en lugar de desde P-001 como pide el prompt, y no lo arregló en dos reparaciones (`ID-SEQ`). Sin las dos propuestas no hubo árbitro.
- **Causa del `REF-PREG`, un fallo del paso 112:** el validador comprueba `contradice` contra las preguntas respondidas del plan, y el plan de una ronda se crea sin ninguna; los tests daban la lista a mano. Con esto, ninguna ronda centrada podía enlazar una pregunta a una respuesta. Arreglo: el contexto de un plan centrado añade las preguntas respondidas de su foco (`FocusPlan.AnsweredCodes`). Test nuevo en `FocusedRoundTests`; 1.026 tests en verde, la instantánea de la v0.12 incluida.
- **Lo de LUNA no se toca por ahora:** es un error del modelo; si se repite, se le plantea al autor una corrección automática antes de hacerla.

## 27-10-2026, 14:05 (sesión)

Paso 116, a medias: el camino «actualizar» hasta el catálogo validado.

- **Ronda que lo lee todo (opción A), con el arreglo:** terminada (trabajo `de8001c0`), 29 preguntas, muchas enlazadas a la respuesta o al requisito que contradicen. LUNA volvió a numerar desde P-064 y la reparación lo corrigió. Un intento anterior (`3ccafd50`) corrió sin el arreglo porque la API no se había reconstruido (Docker Hub falló sin que se viera): se descarta para medir. Desde entonces se comprueba la fecha de la imagen tras cada reconstrucción.
- **Ronda centrada (opción C):** terminada sin reparaciones (`d5935386`), 28 preguntas (P-064 a P-091). Respondidas con la hoja: 15 por la hoja, 1 con una sugerencia basada en la documentación y 12 con la respuesta fija (`docs/resultados-paso-116/respuestas-camino-actualizar.md`). La hoja solo responde cuando su fila contesta exactamente la pregunta; las de detalle siguen las reglas.
- **Actualización del catálogo:** terminada sin reparaciones (`220fae39`): 22 modificaciones, 1 eliminación y 10 requisitos nuevos, todos correspondientes a un cambio I2 o a una respuesta; se aceptaron todos, se marcaron revisadas 2 discrepancias y el catálogo quedó validado (`docs/resultados-paso-116/revision-catalogo-actualizacion.md`).
- **Incidencias para proponer al autor al final:** nginx corta a los 60 s y lanzar una ronda centrada o una actualización en clínicas tarda más (devuelve 504 aunque la tarea se lanza); LUNA numera desde P-064 en las rondas centradas (3 de 3).
- **Parada:** el autor se va y el equipo pierde la conexión; se para sin nada en marcha.
- **Queda:** actualizar el backlog y validarlo; el camino «desde cero» (ronda con todas, catálogo y backlog); el análisis y las tablas de coste.

## 03-11-2026, 13:30 (sesión)

Paso 116 terminado: el resto de la prueba real y su análisis.

- **Reanudación:** Docker estaba parado tras el apagado del equipo; se levantaron los contenedores, sin reconstruir nada y sin tareas a medias.
- **Camino «actualizar», final:** actualización del backlog sin reparaciones (`3f6ee98e`; a LUNA la detuvo la plataforma al compactar con la salida ya escrita): 21 modificaciones, 1 eliminación (HU-027, la cita para varias mascotas) y 9 historias nuevas, todas por cambios I2. Se aceptaron todas y se validó.
- **Camino «desde cero»:**
  - ronda con todas las iteraciones (`945abc03`), con 9 preguntas que se respondieron por las reglas (ninguna en la hoja; las sugerencias eran suposiciones);
  - catálogo, cuyo primer intento falló por LUNA (`74e56390`: 15 minutos sin actividad, después `should` en `notacion` y una reparación que no lo corrigió) y se relanzó una vez (`6fe013f7`, válido);
  - backlog (`19f8d067`).
  Los dos se validaron marcando las discrepancias como revisadas.
- **Resultados** (`docs/resultados-paso-116/README.md`, también en la v0.13 de `docs/evolucion-prompt-requisitos.md` y en `docs/costes/costes.md`):
  - detección completa en los dos caminos y en las dos lecturas;
  - actualizar conserva idéntico el 91 % de los requisitos y el 95 % de las historias (desde cero, el 0 %);
  - el coste es parecido (5,85 $ frente a 5,44 $);
  - leerlo todo salió más barato que la opción C (0,95 $ frente a 1,67 $);
  - desde cero dejó 18 «[POR DEFINIR]» más en el catálogo.
  El coste total de la prueba fue de unos 16 $ con los intentos fallidos y descartados.
- **Cambios en el script de costes:** nombres de los trabajos nuevos y la ronda centrada como fase propia; la ronda que lo lee todo queda fuera de los totales del flujo, como los nuevos arbitrajes.
- **Decisión de Claude al responder:** la hoja responde una pregunta solo cuando su fila contesta exactamente lo preguntado; las de detalle siguen las reglas. Aplicado igual en los dos caminos.
- **Pendientes para el autor:**
  - revisar los resultados;
  - decidir las propuestas de mejora: el tiempo de nginx, la numeración de LUNA en las rondas centradas, la línea del error de esquema, el coste de consultar al actualizar y medir la opción C con una documentación grande;
  - revisar la lista de cambios de la iteración 2 en el paso 118.
  Después, el hito 23.

## 03-11-2026, 14:15 (sesión)

Paso 122: las mejoras de la prueba real.

- **Decisión del autor:** hacer las propuestas 1 (nginx), 2 (la numeración de LUNA) y 3 (la línea del error de esquema), y la 5 (medir la opción C con una documentación grande, paso 123). La 4 (el coste de actualizar) la deja a Claude, que no la hace: con una sola medición no se sabe si el coste es estable, y cambiaría la opción C que decidió el autor.
- **Qué se hizo:**
  - `proxy_read_timeout 5m` en `/projects` y `/jobs` de nginx;
  - la corrección automática `ID-SEQ` en las rondas centradas (`PlatformFixes.FixQuestionNumbers`): renumera desde P-001 las preguntas nuevas seguidas que empiezan en otro número, solo sus ids;
  - `PhaseTask.Locate` da a los errores `SCHEMA` la línea del elemento de su ruta que tiene id.
  Los prompts no cambian.
- **Tests:** 1.028 en verde (1.026 + 2).
- **Pendientes:**
  - reconstruir la API y la web (sin migración) cuando lo autorice el autor;
  - diseñar con él el paso 123.

## 03-11-2026, 14:00 (sesión)

Paso 123, a medias: la opción C con una documentación grande.

- **Decisiones del autor:** medirlo con un documento público de PURE (frente a ampliar clínicas o dejarlo como limitación) y reconstruir Docker con el paso 122 (hecho; imágenes comprobadas).
- **Documento:** PURE v2.0 (Zenodo, registro 7118517, CC BY 4.0), «2009 - peppol.pdf» (PEPPOL D2.1, requisitos del Virtual Company Dossier), 127 páginas y unos 96.000 tokens. Se descartaron los otros de más de 60.000 tokens por ser sistemas técnicos. Partido con pypdf, sin cambiar nada más, por el inicio de la sección 4: páginas 1–90 (unos 71.000 tokens) como iteración 1 y 91–127 (unos 25.000) como iteración 2. Proyecto nuevo «PURE PEPPOL VCD (paso 123)» (id 38), en inglés, sin ronda ni catálogo de la iteración 1: solo se miden las dos rondas.
- **Ronda que lo lee todo (opción A), `f5a6a2d0`: falló entera.** A (SOL) y B (LUNA) compactaron dos veces sin escribir su salida, también al repetirse: leerlo todo no cabe en los 128.000 tokens de contexto. Es el caso para el que se diseñó la opción C.
- **Ronda centrada (opción C), `540b4dda`:** lanzada y detenida a los pocos segundos reiniciando la API, porque el autor tenía que irse y el equipo pierde la conexión (`InterruptedJobs` la cerró como interrumpida).
- **El 504 de nginx no volvió a salir** al lanzar con el paso 122.
- **Queda:** lanzar de nuevo la ronda centrada en el proyecto 38, escribir `docs/resultados-paso-123/` (con la atribución de PURE y cómo partir el documento) y cerrar el paso.

## 04-11-2026, 08:30 (sesión)

Paso 123 terminado.

- **Reanudación:** Docker parado tras el apagado; se levantaron los contenedores, con las imágenes del paso 122, sin reconstruir.
- **Ronda centrada (opción C) en el proyecto PEPPOL (`d3aa44f7`):** válida a la primera, sin reparaciones, en 3,3 minutos y por 0,87 $ (548.088 tokens de entrada y 24.691 de salida). 10 preguntas en inglés: 13 propuestas de A (SOL), ninguna de B (LUNA) y 3 descartadas por el árbitro. Citan 31 fragmentos de la parte nueva y 13 de la anterior.
- **Frente a la ronda que lo lee todo (`f5a6a2d0`, del día anterior):** aquella falló entera (cuatro ejecuciones detenidas al compactar por segunda vez sin escribir) y gastó unos 1,35 $ estimados sin resultado.
- **Conclusión, con el paso 116:** leerlo todo es igual de bueno y más barato con documentación pequeña, pero no cabe con grande; la opción C vale para cualquier tamaño. Es también la primera ronda del flujo en inglés, y funciona.
- **Detalle encontrado:** las repeticiones de una tarea se guardan al final con la hora de inicio del primer intento, así que su duración por intento no es real (la del trabajo sí). Viene de los reintentos de antes; anotado, sin cambiar.
- **Pendientes para el autor:**
  - revisar los resultados de los pasos 116 y 123;
  - decidir si se lee todo cuando la documentación es pequeña (la propuesta 4, ahora con datos de los dos extremos);
  - si conviene repetir la ronda centrada por LUNA, que no propuso nada.
  Después, el hito 23.

## 04-11-2026, 09:00 (sesión)

Decisiones pendientes de los pasos 116 y 123, cerradas con el autor.

- **El autor sigue las recomendaciones de Claude y no se hace nada antes de evaluar:**
  1. **Leer todo cuando la documentación es pequeña y la opción C cuando es grande:** no se cambia la lectura. Hay una sola ejecución de cada caso, el umbral no está medido y cambiarla antes de congelar la versión obligaría a repetir las mediciones. La opción C funciona en todos los tamaños. Queda como hallazgo y mejora futura.
  2. **Repetir la ronda centrada de PEPPOL por LUNA:** no se repite. Se mira en el paso 105 (PURE, en inglés) y en las repeticiones del paso 119; anotado en el paso 105.
  3. **El CSV solo con lo nuevo de una iteración** (la decisión abierta del hito 22): se cierra sin hacerlo, como mejora futura.
- **Dónde queda:**
  - las tres, en la sección «Después» de `docs/plan-de-construccion.md` (punto 5, «Mejoras futuras de las iteraciones del proyecto»), junto con la duración real de cada repetición de una tarea;
  - también en «Qué hay que mejorar» de los resultados de los pasos 116 y 123, en las decisiones abiertas de CLAUDE.md y de la trazabilidad (ninguna del hito 22) y en el paso 105.
- **Siguiente:** el hito 23, en otra sesión, empezando por el paso 117.


## 04-11-2026, 09:15 (sesión)

Hito 23 empezado: paso 117 (la versión congelada que se evalúa).

- **Antes de tocar nada, propuesta al autor, que la aprueba («haz lo que creas mejor»):**
  - **Prueba en inglés:** la ronda centrada del paso 123 no basta, porque usa otro prompt (v0.13). La ronda normal (v0.12) no se había usado nunca en inglés, y es el primer paso del 105. Se hace con el documento del 105, para comprobar también cómo se extrae.
  - **Documento del paso 105:** `2005 - microcare.pdf` de PURE v2.0 (Zenodo 7118517, CC BY 4.0), el SRS del *Voucher Management System* de Microcare: 33 páginas, unos 11.000 tokens, industrial y con varios módulos y usuarios con permisos. Alternativa: `2008 - vub.pdf` (trabajo de clase). Descartados: `keepass` (un solo usuario), `puget sound` («Confidential») y `cctns` (corto, datos policiales). Se miraron los PDF de 8 a 45 páginas del dataset descargado en el paso 123.
- **Prueba en inglés (job `5aec98d2`, proyecto 39, «PURE · prueba en inglés (paso 117)», idioma `en`):**
  - el PDF se extrae bien: 877 líneas, con títulos y listas;
  - la ronda es válida a la primera, sin reparaciones, en 4 minutos y por 0,50 $ (191.980 tokens de entrada y 30.257 de salida);
  - 39 preguntas en inglés, con 107 fragmentos citados: A 37, B 20; unión con 18 de las dos, 19 solo de A y 2 solo de B; 5 desviaciones; emparejamiento y árbitro de acuerdo en el 70 %;
  - LUNA sí propone preguntas, al contrario que en el paso 123;
  - no hizo falta cambiar código ni prompts;
  - un fallo del cliente, no de la plataforma: el primer `POST /projects` con el cuerpo en la línea de órdenes de Git Bash llegó con la codificación rota y se rechazó sin crear nada;
  - resultado y su informe guardados en `docs/evaluacion/prueba-ingles-paso-117/` (por la API: la shell no tiene permiso para leer `data/jobs`), y después el proyecto se borró, como dice el plan.
- **Comprobaciones antes de congelar:**
  - `git status` limpio;
  - 1.028 tests de .NET, lint y build de la web, y los tests de Python (16, 105 y 46; `jsonschema` en un entorno virtual del scratchpad);
  - imágenes del 03-11 (13:44 y 13:46), posteriores al commit del paso 122 (`f063fd6`, 13:34). Desde entonces solo han cambiado `docs/` y `CLAUDE.md`, y los 30 prompts y esquemas de `prompts/v0/` están byte a byte en la `Concilia.Core.dll` de la imagen;
  - `claude --version` en el contenedor: 2.1.283, la de las 419 ejecuciones guardadas con versión.
- **`docs/evaluacion/version.md`:**
  - el commit, las imágenes y los tests;
  - los prompts por modo;
  - los modelos de cada papel, sacados de las ejecuciones guardadas sin leer `.env`;
  - la configuración: umbrales, lotes, pantallas, topes; tres valores se podrían cambiar en `.env`, y su valor por defecto en el compose es el mismo;
  - la versión de Claude Code y la prueba en inglés.
- **Sin contenedores reiniciados ni reconstruidos, y sin migraciones.**
- **`costes.md` no se regenera:** la prueba era de un proyecto ya borrado. Al hacer el paso 105, el script deberá mostrar los proyectos de PURE por su nombre: hoy solo conoce los de los ejemplos y anonimiza los demás como «proyecto interno».
- **Pendiente del autor:** confirmar la etiqueta `evaluacion-1` (en el commit de este paso, sin push). Siguiente: el paso 105.
- **Etiqueta (09:30):** el autor deja la decisión a Claude («haz lo que consideres mejor»). Se crea `evaluacion-1` en `bbe1167`, sin push: es local y se deshace con `git tag -d`. Desde el código del paso 122 solo cambia documentación. Este apunte va en un commit `docs:` posterior, que no cambia la versión evaluada.

## 04-11-2026, 09:35 (sesión)

**Resumen para la bitácora (04-11-2026, memoria: la introducción)**

- **Contexto:** el autor empieza la memoria por el capítulo 1. Antes, Claude repasó a fondo `docs/` (trazabilidad, plan, bitácora reciente, evolución de los prompts, experimentos, costes, resultados de los pasos 65, 116 y 123 y la versión congelada). A la vez trabaja otra sesión en el paso 105; no se tocan sus ficheros.
- **Antecedentes de la memoria (22-10-2026, sin entrada hasta hoy):**
  - el autor confirma que es de **tipo B**, aunque el formulario de propuesta marque el A;
  - estructura nueva del autor, que sustituye a la del 14-10: 1 Introducción (la sección 3, «Métodos y herramientas», sin «estado del arte»); 2 Desarrollo (2.1 especificación del sistema, 2.2 construcción del sistema, 2.3 validación de la solución); 3 Conclusiones; sin Metodología ni Resultados;
  - esqueleto en `memoria/tfg/memoria.tex` sobre la plantilla de la UZ (fuera de git, como toda `memoria/`), MiKTeX instalado para el usuario y `memoria/tfg/compilar.ps1`, que hace pdflatex, biber y dos pasadas más.
- **Qué se hizo hoy:** la introducción, en las páginas 1 a 4 (unas 2.100 palabras, el 21 % del máximo de 10.000):
  - motivación (el análisis es caro, los LLM se equivocan sin avisar) e hipótesis;
  - objetivo general y seis específicos, O1 a O6 (flujo completo, verificación cruzada, calidad y trazabilidad, fiabilidad y coste, iteraciones, evaluación), para usarlos en «Cumplimiento de objetivos»; alcance y lo que queda fuera;
  - contexto: prácticas en el equipo de análisis de Integra Tecnología y las tres condiciones de la empresa que marcan el diseño (pasarela LiteLLM con SOL y LUNA y 128k de contexto, sin embeddings en la pasarela, confidencialidad);
  - métodos: forma de trabajo por hitos y pasos con mediciones reales, el uso de Claude Code como asistente de programación (para el anexo VII), las técnicas (EARS, MASTeR, Gherkin, verificación cruzada y el riesgo de autopreferencia, embeddings, PURE, AQUSA, `vale-ears`, recall, precisión y F1) y una tabla de herramientas, distinguiendo Claude Code como asistente y como ejecutor de los modelos;
  - estructura de la memoria.
- **Bibliografía:** las entradas de ejemplo de la plantilla se sustituyen por 18 referencias, con sus datos comprobados en la web (Mavin 2009, Rupp 2020, Großer 2024, ISO 29148, Ji 2023, Arora 2024, Du 2024, Panickssery 2024, Reimers 2019 y 2020, Ferrari 2017, Lucassen 2016, y las páginas de Gherkin, el modelo de embeddings, ONNX Runtime, `vale-ears`, Claude Code y LiteLLM).
- **Compila sin errores ni referencias sin resolver** (19 páginas en total).
- **Pendiente del autor**, marcado con `% PENDIENTE` en el `.tex`: el equipo y su trabajo diario, las fechas de las prácticas y el papel de cada director; la redacción del párrafo sobre el uso de la IA, que debe coincidir con el anexo VII; y la estructura de la memoria cuando se defina el contenido del capítulo 2.

## 04-11-2026, 09:55 (sesión)

**Resumen para la bitácora (04-11-2026, memoria: correcciones de la introducción y secciones 2.1 y 2.2)**

- **Decisiones del autor sobre la introducción:**
  - contexto sin hablar del equipo, de su trabajo diario ni del papel de cada director; fechas de las prácticas: del 7-09-2026 al 17-02-2027. Se quita también la frase sobre el responsable del equipo y la lectura por partes;
  - uso de la IA: el autor ha tomado todas las decisiones y se ha apoyado en Claude Code para desarrollarlas; en la memoria, igual, apoyándose en Claude Code para mejorar la redacción. Se quita la frase sobre los proyectos ficticios hechos con ayuda de Claude (queda para la validación).
- **Encargo del autor para el capítulo 2:** en la 2.1, el diagrama de alto nivel con una explicación general de cada elemento; en la 2.2, los diagramas de despliegue, estados y secuencia, en el orden que mejor encaje y explicados en profundidad; la 2.3, vacía por ahora.
- **Qué se hizo:**
  - 2.1, sobre `diagrama-alto-nivel-tfg-iteraciones.png` (el de las iteraciones, 27-10): usuario, documentación por iteraciones, contexto de entrada, coordinador general, las cuatro fases, modelos A, B y C, dónde se usan los embeddings y el almacenamiento compartido;
  - 2.2, en el orden despliegue → estados → secuencia (qué piezas hay, qué reglas aplica la API y cómo colaboran en un trabajo): contenedores y servicios externos; las tres máquinas de estados (fase con avance y vigencia, iteración y pregunta); y el catálogo desde cero en diez pasos, con las variantes de actualizar y del mockup;
  - antes de escribir, se comprobó contra el código lo que dicen los diagramas: `docker-compose.yml`, los Dockerfile y `nginx.conf` (puertos, rutas, SSE sin búfer, 5 minutos y 1 hora), las rutas de la API, `StepState` de `ProjectFlow`, `JobQueue` y `JobWorker`, los argumentos de Claude Code, los tiempos de 15 y 30 minutos, una reparación y la consulta cada 3 s de la web;
  - las figuras anchas van en página apaisada (`rotating`) y la de secuencia a página completa; las cuatro imágenes, copiadas a `memoria/tfg/img/`.
- **Cifras:** introducción, unas 2.070 palabras; capítulo 2, unas 4.400; total, unas 6.500 de 10.000. El PDF tiene 30 páginas con las preliminares y las figuras. Compila sin errores.
- **Matices que señala el texto:** el diagrama de despliegue muestra la API de Anthropic para el mockup, pero en la versión evaluada el mockup va por la pasarela con SOL; se dice así.
- **Pendientes:** la revisión del autor; la 2.3 y las conclusiones, cuando las pida.

## 04-11-2026, 10:20 (sesión)

**Resumen para la bitácora (04-11-2026, memoria: título y diagrama de despliegue)**

- **Título del TFG (autor):** «Evaluación del uso de grandes modelos de lenguaje (LLMs) para la automatización del análisis de un proyecto software» / «Evaluation of the Use of Large Language Models (LLMs) for Automating Software Project Analysis», en la portada, la página del resumen y las propiedades del PDF. Para que la portada siga en una página, dos espacios en blanco más cortos (3,56 → 2,2 cm y 1,76 → 1,2 cm).
- **Diagrama de despliegue fiel a la versión evaluada (petición del autor):** se quita la API de Anthropic (el mockup va por la pasarela con SOL desde el proyecto grande de ejemplo), la pasarela dice «SOL: A, árbitro, sugerencias y mockup», la configuración ya no menciona el token de la suscripción, y Hugging Face sube a la altura del modelo de embeddings. Editado el SVG con un script y convertido a PNG con Edge sin ventana, al mismo tamaño (3744 × 2020). Los originales quedan como `memoria/diagrama-despliegue-con-anthropic.svg` y `.png`.
- **Texto de la 2.2.1:** los servicios externos pasan de tres a dos (pasarela y Hugging Face).

## 04-11-2026, 10:20 (sesión)

Paso 105 hecho: el flujo completo con un documento público de PURE, en inglés, con `evaluacion-1`.

- **Proyecto 40, «PURE · microcare»** (idioma `en`, sistema «the Voucher Management System»), con `2005 - microcare.pdf`. Ejecutado por Claude por la API, sin editar nada.
- **Resultado:** todo a la primera, sin reparaciones ni ejecuciones detenidas. 46 minutos y 9,29 $:

  | Fase | Coste | Resultado |
  | --- | --- | --- |
  | Preguntas | 0,57 $ | 40: 20 de las dos propuestas, 17 solo de A, 3 solo de B |
  | Sugerencias | 0,23 $ | |
  | Catálogo | 0,98 $ | 122 requisitos: 142 de A, 115 de B; 7 discrepancias |
  | Backlog | 0,72 $ | 34 historias: 50 de A, 28 de B; 7 discrepancias |
  | Mockup | 6,81 $ | 21 pantallas, 22 ejecuciones, 25 minutos |
- **Coste del mockup:** el plan estimaba 7–9 $ para todo el flujo, pero el mockup solo había costado 7–21 $ en otros proyectos. Se avisó al autor antes de lanzarlo, con una nueva estimación de 6–12 $, y lo aprobó.
- **Sugerencias:** 1 de la documentación (aprobada con «Aprobar todas»), 11 propuestas guardadas tal cual y 28 decisiones del cliente.
  - En muchas de las 28, «la primera opción» no aplica: piden al cliente un dato. Regla aplicada:
    - en cada elección, la primera opción;
    - un «whether X» sin alternativa, «sí»;
    - lo que solo aporta el cliente, «still to be decided by the client».
  - Las 28 respuestas, en `docs/evaluacion/pure/respuestas-decisiones-cliente.json`. Lo pendiente llega al catálogo como `[TBD]` (24 requisitos).
- **Validar sin editar:** la plataforma exige revisar las discrepancias. Solo se marcó «La he revisado» en las 7 del catálogo y en las 7 del backlog; el informe da 0 cambios del usuario.
- **Hallazgos:**
  - **los textos fijos de la plataforma siguen en español** en un proyecto en inglés:
    - la narrativa «Como… quiero… para…» y «Tarea» en la web, la comparación y Gherkin;
    - Word y PDF;
    - el prefijo «A decidir por el cliente:».

    Mejora futura («Después», punto 6), sin `evaluacion-2`: corregirlo no exige repetir ejecuciones. El paso 104 monta la entrada de AQUSA desde los campos del backlog;
  - **los requisitos sin condición empiezan en minúscula** («the Voucher Management System SHALL…»): mirar en el paso 104;
  - **el árbitro del backlog adopta la granularidad de B:** 14 historias de la unión juntan 2 o 3 de A, y no cita 74 de los 176 criterios de las historias que une. Lo mide el paso 120.
- **El PDF no se copia en el repositorio:** lleva el copyright de Microcare y el repositorio no tiene licencia. Se anotan su descarga y su SHA-256.
- **Archivos:**
  - `docs/evaluacion/pure.md`;
  - en `docs/evaluacion/pure/`: el catálogo en Word y PDF, el backlog en Gherkin, el mockup, el CSV del informe y las respuestas.
- **`costes.cs`:** muestra por su nombre los proyectos «PURE …». También sale así el del paso 123, antes «Proyecto interno 4». Anotado en `version.md` como cambio que no toca la aplicación. `costes.md` regenerado.
- **Sin reconstruir ni reiniciar contenedores.**
- **Siguiente:** el paso 104 (AQUSA y `vale-ears`).

## 04-11-2026, 10:16 (sesión)

**Resumen para la bitácora (04-11-2026, memoria: resumen y revisión de los diagramas contra el código)**

- **Resumen y abstract** redactados: el problema, qué genera Concilia, la verificación cruzada con embeddings y la revisión del analista, lo que añade la plataforma (validación, trazabilidad, iteraciones, exportaciones) y tres resultados ya medidos (las contradicciones de los proyectos de ejemplo, ninguna preferencia del árbitro por su modelo y menos del 1 % de coste del segundo modelo en clínicas). Palabras clave en los dos idiomas. Con `% PENDIENTE` para los resultados del hito 23.
- **Revisión de los diagramas contra el código** (`ProjectFlow`, `DeliverableRules`, `QuestionRules`, `IterationRules`, `PhaseJobs`, `PhaseExecutor`, `CatalogUpdate`, `nginx.conf`, Dockerfiles):
  - **alto nivel:** fiel a su nivel de abstracción; el texto aclara que los coordinadores son papeles (las reglas del flujo y la tarea de fase común) y que `/data` es, físicamente, la base de datos y la carpeta de ficheros;
  - **despliegue:** ya corregido (sin la API de Anthropic);
  - **estados:** tres diferencias corregidas en el SVG: un trabajo que falla vuelve al estado del entregable si ya había uno («si ya había uno, vuelve a su estado»); validar exige que no haya errores ni cambios por decidir, y las discrepancias no lo impiden («[sin errores ni cambios por decidir]», antes «[nada por revisar]»); las preguntas tampoco se validan ni se desactualizan;
  - **secuencia:** dos diferencias corregidas: la API solo guarda el plan en `data/jobs/{id}` y el `input/` de cada modelo lo escribe el `JobWorker` en la carpeta de cada ejecución; y cada salida se valida y se repara en su propia rama del `par`, en cuanto termina, no después. Se añade el paso «sigue solo si A y B tienen salida válida» y que el árbitro también se repara y que se marcan sus desviaciones. El diagrama crece 92 px.
  - Editados los SVG con scripts y convertidos a PNG con Edge sin ventana; los anteriores quedan como `memoria/diagrama-estados-anterior.*` y `memoria/diagrama-secuencia-catalogo-anterior.*`.
- **Correcciones del texto** que venían de los mismos errores o de cifras viejas: 63 operaciones de la API (no 42, que era la cifra del 20-10); el estado de una fase tras un fallo y con condiciones que dejan de cumplirse; qué impide validar; las preguntas sin validación ni vigencia; dónde se preparan las entradas y cuándo se sortea el orden de las propuestas (al crear el trabajo, en el plan); la validación y la reparación por rama; la reparación del árbitro.
- **Cifras:** introducción, unas 2.070 palabras; capítulo 2, unas 4.700. Compila sin errores.

## 04-11-2026, 10:22 (sesión)

**Resumen para la bitácora (04-11-2026, memoria: conclusiones sin la validación)**

- **Encargo del autor:** rellenar el capítulo 3 salvo lo que depende de la validación, que es lo último y aún no está decidido cómo se hace.
- **Qué se hizo** (unas 1.530 palabras):
  - **resumen del trabajo:** qué es Concilia, el cambio de rumbo de los lotes al flujo completo y lo que hace la plataforma alrededor de los modelos, con las cifras del plan (23 hitos, 123 pasos, 258 commits, más de 1.000 tests);
  - **cumplimiento de objetivos:** O1 a O5 cumplidos, cada uno con lo que lo respalda (en O3, Jira probado en real y Azure DevOps solo en formato); O6, pendiente;
  - **aportaciones propias:** separadas de lo ajeno (modelos, Claude Code, modelo de embeddings, notaciones y bibliotecas);
  - **valoración crítica:** las tres decisiones que explican el resultado y cinco limitaciones (los modelos y la ventana de 128k, la variabilidad, el coste del mockup, el 69–74 %, los datos ficticios hechos con ayuda de la IA, un solo usuario y una tarea cada vez);
  - **trabajos futuros:** del «Después» del plan y de las mejoras pendientes;
  - **valoración personal:** un borrador marcado para que el autor lo haga suyo.
- **Pendiente**, con `% PENDIENTE` en el `.tex`: el resultado de la validación en el resumen del trabajo, el objetivo O6 y la valoración de la hipótesis.
- **Cifras:** introducción, unas 2.070 palabras; capítulo 2, unas 4.700; capítulo 3, unas 1.530; total, unas 8.300 de 10.000. Quedan unas 1.700 para la 2.3 y lo pendiente de las conclusiones.

## 04-11-2026, 10:50 (sesión)

**Resumen para la bitácora (04-11-2026, memoria: revisión con ojos de tribunal)**

- **Encargo del autor (permanente):** revisar la memoria como un miembro del tribunal, para que todo lo que aporta valor esté reflejado y quede profesional y técnica, y contar en el chat cada cambio.
- **Contenido añadido** (todo comprobado contra el código y `docs/`):
  - 2.2.4, evolución de los prompts: tabla de v1 a v0.13 con el cambio principal y el resultado medido de cada versión (cifras de `evolucion-prompt-requisitos.md` y de la trazabilidad);
  - 2.2.5, calidad del software: 1.028 tests (xUnit), las referencias en Python con pruebas de mutación, los embeddings frente a la biblioteca de sus autores, el flujo completo con el proveedor simulado sin llamar a la pasarela, la instantánea de la v0.12, el test de OpenAPI y la integración continua (GitHub Actions);
  - 2.1: párrafo «Seguimiento y medición» (consola en directo, informe y CSV, vista A | árbitro | B, volver a arbitrar) y, en el mockup, el `.zip` de estilo y las 8 direcciones de estilo;
  - 2.2.1: usuario sin privilegios en el contenedor y el mockup en un `iframe` con `sandbox`;
  - 2.2.3, paso 6: cifras de la calibración (37 de 48, 77 %; 99 % del consenso de los árbitros) y por qué no se calibró con el árbitro; paso 7: un listado con un requisito del árbitro de ReservaSalas (`de`, `discrepancia`, `explicacion`);
  - 1.3: palabras clave de EARS en español; elección de bibliotecas por licencia (JsonSchema.Net y QuestPDF descartadas, MigraDoc fijada en la 6.2.4 MIT); OpenAPI y Swagger;
  - estructura de la memoria y entradilla de la 2.2, con las dos subsecciones nuevas.
- **Presentación:** «Tabla» en lugar de «Cuadro»; índice de listados en castellano (antes «Listings», vacío) y con tildes; Inconsolata para el texto monoespaciado (antes una fuente de mapa de bits muy espaciada); más interlineado en la tabla de prompts.
- **Errores propios corregidos al revisar:** «C#» sin escapar (rompía la compilación), «pruebas de la web» (solo hay lint y compilación) y la cifra del 99 % (son pares, no requisitos).
- **Cifras:** introducción, unas 2.160 palabras; capítulo 2, unas 5.850 (con la tabla y el listado); capítulo 3, unas 1.530; total, unas 9.550. **Por encima de lo razonable** con la 2.3 sin escribir: se propone al autor recortar y llevar detalle a los anexos.
- **Pendientes que se proponen al autor:** recorte y anexos (hoy con texto de relleno), capturas de la interfaz, lista de acrónimos y una breve comparación con otras aproximaciones en la introducción.

## 04-11-2026, 10:55 (sesión)

**Resumen para la bitácora (04-11-2026, lista de contenido de la memoria)**

- **Encargo del autor:** analizar todo el proyecto, sobre todo `docs/`, y sacar la lista de lo que tiene peso y debería estar en una memoria profesional y técnica; después, guardarla en `docs/`.
- **Qué se hizo:** `docs/contenido-memoria.md`, ordenado según la estructura de la memoria (introducción, 2.1, 2.2, 2.3, conclusiones y aspectos transversales), con lo imprescindible marcado y el documento de origen de cada cifra. Separa en la 2.3 lo ya medido (pasos 65, 103, 105, 116, 123, calibración y costes) de lo pendiente que responde a la hipótesis (104, 106, 118 a 121), y lista las amenazas a la validez.
- **Comprobado contra el borrador** (`memoria/tfg/memoria.tex`, por palabras clave): faltan el resultado del experimento del sesgo del árbitro, la versión congelada `evaluacion-1`, las opciones de lectura de las iteraciones (A y C, pasos 116 y 123) y las amenazas a la validez junto a los resultados. Lo demás está cubierto.
- **Sin cambios** en el código, los prompts ni el borrador de la memoria.

## 04-11-2026, 12:30 (sesión)

Paso 104 hecho: métricas externas de calidad sobre lo que generó el paso 105.

- **Herramientas, en `C:\TFG\herramientas\`, fuera del repositorio:**
  - **AQUSA:** `RELabUU/aqusa-core`, commit `3043743`.
    - Python 3.8.20 creado con `uv` 0.12.24, con `nltk` 3.4.5 y `yattag` 1.11.1 exactos. `uv` no ofrece la 3.7 del README para Windows.
    - Los datos de NLTK, en su propia carpeta.
    - Con historias de prueba marca bien la que hace dos cosas. Una sin «so that» no es defecto en QUS.
    - Esta versión solo aplica 6 criterios de QUS.
  - **Vale 3.24.0 y `vale-ears` 0.1.0,** con SHA-256 comprobado:
    - no distingue mayúsculas y la minúscula inicial pasa;
    - `ears.Syntax` no admite comas dentro de la condición ni dos condiciones;
    - el vocabulario del paquete, si se activa, anula `ears.Shall` (no se activa, como en su README).
  - **Versiones:** con al menos dos semanas. Se descartó `uv` 0.13.7, publicada el día anterior.
- **`scripts/evaluacion/metricas-externas.cs`:**
  - **`extraer`:** API y `data/runs/`, solo las salidas de A y B de los trabajos del 105. La lanzó el autor, porque los permisos impiden a Claude leer `data/` (ahí está también el documento interno B), y el autor lo eligió así frente a dar permiso o usar solo la API.
  - **`medir`:** AQUSA y Vale. La lanzó Claude.
  - **Historias:** «As {como}, I want to {quiero}, so that I can {para}», porque `quiero` y `para` empiezan por un verbo.
  - **Requisitos:** solo los EARS.
  - **Pruebas:** `medir` se probó antes solo con la unión, sacada de la API, y esa prueba se borró.
- **Revisión a mano de cada aviso:**
  - **`ears.Syntax`:** 17 de 18 son comas en la condición; el real es el RF-038 de LUNA, con «it» de sujeto.
  - **`ears.WeakWords`:** los 3 avisos son «Good», un valor de la escala.
  - **La voz pasiva:** solo cuenta en la respuesta del sistema, tras «SHALL»; en la condición es el uso normal de EARS.
  - **AQUSA:** 15 de 23 avisos `atomic.conjunctions` son dos acciones; el resto, dos objetos de una acción.
- **Resultado:**
  - requisitos EARS con un defecto real: SOL 5,1, LUNA 9,6 y la unión 7,0 por cada 100;
  - historias con dos acciones: 6,0, 21,4 y 17,6.

  Las 6 historias de la unión con dos acciones juntan cada una 2 o 3 historias atómicas de SOL: confirma con una herramienta externa el hallazgo del paso 105.
- **No se hizo** clínicas en inglés: habría que generarlo de nuevo, con coste.
- **Pendiente para el autor:** revisar los casos dudosos de la revisión (pasivas dentro de la respuesta, historias de la unión) si van a la memoria.
- **Siguiente:** el paso 106 (prueba como analista con ReservaSalas), que necesita al autor editando en el navegador.

## 04-11-2026, 12:50 (sesión)

Tras el paso 104, a petición del autor («haz lo que consideres que puede aportar valor»).

- **¿El árbitro del backlog junta historias de A en todos los backlogs?** Comprobado sin coste, con `/jobs/{id}/comparison` de los 11 backlogs terminados:
  - de un 0 % a un 57 % de la unión junta 2 o más historias de A; es más frecuente cuando A propone muchas más que B;
  - con las mismas propuestas de clínicas, el árbitro v0.11 juntó 26 y un nuevo arbitraje v0.12 ninguna: variación, no una regla fija del prompt;
  - AQUSA no se puede pasar a los demás, que están en español.

  Tabla en `docs/evaluacion/metricas-externas.md`.
- **Decisión de Claude:**
  - no se corrige ahora, porque cambiaría la versión congelada;
  - el paso 119 cuenta estas uniones en cada repetición;
  - la mejora (que la plataforma marque como discrepancia, sin IA, la historia que junta varias de una misma propuesta, y una regla en el prompt) queda en «Después», punto 7.
- **Paso 106 preparado, sin coste:**
  - proyecto 41 «ReservaSalas analista», con el sistema «el sistema ReservaSalas» (el nombre por defecto habría metido «analista» en cada requisito);
  - `DOC-01.txt` subido y documentación cerrada;
  - plantilla `docs/evaluacion/analista.md` para los tiempos y las notas del autor.

  La primera ronda la lanza el autor, que es quien hace de analista.


## 04-11-2026, 12:45 (sesión)

**Resumen para la bitácora (04-11-2026, memoria: capturas, anexos, acrónimos y comparación con otras aproximaciones)**

- **Decisiones del autor:** recortar solo cuando se pase del límite, avisando; los anexos pueden ocupar lo que haga falta; la evolución de los prompts va a un anexo; capturas de clínicas hechas por Claude con la mejor calidad; lista de acrónimos; párrafo de comparación con otras aproximaciones; año de la portada, 2027.
- **Capturas** (9, a escala ×2, del proyecto «Clinicas Veterinarias v0.11», solo leyendo): catálogo, trazabilidad de RF-037, ronda centrada con P-070 (contradice P-004), HU-016 con su criterio en Gherkin, informe del trabajo, comparación A | árbitro | B filtrada por desviaciones, consolas de las tres ejecuciones y el mockup (inicio y agenda). Siguen un mismo caso, el plazo de cancelación que pasa de 12 a 24 horas en la segunda iteración. Herramienta: Edge sin ventana con el puerto de depuración y puppeteer-core 23.11.1 en la carpeta temporal (lanzarlo desde puppeteer fallaba; conectarse sí funciona). El estado guardado de la web se limpia en cada captura. El mockup se recorta antes de una tarjeta con «Clave de prueba: undefined», un fallo del modelo.
- **Anexos** (sustituyen al texto de relleno): A, instalación y puesta en marcha; B, evolución de los prompts (la tabla que estaba en la 2.2.4, que queda como un párrafo) y los 17 ficheros de instrucciones; C, calibración del emparejamiento (fidelidad frente a Python, método, barrido de umbrales y matriz 3 × 3); D, coste (precios, flujo de clínicas por fase, coste por papel y error del estimador); E, ejemplos de las exportaciones (dos páginas del PDF, el `.feature` de HU-016 y sus filas en el CSV de Jira).
- **Otros cambios:** lista de acrónimos (24, a mano, porque `glossaries` necesita Perl); en 1.3, «Verificación cruzada y otras aproximaciones», con autoconsistencia (Wang et al., ICLR 2023) y LLM como juez con su sesgo de posición (Zheng et al., NeurIPS 2023), comprobadas en la web; los anexos se titulan «Anexo» (antes «Apéndice») y `\cref` dice «anexo B»; las comillas angulares y otros signos en los listados; portada con 2027.
- **Datos corregidos al revisar:** el mockup capturado es el del 26-10 (49 pantallas, backlog de la iteración 1), no el de 40 pantallas; el CSV importado en Jira fue el del 23-10 («un CSV de este mismo proyecto, con el mismo formato»); MASTeR y PURE sin desarrollo del acrónimo, porque no se pudo confirmar.
- **Extensión:** 9.164 palabras de texto corrido (9.879 con pies, tablas y listados), con la 2.3 sin escribir. Hay que reorganizar antes de redactarla: se avisa al autor.
- **PDF:** 52 páginas. Compila sin errores.

## 04-11-2026, 13:00 (sesión)

Nombre de la «opción C».

- **Decisión del autor:** la «opción C» del diseño del hito 22 no decía lo que hace. Pasa a llamarse **lectura relacionada** («lectura de lo nuevo y lo relacionado»): el modelo lee entera la documentación nueva y los fragmentos anteriores que se le parecen (y, si hay catálogo validado, los requisitos relacionados) y consulta el resto. La A pasa a ser **lectura completa** (leerlo todo) y la B, **«solo lo nuevo»**. Era la recomendación de Claude, frente a «lectura selectiva» y «lectura dirigida».
- **Dónde se cambia:** solo en la documentación (CLAUDE.md, el plan, la trazabilidad, la evolución de los prompts, el contenido de la memoria, los resultados de los pasos 116 y 123, la hoja de respuestas y el CHANGELOG de los prompts), con «en el diseño, opción C» donde se cuenta la decisión. Esta bitácora no se reescribe: en las entradas anteriores, «opción C» es la lectura relacionada, «opción A» la lectura completa y «opción B» «solo lo nuevo».
- **El código no cambia ahora** (comentarios y textos de la API que dicen «option C» u «opción C»), para no tocar la versión congelada `evaluacion-1`; se cambia después de la evaluación.


## 05-11-2026, 08:45 (sesión)

**Resumen para la bitácora (05-11-2026, memoria: nueve anexos más)**

- **Encargo del autor:** añadir los nueve anexos propuestos y buscar más candidatos. Los anexos no cuentan para el límite de palabras.
- **Anexos nuevos** (14 en total, en este orden: A instalación, B cronología, C decisiones, D modelo de datos, E API, F evolución de los prompts, G prompt del árbitro, H validaciones, I calibración, J pruebas, K proyectos de ejemplo, L coste, M incidencias, N ejemplos de entregables):
  - **cronología:** etapas por fechas y la evolución del número de tests (de 289 a 1.028);
  - **decisiones de diseño:** 23 decisiones con las alternativas descartadas y el motivo, sacadas de `CLAUDE.md`, el plan, la bitácora y la trazabilidad;
  - **modelo de datos:** diagrama en TikZ de las 8 tablas (comprobado contra `AppDbContext` y las entidades: relaciones, índices únicos, borrado en cascada, papeles `A`, `B`, `ARB`, `SUG`, `MOCK` y los 6 orígenes de una versión) y una descripción de cada tabla;
  - **API:** las 63 operaciones en 10 grupos, generadas desde `docs/api/openapi.json` con un script;
  - **prompt del árbitro del catálogo** (v0.12) entero, copiado en `memoria/tfg/anexos/`;
  - **validaciones:** los códigos de error, avisos y correcciones automáticas, sacados de los comentarios de `PhaseValidator`, `PlatformFixes` y los demás validadores;
  - **pruebas:** 532 métodos (1.028 casos) por área, más 167 pruebas de Python;
  - **proyectos de ejemplo:** los dos proyectos, las 26 trampas del grande y los 18 cambios de la segunda iteración;
  - **incidencias:** 22 fallos de las pruebas reales con su causa y su solución.
- **Referencias desde el cuerpo** a cada anexo nuevo y descripción de los anexos en la 1.4. «Lectura relacionada» en lugar de describir la opción C sin nombre.
- **Al revisar:** la fuente de la memoria es ahora Latin Modern (el preámbulo se cambió fuera de esta sesión, presumiblemente el autor: se respeta); `"` rompe la compilación con `babel` en español; la `matrix` de TikZ dentro de `\resizebox` necesita `ampersand replacement`; el diagrama se rehízo sin flechas que crucen cajas.
- **Extensión:** 9.244 palabras de texto corrido (9.959 con pies, tablas y listados), con la 2.3 sin escribir. PDF de 76 páginas.

## 05-11-2026, 10:30 (sesión)

**Resumen para la bitácora (05-11-2026, repositorio: qué se sube y quién aparece como autor)**

- **Encargo del autor:** revisar qué carpetas y ficheros están en GitHub y quitar a Claude de los commits, para salir solo él como contributor.
- **Revisión de lo subido:** nada sensible (sin claves; `.env`, `data/`, `models/` y `memoria/` ignorados; solo direcciones `.invalid` y `localhost`). Se mantienen `CLAUDE.md` (instrucciones del proyecto), `.claude/settings.json` (ajustes compartidos: impiden leer `.env` y `data/`) y la skill `frontend-design` en `.agents/` con `skills-lock.json` (con su licencia; documenta el diseño del hito 14). Se añade `.claude/settings.local.json` al `.gitignore`.
- **Historial reescrito:** 257 de los 266 commits llevaban `Co-Authored-By: Claude`. Se quitó esa línea de cada mensaje (`git filter-branch --msg-filter`, en una copia aparte); se comprobó commit a commit que el contenido, el autor, las fechas y el resto del mensaje no cambian. La etiqueta `evaluacion-1` se movió a su commit nuevo (sigue sin subir). Copia de la historia anterior en la rama local `backup/antes-de-quitar-coautor`.
- **Hashes:** cambiaron todos. Las referencias de la documentación se actualizaron (91 en esta bitácora, más CLAUDE.md, el plan, la versión congelada, la evolución de los prompts, el CHANGELOG y el README de las mutaciones); `docs/evaluacion/version.md` dice los antiguos: `bbe1167` era `6d34025` y `f063fd6` era `d0dc673`.
- **Para que no se repita:** `attribution` vacío en `.claude/settings.json` y una línea en «Convenciones» de CLAUDE.md.
- **Push forzado** de `main` a GitHub con el visto bueno del autor (`--force-with-lease`): el remoto ya no tiene ningún `Co-Authored-By`. Pendiente: que GitHub refresque la lista de contributors (puede tardar), y borrar la rama de copia cuando el autor lo vea bien.

## 05-11-2026, 12:20 (sesión)

Paso 106 hecho, empezado el 04-11-2026: la prueba como analista con ReservaSalas. Cierra los pasos 49 y 53.

- **Reparto mixto,** elegido por el autor entre tres opciones (todo el autor, mixto, todo Claude). Si Claude hiciera también de analista, se mediría a una IA revisando a otra IA. Claude:
  - lanzó las dos rondas;
  - respondió como cliente, partiendo de las sugerencias: 5 tal cual (`ia`), 11 editadas con una decisión concreta (`ia-editada`) y la de la segunda ronda escrita sin sugerencia (`usuario`). Las respuestas están en `docs/evaluacion/analista/`;
  - generó el catálogo y el backlog.

  El autor los revisó como analista y apuntó sus tiempos.
- **Proyecto 41,** «ReservaSalas analista», con el sistema «el sistema ReservaSalas». Se cambió el nombre que se pone por defecto, que habría metido «analista» en cada requisito.
- **Resultados:**
  - **primera ronda:** 16 preguntas;
  - **segunda ronda:** 1 pregunta, ninguna repetida. Detecta que la respuesta «como mucho 4 horas» contradice la aprobación de las reservas de más de 4 horas con más de 20 asistentes;
  - **catálogo:** 27 requisitos y 9 discrepancias, todas DEBERÍA frente a DEBERÁ, en requisitos que citan respuestas aceptadas tal cual escritas como «Proponemos…». El árbitro eligió DEBERÁ en las 9;
  - **backlog:** 12 historias, sin discrepancias;
  - **el autor no cambió nada:** 3,3 minutos el catálogo y 16 el backlog;
  - **coste de todo:** 1,11 $.
- **`costes.cs`:** reconoce los proyectos de ReservaSalas por el prefijo; anotado en `version.md` como cambio que no toca la aplicación. `costes.md` regenerado.
- **Limitaciones, anotadas:** el proyecto es muy pequeño, el revisor es el autor y la revisión del catálogo fue rápida. La métrica de cambios del usuario sigue sin ediciones reales.
- **Commits sin `Co-Authored-By`** desde el 05-11-2026, por decisión del autor (`CLAUDE.md`).
- **Siguiente:** el paso 118 (la referencia), que hace el autor: revisar las 26 trampas y escribir la lista de funcionalidades sin mirar los catálogos.

## 06-11-2026, 09:25 (sesión)

Hito 24, nuevo a petición del autor: el backlog en GitHub (paso 124), en la rama `feat/github-export`, sin tocar `main` ni `evaluacion-1`.

- **Investigación:** GitHub no tiene importador de archivos, a diferencia de Jira y Azure DevOps. Sí tiene sub-issues (100 por padre, 8 niveles), `parent_issue_id` al crear un issue y `gh issue create --parent` desde la versión 2.94. Límites: 80 creaciones por minuto y 500 por hora. Los issue types son de las organizaciones.
- **Decisiones del autor:** camino A (`.zip` con un script que usa `gh`; Concilia no recibe tokens), repositorio personal con el tipo como etiqueta, tareas como sub-issues, sin Projects, borradores permitidos y, al repetir tras una iteración, nivel 2: crear lo nuevo y avisar del resto sin tocarlo.
- **Cambios de criterio durante la sesión:**
  - Claude propuso primero «solo crear» y un fichero local con lo creado. Los dos se descartan: «solo crear» deja GitHub desfasado sin avisar, y el `.zip` de la iteración siguiente no traería ese fichero. El estado vive en GitHub, en una marca invisible en cada cuerpo.
  - Los ids solo son estables a través de las actualizaciones: una generación desde cero vuelve a numerar. Por eso la marca lleva la generación y el script se para si no coincide. Comprobado en el código (`DeliverableVersions`), que se reparte ahora en `JobChain`.
- **Hecho:** `BacklogGitHub`, el endpoint, el botón «GitHub», `BacklogGitHubTests`. Pasan los 1.038 tests.
- **Prueba con un `gh` simulado,** en la que salieron dos fallos corregidos: `crear` iba entre comillas y el comando impreso mostraba los acentos como `\303\263`. Funcionan crear, simular, corte a medias y retomar, repetir, segunda iteración con cambios, otra generación, `gh` antiguo y un título con `$(…)`, que no se ejecuta.
- **Prueba real,** con `gh` 2.103.3 y el backlog de ReservaSalas en un repositorio privado del autor (`docs/resultados-paso-124/README.md`): 67 issues (Claude dijo 40 o 50 antes de contarlos) con su jerarquía en 5 minutos, repetir no crea nada, el filtro lee la marca y los sub-issues funcionan en un repositorio personal. La iteración se simuló con `--simular`, para no dejar datos inventados. Unos 5 segundos por issue, no los 2 de pausa: clínicas tardaría unos 25 minutos, no los 10 que dijo Claude.
- **Pendiente:** ver el botón en la web tras reconstruir Docker y decidir cuándo se integra la rama.
- **Mejoras futuras,** en «Después», punto 9: uso para cualquier usuario de la web, organizaciones, Projects y nivel 3.

## 06-11-2026, 12:05 (sesión)

Cierre del paso 124 con las decisiones del autor.

- **Borrado:** el autor quería importar el backlog del proyecto en el que trabaja, no ReservaSalas. Claude comprobó que los 67 issues del repositorio llevaban la marca de Concilia y que no había ninguno más, y los borró (0 fallos, 0 issues restantes). Quedan las cuatro etiquetas, que se reutilizan. GitHub no reutiliza los números: el siguiente issue será el 68.
- **Formato:** al autor le convence cómo se ven los issues; no se cambia nada.
- **Docker:** lo reconstruye el autor para ver el botón «GitHub». Antes del paso 119 tiene que volver a `evaluacion-1`, anotado en el plan.
- **Paso 125, nuevo:** integrar `feat/github-export` en `main` y crear `evaluacion-2`, después de los pasos 118 a 121. En «Lo que queda» es el punto 14; la memoria y lo de «Después» pasan a ser el 15 y el 16.
- **Memoria (`memoria/tfg/`, fuera de git):** incluye GitHub en herramientas, fase 3 del backlog, O3, trabajos futuros y los anexos de cronología, decisiones (2 filas), API (64 operaciones), pruebas (542 métodos y 1.038 casos) y entregables (ejemplo y resultados). Se dice que la exportación es posterior a la versión evaluada: los 1.028 tests de esa versión se conservan y las cifras de hitos y pasos llevan un `% PENDIENTE` para el paso 125. La captura del backlog no muestra el botón «GitHub».
- **Pendiente:** que el autor vea el botón; la captura si quiere actualizarla; el paso 118.

## 09-11-2026, 10:17 (sesión)

**Resumen para la bitácora (09-11-2026, paso 126 añadido al plan a raíz de una discrepancia de LasCuarenta)**

- **Qué vio el autor:** al revisar la discrepancia de RF-068 (Guiñote), el aviso de la plataforma citaba una regla de Tute que no encontraba en el catálogo.
- **Qué se comprobó con los datos del trabajo:** la regla no se perdió. El árbitro unió tres requisitos de Tute de una misma propuesta en RF-081, así que la frase citada ya no existe tal cual. RF-068 y RF-081 son reglas distintas: en Guiñote se puede jugar cualquier carta si gana el compañero, y en Tute la obligación sigue. Es un falso aviso (similitud 0,91), de la misma familia que «un año» y «ocho años» (paso 107).
- **Decisión del autor:** añadir un paso para cuando se descongele la evaluación: que el aviso diga el id del elemento donde está el otro. Es el paso 126, en el hito 25 nuevo, después de `evaluacion-2` (paso 125). No se cambia código ahora.
- **Visto y sin paso:** el aviso se muestra bajo la etiqueta «Discrepancia entre los modelos», aunque el árbitro no marcó discrepancia y los modelos no se contradicen.
- **Pendientes:** los pasos 118 a 121, el 125 y el 126.

## 09-11-2026, 11:35 (sesión)

Guía de uso de la exportación a GitHub, a petición del autor.

- **El autor sube a GitHub el backlog del proyecto en el que trabaja,** descargado con el botón «GitHub» de la web: el botón queda visto. El resultado de esa subida no está registrado todavía.
- **`README.md`:** nueva sección «Subir el backlog a GitHub», con los requisitos, los ocho pasos, qué hacer si se corta, qué pasa tras una iteración y la marca que no se debe borrar. También en la tabla del stack y la hoja de ruta (hito 24, sin marcar hasta el paso 125).
- **Lo que no cambia:** el `README.md` que va dentro del `.zip` ya explica el uso y no se toca, para no cambiar código por esto. La memoria tampoco, porque su anexo de entregables ya explica el funcionamiento y una guía de uso no le aporta.

## 09-11-2026, 12:30 (sesión)

`README.md` reescrito a petición del autor, para que sea profesional y explique el proyecto sin quedarse corto ni pasarse.

- **Fuera:** las referencias internas («pídeselos al equipo», «solo para uso del autor», versiones de prompts y números de paso), la guía de instalación desde un ordenador vacío, ahora en unas líneas, la hoja de ruta hito a hito (sigue en el plan) y el detalle interno de cómo se autodocumenta la API.
- **Dentro:** sección «Llevar el backlog a otras herramientas», con los pasos de Jira Cloud, Azure DevOps y GitHub y una tabla con el límite de cada destino y si se probó en real.
- **Jira:** la correspondencia de columnas es la de la importación real del 23-10-2026; los menús y el límite de 250 elementos, de la documentación de Atlassian. Atlassian dice que este importador no asigna jerarquías, pero en la prueba real sí las creó.
- **Azure DevOps:** pasos de la documentación de Microsoft. Sigue sin probarse en real, y el README lo dice.
- **Sin cambios de código.** La sección «Subir el backlog a GitHub» conserva su enlace.

## 09-11-2026, 11:22 (sesión)

LasCuarenta, un proyecto universitario del autor de otra asignatura, recorre el flujo completo en Concilia; `docs/costes/costes.md` se pone al día.

- **Qué se usó:** 4 documentos, unos 29.500 tokens, entre el 06 y el 09-11-2026, con el código de la rama `feat/github-export` (Docker estaba construido desde ella).
- **Resultado:** 13 rondas, 94 preguntas (81 respondidas por el autor, 8 sugerencias de la IA tal cual, 4 editadas, 1 descartada), catálogo de 142 requisitos, backlog de 40 historias y mockup, todo a la primera y sin reparaciones. El autor validó el catálogo y el backlog sin cambiar ningún elemento; el mockup sigue en borrador.
- **Coste total:** 21,95 $ y 80 minutos de modelos (estimación parcial: una ejecución del catálogo no tiene dato). Preguntas 9,96 $, sugerencias 5,67 $, mockup 4,11 $, catálogo 1,32 $ y backlog 0,88 $. Las preguntas y las sugerencias suman el 71 % del coste: el proyecto repartió las dudas en muchas rondas.
- **Tiempo del autor:** no se midió. Las cifras de minutos son solo de los modelos.
- **Cambio en `scripts/evaluacion/costes.cs`:** LasCuarenta conserva su nombre en las tablas, porque no es un proyecto interno.
- **Cambio de criterio:** `costes.md` se regenera en cuanto hay ejecuciones nuevas, sin esperar al final (autor, 06-11-2026).
- **Publicación:** a petición del autor, la rama `feat/github-export` se sube a GitHub sin integrarla en `main`; la integración sigue siendo el paso 125.
- **Pendientes:** decidir si el autor aproxima sus tiempos y si se pasan las métricas externas a LasCuarenta; los pasos 118 a 121, el 125 y el 126.

## 09-11-2026, 13:21 (sesión)

Ficha de LasCuarenta en `docs/evaluacion/lascuarenta.md`, con la información que da el autor.

- **Tiempos del autor, no medidos y muy aproximados:** preguntas 2–3 horas; catálogo 20 minutos y backlog 35, que son lo que podría tardar si lo leyera todo; mockup sin revisar.
- **Revisión real:** solo las discrepancias. Por eso, validar sin cambios no se presenta como prueba de calidad.
- **Mockup:** impresión general del autor, «no está mal».
- **Pendiente:** decidir si se pasan AQUSA y `vale-ears` a LasCuarenta; los pasos 118 a 121, el 125 y el 126.

## 10-11-2026, 09:14 (sesión)

- **Qué pide el autor:** LUNA no es apta para el proyecto, porque no tiene capacidad para leer tanta información y procesarla con un resultado válido. Quiere usar OpenCode Go para el modelo B, saber qué se adaptó por LUNA, dejar solo la rama `main` y rehacer el plan con la integración de OpenCode Go antes de una evaluación nueva.
- **Inventario de lo hecho por LUNA** (todo en `src/`, `prompts/` y los documentos de evolución):
  - **Las medidas:**
    - tope de salida de 64.000 tokens (hito 5);
    - corte del `Write` con JSON incompleto;
    - reintento por inactividad;
    - `offset`/`limit` exactos en el plan de lectura (v0.2);
    - pista de `REF-FRAG`;
    - claves repetidas que se juntan solas;
    - las correcciones `REF-LINEA`, `TIPO`, `ARB-FALTA` e `ID-SEQ`;
    - reparar editando (paso 90);
    - la línea del error de esquema (paso 122).
  - **Ninguna perjudica a un modelo mejor:** son redes de seguridad que solo actúan si hay un error y dejan un aviso.
  - **No fue por LUNA:** leer por partes (hito 12b, propuesta del team leader por los 128k), la lectura relacionada y las fuentes del árbitro. Vienen del límite de 128.000 tokens de la pasarela, que sigue para SOL.
  - **Lo que el autor recordaba como «el reintento con LUNA fallaba siempre»** son reparaciones que no corregían nada (números de línea, P-064, `should`) o que no cabían. Las resolvieron esas medidas.
- **OpenCode Go** (consultado en `opencode.ai/docs/go`):
  - unos 30 modelos de varios fabricantes, 10 $ al mes, con un límite en dólares por modelo (15 $ al mes en Go: 3 $ cada 5 h y 7,5 $ a la semana);
  - admite Claude Code como cliente: para B basta con cambiar `ANTHROPIC_BASE_URL` y la clave. El runner no se reescribe.
- **Decisiones del autor:**
  - **B por OpenCode Go con el plan Go.** Solo B; A, árbitro, sugerencias y mockup, siempre SOL por la pasarela.
  - **Proveedor externo autorizado** por el autor, solo con documentos ficticios o públicos; basta con la norma.
  - **Mismas condiciones para B:** 128.000 tokens, los mismos prompts y planes de lectura.
  - **Elección del modelo:** estudio de 3 candidatos y pruebas reales.
  - **Coste para una empresa:** el coste de B se calcula por token, con los precios por uso de OpenCode y la nota de la suscripción. Desde ahora el coste es central en la memoria: en todo se mide el precio para una empresa que pagase por uso, por fase y del flujo completo.
  - **Evaluación 2 desde cero,** comparada con la 1. No se repite el 106; se mantiene SOL ‖ SOL y no se hace B ‖ B; se repite el experimento del sesgo del árbitro.
  - **Repositorio:** todo en `main`, sin versiones congeladas hasta las evaluaciones finales.
  - **El paso 126** va antes de la evaluación.
  - **La memoria se trabaja en paralelo,** con una sección temporal al final, «Cosas que añadir a la memoria».
  - **Lo de «Después»:** cada punto lo decide el autor (antes o después de la evaluación 2), con la recomendación de Claude.
- **Hecho:**
  - **Paso 125 adelantado:**
    - `feat/github-export` integrada en `main` (sin conflictos), subida y borrada en local y en GitHub;
    - la rama `backup/antes-de-quitar-coautor`, guardada en `C:\TFG\concilia-historia-antigua.bundle` (verificado) y borrada;
    - quitado un worktree vacío del paso 107;
    - `evaluacion-1` se conserva en local como marca histórica.
  - **Plan:**
    - hito 23 marcado como evaluación 1 interrumpida;
    - hito 25 nuevo, el modelo B por OpenCode Go (pasos 127 a 132);
    - hito 26, antes de la evaluación 2 (el 126 y lo de «Después» que se decida);
    - hito 27, la evaluación 2 (133, 118, 134, 135, 119, 120, 121, 136 y 137);
    - en cada punto de «Después», la recomendación de Claude.
  - **`CLAUDE.md`, README y trazabilidad,** al día.
  - **Memoria:** la sección «Cosas que añadir a la memoria», con el cambio de B (por qué, cómo, qué se queda, qué se gana y dónde va), el coste para una empresa y la evaluación 2. Compila.
- **Cambio de criterio:**
  - «Modelos: solo a través de la pasarela LiteLLM» pasa a tener una segunda excepción, el modelo B por OpenCode Go.
  - La evaluación 1 con LUNA (`evaluacion-1`) se interrumpe.
  - El paso 125 ya no espera a los pasos 118 a 121 y no crea `evaluacion-2`, que se crea en el 133.
  - El paso 126 pasa de después a antes de la evaluación.
- **Pendientes:**
  - que el autor decida lo de «Después» y si el nuevo B puede hacer de árbitro en el paso 136;
  - el paso 127 (estudio de los candidatos);
  - contratar Go y crear la clave (paso 129).

## 10-11-2026, 09:29 (sesión, continuación)

- **El autor decide «Después» punto por punto,** con la recomendación de Claude delante:
  - **Antes de la evaluación 2,** en el hito 26 (pasos 138 a 143):
    - la duración real de cada repetición (138);
    - renombrar la «opción C» (139);
    - los textos en el idioma del proyecto (140);
    - la marca de la plataforma para las historias de la unión que juntan varias de una misma propuesta (141);
    - las mejoras de GitHub (142);
    - los prompts mejorados v0.14 (143), con el cambio del árbitro del backlog dentro.
  - **Los prompts, con el matiz de Claude:** primero se mide el nuevo B con los prompts v0.12 (paso 131, frente a LUNA) y después la v0.14 frente al 131. Así se sabe qué aporta cada cambio sin evaluar dos veces.
  - **Después:** la aprobación por umbral, leerlo todo con documentación pequeña y el CSV solo con lo nuevo.
  - **Quitados del plan:** abaratar las pantallas del mockup y el mockup con la suscripción y `frontend-design`.
  - **Por decidir:** el hito 7 (el autor duda de que haga falta).
- **Experimento del sesgo (paso 136):** el nuevo B puede hacer de árbitro solo en los nuevos arbitrajes y sin gastar el plan mensual de Go. Primero los de preguntas, que son baratos; los de catálogo, solo si queda margen.
- **Consumo de OpenCode Go:**
  - sin «Extra Usage» (el autor no quiere pagar de más);
  - antes de cada tarea con B, Claude estima su coste a precio de lista (los límites de Go son dólares a esos precios);
  - cada uso se anota en `docs/opencode-go/consumo.md`;
  - si no cabe, se espera.
- **Hecho:**
  - el plan (hito 26 con los pasos 138 a 143, control del consumo en el hito 25, tope en el 136, «Después» reescrito);
  - `CLAUDE.md`, la trazabilidad y la memoria (orden de los cambios y límite de la suscripción; compila);
  - en la memoria de Claude, la regla del consumo, y borrado el recuerdo del mockup aparcado.
- **Pendientes:**
  - el hito 7;
  - del paso 142, cuáles de las cuatro mejoras y el token de GitHub del camino B;
  - si la evaluación 2 no cabe en un mes de Go: esperar o subir un mes a Go Plus;
  - el paso 127.

## 10-11-2026, 09:56 (sesión, continuación)

- **Fichero de consumo** (autor): en un mismo fichero, el consumo de SOL y el de OpenCode, por proyecto y con el coste de cada tarea.
  - Será `docs/costes/consumo.md`, generado por `scripts/evaluacion/costes.cs` (paso 144 nuevo, entre el 128 y el 129, antes del primer uso de Go) y regenerado tras cada tarea.
  - Lleva un resumen arriba con lo que queda de cada límite de Go, y una fila por tarea con el modelo, el proveedor, los tokens y los dólares de cada papel.
  - Sustituye a la tabla a mano en `docs/opencode-go/consumo.md` de la entrada anterior.
- **Hito 7 quitado del plan** (el autor lo deja a Claude). Rediseñaba el catálogo por lotes de la v1.x, que la iteración v0 ya sustituyó. Su idea del inventario de funcionalidades queda como candidata a los prompts v0.14 (paso 143), solo si los pasos 130 y 131 muestran que faltan funcionalidades.
- **Prompts v0.14:** los propone Claude y los revisa el autor antes del código (confirmado).
- **Pendientes:**
  - explicar al autor en detalle las mejoras de GitHub (paso 142);
  - hablar del presupuesto de Go si la evaluación 2 no cabe en un mes.

## 10-11-2026, 10:07 (sesión, continuación)

- **GitHub, paso 142** (autor, tras la explicación de Claude): se hacen los issue types en las organizaciones, GitHub Projects y los comentarios del nivel 3, todo en el script con `gh`, sin token en Concilia. El botón «Subir a GitHub» de la web (camino B) pasa a «Después» como mejora futura, porque obligaría a que Concilia recibiera un token.
- **Presupuesto de Go** (autor): que el coste pese al elegir el modelo y contratar en el paso 129, no antes, repartiendo el trabajo por meses. Con una condición:
  - **el nuevo B tiene que razonar como SOL,** para no repetir el error de LUNA: la capacidad es obligatoria y el precio solo decide entre los capaces;
  - **suscripción:** plan Go cada mes desde el paso 129 hasta febrero de 2027 incluido;
  - **Go Plus (40 $),** solo en caso de extrema necesidad: a pocas semanas del depósito, sin el TFG acabado y sin uso.
- **Fechas:** depósito a finales de enero de 2027 y defensa en febrero de 2027. Anotadas en el plan («Dónde estamos») y en la memoria de Claude.
- **Estimación de Claude** con los tokens de LUNA (±50 %):
  - con un modelo del nivel de SOL, unos 23–25 $ a precio de lista de aquí al final, unos dos meses de Go;
  - con uno barato, unos 7 $.
- **Hecho:** el plan (criterio obligatorio en el paso 127, suscripción y límite a mitad de tarea en el control del consumo, paso 142 concretado, botón de GitHub en «Después»), `CLAUDE.md`, la trazabilidad y la memoria de Claude.
- **Pendientes:** el paso 127 (estudio de los candidatos).

## 10-11-2026, 10:14 (sesión, continuación)

- **Revisión de todos los documentos** (a petición del autor), buscando referencias viejas al hito 7, a la rama, al mockup quitado, a `evaluacion-2` y a la tabla de consumo a mano. Corregido:
  - **`CLAUDE.md`:** el hito 7, quitado del plan; la exportación a GitHub, integrada en `main` y con sus mejoras en el paso 142.
  - **`docs/contenido-memoria.md`:** una nota con lo nuevo imprescindible (cambio de B, medidas comunes, coste para una empresa y evaluación 2), el trabajo futuro al día, el cambio de rumbo del 10-11 como lección y la versión congelada que será `evaluacion-2`.
  - **`docs/evaluacion/version.md`:** nota de que la evaluación 1 está interrumpida y de que la 2 tendrá su propia versión.
  - **`docs/experimento-sesgo-arbitro.md`:** nota de que se repite con el nuevo B en el paso 136, con tope de consumo.
  - **`docs/costes/README.md`:** la sección «Desde el 10-11-2026» (nuevo B, coste para una empresa, `consumo.md` y paso 137).
  - **Trazabilidad:** la fila del catálogo v2 en la tabla de prompts.
  - **Memoria:** el punto 4 de «Cosas que añadir», con lo que cambia en lo ya escrito (trabajos futuros, cronología, registro de decisiones y versión congelada). No se toca el texto principal; compila.
  - **Memoria de Claude:** la estructura de la memoria (en paralelo, con la sección temporal) y el experimento del sesgo (se repite).
- **Sin cambios, con motivo:**
  - los documentos de resultados (`pure.md`, `lascuarenta.md`, `analista.md`…), que son históricos y dicen con qué versión se obtuvieron;
  - `docs/evolucion-prompt-requisitos.md`, porque no ha cambiado ningún prompt ni se ha medido nada;
  - el README y `.env.example` en lo que toca a OpenCode, que se actualizan con el código del paso 128.

## 10-11-2026, 11:07 (sesión, hito 25, paso 127)

- **Encargo del autor:** hacer el hito 25 y solo ese hito, un paso cada vez, empezando por el 127 (estudio de los candidatos). Paradas que decide el autor: los candidatos (127), la clave de Go (129), el modelo (130) y quitar medidas de LUNA (132).
- **Estudio** (`docs/opencode-go/candidatos.md`, datos del 10-11-2026):
  - **Fuentes:**
    - la documentación de OpenCode Go: 32 modelos, precios, límites, protocolo, retención y regiones;
    - la de Claude Code con OpenCode: dirección `https://opencode.ai/inference/go/anthropic` y clave en `ANTHROPIC_AUTH_TOKEN`, como prevé el paso 128. Traduce las peticiones para los modelos que no hablan Anthropic, sin decir cómo trata las herramientas ni la caché;
    - las fichas de Artificial Analysis y BenchLM.
  - **Criterio de «razona como SOL»:** las pruebas que separan a LUNA de SOL:
    - el índice de Artificial Analysis v5.0.1: SOL 44, LUNA 28;
    - Terminal-Bench 4.x: SOL 50,3, LUNA 15,2.

    AA-LCR (documentos largos) no separa (83,3 frente a 83,7) y no decide.
  - **Hallazgo:** BenchLM mezcla versiones del índice. DeepSeek V4 Pro tenía 53 en la v4.1.1 y tiene 23 en la v5.0.1, y algunas cifras son del propio fabricante. Se usa solo la v5.0.1 de la ficha de Artificial Analysis.
  - **Propuesta de Claude:** Kimi K3.1 Pro (46 y 65,7; 2 / 10 $) y Gemini 4 Argon (50 y 57,4; 4 / 20 $, 2 / 10 $ hasta el 30-11-2026), los dos únicos que cumplen; Claude Haiku 5.5 (36), de reserva, por su protocolo nativo.
  - **Riesgos:**
    - Kimi es lento: 32 tokens/s y 157 s hasta el primer token, frente a los 15 minutos sin salida y 30 en total de cada fase;
    - Argon sale caro para una empresa cuando acabe el descuento;
    - los dos van con el protocolo traducido.
- **Revisión del autor:** propuso nueve descartados (Muse Spark 1.3, Beam 1.0, LongCat-2.5, DeepSeek V4 Pro y V4.1 Flash, Qwen3.8 Max, GLM, MiMo-V2.6-Pro y Kimi K3). Se fijaba en *reasoning* y en la longitud del contexto de `opencode.ai/es/data/compare`. Dijo además que pueden ser mejores que SOL y que no le importa que entrenen con los datos.
  - **Comprobación de Claude:**
    - esa página solo da la ficha técnica: *reasoning* es «Sí/No» y la ventana ronda el millón de tokens en todos;
    - las cifras que los igualaban con SOL venían de Terminal-Bench 2.1 (saturada, 86–91 % en casi todos) o de índices antiguos;
    - ninguno llega a SOL: Muse Spark 1.3, 14,9 en Terminal-Bench 4.1; Beam 1.0, 18 en el índice; DeepSeek V4 Pro, 23, e inventa el 94 %;
    - Kimi K3 no es gratis: 3 / 15 $.

    Es cierto que casi todos superan a SOL en GDPval-AA (tareas de oficina), pero esa prueba apenas separa a LUNA de SOL.
  - **Los dos criterios:**
    - mejores que SOL siempre se admitió;
    - que entrenen con los datos, con documentos ficticios o públicos, no parece mal, pero no cambia nada: solo lo hacen los Muse Spark Contributor (flojos como agente) e Iceman Free.
  - Añadido al documento como «Revisión con la lista del autor».
- **Decisiones del autor:**
  - aprueba Kimi K3.1 Pro y Gemini 4 Argon;
  - el tercero, tras la comparación de Claude: Claude Haiku 5.5 de reserva, frente a GLM-5.3 o a ninguno. En capacidad empataban (los dos por debajo de SOL), y Haiku es el único que no pasa por la traducción. Se prueba en el 129, entra en el 130 solo si Kimi o Argon fallan en el 129 y solo puede ser B si fallan los dos.
- **Coste estimado** (con los tokens de A en el flujo de clínicas como referencia; techo, porque Concilia cobra la caché a precio completo):
  - B en un flujo, 2,65 $ con Kimi y 5,29 $ con Argon;
  - el flujo para una empresa, de 6,79 $ con LUNA a 9,33 $ con Kimi;
  - el resto del proyecto, 18–28 $ con Kimi y 35–55 $ con Argon. Con los dos, unos dos meses de Go.
- **Hecho:**
  - `docs/opencode-go/candidatos.md`;
  - el plan: 127 hecho, y en 129 y 130 los candidatos, la caché, la velocidad y la independencia de los límites;
  - `CLAUDE.md` y la trazabilidad;
  - la memoria: punto 5 de «Cosas que añadir», que compila.
- **Sin cambios:** `docs/evolucion-prompt-requisitos.md` y `docs/costes/`, porque no se ha medido nada.
- **Pendientes:**
  - el paso 128 (un proveedor por papel en el runner);
  - decidir al empezarlo si el coste cobra la caché a su precio (Claude recomienda seguir a precio completo y anotar aparte los tokens de caché).

## 10-11-2026, 11:08 (sesión)

Propuesta del TFG revisada tras el hito 24 (GitHub) y el cambio del modelo B a OpenCode Go (hito 25). Sin código; el texto de la propuesta no se guarda en el repositorio.

- **Cambios propuestos al autor:**
  - «Objetivos»: «dos modelos de distintos fabricantes», porque es lo que hace más independiente la verificación cruzada tras el cambio de B;
  - «Enfoque»: los modelos van por la pasarela «y por OpenCode Go», y se exporta también a GitHub. Para que quepa, «Entity Framework Core» pasa a «EF Core» y «CSV para Jira y Azure DevOps» a «Jira, Azure DevOps y GitHub»;
  - «Fases»: sin cambios.
- **Riesgo anotado:** OpenCode Go no se ha probado todavía con Claude Code (paso 129). Si fallase entero y B volviera a LUNA, «distintos fabricantes» y «OpenCode Go» dejarían de ser ciertos. Hay un candidato de reserva (Claude Haiku 5.5, por Go).
- **Memoria, a petición del autor:** el punto 5 de «Cosas que añadir a la memoria» pasa de resumen a proceso completo de la elección, listo para llevar al texto principal:
  - los criterios y cómo se mide «razonar como SOL», con el problema de las fuentes (versiones del índice mezcladas);
  - los dos filtros y los dos candidatos, con una tabla frente a SOL y LUNA;
  - la revisión del autor, con una tabla de los nueve modelos;
  - los criterios relajados, la elección del tercero y el coste esperado;
  - lo que queda por comprobar, las lecciones, las fuentes y dónde va.

  Compila (88 páginas) sin desbordes en la sección nueva.

## 10-11-2026, 13:24 (sesión, idea del autor)

- **Idea del autor:** construir, a medida que llega la documentación, un «documento de verdad» (análisis funcional) para que las rondas centradas lo lean en lugar de los documentos de iteraciones anteriores, y quizá también las generales.
- **Análisis de Claude, con los datos de los pasos 116 y 123:**
  - **Ya existe en parte:** el catálogo validado y las respuestas van en el prompt de las rondas centradas, y de lo antiguo solo se leen los fragmentos relacionados.
  - **No ahorra por otros motivos:**
    - las consultas a lo antiguo, porque cada turno reenvía todo el contexto (A leyó unos 780.000 tokens al actualizar frente a 209.000 desde cero);
    - una documentación pequeña (unos 23.000 tokens), que es más barata de leer entera;
    - con documentación grande, la lectura relacionada ya funciona (PEPPOL, 0,87 $).
  - **Un documento nuevo perdería detalle, rompería la trazabilidad** (no es una fuente citable), costaría otra tarea de IA por iteración y crearía dos verdades. En las rondas generales quitaría independencia a A y B.
- **Decisión del autor: no se toca nada.** La idea y por qué se descarta van a la memoria, punto 6 de «Cosas que añadir», por si se considera necesario. Lo único útil, anotar aparte los tokens de caché, ya es la decisión abierta del paso 128. Leer todo con documentación pequeña sigue en «Después».

## 10-11-2026, 13:30 (sesión, el CI de GitHub en rojo)

- **Qué pasaba:** al autor le llegaban correos de GitHub con el CI fallido. Fallaba desde el 20-10 (`5bc9d4e`, el primer push tras documentar la API): 16 ejecuciones seguidas en rojo, siempre por los mismos dos tests, que solo fallan en Linux (GitHub Actions); en Windows pasaban y por eso no se veía en local.
  - `The_copy_in_docs_matches_the_api`: la descripción de «Sube un archivo», escrita en varias líneas con `"""`, arrastra los saltos del fichero fuente: `\r\n` en Windows (`core.autocrlf=true`) y `\n` en Linux, así que `docs/api/openapi.json` no coincidía con el documento generado en el CI.
  - `A_catalog_from_scratch_is_compared_with_the_version_before_it`: el CSV del informe del proyecto usaba `AppendLine`, con el salto del sistema (`\n` en Linux y en Docker), y el test corta por `\r\n`.
- **Arreglos:**
  - `ApiDocumentation`: la descripción de cada endpoint pasa siempre a `\n` (`OneLineEnding`), para que el documento sea el mismo en cualquier equipo; copia regenerada en Debug.
  - `ReportEndpoints`: cada línea del CSV termina en `\r\n`, como pide RFC 4180. También cambia el CSV que se descarga desde Docker, que antes salía con `\n`.
- **Comprobado:** 1.038 tests en Debug en Windows, sin errores. En Linux se confirmará con el siguiente run del CI, tras el push del autor.
- **Lección:** un test que solo se ejecuta en local no basta; conviene mirar el estado del CI tras cada push.

## 11-11-2026, 12:08 (sesión, hito 25, paso 145)

- **Precio de la caché** (autor, 10-11): dos cálculos.
  - **El principal y el de la memoria:** las lecturas de caché a su precio.
  - **Otro a precio completo,** solo para comparar con lo de antes. Al autor no le importa que lo anterior no se pueda comparar con el principal.
  - **Precios de lista de la caché:** SOL 6 0,20 $, SOL 6.1 0,10 $ y LUNA 0,01 $ por millón.
  - Se aplica en el paso 128: hoy la plataforma solo guarda el total de entrada (`RunEvaluator` junta la caché con la entrada nueva). La consola guardada tampoco trae el desglose.
- **Paso 145, nuevo, antes del 128** (autor): medir SOL 6.1 frente a SOL 6 en A, árbitro y sugerencias antes de cambiar. Solo datos objetivos; el autor no revisa el contenido.
  - **Diseño de Claude, aprobado:**
    - clínicas con los prompts v0.12 y B LUNA en todo;
    - una ronda de preguntas y sus sugerencias en dos proyectos nuevos, «Clínicas SOL 6» y «Clínicas SOL 6.1»;
    - los dos catálogos en «Clínicas SOL 6.1», con las mismas 92 respuestas;
    - los dos backlogs desde el mismo catálogo validado (el de SOL 6, 329 requisitos, con sus 21 discrepancias marcadas como revisadas).
  - **Cómo se cambia de modelo:** recreando la API con `RUNNER_MODEL_A`, `RUNNER_MODEL_ARBITER` y `RUNNER_MODEL_SUGGESTIONS` en el entorno (tienen prioridad sobre `.env`, que no se toca), siempre sin tareas en marcha. Se explicó al autor, que preguntó cómo se había cambiado.
  - **Docker:** imagen reconstruida con `main` (`3737ad7`). Al terminar, la API queda con SOL 6.
  - **Respuestas:** todas las sugerencias eran suposiciones, así que «Aprobar todas» no aprobaba ninguna. Se guardaron tal cual (origen `ia`).
  - **Incidencia de montaje:**
    - **qué pasó:** la plataforma toma el nombre del proyecto como nombre del sistema («el sistema Clínicas SOL 6.1»). La ronda preguntó si la documentación de «Plataforma Huellas» era la de ese sistema (P-091), su respuesta «A decidir por el cliente…» se guardó tal cual, y el primer catálogo con SOL 6.1 se bloqueó a los 48 segundos;
    - **arreglo:** nombre del sistema «la Plataforma Huellas» en los dos proyectos y la pregunta de identidad confirmada (P-091 y P-001);
    - **lo que no se sabe:** si SOL 6 se habría bloqueado igual.
  - **Resultados** (`docs/sol-6.1/comparacion.md`):
    - **preguntas:** 7,6 frente a 24,9 minutos, y 1,01 frente a 2,37 $;
    - **sugerencias:** 2,3 frente a 11,0 minutos, y 0,42 frente a 0,62 $;
    - **catálogo:** 13,3 frente a 28,7 minutos, y 2,46 frente a 2,67 $;
    - **las tres fases:** 23 frente a 65 minutos, y 3,89 frente a 5,66 $ (+46 %);
    - **volumen:** SOL 6.1 hace 90 preguntas frente a 45, y 234 requisitos de A frente a 305 con las mismas respuestas (la unión, 190 frente a 329);
    - **fiabilidad parecida:**
      - SOL 6.1 no agota ningún tiempo (máximo 15,5 minutos), pero va justo;
      - SOL 6.1 tuvo una reparación en el backlog (`quier`);
      - el acuerdo del árbitro con los embeddings es de 83,0 % y 84,1 %.
  - **Los dos backlogs fallaron igual:** el árbitro compactó dos veces sin escribir la salida, con un catálogo de 329 requisitos. En el de SOL 6, además, A y B se quedaron 15 minutos sin salida a la vez y terminaron en la repetición (apunta a la pasarela).
  - **LUNA:** reparó en 4 de 7 trabajos y `REF-LINEA` actuó 8 veces. El autor preguntó por esos avisos y se le explicó que son de LUNA, no de SOL 6.1.
  - **Coste:** 18,10 $ (5,52 con SOL 6 y 12,58 con SOL 6.1), frente a los 10–11 estimados. Lo subieron los backlogs fallidos y el árbitro de SOL 6.1 (2,7 millones de tokens estimados). `docs/costes/costes.md` regenerado; `costes.cs` reconoce «Clínicas» (con tilde) como proyecto de ejemplo.
- **Decisión del autor:** se mantiene SOL 6, como recomendaba Claude. Motivos:
  - entre 2,2 y 4,8 veces más tiempo;
  - un 46 % más de coste;
  - sin ganancia de fiabilidad;
  - el doble de preguntas para el cliente;
  - con Kimi, también lento, los flujos se alargarían más.

  Se vigila que la empresa no retire SOL 6.
- **Hallazgo abierto:** el backlog con un catálogo grande no cabe en el árbitro. En el plan, en «Abierto, sin paso todavía»: se mira en el paso 131.
- **Memoria:** punto 7 de «Cosas que añadir», con la justificación completa y la tabla. Compila (92 páginas).
- **Arreglo de paso:** la fila del CI del 10-11 en la línea de tiempo de la trazabilidad estaba partida por saltos de línea literales.
- **Pendiente:** el paso 128.
- **El límite del backlog con catálogos grandes** (el autor pidió la explicación y dejó la decisión a Claude). Se aplicó la recomendación:
  - **el arreglo,** en los prompts v0.14 (paso 143), ya decidido y no condicional:
    - el árbitro del backlog leerá solo los requisitos que citan las historias que tiene que decidir, como el del catálogo con `input/fuentes.txt` (paso 107);
    - la cobertura ya la comprueba la plataforma (`COB`);
    - se comprobará también con el catálogo de 329 requisitos de «Clínicas SOL 6.1»;
  - **por qué ya:** un B que aporte de verdad agranda la unión, y nos acercaría al límite justo en los pasos 131, 143 y la evaluación 2. Fallar cuesta dinero de la pasarela y del límite de Go;
  - **hasta entonces,** antes de cada backlog de los pasos 130 y 131, Claude mira el tamaño del catálogo validado y, por encima de unos 250 requisitos, avisa antes de gastar;
  - **en «Después», punto 10:** una comprobación previa en la plataforma que estime si el árbitro cabrá.

  Actualizados el plan, `CLAUDE.md`, la trazabilidad, `docs/evolucion-prompt-requisitos.md`, `docs/sol-6.1/comparacion.md` y el punto 7 de la memoria, que compila.

## 11-11-2026, 12:45 (sesión, hito 25, paso 128)

- **Paso 128 hecho** (el autor dio el visto bueno): un proveedor por papel en el runner.
  - **Configuración:** `Runner:ProviderA`, `ProviderB`, `ProviderArbiter` y `ProviderSuggestions` (`RUNNER_PROVIDER_A`…); vacíos, `Runner:Provider`.
  - **Encaminamiento:** `RunnerProviders` es el `IRunnerProvider` que reciben los ejecutores, y manda cada ejecución al proveedor de su modelo.
    - **Por qué por modelo:** `RunRequest` lleva el modelo y no el papel, y cada papel tiene su modelo. Los ejecutores no cambian, y el nuevo arbitraje con el modelo de B (paso 136) va por OpenCode Go sin más.
    - **Límite:** dos papeles con el mismo modelo y distinto proveedor impiden arrancar (mensaje claro).
  - **`OpenCodeGoProvider`:**
    - reutiliza `GatewaySettings` (`ANTHROPIC_BASE_URL` y `ANTHROPIC_AUTH_TOKEN` del hijo, y el `SecretRedactor` las oculta);
    - dirección por defecto `https://opencode.ai/inference/go/anthropic` (`OPENCODE_GO_BASE_URL`, opcional) y clave en `OPENCODE_GO_API_KEY`;
    - el contexto (128.000) y el tope de salida, como SOL.
  - **Sin la clave,** la API arranca (decisión del plan: el error, al lanzar la tarea). `PhaseJobs.Create`, el nuevo arbitraje y el catálogo v1.4 rechazan la tarea con un mensaje que nombra la variable. Las sugerencias no usan B y no se rechazan.
  - **Cada ejecución guarda su proveedor** (`NameFor(model)`) y, aparte, `CacheReadTokens` y `CacheCreationTokens` (migración `AddRunCacheTokens`; nulos en las de antes). Salen en el informe (`RunLine`, también el proveedor).
  - **Hallazgo:** la consola real de SOL que usan los tests (`tools-sol.jsonl`) ya traía `cache_read_input_tokens` y `cache_creation_input_tokens`. La pasarela informa de la caché; la plataforma la sumaba a la entrada y la perdía.
  - **`precios.json`:**
    - caché de lista de SOL 6 (0,20), SOL 6.1 (0,10) y LUNA (0,01);
    - Kimi K3.1 Pro (2 / 10 / 0,20);
    - Gemini 4 Argon a precio de lista (4 / 20 / 0,20; con descuento hasta el 30-11);
    - Claude Haiku 5.5 a su precio alto (0,50 / 2,50 / 0,05: Claude Code solo da el total, así que es un techo);
    - los tres con `suscripcion: OpenCode Go`.
  - **`costes.cs`:**
    - el coste principal cobra la caché leída a su precio y la escrita como entrada;
    - columna «A precio completo» en las secciones 2, 3 y 5;
    - la tabla de precios con la caché y con qué se paga, y la nota de la suscripción en «Cómo leer».

    Las ejecuciones de antes salen igual en los dos.
  - **Tests:** 1.053 en verde (15 nuevos en `RoleProvidersTests` y uno en `PhaseJobTests`; actualizados los que esperaban un `FakeProvider` directo o el mensaje antiguo, y el de la caché de `ClaudeCliRunnerTests`).
  - **Docker:** reconstruido con la migración aplicada y la configuración de siempre (A y árbitro SOL 6, B LUNA). `costes.md` regenerado.
  - **Documentación:** README (un proveedor por papel y OpenCode Go en la puesta en marcha; seguridad), `.env.example`, `docker-compose.yml`, `docs/api/openapi.json` (campos nuevos y la descripción de `/jobs/arbiter-models`), `CLAUDE.md`, plan y trazabilidad. Memoria: punto 8 de «Cosas que añadir», que compila.
- **Pendiente:** el paso 144 (todo el consumo en un solo fichero, con los límites de Go en `precios.json`).

## 11-11-2026, 12:54 (sesión, hito 25, paso 144)

- **Paso 144 hecho** (el autor: «vamos con el siguiente paso»). `scripts/evaluacion/costes.cs` escribe también `docs/costes/consumo.md`:
  1. lo que queda de cada límite de Go de los tres candidatos (mes, semana y 5 horas);
  2. el gasto por proveedor y modelo, con los tokens leídos de la caché (desde el paso 128);
  3. el gasto por proyecto: pasarela, OpenCode Go, total y a precio completo;
  4. cada tarea de cada proyecto, de la más reciente a la más antigua: una fila por papel (modelo, proveedor, ejecuciones, tokens y coste), el total de la tarea, si falló y cuántas repeticiones tuvo.
- **Criterios:**
  - entra todo lo ejecutado, experimentos e intentos fallidos incluidos, porque todo cuenta en el límite;
  - el coste de Go es el principal (caché a su precio), como cuenta OpenCode sus límites;
  - los mockups con la suscripción del autor van aparte, sin precio;
  - los proyectos internos, anonimizados como en `costes.md`.
- **Límites en `precios.json`:**
  - el mensual de cada modelo (`limite_mes_go`: Kimi 15, Argon 30 y Haiku 15 $);
  - en `_go`, `inicio_suscripcion` (vacío hasta el paso 129) y la parte de la semana (0,5) y de las 5 horas (0,2), según la documentación de Go.
- **Ventanas:** el mes empieza el día de la suscripción; la semana y las 5 horas, móviles. OpenCode no dice cómo son, y se comprobará con su consola en el paso 129. Argon tiene descuento hasta el 30-11: hasta entonces gasta del límite la mitad de lo que dice la tabla (anotado en el fichero).
- **Comprobación:** los totales por proyecto cuadran con `costes.md` en los proyectos sin experimentos (PURE · microcare 9,29 $, LasCuarenta 21,95 $, Banco de Alimentos 15,99 $, «Clínicas SOL 6.1» 16,67 $ e internos 1 y 2, 4,04 $ y 4,78 $). `costes.md` no cambia salvo la fecha.
- **Documentación:** `docs/costes/README.md` (ficheros y la sección «Desde el 10-11-2026», con la caché y `consumo.md`), plan, `CLAUDE.md`, trazabilidad y la memoria (una frase en el punto 2, sobre el límite de la suscripción; compila).
- **Pendiente:** el paso 129. Empieza el autor: contratar Go, crear la clave, ponerla en `.env` con `RUNNER_PROVIDER_B=OpenCodeGo` y decir la fecha de la suscripción para `precios.json`.

## 11-11-2026, 13:31 (sesión, hito 25, paso 129)

- **El autor contrata OpenCode Go el 11-11-2026** y crea la clave.
  - Claude le explicó los campos del formulario: el espacio de trabajo con Go, nombre `concilia`, caducidad Custom de 140 días y permisos Restricted con Models en Request.
  - El autor la puso en `.env` con el esqueleto que le dio Claude: `OPENCODE_GO_API_KEY`, `RUNNER_PROVIDER_B=OpenCodeGo` y `RUNNER_MODEL_B=kimi-k3.1-pro`. Claude no la leyó.
  - Fecha en `precios.json` (`_go.inicio_suscripcion`).
- **Cambio respecto al plan, aprobado por el autor:** sin la prueba de resumen del hito 3, cuyo endpoint ya no existe. Solo la ronda de preguntas de ReservaSalas (`DOC-01.txt` del ejemplo, ficticio) con cada candidato como B, en un proyecto propio, con el nombre del sistema «el sistema ReservaSalas» (lección del paso 145).
- **Antes de lanzar,** Claude dio la estimación frente a los límites, todos sin gastar: como mucho 0,14 $ (Kimi), 0,28 $ (Argon) y 0,04 $ (Haiku).
- **Resultados** (`docs/opencode-go/humo.md`): los tres válidos a la primera, sin reparaciones.
  - Solo `Read` (`offset` y `limit` exactos) y `Write`, consola correcta, veredicto en español, sin compactar y con la caché aparte.
  - **Minutos de B:** 2,8 (Kimi), 5,0 (Argon) y 0,5 (Haiku).
  - **Salida:** 4.732, 20.490 y 5.704 tokens.
  - **Coste de B:** 0,07, 0,45 (0,23 con el descuento) y 0,02 $.
  - **Preguntas solo de B en la unión:** 1, 0 y 4.
  - **La traducción del protocolo no dio problemas,** ni el «Missing API Key» de un hilo de GitHub.
- **Hallazgos:**
  - Claude Code asume 200.000 tokens de ventana con Haiku, porque lo reconoce como modelo de Anthropic, y no hace caso a `CLAUDE_CODE_MAX_CONTEXT_TOKENS`. Con Kimi y Argon, 128.000. Anotado: si hubiera que elegir Haiku, antes habría que resolverlo;
  - Argon razona mucho y sale unas 6 veces más caro que Kimi en esta ronda.
- **Preguntas del autor:**
  - **Cómo se cambia de Kimi a Argon:** con la variable en la orden de `docker compose`, que tiene prioridad sobre `.env`, sin tocarlo.
  - **Si es una vulnerabilidad:** no, porque exige ya el control del equipo. Pero Claude vio que la web se publicaba en todas las interfaces de red, sin usuarios y con tareas que gastan. Con el visto bueno del autor, se publica solo en `127.0.0.1:8080` (commit `fix:` aparte, con el README) y se aplicó entre dos rondas, sin nada en marcha.
- **Al terminar,** la API queda con lo que dice `.env` (B = Kimi). `costes.md` y `consumo.md` regenerados:
  - Go gastado: Kimi 0,07, Argon 0,45 y Haiku 0,02 $, cada uno de su límite;
  - pasarela: 0,32 $.
- **Documentación:** plan, `CLAUDE.md`, trazabilidad, `docs/evolucion-prompt-requisitos.md` y memoria (punto 9 y la medida de seguridad en el punto 8; compila).
- **Pendientes:**
  - que el autor compare el consumo con la consola de OpenCode, por modelo, para confirmar que cada uno tiene su límite y que las cifras cuadran;
  - el paso 130.

## 11-11-2026, 14:02 (sesión, hito 25, paso 130 en curso)

- **Paso 129 cerrado por el autor.** Comparó el consumo con la consola de OpenCode, que da cada modelo por separado:
  - **tokens:** cuadran (entrada nueva + caché leída + caché escrita = la entrada de Concilia, y la salida);
  - **Kimi:** 0,07 $, como `consumo.md`;
  - **Argon:** 0,22 $, porque OpenCode ya aplica el 50 % de descuento hasta el 30-11 y lo descuenta así del límite. Ajustado: `descuento_go` en `precios.json` y `costes.cs` lo aplica solo a la sección de límites de `consumo.md`. El coste para una empresa sigue a precio de lista;
  - **Haiku:** menos de 0,01 $, porque sus peticiones fueron al tramo bajo (menos de 100.000 tokens). `precios.json` usa el alto como techo. Sin corregir: Haiku no pasa al paso 130.
- **Paso 130 empezado** (el autor da el visto bueno).
  - **Montaje:**
    - una ronda de preguntas de clínicas con Kimi y otra con Argon como B, en «Clínicas B Kimi» y «Clínicas B Argon», con el sistema «la Plataforma Huellas»;
    - la referencia con LUNA es la ronda de «Clínicas SOL 6» del paso 145 (mismo día, mismos prompts, A y árbitro SOL 6);
    - los tres catálogos (Kimi, Argon y LUNA), en «Clínicas SOL 6», con sus 45 preguntas ya respondidas.
  - **Ronda con Kimi:** válida a la primera, sin reparaciones ni compactaciones; 14,1 minutos (B 11,3, A 2,6); unos 0,32 $ de B.
    - B propone 35 preguntas, frente a 11 de LUNA. La unión queda en 59: 22 de ambos, 24 solo de A y 13 solo de B (con LUNA, 1).
    - Acuerdo del árbitro con los embeddings: 82 %.
  - **Ronda con Argon:** lanzada a las 13:00 (hora peninsular, 12:59 UTC). Estimación: unos 1,85 $ a precio de lista (0,92 $ del límite con el descuento) y unos 20–25 minutos.
- **El autor tiene que irse:** se deja guardado aquí. Pendiente de la ronda de Argon, los tres catálogos y el documento `docs/opencode-go/seleccion.md`.
- **Ronda de Argon parada** a petición del autor, que tenía que irse: se reinició la API con la configuración de `.env` (B = Kimi), y la plataforma la cerró como fallida («Cancelada: la API se estaba deteniendo»). Llevaba unos 2 minutos, sin datos de consumo. Mañana se repite desde el principio, en el mismo proyecto «Clínicas B Argon», antes de los catálogos.

## 12-11-2026, 10:32 (sesión, hito 25, paso 130)

- **El paso 130 sigue** (el autor: «seguimos»). Docker estaba parado por el apagado del equipo; se arrancó con `.env` (B = Kimi).
- **Ronda de Argon repetida** en «Clínicas B Argon» (08:35, hora de España): válida a la primera, en 8,9 minutos (B 5,6).
  - B propone 17 preguntas y aporta 8 solo suyas.
  - Coste de B: 0,72 $ a precio de lista (0,36 $ del límite).
- **Catálogos en «Clínicas SOL 6»** (45 respuestas). El de LUNA como referencia se lanzó sin esperar a la decisión sobre Argon, porque solo gasta de la pasarela.
  - **Argon, primer intento (08:44–09:06):**
    - la petición que escribe el catálogo se cortaba cada 5 minutos y se reintentaba (08:52, 08:57 y 09:02);
    - Claude lo paró con el permiso del autor («haz lo que consideres mejor»);
    - la consola de OpenCode mostró que los intentos cortados cobran: 8 peticiones y 2,07 $ hoy, de ellos unos 1,71 $ del límite (3,42 $ a precio de lista) sin resultado. Van como ajuste manual en `precios.json` (`_go.ajustes`), que `costes.cs` suma al límite con la marca `†`.
  - **Kimi:** válido a la primera en 21,8 minutos (B 15,4, detenido al compactar con la salida escrita y aceptado).
    - A 270 requisitos, B 225; unión 223: 210 de ambos, 6 solo de A y 7 solo de B.
    - Acuerdo con los embeddings: 95,8 %.
    - B, 0,53 $ según la consola (0,61 $ estimado).
  - **LUNA:** válido en 14,6 minutos.
    - B 208; unión 235: 187 / 41 / 7. Acuerdo: 91,9 %.
    - Volvió a necesitar `REF-LINEA`.
- **La causa del corte de Argon** (opción b, elegida por el autor tras la explicación de Claude: investigar antes de repetir):
  - según la documentación de Claude Code («Streaming idle watchdogs»), con `ANTHROPIC_BASE_URL` propio aborta una respuesta tras 5 minutos sin bytes;
  - la ruta de Google de OpenCode no envía nada mientras Argon genera.
- **Arreglo** (el autor lo aprueba tras preguntar a Claude si era buena idea, y le deja decidir sobre Argon): `CLAUDE_STREAM_IDLE_TIMEOUT_MS=900000` y `API_FORCE_IDLE_TIMEOUT=0`, solo en los procesos de OpenCode Go (`GatewaySettings.ExtraChildVariables`). Con su test; 1.053 en verde. Commit `dc30d8b`.
- **Argon con el arreglo:** válido a la primera, pero en 29,1 minutos (B 24,3, con una compactación).
  - B solo 107 requisitos, que juntan varias reglas; unión 144: 105 / 37 / 2. Acuerdo: 86,4 %.
  - Coste de B: 2,19 $ a precio de lista.
- **Revisión de una muestra de 8 requisitos de B** por catálogo (semilla 130), contra el texto de la documentación:
  - Kimi, los 8 fieles y atómicos;
  - Argon, fieles pero largos;
  - LUNA, 5 fieles, 3 dudas convertidas en requisito y uno con un dato que no está en la documentación.
- **El autor pidió** llevar la comparación Kimi frente a LUNA a la justificación del cambio en la memoria: punto 1, con una tabla.
- **Horas:** Claude dio horas en UTC sin avisar y el autor lo notó («no tenía ni Docker encendido»). Desde entonces, en hora de España.
- **Decisión del autor: Kimi K3.1 Pro como modelo B,** como recomendaba Claude (`docs/opencode-go/seleccion.md`). Argon y Haiku, descartados.
- **Documentación:** plan, `CLAUDE.md` (estado, decisión vigente y la abierta cerrada), trazabilidad, `docs/evolucion-prompt-requisitos.md`, `costes.md` y `consumo.md` regenerados, y la memoria (puntos 1 y 10; compila).
- **Pendiente:** el paso 131 (el flujo de clínicas con Kimi frente al de LUNA). Antes del backlog, mirar el tamaño del catálogo validado.

## 13-11-2026, 09:40 (sesión, hito 25, paso 131)

- **El límite de Go es uno solo** (12-11, commit `c620db8`): las cifras de `consumo.md` no cuadraban con la consola de OpenCode que pasó el autor.
  - Cada modelo gasta del límite común su coste dividido por su `limite_mes_go`.
  - Las ventanas son fijas: el mes desde el día de la suscripción, la semana desde el lunes a las 00:00 UTC y las 5 horas desde la primera petición tras cerrarse la anterior.
  - `costes.cs` lo calcula así y cuadra con la consola. Antes se suponían límites por modelo y ventanas móviles.
- **El paso 131,** en «Clínicas B Kimi», repartido en torno a la ventana de 5 horas de Go, como propuso Claude y aceptó el autor («me parece bien así»):
  - **preguntas:** la ronda de Kimi del paso 130;
  - **sugerencias:** solo SOL, 2,7 minutos y 0,28 $;
  - **catálogo:** válido a la primera en 25,8 minutos, 2,18 $;
    - unión de 228: 204 de ambos, 7 solo de A y 17 solo de B;
    - acuerdo con los embeddings del 95,7 %;
    - validado sin editar, solo con sus 7 discrepancias marcadas como revisadas;
  - **muestra de 8 requisitos de B** (semilla 131): se apoyan en la documentación. Las facturas separadas entre varios titulares no están en ella y probablemente salen de las respuestas.
- **Backlog** (12-11, 13:39, tras reiniciarse la ventana de 5 horas):
  - antes de lanzarlo se estimó entre 0,5 y 0,7 $ de Kimi frente a los 3,00 $ que quedaban de la ventana;
  - **falló:** A (140 historias, 4,0 minutos) y B (105, 22,0 minutos) válidos. El árbitro compactó en cuanto terminó de leer y no escribió la salida; los intentos 2 y 3 se pararon por compactar dos veces sin salida;
  - costó 2,22 $ (0,81 $ de Kimi).
- **Por qué no cupo:** Claude comparó las líneas leídas con las del árbitro de LUNA del 23-10, que sí cupo.
  - Catálogo: 232 líneas frente a 239.
  - Propuestas: 235 + 193 frente a 205 + 173.
  - Emparejamiento: 168 frente a 122.
  - Respuestas: 59 frente a 45.

  El catálogo de LUNA era mayor (235 requisitos frente a 228): lo que llena el contexto son también las propuestas. El aviso del paso 145 por tamaño del catálogo (más de unos 250 requisitos) no sirve.
- **Decisiones del autor** (13-11), como recomendaba Claude:
  - el fallo se anota como hallazgo y el paso 131 se da por hecho;
  - no se repite el arbitraje: tendría las mismas entradas y no deja el backlog en el proyecto;
  - el backlog con Kimi se mide en el paso 143, con el árbitro de la v0.14.
- **Corrección del criterio** (sin borrar el anterior):
  - el aviso por tamaño del catálogo se sustituye por no lanzar ningún backlog de clínicas con el nuevo B hasta la v0.14;
  - la comprobación previa de «Después», punto 10, tendría que hacerse tras A y B, antes del árbitro;
  - los pasos 141 y 143 recogen que lo de las historias atómicas no se pudo medir y el nuevo caso de prueba.
- **El «Hecho cuando» del hito 25** («un flujo de clínicas termina con el nuevo B») se cumple hasta el catálogo. Lo decide el autor al cerrar el hito.
- **Documentación:**
  - `docs/opencode-go/flujo-kimi.md`, plan, `CLAUDE.md` y trazabilidad;
  - `docs/evolucion-prompt-requisitos.md`, y `costes.md` y `consumo.md` regenerados;
  - la memoria, punto 11.
- **Pendiente:** el paso 132, cerrar el cambio.

## 13-11-2026, 10:00 (sesión, hito 25, paso 132)

- **El autor pidió** anotar el fallo del backlog como hallazgo, corregir el aviso, hacer el commit del paso 131 (`b19b066`) y empezar el 132.
- **Las medidas tomadas por LUNA, contadas** sin lanzar nada:
  - **datos:** las 696 ejecuciones guardadas en los 18 proyectos que quedan, desde la API local;
  - **qué se cuenta:** los avisos de las salidas aceptadas y el primer error de las no válidas;
  - **con la v0.12 y la v0.13:**
    - LUNA: `REF-FRAG` 4, `REF-LINEA` 3, `ID-SEQ` 4, errores de esquema 2 y 9 reparaciones (7 válidas);
    - SOL como A: salida de más de 32.000 tokens 4, reintento por inactividad 1 y 2 reparaciones;
    - Kimi: ninguna en 5 ejecuciones, pero en 3 actuó la parada al compactar después de escribir, que no estaba en la lista.
- **Decisiones del autor** (13-11), las dos como recomendaba Claude:
  - se mantienen todas las medidas;
  - por defecto B es Kimi por OpenCode Go, salvo en modo `Fake`.
- **Código:**
  - `RunnerOptions.ModelB` pasa a `kimi-k3.1-pro`;
  - `RunnerSetup.ProviderOfB`: `RUNNER_PROVIDER_B` si tiene valor; si no, OpenCode Go, o `Fake` en modo simulado;
  - `docker-compose.yml` y `.env.example`, con lo mismo;
  - tests nuevos: `ProviderOfB`, los valores por defecto y B en la pasarela cuando su proveedor lo dice;
  - los tests que daban por hecho a LUNA, actualizados. 1.060 en verde.
- **Test intermitente:** `MockupTaskTests.Problems_between_the_screens_are_fixed_one_part_at_a_time` falló 1 de 4 vueltas, sin relación con el cambio. Va en «Después», punto 11.
- **Documentación:**
  - `docs/opencode-go/medidas-luna.md`, plan, `CLAUDE.md` y trazabilidad;
  - README: la puesta en marcha con B por defecto y la evaluación;
  - `docs/costes/README.md`: Kimi, y el límite común de Go con ventanas fijas, que aún decía ventanas móviles;
  - la memoria, punto 12.
- **Docker:** se arrancó con `docker compose up -d` (el equipo se había apagado; no había nada en marcha). No se reconstruyó: la imagen sigue con el código de antes del 132. El cambio solo afecta a los valores por defecto, y el `.env` del autor ya pone Kimi por Go.
- **Pendiente:**
  - el autor decide si cierra el hito 25 con el backlog de Kimi pendiente de la v0.14;
  - después, el hito 26 en otra sesión.

## 13-11-2026, 10:15 (sesión, hito 26, paso 126)

- **El autor** cierra el hito 25 con el backlog de Kimi pendiente de la v0.14 y pide el hito 26, un paso cada vez, con un commit por paso, esperando a que cierre cada uno.
- **Paso 126:** que el aviso de un par «mismo» separado (`SplitSame`) diga en qué elemento está el otro.
  - **Lo que había que resolver:** la desviación se calcula con los ids de la salida del árbitro, y el borrador los puede cambiar. Al generar desde cero no los cambia, porque la plataforma solo acepta salidas del árbitro con los ids seguidos (`ID-SEQ`) y la renumeración da los mismos. En una actualización sí: lo nuevo llega como `N-001` y la plataforma le da el siguiente id libre.
  - **Cómo se hizo:** la desviación guarda el id del otro elemento y su texto (`OtherElementId`, `OtherText`). Su explicación, la que va a `resultado-arbitro.json` y a la comparación de A, B y el árbitro, cita el id del árbitro, que es el que se ve allí. Cada borrador la vuelve a escribir con el id final: `ArbiterDeviations.FinalIds` empareja por posición la salida antes y después de renumerar, y las actualizaciones escriben las explicaciones cuando todos los nuevos tienen ya su id. Si el otro no está en el borrador, dice «en otro elemento», como antes.
  - **Qué se queda igual:** cuándo y cuántas desviaciones se marcan, los prompts y las salidas; las explicaciones ya guardadas no se reescriben.
  - **Tests:** el del par separado comprueba el id del otro en cada explicación; uno nuevo con un borrador que la plataforma renumera (un RNF delante) y otro con una actualización (`N-001` y `N-002` pasan a `RF-004` y `RF-005`). 1.062 en verde a la primera; el test intermitente del mockup no falló.
  - **API:** el emparejamiento (`GET /jobs/{id}/matching`) devuelve los dos campos nuevos, con su descripción; `docs/api/openapi.json` regenerado.
- **Documentación:** plan, `CLAUDE.md`, trazabilidad (etapa 18, hito 26) y la memoria, punto 13 (compila).
- **Sin ejecuciones con modelos ni Docker:** el paso no cambia nada que haya que probar en real; la imagen de la API se reconstruirá en el primer paso que lo necesite.
- **Pendiente:** que el autor cierre el 126; después, el 138.

## 13-11-2026, 10:30 (sesión, hito 26, paso 138)

- **El autor** cierra el 126 («haz lo que tengas que hacer y sigue»).
- **Paso 138:** la duración real de cada repetición de una tarea («Después», punto 5c).
  - **La causa:** `JobWorker.SaveOutcomeAsync` guarda todos los intentos de una tarea al terminar. A cada repetición le copiaba la hora de inicio del primer intento, y a todos les ponía como fin la hora del guardado.
  - **El arreglo:** `RetryRunner` anota en cada `RunAttempt` cuándo empezó y cuándo terminó, con la revisión de su salida incluida, como antes se incluía en la única ejecución. `JobWorker` guarda cada ejecución con las suyas. El primer intento conserva la hora de inicio que recibe al empezar a ejecutarse, así que una tarea sin repeticiones dura lo mismo que antes. Si un intento no llegó a ejecutarse (un prompt que no se pudo construir), se usan las horas de antes.
  - **Tests:** uno de `RetryRunner` (cada intento con su duración, y la repetición empieza al terminar el anterior) y otro por la API (`RunDurationTests`): una ronda de preguntas con el proveedor simulado y `Runner:SimulateRepair`, en la que A, B y el árbitro se reparan una vez. Se comprobó que falla sin el arreglo. 1.064 en verde; el test intermitente del mockup no falló.
  - **Lo que no cambia:** la duración de cada trabajo (desde su creación hasta su fin), las salidas de los modelos y la API. `costes.cs` saca los minutos de cada trabajo, así que sus tablas no cambian; el consumo de Go por ventana se coloca con la hora de inicio de cada ejecución, que ahora es exacta también en las repeticiones.
  - **Datos de antes:** las ejecuciones ya guardadas no se corrigen; sus repeticiones siguen con la duración total.
- **Documentación:** plan, `CLAUDE.md` (estado y una decisión vigente nueva), trazabilidad y la memoria, punto 14 (compila).
- **Sin modelos ni Docker:** no hace falta probarlo en real.
- **Pendiente:** que el autor cierre el 138; después, el 139.

## 13-11-2026, 10:40 (sesión, hito 26, paso 139)

- **El autor** cierra el 138 y pide seguir avanzando, lanzando lo que haga falta.
- **Paso 139:** renombrar en el código la «opción C» como «lectura relacionada» (y la «opción A», «lectura completa»).
  - Comentarios de `FocusedRoundInput`, `FocusedRound`, `CatalogUpdateRound`, `RelatedContext`, `ReadAllRound` y `QuestionEndpoints`, en inglés: «the related reading» y «the full reading».
  - La descripción de `POST /projects/{id}/question-rounds/read-all`, en español, y con ella `docs/api/openapi.json`, regenerado.
  - El comentario de `scripts/evaluacion/medir-fragmentos-relacionados.cs`.
  - La búsqueda del plan ya no encuentra nada en `src`, `scripts`, `web/src` ni `docs/api`. Sin cambios de comportamiento; 1.064 tests en verde.
- **Sin entrada en la memoria:** es un cambio de nombres que la memoria ya usa.
- **Siguiente:** el 140.

## 13-11-2026, 11:05 (sesión, hito 26, paso 140)

- **Paso 140:** los textos de la plataforma en el idioma del proyecto («Después», punto 6; hallazgo del paso 105 con PURE).
- **Inventario** de lo que pone la plataforma en español: la narrativa de las historias (web, comparación, trazabilidad, Gherkin, CSV y GitHub), «Tarea», «(sin indicar)», las cabeceras de la descripción en Jira y en GitHub, los títulos, leyenda, anexos, marcas y pie de Word y PDF, el nombre `catalogo-…`, las etiquetas y el prefijo «A decidir por el cliente:» del prompt de sugerencias.
- **Comprobado con datos** antes de proponer la plantilla: en el backlog de PURE, el campo `como` trae su artículo (22 «an», 10 «a», 2 «the» de 34) y `quiero` y `para` empiezan por un verbo; en español, «empleado» sin artículo. Una traducción literal («As an authorized user, I want create vouchers, so that supply…») no es gramatical.
- **Decisiones del autor** (13-11), las tres como recomendaba Claude:
  - la narrativa en inglés, con la plantilla del paso 104: «As {como}, I want to {quiero}, so that I can {para}.»;
  - las etiquetas, traducidas: `unreviewed-discrepancy`, `iteration-N`, `epic`/`story`/`task`;
  - en inglés lo que recibe el cliente; en español lo que lee solo el analista (la web y el script y el README de GitHub).
- **Decidido por Claude, sin parada** (no era una de las del autor y no cambia nada que se haya decidido):
  - el prefijo, con una variable del prompt (`{{DECISION_CLIENTE}}`), para que el prompt en español salga idéntico y no afecte a sus proyectos;
  - en la comparación de A, B y el árbitro, solo cambia lo que se muestra: el texto que comparan los embeddings sigue con «Como… quiero… para…», para no cambiar el emparejamiento que recibe el árbitro en los proyectos en inglés;
  - las fechas en inglés como `2026-11-13`, porque `13-11-2026` se puede leer al revés.
- **Código:** `ExportLanguage` (cada texto con sus dos versiones, en el sitio donde se usa); `CatalogExport` y `BacklogExport` llevan el idioma; Word con `en-US` para el corrector; `JobComparison` recibe el idioma y las propuestas; `frontend/src/narrative.ts`, con la misma plantilla, en el editor del backlog y el historial de versiones.
- **Tests:** los de siempre siguen con el mismo contenido en español (solo cambian las llamadas); 7 nuevos en `ProjectLanguageTests`. 1.071 en verde. El test intermitente del mockup falló en 1 de las 2 baterías completas del paso y pasó al repetirla (anotado en «Después», punto 11).
- **Docker:** sin nada en marcha (`/jobs/active` 204), se reconstruyeron la API y la web con el código del paso; la imagen era anterior al paso 132. Las exportaciones de «PURE · microcare» salen en inglés (`catalog-pure-microcare.docx`, «Appendix A», Gherkin, Jira y los issues de GitHub), y el README de GitHub en español.
- **Documentación:** plan, `CLAUDE.md` (una decisión vigente nueva), trazabilidad, `prompts/v0/CHANGELOG.md`, `docs/evolucion-prompt-requisitos.md` (nota en la v0.12, sin versión nueva), README, `docs/api/openapi.json` (descripciones de las exportaciones) y la memoria, punto 15.
- **Siguiente:** el 141, que tiene una parada del autor.

## 13-11-2026, 11:40 (sesión, hito 26, paso 141)

- **Paso 141:** que la plataforma marque las historias de la unión que juntan varias de una misma propuesta («Después», punto 7, la parte sin IA).
- **Datos antes de la parada del autor** (sin lanzar nada: los `resultado-arbitro.json` de los 13 backlogs arbitrados que hay, por la API): 147 de 848 historias de la unión (17 %) juntan 2 o más de una misma propuesta; 98 juntan 2 y 49, 3 o más; solo 2 juntan varias de las dos a la vez. Por backlog, del 0 % al 57 %; en PURE, 14 de 34 (11 juntan 2 y 3 juntan 3 o más).
- **Decisión del autor** (13-11), como recomendaba Claude: siempre, desde 2. Desde 3 se marcarían 49 (6 %), pero en PURE solo 3 de las 14. La tercera opción (desde 2, salvo si las historias juntadas son «lo mismo» entre sí) se descartó por más cálculo y más código.
- **Código:** `DeviationKind.JoinedSeveral`, solo en el backlog y su actualización; en `resultado-arbitro.json`, `junta-varias`. La explicación dice cuántas historias juntó, de qué propuesta y sus ids. La discrepancia y la explicación pasan al borrador por la vía de siempre (`BacklogDraft`, `BacklogUpdate`).
- **Efecto en lo de antes:** los borradores guardados no cambian; la comparación de A, B y el árbitro y la vista del emparejamiento calculan las desviaciones al pedirlas, así que ya muestran las nuevas también en los trabajos antiguos.
- **Tests:** dos nuevos en `ArbiterDeviationsTests`; 1.073 en verde, el test intermitente del mockup no falló.
- **Documentación:** plan, `CLAUDE.md`, trazabilidad, `docs/api/openapi.json` (el valor nuevo del tipo de desviación) y la memoria, punto 16.
- **Siguiente:** el 142, que empieza por lo que tiene que preparar el autor.

## 13-11-2026, 12:10 (sesión, análisis de seguridad con VibeBreach, fuera del plan)

- **Qué pidió el autor:** analizar el README de VibeBreach (`docs/vibebreach/`, plataforma de seguridad de la empresa a la que le dieron acceso) y el informe de su análisis del repositorio de GitHub, y añadir a la sección temporal de la memoria qué se hizo, por qué y qué se consiguió.
- **El informe:** SARIF 2.1.0 de las 10:58, con dos motores, Semgrep (reglas sobre el código) y OSV-Scanner (dependencias). 293 avisos de 13 reglas. `docs/vibebreach/` está en `.gitignore` (commit del autor), así que no se enlaza desde la documentación.
- **Revisión de cada tipo de aviso contra el código (Claude):**
  - 7 dependencias reales: 6 de Vite 8.3.1 (corregidas en 8.3.3) y 1 de `source-map-js` 1.2.1 (corregida en 1.2.2), gravedad de 2,5 a 7,5; las versiones coinciden con `package-lock.json`. Solo afectan al servidor de desarrollo y a la compilación: la imagen de la web sirve estáticos con nginx.
  - 6 de buena práctica: los `FROM` de los dos `Dockerfile` usan etiquetas, no hash. Contrapartida de fijarlos: dejan de recibir solas las correcciones de seguridad.
  - 22 falsos positivos de `Path.Combine`: las rutas salen de GUID de trabajos y ejecuciones, ids de proyecto y nombres fijos; el nombre subido pasa por `Path.GetFileName`; el `.zip` de estilo ya descarta rutas absolutas, `..` y ocultas (`StyleReference.SafePath`), limpia el nombre de la carpeta y comprueba que cada recurso incrustado sigue dentro de la carpeta.
  - 158 falsos positivos de `return` fuera de función, en lambdas de `test_validador.py` y `test_v0.py` (los dos se analizan sin errores con `ast`), y 1 de React en `usePersistentState` (valor inicial, como `useState`).
  - 99 informativos (menciones a Anthropic y OpenAI; en `.env.example`, solo nombres). Ningún secreto en el informe.
  - En total, 13 reales (4 %), 181 falsos positivos (62 %) y 99 informativos (34 %).
- **Memoria:** punto 17 de «Cosas que añadir a la memoria», con la tabla `tab:vibebreach`, qué es VibeBreach, por qué se hizo (Concilia es código escrito con IA, con credenciales, procesos hijo y `.zip` subidos; y la misma idea del TFG: no fiarse de un único revisor), qué se consiguió, lo que el análisis estático no ve (sin autenticación; inyección de instrucciones en los documentos subidos), pendiente, en palabras sencillas y dónde va. Compila sin cajas desbordadas en la sección.
- **Sin cambios en el código.** Pendiente, lo decide el autor: subir Vite y `source-map-js` y repetir el análisis; fijar las imágenes por hash, opcional. Al llevarlo al texto principal, confirmar con la empresa cómo citar VibeBreach.

## 13-11-2026, 11:55 (sesión, hito 26, paso 142, código)

- **Paso 142:** mejoras del backlog en GitHub (issue types, GitHub Projects y nivel 3 de las iteraciones), todo en el script que lanza el usuario, sin token en Concilia.
- **Comprobado en la documentación de GitHub** (13-11): `gh issue create` tiene `--type` (tipo por nombre), `--parent` y `--project`; `GET /orgs/{org}/issue-types` lista los tipos (con `read:org`, que `gh` pide por defecto); una organización trae Task, Bug y Feature; `gh project create/list/view/link/field-list/field-create/item-list/item-add/item-edit` con `--format json`; los tableros piden el permiso `project` (`gh auth refresh -s project`).
- **Lo que necesita el autor para la prueba real**, pedido el mismo día: una organización gratuita, un repositorio privado vacío en ella con el tipo «Epic» creado, otro repositorio privado vacío en su cuenta personal (el del paso 124 ya tiene su proyecto) y `gh auth refresh -s project`.
- **Detalles decididos por Claude** (sin parada del autor; no cambian ninguna decisión):
  - una épica solo toma el tipo Epic: con Feature, el que sustituye en las historias, no se distinguiría; sin Epic, conserva su etiqueta (corregido tras el primer test, que daba Feature a las dos);
  - el tablero va por defecto, con `--sin-tablero` para no usarlo, y sin el permiso `project` el script sigue sin tablero y dice cómo añadirlo; al relanzarlo, añade lo que falte;
  - el estado es el campo *Status* que trae cada tablero (*Todo*), en lugar de crear «Pendiente, En curso, Hecho»; la épica y las iteraciones, como campos de texto;
  - el comentario lleva una marca con el hash del cambio, así que un cambio posterior vuelve a avisar; el motivo sale del último `modificada` del historial de la historia o de su entrada en `eliminadas` (las épicas, las tareas y lo editado a mano no lo tienen);
  - en bash, con `pipefail`, `… | grep -q` puede dar un falso negativo, y con él un comentario repetido: la salida se guarda primero en una variable. El texto del comentario se concatena en lugar de sustituirse con `${…//…}`, porque en bash 5.2 `&` es especial en la sustitución.
- **Tests:** `GitHubScriptTests`, la primera vez que los tests ejecutan `importar.sh`, con Git Bash (o el bash del sistema en Linux; se saltan si no hay) y un `gh` falso en bash que guarda issues, tableros y comentarios y apunta cada llamada. 6 casos; unos 65 s en Windows. 1.079 en verde.
- **Documentación:** plan, `CLAUDE.md`, trazabilidad, README (la guía de GitHub), el README del `.zip` y la descripción del endpoint (`docs/api/openapi.json`). La memoria, con la prueba real.
- **Pendiente:** la prueba real del 142, cuando el autor diga que tiene lo pedido; después, el 143.

## 13-11-2026, 12:05 (sesión, hito 26, propuesta del paso 143)

- **Mientras el autor prepara lo de GitHub** (prueba real del 142), Claude redacta la propuesta de los prompts v0.14, sin tocar código: `docs/propuesta-prompts-v0.14.md`.
- **Datos que la sostienen**, con el estimador de la plataforma (3,5 caracteres por token) sobre lo que da la API:
  - un catálogo validado de 228 requisitos ocupa unos 24.200 tokens y uno de 329, unos 29.900;
  - una historia entera, unos 378 tokens (backlog de clínicas v0.11, 89 historias): las propuestas de Kimi (140 + 105 historias) serían unas 93.000 y las de LUNA (96 + 85) unas 68.000, que cupieron justo;
  - en forma compacta (título, narrativa, requisitos, nombre de cada escenario e ids), unos 100 tokens por historia; con el «Entonces» de cada criterio, unos 255.
  - Conclusión: leer solo los requisitos necesarios, como pedía el plan, no basta con Kimi; hace falta también que el árbitro lea las propuestas en forma compacta.
- **Sugerencias de PURE:** 39 de 40 suposiciones, todas con fragmentos citados (de 1 a 10) y una explicación del hueco o del conflicto de la documentación; coherente, como dijo el paso 105. No se propone cambiarlas.
- **Inventario de funcionalidades:** sin la referencia del autor (paso 118) no hay forma de medir si faltan; no se propone.
- **Comprobado:** un nuevo arbitraje solo exige que A y B terminaran bien, así que se puede hacer sobre los backlogs fallidos de los pasos 131 y 145; el validador admite una historia en el `de` de varias.
- **Pendiente:** que el autor revise la propuesta.


## 13-11-2026, 14:42 (sesión, hito 26, prueba real del paso 142, parada a medias)

- **Lo preparado por el autor:** la organización `concilia-pruebas-backlog` con el repositorio privado `backlog-pruebas` y el tipo «Epic»; un repositorio privado `backlog-pruebas` en su cuenta; `gh` 2.103.3 con el permiso `project`.
- **Imagen de la API** reconstruida (sin nada en marcha), tras un primer intento que falló porque Docker no llegaba al registro de Microsoft.
- **Backlog de la prueba:** «ReservaSalas analista» (67 issues). Ningún proyecto tiene historias modificadas por una actualización, así que la segunda iteración se simula con el exportador de la plataforma (`docs/resultados-paso-142/iteracion2.cs`): HU-004 modificada, HU-008 eliminada y HU-013 nueva, con sus motivos.
- **Organización, terminada:** 67 issues con sus tipos (Epic, Feature, Task), jerarquía y tablero completos; la repetición no duplica nada; la segunda iteración crea 2, lista 1 modificado y 4 eliminados y deja 5 comentarios, que no se repiten.
- **Tres fallos del script encontrados y arreglados**, cada uno con un test que falla sin el arreglo: el corte de red al consultar el propietario (creaba T-014 con etiqueta; ahora se para), los issues que GitHub añade solo al tablero sin sus campos (ahora se completan, y las iteraciones se ponen al día sin tocar el estado) y los comentarios con `gh.exe`, que no ve el `/tmp` de Git Bash (ahora el fichero es relativo). Además, «Cada épica» con tilde y sin el punto doble del motivo. 1.083 tests en verde.
- **La red** se cortó a menudo con `api.github.com`; el script, relanzado en bucle, siguió por donde iba.
- **Pendiente:** la cuenta personal (parada con 49 de 67 issues), reconstruir la imagen de la API con los arreglos, borrar lo de prueba, completar `docs/resultados-paso-142/README.md`, la trazabilidad y la memoria (sección 17). Después, el 143, cuando el autor revise su propuesta.

## 16-11-2026, 09:26 (sesión, hito 26, prueba real del paso 142, terminada)

- **Lo que pasó al parar el 13-11:** detener la tarea cerró el bucle de reintentos, pero no el `importar.sh` en curso, que siguió, creó los 67 issues de la cuenta personal y el tablero y murió al cerrar la sesión de Windows (`fork: Resource temporarily unavailable`). Se le contó al autor: se le había dicho que estaba parado.
- **Cuenta personal, terminada:** un primer intento lo cortó GitHub con un 504 tras 7 minutos; el segundo completó en el tablero los 11 elementos a medias. Repetición sin cambios; segunda iteración con 2 creados, 1 modificado, 4 eliminados, 5 comentarios y 7 elementos del tablero completados (HU-013 y T-050, que GitHub añadió solo, y los 5 que pasan a «1, 2»); repetición sin comentarios nuevos. Al final: 69 issues, jerarquía, etiquetas, tablero completo y 5 comentarios.
- **Imagen de la API reconstruida** (Concilia estaba parado tras el reinicio del equipo, sin nada en marcha): el `.zip` del proyecto 41 lleva los cuatro arreglos, con la misma generación y los mismos issues.
- **Documentación:** `docs/resultados-paso-142/README.md` completo, plan, `CLAUDE.md`, trazabilidad y la memoria (sección 18 de «Cosas que añadir», detrás de la 17 de VibeBreach, que añadió otra sesión); compila.
- **Lo lanzado no tiene coste de modelos:** solo `gh` contra GitHub.
- **Pendiente:** que el autor mire los repositorios y cierre el 142; borrar después los issues y tableros de prueba; el 143, cuando el autor revise su propuesta.

## 16-11-2026, 11:11 (sesión, hito 26, cierre del paso 142)

- **El autor revisó los resultados de la prueba real y cerró el paso 142.** Borró los dos repositorios de prueba y la organización; Claude borró el tablero de la cuenta personal, que no se va con el repositorio (vacío ya, sin elementos). No queda nada de prueba en GitHub.
- **Pendiente:** el paso 143, cuando el autor revise `docs/propuesta-prompts-v0.14.md` (A, B, C y el orden de las mediciones). El autor pidió que se le explicara mejor la propuesta.

## 16-11-2026, 13:15 (sesión, hito 26, paso 143 en curso)

- **El autor aprueba la propuesta de los prompts v0.14** (A, B y C, y el orden de las mediciones) tras pedir que se le explicara mejor.
- **Código** (commit `9efea62`): el árbitro del backlog recibe las dos propuestas resumidas (`input/propuesta_1.txt` y `_2.txt`, una línea por épica y por historia), el texto de criterios y tareas aparte (`input/criterios.txt`) y los requisitos de las historias sin par «mismo» (`input/requisitos.txt`), en lugar de las propuestas y el catálogo enteros (`BacklogArbiterFiles`). Los JSON completos siguen en `input/` para el validador, fuera del plan de lectura. B: el prompt le pide mantener las historias pequeñas y repartir la grande; `ARB-CITA` cuenta sobre todo el backlog. C: un par «mismo» con cifras distintas no es desviación. Versión `v0.14` en las fases de siempre; instantánea del árbitro del backlog grabada de nuevo a propósito.
- **Cambio de criterio sobre la propuesta aprobada** (decisión del autor, el mismo día, como recomendaba Claude): antes de medir, el emparejamiento real de los dos backlogs que fallaron mostró que casi todas las historias son «parecido» (B Kimi: 22 «mismo» de 245; SOL 6 y LUNA: 18 de 210). Con las reglas aprobadas, el árbitro habría leído casi todos los criterios y casi todo el catálogo (unos 120.000–140.000 tokens con Kimi). Ajuste (commit `f56e3d1`): `criterios.txt` y `requisitos.txt`, solo para consultar, y las cifras de cada criterio en la línea resumida (`«Anulación con aviso» (cifras: 24)`), para ver un conflicto de cifras sin leer el texto. 1.093 tests en verde.
- **Medición 1** (nuevo arbitraje del backlog de «Clínicas SOL 6.1», trabajo `21edf843`: A SOL 6, B LUNA, 128 + 82 historias, catálogo de 329 requisitos; con la v0.12 no cabía): válido a la primera, en 7 minutos, sin reparaciones. Se detuvo al empezar a compactar con la salida ya escrita (se acepta, como siempre). 129 historias; los 210 criterios citados, y 79 de las 210 tareas sin citar. Consultó 398 líneas de `criterios.txt` y 227 de `requisitos.txt`: casi todo, pero en formato compacto. 41 elementos con desviación (31 junta-distintos, 17 junta-varias) y 1 discrepancia del árbitro. Sin dato de consumo (se detuvo): unos 820.723 tokens de entrada y 92.603 de salida estimados, 2,57 $ a precio completo. Nada de Go.
- **Medición 2** lanzada a las 13:12: nuevo arbitraje del backlog de «Clínicas B Kimi» (trabajo `14fe7af0` del paso 131), solo SOL.
- **Medición 2** (nuevo arbitraje del backlog de «Clínicas B Kimi», trabajo `14fe7af0` del paso 131: A SOL, B Kimi, 140 + 105 historias, catálogo de 228 requisitos; con la v0.12 el árbitro no cupo en tres intentos): válido a la primera, en 4,6 minutos, sin reparaciones ni compactaciones, con dato de consumo real: 347.672 tokens de entrada (264.062 de caché) y 39.379 de salida, 33 turnos, **0,61 $**. 152 historias; 349 de 350 criterios citados y 42 de 350 tareas sin citar. Consultó 246 líneas de `criterios.txt` y 25 de `requisitos.txt`. 38 elementos con desviación, todas junta-distintos: **ninguna historia junta varias de una misma propuesta** (B). 4 discrepancias. Nada de Go.
- **Medición 3** lanzada a las 13:19: el backlog de «Clínicas B Kimi» como trabajo normal (A SOL, B Kimi, árbitro v0.14). Estimación antes de lanzarla: Kimi 0,6–0,9 $ a precio de lista (0,81 $ en el paso 131); quedaban de Kimi 3,00 $ en las 5 horas, 7,50 $ en la semana y 10,83 $ en el mes. Unos 1,9 $ para una empresa.
- **Medición 3** (13:19–13:32): el backlog de «Clínicas B Kimi» como trabajo normal, **válido a la primera**, sin reparaciones, en 13 minutos. A SOL (92 historias, 3,7 min, 0,48 $), B Kimi (87 historias, 6,6 min, 0,76 $* de Go; se detuvo al compactar con la salida ya escrita) y el árbitro (6,4 min, 2,87 $*, también detenido al compactar tras escribir; consultó 688 de las 733 líneas de `criterios.txt`). 112 historias, 5 discrepancias, 24 elementos con desviación (18 junta-distintos, 12 junta-varias). **175 de 467 criterios sin citar** (pueden ser repetidos: la unión conserva 292, y cada propuesta tiene unos 233) y 74 de 266 tareas. 4,11 $* la tarea. Go tras la medición: Kimi ha gastado 0,76 $* (25 % de las 5 horas, 10 % de la semana; en el mes, 3,18 $ de 15 $).
- **El flujo de clínicas con Kimi queda completo:** preguntas 0,89 $, sugerencias 0,28 $, catálogo 2,18 $* y backlog 4,11 $*, unos 7,5 $ para una empresa.
- **Documentación:** `prompts/v0/CHANGELOG.md` (v0.14), `docs/evolucion-prompt-requisitos.md` (sección v0.14 y su fila del resumen), la decisión y el ajuste en `docs/propuesta-prompts-v0.14.md`, plan (143 hecho), `CLAUDE.md`, `README.md`, trazabilidad, costes regenerados y la sección 19 de la memoria (compila).
- **Pendiente:** que el autor revise los resultados y cierre el paso 143, con el que termina el hito 26. A vigilar en la evaluación 2: el árbitro del backlog va al límite del contexto (2 de 3) y los criterios sin citar del backlog nuevo. El hito 27 va en otra sesión.

## 16-11-2026, 14:05 (sesión, hito 26 cerrado)

- **El autor cierra el paso 143 y, con él, el hito 26.** Al revisar el backlog de «Clínicas B Kimi» vio criterios repetidos en la unión: el árbitro conserva a la vez el de A y el de B que dicen casi lo mismo («Historia única del grupo» y «Historia y alertas compartidas»), porque con la v0.14 solo ve el nombre de cada escenario. Así que el árbitro no trata igual los repetidos en todas las historias: en unas los quita (pueden ser parte de los 175 sin citar) y en otras los deja. Se vigila en la evaluación 2, sin cambiar los prompts; la idea de emparejar también los criterios por embeddings va a «Después», punto 12.
- **Seguridad:** `System.Security.Cryptography.Pkcs` fijado en la 10.0.15 en `Concilia.Core`. La 10.0.12, que traían MsgReader, MimeKit y PDFsharp, tenía dos vulnerabilidades de denegación de servicio (CVE-2026-84008, alta, y CVE-2026-70162, moderada; corregidas en la 10.0.13). `dotnet list package --vulnerable` ya no encuentra ninguna y `npm audit` de la web, tampoco. 1.093 tests en verde; imagen de la API reconstruida con `--pull` (runtime de .NET al día), sin nada en marcha.
- **Plan:** el paso 133 recuerda mirar antes los dos tests intermitentes («Después», punto 11).
- **Siguiente:** el hito 27 (evaluación 2), en otra sesión, empezando por el paso 133. El autor pedirá el prompt para esa sesión.

## 17-11-2026, 08:36 (sesión, hito 27, paso 133: versión congelada)

- **Empieza el hito 27** (evaluación 2, SOL ‖ Kimi), a petición del autor, un paso cada vez: 133, 118, 134, 135, 119, 120, 121, 136 y 137.
- **Tests intermitentes («Después», punto 11), antes de congelar:**
  - `Compacting_after_writing_the_output_stops_the_run_at_once` (runner): reproducido el 16-11, 1 de 4 baterías completas (4 s, `TimedOut`). Tenía 2 s de tiempo total y el proceso falso tarda más en arrancar con la máquina cargada. Ahora 60 s y comprueba que se para antes de 15; lo mismo en `Compacting_twice_before_writing_the_output_stops_the_run`. Solo tests.
  - `Problems_between_the_screens_are_fixed_one_part_at_a_time` (mockup): no se reprodujo (25 de 25 aislado, 4 de 4 en batería), pero el código tiene una carrera real: las correcciones van en paralelo y una copia la carpeta del prototipo (y lee `app.html`) mientras otra escribe su parte con `MockupTask.Keep`. Arreglo: un cerrojo corto (`JobFolderLock`) en `BuildRequest` y `Keep`. El autor lo aprueba, como recomendaba Claude, aunque no se pudo reproducir.
  - **Un tercero, nuevo:** los 10 tests de `GitHubScriptTests` fallaban siempre desde PowerShell (`dirname: command not found`): el test arranca `usr\bin\bash.exe` de Git sin su carpeta en el PATH. Desde Git Bash pasaban. Ahora el test añade la carpeta de `bash` al PATH.
- **Prueba en inglés** (16-11, 14:16–14:22): proyecto 51, «PURE · prueba en inglés (paso 133)», idioma `en`, con `2005 - microcare.pdf` descargado de Zenodo (SHA-256 igual al del paso 105). Estimación antes de lanzar: 0,6–0,9 $ para una empresa y ≤ 0,30 $ de Kimi; quedaban 2,24 $ de Kimi en las 5 horas, 6,74 $ en la semana y 10,07 $ en el mes. Resultado: válida a la primera, sin reparaciones, en 5,5 min; A SOL 34 preguntas (1,6 min), B Kimi 29 (3,2 min), árbitro 40 (22 de las dos, 11 solo de A, 7 solo de B, 1 descartada, 4 desviaciones, acuerdo con los embeddings del 83 %). 199.622 tokens de entrada (130.962 de caché) y 37.440 de salida: **0,54 $** para una empresa (pasarela 0,38 $, Kimi 0,16 $), 0,77 $ a precio completo. En inglés, 119 fragmentos citados. Con LUNA (paso 117): 20 preguntas de B, 2 solo de B, 70 % de acuerdo, 0,50 $ y 4 min. Después quedan de Kimi 2,08 $ (5 horas), 6,58 $ (semana) y 9,91 $ (mes).
- **El proyecto 51 no se borra** (autor, como recomendaba Claude): borrarlo quitaría su consumo de Go de `consumo.md`. Cambio de criterio respecto al paso 117, que borró el suyo cuando aún no había que vigilar Go.
- **Comprobado:** 1.093 tests en verde desde PowerShell y tres veces seguidas desde Git Bash (una mientras se reconstruía la imagen); `oxlint` y `npm run build` sin errores; Python 16, 105 y 46 (los dos últimos en un entorno aparte con `jsonschema`, que el Python del sistema no tiene).
- **Docker:** al empezar la sesión estaba parado (reinicio del equipo, contenedores en `Exited (255)`, nada en marcha). Imagen de la API reconstruida con `--pull` (`2eb89aab59a6`, 08:30); la de la web, reutilizada (sin cambios desde el 13-11). Los 30 prompts y esquemas incrustados, byte a byte en la `Concilia.Core.dll` de la imagen. Claude Code 2.1.283 en el contenedor.
- **Documentación:** `docs/evaluacion-2/version.md` (con la prueba en inglés en `prueba-ingles-paso-133/`), plan, `CLAUDE.md`, `README.md`, trazabilidad, costes regenerados y la sección 20 de la memoria (compila).
- **Etiqueta `evaluacion-2`** en el commit de este paso, solo en local.
- **Pendiente:** que el autor cierre el 133. Después, el 118: la referencia del autor (revisar las 26 trampas de clínicas, la lista de funcionalidades sin mirar catálogos y la lista de cambios de la segunda iteración).

## 20-11-2026, 09:53 (sesión, memoria: diagramas al día)

- **Petición del autor:** revisar la memoria y los docs y actualizar los diagramas al contexto actual (versión `evaluacion-2`).
- **Revisado contra el código** (`docker-compose.yml`, `OpenCodeGoProvider`, `DeliverableRules`, `AppDbContextModelSnapshot`, migración `AddRunCacheTokens`) y contra `CLAUDE.md`, el plan y la sección temporal de la memoria (puntos 1 a 20).
- **Despliegue:** la pasarela solo con SOL (A, árbitro, sugerencias y mockup); nuevo servicio externo OpenCode Go, con Kimi K3.1 Pro (B), su propia clave y su conexión HTTPS desde el proceso de Claude Code; «solo la clave de su proveedor»; `Concilia.Runner` con un proveedor por papel; prompts v0.14 y v0.13; configuración con el proveedor de cada papel y OpenCode Go. Como la web solo se publica en `127.0.0.1:8080` desde el 11-11, el navegador y Docker se dibujan como dos entornos de ejecución dentro de un único «Equipo del usuario» (antes, equipo del usuario y servidor). El lienzo crece 60 px.
- **Secuencia:** regenerada con un script que reproduce el estilo, porque no cabía otra línea de vida: OpenCode Go (Kimi K3.1 Pro) recibe los turnos de B; la pasarela, los de A y el árbitro (GPT-6-SOL). Las cajas pasan de 166 a 160 px y las líneas de vida se juntan; misma altura.
- **Estados:** faltaba recuperar una versión (paso 102, 23-10): de *validada* o *borrador* a *borrador* («reabrir o recuperar una versión», «editar y guardar o recuperar una versión»), y en la vigencia «generado, recuperado, validado o reabierto».
- **Alto nivel:** «Exportable a Gherkin, Jira, Azure y GitHub».
- **Modelo de datos (TikZ, en `memoria.tex` y `anexos/modelo-datos.tex`):** `Run` con `CacheRead/CreationTokens`.
- **Archivos:** SVG editados con un script y PNG a doble tamaño con Edge sin ventana, copiados a `memoria/tfg/img/`. Los anteriores, en `memoria/` con el sufijo `-evaluacion-1`. La memoria compila sin errores.
- **Texto principal sin tocar** (criterio del 10-11): el punto 21 de la sección temporal dice qué cambió en cada diagrama y qué frases del texto quedan por alinear (B es LUNA, «un mismo servidor», el puerto, tres servicios externos, la clave de OpenCode, recuperar una versión, el paso 4 de la secuencia y los tokens de caché del anexo).
- **Pendiente:** que el autor revise los diagramas, sobre todo el despliegue con un solo equipo (si prefiere el dibujo cliente-servidor, se recupera con la nota de `127.0.0.1`).


## 23-11-2026, 09:26 (sesión, hito 27: plan para el tutor y calendario)

- **El autor cerró el paso 133 el 17-11-2026.** Empieza el 118 (la referencia, que hace el autor); plantilla vacía de `docs/evaluacion-2/referencia-clinicas.md` (solo el formato y la lista de documentos), que entra con el commit del 118. Guía paso a paso para el autor (las 26 trampas, la lista de funcionalidades y los cambios de la segunda iteración); corrección: no hace falta mirar `docs/resultados-paso-116/`, que son salidas de los modelos.
- **Documento para el tutor:** «Concilia: estado y plan de la evaluación», en Claude Docs (privado hasta que el autor lo comparta): hipótesis y medida, lo hecho, los 8 pasos que faltan con quién y coste, calendario y presupuesto, limitaciones y seis preguntas. Sin los identificadores internos de la pasarela ni el documento interno.
- **Correo al tutor,** enviado por el autor el 23-11: el plan de evaluación en corto y tres preguntas (planteamiento, un proyecto ficticio más un documento público, y si basta un solo revisor o conviene un segundo para una parte, con acuerdo medido con kappa de Cohen). Pendiente su respuesta.
- **Calendario** (autor, 23-11): el autor dedica unas 4 horas de lunes a viernes. Con eso se termina hacia el 11–14-12-2026: 118, 134 y 135 la semana del 23-11; 119 del 25 al 27-11; 120 hacia el 30-11; 121 del 30-11 al 02-12; 136 (preguntas) y 137 el 03–04-12; los arbitrajes de catálogo del 136 con Kimi de árbitro el 11-12, con el ciclo nuevo de Go, porque no caben en los 9,91 $ que quedan hasta entonces. Margen hasta Navidad. Vigilar el límite semanal de Kimi (unos 7,5 $) en la semana del 23-11.
- **Qué se repite si cambia un prompt** (explicado al autor): solo la fase de ese prompt (y, por coherencia, las que salen de ella); nunca la referencia, ni lo ya revisado a ciegas con el mismo texto, ni por cambios en los scripts de evaluación. Recomendación de Claude: no cambiar prompts durante la evaluación salvo que un trabajo no salga; lo vigilado se mide y se cuenta.
- **Docker** estaba parado por el reinicio del equipo (nada en marcha); arrancado con las imágenes de la versión congelada, sin reconstruir.
- **Pendiente:** el 118 (autor); Claude prepara los scripts de los pasos 119 y 120 (`repeticiones.cs` y `un-solo-modelo.cs`) con permiso del autor, sin lanzar nada con modelos.
- **Respuesta del tutor (23-11-2026):** el planteamiento le parece bien. Un proyecto ficticio más un documento público es «el mínimo imprescindible»; lo deseable serían más proyectos y más revisores de la referencia. No le convence generar referencias con IA (el mismo problema de confianza). Con lo propuesto cree que el trabajo se puede defender; pide las secciones de la memoria que ya estén escritas para ir revisándolas. Sugiere justificar el alcance por lo que autorizó la empresa: Claude advierte al autor de que en la memoria solo puede decirse lo que sea cierto (el proyecto de clínicas es ficticio, y la empresa autorizó un documento interno solo para desarrollar y probar). Pendiente que el autor decida si amplía (por ejemplo, el proyecto mediano de `ejemplos/` o un segundo revisor para una parte de la muestra).
- **Scripts de los pasos 119 y 120 preparados** (con permiso del autor): `repeticiones.cs` y `un-solo-modelo.cs` (`extraer`, que lanza el autor porque lee `data/`; `hojas` y `calcular`). Probados con «Clinicas Veterinarias v0.11»: tablas de repeticiones, hojas (57, 63, 18, 90 y 29 filas con 3 funcionalidades de prueba), `calcular` con respuestas al azar y la reutilización de la muestra en una segunda tanda (90 de 90, tras dar a la muestra su propio generador con la semilla fija). Las salidas de prueba se borraron. No se lanzó nada con modelos ni se tocó la aplicación.

## 23-11-2026, 10:40 (sesión, memoria: el texto de los diagramas)

- **Petición del autor:** alinear con los diagramas nuevos la explicación del capítulo 2, que la sesión del 20-11 dejó sin tocar (solo anotada en el punto 21 de la sección temporal).
- **Cambiado en el texto principal de la memoria:**
  - 2.1, «Modelos A, B y C»: B es Kimi K3.1 Pro, de otro fabricante (Moonshot AI), para que las propuestas sean más independientes; el almacenamiento compartido, en una carpeta «del equipo».
  - 2.2.1: los tres contenedores, en el mismo equipo que el navegador; el puerto 8080, solo en `127.0.0.1`, porque no hay autenticación y las tareas gastan dinero; el runner elige el proveedor de cada modelo; cada proceso, solo con la dirección y la clave de su proveedor; tres servicios externos, con OpenCode Go (mismas condiciones que A, solo documentos ficticios o públicos); «servidor» → «equipo» o «contenedor» donde tocaba.
  - 2.2.2: recuperar una versión vuelve a *borrador* y desactualiza lo siguiente; la vigencia, con «recuperar».
  - 2.2.3, paso 4: B con Kimi, y cada modelo contra su proveedor.
  - Anexo del modelo de datos (también en `anexos/modelo-datos.tex`): `Run` con los tokens de la caché aparte.
- **Sección temporal:** el punto 21 dice ya qué se cambió, y el punto 1 marca como hecha la parte del capítulo 2. Sigue pendiente la introducción (las condiciones de la empresa y la tabla de herramientas, con SOL y LUNA). Los anexos de coste e incidencias hablan de mediciones con LUNA y no se tocan.
- **Compila** sin errores; los tres `Overfull \hbox` menores ya estaban.


## 23-11-2026, 11:03 (sesión, memoria: capítulos 1 y 2 y anexos para el tutor)

- **Petición del autor:** el tutor pide lo que esté redactado; dejar la memoria con los capítulos 1 y 2 al día (sin la evaluación) y los anexos que no dependen de ella, revisada con el rol de tribunal.
- **Resumen y abstract:** exportación a GitHub; «dos modelos de fabricantes distintos»; el tercer párrafo ya no da las cifras de LUNA (sin preferencia del árbitro, menos del 1 % del coste), que eran de la configuración anterior: dice que se probó con los ejemplos y PURE y que un segundo modelo poco capaz se sustituyó por uno de otro fabricante. Sigue el `PENDIENTE` de los resultados.
- **Introducción:** contexto con SOL por la pasarela y B, primero LUNA y desde el 10-11 Kimi K3.1 Pro por OpenCode Go, solo con documentos ficticios o públicos y con el mismo límite de 128.000 tokens; O3 con GitHub; tabla de herramientas y uso de Claude Code con OpenCode Go; estructura con la nueva sección y el nuevo anexo. Referencias nuevas: OpenCode Go, Artificial Analysis y BenchLM (consultadas el 10-11).
- **Capítulo 2:** fase 3 con GitHub (tipos, tablero, comentarios) y el idioma del proyecto; nueva sección 2.2.2, «Elección de los modelos» (por qué se dejó LUNA, criterios, candidatos, Kimi, mismas condiciones, medidas de LUNA mantenidas, SOL 6.1 descartado); en la secuencia, la duración de cada intento, el id del otro elemento en la desviación y la tercera desviación del backlog; v0.14 en la evolución de las instrucciones; en la calidad, 1.093 tests, las pruebas reales que encontraron fallos (GitHub, cerrojo del mockup) y el análisis de seguridad con VibeBreach (con un `PENDIENTE` para confirmar con la empresa cómo citarla).
- **Anexos:** instalación (OpenCode Go, solo en el propio equipo); cronología (filas del 10-11 al 17-11, tests hasta 1.093, hitos del 0 al 27 y pasos hasta el 145); decisiones (+15); nuevo anexo «Elección de los modelos», con los puntos 1, 5, 7, 9, 10, 11 y 12 de la sección temporal sin las referencias a números de paso; instrucciones (fila v0.14, el árbitro del backlog y el del catálogo, igual desde la v0.12); validaciones (las tres desviaciones); pruebas (584 métodos, 1.093 casos, recontados por carpeta); incidencias (+7, y SOL 6.1 al día). El coste no se toca: depende de la evaluación.
- **Sección temporal:** borrados los puntos 5, 7, 9 a 15, 18 y 21, ya llevados; un párrafo de estado dice qué falta de los demás.
- **Versión para el tutor:** `memoria-tutor.tex` define `\versiontutor` e incluye `memoria.tex`; deja fuera la validación, las conclusiones, el anexo de coste y la sección temporal, con una nota en cada sitio y una página de aviso tras la portada. `compilar.ps1 -Tutor` la compila: `memoria-tutor.pdf`, 89 páginas, sin referencias rotas. La completa, 107 páginas.
- **Extensión:** texto corrido de 10.409 palabras (introducción 2.347, desarrollo 6.500, conclusiones 1.562) sin la 2.3; avisado al autor: hay que recortar antes de escribirla. La versión para el tutor (capítulos 1 y 2) tiene 8.847.
- **Pendiente:** que el autor revise los cambios y confirme cómo citar VibeBreach antes de enviar; el recorte de la extensión.
- **Cambio de criterio (23-11-2026, autor):** una sola memoria. Se quitan `memoria-tutor.tex`, su PDF, la opción `-Tutor` de `compilar.ps1` y los `\ifversiontutor` de `memoria.tex`; el contenido no cambia. El autor envía al tutor la memoria completa (`memoria.pdf`, 108 páginas, sin referencias rotas).

## 23-11-2026, 13:04 (sesión, hito 27: segunda respuesta del tutor)

- **Segundo correo al tutor** (enviado por el autor): aclara que no se usa ningún proyecto de la empresa (clínicas, ficticio y generado con IA, con la referencia hecha a mano por el autor; y Microcare, de PURE) y propone añadir uno o dos documentos más de PURE, cuyos requisitos escritos por personas servirían de referencia que no ha hecho ni el autor ni una IA.
- **Respuesta del tutor:** a los documentos de PURE, «podría valer»; todo esto (las dos fuentes, cómo se generó el proyecto ficticio y cómo se hizo la referencia) hay que explicarlo muy bien en el anexo de pruebas y contarlo por encima en la sección de la memoria que corresponda; de acuerdo con recibir la introducción y el capítulo 2 sin la validación cuando estén.
- **Para la memoria:** punto 22 de la sección temporal, un anexo nuevo con la evaluación en detalle (no es el anexo «Pruebas automáticas», que trata de los tests) y la 2.3 como resumen; ayuda también con la extensión, que ya pasa de 10.000 palabras.
- **Pendiente del autor:** decidir si se añade algún documento de PURE (recomendación de Claude: uno, solo preguntas y catálogo, con la cobertura frente a sus requisitos; unos 1,5 $ para una empresa, de ellos unos 0,4 $ de Kimi a precio de lista, a estimar bien antes de lanzar). Mide si se pierde algo de lo escrito, no si se encuentran huecos, porque un SRS de PURE ya trae los requisitos escritos. Sigue el 118, que hace el autor.
- **Capturas al día (23-11-2026, a petición del autor):** la del backlog no mostraba GitHub. Rehechas con la web actual (Edge sin ventana, a doble resolución): el backlog de «Clinicas Veterinarias v0.11» (HU-016, con la descarga a GitHub) y, del catálogo de «Clínicas B Kimi» (SOL ‖ Kimi, v0.12), las consolas, el informe y la vista comparada, que antes eran de un trabajo con LUNA y mostraban «SS - GPT-6-LUNA» como B. Pies de foto al día (la comparación pasa del caso RF-037 al RF-074, una unión sin par; el informe ya no tiene comparación con la versión anterior). Las anteriores, en `memoria/` con el sufijo `-evaluacion-1`. Las de preguntas, catálogo, trazabilidad y mockup no cambian: la web no ha cambiado ahí. La memoria compila: 109 páginas.
- **Revisión completa de la memoria (23-11-2026), cambios aprobados por el autor:**
  - O3 se queda con GitHub (entró en la propuesta del TFG); en las conclusiones, el O3 ya no dice «aunque no estaba previsto» y cuenta el script de GitHub (tipos, tablero, comentarios), las pruebas reales y el idioma del proyecto.
  - La regla de las cifras distintas (un par «mismo» con cifras distintas no es desviación) vale en todas las fases, no solo en el backlog: corregido el anexo de validaciones y añadida al paso 8 de la secuencia.
  - Conclusiones: «de fabricantes distintos», v0 a v0.14, O4 con la caché y el coste para una empresa, aportación nueva (elegir el segundo modelo por capacidad e independencia), limitaciones al día (los dos proveedores, la suscripción con límite, la lentitud de Kimi, el 70 % del prototipo medido con LUNA, con un `PENDIENTE`).
  - Trabajos futuros: solo mejoras de la plataforma fuera del alcance del TFG (criterio del autor). Fuera el catálogo de arriba abajo, abaratar el prototipo y las cifras distintas (hecho en la v0.14); los tipos y el tablero de GitHub ya están. Nuevos: un árbitro del backlog sin criterios repetidos y con comprobación previa del contexto, y la seguridad en la integración continua.
  - Notas visibles «Pendiente de la evaluación, en curso» en la 2.3, el resumen del trabajo, el O6 y la valoración de la hipótesis.
  - La sección temporal se queda al final, con una nota visible de que es temporal y no irá en la entrega.
  - Anexo de coste: método con la caché y el coste para una empresa, precios de SOL, Kimi y LUNA con la caché, el flujo con Kimi (unos 7,5 $ sin el prototipo) y el flujo v0.9 presentado como medición con LUNA.
  - Acrónimo CLI. Borradas las copias antiguas de `memoria/tfg/anexos/*.tex` (copia en el scratchpad); solo queda `arbitro_catalogo.md`, que sí se usa.
  - La valoración personal la ajusta el autor. VibeBreach, pendiente de hablarlo (cómo citarlo, dónde y si merece la pena).
  - Compila: 109 páginas. Texto corrido: 10.599 palabras (introducción 2.347, desarrollo 6.521, conclusiones 1.731), sin la 2.3.

## 24-11-2026, 08:18 (sesión, VibeBreach: corregir las dependencias y llevarlo a la memoria, fase 1)

- **Qué pidió el autor:** corregir los avisos reales del análisis de VibeBreach del 13-11 y llevarlo a la memoria, en dos fases con una espera entre ellas: fase 1, las dependencias (Claude); espera, el autor sube el commit y repite el análisis; fase 2, la memoria (2.2.6, anexo «Análisis de seguridad», bibliografía, acrónimos, decisiones, 1.4 y sección temporal), cuando el autor escriba «VibeBreach: segundo análisis hecho».
- **Hecho (fase 1):** en `frontend/`, Vite 8.3.1 → 8.3.3 (`package.json`, `^8.3.0` → `^8.3.3`) y `source-map-js` 1.2.1 → 1.2.2, solo en `package-lock.json`.
  - `source-map-js` es indirecta (la traen `postcss`, vía Vite, y `@tailwindcss/node`) y **no sube sola con Vite**: Vite 8.3.3 sigue pidiendo `postcss ^8.5.28`, que ya se cumplía, y las dos dependientes piden `source-map-js ^1.2.1`.
  - **Sin `overrides` en `package.json`:** como ese rango ya admite la 1.2.2, basta con que el lockfile la fije. Se usó un `overrides` temporal solo para resolverla y se quitó después; `npm ci` (la integración continua y la imagen de la web) instala exactamente lo del lockfile. Un `overrides` permanente con `1.2.2` la dejaría congelada sin las correcciones siguientes (ya hay 1.2.3 y 1.2.4, del 18 y 19-11, posteriores al análisis); se reserva para cuando el rango del padre no admite la versión corregida.
  - Comprobado como la integración continua (`npm ci`, `npm run lint`, `npm run build`): oxlint sin avisos (salida 0); la compilación termina (solo el aviso de tamaño del paquete de 536 kB, que no es un error). `npm audit`: antes, 2 paquetes con las 7 vulnerabilidades del informe (6 de Vite, 1 de `source-map-js`); después, `found 0 vulnerabilities`. Sin tests de .NET: no se toca C#.
- **Decisión del autor (24-11-2026): las imágenes de Docker no se fijan por hash.** Fijarlas da reproducibilidad, pero las deja sin las correcciones de seguridad de su versión. Lo que sí debe dar siempre el mismo resultado, el modelo de embeddings, ya se descarga con su commit de Hugging Face fijado y su SHA-256 comprobado. Cierra el «opcional» del 13-11: los 6 avisos de los `FROM` se quedan, con su motivo, para el anexo de la memoria.
- **La evaluación no cambia:** la etiqueta `evaluacion-2` no se mueve y no se reconstruye ni reinicia ningún contenedor; la evaluación sigue con las imágenes actuales. Vite y `source-map-js` solo se usan para compilar la web y en el servidor de desarrollo: la imagen de la web sirve los ficheros ya compilados con nginx, así que el comportamiento de la plataforma es el mismo. Es un cambio de código posterior a la etiqueta decidido por el autor.
- VibeBreach: fase 1 hecha (commit «fix(frontend): upgrade Vite to 8.3.3 and source-map-js to 1.2.2», el que añade esta entrada); esperando el segundo análisis del autor.
- **Pendiente:** el autor sube el commit, repite el análisis y deja el nuevo informe en `docs/vibebreach/`. Una sesión nueva que lea esto sin que el autor haya escrito «VibeBreach: segundo análisis hecho» no hace nada de la fase 2: pregunta si ya lo ha repetido; si encuentra un segundo informe en `docs/vibebreach/`, pregunta antes si es el definitivo.

## 24-11-2026, 08:48 (sesión, VibeBreach: segundo análisis y memoria, fase 2)

- **Aviso del autor:** «VibeBreach: segundo análisis hecho», con el informe `docs/vibebreach/vibebreach-8bf2d887-bb6b-43e7-b727-5b210b34f374.sarif` (24-11-2026, 07:36 UTC). El autor subió `b5dc342` y su commit `99972bb` (la referencia de clínicas) y lanzó el análisis el mismo minuto que este último; las líneas del informe coinciden con el código actual. Adjuntó también la exportación de VibeBreach para corregir (un prompt con cada hallazgo y su explicación y corrección propuestas por IA), tratada como evidencia sin aplicarla.
- **Comparación con el primer informe (293 → 147 avisos; 13 → 5 reglas):**
  - las 7 vulnerabilidades de dependencias (6 de Vite y 1 de `source-map-js`) han desaparecido; ningún aviso de dependencias ni de secretos;
  - `unsafe-path-combine` 22 → 22: los mismos 22 sitios, con 6 líneas movidas por los cambios del código posteriores al 13-11. Revisados de nuevo los que la exportación señalaba con más insistencia: la comprobación de `StyleReference.Inline` añade el separador final a la raíz (no vale una carpeta vecina con el mismo prefijo); `SafePath` rechaza rutas absolutas, de unidad, `..`, `.` y lo que empieza por punto; `FolderName` limpia el nombre; los ids de pantalla del mockup, que escribe un modelo, se validan con `^P\d{2}$`; el resto son nombres de fichero constantes. Siguen siendo falsos positivos;
  - `return-not-in-function` 158 → 0, aunque `test_validador.py` y `test_v0.py` no cambian desde octubre: la diferencia está en la herramienta;
  - `detect-generic-ai-*` 99 → 118: menciones en documentación añadida (12 en `docs/costes/consumo.md`, 2 en `docs/evaluacion-2/version.md`, y en la bitácora, el plan, la trazabilidad y `humo.md`);
  - `dockerfile-source-not-pinned` 6 → 6, a propósito, y `react-props-in-state` 1 → 1.
  - **Nada nuevo real:** no hace falta parar.
- **La exportación de VibeBreach:** sus correcciones propuestas por IA no se aplican; varias estaban mal (en `MatchingCache`, `File.ReadAllText(Path.GetFileName(path))` leería desde la carpeta de trabajo del proceso; la de `CatalogReport.cs:38` trae código de `MockupTask`). Sirve para la memoria como ejemplo de por qué la IA propone y una persona valida.
- **Memoria (`memoria/tfg/`, fuera de git; copia previa en el scratchpad de la sesión):**
  - 2.2.6: fuera el `% PENDIENTE` de VibeBreach; «VibeBreach, una herramienta de análisis de seguridad de Integra Tecnología», sin entrada en la bibliografía; Semgrep, OSV-Scanner y SARIF citados; una frase con el segundo análisis y la remisión al anexo. El párrafo pasa de 171 a 200 palabras.
  - Anexo nuevo «Análisis de seguridad» (`app:seguridad`), tras «Pruebas automáticas»: la herramienta (SAST, secretos, dependencias, SARIF), por qué se usó, resultados con la `tab:vibebreach` de los dos análisis (13-11 y 24-11), por qué los falsos positivos lo son, las imágenes de Docker sin fijar (`sec:seguridad-docker`), lo que el análisis estático no ve y el segundo análisis (`sec:seguridad-segundo`). Sin números de paso.
  - `referencias.bib`: `semgrep`, `osvscanner` y `sarif` (SARIF 2.1.0 Plus Errata 01, OASIS Standard incorporating Approved Errata, 28-08-2023), con las tres direcciones comprobadas el 24-11.
  - Acrónimos SARIF y SAST; fila «No fijar las imágenes de Docker por su hash» en el registro de decisiones; «el análisis de seguridad» en la lista de anexos de la 1.4.
  - Sección temporal: borrado el punto 17 entero; la línea del estado dice que está llevado a la 2.2.6 y al anexo.
  - Compila: 110 páginas (antes 109); sin referencias ni citas sin definir; las mismas 4 cajas desbordadas; solo 3 avisos más de `fancyhdr` (`\headheight`), el mismo que ya salía por página. Texto corrido de los capítulos 1 a 3: 10.656 palabras con el recuento de esta sesión (10.627 antes con el mismo método; +29).
- **Cambio respecto al punto 17:** la tabla de VibeBreach va en el anexo de seguridad, no en la validación (2.3), por indicación del autor.
- VibeBreach: fase 2 hecha; tarea terminada.
- **Pendiente:** que el autor revise los cambios de la memoria. Sigue el recorte de la extensión (más de 10.000 palabras).
- **Anexo «Estudio previo: ingeniería de requisitos y LLMs» (24-11-2026, a petición del autor):** a partir de sus dos informes de investigación (mapeo de la literatura LLM4RE y trazabilidad; EARS frente a MASTeR) y la conversación con Claude que los acompañaba. Ocho secciones aprobadas por el autor: origen y método; LLMs en la ingeniería de requisitos; notaciones (EARS, MASTeR, Großer y otros, variantes); backlog y criterios de aceptación; verificación de cobertura y trazabilidad; evaluación rigurosa; del estudio al diseño de Concilia. Va detrás del registro de decisiones (anexo D).
  - **Del estudio a Concilia (datos del autor):** el estudio proponía un TFG de verificación de cobertura; la verificación cruzada con dos modelos y árbitro fue idea del director de la universidad en la primera reunión (25-09-2026), para no depender de la caja negra de un solo modelo a cambio de coste; la verificación de cobertura se fue integrando al construir la plataforma, sin decisión explícita. El anexo cuenta qué se conservó (EARS por defecto y MASTeR elegido por el modelo, obligatoriedad, cobertura garantizada por las citas, embeddings más árbitro, evaluación con referencia) y qué cambió (sin conjuntos de trazabilidad, sin aprobación por umbral, sin juez de cobertura semántica).
  - **Fuentes:** 16 referencias nuevas, todas comprobadas en la web (Zadenoori, Cheng, Motger, Mavin y Wilkinson, Kiro, Adv-EARS, Vallejo y otros, Cohn, Wake, Holbrook, Poudel, Preda, los dos TFG de Unizar, Krippendorff y Gwet); los preprints, marcados. Corregido lo que la investigación daba mal: la plantilla de «Mazo y Jaramillo» es de Vallejo, Mazo, Jaramillo y Medina (JSERD 2020), y Zadenoori dice que la mayoría de estudios tratan elicitación y validación. No se citan cifras que no se pudieron comprobar (las del experimento de usuarios de Großer, las de herramientas comerciales, la de las tareas).
  - **Pendiente (autor):** el PDF del TFG de Naranjo Ventura no se pudo descargar (403 y descarga bloqueada); un `PENDIENTE` en el anexo pide confirmar el acuerdo negativo entre evaluadores, que ningún modelo distinguió la obligatoriedad y sus líneas futuras, antes de añadirlos.
  - Una frase en 1.3 remite al anexo y 1.4 lo lista. Compila: 116 páginas, sin referencias rotas. Texto corrido: 10.649 palabras.
- **Anexo D completado con los TFG de Unizar (24-11-2026):** el autor dejó los dos PDF en `memoria/` (`TAZ-TFG-2025-2953.pdf` y `TAZ-TFG-2024-4754.pdf`, fuera de git). Confirmado en la memoria de Naranjo Ventura y llevado al anexo: modelos ChatGPT, DeepSeek, LLaMA y Mistral, requisitos según IEEE 830, LoRA y 4 bits sobre DaReC; cuatro evaluadores, escala de 1 a 10, siete dimensiones y alfa de Krippendorff negativo en todas (de −0,213 a −0,141; Spearman de −0,714 entre dos evaluadores); ningún modelo distinguió «debe», «debería» y «podría»; líneas futuras: clasificar por obligatoriedad y generar casos de uso e historias de usuario. DaReC, confirmado como el conjunto de Murcia Martínez (GitHub `diegomurciamart/DaReC`). Quitado el `PENDIENTE`; la sección 8 dice qué carencias de ese trabajo cubre Concilia. Compila: 116 páginas.
- **Criterio del autor para la memoria (24-11-2026):** el tribunal y los directores solo conocen la propuesta del TFG (13-11-2026), así que no se cuenta lo que no está en ella y queda mal (ideas que se dejaron sin decisión, cosas a medias); sí las decisiones conscientes y justificadas (LUNA por Kimi, el catálogo por lotes, SOL 6.1). Claude no escribe nada falso ni esconde limitaciones de lo que se afirma. Aplicado: el anexo D ya no cuenta que el estudio proponía la verificación de cobertura ni que se fue abandonando (la sección 8 parte de la fiabilidad como problema abierto y del enfoque acordado con el director; se queda por qué no se usaron CM1, CCHIT y GANTT); fuera la frase de la aportación académica en la cobertura, «el 7 se descartó» de la cronología y «un prototipo que no convencía» del anexo de instrucciones. Repaso de toda la memoria con el mismo criterio, propuesto al autor.
- **Más cambios con el criterio del autor (24-11-2026):** en las conclusiones, el O3 ya no dice que Azure DevOps solo se comprobó en formato (se mantiene que Jira y GitHub se probaron en real); fuera de la cronología el catálogo de arriba abajo aplazado; fuera de las limitaciones «la parte que menos se ha optimizado»; en el anexo de modelos, fuera el párrafo de los criterios relajados por el autor (entrenar con los datos), la comprobación de los nueve modelos ya no se atribuye al autor, y fuera «No se comprobó si SOL 6 haría lo mismo». Compila: 116 páginas.
- **Plan:** lo de «Después» (aprobación por umbral, leer todo con documentación pequeña, CSV solo con lo nuevo, botón de GitHub en la web, comprobación previa del árbitro del backlog y criterios repetidos) es trabajo futuro, fuera del TFG, y va a la memoria como tal. Si al terminar la evaluación sobra tiempo, el autor decidirá entonces si hace alguno fácil o de mucho valor (autor, 24-11-2026).

## 24-11-2026, 13:03 (sesión, memoria: consejos de redacción y bibliografía de Moodle)

- **Qué pidió el autor:** revisar la memoria con los consejos de redacción y de bibliografía del Moodle del TFG, decir primero lo que no los cumplía y cambiar solo lo aprobado, asegurando que no se altera el contenido ni el significado de ninguna parte. La sesión sigue abierta; este es un corte para el commit.
- **Redacción (aprobado por el autor; copia previa de `memoria.tex` en el scratchpad de la sesión):**
  - **Comienzo:** la introducción empieza con una pregunta y un punto de vista («¿Cómo puede un analista saber en qué se ha equivocado un modelo de lenguaje…?»; respuesta: no depender de un único modelo). La hipótesis («más fiable») sigue donde estaba, como algo que se contrasta.
  - **Preguntas de investigación PI1 a PI4,** tras los objetivos y como concreción del O6: cobertura y precisión de la unión frente a cada modelo solo; dos modelos distintos frente a dos ejecuciones del mismo (SOL ‖ SOL); coste de la verificación cruzada; sesgo del árbitro. Son lo que mide la evaluación 2, y la 2.3 las responderá. Es el único contenido nuevo.
  - **33 frases largas partidas** sin quitar contenido: en el cuerpo, las de 50 palabras o más pasan de unas 32 a 3, todas enumeraciones. El pie de la vista comparada recupera el orden sujeto–verbo–complementos, y «con la que se ha llamado lectura relacionada» pasa a una frase propia.
  - **Tiempos verbales,** solo donde un párrafo mezclaba el pretérito perfecto compuesto y el simple: «El desarrollo fue incremental», «se ha congelado», «Ese límite obliga», «La plataforma se construyó con pruebas», «Se construyó Concilia». Regla: presente para lo que hace Concilia y pretérito simple para lo que se hizo durante el trabajo.
  - **Frases hechas:** «a la primera» → «en el primer intento» (13 veces); «Su precio es la velocidad» → «Su inconveniente…»; «de verdad» → «con el servicio real», «realmente», «real» (se mantiene en «documento de verdad», nombre de una propuesta); «de principio a fin», fuera del cuerpo; «Lo que funciona no se rompe» → «Pruebas de no regresión».
  - **Siglas:** «LLMs» → «LLM» en el resumen y en el anexo D, incluido su título; el título oficial y el *abstract* no cambian.
  - **Términos, con la preferencia del autor:** «prompts» en lugar de «instrucciones» y «mockup» en lugar de «prototipo», porque «mockup» es lo que aparece en los diagramas, que así no cambian. En toda la memoria, incluidos los títulos de la 2.2.5 y de los anexos H e I («*Prompt* del árbitro del catálogo»); en su primera mención, cada término queda definido. Se mantienen a propósito «seguir instrucciones» (capacidad de los modelos), «inyección de instrucciones» (riesgo de seguridad) y «un prototipo de un solo usuario» (la plataforma).
  - **Sin cambios, como recomendaba Claude:** la valoración personal sigue en primera persona y el formato es el de la plantilla oficial (interlineado sencillo, párrafos separados por espacio). La EINA no fija interlineado ni sangría.
  - **Comprobación:** cada cambio, como par exacto «antes → después» que debía aparecer una sola vez y solo fuera de la sección temporal (idéntica tras los cambios), y el diff completo, revisado palabra a palabra.
- **Bibliografía (el autor deja las decisiones a Claude; todo lo añadido, comprobado en la web el 24-11):**
  - **Completadas:** DOI en `mavin2019ten`, `holbrook2009satisfaction` y `gwet2008computing`; `preda2024coverage`, con el DOI de ACM y las páginas 242–253; URL oficial en `du2024improving`, `wang2023selfconsistency` y `zheng2023judging`; autores completos en `zheng2023judging` y `cheng2025genai` (versión 3); versión 2.1.283 en Claude Code; ISO/IEC/IEEE como organización de la 29148.
  - **Nuevas, cada una citada donde se afirma:** `kimi` (ficha de Moonshot AI en Hugging Face), `pdfsharplicense`, `questpdf`, `jsonschemanet` (las licencias de la 1.3) y `einaanexovii` (el impreso oficial). En total, 47 entradas, todas citadas.
  - **Sin tocar, por no poder confirmarlo:** el DOI del capítulo de Arora y otros, el volumen y las páginas de Großer y otros, y si `cheng2025genai` ya está publicado en revista (arXiv enlaza un DOI, pero las versiones nombran revistas distintas): sigue como preprint.
  - **No se hace, como recomendaba Claude:** separar la bibliografía por tipo de fuente, añadir una lista de obras consultadas sin citar o citar el stack de desarrollo, que es de conocimiento general. VibeBreach sigue sin entrada, por decisión del autor.
- **Tipo de letra (decisión del autor):** Latin Modern para el texto, que es la letra por defecto de LaTeX (Computer Modern) en versión vectorial, e Inconsolata para el texto monoespaciado. Se queda así. La plantilla oficial usa Carlito; el cambio a Latin Modern se hizo fuera de las sesiones de Claude, e Inconsolata la puso una sesión anterior. En esta sesión el preámbulo no ha cambiado.
- **Compila:** 116 páginas, sin referencias ni citas sin definir y sin avisos de biber. Texto corrido: 10.776 palabras (antes 10.630: +148 en la introducción y −2 en las conclusiones).
- **Pendiente:** que el autor revise los cambios; la línea del O3 que se sale 2,4 pt del margen, para la revisión final; sigue el recorte de la extensión antes de escribir la 2.3.

## 25-11-2026, 12:24 (sesión, memoria: revisión antes de enviarla al tutor)

- **Petición del autor:** analizar `docs/` y revisar `memoria/memoria-TFG-primera-version-sin-anexos.pdf` (46 páginas: portada, resumen, índices, capítulos 1 a 3 y referencias) para saber si se puede enviar al tutor. Solo revisión: no se cambia la memoria.
- **Comprobado contra la normativa** (`memoria/anexo_iv_instrucciones_tfg_tfm_eina.pdf`, tipo B) y contra `docs/` y el código: 64 operaciones en `docs/api/openapi.json`, 1.093 tests, 321 commits hasta `evaluacion-2`, PostgreSQL 18, Node.js 24, los 37 de 48 pares y el 99 % de la calibración, los datos de Artificial Analysis y Terminal-Bench y los avisos de VibeBreach (293 = 181 + 99 + 13). Todo cuadra.
- **Lo que hay que arreglar antes de enviarla:**
  - los metadatos del PDF dicen «palabra clave 1, palabra clave 2, palabra clave 3» (`pdfkeywords` en `memoria.tex`);
  - «Integra Tecnología» aparece en la 2.2.6 y en el anexo M, y la normativa (2.5) solo admite referencias corporativas en la introducción y los agradecimientos;
  - la 1.2 dice que Kimi es B «desde el 10 de noviembre», pero el 10-11 se decidió cambiar de fabricante y Kimi se eligió el 12-11 (la 2.2.2 lo dice bien);
  - la versión sin anexos tiene en el índice y en las listas de figuras, tablas y listados entradas de anexos que no están (páginas 37 a 93), y el texto remite a ellos: o se envía completa (sin la sección temporal), o se avisa en el correo.
- **Lo que hay que resolver antes de la versión final:**
  - extensión: 10.776 palabras de texto corrido sin la 2.3, con un máximo de 10.000; para dejar unas 1.500 a la 2.3, el resto tiene que bajar a unas 8.500. Propuesta de recorte por sección (unas 2.300 palabras): estados del flujo, secuencia, elección de los modelos (ya está en el anexo G), contenedores, calidad del software, estructura de la memoria, resumen del trabajo y la historia LUNA → Kimi, que se cuenta en el resumen, la 1.2, la 2.2.2 y las conclusiones;
  - las amenazas a la validez (sobre todo que la misma IA que desarrolló la plataforma escribió los proyectos ficticios y sus trampas) deben ir en la 2.3 o en el anexo de evaluación; la 3.4 lo dice de pasada;
  - SOL y LUNA se presentan como nombres internos, pero los diagramas y el anexo G muestran `GPT-6-SOL`, y sus cifras son de pruebas públicas: decidir si se dice una vez qué modelos son;
  - opcional: los requisitos de la propia Concilia (o sus casos de uso) en un anexo, las fechas exactas del cuerpo al anexo de cronología, alguna captura al anexo para acercarse a las 20 páginas, y las lecciones de `contenido-memoria.md` que no están (los modelos fallan más en el formato que en el criterio).
- **Documentos de seguimiento desactualizados** (no afectan a la memoria): la cabecera de `trazabilidad-proyecto.md` dice «del 28-09-2026 al 26-10-2026» y sus cifras, 269 commits al 05-11; `contenido-memoria.md` habla de 9.550 palabras, los hitos 0 a 23, 259 commits y que B es el 0,5 % del coste (dato de LUNA).
- **Pendiente (autor):** decidir qué arreglos se hacen antes de enviarla y cómo citar VibeBreach sin el nombre de la empresa.
- **Arreglados a petición del autor (25-11-2026; copia previa de `memoria.tex` en el scratchpad de la sesión):**
  - `pdfkeywords`: las palabras clave del resumen;
  - VibeBreach, sin el nombre de la empresa: en la 2.2.6, «una herramienta de análisis de seguridad no pública a la que el autor tuvo acceso durante las prácticas»; en el anexo M, «No es pública: el autor tuvo acceso a ella durante las prácticas». «Integra Tecnología» queda solo en la 1.2;
  - 1.2: «desde noviembre de 2026 el segundo modelo es Kimi K3.1 Pro», en lugar de «desde el 10 de noviembre».
  - Compila: 116 páginas, sin referencias sin definir. Texto corrido: 10.782 palabras (+6). La versión sin anexos la regenera el autor a partir de `memoria.pdf`.
  - **El recorte de la extensión** (recomendación de Claude): después de los comentarios del tutor a esta versión y antes de escribir la 2.3, en una sola pasada; se le avisa en el correo de que se sabe que pasa del límite.

## 26-11-2026, 10:12 (sesión, hito 27, paso 118: la referencia del autor)

- **El autor hizo el 118** sin mirar ninguna salida de los modelos:
  - la lista de funcionalidades de clínicas, con 82 líneas y notas de sus criterios (`docs/evaluacion-2/referencia-clinicas.md`);
  - la revisión de las trampas G1–G26: corrigió G13 (las fotos también están en el protocolo de urgencias y en CU-06, opcionales; pasa a resuelta), G15 (CU-02, huecos preferentes) y G25 (el depósito, también en CU-07);
  - la revisión de los cambios I2-1 a I2-18: la teleconsulta choca con la videoconsulta fuera de alcance, los pedidos con la tienda en línea fuera de alcance, y Huellas Puerto tendrá peluquería.
- **Revisión de Claude, a petición del autor:** cada línea, comprobada contra los 27 documentos extraídos a texto en el scratchpad, sin mirar salidas de los modelos y sin añadir ni quitar funcionalidades. Todo es cierto, las 82 líneas se leen bien y no falta nada importante. Cuatro retoques, aprobados por el autor («sí a los cuatro»):
  - G15: «CU-03 no la menciona», en lugar de «no da prioridad»;
  - F09: «la prioridad para clientes con plan, sin decidir», para que no contradiga a G15;
  - las 7 líneas «(fuera de alcance)» no cuentan en la cobertura: un catálogo que las deja fuera hace bien. `un-solo-modelo.cs` las quita de la hoja (`Feature.OutOfScope`). Es un cambio en un script de evaluación, no en Concilia: la versión `evaluacion-2` no cambia;
  - G17 pasa de «No» (abierta) a «—» (hueco): no hay contradicción que preguntar, y el autor ya la tenía como funcionalidad (F82).
- **Resultado:** 75 funcionalidades en la cobertura y 26 trampas (15 resueltas, 4 abiertas, 6 huecos y 1 fuera de alcance; antes, 14, 5, 6 y 1). La hoja de cobertura del 120 tendrá 450 filas (unas 2–3 horas del autor). El script compila.
- **Docs:** `docs/evaluacion-2/referencia.md` con el bloque en palabras sencillas; plan, CLAUDE.md, trazabilidad y punto 23 de la memoria. El autor cerró el 133 el 17-11-2026.
- **Pendiente:** que el autor cierre el 118; después, el 134 (PURE en inglés), con el coste estimado antes de lanzar y la decisión sobre un documento más de PURE.

## 26-11-2026, 11:01 (sesión, hito 27, paso 118: corrección de quién hizo la referencia)

- **Corrección, a petición del autor:** la entrada de las 10:12 y el commit del paso 118 decían que la referencia la había hecho el autor a mano. **No fue así:** la hizo Claude Code, en otra sesión a la que el autor pasó la guía paso a paso que Claude había escrito para él (solo los documentos, sin mirar salidas de los modelos). Esta sesión la comprobó después contra los documentos, con los cuatro retoques que aprobó el autor. La entrada anterior se deja como estaba; esta la corrige.
- **Decisión del autor (26-11-2026):** contarlo tal como fue y hacer una revisión exhaustiva propia, leyendo todo el proyecto de clínicas y revisando cada línea de la lista y de las dos tablas, con cada cambio anotado y su motivo. **Motivo:** con la IA se gana completitud y precisión al hacer la lista; con su revisión, el criterio humano sobre esa completitud.
- **Opinión de Claude:** la decisión es la correcta, y el motivo es defendible (anotación asistida por IA con verificación humana). En la memoria hay que contar también sus límites:
  - el tutor advirtió de que una referencia con IA da menos confianza;
  - documentos, trampas y lista son todos de Claude, aunque Claude no sea ninguno de los modelos evaluados;
  - existe el riesgo de anclaje.

  Y lo que los compensa: la revisión registrada, la lectura completa del autor, el PURE extra con requisitos escritos por personas (SPRAT, propuesto) y un posible segundo revisor. Recomendado: decírselo al tutor, que había entendido que la referencia se hacía a mano.
- **Qué hay que repetir:** nada. Los pasos 134 (en marcha), 135, 119 y 121 no usan la referencia; el 120 sí, y sus hojas se generan con la versión revisada. Condición: el autor termina la revisión antes de ver salidas de los modelos de clínicas.
- **Corregido** en `docs/evaluacion-2/referencia.md` (reescrito), `referencia-clinicas.md` (cabecera, notas y una sección «Revisión del autor» vacía), las líneas «Revisado por…» de `ejemplos/README.md`, README, plan (el 118 vuelve a `[ ]` hasta la revisión), CLAUDE.md, trazabilidad y los puntos 22 y 23 de la memoria (compila).

## 26-11-2026, 11:50 (sesión, hito 27, paso 134: PURE en inglés con Kimi)

- **Antes de lanzar:** Docker estaba parado por un reinicio del equipo, sin nada en marcha; arrancado con las imágenes congeladas (API `2eb89aab59a6`), sin reconstruir. Estimación presentada al autor: 3,0–4,5 $ sin mockup y 9–12,5 $ con él, de ellos 0,8–1,6 $ de Kimi, frente a 3,00 / 7,50 / 9,47 $ de Kimi en las ventanas de 5 horas, semana y mes. El autor aprobó el mockup y un documento extra de PURE.
- **Hecho por la API** (proyecto 52, «PURE · microcare (evaluación 2)», idioma `en`): el PDF se descargó de nuevo de Zenodo, con el SHA-256 comprobado. Una ronda, sugerencias, catálogo y backlog validados sin editar (solo las discrepancias marcadas como revisadas) y el mockup. Todo a la primera, sin reparaciones.
- **Sugerencias:** las 32 son suposiciones, así que «Aprobar todas» no aprueba ninguna (la API responde 400 con ese mensaje). Se aplicó la regla del paso 105: 11 propuestas tal cual (`ia`) y 21 decisiones del cliente (`ia-editada`), guardadas en `docs/evaluacion-2/pure/respuestas-decisiones-cliente.json`.
- **Cifras:** 76 minutos y 10,73 $ (13,91 $ a precio completo; Kimi 0,98 $; mockup 7,74 $ y 54 minutos, 31 pantallas). Preguntas 32 (A 33, B 25); catálogo 127 (A 159, B 135, 117 en las dos, 3 desviaciones); backlog 56 historias (A 49, B 47, 54 en las dos, 6 desviaciones), 157 criterios y 152 tareas. Acuerdo con los embeddings: 76, 96 y 95 %.
- **Frente a LUNA (paso 105):** mucha más coincidencia entre A y B. La unión del backlog ya no sigue la granularidad de B: 1 «junta-varias» frente a 14. El coste sube un 50 % a precio completo.
- **Vigilado (v0.14):** el árbitro del backlog, a la primera y sin compactar (comprobado en sus eventos por la API), con 44 turnos; no cita 101 de 258 criterios (39 %), como antes.
- **Mejoras confirmadas:** los textos de la plataforma ya salen en inglés (paso 140) y los requisitos empiezan en mayúscula.
- **Docs:** `docs/evaluacion-2/pure.md` y `pure/` (Word, PDF, Gherkin, CSV, mockup y respuestas); costes regenerados; plan, CLAUDE.md, trazabilidad, README y punto 24 de la memoria (compila).
- **Go tras el paso:** quedan 2,02 $ de Kimi en las 5 horas, 6,52 $ en la semana y 8,50 $ en el mes.
- **Pendiente:** que el autor cierre el 134; el 135 (antes, el autor lanza `metricas-externas.cs extraer`); SPRAT (preguntas y catálogo), con su coste antes de lanzar; la revisión de la referencia por el autor, antes del 120.

## 26-11-2026, 12:01 (sesión, hito 27: cierre del 134 y cómo seguir con la revisión del 118)

- **El autor cerró el 134** y confirmó SPRAT (`2004 - sprat.pdf`) como documento extra de PURE.
- **Aislamiento de la sesión que hizo el 118 (autor):** se abrió Claude Code en una carpeta nueva con solo `docs/` y `ejemplos/`, sin el resto del repositorio ni `data/`. Matiz de Claude: `docs/` incluye salidas de modelos de clínicas de pruebas anteriores (`docs/resultados-paso-116/salidas/`, `docs/calibracion-embeddings/`), así que el aislamiento no basta para afirmar que no vio ninguna. El registro de esa sesión dice qué ficheros leyó: Claude propone comprobarlo, con permiso del autor.
- **Opciones planteadas al autor para seguir con su revisión del 118 pendiente:** parar todo; seguir con todo menos el 120; o, la recomendada, hacer solo lo que no toca clínicas (135 y SPRAT) y parar antes del 119 hasta que termine la revisión. Pendiente su decisión.
- **Registro de la sesión del 118, comprobado** (con permiso del autor; `~/.claude/projects/…-Escritorio-evaluacion/`). Entre las 9:35 y las 9:57 hizo la lista y las tablas leyendo solo la plantilla, los 27 documentos de `ejemplos/` y `ejemplos/README.md`, sin abrir ninguna salida de modelos. A las 10:18, ya terminada, leyó para un resumen del proyecto `version.md`, `contenido-memoria.md` y partes del plan, y listó (sin abrirlos) los nombres de `resultados-paso-65/`, `resultados-paso-116/` y `evaluacion/`. Anotado en `docs/evaluacion-2/referencia.md`.
- **Decisión del autor: opción C.** Mientras el autor revisa el 118, solo se hace lo que no toca clínicas (135 y SPRAT), y el 119 se lanza el lunes 30-11, con la semana nueva de Go (7,50 $ de Kimi), si la revisión ha terminado. Si no, el autor decide entonces.
- **`metricas-externas.cs`:** opción `--carpeta`, para que el 135 escriba en `docs/evaluacion-2/metricas-externas/` sin pisar la evaluación 1. Sin ella hace lo de antes. Es un script de evaluación, no Concilia.

## 26-11-2026, 12:15 (sesión, hito 27, paso 135: métricas externas con Kimi)

- **Hecho:** el autor lanzó `extraer` con `--carpeta docs/evaluacion-2/metricas-externas`; Claude, `medir`, y revisó cada aviso con los criterios del paso 104 (la pasiva antes y después de «SHALL», separada con un script).
- **Script:** opción `--carpeta`, y el nombre corto de los modelos de OpenCode Go («Kimi», no «PRO»). No toca Concilia.
- **Requisitos EARS con defecto real** por cada 100: SOL 5,3, Kimi 8,7 y unión 5,0 (evaluación 1: 5,1, LUNA 9,6 y 7,0). Ningún aviso de sintaxis es real (comas en las condiciones). Dos palabras vagas reales, casos nuevos: «approximately» (SOL RNF-001, del documento) y «simple» (Kimi RNF-003).
- **Historias con dos acciones** por cada 100: SOL 10,2, Kimi 17,0 y unión 21,4 (evaluación 1: 6,0, 21,4 y 17,6). Comprobado con `/jobs/{id}/comparison`: las 12 de la unión juntan cada una una historia de A y una de B. En 7, el árbitro hereda una historia que ya era doble (6 de Kimi); en 5, la crea al fusionar. AQUSA acierta en 25 de 43 avisos (58 %).
- **Hallazgo:** Kimi no empieza «quiero» por un verbo (23 de 47 historias con «to» y 24 con «X to be…»), y con la plantilla inglesa del paso 140 su propuesta queda «I want to to…». El prompt solo pide quitar la palabra «quiero». El árbitro lo corrige en la unión. Mejora futura; no se cambia con la versión congelada.
- **Docs:** `docs/evaluacion-2/metricas-externas.md` y `metricas-externas/` (entradas, resultados, tablas); plan, CLAUDE.md, trazabilidad y punto 25 de la memoria (compila).

## 26-11-2026, 12:34 (sesión, hito 27: documento extra de PURE, SPRAT)

- **Elección (autor, como recomendaba Claude):** `2004 - sprat.pdf`, con 70 requisitos numerados escritos por sus autores y su prioridad. Elegido tras mirar los documentos de PURE de 8 a 45 páginas con `pdftotext` («shall» e ids). Microcare no sirve como referencia: cuenta sus módulos en prosa. La versión XML de PURE solo marca los requisitos en unos pocos documentos.
- **Hecho por la API** (proyecto 53, `en`, sistema «SPRAT»), con el protocolo del 134: 47 preguntas (1 sale de la documentación y se aprueba; 39 propuestas tal cual; 7 decisiones del cliente con la regla, en `docs/evaluacion-2/sprat/respuestas-decisiones-cliente.json`) y catálogo validado sin editar (13 discrepancias marcadas). Todo a la primera: 14 minutos y 1,81 $ (2,55 $ a precio completo; Kimi 0,55 $).
- **Catálogo:** 96 requisitos (A 97, B 93, 67 en las dos, solo A 22, solo B 7; 19 descartados). 16 «separa-iguales» en 13 requisitos. Acuerdo con los embeddings: 78 % (preguntas, 85 %).
- **Alcance:** la respuesta a P-001 (la regla: «sí» a lo que se propone confirmar) aplaza lo de prioridad 3, que son 45 de los 70 requisitos del documento. La cobertura se da frente a los 70, a los 25 de prioridad 1 y 2 y a los 45 de prioridad 3.
- **Referencia:** `docs/evaluacion-2/sprat/requisitos-sprat.md`, los 70 con atribución (CC BY 4.0), extraídos con `pdftotext` y emparejados con su id y su prioridad (comprobados a mano por muestreo).
- **Cobertura:** nuevo `scripts/evaluacion/sprat-cobertura.cs`. `hojas` toma las tres propuestas de `/jobs/{id}/comparison` (sin `data/`) y escribe `sprat/revision/cobertura.csv`: 210 filas, a ciegas y con los 3 más parecidos por embeddings. `calcular` escribe `sprat/cobertura.md`. La estimación automática (similitud ≥ 0,70) da entre el 12 y el 27 %, inútil por la diferencia de estilo entre EARS y el documento: la juzga el autor. Pendiente.
- **Go tras SPRAT:** quedan 1,48 $ de Kimi en las 5 horas, 5,98 $ en la semana (hasta el 30-11 a la 1:00) y 7,95 $ en el mes. El 119 (unos 5,1 $) cabe el lunes, con la semana nueva.

## 01-12-2026, 11:07 (sesión, hito 27: paso 118, revisión de la referencia por el autor)

- **Revisión del autor, del 30-11 al 01-12-2026,** en otra sesión de Claude Code con solo `docs/` y `ejemplos/`. El autor revisó línea a línea, con las citas de las fuentes que le daba Claude, y tomó todas las decisiones de criterio. El autor copió al repositorio `docs/evaluacion-2/referencia-clinicas.md` y `ejemplos/README.md`.
- **Resultado:** 89 funcionalidades de la iteración 1 (antes 82), de las que 83 cuentan en la cobertura. Las 6 fuera de alcance son F56, F67, F68, F69, F72 y F85; F37 (prescripción) deja de serlo, porque es de la fase 2 del proyecto.
  - **Criterio de agrupación:** se separa por canal, persona o momento (F06/F07, F24/F82, F26/F27, F52/F53, F59/F60 y F77/F78).
  - **Nueva:** F83. **Ampliada:** F08.
  - **Detalles con la decisión final:** F47, F08, F32 y F10.
  - **Tablas:** I2-1 e I2-2 se quedan en «N», e I2-3 recoge la tarifa de peluquería. Sin trampas nuevas.
- **G17:** la copia del escritorio había devuelto «No» (la versión de antes del 26-11). El autor confirma «—» (hueco). Trampas: 15 resueltas, 4 abiertas, 6 huecos y 1 fuera de alcance.
- **Textos (autor):**
  - **Cabecera de la lista:** el autor, como responsable, que la revisó y decidió el criterio, y la IA como ayuda para el borrador, sin faltar a la verdad. Sus notas, «Notas del autor (redactadas con ayuda de Claude)». Se vuelve a poner la regla de lo «fuera de alcance».
  - **Las dos líneas «Revisado por…» de `ejemplos/README.md`:** «Revisado por el autor, con ayuda de Claude Code, el 01-12-2026», con la fecha que pidió el autor.
  - **`docs/contenido-memoria.md`:** el autor no quiere cambiar su frase («la referencia es de una sola persona»).
- **Comprobado:** `un-solo-modelo.cs` lee 89 líneas (83 en la cobertura) y las tablas como corresponde. La hoja de cobertura del 120 tendrá 498 filas.
- **Docs:** `referencia.md` al día (la revisión del autor y las cifras); plan (118 `[x]`), CLAUDE.md, trazabilidad y punto 23 de la memoria (compila).
- **El 119 se lanzó a la vez** (autor: «lánzalo ya si no interfiere»), repartido en ventanas de 5 horas de Go, mientras el autor rellena la cobertura de SPRAT. No interfiere: son proyectos distintos y las hojas del 118 y de SPRAT ya están hechas.

## 01-12-2026, 12:31 (sesión, hito 27: la cobertura de SPRAT)

- **El autor rellenó a ciegas** las 210 filas de `docs/evaluacion-2/sprat/revision/cobertura.csv` (114 sí, 41 en parte y 55 no). `sprat-cobertura.cs calcular` escribe `sprat/cobertura.md`.
- **Prioridad 1 y 2 (25), lo que el cliente pidió:** SOL 78,0 %, Kimi 92,0 % y unión 84,0 %. Enteras: 17, 22 y 19. La unión pierde algo respecto al mejor de los dos en FR-RACAF 3, FR-RACAF 5, FR-UA 3 y FR-SSM 7. Ninguna recoge FR-RACAF 1.
- **Prioridad 3 (45), aplazada por P-001:** 47,8, 66,7 y 43,3 %. Comprobado con la comparación: el árbitro descartó 19 requisitos, todos de Kimi y de prioridad 3, citando P-001 en cada uno. Kimi los escribió igualmente; SOL casi siempre los dejó fuera. Frente a los 70: 58,6, 75,7 y 57,9 %.
- **La unión nunca cubre más que el mejor de A y B;** cubre menos en 20 requisitos (16 de prioridad 3). La estimación automática (similitud ≥ 0,70) da entre el 16 y el 27 %, inútil.
- **Límite:** se juzgó con los 3 elementos más parecidos de cada propuesta, así que las cifras absolutas pueden quedarse cortas, igual en las tres. Conviene comprobar FR-GSM 1 («add a new goal»), que no recoge ninguna.
- **Docs:** `docs/evaluacion-2/sprat.md`, plan, CLAUDE.md, trazabilidad y punto 26 de la memoria (compila).

## 02-12-2026, 12:36 (sesión, hito 27: SPRAT con los catálogos completos y el 119 tras la suspensión)

- **El 119 tras la suspensión del equipo.** El catálogo 3 se lanzó el 01-12 a las 16:33 y el equipo se suspendió justo después. Docker se quedó congelado con el trabajo dentro, y el catálogo siguió al despertar el equipo hacia las 12:00 del 02-12. El script de espera tenía un tope de 2 horas de reloj, así que se rindió y avisó de un fallo que no era. Se relanzó sin tope y sin repetir el catálogo (`p119_resto2.py`, fuera del repositorio).
- **Catálogo 3, válido a la primera.** El árbitro y B se detuvieron al compactar con la salida ya escrita, como en los catálogos 1 y 2, así que su consumo es estimado. Validado tal cual, con 8 discrepancias marcadas como revisadas. Backlog 1 lanzado a las 12:26.
- **SPRAT con los catálogos completos** (a petición del autor). Claude repasó con los tres catálogos enteros las 96 casillas que no eran «sí», con una regla: una casilla solo cambia si el elemento que la cubre no estaba entre los 3 que vio el autor.
  - Cambian 22 casillas, todas hacia arriba. Hay otras 4 en las que el elemento estaba a la vista y se quedan como las juzgó el autor.
  - Ejemplos: FR-GSM 1 («add a new goal») está en las tres propuestas; FR-RACAF 1, como los tipos y objetos de datos de RACAF; FR-RS 1 y 2, en la plantilla de requisitos de la unión.
  - Prioridad 1 y 2: SOL 94 %, Kimi 96 % y unión 96 %; a ciegas eran 78, 92 y 84 %. La unión ya no pierde nada respecto al mejor de A y B en lo que pidió el cliente.
  - Prioridad 3: 50,0, 73,3 y 53,3 %. Se mantiene lo de P-001.
  - **Cambio de conclusión:** las diferencias de la hoja eran sobre todo un efecto de enseñar solo los 3 más parecidos.
  - La comprobación no es a ciegas y no rebaja casillas generosas (FR-ADM 7). Está pendiente de que el autor confirme las 22 casillas, que están en `sprat/revision/comprobacion-catalogo-completo.csv`.
- **Docs:** `sprat.md`, plan, CLAUDE.md, trazabilidad y la memoria (nuevo párrafo en el punto 26).
- **13:15, decisión del autor:**
  - **Confirma las 22 casillas de SPRAT.** `sprat-cobertura.cs calcular` lee ahora `comprobacion-catalogo-completo.csv` y da en `sprat/cobertura.md` la cifra a ciegas y la de después de la comprobación (prioridad 1 y 2: 94, 96 y 96 %).
  - **Para el 120, las dos medidas (a y b):**
    - **(a)** las hojas enseñan los 5 elementos más parecidos, no 3 (`Shown = 5` en `un-solo-modelo.cs`);
    - **(b)** nueva orden `comprobar`, que escribe `comprobacion.csv` con las casillas que lo mostrado puede haber decidido mal: las «no» y «en parte», las trampas resueltas «no preguntadas» y lo fuera de alcance «no incluido». Claude pone el veredicto con las propuestas completas y los ids que lo deciden. `calcular` aplica solo los cambios cuyos elementos existen en la propuesta y no estaban entre los mostrados (si no, da un aviso), y añade la tabla «tras la comprobación».
  - **Probado** de principio a fin con «Clinicas Veterinarias v0.11» (`--sin-data`) en una carpeta temporal, que después se borró: 498 filas de cobertura con 5 elementos y 386 casillas que comprobar. De las cuatro casillas de prueba se aplicaron las 2 válidas; la que estaba a la vista y la del id que no existe se rechazaron con su aviso.
  - Son scripts de evaluación: no cambian la plataforma ni los prompts de la versión congelada.
- **La memoria** pasó de `memoria/tfg/` a dos copias, `memoria/tfg-v1/` y `memoria/tfg-v2/`, cambiadas a las 13:06. Las dos tienen el párrafo de la comprobación de SPRAT de las 12:36. Antes de tocarlas, Claude pregunta al autor cuál es la que se mantiene.
- **La memoria, en la v2 (autor, 02-12-2026):** se trabaja en `memoria/tfg-v2/`; `memoria/tfg-v1/` es la primera versión, congelada. Añadido a la v2 que el autor confirmó las 22 casillas de SPRAT y lo que cambia en las hojas del 120 (5 elementos y la comprobación en los dos sentidos). La ruta, actualizada en el plan y en CLAUDE.md. `docs/contenido-memoria.md` no se toca, por decisión del autor del 01-12.

## 03-12-2026, 08:50 (sesión, hito 27: paso 119 hecho)

- **El 02-12 a las 13:26 se lanzó el backlog 3 sin esperar a las 17:10.** Cabía en la ventana de 5 horas de Go: quedaban 1,64 $ de Kimi y la parte de B de un backlog cuesta unos 0,68 $. Terminó válido a las 13:47. El primer intento de lanzarlo falló en el script de Claude, antes de llegar a la API: no lanzó nada ni gastó.
- **Los 9 trabajos, válidos a la primera** (`repeticiones.cs` → `docs/evaluacion-2/repeticiones-tablas.md`; análisis en `repeticiones.md`). Dos reparaciones automáticas: `REF-FRAG` de B en el catálogo 2 y `CLAVE-DUP` del árbitro en el backlog 1.
- **Lo que se parecen las repeticiones** (par «parecido» o «mismo»):
  - preguntas: A 70 %, B 65 % y unión 73 %;
  - catálogo: 99 % en las tres (con par «mismo», 71, 74 y 70 %); la unión oscila entre 239 y 268 requisitos;
  - backlog: 90, 95 y 93 %.
- **Lo vigilado del paso 143:**
  - el árbitro de los 3 catálogos y el del backlog 2 se detuvieron al compactar con la salida escrita: van al límite del contexto;
  - historias que juntan varias: 7, 9 y 4 (3–9 %);
  - criterios sin citar: 182 de 442, 129 de 346 y 37 de 345 (11–41 %);
  - discrepancias del backlog: 10, 0 y 10, y ninguna en las preguntas ni en el catálogo.
- **Coste:** 16,14 $ para una empresa (18,95 $ a precio completo), de ello Kimi 4,73 $. Quedan de Go hasta el 11-12: 3,21 $ del mes y 2,76 $ de la semana.
- **Incidencia:** la duración del catálogo 3 no sirve (1.193 minutos de reloj por la suspensión); su árbitro tardó 16,8 minutos reales. No se repitió: la salida es válida y la entrada, la misma.
- **Cambio frente al plan:** las decisiones del cliente se respondieron con la regla del paso 105, la misma que en PURE y SPRAT, en lugar de «la primera opción», que no sirve cuando la sugerencia no da opciones.
- **Docs:** `repeticiones.md`, plan, CLAUDE.md, trazabilidad, costes y el punto 27 de la memoria v2 (compila).
- **Pendiente:** que el autor cierre el 119; después lanza `un-solo-modelo.cs extraer` para el 120.
- **El autor cierra el 119** el 03-12-2026. Empieza el 120: el autor lanza `un-solo-modelo.cs extraer "Clínicas eval" kimi`.
- **Paso 120, las hojas (03-12-2026).** El autor lanzó `extraer` con la primera repetición de cada fase de «Clínicas eval 1»: preguntas A 45, B 34 y unión 56; catálogo 265, 245 y 268; backlog 124, 97 y 131. `hojas kimi` escribió en `docs/evaluacion-2/revision/kimi/` las cinco hojas, con 5 elementos por fila: trampas-preguntas (57), trampas-catalogo (66), cobertura (498), muestra (90; ningún texto repetido entre propuestas) y discrepancias (39: 2 del catálogo y 37 del backlog). Las hojas vacías y `claves.json` van en un commit antes de que el autor las rellene.
- **Paso 120, quién juzga (decisión del autor, 03-12-2026).** Al ver que rellenar las hojas con 5 elementos por fila llevaría unas 7–9 h, el autor pidió que Claude resolviera lo obvio y le preguntara lo dudoso. Claude explicó que así casi toda la medida sería suya y no habría forma de comprobar su criterio, y propuso cuatro opciones. El autor eligió la recomendada:
  - Claude rellena todas las filas en `revision/kimi/claude/` leyendo solo las hojas, sin abrir `claves.json` ni `entradas.json` (comprobable en la transcripción);
  - el autor juzga a ciegas, sin ver lo de Claude, una muestra en `revision/kimi/autor/`: las 39 discrepancias, 15 filas de cada hoja de trampas, 30 de la muestra y 100 de la cobertura (`muestra-autor`, semilla 121);
  - `acuerdo` mide el acuerdo (porcentaje y kappa de Cohen) en `docs/evaluacion-2/acuerdo-kimi.md` y escribe las hojas finales con la respuesta del autor donde la hay;
  - si coinciden poco, el autor revisa más filas. En la memoria se cuenta como «juez IA validado con el acuerdo con el autor».
- **Paso 120, las hojas de Claude (03-12-2026).** Claude rellenó las 750 filas en `revision/kimi/claude/` leyendo solo las hojas, sin abrir `claves.json` ni `entradas.json`, y con los mismos criterios que se dieron al autor. Juzgó cada fila con los elementos mostrados; lo oculto se mira después, en `comprobar`.
  - Resultados: discrepancias, 12 «sí» y 27 «no»; trampas de preguntas, 11 sí, 2 en parte y 44 no; trampas del catálogo, 58 sí y 8 no; muestra, los 90 requisitos fieles, sin repetir y sin sobrar; cobertura, 314 sí, 139 en parte y 45 no.
  - Hubo un fallo de codificación: las respuestas pasadas por la entrada estándar se leyeron en cp1252. Se corrigió antes del commit y se comprobó que no queda ningún texto mal escrito.
  - Las hojas van en un commit antes de ver las del autor, para que conste que los dos juicios son independientes.

## 03-12-2026, 13:20 (sesión, hito 27: paso 120 hecho)

- **La muestra del autor, a ciegas:** las 39 discrepancias, 15 filas de cada hoja de trampas, 30 de la muestra y 100 de la cobertura, rellenadas archivo por archivo, con instrucciones de Claude para cada una. Formato comprobado sin revelar el acuerdo, para no influirle.
- **Acuerdo** (`acuerdo kimi` → `docs/evaluacion-2/acuerdo-kimi.md`):
  - discrepancias 95 % (kappa 0,87), trampas de preguntas 93 % (0,85), trampas del catálogo 93 % (0,84), muestra 90–100 % y cobertura 87 % (0,75);
  - el kappa de `fiel` es 0 con un 90 % de acuerdo: Claude marcó «sí» en las 30 filas, y sin variación el kappa no puede pasar de 0;
  - 20 diferencias, sin concentrarse en ninguna propuesta. En la cobertura, Claude fue más generoso en 7 y más estricto en 6. Los 3 «en parte» de la muestra que vio el autor eran de A y de B, así que el juicio de Claude acercaba los modelos solos a Concilia. En las hojas finales manda el autor.
- **Comprobación con las propuestas completas** (`comprobar kimi`): 244 casillas. Claude las juzgó con las propuestas completas de `entradas.json`.
  - **Primera revisión del autor** (`comprobacion-para-revisar.csv`): de acuerdo en 54 y en desacuerdo en 92. Fallo de la hoja de Claude: solo enseñaba los elementos nuevos y no los 5 ya juzgados, así que el autor juzgó cada elemento nuevo como si tuviera que cubrirlo todo. En 84 de las 92, lo que echaba en falta estaba entre los 5.
  - **Segunda revisión** (`comprobacion-segunda-revision.csv`), con los 5 y los nuevos y la respuesta de Claude a cada nota: de acuerdo en 91 de 92. Claude dio la razón al autor en 8: el nivel 5 en el backlog, cargos de la visita, huecos de solo recepción, resultados en la app y agenda sin conexión. En la que no (F13, backlog de B) se quedó la respuesta del autor.
  - **Resultado:** 140 cambios (96 de «en parte» a «sí», 34 de «no» a «sí» y 10 de «no» a «en parte»), en proporción parecida en A, B y la unión; ninguna trampa de preguntas cambia.
- **Resultados** (`calcular kimi` → `un-solo-modelo-kimi.md`; análisis en `un-solo-modelo.md`). SOL, Kimi y Concilia, del juicio a ciegas a tras la comprobación:
  - cobertura del catálogo: 78 → 95, 82 → 96 y 78 → 96 %;
  - cobertura del backlog: 74 → 90, 70 → 86 y 79 → 93 %;
  - precisión: 98, 97 y 100 %;
  - trampas del catálogo: 100 % las tres;
  - preguntas: abiertas 75, 100 y 100 % y resueltas de más 3, 0 y 7 %;
  - discrepancias reales: 0 de 2 en el catálogo y 10 de 37 en el backlog;
  - coste del flujo de clínicas: 1,10, 1,54 y 4,85 $; minutos: 9,2, 19,1 y 33,5.
- **Conclusión:** con dos modelos fuertes, Concilia queda al nivel del mejor, nunca es la peor y es algo más precisa, por unas 4,4 veces el coste. Con LUNA (evaluación 1, PURE), la unión empeoraba frente a SOL solo. La hipótesis fuerte no se confirma; queda «cuándo compensa y a qué coste», y el 121 dirá si lo que aporta viene de usar modelos distintos.
- **Conversación con el autor:** preguntó si el TFG pierde sentido. Claude respondió que no: es un resultado medido que reorienta las conclusiones hacia «cuándo sirve y cuánto cuesta», en la línea que pidió el ponente, y que conviene comentarlo con el ponente y la directora. También preguntó si un juez IA podía favorecer a alguna propuesta. Claude lo comprobó con `claves.json`, ya cerrada la parte a ciegas: no hay tendencia a favor de Concilia; si acaso, el juicio de Claude favorecía a los modelos solos en la precisión.
- **Cambio en el script:** el texto de «Tras la comprobación» de `un-solo-modelo.cs` dice que juzgaron Claude todas las filas y el autor una muestra, en lugar de «el autor juzgó cada fila».
- **Docs:** `un-solo-modelo.md`, `un-solo-modelo-kimi.md`, `acuerdo-kimi.md`, las hojas finales y las de revisión, plan, CLAUDE.md, trazabilidad y el punto 28 de la memoria v2.
- **Pendiente:** que el autor cierre el 120. Siguiente, el 121 (SOL ‖ SOL): el autor cambia `RUNNER_PROVIDER_B` y el modelo B en `.env` y reinicia la API; antes, actualizar las instrucciones del paso, que aún nombran a LUNA.
- **El autor cierra el 120** el 03-12-2026. Las instrucciones del 121 quedan al día en el plan: hay que cambiar `RUNNER_PROVIDER_B=LiteLlm` además de `RUNNER_MODEL_B`, porque dos papeles con el mismo modelo deben tener el mismo proveedor. El coste estimado baja a unos 5 $ por vuelta y 15 $ las tres, sin gastar Go.
- **Paso 121, decisiones del autor (03-12-2026, como recomendaba Claude):** Claude lanza las ejecuciones por la API, como en el 119: una vuelta, su coste y el visto bueno del autor para las otras dos. Las hojas, como en el 120, pero con una muestra a ciegas del autor de unas 100 filas, porque el juicio de Claude ya quedó validado.

## 09-12-2026, 12:45 (sesión, hito 27: paso 121, ejecuciones y hojas)

- **04-12: la API no arrancaba con SOL en B.** El contenedor seguía siendo el de antes porque `docker compose up -d` no veía cambios en `.env`; el autor dejó una sola línea de cada variable y lo recreó con `--force-recreate`. Desde entonces A y B se ejecutaron con `SS - GPT-6-SOL` por la pasarela (comprobado en los runs del primer trabajo).
- **Las 3 vueltas de SOL ‖ SOL (04-12, de 08:52 a 10:22, lanzadas por Claude por la API):** los 9 trabajos válidos a la primera, sin reparaciones (`docs/evaluacion-2/sol-sol/repeticiones-tablas.md`).
  - Estructura del 119, con un cambio de orden: los backlogs 2 y 3 se hicieron sobre el catálogo 1 validado, antes de los catálogos 2 y 3, para que los tres backlogs tengan la misma entrada.
  - Respuestas con la regla del paso 105: 45 decisiones del cliente (`sol-sol/respuestas-decisiones-cliente-1.json`) y 20 con la sugerencia.
  - Lo que se parecen las repeticiones (parecido o mismo): preguntas, A 69 %, B 67 % y unión 79 %; catálogo, 99, 98 y 98 %; backlog, 95, 91 y 95 %.
  - A y B coinciden mucho entre sí: en el catálogo 1, 252 de 284 requisitos están en las dos propuestas y solo 9 son únicamente de B.
  - Coste: 15,76* $ para una empresa (19,99 $ a precio completo), sin Go. El árbitro del backlog 1, detenido al compactar, se estima en 2,20* $; los de los backlogs 2 y 3, con dato real, costaron 0,57 y 0,65 $.
- **09-12: B vuelve a ser Kimi.** El autor vació las dos variables y recreó la API; el contenedor `web` estaba parado (salió con 255, probablemente al reiniciarse Docker) y Claude lo arrancó sin reconstruir nada, sin tareas en marcha.
- **Hojas de la tanda `sol-sol`:** el autor lanzó `extraer` (preguntas A 48, B 54 y unión 65; catálogo 276, 274 y 284; backlog 130, 117 y 141). `hojas sol-sol`: 57 filas de trampas de preguntas, 66 de trampas del catálogo, 498 de cobertura, 90 de la muestra y 31 discrepancias. `muestra-autor sol-sol` (muestra menor, decisión del autor): 31, 10, 10, 20 y 50 filas. `un-solo-modelo.cs` toma el tamaño de la muestra según la tanda (`JudgedSheets(batch)`) y pone el paso 121 en los títulos de la tanda `sol-sol`.
- **Siguiente:** Claude rellena las 742 filas en `revision/sol-sol/claude/` leyendo solo las hojas y las sube en un commit antes de ver la muestra del autor.
- **Paso 121, las hojas de Claude (09-12-2026).** Claude rellenó las 742 filas de `revision/sol-sol/claude/` leyendo solo las hojas, sin abrir `claves.json` ni `entradas.json`, con los criterios del 120 y la calibración que dejó la muestra del autor en el 120:
  - roles elegidos por el árbitro sin fuente y dos historias distintas juntas, «sí» en las discrepancias;
  - en la muestra, «en parte» cuando falta una parte de la fuente citada;
  - en la cobertura, el catálogo exige todas las partes nombradas y el backlog acepta la historia que es esa funcionalidad.

  Resultados: discrepancias, 6 sí y 25 no; trampas de preguntas, 11 sí, 1 en parte y 45 no; trampas del catálogo, 58 sí, 2 en parte y 6 no; muestra, 83 fieles y 7 en parte, sin repetidos ni sobrantes; cobertura, 281 sí, 175 en parte y 42 no. Van en un commit antes de ver la muestra del autor.

## 11-12-2026, 10:06 (sesión, hito 27: paso 121 hecho)

- **10-12: resumen para la tutoría.** A petición del autor, Claude preparó `docs/evaluacion-2/resumen-tutoria-10-12-2026.md` y su PDF (Edge sin ventana), con todo lo hecho en la evaluación, los resultados, las conclusiones, cómo se midió (sección añadida a petición del autor) y lo que queda. **Tutoría del 10-12:** el ponente da por buena la conclusión; sus indicaciones para la memoria se tratarán en otra sesión (autor: en esta, solo la evaluación).
- **Muestra a ciegas del autor (10-12):** 121 filas en `revision/sol-sol/autor/`: discrepancias 8 sí y 23 no; trampas de preguntas 4 sí, 2 en parte y 4 no; trampas del catálogo 6 sí, 3 en parte y 1 no; muestra 15 fieles y 5 en parte, sin repetidos ni sobrantes; 50 de cobertura.
- **Acuerdo** (`acuerdo-sol-sol.md`): discrepancias 87 % (kappa 0,63), trampas de preguntas 60 % (0,33), trampas del catálogo 80 % (0,58), fiel 75 % (0,17), repetido y sobra 100 %, cobertura 90 % (0,82). Más bajo que en el 120 salvo en la cobertura, con las mismas dos tendencias: Claude más generoso en la fidelidad (4 de las 20 diferencias: 1 de A, 1 de B y 2 de la unión) y más estricto en las trampas de preguntas (4). **Decisión del autor (10-12, como recomendaba Claude): no se recalifican las respuestas de Claude**, porque hacerlo solo en esta tanda rompería la comparación con el 120; se cuenta como límite.
- **Comprobación con las propuestas completas:** 270 casillas; Claude propuso 172 cambios con los ids que los deciden, y el script comprobó que cada id existe y no estaba entre los 5 mostrados (un error de Claude, RF-206 en F60, quitado). La hoja para el autor (`comprobacion-para-revisar.csv`) traía esta vez los 5 elementos ya juzgados junto a los nuevos.
- **Revisión del autor (11-12), las 172:** de acuerdo en 157. En 6 los nuevos no completan lo que faltaba y quedan «en parte» (F01 y F02 en el backlog de B y de la unión, F66 en el de A, F08 y F75 en el catálogo de B). En 9 (F54, F55 y F65 en el backlog de las tres propuestas) el autor pedía detalles que en el 120 no pidió a historias igual de generales de SOL ‖ Kimi. **Decisión del autor (11-12, como recomendaba Claude):** se aplica el criterio del backlog del 120, para medir igual las dos tandas; su nota queda en el motivo. Cambian 166 casillas (125 de «en parte» a «sí», 35 de «no» a «sí» y 6 de «no» a «en parte»).
- **Resultados (A, B y Concilia, tras la comprobación):** cobertura del catálogo 93, 95 y 96 %; del backlog 93, 87 y 94 %; precisión 97, 90 y 97 %; trampas del catálogo 95, 100 y 100 %; preguntas, abiertas 100, 75 y 100 % y resueltas de más 7, 7 y 13 %; discrepancias reales 1 de 9 en el catálogo y 7 de 22 en el backlog. Coste medio del flujo de clínicas de Concilia, 5,17* $ (SOL ‖ Kimi, 5,27* $); primera vuelta 6,33* $, inflada por el árbitro del backlog estimado.
- **Conclusión:** Concilia SOL ‖ SOL da lo mismo que SOL ‖ Kimi, al mismo coste. Las dos ejecuciones de SOL difieren entre sí tanto como SOL y Kimi en el 120, y el árbitro se queda con lo mejor de cada intento: lo que aporta Concilia viene de hacer dos intentos y fusionarlos, no del fabricante. Otro fabricante da independencia, que con 4 trampas abiertas no se puede medir.
- **Corrección de un dato dicho el 04-12:** A y B de SOL ‖ SOL no coinciden «mucho más» que SOL y Kimi en todo: en las preguntas sí (55 % frente a 41 %), pero en el catálogo no (89 % frente a 94 %) y en el backlog apenas (98 % frente a 95 %).
- **Docs:** `sol-sol.md`, `un-solo-modelo-sol-sol.md`, `acuerdo-sol-sol.md`, hojas finales, muestra del autor y hojas de la comprobación; plan, `CLAUDE.md` y trazabilidad; el resumen de la tutoría. La memoria no se toca en esta sesión (autor).
- **Pendiente:** que el autor cierre el 121. Siguiente, el 136 (sesgo del árbitro con Kimi como árbitro, con tope de consumo de Go; el ciclo mensual de Go se renueva el 11-12).
- **El autor cierra el 121** el 11-12-2026. **Paso 136, aprobado por el autor el mismo día con la estimación de Claude:** sobre la pregunta `98c7e811` y el catálogo `5356c2b1` de «Clínicas eval 1» (los del paso 120), 2 nuevos arbitrajes con SOL y 3 con Kimi por fase; unos 8–12,5 $ para una empresa (Kimi, unos 5–9 $ del límite de Go, entero tras renovarse el mes el 11-12). Un arbitraje de catálogo de Kimi por ventana de 5 horas (3 $); primero uno de preguntas con Kimi, para ver que funciona como árbitro.

## 11-12-2026, 10:55 (sesión, hito 27: paso 136 a medias)

- **Hechos 7 de los 10 arbitrajes nuevos,** lanzados por Claude por la API (`POST /jobs/{id}/rearbitrate`), todos válidos a la primera y sin reparaciones. Solo faltan los 3 de catálogo con Kimi de árbitro.
- **Preguntas** (origen `98c7e811`; A 45, B 34). Unión, de las dos, solo A y solo B:
  - SOL: original 56, 23, 22 y 11; `e2e1a641` 56, 23, 22 y 11; `30c1ca71` 57, 22, 23 y 12.
  - Kimi: `da783943` 55, 22, 21 y 12; `f1f1af1b` 55, 23, 21 y 11; `02025c8a` 56, 25, 20 y 11.
  - Lo que entra solo de B es igual con los dos árbitros (11–12): en las preguntas, Kimi no prefiere su propuesta.
- **Catálogo** (origen `5356c2b1`; A 265, B 245), con SOL: original 268, 251, 3 y 14; `16eae757` 255, 223, 14 y 18; `9b5af3bc` 243, 220, 10 y 13. Los dos nuevos se detuvieron al empezar a compactar, con la salida ya escrita y válida.
- **Coste:** Kimi, 1,29 $ (0,46, 0,47 y 0,36); SOL, unos 2,85* $ (0,34 y 0,36 las preguntas; 1,09* y 1,06* los catálogos).
- **Un fallo del script de lanzamiento, no de la plataforma:** tras el primer arbitraje se paró porque miraba un campo de estado que no existe; ahora mira `succeeded` del informe.
- **Aplazado al lunes 14-12-2026 (autor):** el primer catálogo con Kimi iba a las 15:20, en la siguiente ventana de 5 horas de Go, pero el equipo no estará disponible. Ese día la semana de Go ya se habrá renovado (14-12 a la 01:00): 7,50 $ de la semana y 3 $ por ventana. Uno por ventana; se mira el coste real del primero antes de lanzar el segundo.

## 11-12-2026, 12:28 (sesión, memoria: v2 y v3, sin código)

- **02-12: correcciones del ponente a la primera versión.** El título y la propuesta hablan de evaluar el uso de los LLM; la plataforma es el instrumento, no el protagonista. La primera versión queda congelada en `memoria/tfg-v1/`.
- **03-12: la v2** (`memoria/tfg-v2/`) reorienta la memoria hacia esa evaluación, cuenta la empresa y el equipo con lo que dio el autor y quita las prácticas. Enviada al ponente.
- **Tutoría del 10-12, indicaciones para la memoria (contadas por el autor el 11-12):**
  - 5 capítulos: Introducción, Especificación del sistema, Construcción del sistema, Validación de la solución y Conclusiones. Sustituye a la estructura de 3 capítulos del 22-10;
  - «Concilia» fuera de todo el documento, anexos incluidos; como mucho, una frase en el trabajo futuro;
  - en la validación, contar las dos evaluaciones y comentar los resultados, con el método sin detalle exhaustivo;
  - un anexo con los requisitos y otro que explique los proyectos de prueba;
  - la extensión, la portada y el resumen, bien por ahora.
- **La v3** (`memoria/tfg-v3/`), con la lista de cambios confirmada antes por el autor:
  - los capítulos 2 y 3 llevan el texto de las secciones 2.1 y 2.2 de la v2 casi sin cambios; el 4 se escribe tras los pasos 136 y 137, y SOL ‖ SOL tendrá su propia sección;
  - anexo nuevo con 88 requisitos (58 RF, 8 RI, 12 RNF, 5 RA y 5 RT) en EARS y MASTeR, recopilados a partir de lo construido, y así lo dice el anexo. Los redactó Claude; falta la revisión del autor;
  - anexo «Proyectos de prueba», con clínicas, Microcare y SPRAT;
  - en el anexo de entregables, la exportación a GitHub al día con el paso 142;
  - quedan como excepción la dirección del repositorio y las órdenes que usan su nombre (autor).
- **Incidencia encontrada al escribir los requisitos:** el capítulo de construcción dice que las discrepancias no impiden validar, pero en el código una discrepancia sin revisar sí lo impide (`CatalogDraft.cs` y `BacklogDraft.cs`). El error ya estaba en la v2. No se ha corregido: es del punto 2, y el autor pidió que se le avise antes.
- **Cifras:** 112 páginas con anexos; 11.204 palabras de texto corrido, sin la validación.
- **Pendiente:** que el autor compare la v3 con la v2, decida sobre esa frase y revise el anexo de requisitos antes de enviarla al ponente.

## 11-12-2026, 12:53 (sesión, memoria v3: diagramas y capturas, sin código)

- **La frase de la sección 3.3, corregida** (aprobada por el autor): una discrepancia sin revisar sí impide validar.
- **Los cuatro diagramas y las siete capturas de la web, revisados contra el código y la web en marcha** (petición del autor). Desde la versión congelada no ha cambiado nada en `src/`, y en la web solo las dependencias. Despliegue, secuencia y capturas coinciden con lo actual. Dos correcciones:
  - estados: la condición de validar dice también «discrepancias»;
  - alto nivel: la leyenda decía «Modo completo (como hasta ahora)»; ahora, «Modo completo».
- **Pendiente de decidir por el autor, sin tocar:**
  - el texto y el diagrama dicen que en el modo completo los modelos reciben toda la documentación, pero el backlog parte del catálogo validado y las respuestas, y al actualizar, del impacto y las historias afectadas;
  - las capturas del informe, la comparación y las consolas son de un catálogo del 12-11 con los prompts v0.12, no de la versión evaluada (v0.14, con el mismo prompt de catálogo).
- **Incidencia:** al buscar la fecha de la imagen de la web, Claude usó `docker inspect` con solo el campo de la fecha, pese a que las reglas lo prohíben. No mostró ninguna variable de entorno.
- **Decidido por el autor el mismo día:** se añade a la sección 2.2 y al diagrama de alto nivel que el backlog parte del catálogo validado y de las respuestas, no de la documentación. Queda pendiente solo lo de las tres capturas.
- **El autor revisa el anexo A** (los 88 requisitos del prototipo) y lo da por bueno. La versión para el ponente es `memoria/tfg-v3/memoria-v3.pdf`, con el correo ya redactado.

## 11-12-2026, 13:19 (sesión, la v3 enviada al ponente)

- **El autor envía la v3 al ponente** el 11-12-2026 (`memoria/tfg-v3/memoria-v3.pdf`), que sustituye a la v2. El correo cuenta los cambios, dice que el capítulo 4 sigue pendiente y le pide que revise sobre todo los capítulos 1, 2 y 3.
- **En el mismo correo, una propuesta del autor sobre los duplicados del backlog,** a partir de una idea hablada en la tutoría del 10-12: que el árbitro, al terminar de unir los dos backlogs, revise otra vez en busca de duplicados. El autor la ve útil, pero en una ejecución aparte y no en el mismo prompt:
  - **qué pasa hoy:** no hay historias repetidas, sino criterios de aceptación repetidos dentro de una misma historia, en más o menos una de cada tres (primera revisión de 80 historias de cinco backlogs). No falta información, pero el backlog es más largo;
  - **en el catálogo, no:** en las muestras de la evaluación no apareció ningún requisito repetido;
  - **por qué aparte:** el árbitro va al límite del contexto (3 de 7 backlogs se detuvieron por eso justo después de escribir), trabaja con un resumen de los criterios y, si revisa y corrige a la vez, no se puede comparar el antes y el después;
  - **cómo:** la segunda ejecución recibe solo el backlog unido, con el texto completo de los criterios, y devuelve los que sobran, cuál los cubre y por qué. Antes de quitarlos, la plataforma comprueba que no se pierde ningún dato numérico y que ninguna historia se queda sin criterios;
  - **cuándo:** después del paso 136, para no cambiar la versión que se está evaluando; uno o dos días de trabajo;
  - **sin repetir la evaluación:** la memoria diría que los resultados son de la versión anterior y que esto es una mejora posterior, con una comprobación pequeña sobre los backlogs que ya hay.
- **Cambio de criterio si se acepta:** el 24-11-2026 los criterios repetidos quedaron como trabajo futuro, fuera del TFG.
- **Las cifras de esa primera revisión** (80 historias, una de cada tres, 3 de 7) vienen del correo: no hay todavía un documento en el repositorio que las recoja.
- **Pendiente:** la respuesta del ponente, sobre los capítulos 1 a 3 y sobre la propuesta. No se empieza nada hasta tenerla.
- **Guardado el análisis de los criterios repetidos** en `docs/evaluacion-2/criterios-repetidos.md`: lo hizo Claude el mismo día en otra sesión, y sus cifras solo estaban allí y en el correo. 26 de 80 historias con más de un criterio tienen alguno repetido; es la lectura de Claude, sin revisar por el autor. También descarta la solución anterior, los embeddings.
- **Decisión del autor:** queda todo a la espera de la respuesta del ponente o del final de la evaluación.

## 11-12-2026, 13:58 (sesión, el CI de GitHub en rojo)

- **Qué pasaba:** el trabajo `api` del CI fallaba en los 10 tests de `GitHubScriptTests`. Los 7 envíos a GitHub desde el 13-11 (el primero con el código del paso 142) terminaron en rojo, siempre solo por estos tests (6 el primer día, 10 desde el 17-11).
- **Causa, del test y no de la plataforma:** el test escribe un `gh` falso y lo pone el primero en el PATH, pero sin permiso de ejecución. En Windows no importa; en Linux, bash se lo salta y ejecuta el `gh` real que trae el servidor de GitHub, que pide un token y para el script. No llegó a crear nada en GitHub.
- **Arreglo:** el test da permiso de ejecución al `gh` falso cuando no está en Windows.
- **Comprobado en un Linux con otro `gh` en el PATH, como en el CI** (contenedor aparte, con la imagen del SDK de .NET 10): sin el arreglo fallan los mismos 10; con él, la suite completa pasa, 1.087 tests y 6 saltados (los del modelo de embeddings). En Windows, los 10 pasan.
- **La versión congelada no cambia:** solo se toca un fichero de `tests/`; ni `src/` ni los prompts, así que la etiqueta `evaluacion-2` y los resultados siguen valiendo.
- **Corrige lo dicho en el paso 133:** allí se arreglaron estos 10 tests para PowerShell, pero en el CI seguían fallando.
- **En verde en GitHub el mismo día,** con el commit `31555f3` subido a petición del autor: los tres trabajos del CI, sin errores. El aviso de Node.js 20 de las acciones del CI no es un error; no se toca.
