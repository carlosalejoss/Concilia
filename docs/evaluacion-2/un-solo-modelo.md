# Concilia frente a un solo modelo (paso 120, evaluación 2)

La comparación que responde a la hipótesis del TFG: si la verificación cruzada (A ‖ B → árbitro) da un resultado más fiable que un solo modelo. Se hizo del 03-12-2026 con la primera repetición de cada fase del paso 119 («Clínicas eval 1») y la referencia del paso 118.
- **A solo** y **B solo** son las propuestas de A (`SS - GPT-6-SOL`) y B (`kimi-k3.1-pro`) del mismo trabajo, no ejecuciones aparte.
- **Concilia** es la unión del árbitro (SOL).
- Prompts v0.14 y versión congelada `evaluacion-2`.

Las cifras, generadas por `scripts/evaluacion/un-solo-modelo.cs calcular`, están en `un-solo-modelo-kimi.md`. El acuerdo entre los dos jueces está en `acuerdo-kimi.md`, y las hojas, en `revision/kimi/`.

## Cómo se juzgó

1. **Las hojas** (`hojas kimi`): 750 filas a ciegas, sin el origen de cada propuesta (en `claves.json`) y en orden mezclado, cada una con los 5 elementos más parecidos de la propuesta:
   - trampas de preguntas: 57;
   - trampas del catálogo: 66;
   - cobertura: 498 (83 funcionalidades × catálogo y backlog × 3 propuestas);
   - muestra: 90 (30 requisitos al azar de cada catálogo, con sus fuentes);
   - discrepancias de la unión: 39.
2. **Quién juzga (decisión del autor del 03-12-2026, como recomendaba Claude).** Claude rellenó las 750 filas leyendo solo las hojas, sin abrir `claves.json` ni `entradas.json` (`revision/kimi/claude/`). Ese juicio quedó en un commit antes de ver el del autor. El autor juzgó a ciegas, sin ver lo de Claude, una muestra de 199 filas (`revision/kimi/autor/`): las 39 discrepancias, 15 de cada hoja de trampas, 30 de la muestra y 100 de la cobertura. En las hojas finales manda la respuesta del autor.
3. **Acuerdo** (`acuerdo kimi`):

   | Hoja | Filas de los dos | Acuerdo | Kappa |
   | --- | --- | --- | --- |
   | Discrepancias | 39 | 95 % | 0,87 |
   | Trampas de preguntas | 15 | 93 % | 0,85 |
   | Trampas del catálogo | 15 | 93 % | 0,84 |
   | Muestra: fiel | 30 | 90 % | 0,00 |
   | Muestra: repetido y sobra | 30 | 100 % | 1,00 |
   | Cobertura | 100 | 87 % | 0,75 |

   El acuerdo es sustancial o casi perfecto, y valida el juicio de Claude en las filas que el autor no vio. El kappa de `fiel` es 0 aunque el acuerdo es del 90 %: Claude marcó «sí» en las 30 filas y el autor puso «en parte» en 3. Cuando un juez no varía su respuesta, el kappa no puede ser mayor que 0, así que esa cifra no indica desacuerdo. De las 20 diferencias, ninguna se concentra en una propuesta. En la cobertura, Claude fue más generoso en 7 y más estricto en 6, repartidas entre A, B y la unión. Los 3 «en parte» de la muestra eran de A y de B, así que el juicio de Claude, más generoso, acercaba los modelos solos a Concilia, y no al revés.
4. **Comprobación con las propuestas completas** (`comprobar kimi`, decisión del autor del 02-12-2026 tras SPRAT). El script sacó 244 casillas que los 5 elementos mostrados podían haber decidido mal: las «no» y «en parte», las trampas resueltas «no preguntadas» y lo fuera de alcance «no incluido». Claude las comprobó con las propuestas completas y anotó los ids que deciden cada una. `calcular` solo aplica un cambio si esos elementos existen en la propuesta y no estaban entre los mostrados. Esta parte no es a ciegas, y por eso la revisó el autor:
   - **Primera revisión** (`comprobacion-para-revisar.csv`): de acuerdo en 54 cambios y en desacuerdo en 92. La hoja tenía un fallo de Claude: solo enseñaba los elementos nuevos y no los 5 ya juzgados, así que el autor juzgó cada elemento nuevo como si tuviera que cubrir él solo toda la funcionalidad. En 84 de las 92, lo que echaba en falta estaba entre los 5.
   - **Segunda revisión** (`comprobacion-segunda-revision.csv`), con los 5 y los nuevos juntos: de acuerdo en 91 de 92. En 8 Claude le dio la razón: la cita al día siguiente para el nivel 5, que no nombra ninguna historia; revisar cargos de presupuestos no es pasar los de la visita; los huecos que solo da recepción; los resultados en la app y la agenda sin conexión. En la que no estaba de acuerdo (F13, backlog de B, también el nivel 5) se quedó su respuesta.
   - **Resultado:** cambian 140 casillas: 96 de «en parte» a «sí», 34 de «no» a «sí» y 10 de «no» a «en parte». Las tres propuestas se corrigen casi en la misma proporción: en el catálogo, entre el 81 % y el 85 % de sus casillas comprobadas, y en el backlog, entre el 54 % y el 63 %. Ninguna trampa de preguntas cambia.

## Resultados

Cifras tras la comprobación; entre paréntesis, las del juicio a ciegas con los 5 elementos.

| | Preguntas: trampas abiertas preguntadas | Preguntas: resueltas preguntadas de más | Catálogo: cobertura | Catálogo: precisión (muestra) | Catálogo: F1 | Trampas del catálogo bien tratadas | Backlog: cobertura |
| --- | --- | --- | --- | --- | --- | --- | --- |
| A solo (SOL) | 75 % | 3 % | 95 % (78) | 98 % | 97 % | 100 % (91) | 90 % (74) |
| B solo (Kimi) | 100 % | 0 % | 96 % (82) | 97 % | 97 % | 100 % (89) | 86 % (70) |
| Concilia | 100 % | 7 % | 96 % (78) | 100 % | 98 % | 100 % (86) | 93 % (79) |
| n | 4 | 15 | 83 | 30 | | 22 | 83 |

**Discrepancias de la unión:** en el catálogo, 0 de 2 eran algo que revisar de verdad; en el backlog, 10 de 37.

**Coste para una empresa que paga por uso** (B, pagado con la suscripción de Go, calculado a los precios por uso de OpenCode; * con ejecuciones de consumo estimado):

| | Preguntas | Catálogo | Backlog | Total | Minutos (preguntas + catálogo + backlog) |
| --- | --- | --- | --- | --- | --- |
| A solo | 0,24 $ | 0,41 $ | 0,45 $ | 1,10 $ | 9,2 |
| B solo | 0,37 $ | 0,50* $ | 0,67* $ | 1,54 $ | 19,1 |
| Concilia | 0,95 $ | 1,91* $ | 1,99* $ | 4,85 $ | 33,5 |

El coste de Concilia incluye el de A y el de B, porque los dos se ejecutan para que arbitre el árbitro. Los minutos de A y de B son los de su propia ejecución, y los de Concilia, los del trabajo de reloj, con A y B en paralelo.

## Tabla final de configuraciones

Lo que hay de cada configuración. La evaluación 1 (SOL ‖ LUNA) se interrumpió antes de su paso 120, así que de ella solo hay las métricas externas (pasos 104 y 135, sobre el documento de PURE en inglés).

| | SOL solo | Concilia SOL ‖ LUNA (evaluación 1) | Concilia SOL ‖ Kimi (evaluación 2) |
| --- | --- | --- | --- |
| Cobertura del catálogo (clínicas) | 95 % | — | 96 % |
| Precisión del catálogo (clínicas) | 98 % | — | 100 % |
| Cobertura del backlog (clínicas) | 90 % | — | 93 % |
| Requisitos EARS con un defecto, por cada 100 (PURE) | 5,1 / 5,3 | 7,0 (LUNA 9,6) | 5,0 (Kimi 8,7) |
| Historias con dos acciones, por cada 100 (PURE) | 6,0 / 10,2 | 17,6 (LUNA 21,4) | 21,4 (Kimi 17,0) |
| Coste del flujo de clínicas (preguntas, catálogo y backlog) | 1,10 $ | — | 4,85 $ |

SOL solo tiene dos cifras de PURE, la de la evaluación 1 y la de la 2. El coste de cada configuración, con el flujo completo, es el paso 137.

## Qué se concluye

1. **Con dos modelos fuertes, Concilia cubre lo mismo que el mejor de los dos.** En el catálogo, 96 % frente a 95 % y 96 %; en el backlog, 93 % frente a 90 % y 86 %. Con 83 funcionalidades, una diferencia de 1 a 3 puntos son 1 o 2 funcionalidades: no es una mejora clara. SOL y Kimi casi no se dejan nada por separado, y sus propuestas coinciden mucho (paso 134: 117 de 127 requisitos de PURE en las dos), así que el árbitro tiene poco que añadir.
2. **Concilia nunca es la peor, y cada modelo solo falla en algo distinto.** SOL pregunta 3 de las 4 trampas abiertas. Kimi tiene la peor cobertura del backlog (86 %). Concilia está arriba en todo salvo en las resueltas preguntadas de más (7 %, dos «en parte» de 15). Como no se sabe de antemano qué modelo va a fallar con un documento, la verificación cruzada funciona como un seguro.
3. **Su aportación está en la precisión.** Los 30 requisitos de la muestra de la unión son fieles a su fuente, frente a 29 de SOL y 28 de Kimi. En PURE, la unión tiene tantos defectos EARS como SOL (5,0 frente a 5,3) y menos que Kimi (8,7).
4. **Cuesta unas 4,4 veces más que SOL solo** (4,85 $ frente a 1,10 $ en el flujo de clínicas) y tarda unas 3,6 veces más. Que compense depende de lo que cueste un error en el catálogo.
5. **Las discrepancias que marca casi nunca son reales en el catálogo** (0 de 2), y en el backlog lo son en 10 de 37. El usuario revisa sobre todo falsas alarmas.
6. **Con un B flojo, la verificación cruzada empeora el resultado.** En la evaluación 1, con LUNA, la unión de PURE tenía más defectos que SOL solo (7,0 frente a 5,1), y el árbitro seguía la granularidad de B. Con Kimi queda igual o un poco mejor. El valor del patrón depende de que los dos modelos sean buenos.
7. **Lección de método: enseñar al revisor solo los elementos más parecidos subestima la cobertura** en unos 16 puntos en el catálogo y unos 15 en el backlog, porque a veces el que cubre no sale entre ellos. Es lo mismo que en SPRAT con 3 elementos. Las cifras válidas son las de después de la comprobación con las propuestas completas.

## Límites

- **Un solo proyecto**, ficticio, y una repetición de cada fase. El paso 119 mostró que el catálogo apenas varía entre repeticiones (99 %) y el backlog algo más (90–95 %), así que las cifras del backlog son menos seguras.
- **El juez principal es un LLM** (Claude, de un fabricante distinto a los dos evaluados), validado con una muestra a ciegas del autor (199 filas, acuerdo del 87 % al 100 %).
- **La comprobación no es a ciegas.** La limitan la regla del script, que no deja cambiar lo que ya estaba a la vista, y la revisión del autor de los 146 cambios que propuso Claude.
- **Efecto techo:** las tres propuestas acaban cerca del 96 % de cobertura, así que queda poco margen para ver diferencias.
- **Las trampas abiertas son solo 4** y el fuera de alcance, 1: esas cifras se mueven mucho con un caso.
- **La referencia** la preparó Claude Code y la revisó el autor línea a línea (paso 118). Se compensa en parte con SPRAT, cuya referencia escribieron sus autores.

## En palabras sencillas

Se comparó lo que hace cada modelo por separado con lo que hace Concilia al juntarlos, contra una lista de lo que pedía el cliente. Con dos modelos buenos, los dos recogen casi todo por separado, y Concilia también: no recoge más, pero se equivoca algo menos y nunca sale la peor. A cambio, cuesta unas cuatro veces más. La idea de juntar dos modelos sirve sobre todo como seguro, y solo si los dos son buenos: con un modelo flojo, como en la primera evaluación, el resultado empeoraba. El paso 121 (SOL ‖ SOL) dirá si lo poco que se gana viene de usar dos modelos distintos o simplemente de hacer dos intentos.
