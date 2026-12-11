# SOL ‖ SOL (paso 121, evaluación 2)

Responde a una pregunta que deja abierta el paso 120: si lo que aporta Concilia viene de usar **dos modelos distintos** (SOL ‖ Kimi) o simplemente de **hacer dos intentos** y fusionarlos. Para saberlo, B pasa a ser también `SS - GPT-6-SOL`, por la pasarela, y todo lo demás se mantiene igual que en los pasos 119 y 120:
- versión congelada `evaluacion-2`;
- prompts v0.14;
- árbitro SOL;
- la misma referencia del paso 118;
- las respuestas por la regla del paso 105;
- las mismas hojas y el mismo método de juicio.

No se usó OpenCode Go. Las cifras, generadas por `scripts/evaluacion/un-solo-modelo.cs calcular sol-sol`, están en `un-solo-modelo-sol-sol.md`. El acuerdo entre los dos jueces está en `acuerdo-sol-sol.md`, las repeticiones en `sol-sol/repeticiones-tablas.md` y las hojas en `revision/sol-sol/`.

## Ejecuciones

- **Configuración (04-12-2026):** en `.env`, `RUNNER_PROVIDER_B=LiteLlm` y `RUNNER_MODEL_B=SS - GPT-6-SOL`. Dos papeles con el mismo modelo deben tener el mismo proveedor. El 09-12-2026 se vaciaron las dos y B volvió a ser Kimi.
- **Las 3 vueltas (04-12-2026, de 08:52 a 10:22),** lanzadas por Claude por la API, en los proyectos «Clínicas SOL-SOL 1» a «3»:
  - los 9 trabajos salieron válidos a la primera, sin reparaciones;
  - los backlogs 2 y 3 se hicieron sobre el catálogo 1 validado, para que los tres backlogs tengan la misma entrada;
  - las respuestas siguieron la regla del paso 105: 45 decisiones del cliente y 20 sugerencias.
- **Coste para una empresa: 15,76* $** (19,99 $ a precio completo). El paso 119, con SOL ‖ Kimi, costó 16,14 $.
- **Lo que se parecen las repeticiones** (elementos con un par «parecido» o «mismo» en otra repetición):

  | | A | B | Unión | Paso 119 (SOL ‖ Kimi): A / B / unión |
  |---|---|---|---|---|
  | Preguntas | 69 % | 67 % | 79 % | 70 / 65 / 73 % |
  | Catálogo | 99 % | 98 % | 98 % | 99 / 99 / 99 % |
  | Backlog | 95 % | 91 % | 95 % | 90 / 95 / 93 % |

- **Lo que coinciden A y B** (primera vuelta, elementos de la unión que están en las dos propuestas):

  | Fase | SOL ‖ SOL | SOL ‖ Kimi (paso 119) |
  |---|---|---|
  | Preguntas | 36 de 65 (55 %) | 23 de 56 (41 %) |
  | Catálogo | 252 de 284 (89 %) | 251 de 268 (94 %) |
  | Backlog | 138 de 141 (98 %) | 125 de 131 (95 %) |

  Dos copias de SOL coinciden más en las preguntas, pero no en el catálogo ni en el backlog. Con documentos tan detallados, los dos modelos fuertes llegan a casi lo mismo, sean o no del mismo fabricante.
- **El árbitro sigue al límite del contexto:**
  - los tres del catálogo y el del backlog 1 se detuvieron al empezar a compactar, con la salida ya escrita y válida;
  - el árbitro del backlog no cita entre el 19 % y el 40 % de los criterios de las historias que une;
  - de 2 a 6 historias de cada unión juntan varias de una misma propuesta (paso 119: 4 a 9).

## Cómo se juzgó

Igual que en el paso 120 (ver `un-solo-modelo.md`), con la primera vuelta. Cambian dos cosas.

1. **La muestra del autor es menor:** 121 filas en lugar de 199, porque el juicio de Claude ya estaba validado (decisión del autor del 03-12-2026). Son las 31 discrepancias, 10 filas de cada hoja de trampas, 20 de la muestra y 50 de la cobertura.
   - Claude rellenó antes las 742 filas leyendo solo las hojas y las subió en un commit (`c64b1fa`) antes de ver las del autor.
2. **Acuerdo** (`acuerdo sol-sol`):

   | Hoja | Filas de los dos | Acuerdo | Kappa | Paso 120 |
   | --- | --- | --- | --- | --- |
   | Discrepancias | 31 | 87 % | 0,63 | 95 % / 0,87 |
   | Trampas de preguntas | 10 | 60 % | 0,33 | 93 % / 0,85 |
   | Trampas del catálogo | 10 | 80 % | 0,58 | 93 % / 0,84 |
   | Muestra: fiel | 20 | 75 % | 0,17 | 90 % / 0,00 |
   | Muestra: repetido y sobra | 20 | 100 % | 1,00 | 100 % / 1,00 |
   | Cobertura | 50 | 90 % | 0,82 | 87 % / 0,75 |

   El acuerdo es más bajo que en el 120, salvo en la cobertura. Las 20 diferencias siguen dos tendencias que ya se veían allí:
   - **Fidelidad:** Claude es más generoso. En 4 requisitos que Claude dio por fieles, el autor vio «en parte»: 1 de A, 1 de B y 2 de la unión.
   - **Trampas de preguntas:** Claude es más estricto. Solo cuenta la pregunta que va al punto exacto de la contradicción, y el autor cuenta también las que tocan el tema. Hay 4 diferencias.

   Ninguna favorece a una propuesta. **Decisión del autor (10-12-2026, como recomendaba Claude): no se recalifican las respuestas de Claude con el criterio del autor.** Si se recalificara solo esta tanda, dejaría de poder compararse con la del 120, que se juzgó igual. En las filas de la muestra manda la respuesta del autor, como siempre.
3. **Comprobación con las propuestas completas** (`comprobar sol-sol`):
   - El script sacó 270 casillas. Claude las comprobó, anotó los ids que deciden cada una, y el script verificó que cada id existe en su propuesta y no estaba entre los 5 mostrados. Encontró un id que sí se mostraba (F60, catálogo de B), y se quitó.
   - **El autor revisó los 172 cambios que proponía Claude,** esta vez con los 5 elementos ya juzgados a la vista desde el principio. Estuvo de acuerdo en 157.
     - **6 se quedan en «en parte»,** porque los elementos nuevos no completan lo que faltaba:
       - modificar la ficha del cliente y la del paciente (F01 y F02, backlog de B y de la unión);
       - el stock en la migración (F66, backlog de A);
       - que solo el veterinario programe las cirugías (F08, catálogo de B);
       - pedir la autorización a la aseguradora (F75, catálogo de B).
     - **9 se quedan en «sí»** (F54, F55 y F65 en el backlog de las tres propuestas). En ellas el autor pedía los detalles de cada historia (las facturas en la app, las exclusiones de la cita en línea, el bloqueo y la inactividad del inicio de sesión). En el 120 había dado por cubiertas historias igual de generales de SOL ‖ Kimi. **Decisión del autor (11-12-2026, como recomendaba Claude):** se aplica el criterio del backlog del 120, para que las dos tandas se midan igual. Su nota queda en el motivo de cada casilla.
   - **Resultado:** cambian 166 casillas: 125 de «en parte» a «sí», 35 de «no» a «sí» y 6 de «no» a «en parte». Por propuesta, 53 en A, 53 en B y 60 en la unión. Solo cambia una trampa de preguntas: G11 en A, de «no» a «en parte».

## Resultados

Cifras tras la comprobación. Entre paréntesis, las del juicio a ciegas con los 5 elementos.

| | Preguntas: trampas abiertas preguntadas | Preguntas: resueltas preguntadas de más | Catálogo: cobertura | Catálogo: precisión (muestra) | Catálogo: F1 | Trampas del catálogo bien tratadas | Backlog: cobertura |
| --- | --- | --- | --- | --- | --- | --- | --- |
| A solo (SOL) | 100 % | 7 % | 93 % (75) | 97 % | 95 % | 95 % (82) | 93 % (75) |
| B solo (SOL) | 75 % | 7 % | 95 % (75) | 90 % | 92 % | 100 % (91) | 87 % (70) |
| Concilia | 100 % | 13 % | 96 % (75) | 97 % | 96 % | 100 % (91) | 94 % (74) |
| n | 4 | 15 | 83 | 30 | | 22 | 83 |

- **Precisión, en detalle:** de los 30 requisitos de cada muestra, A tiene 28 fieles y 2 «en parte»; B, 24 y 6; la unión, 28 y 2. Ninguno está repetido ni sobra. De los 6 de B, 5 los juzgó Claude y 1 el autor, así que la cifra baja de B no viene de dónde cayó la muestra del autor.
- **Discrepancias de la unión:** en el catálogo, 1 de 9 eran algo que revisar de verdad; en el backlog, 7 de 22.

**Coste para una empresa que paga por uso** (todo a precios de SOL por la pasarela; * con ejecuciones de consumo estimado):

| | Preguntas | Catálogo | Backlog | Total | Minutos (preguntas + catálogo + backlog) |
| --- | --- | --- | --- | --- | --- |
| A solo | 0,26 $ | 0,45 $ | 0,49 $ | 1,20 $ | 9,7 |
| B solo | 0,25 $ | 0,45 $ | 0,45 $ | 1,15 $ | 9,0 |
| Concilia, primera vuelta | 0,81 $ | 2,37* $ | 3,15* $ | 6,33* $ | 24,5 |
| Concilia, media de las 3 vueltas | 0,81 $ | 2,22* $ | 2,14* $ | 5,17* $ | |
| Concilia SOL ‖ Kimi, media de las 3 vueltas del 119 | 0,95 $ | 2,20* $ | 2,12* $ | 5,27* $ | |

El backlog de la primera vuelta sale caro por la estimación: su árbitro se detuvo al compactar y su consumo se estima en 2,20* $. Los de las vueltas 2 y 3, con dato real, costaron 0,57 y 0,65 $. Por eso la comparación justa es la de la media de las tres vueltas, y ahí SOL ‖ SOL y SOL ‖ Kimi cuestan lo mismo (5,17 frente a 5,27 $). Kimi como B cuesta algo más que SOL por trabajo (de 0,32 a 0,69 $, frente a 0,22 a 0,64 $), porque escribe más, y el árbitro, que es SOL en las dos, cuesta parecido. SOL ‖ SOL es más rápido (24,5 minutos frente a 33,5), porque Kimi tarda más en escribir.

## SOL ‖ SOL frente a SOL ‖ Kimi

| | SOL solo (A del 120 / A del 121 / B del 121) | Concilia SOL ‖ Kimi (paso 120) | Concilia SOL ‖ SOL (paso 121) |
| --- | --- | --- | --- |
| Cobertura del catálogo | 95 / 93 / 95 % | 96 % | 96 % |
| Cobertura del backlog | 90 / 93 / 87 % | 93 % | 94 % |
| Precisión del catálogo (muestra de 30) | 98 / 97 / 90 % | 100 % | 97 % |
| Trampas del catálogo bien tratadas | 100 / 95 / 100 % | 100 % | 100 % |
| Trampas abiertas preguntadas | 75 / 100 / 75 % | 100 % | 100 % |
| Resueltas preguntadas de más | 3 / 7 / 7 % | 7 % | 13 % |
| Discrepancias reales (catálogo; backlog) | — | 0 de 2; 10 de 37 | 1 de 9; 7 de 22 |
| Coste del flujo, media de 3 vueltas | 1,10–1,20 $ | 5,27* $ | 5,17* $ |

## Qué se concluye

1. **SOL ‖ SOL da el mismo resultado que SOL ‖ Kimi.** La cobertura es igual (96 % en el catálogo, 94 frente a 93 % en el backlog), y en las trampas del catálogo y las abiertas de preguntas las dos están al 100 %. La precisión es de 97 % frente a 100 %, una diferencia de 1 requisito en 30. En estas medidas, que el segundo modelo sea de otro fabricante no se nota.
2. **Lo que aporta Concilia viene de hacer dos intentos y fusionarlos.** Las dos ejecuciones de SOL del 121 difieren entre sí tanto como SOL y Kimi en el 120: de 93 a 95 % en el catálogo, de 87 a 93 % en el backlog y de 90 a 97 % en precisión. El árbitro se queda con lo mejor de cada intento, y la unión acaba al nivel del mejor o por encima, nunca por debajo del peor. Es el mismo efecto de seguro del paso 120, y no depende del fabricante.
3. **Un mismo modelo varía de una ejecución a otra unos 2–7 puntos.** Es lo que se mueve SOL solo entre el 120 y el 121 y entre A y B del 121. Las diferencias entre configuraciones más pequeñas que eso no son significativas con un trabajo por configuración.
4. **El coste es el mismo.** De media, 5,17* $ con SOL ‖ SOL y 5,27* $ con SOL ‖ Kimi por el flujo de clínicas: unas 4,5 veces lo que cuesta SOL solo. SOL ‖ SOL es más rápido y no necesita un segundo proveedor ni otra suscripción.
5. **Lo que sí da otro fabricante es independencia, que estas cifras no miden.** Dos copias de SOL pueden compartir el mismo error de interpretación, y un modelo de otro fabricante es menos probable que lo comparta. Con 4 trampas abiertas, este experimento no tiene casos suficientes para verlo. Kimi tampoco aportó en el 120 nada que SOL ‖ SOL no consiga: las dos uniones tratan bien todas las trampas.
6. **Lo que no cambia:** el árbitro va al límite del contexto en el catálogo, no cita una parte de los criterios del backlog, y la mayoría de las discrepancias que marca son falsas alarmas.

## Límites

- **Un trabajo de cada fase y un solo proyecto,** igual que en el 120. Las repeticiones de la tanda (99 % de parecido en el catálogo y 91–95 % en el backlog) dan algo de confianza, pero las diferencias de 1 a 3 puntos no se pueden distinguir de la variación entre ejecuciones.
- **El acuerdo entre jueces es más bajo que en el 120,** sobre todo en la fidelidad (kappa 0,17) y en las trampas de preguntas (0,33). Las dos tendencias de Claude van en la misma dirección en las dos tandas, así que la comparación entre tandas se mantiene. La precisión absoluta probablemente es algo más baja de lo que dice la cifra, y las trampas de preguntas resueltas preguntadas de más, algo más altas.
- **La comprobación no es a ciegas.** La limitan la regla del script y la revisión del autor de los 172 cambios. En 9 casillas se aplicó el criterio del backlog del 120 en lugar del más estricto del autor en esta revisión, por decisión del autor, para que las dos tandas se midan igual. Con su criterio estricto, el backlog de las tres propuestas del 121 bajaría unos 2–3 puntos.
- **El coste de la primera vuelta es en parte estimado** (los árbitros detenidos al compactar no dan su consumo). Por eso se compara con la media de las tres vueltas.
- **Efecto techo:** las tres propuestas acaban en torno al 95 % de cobertura, así que queda poco margen para ver diferencias.

## En palabras sencillas

Se repitió la comparación del paso 120, pero con el mismo modelo, SOL, haciendo dos veces el trabajo, en lugar de SOL y Kimi. El resultado de Concilia es prácticamente igual en los dos casos: recoge lo mismo, se equivoca lo mismo y cuesta lo mismo. Cada vez que SOL hace el trabajo el resultado cambia un poco, y juntar dos intentos compensa los fallos de uno, tanto si el segundo intento lo hace otro modelo como si lo hace el mismo. Lo que aporta Concilia es, por tanto, la idea de hacer dos intentos y que un árbitro los fusione. Usar un modelo de otro fabricante no mejora estas cifras, aunque da más independencia, y eso este experimento no puede medirlo con tan pocos casos.
