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

## La cobertura frente a los requisitos del documento (pendiente del autor)

**Quién la juzga:** el autor, a ciegas, en `sprat/revision/cobertura.csv`. La hoja tiene 210 filas: cada requisito del documento frente a cada propuesta (A, B y la unión), en orden aleatorio y sin decir de quién es. En cada fila van los 3 elementos más parecidos de esa propuesta por embeddings, y el autor rellena «cubierta» con *sí*, *en parte* o *no*.

**Cómo se calcula:** `scripts/evaluacion/sprat-cobertura.cs calcular` escribe `sprat/cobertura.md`, con la cobertura de cada propuesta frente a los 70, frente a los 25 de prioridad 1 y 2 y frente a los 45 de prioridad 3.

**Por qué no basta una estimación automática.** Sí se calcula una, que cuenta un requisito como cubierto si el elemento más parecido llega a 0,70 de similitud. Da muy poco, entre el 12 y el 27 %, porque el catálogo escribe en EARS («WHEN…, SPRAT SHALL…») y el documento con «The system shall provide the ability to…»: los embeddings no llegan al umbral aunque digan lo mismo. Hace falta que lo juzgue una persona.

## En palabras sencillas

Se pasó por Concilia, en inglés y sin tocar nada, un segundo documento público que trae su propia lista de requisitos escrita por sus autores. Salió a la primera, en un cuarto de hora y por menos de 2 dólares.

Falta lo más importante: que el autor compare, sin saber de qué modelo es cada propuesta, si los catálogos recogen esos 70 requisitos. Así se mide la cobertura con una regla que no ha escrito nadie del proyecto.
