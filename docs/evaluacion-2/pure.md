# Paso 134: el flujo completo con el documento de PURE, con Kimi de modelo B

Repite el paso 105 (`docs/evaluacion/pure.md`) con el mismo documento y el mismo protocolo, pero con Kimi K3.1 Pro de modelo B en lugar de LUNA. Lo ejecutó Claude por la API el 26-11-2026, a petición del autor, con la versión congelada `evaluacion-2` (`docs/evaluacion-2/version.md`):
- **Modelo A, árbitro, sugerencias y mockup:** `SS - GPT-6-SOL`, por la pasarela.
- **Modelo B:** `kimi-k3.1-pro`, por OpenCode Go.
- **Prompts:** v0.14.

El autor aprobó el coste antes de lanzarlo, con el mockup incluido.

## El documento

El mismo que en el paso 105:
- **Fuente:** el dataset PURE 2.0 (Ferrari, Spagnolo y Gnesi, RE 2017; Zenodo 7118517, CC BY 4.0).
- **Documento:** `req/2005 - microcare.pdf`, la especificación del *Voucher Management System* de Microcare. Tiene 33 páginas y unos 12.300 tokens, en inglés.
- **Integridad:** se descargó de nuevo del registro de Zenodo y su SHA-256 coincide: `116bea5470a773e4b5917e2e27b06a8df8c7e8da9f336752b4423b09c36471f0`.
- **Copia:** no se guarda en el repositorio, por las mismas razones que en el paso 105.

## Qué se hizo

Proyecto «PURE · microcare (evaluación 2)» (proyecto 52), con el idioma en inglés (`en`) y el sistema «the Voucher Management System». Se subió el PDF, se cerró la documentación y se recorrió el flujo sin editar nada:

1. **Una ronda de preguntas:** 32 preguntas.
2. **Sugerencias de las 32.** «Aprobar todas las sugerencias» no aprobó ninguna, porque las 32 son suposiciones de la IA y ninguna sale de la documentación. La plataforma se comportó como debe: solo aprueba las que salen del documento. En el paso 105 salía 1 de 40.
3. **Las 32, con la regla del paso 105:**
   - **11 propuestas** («We propose…»), guardadas tal cual (origen `ia`);
   - **21 decisiones del cliente** («To be decided by the client:»), con origen `ia-editada`. La regla:
     - en cada elección entre opciones, la primera;
     - un «whether X» sin alternativa, «sí»;
     - lo que solo el cliente puede aportar, «still to be decided by the client»;
     - lo que la sugerencia propone además, se mantiene.

     Las 21 respuestas están en `pure/respuestas-decisiones-cliente.json`, para repetirlo igual.
4. **El catálogo, validado sin editar.** Solo se marcaron como revisadas sus 3 discrepancias, que la plataforma exige revisar antes de validar.
5. **El backlog, validado igual,** con sus 6 discrepancias marcadas como revisadas.
6. **El mockup,** sin referencia de estilo.

El informe confirma que no se editó nada: 127 requisitos y 56 historias conservados, ninguno modificado, añadido ni borrado.

## Resultados

Todo salió a la primera: ninguna reparación ni ejecución fallida o detenida, y todas las ejecuciones con su dato de consumo (ninguna estimada).

| Fase | Minutos | Tokens de entrada | Tokens de salida | Coste | De ello, Kimi | A | B | Unión | De ambas | Solo A | Solo B | Discrepancias |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Preguntas | 4,8 | 219.891 | 35.330 | 0,53 $ | 0,16 $ | 33 | 25 | 32 | 24 | 7 | 1 | 0 (7 desviaciones) |
| Sugerencias | 1,6 | 64.753 | 9.895 | 0,16 $ | — | — | — | 32 | — | — | — | — |
| Catálogo | 6,4 | 409.905 | 72.886 | 1,08 $ | 0,36 $ | 159 | 135 | 127 | 117 | 3 | 7 | 3 desviaciones; 4 descartados |
| Backlog | 9,2 | 497.392 | 82.113 | 1,22 $ | 0,45 $ | 49 | 47 | 56 | 54 | 0 | 2 | 6 desviaciones |
| Mockup | 54,0 | 1.993.974 | 553.530 | 7,74 $ | — | — | — | 31 pantallas | — | — | — | — |
| **Total** | **76** | **3.185.915** | **753.754** | **10,73 $** | **0,98 $** | | | | | | | |

**Cómo se calcula el coste:** son los precios de `scripts/evaluacion/precios.json`, con la entrada leída de la caché a su precio (detalle en `docs/costes/consumo.md`). A precio completo serían 13,91 $. Kimi se pagó con la suscripción Go: los 0,98 $ son su precio de lista, que es lo que pagaría una empresa por uso y lo que gasta del límite de Go.

**Desviaciones del árbitro frente al emparejamiento por embeddings:**
- **Preguntas:** 7 «junta-distintos». En las preguntas solo se cuentan.
- **Catálogo:** 2 «separa-iguales» y 1 «junta-distintos». Son las 3 discrepancias.
- **Backlog:** 5 «junta-distintos» y 1 «junta-varias». Son las 6 discrepancias.

**Acuerdo del árbitro con los embeddings:** 76 % en las preguntas, 96 % en el catálogo y 95 % en el backlog.

**El catálogo:**
- 127 requisitos: 114 `RF`, 9 `RNF`, 2 `RI` y 2 `RT`;
- 119 en EARS y 8 en MASTeR; 126 *shall* y 1 *should*;
- citan 154 fragmentos distintos;
- 41 llevan la marca «Suposición de la IA» (citan alguna de las 11 propuestas aceptadas tal cual), y 38 tienen `[TBD]` donde el cliente no ha decidido.

**El backlog:**
- 9 épicas, 56 historias, 157 criterios de aceptación y 152 tareas;
- cubre los 127 requisitos.

**El mockup:**
- 31 pantallas en inglés, en un `.html` de 1,07 MB que no carga nada de fuera;
- empieza en el inicio de sesión con los usuarios de prueba a la vista;
- 32 ejecuciones: el diseño y una por pantalla, sin correcciones;
- la plataforma avisa de que son 31 pantallas, cada una con su tiempo y su coste, por si alguna se puede juntar.

## Frente a la evaluación 1 (B = LUNA, paso 105)

| | Evaluación 1 (LUNA) | Evaluación 2 (Kimi) |
| --- | --- | --- |
| Preguntas: A / B / unión | 37 / 23 / 40 | 33 / 25 / 32 |
| Preguntas: solo A / solo B | 17 / 3 | 7 / 1 |
| Catálogo: A / B / unión | 142 / 115 / 122 | 159 / 135 / 127 |
| Catálogo: en las dos / solo A / solo B | 98 / 17 / 7 | 117 / 3 / 7 |
| Catálogo: discrepancias | 7 | 3 |
| Backlog: A / B / unión (historias) | 50 / 28 / 34 | 49 / 47 / 56 |
| Backlog: en las dos / solo A / solo B | 27 / 6 / 1 | 54 / 0 / 2 |
| Backlog: criterios y tareas | 102 y 76 | 157 y 152 |
| Requisitos con `[TBD]` | 24 | 38 |
| Mockup | 21 pantallas, 22 ejecuciones | 31 pantallas, 32 ejecuciones |
| Minutos, sin mockup / con mockup | 21 / 46 | 22 / 76 |
| Coste a precio completo, sin mockup / con mockup | 2,50 $ / 9,29 $ | 4,39 $ / 13,91 $ |
| Coste con la caché a su precio, sin mockup / con mockup | — | 2,99 $ / 10,73 $ |

**Sobre la tabla:**
- **El coste comparable es el de precio completo,** porque las ejecuciones de la evaluación 1 no guardaban los tokens leídos de la caché (se guardan desde el paso 128).
- **Por qué sube el coste:** B pasa de un modelo de 0,10/0,50 $ por millón a uno de 2/10 $, y el árbitro del backlog de la v0.14 trabaja más. Consulta criterios y requisitos por partes: 44 turnos y 337.000 tokens de entrada acumulados, frente a 100.000 en la evaluación 1.
- **Por qué sube el mockup:** tiene 10 pantallas más, porque sale de un backlog más grande.

**Qué cambia al pasar de LUNA a Kimi:**
- **Las dos propuestas coinciden mucho más.** En el catálogo, 117 de 127 requisitos de la unión están en las dos propuestas, frente a 98 de 122, y solo quedan 3 de SOL sin pareja, frente a 17. En el backlog, 54 de 56 historias están en las dos, frente a 27 de 34. Las preguntas que solo aportaba SOL pasan de 17 a 7.
- **El árbitro ya no adopta la granularidad del modelo débil.** En la evaluación 1, la unión del backlog tenía 34 historias porque seguía las 28 de LUNA, y 14 historias juntaban 2 o 3 de A. Ahora A y B proponen casi lo mismo (49 y 47), y la unión tiene 56. Solo 1 historia junta varias de una misma propuesta.
- **Menos discrepancias que revisar:** 3 en el catálogo y 6 en el backlog, frente a 7 y 7.

## Lo que se vigila desde el paso 143 (v0.14)

- **El árbitro del backlog y el contexto:** terminó a la primera, sin compactar, con 44 turnos. Necesita muchos turnos porque consulta criterios y requisitos por partes. Con 127 requisitos no hubo problema; con clínicas se mide en el paso 119.
- **Criterios sin citar:** el árbitro no cita 101 de los 258 criterios (39 %) y 87 de las 239 tareas de las historias que une. Según el aviso, pueden estar repetidos o combinados, o perdidos. En la evaluación 1 fueron 74 de 176 (42 %), y en el paso 143, 175 de 467 (37 %). Es lo mismo de siempre: el paso 120 mide si se pierde algo.
- **Criterios repetidos de A y B en la unión:** no se pueden contar sin leer el backlog. Se miran en el paso 120.
- **Historias que juntan varias de una misma propuesta:** 1 de 56 («junta-varias»), frente a 14 de 34 en la evaluación 1.

## Qué fue bien

- **El flujo entero funciona en inglés a la primera con Kimi,** como con LUNA: preguntas, sugerencias, catálogo, backlog y mockup, sin reparaciones.
- **Kimi propone en todas las fases** (25 preguntas, 135 requisitos y 47 historias) y es rápido con este documento: 2,2 minutos en las preguntas, 3,2 en el catálogo y 4,2 en el backlog.
- **Los textos de la plataforma ya salen en inglés** (paso 140). La evaluación 1 encontró que seguían en español; ahora van en inglés Word y PDF, Gherkin, la narrativa de las historias («As authorized user, I want to…, so that I can…») y las tareas («Task T-001»).
- **Los requisitos empiezan en mayúscula** («The Voucher Management System SHALL…»). En la evaluación 1 empezaban en minúscula.
- **Lo que el cliente no ha decidido no se inventa:** llega al catálogo como `[TBD]` (38 requisitos).

## Qué fue mal o hay que mirar

- **Todas las sugerencias son suposiciones,** como en la evaluación 1. El documento no dice formatos de códigos, reglas de pago ni permisos, y por eso las preguntas los piden. El catálogo descansa en respuestas de la IA: 41 requisitos con suposición y 38 con `[TBD]`. Con un cliente de verdad, esas 32 respuestas serían suyas.
- **La regla de la «primera opción»** sigue necesitando concreción: 21 de las 32 eran decisiones del cliente, y varias combinaban una elección con una propuesta.
- **El coste sube un 50 %** a precio completo, como se explica arriba. El mockup sigue siendo lo más caro: el 72 % del total.
- **El mockup tarda más:** 54 minutos, frente a 25. Las pantallas son una ejecución cada una, de tres en tres.

## Archivos

En `docs/evaluacion-2/pure/`:

| Fichero | Qué es |
| --- | --- |
| `catalog.docx` y `catalog.pdf` | El catálogo validado |
| `backlog-gherkin.zip` | El backlog validado, con un `.feature` por épica |
| `mockup.html` | El mockup |
| `informe-proyecto.csv` | El informe de cada trabajo del proyecto |
| `respuestas-decisiones-cliente.json` | Las 21 respuestas a las decisiones del cliente |

## En palabras sencillas

Se repitió con el nuevo modelo B la prueba con un documento público, de una empresa real de 2005: de principio a fin en inglés, sin tocar nada a mano. Todo salió a la primera.

**Qué demuestra:** que el cambio de LUNA a Kimi se nota donde importa. Las dos propuestas coinciden mucho más en lo que dice el documento, el árbitro tiene menos dudas que resolver y la unión ya no se ajusta a la propuesta más pobre. El precio es que la prueba entera cuesta algo más, unos 11 dólares en lugar de 9, y sobre todo por el mockup, que sale más grande. Kimi, en concreto, costó menos de un dólar.
