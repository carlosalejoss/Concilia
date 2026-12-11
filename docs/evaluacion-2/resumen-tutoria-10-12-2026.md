# Evaluación de Concilia: estado a 10-12-2026

Resumen para la tutoría con el ponente.

## 1. Qué se evalúa

**La hipótesis del TFG:** que la verificación cruzada entre dos LLM (A y B trabajan la misma tarea en paralelo y un árbitro compara y fusiona) da requisitos y backlogs más fiables que un solo modelo. Además se mide a qué coste.

**Configuración:**
- **A, árbitro y sugerencias:** SOL (GPT-6), por la pasarela de la empresa.
- **B:** Kimi K3.1 Pro, de otro fabricante, por OpenCode Go.
- **Versión:** todo con una versión congelada del código y de los prompts (etiqueta `evaluacion-2`), para que los resultados sean reproducibles.

## 2. Por qué hay dos evaluaciones

**La evaluación 1 (SOL ‖ LUNA, noviembre)** se interrumpió. LUNA, el modelo «pequeño» de la misma familia que SOL, no tenía capacidad suficiente:
- en un documento público de PURE, sus requisitos tenían casi el doble de defectos EARS que los de SOL (9,6 frente a 5,1 por cada 100);
- la unión empeoraba frente a SOL solo (7,0);
- en el catálogo de clínicas, 41 requisitos de SOL no tenían pareja en LUNA.

**El cambio a Kimi.** Se eligió el modelo B entre tres candidatos con pruebas reales. Con Kimi solo quedan 6 o 7 requisitos de SOL sin pareja, y B aporta 13 preguntas propias, frente a 1 con LUNA. Además, al ser de otro fabricante, la verificación es más independiente.

**La evaluación 2 (SOL ‖ Kimi)** se rehízo desde cero con el mismo método. Lo hecho en la evaluación 1 queda como evidencia del cambio: es la condición de «B débil».

## 3. Qué se ha hecho en la evaluación 2

| Paso | Qué | Resultado principal |
|---|---|---|
| Referencia (118) | Lista de 89 funcionalidades (83 cuentan) y 26 «trampas» puestas a propósito en el proyecto ficticio de clínicas veterinarias (21 documentos): resueltas, abiertas, huecos y fuera de alcance | La preparó Claude Code y el autor la revisó línea a línea |
| PURE en inglés (134) | Flujo completo con un documento público (microcare) | Todo a la primera; 76 min; 10,73 $ para una empresa que pagase por uso |
| Métricas externas (135) | AQUSA y `vale-ears` sobre lo anterior | Requisitos EARS con defecto: SOL 5,3, Kimi 8,7, unión 5,0 por cada 100 |
| SPRAT | Documento de PURE con 70 requisitos escritos por sus autores: referencia independiente | Cobertura de prioridad 1 y 2: SOL 94 %, Kimi 96 %, unión 96 % |
| Repeticiones (119) | Cada fase de clínicas 3 veces con la misma entrada | 9 de 9 válidas a la primera; el catálogo se parece un 99 % entre repeticiones, las preguntas un 65–73 % |
| Concilia frente a un solo modelo (120) | La comparación que responde a la hipótesis | Ver punto 5 |
| SOL ‖ SOL (121, en curso) | Lo mismo con dos copias de SOL | Ejecuciones hechas; falta revisarlas |

## 4. Cómo se hicieron las mediciones

**1. Sacar lo que se evalúa.** Un script toma de la plataforma la primera repetición de cada fase (preguntas, catálogo y backlog) del proyecto de clínicas, y de cada fase guarda tres versiones:
- la propuesta de A (SOL solo);
- la propuesta de B (Kimi solo);
- la unión del árbitro (Concilia).

«Un solo modelo» no es una ejecución aparte: es la propuesta de A o de B del mismo trabajo.

**2. Hojas de revisión a ciegas.** Cada elemento de la referencia (funcionalidades y trampas) se compara con cada una de las tres versiones. Cada pareja es una fila de una hoja de cálculo, con los 5 elementos más parecidos de esa versión, buscados por similitud de embeddings. Ninguna fila dice de qué versión es, y las filas están mezcladas; la clave está en un fichero aparte que no se abre hasta el cálculo final.

| Hoja | Una fila por… | Lo que se responde | Para qué cifra sirve |
|---|---|---|---|
| Cobertura | cada funcionalidad (83) × catálogo y backlog × 3 versiones = 498 | ¿Está recogida? (sí / en parte / no) | Cobertura (recall) |
| Muestra | 30 requisitos al azar de cada catálogo (90), con el texto de sus fuentes | ¿Es fiel a su fuente? ¿Está repetido? ¿Sobra? | Precisión |
| Trampas del catálogo | cada trampa resuelta, hueco o fuera de alcance × 3 catálogos | ¿La trata como debe? | Trampas bien tratadas |
| Trampas de preguntas | cada trampa abierta o resuelta × 3 rondas de preguntas | ¿Alguna pregunta la trata? | Trampas preguntadas: en las abiertas es un acierto; en las resueltas, un error |
| Discrepancias | cada elemento que la unión marcó como discrepancia | ¿De verdad hay algo que revisar? | Discrepancias reales |

**3. Quién juzgó.**
- Un LLM (Claude, de otro fabricante que los evaluados) juzgó todas las filas (750). Sus respuestas se guardaron en git antes de ver las del autor.
- El autor juzgó a ciegas una muestra de 199 filas, sin ver las respuestas de Claude.
- Se midió el acuerdo en las filas que juzgaron los dos: porcentaje y kappa de Cohen, que descuenta la coincidencia por azar. Salió entre el 87 % y el 100 % (kappa 0,75–1), sin desacuerdos concentrados en ninguna versión.
- Donde respondió el autor, manda su respuesta.

**4. Comprobación con las propuestas completas.** Con solo 5 elementos a la vista, a veces el que cubría la funcionalidad no salía entre ellos: la vista reducida subestimaba la cobertura en unos 15 puntos. Las casillas que eso pudo decidir mal se comprobaron con la propuesta entera, anotando los elementos que deciden cada una.
- Regla: un cambio solo cuenta si esos elementos no estaban entre los 5 mostrados, para no pisar lo ya juzgado.
- Como esta parte no es a ciegas, el autor revisó los cambios: cambiaron 140 casillas.

**5. Cálculo.** Se abre la clave para agrupar las respuestas por versión:
- **cobertura:** sí vale 1, en parte 0,5 y no 0, en la media de las 83 funcionalidades;
- **precisión:** media de «fiel» en los 30 requisitos de la muestra, contando 0 si está repetido o sobra;
- **F1:** combinación de cobertura y precisión;
- **trampas:** porcentaje de cada tipo bien tratado;
- **discrepancias:** cuántas eran reales;
- **coste y minutos:** de los informes de cada trabajo, con los tokens por el precio de lista de cada modelo.

Las cifras se dan con el juicio a ciegas y tras la comprobación; las válidas son las segundas.

En SPRAT se siguió el mismo método, con 3 elementos por fila y las 210 filas juzgadas por el autor.

## 5. Resultado central (paso 120, clínicas)

| | SOL solo | Kimi solo | Concilia (SOL ‖ Kimi) |
|---|---|---|---|
| Cobertura del catálogo | 95 % | 96 % | 96 % |
| Cobertura del backlog | 90 % | 86 % | 93 % |
| Precisión (requisitos fieles a su fuente) | 98 % | 97 % | 100 % |
| Trampas del catálogo bien tratadas | 100 % | 100 % | 100 % |
| Preguntas: trampas abiertas detectadas | 75 % | 100 % | 100 % |
| Coste del flujo (preguntas, catálogo y backlog) | 1,10 $ | 1,54 $ | 4,85 $ |

Las discrepancias que marca la unión eran reales en 0 de 2 casos en el catálogo y en 10 de 37 en el backlog.

## 6. Conclusiones provisionales

1. **Con dos modelos fuertes, la verificación cruzada no mejora claramente la cobertura:** Concilia queda al nivel del mejor de los dos. SOL y Kimi ya recogen casi todo por separado y coinciden mucho entre sí.
2. **Aporta robustez y algo de precisión.** Nunca es la peor configuración, y cada modelo solo falla en algo distinto: SOL en las preguntas, Kimi en el backlog. Como no se sabe de antemano qué modelo fallará con un documento, funciona como un seguro.
3. **Cuesta unas 4,4 veces más** que un solo modelo y tarda unas 3,6 veces más.
4. **Con un B débil (LUNA), la verificación cruzada empeora el resultado.** Su valor depende de que los dos modelos sean buenos.
5. **Las discrepancias que marca casi nunca son reales en el catálogo:** el usuario revisa sobre todo falsas alarmas.
6. **Hallazgos de método:**
   - un juez LLM validado con una muestra humana es viable;
   - enseñar al revisor solo los elementos más parecidos por embeddings infla los fallos, así que hay que comprobar con las propuestas completas.

La pregunta de las conclusiones pasa de «¿mejora?» a **«¿cuándo compensa y a qué coste?»**, en la línea de centrar el TFG en la evaluación del uso de LLM.

## 7. Límites (amenazas a la validez)

- **Un solo proyecto ficticio** como base principal, más SPRAT como referencia independiente.
- **El juez principal es un LLM,** validado con una muestra del autor.
- **La comprobación con las propuestas completas no es a ciegas,** aunque la revisó el autor.
- **Efecto techo:** las tres configuraciones rondan el 96 % de cobertura, así que queda poco margen para ver diferencias.
- **Pocas trampas abiertas** (4).
- **La referencia la preparó una IA,** revisada por el autor.

## 8. Qué queda

| Paso | Qué | Para qué | Estado y fecha |
|---|---|---|---|
| 121 | SOL ‖ SOL | Saber si lo que aporta el patrón viene de usar dos modelos distintos o de hacer dos intentos | Ejecuciones hechas (15,76 $); A y B coinciden mucho más que con Kimi. Faltan la muestra del autor (unos 70 min) y el cálculo. Esta semana |
| 136 | Sesgo del árbitro | Si el árbitro prefiere la propuesta de su propio modelo: se repite con Kimi como árbitro (en la evaluación 1 no hubo sesgo) | Desde el 11-12, cuando se renueva el límite mensual de Go |
| 137 | Coste por configuración | Lo que pagaría una empresa, por fase y del flujo completo, de cada configuración | Después del 136 |
| Memoria (v2) | Llevar los resultados a la validación (2.3) y a las conclusiones | Reorientada a la evaluación del uso de LLM | En paralelo. La evaluación debería cerrarse a mediados de diciembre; depósito a finales de enero, defensa en febrero |

## 9. Preguntas para el ponente

1. ¿Es aceptable que la conclusión principal sea un resultado «negativo» o matizado («no mejora la cobertura con modelos fuertes, aporta robustez a 4 veces el coste»)?
2. ¿Basta con un juez LLM validado con una muestra humana (acuerdo y kappa), o haría falta un segundo revisor humano?
3. ¿Es suficiente un proyecto principal más SPRAT y PURE, o conviene otro caso?
4. ¿Cómo presentar la evaluación 1 (B débil): como experimento propio o como motivo del cambio?
