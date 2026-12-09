# Repeticiones (paso 119): tablas

Generado por `scripts/evaluacion/repeticiones.cs` el 04-12-2026 10:25 con los proyectos «Clínicas SOL-SOL 1» a «Clínicas SOL-SOL 3». Coste: lo que pagaría una empresa por uso, con los precios de `precios.json` y la entrada leída de la caché a su precio; B se pagó con la suscripción Go. `*`: con ejecuciones sin dato de consumo, estimadas a partir de su consola.

## Preguntas

3 trabajos, 3 válidos y 0 fallidos.

| Rep. | Trabajo | Resultado | Reparaciones | Minutos | Tokens de entrada | Tokens de salida | Coste A | Coste B | Coste árbitro | Coste total | A | B | Unión | De ambas | Solo A | Solo B | Descartados | Discrepancias | Desviaciones |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | `260b178d` | válido | 0 | 6,6 | 463.595 | 47.676 | 0,26 | 0,25 | 0,31 | 0,81 | 48 | 54 | 65 | 36 | 11 | 18 | 0 | 0 | junta-distintos 2 |
| 2 | `aab93c4f` | válido | 0 | 6,2 | 425.991 | 50.620 | 0,27 | 0,25 | 0,32 | 0,84 | 48 | 56 | 70 | 34 | 14 | 22 | 0 | 0 | junta-distintos 1 |
| 3 | `e4c2b68f` | válido | 0 | 6,2 | 429.619 | 45.873 | 0,25 | 0,22 | 0,32 | 0,79 | 42 | 41 | 54 | 27 | 15 | 12 | 1 | 0 | junta-distintos 4 |

- **Elementos, mínimo–máximo:** A 42–48, B 41–56, unión 54–70.

Lo que se parecen las repeticiones: de los elementos de una, la parte que tiene en la otra un elemento «parecido» o más (≥ 0,70) y «mismo» (≥ 0,90); la media de las dos direcciones.

| Repeticiones | Propuesta | Con parecido o mismo | Con mismo |
| --- | --- | --- | --- |
| 1–2 | A | 72 % | 10 % |
| 1–2 | B | 72 % | 16 % |
| 1–2 | Unión | 83 % | 19 % |
| 1–3 | A | 68 % | 4 % |
| 1–3 | B | 71 % | 26 % |
| 1–3 | Unión | 75 % | 17 % |
| 2–3 | A | 68 % | 7 % |
| 2–3 | B | 60 % | 11 % |
| 2–3 | Unión | 80 % | 15 % |
| **media** | **A** | **69 %** | **7 %** |
| **media** | **B** | **67 %** | **18 %** |
| **media** | **Unión** | **79 %** | **17 %** |

## Catálogo

3 trabajos, 3 válidos y 0 fallidos.

| Rep. | Trabajo | Resultado | Reparaciones | Minutos | Tokens de entrada | Tokens de salida | Coste A | Coste B | Coste árbitro | Coste total | A | B | Unión | De ambas | Solo A | Solo B | Descartados | Discrepancias | Desviaciones |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | `c7019260` | válido | 0 | 8,4 | 703.481 | 125.634 | 0,45 | 0,45 | 1,47* | 2,37* | 276 | 274 | 284 | 252 | 23 | 9 | 0 | 0 | junta-distintos 1, separa-iguales 8 |
| 2 | `61f14b23` | válido | 0 | 9,4 | 623.953 | 118.878 | 0,43 | 0,47 | 1,14* | 2,04* | 266 | 284 | 266 | 250 | 4 | 12 | 0 | 0 | junta-distintos 1, separa-iguales 2 |
| 3 | `7e411657` | válido | 0 | 8,2 | 618.761 | 119.048 | 0,43 | 0,45 | 1,36* | 2,24* | 263 | 291 | 255 | 246 | 1 | 8 | 0 | 1 | junta-distintos 1, separa-iguales 10 |

- **Elementos, mínimo–máximo:** A 263–276, B 274–291, unión 255–284.

Lo que se parecen las repeticiones: de los elementos de una, la parte que tiene en la otra un elemento «parecido» o más (≥ 0,70) y «mismo» (≥ 0,90); la media de las dos direcciones.

| Repeticiones | Propuesta | Con parecido o mismo | Con mismo |
| --- | --- | --- | --- |
| 1–2 | A | 99 % | 69 % |
| 1–2 | B | 98 % | 73 % |
| 1–2 | Unión | 99 % | 71 % |
| 1–3 | A | 98 % | 71 % |
| 1–3 | B | 99 % | 71 % |
| 1–3 | Unión | 99 % | 73 % |
| 2–3 | A | 98 % | 71 % |
| 2–3 | B | 99 % | 70 % |
| 2–3 | Unión | 98 % | 73 % |
| **media** | **A** | **99 %** | **70 %** |
| **media** | **B** | **98 %** | **71 %** |
| **media** | **Unión** | **98 %** | **72 %** |

Ejecuciones del árbitro con un mensaje o sin dato de consumo. «Se detuvo al empezar a compactar» o «compactó el contexto» quiere decir que fue al límite de los 128.000 tokens:

- Repetición 1, intento 1: Se detuvo al empezar a compactar el contexto después de escribir la salida; la salida es válida y se acepta.
- Repetición 2, intento 1: Se detuvo al empezar a compactar el contexto después de escribir la salida; la salida es válida y se acepta.
- Repetición 3, intento 1: Se detuvo al empezar a compactar el contexto después de escribir la salida; la salida es válida y se acepta.

## Backlog

3 trabajos, 3 válidos y 0 fallidos.

| Rep. | Trabajo | Resultado | Reparaciones | Minutos | Tokens de entrada | Tokens de salida | Coste A | Coste B | Coste árbitro | Coste total | A | B | Unión | De ambas | Solo A | Solo B | Descartados | Discrepancias | Desviaciones |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | `f8e609f4` | válido | 0 | 9,5 | 937.866 | 152.748 | 0,49 | 0,45 | 2,20* | 3,15* | 130 | 117 | 141 | 138 | 1 | 2 | 0 | 5 | junta-distintos 16, junta-varias 2 |
| 2 | `c127d3b2` | válido | 0 | 8,7 | 540.022 | 105.829 | 0,44 | 0,64* | 0,57 | 1,66* | 132 | 119 | 143 | 139 | 2 | 2 | 0 | 2 | junta-distintos 20, junta-varias 6 |
| 3 | `ad19cb05` | válido | 0 | 10,1 | 637.610 | 110.290 | 0,48 | 0,47 | 0,65 | 1,60 | 133 | 131 | 145 | 138 | 3 | 4 | 0 | 4 | junta-distintos 12, junta-varias 5 |

- **Elementos, mínimo–máximo:** A 130–133, B 117–131, unión 141–145.
- **Historias de la unión que juntan varias de una misma propuesta:** 2, 6, 5 de 141, 143, 145 historias.
- **Criterios sin citar por el árbitro** (aviso `ARB-CITA`: pueden estar repetidos entre A y B, combinados o perdidos): 170 de 465, 71 de 370, 178 de 442.

Lo que se parecen las repeticiones: de los elementos de una, la parte que tiene en la otra un elemento «parecido» o más (≥ 0,70) y «mismo» (≥ 0,90); la media de las dos direcciones.

| Repeticiones | Propuesta | Con parecido o mismo | Con mismo |
| --- | --- | --- | --- |
| 1–2 | A | 95 % | 35 % |
| 1–2 | B | 89 % | 29 % |
| 1–2 | Unión | 95 % | 28 % |
| 1–3 | A | 94 % | 39 % |
| 1–3 | B | 93 % | 35 % |
| 1–3 | Unión | 94 % | 36 % |
| 2–3 | A | 95 % | 33 % |
| 2–3 | B | 92 % | 34 % |
| 2–3 | Unión | 95 % | 40 % |
| **media** | **A** | **95 %** | **36 %** |
| **media** | **B** | **91 %** | **33 %** |
| **media** | **Unión** | **95 %** | **35 %** |

Ejecuciones del árbitro con un mensaje o sin dato de consumo. «Se detuvo al empezar a compactar» o «compactó el contexto» quiere decir que fue al límite de los 128.000 tokens:

- Repetición 1, intento 1: Se detuvo al empezar a compactar el contexto después de escribir la salida; la salida es válida y se acepta. Avisos: output/backlog.json ARB-CITA: la plataforma pone el texto de 295 criterios y 141 tareas citados por su id; el árbitro escribió enteros 0 criterios y 0 tareas. De los 465 criterios y 247 tareas de las historias que une, no cita 170 criterios y 106 tareas (pueden estar repetidos o combinados en uno nuevo).
- Repetición 2, intento 1: Avisos: output/backlog.json ARB-CITA: la plataforma pone el texto de 299 criterios y 156 tareas citados por su id; el árbitro escribió enteros 0 criterios y 0 tareas. De los 370 criterios y 251 tareas de las historias que une, no cita 71 criterios y 95 tareas (pueden estar repetidos o combinados en uno nuevo).
- Repetición 3, intento 1: Avisos: output/backlog.json ARB-CITA: la plataforma pone el texto de 264 criterios y 160 tareas citados por su id; el árbitro escribió enteros 0 criterios y 0 tareas. De los 442 criterios y 264 tareas de las historias que une, no cita 178 criterios y 104 tareas (pueden estar repetidos o combinados en uno nuevo).

