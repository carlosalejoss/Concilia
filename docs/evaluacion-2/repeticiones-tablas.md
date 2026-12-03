# Repeticiones (paso 119): tablas

Generado por `scripts/evaluacion/repeticiones.cs` el 03-12-2026 08:41 con los proyectos «Clínicas eval 1» a «Clínicas eval 3». Coste: lo que pagaría una empresa por uso, con los precios de `precios.json` y la entrada leída de la caché a su precio; B se pagó con la suscripción Go. `*`: con ejecuciones sin dato de consumo, estimadas a partir de su consola.

## Preguntas

3 trabajos, 3 válidos y 0 fallidos.

| Rep. | Trabajo | Resultado | Reparaciones | Minutos | Tokens de entrada | Tokens de salida | Coste A | Coste B | Coste árbitro | Coste total | A | B | Unión | De ambas | Solo A | Solo B | Descartados | Discrepancias | Desviaciones |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | `98c7e811` | válido | 0 | 7,9 | 444.684 | 56.737 | 0,24 | 0,37 | 0,34 | 0,95 | 45 | 34 | 56 | 23 | 22 | 11 | 0 | 0 | junta-distintos 1 |
| 2 | `bbe3aa5a` | válido | 0 | 6,8 | 406.565 | 54.178 | 0,24 | 0,39 | 0,36 | 0,99 | 51 | 30 | 60 | 21 | 30 | 9 | 0 | 0 | junta-distintos 2 |
| 3 | `46fb1342` | válido | 0 | 6,3 | 421.680 | 48.232 | 0,28 | 0,32 | 0,31 | 0,91 | 56 | 24 | 62 | 17 | 38 | 7 | 1 | 0 | junta-distintos 1 |

- **Elementos, mínimo–máximo:** A 45–56, B 24–34, unión 56–62.

Lo que se parecen las repeticiones: de los elementos de una, la parte que tiene en la otra un elemento «parecido» o más (≥ 0,70) y «mismo» (≥ 0,90); la media de las dos direcciones.

| Repeticiones | Propuesta | Con parecido o mismo | Con mismo |
| --- | --- | --- | --- |
| 1–2 | A | 79 % | 19 % |
| 1–2 | B | 72 % | 13 % |
| 1–2 | Unión | 79 % | 19 % |
| 1–3 | A | 63 % | 16 % |
| 1–3 | B | 64 % | 11 % |
| 1–3 | Unión | 71 % | 12 % |
| 2–3 | A | 67 % | 7 % |
| 2–3 | B | 60 % | 4 % |
| 2–3 | Unión | 68 % | 15 % |
| **media** | **A** | **70 %** | **14 %** |
| **media** | **B** | **65 %** | **9 %** |
| **media** | **Unión** | **73 %** | **15 %** |

## Catálogo

3 trabajos, 3 válidos y 0 fallidos.

| Rep. | Trabajo | Resultado | Reparaciones | Minutos | Tokens de entrada | Tokens de salida | Coste A | Coste B | Coste árbitro | Coste total | A | B | Unión | De ambas | Solo A | Solo B | Descartados | Discrepancias | Desviaciones |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | `5356c2b1` | válido | 0 | 12,6 | 406.429 | 119.527 | 0,41 | 0,50* | 1,00* | 1,91* | 265 | 245 | 268 | 251 | 3 | 14 | 2 | 0 | junta-distintos 2 |
| 2 | `960e38f6` | válido | 1 | 13,2 | 541.410 | 117.753 | 0,43 | 0,51* | 1,18* | 2,12* | 269 | 230 | 239 | 217 | 17 | 5 | 2 | 0 | junta-distintos 5, separa-iguales 2 |
| 3 | `96d27a29` | válido | 0 | 1192,9 | 722.015 | 123.236 | 0,42 | 0,62* | 1,55* | 2,58* | 253 | 272 | 249 | 227 | 12 | 10 | 8 | 0 | junta-distintos 6, separa-iguales 2 |

- **Elementos, mínimo–máximo:** A 253–269, B 230–272, unión 239–268.

Lo que se parecen las repeticiones: de los elementos de una, la parte que tiene en la otra un elemento «parecido» o más (≥ 0,70) y «mismo» (≥ 0,90); la media de las dos direcciones.

| Repeticiones | Propuesta | Con parecido o mismo | Con mismo |
| --- | --- | --- | --- |
| 1–2 | A | 99 % | 70 % |
| 1–2 | B | 99 % | 76 % |
| 1–2 | Unión | 99 % | 67 % |
| 1–3 | A | 98 % | 74 % |
| 1–3 | B | 98 % | 74 % |
| 1–3 | Unión | 99 % | 71 % |
| 2–3 | A | 99 % | 70 % |
| 2–3 | B | 98 % | 71 % |
| 2–3 | Unión | 100 % | 71 % |
| **media** | **A** | **99 %** | **71 %** |
| **media** | **B** | **99 %** | **74 %** |
| **media** | **Unión** | **99 %** | **70 %** |

Ejecuciones del árbitro con un mensaje o sin dato de consumo. «Se detuvo al empezar a compactar» o «compactó el contexto» quiere decir que fue al límite de los 128.000 tokens:

- Repetición 1, intento 1: Se detuvo al empezar a compactar el contexto después de escribir la salida; la salida es válida y se acepta.
- Repetición 2, intento 1: Se detuvo al empezar a compactar el contexto después de escribir la salida; la salida es válida y se acepta.
- Repetición 3, intento 1: Se detuvo al empezar a compactar el contexto después de escribir la salida; la salida es válida y se acepta.

## Backlog

3 trabajos, 3 válidos y 0 fallidos.

| Rep. | Trabajo | Resultado | Reparaciones | Minutos | Tokens de entrada | Tokens de salida | Coste A | Coste B | Coste árbitro | Coste total | A | B | Unión | De ambas | Solo A | Solo B | Descartados | Discrepancias | Desviaciones |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | `50a9c3f9` | válido | 1 | 13,0 | 513.904 | 110.075 | 0,45 | 0,67* | 0,88* | 1,99* | 124 | 97 | 131 | 125 | 3 | 3 | 0 | 10 | junta-distintos 22, junta-varias 7 |
| 2 | `ec8fd756` | válido | 0 | 12,4 | 588.978 | 156.482 | 0,42 | 0,69* | 1,53* | 2,63* | 92 | 81 | 103 | 99 | 2 | 2 | 0 | 0 | junta-distintos 18, junta-varias 9 |
| 3 | `752277fb` | válido | 0 | 21,1 | 645.398 | 121.146 | 0,40 | 0,67* | 0,66 | 1,74* | 100 | 81 | 115 | 114 | 0 | 1 | 0 | 10 | junta-distintos 29, junta-varias 4 |

- **Elementos, mínimo–máximo:** A 92–124, B 81–97, unión 103–131.
- **Historias de la unión que juntan varias de una misma propuesta:** 7, 9, 4 de 131, 103, 115 historias.
- **Criterios sin citar por el árbitro** (aviso `ARB-CITA`: pueden estar repetidos entre A y B, combinados o perdidos): 182 de 442, 129 de 346, 37 de 345.

Lo que se parecen las repeticiones: de los elementos de una, la parte que tiene en la otra un elemento «parecido» o más (≥ 0,70) y «mismo» (≥ 0,90); la media de las dos direcciones.

| Repeticiones | Propuesta | Con parecido o mismo | Con mismo |
| --- | --- | --- | --- |
| 1–2 | A | 90 % | 29 % |
| 1–2 | B | 96 % | 46 % |
| 1–2 | Unión | 95 % | 38 % |
| 1–3 | A | 88 % | 29 % |
| 1–3 | B | 94 % | 36 % |
| 1–3 | Unión | 91 % | 40 % |
| 2–3 | A | 92 % | 35 % |
| 2–3 | B | 94 % | 55 % |
| 2–3 | Unión | 93 % | 38 % |
| **media** | **A** | **90 %** | **31 %** |
| **media** | **B** | **95 %** | **46 %** |
| **media** | **Unión** | **93 %** | **39 %** |

Ejecuciones del árbitro con un mensaje o sin dato de consumo. «Se detuvo al empezar a compactar» o «compactó el contexto» quiere decir que fue al límite de los 128.000 tokens:

- Repetición 1, intento 1: Salida no válida: output/backlog.json CLAVE-DUP: la clave se repite en el mismo objeto (epicas[3].historias[17]: discrepancia). Escribe cada clave una sola vez y junta sus valores.
- Repetición 1, intento 2: Avisos: output/backlog.json ARB-CITA: la plataforma pone el texto de 260 criterios y 232 tareas citados por su id; el árbitro escribió enteros 1 criterios y 1 tareas. De los 442 criterios y 318 tareas de las historias que une, no cita 182 criterios y 86 tareas (pueden estar repetidos o combinados en uno nuevo).
- Repetición 2, intento 1: Se detuvo al empezar a compactar el contexto después de escribir la salida; la salida es válida y se acepta. Avisos: output/backlog.json ARB-CITA: la plataforma pone el texto de 217 criterios y 316 tareas citados por su id; el árbitro escribió enteros 0 criterios y 0 tareas. De los 346 criterios y 427 tareas de las historias que une, no cita 129 criterios y 111 tareas (pueden estar repetidos o combinados en uno nuevo).
- Repetición 3, intento 1: Avisos: output/backlog.json ARB-CITA: la plataforma pone el texto de 308 criterios y 256 tareas citados por su id; el árbitro escribió enteros 0 criterios y 0 tareas. De los 345 criterios y 262 tareas de las historias que une, no cita 37 criterios y 6 tareas (pueden estar repetidos o combinados en uno nuevo).

