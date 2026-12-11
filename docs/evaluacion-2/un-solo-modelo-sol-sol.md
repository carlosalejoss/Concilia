# Concilia frente a un solo modelo (paso 121): sol-sol

Generado por `scripts/evaluacion/un-solo-modelo.cs` el 11-12-2026 10:03 con las hojas de `docs/evaluacion-2/revision/sol-sol/` (proyecto «Clínicas SOL-SOL 1», extraído el 09-12-2026 12:33). A solo y B solo son las propuestas de A y B del mismo trabajo; Concilia, la unión del árbitro. Coste: lo que pagaría una empresa por uso (`precios.json`, la entrada leída de la caché a su precio); B por OpenCode Go se pagó con la suscripción. `n`: casos con los que se calcula cada cifra.

## Preguntas

| | Trampas abiertas que pregunta (más es mejor) | Trampas resueltas que pregunta de más (menos es mejor) | Coste | Minutos |
| --- | --- | --- | --- | --- |
| A solo | 100 % (n = 4) | 3 % (n = 15) | 0,26 $ | 2,7 |
| B solo | 75 % (n = 4) | 7 % (n = 15) | 0,25 $ | 2,6 |
| Concilia | 100 % (n = 4) | 13 % (n = 15) | 0,81 $ | 6,6 |

## Catálogo

| | Cobertura | Precisión (muestra) | F1 | Trampas bien tratadas | Coste | Minutos |
| --- | --- | --- | --- | --- | --- | --- |
| A solo | 75 % (n = 83) | 97 % (n = 30) | 85 % | 82 % (n = 22) | 0,45 $ | 3,0 |
| B solo | 75 % (n = 83) | 90 % (n = 30) | 82 % | 91 % (n = 22) | 0,45 $ | 3,0 |
| Concilia | 75 % (n = 83) | 97 % (n = 30) | 85 % | 91 % (n = 22) | 2,37* $ | 8,4 |

Trampas del catálogo por tipo:

| | Resueltas (recoge la decisión final) | Huecos (los recoge) | Fuera de alcance (no los incluye) |
| --- | --- | --- | --- |
| A solo | 80 % (n = 15) | 83 % (n = 6) | 100 % (n = 1) |
| B solo | 87 % (n = 15) | 100 % (n = 6) | 100 % (n = 1) |
| Concilia | 87 % (n = 15) | 100 % (n = 6) | 100 % (n = 1) |

Precisión, en detalle: de los requisitos de la muestra, los fieles a su fuente, los repetidos y los que sobran.

| | Fiel (sí / en parte / no) | Repetido | Sobra |
| --- | --- | --- | --- |
| A solo | 28 / 2 / 0 | 0 | 0 |
| B solo | 24 / 6 / 0 | 0 | 0 |
| Concilia | 28 / 2 / 0 | 0 | 0 |

## Backlog

| | Cobertura | Coste | Minutos |
| --- | --- | --- | --- |
| A solo | 75 % (n = 83) | 0,49 $ | 4,0 |
| B solo | 70 % (n = 83) | 0,45 $ | 3,4 |
| Concilia | 74 % (n = 83) | 3,15* $ | 9,5 |

## Discrepancias de la unión

- **Catálogo:** 1 de 9 eran algo que revisar de verdad.
- **Backlog:** 7 de 22 eran algo que revisar de verdad.

## Tras la comprobación con las propuestas completas

Las hojas se juzgaron a ciegas con los 5 elementos más parecidos de la propuesta (Claude todas las filas y el autor una muestra; manda la respuesta del autor). Claude comprobó con las propuestas completas las casillas que eso podía decidir mal (`comprobacion.csv`, sin ciegas), y solo cambian las que dependen de un elemento que no estaba entre los mostrados: 166. Cada cifra, del juicio a ciegas a la de después de la comprobación.

| | Cobertura del catálogo | Cobertura del backlog | F1 del catálogo | Trampas abiertas que pregunta | Resueltas que pregunta de más | Trampas del catálogo bien tratadas |
| --- | --- | --- | --- | --- | --- | --- |
| A solo | 75 → 93 % | 75 → 93 % | 85 → 95 % | 100 → 100 % | 3 → 7 % | 82 → 95 % |
| B solo | 75 → 95 % | 70 → 87 % | 82 → 92 % | 75 → 75 % | 7 → 7 % | 91 → 100 % |
| Concilia | 75 → 96 % | 74 → 94 % | 85 → 96 % | 100 → 100 % | 13 → 13 % | 91 → 100 % |

