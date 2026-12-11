# Criterios repetidos en la unión del backlog

Análisis del 11-12-2026, hecho por Claude en la sesión «Solución de duplicidad en backlog», con los backlogs y catálogos ya guardados (solo lecturas de la API). Es la base de la propuesta que el autor envió al ponente ese día. **No cambia nada de la versión evaluada.**

> **Límite principal:** decidir qué criterio está repetido es la lectura de Claude, no a ciegas y **sin revisar por el autor**. Es una primera estimación, no un resultado de la evaluación 2, que no midió esto.

## Dónde está la repetición

- **Entre historias, no hay:** ningún par con similitud de 0,90 o más en los 8 backlogs mirados, y los que llegan a 0,85 (de 0 a 3 por backlog) son historias distintas.
- **Entre criterios de historias distintas, muy poca:** de 0 a 4 pares de 0,90 o más por backlog.
- **Entre criterios de la misma historia, sí.** El caso típico: un modelo escribe varios criterios pequeños, el otro uno grande que los resume, y el árbitro conserva todos.

## Cuánta

De cada backlog de clínicas se sacaron al azar 16 historias **con más de un criterio**, y se contaron las que tienen al menos un criterio claramente cubierto por otros:

| Backlog | Historias | Con más de un criterio | Criterios | Con repetición, de 16 | Criterios de A y B sin citar |
|---|---|---|---|---|---|
| SOL ‖ Kimi 1 | 131 | 122 | 261 | 0 | 41 % |
| SOL ‖ Kimi 2 | 103 | 97 | 217 | 5 | 37 % |
| SOL ‖ Kimi 3 | 115 | 99 | 308 | 8 | 11 % |
| SOL ‖ SOL 2 | 143 | 125 | 299 | 8 | no anotado |
| SOL ‖ SOL 3 | 145 | 88 | 264 | 5 | 40 % |
| **Total** | | | | **26 de 80 (33 %)** | |

- Cambia mucho de una ejecución a otra, y solo en parte con los criterios que el árbitro deja sin citar.
- Las 8 historias del SOL ‖ Kimi 3: HU-028, HU-054, HU-059, HU-069, HU-078, HU-083, HU-089 y HU-099. De las otras 18 no quedó anotado cuáles son.
- El criterio grande a veces añade un dato que no está en los pequeños (en HU-054, «botones grandes»): quitar sin comprobar puede perder información.

<details><summary>Historias de la muestra (semilla 7), para repetirla o revisarla</summary>

- **SOL ‖ Kimi 1:** HU-009, 010, 013, 016, 023, 031, 048, 053, 057, 071, 075, 081, 091, 113, 125, 131.
- **SOL ‖ Kimi 2:** HU-006, 008, 009, 011, 013, 014, 023, 031, 047, 052, 056, 061, 070, 074, 080, 090.
- **SOL ‖ Kimi 3:** HU-006, 012, 013, 015, 017, 018, 028, 036, 054, 059, 064, 069, 078, 083, 089, 099.
- **SOL ‖ SOL 2:** HU-008, 009, 012, 017, 028, 036, 055, 060, 064, 079, 083, 090, 099, 122, 133, 138.
- **SOL ‖ SOL 3:** HU-011, 015, 017, 020, 023, 025, 035, 049, 073, 079, 085, 091, 104, 111, 123, 140.

</details>

## Por qué no bastan los embeddings

Era la solución anotada el 16-11-2026, y los datos la descartan:

- en el SOL ‖ Kimi 3, solo 4 de las 8 historias con repetición tienen un par de 0,85 o más; las demás se quedan entre 0,77 y 0,84;
- en el SOL ‖ Kimi 1, los 4 pares de 0,85 o más son falsos: por ejemplo, «saldo a favor de la clínica» y «saldo a favor del cliente».

Hace falta un modelo que lea los criterios.

## Por qué no en el mismo prompt del árbitro

- **Va al límite del contexto:** en 3 de los 7 backlogs de clínicas con la v0.14 (Kimi del 16-11, SOL ‖ Kimi 2 y SOL ‖ SOL 1), la plataforma lo detuvo al empezar a compactar, justo después de escribir. La segunda revisión no habría llegado a hacerse.
- **No ha leído todos los criterios:** trabaja con el nombre y las cifras, y los cita por su id.
- **No se podría medir:** sin una salida antes y otra después, no hay comparación.

## Propuesta

- **Una ejecución aparte, después del árbitro.** Recibe el backlog unido, con el texto completo de los criterios, y devuelve solo los que sobran, cuál los cubre y por qué.
- **La plataforma comprueba antes de quitar:** que los ids existen y son de la misma historia, que la historia no se queda sin criterios, que el que cubre no se quita también y que no se pierde ninguna cifra.
- **Solo duplicados.** Buscar errores en general daría avisos falsos: de las discrepancias que marca el árbitro en el backlog eran reales 10 de 37 (paso 120) y 7 de 22 (paso 121).
- **En el catálogo, no:** en las muestras de los pasos 120 y 121 ningún requisito de las uniones se juzgó repetido, y los pares más parecidos que se leyeron son requisitos distintos.
- **Coste estimado, sin medir:** de 0,2 a 0,4 $ por backlog, y uno o dos días de trabajo.
- **Comprobación, sin repetir la evaluación:** pasar la revisión por los backlogs guardados y comparar antes y después (1 o 2 $, sin OpenCode Go).

**Estado:** a la espera de la respuesta del ponente y de que termine la evaluación.
