# SPRAT: cobertura del catálogo frente a los requisitos del documento

Generado por `scripts/evaluacion/sprat-cobertura.cs` el 02-12-2026 13:05, con la hoja `revision/cobertura.csv` revisada por el autor a ciegas (sin saber de qué propuesta es cada fila). Cobertura = (sí + ½·en parte) / requisitos revisados. «Automática»: el elemento más parecido de la propuesta llega a 0,70 de similitud; solo para comparar, la medida es la del autor.

«Tras la comprobación»: con las 22 casillas de `revision/comprobacion-catalogo-completo.csv` en las que el elemento que cubre el requisito estaba en el catálogo, pero no entre los 3 que enseñaba la hoja (comprobación de Claude con los catálogos completos, confirmada por el autor el 02-12-2026).

## Frente a los 70 requisitos

| Propuesta | Cobertura (autor, a ciegas) | Tras la comprobación | Revisadas | Automática |
| --- | --- | --- | --- | --- |
| A | 58,6 % | 65,7 % | 70 de 70 | 22,9 % |
| B | 75,7 % | 81,4 % | 70 de 70 | 27,1 % |
| Unión | 57,9 % | 68,6 % | 70 de 70 | 15,7 % |

## Frente a los 25 de prioridad 1 y 2 (lo que el cliente pidió para esta versión, P-001)

| Propuesta | Cobertura (autor, a ciegas) | Tras la comprobación | Revisadas | Automática |
| --- | --- | --- | --- | --- |
| A | 78,0 % | 94,0 % | 25 de 25 | 20,0 % |
| B | 92,0 % | 96,0 % | 25 de 25 | 12,0 % |
| Unión | 84,0 % | 96,0 % | 25 de 25 | 12,0 % |

## Solo los 45 de prioridad 3

| Propuesta | Cobertura (autor, a ciegas) | Tras la comprobación | Revisadas | Automática |
| --- | --- | --- | --- | --- |
| A | 47,8 % | 50,0 % | 45 de 45 | 24,4 % |
| B | 66,7 % | 73,3 % | 45 de 45 | 35,6 % |
| Unión | 43,3 % | 53,3 % | 45 de 45 | 17,8 % |
