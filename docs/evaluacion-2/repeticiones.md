# Repeticiones (paso 119, evaluación 2)

Las 3 repeticiones de cada fase de clínicas veterinarias con la misma entrada, para distinguir una diferencia real de una casualidad. Las ejecutó Claude por la API del 01 al 02-12-2026, a petición del autor, con la versión congelada `evaluacion-2`:
- **Modelo A, árbitro y sugerencias:** `SS - GPT-6-SOL`, por la pasarela.
- **Modelo B:** `kimi-k3.1-pro`, por OpenCode Go.
- **Prompts:** v0.14.
- **Tareas:** repartidas en ventanas de 5 horas de Go.

Las tablas, generadas por `scripts/evaluacion/repeticiones.cs`, están en `repeticiones-tablas.md`.

## Qué se hizo

1. **Preguntas.** Tres proyectos, «Clínicas eval 1» a «Clínicas eval 3», cada uno con los 21 archivos de `ejemplos/grande-clinicas-veterinarias/`, la documentación cerrada y una sola ronda de preguntas.
2. **Respuestas, solo en «Clínicas eval 1».** Sugerencias de toda la ronda y «Aprobar todas las sugerencias». El resto se respondió con la regla del paso 105:
   - las propuestas, tal cual;
   - en las decisiones del cliente, la primera opción, y lo que solo puede dar el cliente, «queda por decidir por el cliente».

   Son 40 respuestas, en `repeticiones/respuestas-decisiones-cliente.json`. La regla es la misma que en PURE y SPRAT y es reproducible. Sustituye al «la primera opción» del plan, que no sirve cuando la sugerencia no da opciones.
3. **Catálogo, 3 veces** seguidas en «Clínicas eval 1», sin editar. El último se validó tal cual; solo se marcaron como revisadas sus 8 discrepancias, porque la plataforma no valida con discrepancias sin revisar.
4. **Backlog, 3 veces** seguidas, sin editar, sobre ese catálogo validado.

## Fiabilidad

**Los 9 trabajos salieron válidos a la primera, sin relanzar ninguno.** Hubo dos reparaciones automáticas de la plataforma:
- **Catálogo 2:** el primer intento de B citó un fragmento que no existe (`REF-FRAG`, `DOC-05#F035`) y la reparación lo corrigió.
- **Backlog 1:** el primer intento del árbitro repitió una clave en el mismo objeto (`CLAVE-DUP`, `discrepancia` dos veces) y la reparación lo corrigió.

**Ejecuciones que se detuvieron al empezar a compactar con la salida ya escrita** (válida, así que se acepta; su consumo es estimado):
- el árbitro de los 3 catálogos;
- el árbitro del backlog 2;
- B en el catálogo 1 y el 3 y en los backlogs 1 a 3.

En el árbitro quiere decir que va al límite de los 128.000 tokens. Era una de las cosas que había que vigilar del paso 143.

**Incidencia: la suspensión del equipo.** El catálogo 3 se lanzó el 01-12 a las 16:33 y el equipo se suspendió poco después. Docker se quedó congelado con el trabajo dentro, y el trabajo siguió el 02-12 hacia las 12:00, al despertar el equipo. Terminó válido.
- Su duración de reloj (1.193 minutos en las tablas) no sirve. Se sabe la del árbitro, que empezó tras la suspensión: 16,8 minutos, frente a 5,6 y 6,4 en las otras dos repeticiones.
- No se repitió: la entrada es la misma y la salida es válida. Lo que se mide aquí es el contenido, no el tiempo.

## Cuánto se parecen las repeticiones

De los elementos de una repetición, qué parte tiene en otra un elemento «parecido» o más (similitud ≥ 0,70) o «mismo» (≥ 0,90). Es la media de las tres parejas y de las dos direcciones, con los embeddings de la plataforma.

| Fase | A | B | Unión | Elementos (mín.–máx.): A / B / unión |
| --- | --- | --- | --- | --- |
| Preguntas, parecido o mismo | 70 % | 65 % | **73 %** | 45–56 / 24–34 / 56–62 |
| Preguntas, mismo | 14 % | 9 % | 15 % | |
| Catálogo, parecido o mismo | 99 % | 99 % | 99 % | 253–269 / 230–272 / 239–268 |
| Catálogo, mismo | 71 % | 74 % | 70 % | |
| Backlog, parecido o mismo | 90 % | 95 % | 93 % | 92–124 / 81–97 / 103–131 |
| Backlog, mismo | 31 % | 46 % | 39 % | |

**Qué se ve:**
- **El catálogo es muy estable:** en las tres propuestas, casi todo requisito de una repetición tiene un parecido en las otras. Hay un 99 % con un par «parecido» o «mismo», y unas tres cuartas partes con un par «mismo».
  - La unión oscila entre 239 y 268 requisitos, un 12 %, más que con la v0.10 (202 a 222, un 10 %) pero en la misma línea.
  - La unión no es más estable que A y B: ya lo eran ellos.
- **Las preguntas son lo que más varía.** De una ronda a otra, solo el 65–73 % de las preguntas tiene una parecida en la otra ronda.
  - La unión es algo más estable que cada modelo (73 %, frente a 70 % y 65 %): el árbitro junta lo de los dos, y lo que pregunta uno en una ronda lo pregunta el otro en la siguiente.
  - Es lo esperable: hay muchas dudas posibles en 21 documentos, y cada ronda elige unas.
- **En el backlog, la unión queda entre A y B** (93 %, entre 90 y 95 %). El número de historias varía más: la unión tiene entre 103 y 131, porque A cambia de 92 a 124.

## Lo que había que vigilar del paso 143

| | Backlog 1 | Backlog 2 | Backlog 3 |
| --- | --- | --- | --- |
| Historias de la unión que juntan varias de una misma propuesta | 7 de 131 (5 %) | 9 de 103 (9 %) | 4 de 115 (3 %) |
| Criterios de las historias unidas que el árbitro no cita | 182 de 442 (41 %) | 129 de 346 (37 %) | 37 de 345 (11 %) |
| El árbitro, al límite del contexto | no (una reparación) | sí | no |
| Discrepancias de la unión | 10 | 0 | 10 |

- **Historias que juntan varias:** entre el 3 y el 9 %, frente a un 0–57 % en los backlogs de la evaluación 1 y un 17 % en todos los guardados antes del paso 141. Con Kimi y la v0.14 es poco y bastante estable.
- **Criterios sin citar:** varían mucho de una repetición a otra, del 11 al 41 %. «Sin citar» puede ser un criterio repetido entre A y B que el árbitro deja una vez (lo correcto), uno combinado en otro nuevo o uno perdido. El 120 dirá si se pierde algo: la cobertura del backlog se juzga frente a la referencia del autor.
- **Discrepancias:** 0 en las tres rondas de preguntas y en los tres catálogos; en el backlog, 10, 0 y 10. Que el árbitro marque discrepancias en unas repeticiones y en otras no, con la misma entrada, indica que es un criterio poco estable.

## Coste

| Fase | Por repetición (empresa) | De ello, Kimi | Minutos |
| --- | --- | --- | --- |
| Preguntas | 0,91–0,99 $ | 0,32–0,39 $ | 6,3–7,9 |
| Sugerencias (una vez) | 0,31 $ | — | — |
| Catálogo | 1,91–2,58* $ | 0,50–0,62* $ | 12,6–13,2 (el 3, sin dato válido) |
| Backlog | 1,74–2,63* $ | 0,67–0,69* $ | 12,4–21,1 |

- **Las 9 ejecuciones y las sugerencias, en total:** 16,14 $ para una empresa que pagase por uso, con la caché a su precio, y 18,95 $ a precio completo. De ello, Kimi: 4,73 $, pagados con la suscripción Go.
- **Una vuelta completa** (preguntas, sugerencias, catálogo y backlog): unos 5,3 $.
- **`*`:** con ejecuciones sin dato de consumo, estimadas a partir de su consola (paso 95).
- **Lo que queda de Go** tras el 119, hasta el 11-12: 3,21 $ del mes y 2,76 $ de la semana, a precios de Kimi.

## Límites

- **Un solo proyecto, ficticio.**
- **Tres repeticiones** dan una idea de la variación, pero no una estadística fina.
- **La similitud por embeddings** dice si dos elementos tratan de lo mismo, no si están bien. Si están bien, lo dice el 120.
- **Duración del catálogo 3:** no se puede medir, por la suspensión del equipo.

## En palabras sencillas

Se lanzó tres veces cada fase con exactamente la misma entrada, para ver cuánto cambia el resultado solo por el azar de los modelos.

Las nueve ejecuciones salieron bien a la primera. Dos tuvieron un pequeño error de formato que la propia plataforma hizo corregir.

El catálogo de requisitos sale prácticamente igual cada vez: casi todos los requisitos de una vez están también en las otras. Las preguntas al cliente cambian bastante más de una vez a otra, porque hay muchas dudas posibles y cada vez se eligen unas. Aun así, la versión final de Concilia repite más que cada modelo por separado. El backlog queda en medio.

Las cosas que había que vigilar se comportan así:
- el árbitro del catálogo va siempre al límite de memoria, pero termina bien;
- las historias que juntan varias son pocas;
- los criterios que el árbitro no cita cambian mucho de una vez a otra. El paso siguiente, el 120, dirá si eso hace perder algo.

Todo costó unos 16 dólares, unos 5 por vuelta completa.
