# Concilia frente a un solo modelo (paso 120): kimi

Generado por `scripts/evaluacion/un-solo-modelo.cs` el 03-12-2026 13:15 con las hojas de `docs/evaluacion-2/revision/kimi/` (proyecto «Clínicas eval 1», extraído el 03-12-2026 09:00). A solo y B solo son las propuestas de A y B del mismo trabajo; Concilia, la unión del árbitro. Coste: lo que pagaría una empresa por uso (`precios.json`, la entrada leída de la caché a su precio); B por OpenCode Go se pagó con la suscripción. `n`: casos con los que se calcula cada cifra.

## Preguntas

| | Trampas abiertas que pregunta (más es mejor) | Trampas resueltas que pregunta de más (menos es mejor) | Coste | Minutos |
| --- | --- | --- | --- | --- |
| A solo | 75 % (n = 4) | 3 % (n = 15) | 0,24 $ | 2,8 |
| B solo | 100 % (n = 4) | 0 % (n = 15) | 0,37 $ | 4,3 |
| Concilia | 100 % (n = 4) | 7 % (n = 15) | 0,95 $ | 7,9 |

## Catálogo

| | Cobertura | Precisión (muestra) | F1 | Trampas bien tratadas | Coste | Minutos |
| --- | --- | --- | --- | --- | --- | --- |
| A solo | 78 % (n = 83) | 98 % (n = 30) | 87 % | 91 % (n = 22) | 0,41 $ | 3,2 |
| B solo | 82 % (n = 83) | 97 % (n = 30) | 89 % | 89 % (n = 22) | 0,50* $ | 6,9 |
| Concilia | 78 % (n = 83) | 100 % (n = 30) | 88 % | 86 % (n = 22) | 1,91* $ | 12,6 |

Trampas del catálogo por tipo:

| | Resueltas (recoge la decisión final) | Huecos (los recoge) | Fuera de alcance (no los incluye) |
| --- | --- | --- | --- |
| A solo | 87 % (n = 15) | 100 % (n = 6) | 100 % (n = 1) |
| B solo | 87 % (n = 15) | 92 % (n = 6) | 100 % (n = 1) |
| Concilia | 87 % (n = 15) | 83 % (n = 6) | 100 % (n = 1) |

Precisión, en detalle: de los requisitos de la muestra, los fieles a su fuente, los repetidos y los que sobran.

| | Fiel (sí / en parte / no) | Repetido | Sobra |
| --- | --- | --- | --- |
| A solo | 29 / 1 / 0 | 0 | 0 |
| B solo | 28 / 2 / 0 | 0 | 0 |
| Concilia | 30 / 0 / 0 | 0 | 0 |

## Backlog

| | Cobertura | Coste | Minutos |
| --- | --- | --- | --- |
| A solo | 74 % (n = 83) | 0,45 $ | 3,2 |
| B solo | 70 % (n = 83) | 0,67* $ | 7,9 |
| Concilia | 79 % (n = 83) | 1,99* $ | 13,0 |

## Discrepancias de la unión

- **Catálogo:** 0 de 2 eran algo que revisar de verdad.
- **Backlog:** 10 de 37 eran algo que revisar de verdad.

## Tras la comprobación con las propuestas completas

Las hojas se juzgaron a ciegas con los 5 elementos más parecidos de la propuesta (Claude todas las filas y el autor una muestra; manda la respuesta del autor). Claude comprobó con las propuestas completas las casillas que eso podía decidir mal (`comprobacion.csv`, sin ciegas), y solo cambian las que dependen de un elemento que no estaba entre los mostrados: 140. Cada cifra, del juicio a ciegas a la de después de la comprobación.

| | Cobertura del catálogo | Cobertura del backlog | F1 del catálogo | Trampas abiertas que pregunta | Resueltas que pregunta de más | Trampas del catálogo bien tratadas |
| --- | --- | --- | --- | --- | --- | --- |
| A solo | 78 → 95 % | 74 → 90 % | 87 → 97 % | 75 → 75 % | 3 → 3 % | 91 → 100 % |
| B solo | 82 → 96 % | 70 → 86 % | 89 → 97 % | 100 → 100 % | 0 → 0 % | 89 → 100 % |
| Concilia | 78 → 96 % | 79 → 93 % | 88 → 98 % | 100 → 100 % | 7 → 7 % | 86 → 100 % |

