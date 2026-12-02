# Documento extra de PURE: SPRAT, con requisitos escritos por personas

Lo añadió el autor el 26-11-2026, como recomendaba Claude, tras proponérselo al tutor («podría valer»). El proyecto de clínicas es ficticio y su referencia la preparó una IA (paso 118). Este documento público trae sus propios requisitos numerados, escritos por sus autores, y permite medir la cobertura del catálogo frente a una referencia que no ha hecho ni el autor ni una IA.

Lo ejecutó Claude por la API el 26-11-2026 con la versión congelada `evaluacion-2`:
- **Modelo A, árbitro y sugerencias:** `SS - GPT-6-SOL`, por la pasarela.
- **Modelo B:** `kimi-k3.1-pro`, por OpenCode Go.
- **Prompts:** v0.14.
- **Alcance:** solo preguntas y catálogo, que es lo que mide la referencia.

## El documento

- **Fuente:** el dataset PURE 2.0 (Ferrari, Spagnolo y Gnesi, RE 2017; Zenodo 7118517, CC BY 4.0).
- **Documento:** `req/2004 - sprat.pdf`, la especificación de *SPRAT (Security and Privacy Requirements Analysis Tool)*. Sus autores son N. Jain, A. I. Antón, Q. He, W. Stufflebeam y J. Frink (North Carolina State University, 2004).
  - Tiene 33 páginas, unos 14.100 tokens, en inglés.
  - SHA-256: `6a5f54ed6401cb947abf9af27c781786a86c55768c3edb51e0d9e74d27bf2beb`.
- **Por qué este:** de los documentos de PURE de 10 a 40 páginas, en un formato que admite Concilia, es una aplicación con varios usuarios (administrador, jefe de proyecto, analista e invitado) y trae **70 requisitos con id** («FR-GSM 1 Requirement Definition: The system shall allow analysts to add a new goal»), cada uno con su prioridad.
  - **Descartados:** DigitalHome, que es domótica y numera por apartados; Library, que solo cubre la administración del sistema; y Microcare, que cuenta sus módulos en prosa, sin requisitos numerados.
- **Copia:** no se guarda en el repositorio, como Microcare. Sí se guardan los 70 requisitos, con su atribución, en `sprat/requisitos-sprat.md`: es lo que permite la licencia CC BY 4.0 del dataset.

## Qué se hizo

Proyecto «PURE · sprat (evaluación 2)» (proyecto 53), con el idioma en inglés y el sistema «SPRAT». Se siguió el mismo protocolo que en el paso 134:

1. **Una ronda de preguntas:** 47 preguntas.
2. **Sugerencias de las 47.** «Aprobar todas» aprobó 1, la única que sale de la documentación (P-042).
3. **Las otras 46, con la regla del paso 105:**
   - 39 propuestas, guardadas tal cual (origen `ia`);
   - 7 decisiones del cliente, con origen `ia-editada`. Están en `sprat/respuestas-decisiones-cliente.json`.
4. **El catálogo, validado sin editar.** Solo se marcaron como revisadas sus 13 discrepancias.

**El alcance que fija una respuesta.** La pregunta P-001 preguntaba qué módulos y prioridades entran en esta versión. La sugerencia proponía entregar lo de prioridad 1 y 2 y aplazar casi todo lo de prioridad 3, salvo lo de GSM, ADM y RS que haga falta como base. Con la regla («sí» a lo que se propone confirmar), eso pasó a ser la decisión del cliente. Es importante para la cobertura: 45 de los 70 requisitos del documento son de prioridad 3, que el propio documento llama «deseable, no necesario». Por eso la cobertura se da frente a los 70 y frente a los 25 de prioridad 1 y 2.

## Resultados

Todo salió a la primera: ninguna reparación ni ejecución fallida, y todas con su dato de consumo.

| Fase | Minutos | Tokens de entrada | Tokens de salida | Coste | De ello, Kimi | A | B | Unión | De ambas | Solo A | Solo B | Desviaciones |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Preguntas | 5,4 | 244.121 | 42.085 | 0,64 $ | 0,22 $ | 41 | 30 | 47 | 23 | 18 | 6 | 3 «junta-distintos» |
| Sugerencias | 2,9 | 76.171 | 16.629 | 0,24 $ | — | — | — | 47 | — | — | — | — |
| Catálogo | 6,0 | 378.088 | 56.224 | 0,93 $ | 0,32 $ | 97 | 93 | 96 | 67 | 22 | 7 | 16 «separa-iguales», en 13 requisitos; 19 descartados |
| **Total** | **14,3** | **698.380** | **114.938** | **1,81 $** | **0,55 $** | | | | | | | |

**Sobre las cifras:**
- **Coste:** es para una empresa que pagase por uso, con la caché a su precio. A precio completo serían 2,55 $. Kimi se pagó con la suscripción Go. Detalle en `docs/costes/consumo.md`.
- **Acuerdo del árbitro con los embeddings:** 85 % en las preguntas y 78 % en el catálogo, menos que en Microcare (96 %).
- **Las 16 desviaciones del catálogo** son todas «separa-iguales»: el árbitro dejó separados pares que los embeddings dan por «lo mismo». Además descartó 19 requisitos.

**El catálogo:**
- 96 requisitos: 84 `RF`, 9 `RNF`, 2 `RI` y 1 `RA`;
- 90 en EARS y 6 en MASTeR, todos *shall*;
- 39 llevan la marca «Suposición de la IA» y 7 tienen `[TBD]`;
- se guardan el Word, el PDF y el informe del proyecto en `sprat/`.

## La cobertura frente a los requisitos del documento

**Cómo se midió.** El autor la juzgó a ciegas el 01-12-2026 en `sprat/revision/cobertura.csv`: 210 filas, cada requisito del documento frente a cada propuesta (A, B y la unión), en orden aleatorio y sin saber de quién es. En cada fila iban los 3 elementos más parecidos de esa propuesta por embeddings, y el autor marcó «cubierta» como *sí*, *en parte* o *no*. Cobertura = (sí + ½·en parte) / requisitos. La calcula `scripts/evaluacion/sprat-cobertura.cs calcular` (`sprat/cobertura.md`).

| | SOL (A) | Kimi (B) | Unión |
| --- | --- | --- | --- |
| **Prioridad 1 y 2 (25), lo que el cliente pidió para esta versión** | 78,0 % | **92,0 %** | 84,0 % |
| Prioridad 3 (45), lo que P-001 deja para más adelante | 47,8 % | 66,7 % | 43,3 % |
| Los 70 | 58,6 % | 75,7 % | 57,9 % |
| *Estimación automática (similitud ≥ 0,70), los 70* | *22,9 %* | *27,1 %* | *15,7 %* |

**Qué se ve en el juicio a ciegas** (la comprobación con los catálogos completos, más abajo, cambia la primera conclusión):
- **En lo que se pidió para esta versión, la unión mejora a SOL, pero no llega a Kimi:**
  - en las 25 de prioridad 1 y 2, Kimi recoge 22 enteras, la unión 19 y SOL 17;
  - la unión pierde algo respecto al mejor de los dos en 4: FR-RACAF 3, FR-RACAF 5 y FR-UA 3, que se quedan en «en parte», y FR-SSM 7, que se queda en «no»;
  - ninguna propuesta recoge FR-RACAF 1 («add new objects (names, types and other attributes)»).
- **En lo de prioridad 3, la unión cubre menos porque aplica la decisión del cliente:**
  - la respuesta a P-001 aplaza ese trabajo, salvo lo que haga falta como base;
  - Kimi escribió esos requisitos igualmente; SOL casi siempre los dejó fuera;
  - el árbitro descartó 19 requisitos, todos de Kimi y de prioridad 3, y en cada uno explica que P-001 los aplaza (por ejemplo: «Renombrar dominios es trabajo ADM de prioridad 3 no imprescindible para la gestión documental de esta entrega; P-001 lo difiere»).

  Frente a los 70, la unión sale por debajo de SOL y de Kimi, pero no por perder información: hace lo que el cliente decidió. Por eso la cifra que cuenta es la de prioridad 1 y 2.
- **La unión nunca cubre más que el mejor de A y B** en ningún requisito. Cubre menos en 20: 16 son de prioridad 3, aplazados, y 4 de prioridad 1 y 2.
- **La estimación automática no sirve:** se queda entre el 16 y el 27 %, frente al 58–76 % del autor, por la diferencia de estilo entre EARS y el documento.

### Comprobación con los catálogos completos (02-12-2026, confirmada por el autor)

En la hoja, cada requisito se juzgaba con los 3 elementos más parecidos de cada propuesta, no con el catálogo entero. Claude repasó con los tres catálogos completos las 96 casillas que no eran «sí» (55 «no» y 41 «en parte»). Siguió una regla objetiva: **una casilla solo cambia si el elemento que la cubre no estaba entre los 3 que vio el autor**. Si lo tenía delante, se queda su juicio.

- **Resultado:** cambian 22 casillas, todas hacia arriba (`sprat/revision/comprobacion-catalogo-completo.csv`, con el elemento que cubre cada una y su texto). Hay otras 4 en las que Claude habría dado más, pero el elemento estaba a la vista, así que se quedan como las juzgó el autor.
- **Ejemplos:**
  - FR-GSM 1 («add a new goal») está en las tres propuestas: en la unión, «WHEN an analyst adds a goal…» (RF-040). No salió entre los 3 porque los más parecidos hablaban de editar y fusionar objetivos.
  - FR-RACAF 1 («add new objects») está en las tres como la definición de tipos y objetos de datos de RACAF.
  - FR-RS 1 y FR-RS 2 están en la unión como la plantilla de entrada de requisitos (RF-062).
- **Por qué no es un error del autor:** juzgó bien lo que tenía delante. El fallo es del método: los embeddings comparan un estilo con otro y a veces no ponen arriba el elemento que cubre.

| | SOL (A) | Kimi (B) | Unión |
| --- | --- | --- | --- |
| **Prioridad 1 y 2 (25), tras la comprobación** | 94,0 % | 96,0 % | **96,0 %** |
| *Prioridad 1 y 2, juicio a ciegas del autor* | *78,0 %* | *92,0 %* | *84,0 %* |
| Prioridad 3 (45), tras la comprobación | 50,0 % | 73,3 % | 53,3 % |
| Los 70, tras la comprobación | 65,7 % | 81,4 % | 68,6 % |

**Qué cambia en la conclusión:**
- **En lo que el cliente pidió, las tres propuestas quedan casi iguales.**
  - La unión empata con Kimi (96 %) y SOL queda medio requisito por detrás (94 %).
  - La unión ya no pierde nada respecto al mejor de A y B en ningún requisito de prioridad 1 y 2.
  - Lo único que falta en las tres es la delegación de roles en sentido estricto (FR-RACAF 11) y la lista de escenarios que comparten atributos (FR-SSM 7): las dos, «en parte».
  - La diferencia que daba la hoja (78, 92 y 84 %) era sobre todo un efecto de qué elementos se enseñaban.
- **En lo aplazado, se mantiene lo que ya se vio:**
  - la unión queda en 14 requisitos por debajo de Kimi, todos de prioridad 3;
  - Kimi escribió lo aplazado igualmente, y el árbitro lo quitó porque P-001 lo aplaza.
- **La unión nunca cubre más que el mejor de A y B**, ni antes ni después de la comprobación.

**Límites de la comprobación:**
- **No es a ciegas:** Claude sabía de qué propuesta era cada catálogo. Por eso la regla deja fuera lo que el autor ya vio.
- **Solo busca lo que faltaba:** no rebaja casillas generosas del autor. Por ejemplo, FR-ADM 7 queda «en parte» en SOL y en la unión, aunque ninguno de sus requisitos compara análisis de varios usuarios. El efecto sería de medio requisito de prioridad 3 en cada uno.
- **Confirmada por el autor** el 02-12-2026: las 22 casillas. `sprat-cobertura.cs calcular` las aplica desde `comprobacion-catalogo-completo.csv` y da las dos cifras en `sprat/cobertura.md`.

**Límites:**
- **Lo que se juzga son los 3 elementos más parecidos por embeddings.** Si el elemento que cubre un requisito no sale entre los 3, la fila queda en «no» aunque esté en el catálogo. Se comprobó después con los catálogos completos (sección anterior): cambian 22 casillas, todas hacia arriba.
- **Un solo revisor y una sola ejecución.**
- **El alcance lo fija una respuesta del cliente simulado** (P-001), dada con la regla del protocolo.

## En palabras sencillas

Se pasó por Concilia, en inglés y sin tocar nada, un segundo documento público que trae su propia lista de requisitos escrita por sus autores. Salió a la primera, en un cuarto de hora y por menos de 2 dólares.

Después, el autor comparó a ciegas, sin saber de qué modelo era cada propuesta, si los catálogos recogen esos 70 requisitos. Para cada uno veía los 3 requisitos más parecidos de cada catálogo. En lo que el cliente pidió para esta versión, la versión final de Concilia recogía el 84 %, más que SOL solo (78 %) y menos que Kimi solo (92 %).

Al repasar después los catálogos completos se vio que a veces el requisito que cubría no estaba entre esos 3. Con los catálogos enteros, la versión final recoge el 96 % de lo que pidió el cliente, igual que Kimi y un poco más que SOL (94 %). Lo que el cliente dejó para más adelante, la versión final lo recoge menos, y es lo correcto: el árbitro quitó lo aplazado, y Kimi lo había escrito igualmente. Es una regla que no ha escrito nadie del proyecto.
