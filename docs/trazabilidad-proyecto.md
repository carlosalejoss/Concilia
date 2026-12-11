# Trazabilidad del proyecto (Concilia)

Visión de alto nivel de cómo se ha construido el TFG, del 28-09-2026 al 26-10-2026: qué se hizo en cada etapa, qué se decidió y qué cambió de criterio. El detalle de cada día está en `bitacora-detallada.md`; el estado vigente, en `CLAUDE.md` del repositorio.

## El proyecto en una frase

Plataforma web que, a partir de la documentación de un sistema, genera preguntas para el cliente, un catálogo de requisitos (EARS/MASTeR), un backlog ágil y un mockup navegable. Las tres primeras fases usan verificación cruzada: dos modelos de IA (A y B) trabajan cada tarea por separado y un árbitro compara y une sus propuestas.

- **Nombre:** ReqArbiter hasta el 13-10-2026; desde entonces, Concilia (de *conciliar* dos versiones).
- **Stack:** React 19 + TypeScript + Vite + Tailwind; .NET 10 (ASP.NET Core y EF Core); PostgreSQL; Docker Compose.
- **Modelos:** los de la empresa, a través de su pasarela LiteLLM (`SS - GPT-6-SOL`, `SS - GPT-6-LUNA`), ejecutados con Claude Code (`claude -p`) como agente.
- **Forma de trabajo:** un plan por hitos y pasos (`docs/plan-de-construccion.md`), un commit por paso, y un resumen de bitácora al final de cada sesión. El autor decide; Claude Code propone, implementa y documenta.
- **Trazabilidad:** hasta el 15-10-2026 el resumen de cada sesión se daba en el chat y el autor lo llevaba a su proyecto de Claude. Desde ese día, Claude Code lo escribe directamente en `docs/bitacora-detallada.md` y mantiene al día este fichero.

## Línea de tiempo

| Fechas | Etapa | Resultado |
| --- | --- | --- |
| 28-09 | Hitos 0 a 3 | Repositorio, esqueleto en Docker, subida de archivos y primera llamada a un modelo desde la web |
| 29-09 | Hitos 3 y 4, inicio del 5 | Runner real con la pasarela; A y B en paralelo; prompt de requisitos v1.2 portado a C# |
| 30-09 | Cierre del hito 5 | Primer catálogo real; prueba con un documento grande que revela el exceso de requisitos |
| 01-10 y 02-10 | Hito 6, catálogo v1.3 | Menos de la mitad de requisitos y casi sin reparaciones; historial del prompt para la memoria |
| 05-10 | Prompt v1.4 y propuesta del catálogo v2 | El proceso por lotes toca techo; se cierra el hito 6 |
| 08-10 | Iteración v0, hito 8 | Cambio de rumbo: flujo completo con prompts básicos; base A ‖ B → árbitro |
| 09-10 | Hitos 9 a 12 y 12b | Preguntas, catálogo, backlog y mockup; primera ejecución completa; lectura por partes |
| 13-10 | Hito 14 y ajustes | Interfaz nueva; mockup por partes; flujo completo con el documento B; nombre Concilia |
| 14-10 | Hitos 15 y 16 | Más tipos de archivo, referencia de estilo, mockup como aplicación, árbitro con documentos grandes |
| 15-10 | Mockup v0.8 y v0.9, hito 13 | Mockup navegable de verdad; test del flujo completo, informes y proyectos de ejemplo |
| 15-10 y 16-10 | Paso 65 con el proyecto grande de ejemplo | Flujo completo (unos 105 min y al menos 5,2 M tokens de entrada, el 63 % en el mockup); las 26 contradicciones puestas a propósito se tratan como se esperaba; A propone mucho más que B y la unión se parece a A |
| 19-10 | Hito 17, paso 86 | Servicio de embeddings en local: el modelo multilingüe en el contenedor de la API, con los mismos vectores que sentence-transformers |
| 19-10 | Hito 18, pasos 90 a 94 | Reparar editando, trabajos interrumpidos cerrados, parar las ejecuciones que compactan sin escribir, sugerencias prudentes y estilo propio del mockup (prompts v0.11) |
| 19-10 | Hito 18, paso 95 y costes | Estimación del consumo de las ejecuciones sin dato y tablas de coste en tiempo y dinero por fase y versión |
| 19-10 | Hito 18, paso 89 | La plataforma corrige sola cuatro errores de formato que hacían fallar a LUNA, con un aviso |
| 19-10 | Hito 17, paso 88 | Árbitro con embeddings (prompts v0.10): parte del emparejamiento de la plataforma y lo que hace en contra de los números se marca como discrepancia |
| 19-10 | Hito 17, paso 87 | Emparejamiento de A y B por significado; umbrales 0,90 y 0,70 calibrados con 48 pares etiquetados por el autor; el árbitro, medido por primera vez frente a un criterio humano |
| 20-10 | Hito 19, paso 96 | El catálogo se descarga en Word y en PDF, con sus fuentes y preguntas en anexos |
| 22-10 | Hito 19, paso 97 | El backlog se descarga como ficheros `.feature` de Gherkin, comprobados con el analizador oficial |
| 22-10 | Hito 19, paso 98 | El backlog se descarga como CSV para importarlo en Jira o en Azure DevOps; el hito 19 queda hecho |
| 22-10 | Hito 18b, pasos 107 y 108 | El árbitro del catálogo consulta solo las fuentes que necesita y el del backlog cita por su id los criterios que conserva (prompts v0.12): menos de la mitad de coste en el catálogo y el doble de criterios en el backlog |
| 22-10 | Hito 18, prueba real | Flujo completo de clínicas con los prompts v0.11 sin errores internos y con reparaciones que caben; mockups sin `.zip` con estilos distintos en dos proyectos; el hito 18 queda completado |
| 23-10 | Hito 21, paso 101 | Cada versión del catálogo, el backlog y el mockup se guarda con su fecha y su origen, y se ve en un historial |
| 23-10 | Hito 21, paso 102 | Cada versión se puede ver, comparar con la actual y recuperar; el hito 21 queda hecho |
| 26-10 | Cierre del hito 21 | El autor revisa en el navegador el historial de versiones (ver, comparar y volver, también del mockup): funciona todo |
| 26-10 | Diseño del hito 22 | Iteraciones del proyecto: se acuerdan con el autor las decisiones y los pasos 109 a 116, sin código; la evaluación pasa a ser el hito 23 |
| 26-10 | Hito 22, paso 109 | La documentación se agrupa en iteraciones que se cierran con «Cerrar documentación»; los proyectos que ya existen quedan igual que antes, en su «Iteración 1» |
| 26-10 | Hito 22, paso 110 | Ids estables en el catálogo y el backlog: guardar ya no renumera, borrar deja hueco y un número no se vuelve a dar |
| 26-10 | Hito 22, paso 111 | Cada pregunta, requisito e historia dice de qué iteración sale, con filtro; cada entregable, qué iteraciones incluye y cuáles le faltan; Word, PDF y los CSV llevan la iteración |
| 05-11 | Hito 23, paso 106 | La prueba como analista con ReservaSalas (cierra los pasos 49 y 53): Claude responde como cliente y genera; el autor revisa el catálogo y el backlog y no cambia nada en unos 19 minutos. Las 9 discrepancias eran DEBERÍA frente a DEBERÁ. La segunda ronda no repite preguntas. 1,11 $ |
| 04-11 | Hito 23, paso 104 | Métricas externas sobre lo del paso 105: AQUSA y Vale con `vale-ears`. Tras revisar cada aviso, SOL escribe más atómico que LUNA (historias con dos acciones: 6 frente a 21 por cada 100) y la unión queda entre los dos (18), porque el árbitro junta historias de SOL. Siete de cada diez avisos de Vale son falsas alarmas |
| 04-11 | Hito 23, paso 105 | El flujo completo en inglés con un documento público de PURE (Microcare), sin editar: todo a la primera, 46 minutos y 9,29 $ (6,81 $ el mockup). Los textos fijos de la plataforma siguen en español: mejora futura |
| 04-11 | Hito 23, paso 117 | Versión congelada para evaluar (`docs/evaluacion/version.md`): código del paso 122, prompts v0.12 y v0.13, Claude Code 2.1.283. Antes, la ronda de preguntas normal en inglés con el documento de PURE del paso 105 (Microcare): válida a la primera por 0,50 $, sin cambios en el código |
| 03 y 04-11 | Hito 22, paso 123 | La lectura relacionada con una documentación grande (un documento público de PURE, unos 96.000 tokens, en inglés): leerlo todo no cabe en el contexto y falla; la lectura relacionada funciona a la primera por 0,87 $. Primera ronda del flujo en inglés |
| 03-11 | Hito 22, paso 122 | Las mejoras de la prueba real: nginx espera 5 minutos al lanzar tareas, la plataforma renumera las preguntas centradas que empiezan en otro número y el error de esquema dice su línea en la reparación |
| 27-10 y 03-11 | Hito 22, paso 116 | Prueba real con una segunda iteración de clínicas: los dos caminos detectan todos los cambios puestos a propósito; actualizar conserva el 91 % de los requisitos y el 95 % de las historias validadas (desde cero, el 0 %), por un coste parecido; leerlo todo salió más barato que la lectura relacionada. Un fallo del paso 112 arreglado (`REF-PREG` con las preguntas enlazadas) |
| 27-10 | Hito 22, paso 115 | Generar desde cero, frente a lo anterior: cada requisito o historia generado dice si es igual, cambiado o nuevo respecto a la versión de antes, por significado, y lo que desapareció se lista aparte |
| 27-10 | Hito 22, paso 114 | Actualizar el backlog validado con lo que cambió en el catálogo: la plataforma calcula el impacto sin IA y los modelos solo trabajan sobre él; lo modificado o eliminado lo revisa el usuario |
| 27-10 | Hito 22, paso 113 | Actualizar el catálogo validado con una iteración nueva: un conjunto de cambios; lo nuevo se añade y lo modificado o eliminado lo revisa el usuario, con el historial de cada requisito |
| 26-10 | Hito 22, paso 112 | Rondas de preguntas centradas en una iteración nueva (prompts v0.13), con el tope de lo relacionado medido con clínicas; los modos de siempre, vigilados por una instantánea de la v0.12 |
| 27-10 | Hito 23, nuevos pasos (sin código) | Al repasar la propuesta del TFG se ve que ningún paso medía la hipótesis; el autor añade los pasos 117 a 121: versión congelada, referencia revisada por el autor, repeticiones, Concilia frente a un solo modelo y SOL ‖ SOL |
| 04-11 | Memoria, capítulo 1 | Introducción redactada en `memoria/tfg/memoria.tex` (fuera de git): objetivos O1 a O6, alcance, contexto, métodos y herramientas, con 18 referencias comprobadas |
| 04-11 | Memoria, capítulo 2 (2.1 y 2.2) | Especificación sobre el diagrama de alto nivel y construcción con los diagramas de despliegue, estados y secuencia, comprobados contra el código; la 2.3, vacía hasta que el autor diga qué quiere |
| 04-11 y 05-11 | Memoria: revisión como tribunal | Resumen, capturas reales de la web, lista de acrónimos, comparación con otras aproximaciones y 14 anexos (instalación, cronología, decisiones, modelo de datos, API, prompts, validaciones, calibración, pruebas, proyectos de ejemplo, coste, incidencias y ejemplos de entregables) |
| 05-11 | Repositorio: solo el autor en los commits | Historial reescrito sin la línea `Co-Authored-By` de Claude (mismo contenido, autor y fechas); hashes citados actualizados (`evaluacion-1`: `bbe1167`, código del paso 122: `f063fd6`); `attribution` vacío en `.claude/settings.json` |
| 04-11 | Memoria, lista de contenido | `docs/contenido-memoria.md`: lo que tiene peso en el proyecto y debe estar en la memoria, por secciones, con lo imprescindible marcado; en el borrador faltan el experimento del sesgo, la versión congelada y las opciones de lectura de las iteraciones |
| 06-11 | Hito 24, el backlog en GitHub (paso 124, en la rama `feat/github-export`) | GitHub no importa archivos: un `.zip` con un script que crea los issues con `gh`, como sub-issues; al repetirlo crea lo nuevo y avisa del resto. Prueba real con ReservaSalas: 67 issues con su jerarquía en 5 minutos, y repetir no crea nada |
| 06-11 a 09-11 | LasCuarenta, proyecto universitario del autor, por el flujo completo (caso adicional, no sustituye a los pasos 118 a 121) | 13 rondas, 142 requisitos y 40 historias, sin reparaciones ni cambios del autor al validar; 21,95 $ y 80 minutos de modelos (el 71 % en preguntas y sugerencias). El tiempo del autor no se midió (unas 3–4 horas por su estimación, sin mockup; solo leyó las discrepancias). Ficha en `docs/evaluacion/lascuarenta.md`. |
| 10-11 | Cambio de rumbo: el modelo B por OpenCode Go (sin código) | LUNA no tiene capacidad suficiente: B pasa a un modelo de otro fabricante con OpenCode Go (solo B; lo demás sigue en SOL). La evaluación 1 se interrumpe y se repetirá desde cero (hitos 25 a 27). Todo en `main`: rama de GitHub integrada y borrada, historia antigua guardada en un `.bundle`. El coste para una empresa, parte central de la memoria |
| 10-11 | Hito 25, paso 127: candidatos para B (estudio, sin coste) | Solo dos modelos de Go igualan o superan a SOL en las pruebas que separan a LUNA de SOL (índice de Artificial Analysis y Terminal-Bench 4.x): Kimi K3.1 Pro y Gemini 4 Argon, aprobados por el autor. Claude Haiku 5.5, de reserva por su protocolo nativo. Los nueve descartados que propuso el autor, comprobados uno a uno: ninguno llega a SOL |
| 11-11 | Hito 25, paso 145: SOL 6.1 frente a SOL 6 (18,10 $) | Con clínicas y la misma entrada en cada fase, SOL 6.1 tarda entre 2,2 y 4,8 veces más y cuesta un 46 % más (65 minutos y 5,66 $ frente a 23 y 3,89 $), sin ganar fiabilidad, y hace el doble de preguntas. Se mantiene SOL 6. Hallazgo: el árbitro del backlog no cabe con un catálogo de 329 requisitos, con ninguno de los dos |
| 11-11 | Hito 25, paso 128: un proveedor por papel (código) | El modelo B puede ir por OpenCode Go y el resto por la pasarela: cada ejecución va al proveedor de su modelo, y ninguna clave llega a un proceso que no es el suyo. Sin la clave de OpenCode, la API arranca y rechaza con un mensaje claro las tareas que usan B. Los tokens de caché se guardan aparte, y el coste principal los cobra a su precio. 1.053 tests |
| 11-11 | Hito 25, paso 144: todo el consumo en un solo fichero | `docs/costes/consumo.md`, generado por `costes.cs`: lo que queda de cada límite de Go, el gasto por proveedor, modelo y proyecto, y cada tarea con el coste de cada papel. Sus totales cuadran con `costes.md` |
| 11-11 | Hito 25, paso 129: Go contratado y prueba de humo | Los tres candidatos hacen la ronda de ReservaSalas a la primera por OpenCode Go (Kimi 0,07 $, Argon 0,45 $ y Haiku 0,02 $ para B): herramientas, consola, tokens con caché, veredicto y español. Argon escribe unas 4 veces más salida que Kimi, y Claude Code le asume 200.000 tokens a Haiku. La web, solo en `127.0.0.1` |
| 13-11 | Hito 25, paso 132: cerrar el cambio | Se mantienen todas las medidas tomadas por LUNA: con la v0.12 y la v0.13, Kimi no disparó ninguna en sus 5 ejecuciones, SOL usa varias y ninguna estorba. Kimi usó en 3 de 5 la parada al compactar tras escribir. Por defecto, B es Kimi por OpenCode Go, salvo en modo simulado (1.060 tests). Todos los pasos del hito 25, hechos; el backlog con Kimi espera a la v0.14. Cerrado por el autor el mismo día |
| 13-11 | Análisis de seguridad con VibeBreach (fuera del plan, sin código) | El autor analizó el repositorio de GitHub con VibeBreach, la plataforma de seguridad de la empresa (Semgrep y OSV-Scanner). 293 avisos: 7 dependencias vulnerables, solo de desarrollo (Vite 8.3.1 y `source-map-js` 1.2.1); 6 imágenes de Docker sin fijar por hash (buena práctica); 181 falsos positivos (62 %) y 99 informativos; ningún secreto. Ninguna vulnerabilidad en lo que se ejecuta en producción. En la memoria, punto 17 |
| 24-11 | VibeBreach, fase 2: segundo análisis y memoria | Segundo análisis: de 293 a 147 avisos, sin vulnerabilidades ni secretos; solo los 6 `FROM` de Docker son reales, y se mantienen por decisión del autor. Llevado a la memoria: párrafo de la 2.2.6 (+29 palabras) y anexo «Análisis de seguridad» con la tabla de los dos análisis; 110 páginas. Texto corrido: 10.656 palabras (hay que recortar) |
| 26-11 | Hito 27, paso 118: la referencia (sin código ni modelos de Concilia) | Preparada por Claude Code con la guía para el autor, sin mirar salidas de los modelos: 82 funcionalidades de clínicas (75 cuentan en la cobertura; las 7 «fuera de alcance», no), las trampas G13, G15, G17 y G25 corregidas (15 resueltas, 4 abiertas, 6 huecos, 1 fuera de alcance) y los cambios I2-1 a I2-3. Comprobada por Claude contra los documentos, con cuatro retoques aprobados por el autor. Corregido el mismo día: no la hizo el autor a mano; el autor la revisará a fondo antes del paso 120 (`docs/evaluacion-2/referencia.md`). |
| 26-11 | Hito 27, paso 134: PURE en inglés con Kimi | Todo a la primera, sin reparaciones, en 76 minutos y por 10,73 $ para una empresa (13,91 $ a precio completo; Kimi 0,98 $; el mockup, 7,74 $ y 54 minutos). Salen 32 preguntas, 127 requisitos, 56 historias y un mockup de 31 pantallas, todo en inglés, con los textos de la plataforma ya en inglés. Frente a LUNA, las dos propuestas coinciden mucho más (catálogo: 117 de 127 en las dos y 3 solo de SOL, frente a 98 de 122 y 17; backlog: 54 de 56, frente a 27 de 34), y la unión del backlog ya no sigue la granularidad de B (1 historia junta varias de una propuesta, frente a 14). Cuesta un 50 % más a precio completo. El árbitro del backlog no cita 101 de 258 criterios (39 %), como en la evaluación 1 y en el paso 143 (`docs/evaluacion-2/pure.md`). |
| 26-11 | Hito 27, paso 135: AQUSA y `vale-ears` con Kimi | Requisitos EARS con un defecto real, SOL 5,3, Kimi 8,7 y unión 5,0 por cada 100 (evaluación 1: 5,1, LUNA 9,6 y 7,0); historias con dos acciones, SOL 10,2, Kimi 17,0 y unión 21,4 (evaluación 1: 6,0, 21,4 y 17,6). Las 12 de la unión juntan una historia de A y una de B: en 7 hereda una historia doble (6 de Kimi) y en 5 la crea el árbitro al fusionar. Kimi no empieza «quiero» por un verbo (23 de 47 con «to»), un desajuste con la plantilla inglesa que el árbitro corrige en la unión (`docs/evaluacion-2/metricas-externas.md`). |
| 26-11 | Hito 27: documento extra de PURE (SPRAT) | SPRAT (PURE, 70 requisitos numerados escritos por sus autores; proyecto 53): preguntas y catálogo a la primera, en 14 minutos y por 1,81 $ (Kimi 0,55 $); 47 preguntas y 96 requisitos (A 97, B 93, 67 en las dos, 13 discrepancias). La respuesta a P-001 aplaza lo de prioridad 3 (45 de los 70). La cobertura frente a esos requisitos la juzga el autor a ciegas en `sprat/revision/cobertura.csv` (210 filas; `sprat-cobertura.cs`), pendiente (`docs/evaluacion-2/sprat.md`). |
| 30-11 y 01-12 | Hito 27, paso 118 cerrado: la revisión del autor | Revisada por el autor línea a línea del 30-11 al 01-12-2026, sobre un borrador de Claude Code del 26-11 (sin salidas de modelos): 89 funcionalidades de la iteración 1, de las que 83 cuentan en la cobertura (6 fuera de alcance); trampas: 15 resueltas, 4 abiertas, 6 huecos y 1 fuera de alcance. G17, confirmada como hueco. (`docs/evaluacion-2/referencia.md`). |
| 01-12 | Hito 27: la cobertura de SPRAT | Cobertura juzgada a ciegas por el autor (01-12-2026): en los 25 requisitos de prioridad 1 y 2, SOL 78,0 %, Kimi 92,0 % y unión 84,0 %; en los 45 de prioridad 3, que P-001 aplaza, 47,8, 66,7 y 43,3 %: el árbitro descartó 19 de Kimi citando P-001, y Kimi los había escrito igualmente; con los catálogos completos (comprobación de Claude del 02-12-2026: 22 casillas que la hoja de los 3 más parecidos ocultaba, confirmadas por el autor el 02-12-2026), prioridad 1 y 2: SOL 94 %, Kimi 96 % y unión 96 %. La unión nunca cubre más que el mejor de A y B. (`docs/evaluacion-2/sprat.md`). |
| 01 y 02-12 | Hito 27, paso 119: las repeticiones | Los 9 trabajos válidos a la primera, con dos reparaciones automáticas (`REF-FRAG` de B en el catálogo 2 y `CLAVE-DUP` del árbitro en el backlog 1). Lo que se parecen las repeticiones (parecido o mismo, ≥ 0,70): preguntas, A 70 %, B 65 % y unión 73 %; catálogo, 99 % en las tres; backlog, 90, 95 y 93 %. El árbitro del catálogo va siempre al límite del contexto. Historias que juntan varias: 3–9 %; criterios sin citar: 11–41 %. 16,14 $ para una empresa (Kimi, 4,73 $). El catálogo 3 se quedó congelado una noche por la suspensión del equipo y siguió al despertar: válido, pero sin duración medible (`docs/evaluacion-2/repeticiones.md`). |
| 03-12 | Hito 27, paso 120: Concilia frente a un solo modelo | Claude juzgó a ciegas las 750 filas de las hojas y el autor, también a ciegas, una muestra de 199: acuerdo del 87 al 100 % (kappa 0,75–1; manda el autor). La comprobación con las propuestas completas cambia 140 casillas, revisadas por el autor en dos vueltas. Tras ella, SOL, Kimi y Concilia: cobertura del catálogo 95, 96 y 96 %; del backlog 90, 86 y 93 %; precisión 98, 97 y 100 %; trampas del catálogo, 100 % las tres; discrepancias reales, 0 de 2 en el catálogo y 10 de 37 en el backlog; coste del flujo de clínicas 1,10, 1,54 y 4,85 $. Con dos modelos fuertes, Concilia queda al nivel del mejor, nunca es la peor y es algo más precisa, por unas 4,4 veces el coste; con LUNA empeoraba. Enseñar solo los 5 más parecidos subestima la cobertura en unos 15–16 puntos (`docs/evaluacion-2/un-solo-modelo.md`). |
| 11-12 | El CI de GitHub, arreglado (solo un test) | Fallaba desde el 13-11 por los 10 tests del script de GitHub: en Linux, el `gh` falso no tenía permiso de ejecución y se usaba el real. Comprobado en un Linux local, con la suite completa, y en verde en GitHub el mismo día. Ni el código ni los prompts de `evaluacion-2` cambian |
| 11-12 | La v3 de la memoria, enviada al ponente | Con la petición de que revise los capítulos 1 a 3 y una propuesta: una segunda ejecución, aparte del árbitro, que quite los criterios de aceptación repetidos del backlog, después del paso 136 y sin repetir la evaluación. A la espera de su respuesta |
| 02-12 a 11-12 | Memoria: la v2 y la v3 (sin código) | El ponente corrige la primera versión: el protagonista es la evaluación de los LLM, no la plataforma. La v2 la reorienta (03-12) y se le envía. Tras la tutoría del 10-12, la v3 (11-12): 5 capítulos, «el prototipo» en lugar de Concilia, anexo con 88 requisitos y anexo de los proyectos de prueba. El capítulo 4, la validación, espera a los pasos 136 y 137. Texto corrido: 11.204 palabras |
| 04-12 a 11-12 | Hito 27, paso 121: SOL ‖ SOL | Las 3 vueltas con B = SOL por la pasarela (04-12), 9 trabajos válidos a la primera, 15,76* $ sin Go. Claude juzgó a ciegas las 742 filas y el autor una muestra de 121 (acuerdo del 60 al 100 %, kappa 0,17–1; no se recalifica, decisión del autor). La comprobación con las propuestas completas cambia 166 casillas, revisadas por el autor (de acuerdo en 157; en 9 del backlog se aplica el criterio del 120, decisión del autor). Concilia SOL ‖ SOL frente a SOL ‖ Kimi: cobertura del catálogo 96 y 96 %; del backlog 94 y 93 %; precisión 97 y 100 %; trampas del catálogo 100 % las dos; coste medio del flujo de clínicas 5,17* y 5,27* $. Lo que aporta Concilia viene de hacer dos intentos y fusionarlos, no de que el segundo modelo sea de otro fabricante; un mismo modelo varía 2–7 puntos de una ejecución a otra (`docs/evaluacion-2/sol-sol.md`). |
| 24-11 | VibeBreach, fase 1: las dependencias de la web corregidas | Vite 8.3.1 → 8.3.3 y `source-map-js` 1.2.1 → 1.2.2, las 7 vulnerabilidades reales del análisis del 13-11 (solo herramientas de compilación y desarrollo); `npm audit` sin vulnerabilidades, lint y compilación bien. Las imágenes de Docker no se fijan por hash (autor). Sin tocar `evaluacion-2` ni los contenedores. Siguiente: el autor repite el análisis y se lleva a la memoria |
| 23-11 | Memoria: capítulos 1 y 2 y anexos al día, y versión para el tutor (sin código) | Lo pide el tutor. Introducción con el cambio de B (Kimi K3.1 Pro por OpenCode Go, solo documentos ficticios o públicos) y GitHub; resumen sin las cifras de LUNA; nueva sección 2.2.2, «Elección de los modelos», y nuevo anexo con el estudio de candidatos, la prueba de humo, la elección de Kimi, el flujo con Kimi, las medidas de LUNA y SOL 6.1; v0.14, tercera desviación, duración por intento, idioma de las exportaciones, pruebas reales y análisis de seguridad en el capítulo 2; anexos de instalación, cronología, decisiones (+15), instrucciones, validaciones, pruebas (584 métodos, 1.093 casos) e incidencias (+7). Una versión para el tutor sin lo que depende de la evaluación se quitó el mismo día: el autor prefiere una sola memoria y le envía la completa (108 páginas). Texto corrido: 10.409 palabras sin la 2.3 (hay que recortar) |
| 20-11 | Memoria: los diagramas, al día con `evaluacion-2` (sin código) | Revisados contra el código y los docs: en el despliegue, la pasarela solo con SOL, OpenCode Go (Kimi K3.1 Pro, B) como servicio externo con su propia clave, un proveedor por papel, prompts v0.14 y v0.13, y la web solo en `127.0.0.1` (navegador y Docker en el mismo equipo); en la secuencia, una línea de vida para OpenCode Go; en los estados, recuperar una versión (paso 102, que faltaba); en el alto nivel, la exportación a GitHub; en el modelo de datos, los tokens de caché de `Run`. Los anteriores, con el sufijo `-evaluacion-1`; el 23-11, el texto del capítulo 2 y del anexo del modelo de datos, alineado con ellos (falta la introducción, con SOL y LUNA) |
| 17-11 | Hito 27, paso 133: la versión congelada de la evaluación 2 | Antes de congelar: el test intermitente del runner (2 s de tiempo total con un proceso falso lento en arrancar) y los 10 de `GitHubScriptTests`, que fallaban desde PowerShell, arreglados; el del mockup no se reprodujo, pero destapó una carrera real entre las correcciones en paralelo, arreglada con un cerrojo (autor). Prueba en inglés con Kimi: la ronda de preguntas de microcare, válida a la primera, en 5,5 min y por 0,54 $ (Kimi 0,16 $); B propone 29 preguntas (LUNA 20) y aporta 7 solo suyas (LUNA 2). 1.093 tests; imagen de la API reconstruida; prompts v0.14 y v0.13; Claude Code 2.1.283. Etiqueta `evaluacion-2`, solo en local (`docs/evaluacion-2/version.md`) |
| 16-11 | Hito 26, paso 143: los prompts v0.14 | El árbitro del backlog lee las propuestas resumidas, una línea por historia con las cifras de cada criterio, y solo consulta el texto de los criterios y los requisitos; mantiene las historias pequeñas en lugar de juntarlas; un par «mismo» con cifras distintas ya no es desviación. Ajuste del autor antes de medir: casi todas las historias son «parecido», así que leer enteros los criterios de esas historias no habría cabido. Los tres backlogs que no cabían salen válidos a la primera: el de las propuestas de Kimi del paso 131, en 4,6 min y por 0,61 $; el backlog nuevo con Kimi, en 13 min y por 4,11 $* (Kimi 0,76 $* de Go). El flujo de clínicas con Kimi queda completo. A vigilar: dos de los tres árbitros llegan al límite del contexto al escribir, y en el backlog nuevo no cita 175 de 467 criterios (pueden ser repetidos). 1.093 tests. Cerrado por el autor el mismo día; al revisarlo vio criterios repetidos en la unión (el de A y el de B que dicen casi lo mismo), que se vigilan en la evaluación 2. Hito 26 completado |
| 13-11 | Hito 26, paso 142 (código): el backlog en GitHub, con tipos, tablero y comentarios | En una organización, cada nivel con su tipo de issue de GitHub (Epic, Feature, Task); los issues, en un tablero de GitHub Projects con la épica y las iteraciones; y, tras una iteración, un comentario en cada issue que cambió o se eliminó, una sola vez. Todo sigue en el script que lanza el usuario: Concilia no recibe ningún token. Probado con un `gh` falso (1.079 tests). La prueba real, empezada el mismo día y parada a medias: en la organización todo bien; encontró tres fallos que el `gh` falso no podía ver (un corte de red hacía crear issues con etiquetas, issues en el tablero sin campos y los comentarios desde Git Bash), arreglados con su test (1.083). Terminada el 16-11 en la cuenta personal: todo bien en las dos. Cerrado por el autor el 16-11, con lo de prueba borrado |
| 13-11 | Hito 26, paso 141: la marca de las historias que juntan varias de una propuesta | Una historia de la unión que junta 2 o más historias de una misma propuesta queda como discrepancia, con la explicación de la plataforma (tercera desviación del árbitro). Decisión del autor: siempre, desde 2. En los backlogs guardados serían 147 de 848 historias (17 %; en PURE, 14 de 34). 1.073 tests |
| 13-11 | Hito 26, paso 140: los textos de la plataforma en el idioma del proyecto | En un proyecto en inglés, lo que recibe el cliente sale entero en inglés: Word y PDF, Gherkin, CSV, issues de GitHub, la narrativa en la web y la comparación. Narrativa con la plantilla del paso 104 y etiquetas traducidas (decisiones del autor). El prefijo de las sugerencias, por una variable que deja igual el prompt en español. Comprobado con las exportaciones de PURE (1.071 tests) |
| 13-11 | Hito 26, paso 139: la «lectura relacionada» también en el código | Los comentarios, la descripción de la API y un script decían «opción C» y «opción A», los nombres del diseño; ahora, «lectura relacionada» y «lectura completa», como la documentación. Sin cambios de comportamiento |
| 13-11 | Hito 26, paso 138: la duración real de cada repetición | Las repeticiones de una tarea (reparaciones y reintentos) se guardaban con la hora de inicio del primer intento y todas con la duración total de la tarea. Ahora cada intento guarda la suya. La duración de cada trabajo no cambia, y las ejecuciones de antes no se corrigen (1.064 tests) |
| 13-11 | Hito 26, paso 126: el aviso de un par «mismo» separado dice dónde está el otro | El hito 25, cerrado por el autor con el backlog de Kimi pendiente de la v0.14. Cuando el árbitro deja en dos elementos lo que los embeddings ven igual, la explicación de la plataforma añade el id del elemento donde acabó el otro (antes solo su texto, que el árbitro pudo reescribir: falso aviso en LasCuarenta). En una actualización, el id que la plataforma da al nuevo. Solo cambia el texto (1.062 tests) |
| 12-11 y 13-11 | Hito 25, paso 131: el flujo de clínicas con Kimi frente a LUNA | Preguntas y catálogo a la primera, sin correcciones en B. B aporta mucho más (13 preguntas solo suyas frente a 1; solo 7 requisitos de SOL sin pareja frente a 41), con un coste para una empresa parecido (2,18 $ frente a 1,87 $ el catálogo) y casi el doble de minutos. **El backlog falla:** el árbitro de la v0.12 no cabe en 128.000 tokens con las propuestas de Kimi (140 y 105 historias), con un catálogo de solo 228 requisitos. Se arregla en la v0.14 (paso 143) |
| 11-11 y 12-11 | Hito 25, paso 130: elegir el modelo B con clínicas | **Kimi K3.1 Pro**, elegido por el autor. Aporta 13 preguntas solo suyas (Argon 8, LUNA 1). En el catálogo deja solo 6 requisitos de SOL sin pareja (Argon 37, LUNA 41), a 0,61 $ de B (Argon 2,19 $). Argon necesitó un arreglo del tiempo de espera de Claude Code (5 minutos sin bytes), y sus intentos cortados se pagaron |
| 10-11 | El CI de GitHub, de nuevo en verde (arreglo, sin cambio funcional) | Fallaba desde el 20-10 por dos tests que solo fallan en Linux: la copia de OpenAPI con saltos `\r\n` de Windows y el CSV del informe con `\n` de Linux. El documento OpenAPI usa siempre `\n` y el CSV siempre `\r\n` (RFC 4180) |
| 20-10 | Documentación de la API (fuera del plan) | Swagger UI con los 42 endpoints documentados, que se actualiza sola y que los tests mantienen completa |

## Etapas

### 1. Cimientos (28-09, hitos 0 a 2)

- **Hito 0 (antes de la conversación con Claude Code):** repositorio, herramientas, credenciales fuera del repositorio y prueba de humo de `claude -p` contra la pasarela. El autor aporta el prompt v1 del catálogo con su esquema y validador en Python.
- **Hito 1:** solución .NET con API, Core y tests; web con Vite y React; Docker Compose con `db`, `api` y `web`; PostgreSQL con EF Core; integración continua mínima.
- **Hito 2:** subida de archivos con extracción de texto de `.txt`, `.md`, `.docx` y `.pdf`.
- **Decisión:** PostgreSQL como base de datos.

### 2. El runner y los dos modelos (28-09 y 29-09, hitos 3 y 4)

- **Runner:** proceso hijo `claude -p` con el prompt por la entrada estándar, salida en stream-json, latido, tiempo máximo y veredicto final obligatorio (`VEREDICTO: {...}`). Proveedores `Fake` (para tests) y `LiteLlm`.
- **Seguridad:** entorno construido de cero para cada ejecución, `CLAUDE_CONFIG_DIR` vacío, sin heredar credenciales; la clave y la dirección de la pasarela nunca llegan a logs, eventos ni base de datos.
- **Hallazgo y cambio de criterio:** `--allowedTools` no bastaba (SOL llegó a usar `Bash`); desde entonces se pasan también `--tools "Read,Write"` y `--disable-slash-commands`. Además de cerrar el agujero, el consumo de entrada bajó mucho.
- **Hito 4:** la misma tarea a SOL y LUNA en paralelo, con consolas en vivo lado a lado.
- **Dato verificado:** ventana de 128k tokens de entrada (`CLAUDE_CODE_MAX_CONTEXT_TOKENS=128000`).

### 3. El catálogo de requisitos por lotes (29-09 a 05-10, hitos 5 y 6)

- **Hito 5:** prompt v1.2 (del autor), fragmentador y validador portados a C#, documentación dividida en lotes, hasta 5 lotes a la vez por modelo, reparación con los errores del validador y unión de los lotes. Con el ejemplo ReservaSalas, A y B dan catálogos válidos de 13 requisitos.
- **Problemas resueltos:** LUNA agotaba los 32k de salida razonando y su `Write` llegaba cortado → tope de salida a 64k y corte inmediato de una llamada a herramienta incompleta. Se verifica que la pasarela acepta más de 32k de salida.
- **Prueba con un documento técnico interno grande (v1.2):** 1.133 y 862 requisitos, más de la mitad procedentes de secciones que no son especificación, y entre el 46 % y el 72 % de la salida gastada en intentos fallidos.
- **Decisiones del autor (01-10), que dan lugar a la v1.3:**
  - A y B son independientes: el prompt no menciona al otro modelo ni al árbitro (**cambio de criterio:** antes se buscaba que «ambos modelos corten igual»);
  - ids por tipo de requisito (`RF`, `RNF`, `RA`, `RT`, `RI`); la prioridad queda fuera;
  - menos requisitos, menos preguntas y menos reparaciones, manteniendo EARS y MASTeR.
- **Catálogo v1.3 (02-10):** un requisito por capacidad con criterios de aceptación etiquetados, inventario de funcionalidades («cobertura primero»), descartes de diseño y de notas de proyecto, normalizador de la plataforma, rechazo por requisito con aceptación parcial del lote y una sola reparación. Con el documento grande: 456 y 284 requisitos (−60 % y −67 %), y la salida perdida baja al 3 % y al 10 %.
- **`docs/evolucion-prompt-requisitos.md`:** historial de versiones del prompt con *qué hace*, *resultados* y *qué mejorar*; desde el 02-10 se actualiza en cada cambio del prompt. Es material directo para la memoria.
- **v1.4 (05-10):** 255 y 214 requisitos con la mitad de tokens, pero todavía lejos de algo revisable. **Conclusión:** el límite está en el proceso por lotes; se cierra el hito 6.
- **Propuesta del catálogo v2 (hito 7, 05-10):** de arriba abajo, primero un inventario global y después requisitos por funcionalidad. El autor descarta fijar un número objetivo de requisitos. Se implementan sus validadores y la unión, pero el hito queda **aplazado** el 08-10.

### 4. Cambio de rumbo: la iteración v0 (08-10 a 09-10, hitos 8 a 12)

- **Decisión del autor (08-10):** antes de pulir el catálogo, que el flujo entero funcione con prompts muy básicos: proyecto → archivos → rondas de preguntas → catálogo → validación → backlog → validación → mockup.
- **Decisiones de la v0:**
  - preguntas, catálogo y backlog con A ‖ B → árbitro; árbitro `SS - GPT-6-SOL`, solo LLM (los embeddings, más adelante), con las propuestas anónimas y en orden aleatorio;
  - sin umbral numérico de discrepancia: el árbitro marca `discrepancia` y el usuario revisa al validar;
  - backlog épica → historia → criterios Gherkin → tarea (**cierra** la decisión abierta sobre el nivel feature);
  - el catálogo exige al menos una ronda terminada y ninguna pregunta pendiente; las fases siguientes solo ven la versión validada;
  - mockup con un solo modelo; con la suscripción del autor solo para ese rol (**cambio de criterio:** antes estaba prohibido cualquier proveedor de suscripción).
- **Hito 8:** tarea de fase genérica, ejecución A ‖ B → árbitro, estado del flujo y página por pasos.
- **Hitos 9 a 11:** preguntas (contestar, descartar, reabrir) con sugerencias de respuesta de la IA (un solo modelo, con el origen registrado: `usuario`, `ia`, `ia-editada`); catálogo y backlog como entregables que se editan y se validan en la web.
- **Primera ejecución completa con ReservaSalas (09-10).** **Hallazgo:** aceptar sin revisar las sugerencias de la IA casi duplica el catálogo y mete datos que el documento no tiene.
- **Hito 12:** mockup en un `.html` autocontenido, mostrado en un iframe aislado.
- **Hito 12b, lectura por partes (propuesta del team leader, aprobada por el autor):** la documentación ya no va dentro del prompt; el modelo la lee por tramos desde `input/` y la plataforma comprueba que no deja ninguna línea sin leer (**cambio de criterio:** sustituye «toda la documentación en una llamada»). Prompts v0.1 a v0.3: plan de lectura con `offset` y `limit` exactos e ids numerados para el árbitro.

### 5. Prueba con un documento real e interfaz (13-10, hito 14)

- **Autorización del autor** para usar un documento técnico-funcional interno («documento B»), anonimizado en la documentación.
- **Flujo completo con el documento B:** 35 preguntas, 178 requisitos, 53 historias y mockup. **Hallazgos:** leer por partes cuesta un 50 % más con documentos que caben enteros; el árbitro es el run más caro; el mockup con la suscripción gasta casi la mitad del límite de 5 horas.
- **Mockup v0.4:** se escribe por partes (base más un archivo por épica) que la plataforma junta.
- **Hito 14:** interfaz nueva con barra lateral, barra de pasos, modo oscuro y un plan de diseño propio; después, borrar proyectos, buscador, portada, lector de documentos y una pantalla de preguntas más ligera.
- **Nombre:** Concilia. Se conservan el nombre de la base de datos y del proyecto de Docker para no perder datos.

### 6. Ampliación y mockup como aplicación (14-10 y 15-10, hitos 15 y 16)

- **Hito 15:** documentación en `.xlsx`, `.csv`, `.pptx`, `.html`, `.eml`, `.msg`, `.vtt`, `.srt`, `.json`, `.yaml` y `.xml`, con vista previa por tipo. Un `.zip` en Documentos es la referencia de estilo del mockup (el modelo saca el estilo él solo y la plataforma incrusta las imágenes).
- **La web no avanza sola de paso:** solo lo cambia el usuario.
- **Árbitro con documentos grandes (prompts v0.7):** propuestas con un elemento por línea y consulta de la documentación por tramos, porque el árbitro se quedaba sin contexto.
- **Cambio de criterio:** si A o B fallan, el trabajo falla; ya no se acepta la salida de un solo modelo «sin verificación cruzada».
- **Runner más robusto:** detiene una ejecución que empieza a compactar con la salida ya escrita y acepta una salida válida escrita antes de agotar el tiempo; la consola se guarda en disco.
- **Modelos:** `SS - GPT-6.1-SOL` resulta demasiado lento en respuestas largas; se vuelve a SOL 6.0 para A, B y el mockup.
- **Mockup v0.6 a v0.9 (hito 16):** un único prototipo de toda la aplicación, construido en varias ejecuciones (diseño, una por pantalla y correcciones). La revisión del conjunto pasa a hacerla la plataforma (**cambio de criterio:** con 19 pantallas no cabía en el contexto de un modelo), se puede reanudar un mockup fallido y, en la v0.9, es una aplicación navegable con inicio de sesión y usuarios de prueba, no un índice de pantallas. Resultado con el documento C: 25 pantallas, 866 KB, unos 40 minutos; el autor lo da por bueno. Sin máximo de pantallas (aviso por encima de 25) y hasta 10 MB.

### 7. Hito 13: flujo de punta a punta y evaluación (15-10 y 16-10, completado)

- **Paso 63:** test automático del flujo completo a través de la API, de los documentos al mockup.
- **Paso 64:** informe automático por trabajo (cuánto aporta cada modelo, qué cambia el usuario al validar, tokens y tiempos) y CSV por proyecto: la base del capítulo de evaluación.
- **Paso 66:** README y documentación al día.
- **Preparación del paso 65:** dos proyectos ficticios de análisis (mediano: banco de alimentos, 7 archivos; grande: red de clínicas veterinarias, 21 archivos) en formatos variados, con contradicciones y huecos puestos a propósito como referencia para evaluar las preguntas.
- **Trazabilidad:** bitácora detallada y este fichero, recuperados de toda la conversación, en `docs/` y mantenidos al día en cada sesión.
- **Paso 65 cerrado (16-10):** flujo completo con los dos proyectos de ejemplo; resultados en `docs/resultados-paso-65/`. Mediano: 2,23 M tokens de entrada en 55 minutos, sin reparaciones. Grande: al menos 5,18 M en 105 minutos. Las 38 contradicciones y huecos se tratan como se esperaba, el mockup es el 63–70 % del coste y la unión se parece a A.
- **Primer catálogo del proyecto grande de ejemplo:** 299 y 192 requisitos, unión de 209 en 12 minutos. A raíz de él, la plataforma quita la marca `sigue` de las citas (evita una reparación), el informe avisa cuando el consumo es un mínimo (las ejecuciones detenidas no lo dan) y la consola deja de decir «Failed» al detener una ejecución con la salida ya escrita.
- **Mockup del proyecto grande de ejemplo:** 38 pantallas con las 109 historias (1,54 MB). La P34 falló por un 504 puntual de la pasarela y se recuperó al reanudar al día siguiente (16-10), aprovechando las otras 37.
- **Una tarea cada vez en toda la plataforma:** mientras se ejecuta una, la API rechaza cualquier otro lanzamiento y la web apaga los botones de lanzar y dice qué tarea está en marcha y en qué proyecto.
- **Preguntas:** botón «Aprobar todas las sugerencias» de una ronda, visible solo cuando la IA ha sugerido la respuesta de todas sus preguntas pendientes.
- **Resultados del proyecto grande de ejemplo (16-10):** el flujo completo trata como se esperaba las 26 contradicciones y huecos puestos a propósito. Pero la unión del árbitro se parece mucho a la propuesta de A, lo que abre la pregunta clave de la sección siguiente.

### 8. Hito 17: embeddings en local (19-10, completado)

- **Paso 86, servicio de embeddings en la API:**
  - **Modelo:** `paraphrase-multilingual-MiniLM-L12-v2` en fp32 (decisión del autor, frente al cuantizado), con ONNX Runtime y su tokenizador SentencePiece, dentro de la API.
  - **Cómo se calcula:** el vector de un texto es la media de los vectores de sus tokens, como en sentence-transformers, y la similitud entre dos textos es el coseno de sus vectores.
  - **De dónde sale el modelo:** la imagen de Docker lo descarga al construirse, con el commit de Hugging Face fijado y su SHA-256 comprobado. En marcha no envía nada fuera.
- **Comprobado frente a Python:**
  - con 14 textos de prueba, los mismos ids de tokens que Hugging Face y una diferencia máxima de 9,4·10⁻⁷ con los vectores de sentence-transformers;
  - el mismo requisito en español y en inglés da 0,84–0,89, y requisitos distintos, 0,06–0,29;
  - 500 textos tardan unos 6 s en CPU.
- **Para la memoria, en palabras sencillas:**
  - **Qué se calcula:** un embedding convierte un texto en 384 números que sitúan su significado en un «mapa». Las frases que dicen lo mismo quedan cerca aunque no compartan palabras ni idioma.
  - **Cómo se comprobó:** este modelo se usa normalmente desde Python, con las bibliotecas de sus autores (sentence-transformers). Se calcularon en Python los vectores de 14 frases de prueba, y el código en C# de la plataforma da los mismos números, con diferencias de menos de una millonésima.
  - **Qué demuestra:** la implementación es fiel al modelo original.
  - **Es repetible:** la comprobación es un test automático, y la referencia se puede regenerar con `tests/fixtures/embeddings/generar_referencia.py`.
- **Decisión del autor:** los tests que necesitan el modelo (470 MB, fuera de git) se saltan si no está, también en GitHub Actions.

- **Paso 87, emparejamiento de A y B por significado (sin LLM):**
  - **Cómo funciona:** cada elemento de A se compara con todos los de B (y al revés) y se une con el más parecido. Según la similitud, el par es «lo mismo», «parecido» o «distinto»; varios elementos pueden unirse con el mismo, como hace el árbitro. Endpoint `GET /jobs/{id}/matching`.
  - **Decisión del autor: dos umbrales,** no uno. Por debajo del bajo, el elemento solo está en su propuesta; entre los dos, se parece pero no es lo mismo, y es la franja candidata a «discrepancia grave» en el paso 88.
  - **Decisión del autor: cómo calibrarlos (opción D)** entre cuatro opciones:
    - A, un árbitro; B, el consenso de varios árbitros; C, una muestra etiquetada por el autor; D, C y B juntas;
    - se descartó usar solo el árbitro porque sería circular: los embeddings sirven para comprobar al árbitro y no se pueden calibrar con él;
    - en la D, el criterio del autor fija los umbrales y el consenso de los árbitros los comprueba;
    - solo con proyectos ficticios.
  - **Muestra:** 48 pares de los proyectos ficticios, 8 por tramo de similitud, etiquetados a mano por el autor como «mismo» (9), «parecido» (17) o «distinto» (22), sin ver la similitud ni lo que hizo el árbitro.
  - **Decisión del autor (19-10-2026): «lo mismo» desde 0,90 y «parecido» desde 0,70.** Los intervalos con más aciertos eran 0,89–0,92 y 0,70–0,72. Así se cierra la elección de los umbrales; cómo marcan la discrepancia grave se decide en el paso 88.
  - **Resultados** (`docs/calibracion-embeddings/resultados.md`):
    - **Frente al criterio del autor:** coinciden en 37 de 48 pares con las tres etiquetas (77 %). Por fase, preguntas 17 de 18, historias 12 de 16 y requisitos 8 de 14.
    - **Frente al consenso de los árbitros de clínicas** (5 arbitrajes del catálogo y 6 de las preguntas): de lo que juntan casi todos los árbitros, los embeddings ven «mismo o parecido» el 99 % en el catálogo y el 82 % en las preguntas. Lo que los árbitros dejan separado en el catálogo cae casi siempre en la franja «parecido», la franja dudosa.
    - **El árbitro frente al criterio del autor (resultado nuevo):** juntó los 9 pares que el autor marcó como «mismo» y solo 2 de los 22 «distintos». Junta también 12 de los 17 «parecidos», conservando el detalle de cada uno.
    - **Acuerdo por elemento con el árbitro** («¿está también en la otra propuesta?») en los 9 trabajos originales de los proyectos ficticios: 89 %.
  - **Cambio de criterio:** un elemento cuenta como presente en la otra propuesta si su par es «mismo» o «parecido», no solo «mismo», porque los datos muestran que el árbitro también junta lo parecido.
  - **Dónde fallan los embeddings:** con textos que comparten casi todas las palabras pero dicen otra cosa (similitud de 0,91 con dos requisitos que el autor vio distintos), y con lo mismo dicho en estilo telegráfico (0,69 con dos que el autor vio iguales).
- **Para la memoria, en palabras sencillas:**
  - **Qué se hizo:** la plataforma compara sola, sin preguntar a ningún modelo de IA, qué propuso cada modelo y decide qué dicen lo mismo.
  - **Cómo se eligió el criterio:** para saber desde qué parecido dos textos «dicen lo mismo», el autor clasificó a mano 48 pares sin ver los números, y se eligieron los umbrales que mejor coinciden con su criterio (0,90 y 0,70).
  - **Qué se comprobó:** que el resultado coincide con lo que deciden casi todos los árbitros.
  - **Resultado añadido:** de paso, se midió por primera vez al árbitro contra un criterio humano. Junta todo lo que el autor ve igual y casi nada de lo que ve distinto.

- **Paso 88, árbitro con embeddings (prompts v0.10):**
  - **Cómo funciona:** antes de llamar al árbitro, la plataforma empareja las dos propuestas y le da el resultado en `input/emparejamiento.txt` (`1:RF-003 2:RF-001 mismo 0.94`). El árbitro parte de ahí: los «mismo» se unen, los «parecido» los decide él, y los «sin par» siguen las reglas de siempre. Es el diseño original del TFG.
  - **Decisiones del autor, entre las opciones que se le explicaron:**
    1. **El emparejamiento es orientativo, no obligatorio:** el árbitro puede apartarse si la fuente lo justifica, y la plataforma le enseña al usuario dónde lo hizo. Se descartó obligarlo, porque los embeddings también se equivocan, y pasarlo solo como pista, porque no se comprobaría nada.
    2. **Qué marca la «discrepancia grave»** (cierra la decisión abierta desde el principio): lo que el árbitro hace en contra de los números, es decir, unir algo que no tiene nada «mismo» ni «parecido» en la otra propuesta o dejar separado un par «mismo». Se suma a la discrepancia que marca el propio árbitro, que se mantiene porque los embeddings no ven contradicciones («1 hora» y «24 horas» salen «mismo»). Se descartó marcar toda la franja «parecido»: habrían sido 91 de 209 requisitos en el catálogo grande.
    3. **Las preguntas reciben el emparejamiento sin marcar nada:** no tienen discrepancia, y las desviaciones solo se cuentan en el informe.
  - **Estimación con los trabajos de antes:** entre 0 y 10 discrepancias de la plataforma por trabajo, y 21 en el backlog del proyecto grande.
  - **Cambio de criterio:** sustituye al «árbitro solo con el LLM» de la iteración v0 (08-10-2026).
  - **Prueba real (19-10-2026, lanzada por el autor):** 3 nuevos arbitrajes de SOL v0.10 sobre las mismas propuestas del catálogo de clínicas.
    - **La unión es más estable:** 202, 213 y 222 requisitos, frente a 209, 220 y 291 con la v0.9. Con 3 ejecuciones por versión es una señal, no una prueba.
    - **Las desviaciones no bajan:** unas 8 por ejecución, frente a las 7 que la plataforma habría marcado en la v0.9. El árbitro discrepa de los números en los mismos puntos aunque los tenga delante, así que son diferencias de criterio, y tiene sentido que las revise el usuario.
    - **Ninguna discrepancia del propio árbitro:** lo que el usuario revisaría (unos 8 de 212 requisitos) sale todo de la plataforma.
    - **Fiabilidad:** una de las tres ejecuciones necesitó una reparación. El primer intento agotó sus turnos sin escribir la salida, con unos 1,15 M tokens de entrada.
    - **Sin dato de consumo:** las ejecuciones válidas se detuvieron al compactar, igual que en el experimento.
- **Para la memoria, en palabras sencillas:** ahora el árbitro no empieza de cero. La plataforma le dice primero qué elementos de los dos modelos se parecen, con un criterio fijo y medido. El árbitro decide y redacta, y si contradice a los números, el usuario lo ve y lo revisa.

### 9. Hito 18: fiabilidad y calidad (19-10; completado el 22-10 con su prueba real)

- **Paso 89, correcciones automáticas de formato:**
  - **Por qué:** como árbitro del catálogo, LUNA terminó 2 de 6 intentos, y todos sus fallos fueron de formato, no de criterio. Cada uno obliga a una reparación, que en un catálogo grande es cara o no cabe en el contexto.
  - **Decisión del autor:** que la plataforma corrija sola, con un aviso, los errores con una única solución evidente, como ya hacía con las claves repetidas y la marca `sigue`:
    - una cita que es un número de línea pasa a ser el fragmento de esa línea, si es del mismo documento;
    - un id cuyo prefijo no coincide con su tipo hace renumerar el catálogo por tipo;
    - un elemento olvidado por el árbitro se añade donde está su par «mismo» del emparejamiento (aprovecha el paso 88);
    - una pantalla del mockup escrita como documento entero se queda solo con su contenido.
  - **Decisión del autor: los prompts no cambian en este paso,** para poder medir el efecto de las correcciones por separado (los del árbitro acababan de cambiar en la v0.10).
  - **Fuera de este paso:** el JSON mal formado y la salida cortada por tamaño, que no tienen arreglo mecánico (paso 90, reparar editando).
  - **Cierra** dos decisiones abiertas: corregir las citas que son números de línea y quitar las etiquetas de documento de las pantallas.
- **Para la memoria, en palabras sencillas:** algunos errores de los modelos son como erratas: tienen una sola corrección posible. En lugar de pedir al modelo que repita todo el trabajo, la plataforma los corrige sola y deja constancia de que lo hizo.

- **Coste en tiempo y dinero (petición del autor):** los cambios se justifican también por lo que cuestan.
  - **Precios** de la pasarela (captura del autor), en dólares por millón de tokens: SOL 2 de entrada y 10 de salida; LUNA 0,10 y 0,50, es decir, 20 veces más barata.
  - **Paso 95, estimar las ejecuciones sin dato:** muchas ejecuciones grandes no tienen consumo, porque la plataforma las detiene antes de que Claude Code lo dé.
    - La plataforma reconstruye, a partir de la consola guardada, cuánto creció el contexto turno a turno (cada Read con su tramo, cada Write y las compactaciones), y lo convierte en tokens con dos coeficientes ajustados en las 125 ejecuciones que sí tienen dato.
    - Error sobre el total, estimando cada ejecución sin ella: −0,7 % en el mockup y −3,5 % en las fases.
  - **Tiempo de los embeddings:** el de reloj y el de CPU se guardan con cada arbitraje. El catálogo grande tarda unos 13 s (54 s de CPU) y 0 $.
  - **Tablas** en `docs/costes/costes.md`, que se regeneran con `scripts/evaluacion/costes.cs`.
  - **Resultados:**
    - el flujo completo cuesta 22,25 $ y 105 minutos en el proyecto grande, y 8,76 $ y 55 minutos en el mediano;
    - el mockup es el 69–74 % del coste;
    - B (LUNA) es el 0,5 % del coste del flujo grande, así que la verificación cruzada con un modelo barato añade muy poco;
    - un arbitraje v0.10 a la primera cuesta unos 1,40 $, frente a 1,58–1,98 $ con la v0.9.
  - **Para la memoria, en palabras sencillas:** cada cambio se puede defender con lo que cuesta. Cuando falta el dato, se estima con un método comprobado contra los casos en que sí se conoce.

- **Pasos 90 a 94** (decisiones del autor del 19-10-2026, todas como recomendaba Claude, entre las opciones que se le explicaron con datos):
  - **90, reparar editando (prompts v0.11):** la reparación ya no lleva pegada la salida anterior ni la reescribe entera. La salida se queda en su fichero, revisada y con un elemento por línea; cada error dice su línea, y el modelo corrige solo esas líneas con Edit. Ataca los dos fallos de LUNA que no se podían arreglar: la reparación que no cabía en 128k y la reescritura cortada por el tope de salida.
  - **91, trabajos interrumpidos:** al arrancar, la API cierra como fallidos los trabajos que un reinicio dejó a medias, sin relanzarlos, y un mockup interrumpido se puede reanudar.
  - **92, compactar sin escribir:** una ejecución que compacta por segunda vez sin haber escrito su salida se detiene y se repite una vez desde cero. El caso real costó 1,15 M tokens (unos 2,5 $) sin escribir nada; su repetición sí escribió.
  - **93, sugerencias prudentes (prompts v0.11):**
    - «Aprobar todas» solo aprueba lo que sale de la documentación;
    - una decisión del cliente se sugiere como «A decidir por el cliente» con las opciones;
    - el catálogo marca, sin bloquear, los requisitos que se apoyan en una suposición de la IA aceptada tal cual.
  - **94, estilo del mockup:** sin `.zip`, cada proyecto recibe una de 8 direcciones de estilo, que el modelo adapta al sector.
  - **Pendiente:** las pruebas reales, que lanza el autor: el flujo completo del proyecto grande sin errores internos ni reparaciones que no caben, y dos mockups sin `.zip` con estilos distintos.
- **Prueba real (en curso, 20 a 22-10-2026):** flujo completo en un proyecto nuevo con los ficheros del proyecto grande de ejemplo.
  - **Preguntas:** 0,94 $, frente a 2,31 $ con la v0.9. Las 63 sugerencias salen como suposición, 40 de ellas «A decidir por el cliente».
  - **El primer catálogo falló por un error del paso 92:** contaba avisos de compactación en lugar de compactaciones. Se corrigió el 20-10.
  - **El segundo catálogo terminó:** 235 requisitos, 12 discrepancias (todas de la plataforma) y 55 marcados como suposición.
  - **Las reparaciones editando de LUNA y del árbitro funcionan:** la del árbitro de un catálogo grande, que antes no cabía, gastó 4.700 tokens de salida.
  - **Coste del catálogo:** unos 3,9 $, frente a 2,70 $, porque el árbitro consulta casi toda la documentación. Queda como mejora del prompt.
  - **Backlog (22-10):** 121 historias en 13 épicas, sin reparaciones, 8 minutos y 1,67 $ (antes 1,43 $). 17 discrepancias, 16 de ellas de la plataforma. El autor lo validó sin cambios.
  - **Hallazgo del backlog:** el árbitro conserva las historias, pero recorta los criterios de aceptación cuanto más grande es el backlog: en el proyecto grande deja uno por historia (121 de los 237 que proponía A). Queda como mejora prioritaria del prompt del árbitro del backlog.
  - **Error de medida corregido (22-10):** los trabajos que cerró `InterruptedJobs` (paso 91) duraban hasta el arranque que los cerró, días después; un mockup que trabajó 12 minutos contaba 101 horas. Ahora duran hasta su última ejecución. En marcha desde la reconstrucción del 22-10 (10:05); las tablas de coste ya salen bien.
  - **Mockup (22-10):** 40 pantallas con las 121 historias, todas a la primera, sin reparaciones ni compactaciones; 17,15 $ y 52 minutos (antes 15,46 $ y 73). Cuesta lo mismo por pantalla (0,43 $) y sigue la dirección de estilo asignada («cálida y cercana»). El autor: «muy buena pinta».
  - **Mockup del banco de alimentos (22-10):** con el mismo backlog de 45 historias, 24 pantallas a la primera, sin reparaciones ni compactaciones; 7,23 $ y 20 minutos (antes 20 pantallas, 6,48 $ y 36). Sigue su dirección, «institucional y sobria»: menú lateral oscuro, azul petróleo, fondo gris claro y tablas. Distinto del de clínicas.
  - **Hito 18 completado (22-10):** se cumplen las dos condiciones, el flujo completo sin errores internos ni reparaciones que no caben y estilos distintos sin `.zip`.
  - **Mejoras que deja la prueba** para la próxima versión de los prompts: que el árbitro consulte menos documentación y que no pierda criterios de aceptación en los backlogs grandes.
- **Para la memoria, en palabras sencillas:** el hito 18 hace la plataforma más robusta frente a los fallos de los modelos (corrige lo que tiene una sola corrección, repara cambiando solo lo que está mal y no malgasta ejecuciones perdidas). También la hace más honesta con el usuario: no da por buena una suposición sin que la mire, y los prototipos no salen todos iguales.

### 9b. Hito 18b: el árbitro tras la prueba real (22-10, hecho)

- **Por qué:** la prueba real de la v0.11 dejó dos mejoras: el árbitro del catálogo consulta casi toda la documentación (34 tramos, compacta y se repite) y el del backlog se queda con un criterio por historia, porque el contexto se le llena al leer y el backlog entero tiene que caber en una respuesta de 64.000 tokens.
- **Paso 107 (prompts v0.12):** el árbitro del catálogo recibe `input/fuentes.txt`, con los fragmentos que citan los requisitos que tiene que decidir (sin par «mismo», o «mismo» con cifras distintas), en lugar de la documentación entera.
- **Paso 108 (prompts v0.12):** el árbitro del backlog cita por su id los criterios y las tareas que conserva tal cual (`1:CA-012`) y escribe enteros solo los que combina; la plataforma pone el texto, numera y avisa de cuántos no cita.
- **Medido el 22-10** con un nuevo arbitraje del catálogo y otro del backlog de clínicas, con SOL y las mismas propuestas:
  - **catálogo:** 298 líneas de documentación consultadas en lugar de 1.242, a la primera (antes, tres intentos), 1,43 $ en lugar de 3,20 $ y 7 minutos en lugar de 11,5. La unión, 277 requisitos, es más atómica: separa, por ejemplo, el cambio de plan al año y a los ocho años, que la v0.11 había juntado. La plataforma marca 44 desviaciones, casi todas falsas, porque los embeddings no distinguen «un año» de «ocho años»;
  - **backlog:** 239 criterios en lugar de 121, 152 historias en lugar de 121 y 153 tareas, por 1,23 $ en lugar de 1,05 $. Cita por su id 238 criterios y escribe entero uno.
- **Mejoras que deja:** no marcar como desviación un par «mismo» con cifras distintas, repetir el arbitraje del catálogo para ver la variación, y que el árbitro no lea su conversación guardada después de compactar.
- **Para la memoria, en palabras sencillas:** en vez de darle al árbitro toda la biblioteca, la plataforma le da solo las páginas que tiene que comprobar.

### 10. Hito 19: exportar los entregables (20-10 y 22-10, hecho)

- **Paso 96, el catálogo a Word y PDF** (decisiones del autor, todas como recomendaba Claude):
  - **Contenido:** una portada con el estado, una sección por tipo y, en cada requisito, su texto, notación, obligatoriedad, fuentes y preguntas por id. El texto de los fragmentos y las preguntas con su respuesta van en dos anexos, una sola vez cada uno, para que el documento sea corto y siga siendo trazable.
  - **Borrador:** también se puede exportar, con «BORRADOR» en la portada y en el pie de cada página.
  - **Marcas:** sí «Suposición de la IA» y «Discrepancia sin revisar», que importan a quien lee; no el origen A/B ni la explicación del árbitro, que son internos y tendrán su vista en el hito 20.
  - **Librerías:** Word con DocumentFormat.OpenXml (MIT), que ya se usaba para leer `.docx`. PDF con MigraDoc, que lleva la fuente de la web (IBM Plex Sans, OFL) porque el contenedor no tiene fuentes. Descartadas QuestPDF (gratis solo para empresas con menos de 1 M$ de ingresos, el mismo problema que JsonSchema.Net), convertir con LibreOffice (unos 500 MB más en la imagen) e imprimir desde el navegador (no se puede comprobar con tests).
  - **Cambio de licencia encontrado al implementarlo:** PDFsharp y MigraDoc pasaron a AGPL-3.0 en la versión 6.5.0, del 14-10-2026. **Decisión del autor:** quedarse en la 6.2.4, la última MIT, fijada en el proyecto para que no se actualice.
  - **Comprobado:** el `.docx` pasa el validador de OpenXml sin errores y Word lo abre; el PDF se vuelve a leer con PdfPig. Un catálogo de 250 requisitos sale en unos 20 ms en Word y 0,3 s en PDF.
- **Paso 97, el backlog a Gherkin (22-10):**
  - **Decisiones del autor:** palabras clave en inglés con el texto tal cual, y todos los ficheros en un `.zip`.
  - **Forma:** un fichero por épica; cada épica es una `Feature`, cada historia una `Rule` (con su «Como… quiero… para…» y sus tareas) y cada criterio de aceptación un `Scenario`. Los ids van como etiquetas, para que una herramienta de pruebas pueda filtrar por historia o por requisito.
  - **Comprobado con el analizador oficial de Cucumber** (MIT), cada fichero antes de entregarlo. Al probarlo apareció algo que no se esperaba: el analizador no rechaza nunca una línea de texto libre, pero algunas cambian el sentido sin avisar (una línea que empieza por `Scenario:` crea un escenario de más). La plataforma las protege.
- **Paso 98, el backlog a CSV (22-10):**
  - **Decisiones del autor:** un CSV para cada herramienta, porque cada una espera otras columnas, y en Azure DevOps el proceso Agile (épica, historia de usuario y tarea), el que trae por defecto.
  - **Jira:** cada fila tiene un número y el número de su padre (la épica de una historia, la historia de una subtarea). La descripción de la historia lleva su narrativa, los criterios en Gherkin y los requisitos que cubre.
  - **Azure DevOps:** el título de cada elemento va en la columna de su nivel (Title 1, 2 o 3), y los criterios en su campo propio, *Acceptance Criteria*.
  - **En los dos,** los ids de Concilia van como etiquetas, para poder volver de cada elemento a su origen.
  - **Importado en Jira (23-10, autor):** el CSV del backlog de clínicas v0.11 entra en un Jira Cloud real con su jerarquía (épica → historia → subtarea), los acentos, la descripción con los criterios en Gherkin y las etiquetas con los ids, sin errores. El importador para quien no es administrador admite 250 elementos por fichero: creó 251 de 255, y las 4 subtareas que faltaban entraron con un segundo CSV. **Mejora posible, sin decidir:** que Concilia reparta el CSV en ficheros de 250 elementos como máximo, por épicas completas.
  - **Azure DevOps:** no se prueba en un Azure DevOps real. El autor da el hito 19 por cerrado el 23-10-2026.
- **Para la memoria, en palabras sencillas (CSV):** el backlog que sale de la plataforma se puede cargar de una vez en las dos herramientas de gestión de proyectos más usadas, con la estructura de épicas, historias y tareas ya montada.
- **Para la memoria, en palabras sencillas (Gherkin):** los criterios de aceptación salen en el formato que leen las herramientas de pruebas automáticas, de modo que el equipo de desarrollo puede usarlos como punto de partida de sus pruebas sin copiarlos a mano.
- **Para la memoria, en palabras sencillas:** lo que genera la plataforma ya no se queda dentro de la web. El catálogo se descarga como un documento normal, que se puede enviar al cliente, y cada requisito sigue diciendo de qué parte de la documentación sale y en qué respuesta del cliente se apoya.

### 11. Hito 20: trazabilidad visual y comparación de A, B y el árbitro (22-10, hecho)

- **Paso 99, la trazabilidad (22-10):** el autor dejó las decisiones a Claude.
  - **Dónde:** un panel lateral que se abre con «Trazabilidad» en cada requisito del catálogo y cada historia del backlog. Dentro del panel se pasa de un requisito a una historia que lo cubre, y de ahí a otro de sus requisitos, con «Volver», sin salir del paso ni perder lo que se está editando.
  - **Qué enseña:** desde un requisito, el texto de cada fragmento que cita (con su documento y su sección), cada pregunta con su respuesta y las historias que lo cubren. Desde una historia, sus requisitos y, a través de ellos, sus fragmentos y preguntas, cada uno una vez y con los requisitos que lo citan. Marca lo citado que no existe: un fragmento escrito a mano que no está en la documentación, o una historia que cita un requisito que ya no está en el catálogo.
  - **Datos:** los que ya había, sin guardar nada nuevo. Se construye con el mismo contenido que las exportaciones del hito 19, así que el panel y el Word dicen lo mismo. Enseña lo guardado, así que el botón se oculta mientras hay cambios sin guardar.
  - **Fuera, por ahora:** una vista de matriz de todo el catálogo (cuántas fuentes, preguntas e historias tiene cada requisito).
- **Para la memoria, en palabras sencillas:** de cualquier requisito se llega en un clic a la frase exacta de la documentación de la que sale y a la respuesta del cliente en que se apoya, y de cualquier historia, a los requisitos que la justifican. Es lo que permite a un analista comprobar que nada de lo generado se lo ha inventado la IA.

- **Paso 100, la comparación de A, B y el árbitro (22-10):** decisiones del autor, todas como recomendaba Claude.
  - **Qué se ve:** en «Ejecuciones», bajo el informe de cada trabajo con árbitro, una tabla de tres columnas, A | árbitro | B. Cada fila es un elemento de la unión con lo que juntó de cada modelo, un elemento descartado con el motivo del árbitro o algo que el árbitro no clasificó. Junto a cada elemento de A y de B, lo más parecido de la otra propuesta según los embeddings («mismo», «parecido» o «distinto», con la similitud). Se marcan las filas en las que el árbitro no coincide con los embeddings, y se puede filtrar y buscar.
  - **Informe y CSV:** junto a las cifras del árbitro, las de los embeddings: lo que solo está en A, lo que solo está en B y el porcentaje de elementos en que coinciden con el árbitro.
  - **El cálculo, una sola vez:** la parte lenta (los embeddings) se guarda con cada trabajo, sin los umbrales ni el árbitro, que se aplican al usarla. Los trabajos nuevos la guardan al arbitrar, donde ya se calculaba; los antiguos, la primera vez que se pide (unos segundos cada uno). Si cambia el modelo de embeddings, se recalcula.
- **Para la memoria, en palabras sencillas (paso 100):** en cada trabajo se ve, elemento por elemento, qué propuso cada modelo y qué hizo el árbitro con ello, y al lado lo que dice una medida independiente del árbitro (la cercanía de significado). Así se puede comprobar, caso por caso, si el árbitro ha juntado lo que es igual y separado lo que es distinto.

### 12. Hito 21: historial de versiones de los entregables (23-10, cerrado el 26-10)

- **Paso 101, guardar cada versión (23-10):** decisiones del autor, todas como recomendaba Claude.
  - **Qué se guarda:** cada vez que el catálogo, el backlog o el mockup se genera, se guardan cambios o se valida, una copia entera, con su número, su origen (generada, editada, validada), su estado, el trabajo del que sale y la fecha. Del mockup, también su página. Un guardado que no cambia nada no crea versión, ni tampoco reabrir. Se guardan todas.
  - **Lo que ya había:** cada entregable que existía antes del historial recibe su primera versión al arrancar la API («anterior al historial»). La copia de trabajo no cambia, así que las exportaciones, la trazabilidad, la comparación y el informe siguen igual.
  - **Dónde se ve:** «Historial de versiones», plegable, en el catálogo, el backlog y el mockup, con la versión actual marcada.
- **Para la memoria, en palabras sencillas:** antes, generar de nuevo o editar un entregable borraba el anterior para siempre; ahora cada estado por el que pasa queda guardado con su fecha y su motivo, como el historial de un documento compartido.
- **Paso 102, ver, comparar y volver (23-10):** decisiones del autor como recomendaba Claude.
  - **Ver:** cada versión anterior se abre en un panel lateral, solo para leer; la de un mockup, en una pestaña aparte.
  - **Comparar:** de la versión a lo que hay ahora, los requisitos o historias iguales, modificados (como eran y como son), añadidos y borrados. Se emparejan por su contenido, igual que en el informe de cambios del usuario, porque los ids se renumeran al guardar.
  - **Volver:** el entregable recupera esa versión en borrador, aunque estuviera validada, porque las respuestas pueden haber cambiado; hay que validarlo de nuevo. Es una versión nueva, así que la que había queda en el historial y se puede deshacer. Los pasos siguientes quedan desactualizados, como al generarlo.
  - **Desactualizada:** cada versión recuerda si algo en lo que se basaba cambió después; al volver a ella, vuelve su aviso.
- **Para la memoria, en palabras sencillas (paso 102):** si una nueva generación sale peor o una edición se equivoca, se compara con lo anterior y se recupera en un clic, sin perder nada: también lo que se deja atrás queda guardado.

### 13. Hito 22: iteraciones del proyecto (diseño y pasos 109 a 116, 26-10 a 03-11)

- **El problema:** cuando a un proyecto ya analizado le llega documentación nueva, hoy solo se puede generar todo de nuevo. Se pierde lo que el usuario editó y validó, y se paga otra vez todo el análisis.
- **La idea del autor:** la documentación se agrupa en iteraciones («Iteración 1», «Iteración 2»…, con nombre), que se cierran con «Cerrar documentación». En preguntas, catálogo y backlog se elige entre rehacerlo con todas o trabajar solo sobre las iteraciones marcadas, y cada elemento dice de qué iteración viene y qué cambió y por qué. El mockup se sigue generando con todo.
- **Decisiones del autor (26-10-2026), con las propuestas de Claude que aprobó:**
  - con una iteración abierta no se lanzan las fases; solo se reabre la última, y reabrirla desactualiza como subir un archivo;
  - ids estables en el catálogo y el backlog: hasta ahora se renumeraban al guardar, y sin ids estables no se puede seguir un requisito de una iteración a otra;
  - la iteración de cada elemento la calcula la plataforma por sus fuentes, no el modelo;
  - la **lectura relacionada** (en el diseño, opción C): obligatoria la documentación nueva y los fragmentos antiguos que se le parecen según los embeddings; el resto, consultable. Se eligió frente a la lectura completa (A, cada vez más caro) y frente a «solo lo nuevo» (B, puede pasar por alto contradicciones con lo antiguo);
  - la actualización es un conjunto de cambios (nuevos, modificados y eliminados, con motivo), y lo que modifica o elimina la IA es una propuesta que el usuario revisa antes de validar;
  - una respuesta del cliente nunca se reescribe: si la nueva documentación la contradice, se crea una pregunta nueva enlazada;
  - actualizar el catálogo exige el catálogo validado, una ronda de preguntas sobre las iteraciones elegidas y ninguna pendiente;
  - el hito va antes de la evaluación, que pasa a ser el hito 23.
- **Requisito del autor:** nada de lo que ya funciona deja de funcionar. Los modos de siempre usan exactamente el mismo prompt y las mismas entradas (lo comprobará un test), los proyectos existentes pasan a una «Iteración 1» cerrada y lo único que cambia a la vista es la numeración estable y el clic de cerrar la documentación.
- **Paso 109, iteraciones en Documentos (26-10):** tabla de iteraciones y la iteración de cada archivo; los documentos se suben a la iteración abierta, y mientras esté abierta (con algún documento) no se lanzan rondas, sugerencias, catálogo ni backlog. Solo se reabre la última, y reabrirla desactualiza como subir un archivo. La «Iteración 1» de los proyectos que ya existen se crea al arrancar la API y no en la migración, para poder probarla: un test comprueba que el proyecto da los mismos documentos, con la misma numeración, y el mismo flujo que antes. Tres huecos del plan, decididos por el autor: se puede eliminar una iteración creada por error (la última, abierta y vacía); un proyecto existente sin documentos recibe la «Iteración 1» abierta; y el catálogo v1.4 experimental y el nuevo arbitraje no se bloquean. Los prompts y las entradas de las fases no cambian.
- **Paso 110, ids estables (26-10):** al guardar el catálogo o el backlog, cada requisito, historia, criterio y tarea conserva su id; lo nuevo toma el siguiente número de su tipo, borrar deja un hueco y cambiar el tipo de un requisito le da un id nuevo. Un número ya dado en el historial del borrador no se vuelve a dar, para que un id nombre siempre lo mismo. Generar desde cero sigue numerando seguido, y la regla `ID-SEQ` (ids seguidos) solo se aplica a lo que escriben los modelos. Es la base para decir «RF-012, modificado en la iteración 2».
- **Paso 111, la iteración de cada elemento (26-10, revisado por el autor en el navegador):** la plataforma calcula de qué iteración sale cada pregunta (sus fuentes), cada requisito (sus fuentes y preguntas) y cada historia (sus requisitos), sin coste de modelos y también para lo que añade el usuario a mano; como un elemento puede apoyarse en varias, cada uno tiene una lista. La web lo muestra, con un filtro, en cuanto el proyecto tiene más de una iteración, y también en el panel de trazabilidad. Cada catálogo, backlog, mockup y versión guarda qué iteraciones incluye, y la web avisa de las cerradas que le faltan. Word y PDF dicen la iteración de cada requisito, y los CSV de Jira y Azure DevOps llevan la etiqueta `iteracion-N`.
- **Paso 112, preguntas centradas (26-10; revisado por el autor en el navegador el 27-10):** antes de tocar nada, un test guarda lo que da la v0.12 (prompt y ficheros de cada fase) y vigila que los modos de siempre no cambien. El tope de lo relacionado se midió con clínicas (con un documento nuevo, una decena de fragmentos y unos cientos de tokens; con una tanda de 11, 90 fragmentos y unos 2.400) y el autor lo fijó en 20.000 tokens. Los prompts v0.13 los revisó el autor antes del código: el catálogo validado llega como requisitos relacionados de lectura obligatoria. Una ronda centrada lee lo nuevo, lo anterior que se le parece y los requisitos validados relacionados; pregunta lo nuevo y las contradicciones (con una pregunta nueva enlazada, porque una respuesta nunca se reescribe) y propone revisar las pendientes: la reformulación se aplica con su historial, y «resuelta» y «obsoleta» las decide el usuario.
- **Paso 113, actualizar el catálogo (27-10, revisado por el autor en el navegador):** con el catálogo validado y una ronda sobre la iteración nueva, los dos modelos proponen solo los cambios que pide lo nuevo: requisitos nuevos, modificados y eliminados, cada uno con su motivo. El árbitro los une; la plataforma alinea por id las modificaciones y eliminaciones y avisa si un «nuevo» ya estaba en el catálogo. Lo nuevo se añade con el siguiente número de su tipo; lo modificado o eliminado queda como propuesta que el usuario acepta o rechaza antes de validar, y cada requisito guarda su historial. Lo que el usuario había editado se conserva, porque los cambios se aplican sobre su copia de trabajo.
- **Paso 114, actualizar el backlog (27-10, revisado por el autor en el navegador):** antes de llamar a los modelos, la plataforma compara el catálogo del que salió el backlog con el validado ahora y calcula, sin IA, qué requisitos cambiaron, cuáles se eliminaron y cuáles son nuevos sin historia, y qué historias se ven afectadas. Los modelos solo trabajan sobre eso: historias nuevas, modificadas (conservando por su id los criterios y tareas que siguen valiendo) y eliminadas. Como en el catálogo, lo nuevo se añade y lo modificado o eliminado lo acepta o rechaza el usuario, con el historial de cada historia.
- **Paso 115, desde cero frente a lo anterior (27-10, revisado por el autor en el navegador):** cuando se genera el catálogo o el backlog desde cero sobre uno anterior, la plataforma compara cada elemento nuevo con la versión de justo antes, por significado y con los mismos umbrales que entre A y B, y lo marca como igual, cambiado o nuevo; lo de antes que no aparece se lista como desaparecido. No cuesta tokens: los embeddings se calculan en local, una vez por trabajo. Las cifras van al informe y al CSV, y son las que medirá el paso 116 para comparar actualizar con empezar de cero.
- **Paso 116, prueba real (27-10 y 03-11; detalle en `docs/resultados-paso-116/README.md`):**
  - **Qué se probó:** Claude escribió una segunda iteración de clínicas, de 6 documentos con 18 cambios puestos a propósito, y una hoja de respuestas del cliente. Con ellas ejecutó por la API, a petición del autor, los dos caminos sobre el mismo proyecto: actualizar y empezar desde cero. También probó una ronda que lo lee todo (lectura completa) frente a la centrada (C).
  - **Detección:** las dos rondas detectan las 8 preguntas esperadas y enlazan a su respuesta las 4 que la contradicen, y los dos catálogos recogen los 14 cambios.
  - **Lo validado que se conserva:** actualizar deja idénticos el 91 % de los requisitos y el 95 % de las historias; desde cero, ninguno, aunque por significado el catálogo diga casi lo mismo.
  - **Coste:** no baja (5,85 $ frente a 5,44 $), porque actualizar consulta mucho lo anterior. Con una iteración tan pequeña, leerlo todo (0,95 $) salió más barato que la lectura relacionada (1,67 $).
  - **Un fallo del paso 112, arreglado:** las preguntas enlazadas a una respuesta se rechazaban siempre.
- **Paso 123, la lectura relacionada con una documentación grande (03 y 04-11):** con un documento público de PURE de unos 96.000 tokens, en inglés, partido en dos iteraciones, leerlo todo no cabe en el contexto de 128.000 tokens: A y B se detienen sin escribir, también al repetirse. La lectura relacionada termina a la primera por 0,87 $, con preguntas que citan también la iteración anterior. Junto con el paso 116: leerlo todo es una optimización para los proyectos pequeños, y la lectura relacionada vale para cualquier tamaño.
- **Para la memoria, en palabras sencillas:** un análisis real no llega de una vez: el cliente manda documentos en varias tandas. Con las iteraciones, Concilia trabaja como un analista que recibe información nueva: se centra en lo nuevo, comprueba si choca con lo que ya se sabía y propone qué añadir, cambiar o quitar, sin tocar lo que el cliente ya validó y sin decidir nada por su cuenta.

### 14. Hito 23: diseño de la evaluación (27-10, sin código)

- **Por qué:** al redactar la propuesta del TFG y contrastarla con el código, se vio que ningún paso medía la hipótesis: que la verificación cruzada es más fiable que un solo modelo. El paso 65 apunta incluso a que puede no serlo, porque la unión se parece mucho a A (SOL) y B (LUNA) aporta muy poco. Un resultado negativo también vale para la memoria, pero hay que medirlo.
- **Lo que se añade (autor), con los detalles de Claude:** los pasos 117 a 121.
  - 117: una versión congelada antes de evaluar.
  - 118: la referencia, revisada o hecha por el autor:
    - las 26 trampas del proyecto grande;
    - una lista de funcionalidades escrita sin mirar los catálogos.
  - 119: 3 repeticiones de cada fase en clínicas, para ver cuánto varía.
  - 120: Concilia frente a un solo modelo:
    - recall, precisión, F1 y coste de SOL solo, LUNA solo y la unión;
    - la revisión se hace a ciegas, con hojas de cálculo que prepara un script.
  - 121: SOL ‖ SOL, para saber si lo que aporta el patrón viene de usar dos modelos distintos o de hacer dos intentos.
- **La idea clave:** no hacen falta ejecuciones aparte de cada modelo. Cada trabajo de Concilia ya lleva una propuesta de SOL sola y otra de LUNA sola, que son independientes y parten de la misma entrada que la unión.
- **Los pasos que ya existían** (104 a 106) pasan a explicar también qué hace el autor y qué hace Claude:
  - 105, PURE, se hace en inglés y antes que el 104, que mide sobre él AQUSA y `vale-ears`, solo en los requisitos EARS, porque los MASTeR usan *should* y *may* a propósito;
  - 106, la prueba como analista, va con ReservaSalas y cierra los pasos 49 y 53.
  Al comprobarlas, Claude vio dos riesgos: AQUSA (`RELabUU/aqusa-core`, que existe; un primer aviso del mismo día decía que no se encontraba) está probado con Python 3.7, y `vale-ears` es de junio de 2026. Por eso el paso 104 empieza probando que funcionan. Y como el flujo en inglés no se ha probado nunca con modelos, el paso 117 empieza con una ronda de preguntas en inglés (unos 1 $).
- **Coste estimado:** unos 20–30 $ las repeticiones, unos 30–50 $ SOL ‖ SOL y unos 7–9 $ PURE. En horas del autor, unas 3–4 h de referencia, unas 5 h de revisión y 2–3 h como analista.
- **Para la memoria, en palabras sencillas:** hasta ahora se sabía qué propone cada modelo y qué se queda el árbitro, pero no si el resultado es mejor que el de un solo modelo. Para saberlo hace falta una lista de lo que debería salir, hecha por una persona, y contar cuánto de esa lista encuentra cada uno, cuánto de lo que propone está bien y cuánto cuesta.

### 15. Hito 23: la evaluación (desde el 04-11, en curso)

- **Paso 117, la versión congelada (04-11):** todo lo que se mida en el hito 23 se hace con la versión de la etiqueta `evaluacion-1`, descrita en `docs/evaluacion/version.md`:
  - el código del paso 122 (`f063fd6`), con las imágenes de Docker del 03-11, comprobadas por dentro: los 30 prompts y esquemas del repositorio están byte a byte en la imagen;
  - los prompts v0.12 en los modos de siempre y v0.13 en los centrados y las actualizaciones;
  - A y árbitro `SS - GPT-6-SOL`, B `SS - GPT-6-LUNA`;
  - los umbrales 0,90 y 0,70, y Claude Code 2.1.283.

  La etiqueta está en el commit del paso, `bbe1167`, sin push.
- **La prueba en inglés de antes de congelar:** la ronda de preguntas normal (v0.12), que nunca se había usado en inglés, con el documento de PURE elegido para el paso 105: `2005 - microcare.pdf`, el SRS del *Voucher Management System* (33 páginas). Salió válida a la primera, en 4 minutos y por 0,50 $, con 39 preguntas en inglés. LUNA propuso 20, al contrario que en la ronda centrada del paso 123. No hizo falta cambiar nada.
- **Para la memoria, en palabras sencillas:** antes de medir, se fija una versión y no se toca, para que todas las mediciones sean comparables y cualquiera pueda repetirlas.
- **Paso 105, PURE en inglés (04-11):** el flujo completo con Microcare, sin editar nada (`docs/evaluacion/pure.md`).
  - Todo a la primera, en 46 minutos y por 9,29 $, de los que 6,81 $ son del mockup. La estimación del plan (7–9 $) no contaba bien el mockup; el autor aprobó lanzarlo con la nueva, de 6–12 $.
  - Salen 40 preguntas, 122 requisitos (24 con `[TBD]` donde decide el cliente), 34 historias y 21 pantallas, todo en inglés. LUNA propone en todas las fases.
  - 39 de las 40 sugerencias son suposiciones, 28 de ellas decisiones del cliente sin opciones claras: se concretó la regla de «la primera opción».
  - **Hallazgos:** los textos fijos de la plataforma siguen en español (mejora futura, sin cambiar la versión), y el árbitro del backlog adopta la granularidad de B.
- **Paso 104, métricas externas (04-11):** AQUSA (historias, criterios QUS) y Vale con `vale-ears` (requisitos EARS) sobre las tres propuestas del paso 105 (`docs/evaluacion/metricas-externas.md`).
  - Las herramientas se instalaron fuera del repositorio, con versiones fijadas.
  - La extracción la lanza el autor, porque lee `data/`.
  - Cada aviso se revisó a mano. En bruto exageran: 63 de 90 avisos de Vale son falsas alarmas (comas en las condiciones, pasivas en el disparador), y 8 de 23 de AQUSA.
  - **Lo básico lo cumplen todos:** *shall* y la forma de las historias.
  - **Requisitos con un defecto real:** 5,1 (SOL), 9,6 (LUNA) y 7,0 (unión) por cada 100.
  - **Historias con dos acciones:** 6,0, 21,4 y 17,6. Las 6 de la unión juntan historias atómicas de SOL: el árbitro del backlog pierde ahí una calidad que SOL tenía.
  - **En los demás backlogs,** sin coste: el árbitro junta varias historias de A en una de un 0 % a un 57 % de las veces, y con las mismas propuestas una vez lo hizo y otra no. Es variación, no una regla fija. Lo cuenta el paso 119; la mejora (marcarlo como discrepancia sin IA), en «Después», punto 7.
- **Paso 106, la prueba como analista (04 y 05-11):** con ReservaSalas y un reparto mixto que eligió el autor (`docs/evaluacion/analista.md`). Claude lanza las dos rondas, responde como cliente y genera; el autor revisa como analista.
  - **Resultado:** el autor no cambia nada (27 requisitos y 12 historias) en unos 19 minutos. Las 9 discrepancias del catálogo eran DEBERÍA frente a DEBERÁ, en requisitos que citan respuestas escritas como propuesta. La segunda ronda no repite preguntas y detecta una contradicción. Coste: 1,11 $.
  - **Límites:** el proyecto es muy pequeño y el revisor es el autor. La métrica de cambios del usuario sigue sin ediciones reales.

### 16. Hito 24: el backlog en GitHub (06-11; integrado en `main` el 10-11)

El autor lo pide para incluirlo en la memoria si funciona. GitHub no tiene importador de archivos, así que Concilia da un `.zip` con un script que el usuario lanza con `gh`, sin que Concilia reciba ningún token. El estado vive en GitHub, en una marca invisible en cada issue con su id, su generación y un hash: repetir el script crea solo lo nuevo y lista lo modificado y eliminado con el comando que lo aplica, sin tocarlo. La generación hace falta porque una generación desde cero vuelve a numerar los ids. Prueba real con ReservaSalas (`docs/resultados-paso-124/README.md`): 67 issues con su jerarquía en 5 minutos, repetir no crea nada y una iteración simulada avisa de lo modificado y lo eliminado. Al autor le convence cómo se ven y pide borrar esos issues para importar el proyecto en el que trabaja. Se hizo en `feat/github-export` y se integró en `main` el 10-11-2026 (paso 125, adelantado por el cambio de rumbo de la etapa 17). La memoria ya lo incluye.

### 17. Cambio de rumbo: el modelo B por OpenCode Go (10-11, sin código)

- **Por qué:** LUNA no tiene capacidad suficiente para leer tanta información y procesarla con un resultado válido y útil:
  - como árbitro de un catálogo grande, 2 válidos de 6;
  - aporta casi nada a la unión: en clínicas, 6 preguntas, 1 requisito y ninguna historia;
  - más defectos con las métricas externas: EARS 9,6 frente a 5,1 de SOL, e historias con dos acciones 21,4 frente a 6,0;
  - propuesta vacía en PEPPOL.
  
  Además, SOL y LUNA son de la misma familia (GPT-6): con un modelo de otro fabricante, la verificación cruzada es más independiente, que es la base de la hipótesis.
- **Qué cambia:** solo el modelo B, con OpenCode Go (plan Go, 10 $ al mes).
  - A, árbitro, sugerencias y mockup siguen siendo SOL por la pasarela.
  - El runner sigue siendo Claude Code: OpenCode Go lo admite, y para B solo cambian la dirección y la clave.
  - Mismas condiciones para B: 128.000 tokens, los mismos prompts y planes de lectura.
- **Lo que se hizo por LUNA se queda:** son redes de seguridad comunes a todos los modelos que solo actúan si hay un error (tope de salida, corte del `Write` incompleto, reintento por inactividad, `offset`/`limit` exactos, correcciones automáticas, reparar editando). Lo que de verdad limita viene de los 128.000 tokens de la pasarela, que siguen para SOL. Se revisan con datos en el paso 132.
- **Plan:**
  - hito 25: estudio de candidatos, proveedor por papel, prueba de humo, elección con clínicas, flujo frente a LUNA y cierre;
  - hito 26: el paso 126 y lo de «Después» que el autor decidió hacer antes (pasos 138 a 143: duración real de las repeticiones, renombrar la «opción C», textos en el idioma del proyecto, marca de las historias que juntan varias, mejoras de GitHub y prompts v0.14). Los prompts se miden frente al flujo con el nuevo B y los prompts de siempre, para saber qué aporta cada cambio sin evaluar dos veces;
  - hito 27: la evaluación 2 desde cero, comparada con la 1.
- **Coste:** desde ahora, en todo se mide el precio para una empresa que pagase por token. B también se calcula por token, con la nota de la suscripción. El consumo de Go se vigila sin pagar de más: sin «Extra Usage», con una estimación antes de cada tarea y con todo el consumo (SOL y Go) en `docs/costes/consumo.md`, por proyecto y con el coste de cada tarea, generado por un script (paso 144).
- **El modelo y la suscripción:**
  - el nuevo B tiene que razonar como SOL (condición obligatoria; el precio solo decide entre los que cumplen);
  - plan Go cada mes desde el paso 129 hasta febrero de 2027 (defensa; depósito a finales de enero);
  - Go Plus solo en caso de extrema necesidad.
- **GitHub (paso 142):** issue types en las organizaciones, GitHub Projects y comentarios en los issues afectados por una iteración, todo en el script con `gh`, sin token en Concilia. El botón de la web, para después.
- **Quitados del plan:** abaratar las pantallas del mockup y el mockup con la suscripción y `frontend-design`. El hito 7 (catálogo v2), también quitado: la iteración v0 ya sustituyó los lotes que rediseñaba, y su idea del inventario de funcionalidades queda como candidata a los prompts v0.14. Quedan para después: la aprobación por umbral, leerlo todo con documentación pequeña, el CSV solo con lo nuevo y el botón «Subir a GitHub» en la web.
- **Repositorio:** solo `main`. La rama de GitHub, integrada y borrada; la historia de antes de quitar el coautor, en `C:\TFG\concilia-historia-antigua.bundle`. `evaluacion-1` queda en local como marca histórica.
- **Memoria:** se trabaja en paralelo, con una sección temporal al final, «Cosas que añadir a la memoria», con este cambio, el coste para una empresa y la evaluación 2.
- **Paso 127, los candidatos (10-11, `docs/opencode-go/candidatos.md`):**
  - **Cómo se mide «razona como SOL»:** con las pruebas públicas que separan a LUNA de SOL. Son el índice de Artificial Analysis v5.0.1 (SOL 44, LUNA 28) y Terminal-Bench 4.x, que mide el trabajo largo con herramientas (SOL 50,3, LUNA 15,2). La prueba de documentos largos (AA-LCR) no separa: LUNA 83,3, SOL 83,7.
  - **Aprobados por el autor:**
    - Kimi K3.1 Pro (46 y 65,7; 2 / 10 $, como SOL; lento);
    - Gemini 4 Argon (50 y 57,4; 4 / 20 $, con la mitad de descuento hasta el 30-11; el que menos inventa).

    Los dos, con el protocolo traducido por OpenCode.
  - **De reserva:** Claude Haiku 5.5 (36), el único con el protocolo nativo de Claude Code. Cubre el riesgo de que la traducción rompa a los dos a la vez.
  - **Revisión del autor:** nueve descartados, a partir de la comparación de OpenCode, que solo da la ficha técnica (*reasoning* «Sí/No»). Las cifras que los igualaban con SOL venían de Terminal-Bench 2.1, ya saturada, o de versiones antiguas del índice. Ninguno llega a SOL.
  - **Coste estimado:** el resto del proyecto como B cuesta unos 18–28 $ con Kimi y 35–55 $ con Argon a precio de lista; con los dos, unos dos meses de Go. El flujo de clínicas para una empresa pasaría de 6,79 $ con LUNA a unos 9,33 $ con Kimi.
- **Coste con la caché** (autor, 10-11): el coste principal cobra las lecturas de caché a su precio, y otro a precio completo sirve para comparar con lo de antes. Hace falta guardar los tokens de caché aparte (paso 128).
- **Paso 145, SOL 6.1 frente a SOL 6 (11-11, `docs/sol-6.1/comparacion.md`):**
  - **Por qué:** SOL 6.1 es más capaz en las fuentes públicas (índice 55 frente a 44) y cuesta lo mismo por token.
  - **Cómo:** se midió antes de cambiar, con clínicas, la misma entrada en cada fase y B LUNA.
  - **Resultados:**
    - preguntas, sugerencias y catálogo: 65 minutos y 5,66 $ con SOL 6.1, frente a 23 y 3,89 $ con SOL 6;
    - SOL 6.1 hace el doble de preguntas (90 frente a 45) y menos requisitos con las mismas respuestas (234 frente a 305);
    - fiabilidad parecida.
  - **Decisión del autor:** se mantiene SOL 6. La prueba costó 18,10 $.
  - **Hallazgo:** con un catálogo de 329 requisitos, el árbitro del backlog compacta dos veces sin escribir la salida, con los dos modelos.
  - **Qué se hace** (el autor lo deja a Claude):
    - en la v0.14 (paso 143), el árbitro del backlog lee solo los requisitos que citan sus historias, como el del catálogo en el paso 107;
    - hasta entonces, aviso al autor si un catálogo validado pasa de unos 250 requisitos antes de lanzar su backlog (corregido tras el paso 131: no basta);
    - una comprobación previa en la plataforma, en «Después».
- **Paso 131, el flujo de clínicas con Kimi frente a LUNA (12 y 13-11, `docs/opencode-go/flujo-kimi.md`):**
  - **Preguntas, sugerencias y catálogo:** a la primera, sin reparaciones ni correcciones automáticas en B.
  - **Lo que aporta B:** 13 preguntas solo suyas frente a 1; en el catálogo, 17 requisitos solo suyos y solo 7 de SOL sin pareja, frente a 7 y 41 con LUNA.
  - **Coste para una empresa y tiempo:** preguntas 0,89 $ frente a 1,01 $ y catálogo 2,18 $ frente a 1,87 $; 40 minutos frente a 22.
  - **El backlog falla:** A y B salen válidos, pero el árbitro de la v0.12 compacta en cuanto termina de leer y no escribe la salida, tres veces (2,22 $). Con LUNA cupo con un catálogo mayor (235 requisitos) y propuestas menores (96 y 85 historias frente a 140 y 105).
  - **Qué se corrige:** el aviso por tamaño del catálogo no sirve, porque también pesan las propuestas y el emparejamiento. Hasta la v0.14 (paso 143) no se lanza ningún backlog de clínicas con el nuevo B, y el backlog con Kimi se mide allí. La comprobación previa de «Después» tendría que hacerse tras A y B, antes del árbitro.
  - **El «Hecho cuando» del hito** (un flujo de clínicas que termina) se cumple hasta el catálogo; lo decide el autor al cerrar el hito.
- **Paso 132, cerrar el cambio (13-11, `docs/opencode-go/medidas-luna.md`):**
  - **Las medidas tomadas por LUNA,** contadas en todas las ejecuciones guardadas: con la v0.12 y la v0.13, LUNA disparó `REF-FRAG` (4), `REF-LINEA` (3), `ID-SEQ` (4) y errores de esquema (2), con 9 reparaciones. SOL disparó el tope de salida (4), el reintento por inactividad (1) y 2 reparaciones. Kimi, ninguna en 5 ejecuciones, pero usó en 3 la parada al compactar tras escribir. **Decisión del autor: se mantienen todas.**
  - **Valores por defecto** (decisión del autor): B es `kimi-k3.1-pro` y va por OpenCode Go si `RUNNER_PROVIDER_B` está vacío, salvo en modo simulado (`RunnerSetup.ProviderOfB`). Para B en la pasarela, `RUNNER_PROVIDER_B=LiteLlm`.
  - **Documentación** al día: `CLAUDE.md`, README, `.env.example`, `docker-compose.yml`, `docs/costes/README.md` (que aún decía ventanas móviles) y la memoria.
  - **Un test intermitente del mockup,** sin relación con el cambio, queda en «Después», punto 11.
- **Cierre del hito 25** (13-11): el autor lo da por bueno con el backlog de Kimi pendiente de la v0.14 (paso 143).

### 18. Hito 26: antes de la evaluación 2 (desde el 13-11)

Lo que cambia el código o los prompts antes de congelar la versión de la evaluación 2. Orden: 126, 138, 139, 140, 141, 142 y 143; primero lo que no cambia ninguna salida de los modelos, y los prompts v0.14 los últimos. Cada paso empieza cuando el autor cierra el anterior.

- **Paso 126 (13-11): el aviso de un par «mismo» separado dice dónde está el otro.**
  - **El problema:** cuando el árbitro deja en dos elementos lo que los embeddings ven igual, la explicación citaba solo el texto del otro. Si el árbitro lo había reescrito o unido con otros, no se encontraba (en LasCuarenta, RF-068 citaba una regla que estaba en RF-081).
  - **Qué cambia:** la explicación añade el id del elemento donde acabó el otro, el del borrador. Al generar desde cero coincide con el del árbitro; en una actualización, es el que la plataforma da al nuevo (`N-001` → `RF-231`).
  - **Qué se queda igual:** cuándo y cuántas desviaciones se marcan, los prompts y las salidas. Las explicaciones ya guardadas no se reescriben.
  - **Tests:** 1.062 en verde, con tres nuevos.
- **Paso 138 (13-11): la duración real de cada repetición de una tarea.**
  - **El problema:** los intentos de una tarea se guardan juntos al terminar. Una repetición tomaba la hora de inicio del primer intento, y todos terminaban a la hora del guardado: cada uno salía con la duración de la tarea entera.
  - **Qué cambia:** cada intento guarda cuándo empezó y terminó, con la revisión de su salida. La duración de cada trabajo, que ya era real, no cambia.
  - **Por qué antes de la evaluación 2:** el tiempo y el coste son parte central de la memoria.
  - **Tests:** 1.064 en verde; el de la ronda con reparaciones falla sin el arreglo. Las ejecuciones ya guardadas siguen como estaban.
- **Paso 139 (13-11): la «lectura relacionada» también en el código.** Comentarios, la descripción de la ronda que lo lee todo en la API y el script de medición de los fragmentos relacionados dejan de decir «opción C» y «opción A». Sin cambios de comportamiento.
- **Paso 140 (13-11): los textos de la plataforma en el idioma del proyecto.**
  - **El problema** (paso 105, PURE): el contenido de los modelos salía en inglés, pero no lo que pone la plataforma (la narrativa de las historias, Word y PDF, el prefijo de las sugerencias).
  - **Decisiones del autor:** la narrativa con la plantilla del paso 104 («As… I want to… so that I can…»); etiquetas traducidas; en inglés, lo que recibe el cliente, y en español, lo que solo lee el analista (la web y el script y el README de GitHub).
  - **Qué se queda igual:** todo lo de los proyectos en español (los tests de siempre no cambian de contenido), las salidas de los modelos y el texto que comparan los embeddings. El prompt de sugerencias en español sale idéntico.
  - **Comprobación:** 7 tests nuevos en inglés y las exportaciones reales de «PURE · microcare» en Docker, reconstruido con el código del paso. 1.071 tests en verde.
- **Paso 141 (13-11): la marca de las historias que juntan varias de una propuesta.**
  - **El problema** (pasos 104 y 105): el árbitro del backlog junta historias atómicas de A porque B tiene una que las cubre; en PURE, las 6 historias con dos acciones juntaban 2 o 3 de SOL.
  - **Los datos antes de decidir:** en los 13 backlogs arbitrados guardados, 147 de 848 historias de la unión (17 %) juntan 2 o más de una misma propuesta (98 juntan 2 y 49, 3 o más).
  - **Decisión del autor:** se marcan siempre, desde 2. Es una tercera desviación del árbitro (`JoinedSeveral`), con la discrepancia y la explicación de la plataforma, como las del paso 88.
  - **Qué se queda igual:** las salidas de los modelos y las otras dos desviaciones. El cambio del prompt que debería evitarlo va en la v0.14 (paso 143), que lo medirá.
- **Paso 142 (13-11, código; prueba real del 13 y el 16-11): mejoras del backlog en GitHub.**
  - **Tipos de issue** en las organizaciones: épica → Epic, historia → User Story, Story o Feature, tarea → Task, en lugar de la etiqueta del nivel; una épica sin Epic conserva su etiqueta.
  - **Tablero** de GitHub Projects, «Backlog de…», con el estado *Todo* y la épica y las iteraciones como campos; necesita el permiso `project` de `gh`, y sin él el script crea los issues y explica cómo añadirlo.
  - **Nivel 3:** un comentario en cada issue abierto que cambió o se eliminó en Concilia, con el motivo de la iteración, una sola vez por cambio. Sigue sin cambiar ni cerrar nada solo.
  - **Qué se queda igual:** Concilia no recibe ningún token; en un repositorio personal, lo de siempre más el tablero; lo que se repite no se duplica.
  - **Tests:** por primera vez se ejecuta el script en los tests, con un `gh` falso (`GitHubScriptTests`, 6 casos). 1.079 en verde.
  - **Prueba real** (`docs/resultados-paso-142/README.md`), con «ReservaSalas analista» (67 issues) y una segunda iteración simulada, en una organización y en una cuenta personal: todo bien al final. Encontró tres fallos que el `gh` falso no podía ver, arreglados con su test (1.083 en verde): un corte de red hacía crear issues con etiquetas, los sub-issues que GitHub añade solo al tablero quedaban sin campos y los comentarios no se publicaban desde Git Bash.
  - **Cerrado por el autor el 16-11**, tras revisar los resultados; lo de prueba, borrado.
- **Paso 143 (16-11): los prompts v0.14** (`docs/evolucion-prompt-requisitos.md`; propuesta en `docs/propuesta-prompts-v0.14.md`).
  - **A, el árbitro del backlog lee menos:** las dos propuestas resumidas (una línea por historia, con las cifras de cada criterio), y solo consulta `criterios.txt` y `requisitos.txt`. El ajuste del autor, antes de medir: casi todas las historias son «parecido» (Kimi: 22 «mismo» de 245), y leer enteros sus criterios no habría cabido.
  - **B:** mantiene las historias pequeñas y reparte la grande. **C:** un par «mismo» con cifras distintas no es desviación.
  - **Mediciones** (solo SOL en las dos primeras): el nuevo arbitraje de «Clínicas SOL 6.1» (329 requisitos), válido a la primera, 2,57 $*; el de las propuestas de Kimi del paso 131, válido en 4,6 min por 0,61 $, sin compactar, con 349 de 350 criterios y ninguna historia que junte varias; el backlog nuevo de «Clínicas B Kimi», válido en 13 min por 4,11 $* (Kimi 0,76 $* de Go).
  - **A vigilar en la evaluación 2:** dos árbitros llegan al límite del contexto al escribir; en el backlog nuevo, 175 de 467 criterios sin citar (pueden ser repetidos) y 12 historias que juntan varias.
  - **Cerrado por el autor el 16-11.** Al revisar el backlog vio criterios repetidos en la unión: el árbitro conserva a la vez el de A y el de B que dicen casi lo mismo, porque solo ve el nombre de cada escenario. Hito 26 completado.
- **Seguridad (16-11):** `System.Security.Cryptography.Pkcs` fijado en la 10.0.15. La 10.0.12, que traían MsgReader, MimeKit y PDFsharp, tenía dos vulnerabilidades de denegación de servicio (CVE-2026-84008 y CVE-2026-70162). Sin paquetes vulnerables en .NET ni en la web; imagen de la API reconstruida.

### 19. Hito 27: la evaluación 2, SOL ‖ Kimi (desde el 17-11)

Una evaluación nueva, desde cero, con Kimi K3.1 Pro de modelo B. Responde a la hipótesis (que la verificación cruzada mejora el resultado frente a un solo modelo) y compara con la evaluación 1, con LUNA. Orden: 133, 118, 134, 135, 119, 120, 121, 136 y 137; cada paso, cuando el autor cierra el anterior. Resultados en `docs/evaluacion-2/`.

- **Paso 133 (16 y 17-11): congelar la versión** (`docs/evaluacion-2/version.md`).
  - **Tests intermitentes, antes de congelar:** el del runner tenía 2 s de tiempo total y, con la máquina cargada, el proceso falso tardaba más en arrancar (reproducido, 1 de 4): pasa a 60 s y comprueba que se para antes de 15. El del mockup no se reprodujo, pero el código tenía una carrera real: una corrección copia la carpeta del prototipo mientras otra escribe allí su parte; un cerrojo corto lo evita (autor, como recomendaba Claude). Y los 10 de `GitHubScriptTests` fallaban si se lanzaban desde PowerShell, porque el test no ponía la carpeta de `bash` en el PATH.
  - **Prueba en inglés:** la ronda de preguntas de microcare (PURE) con Kimi, válida a la primera, en 5,5 minutos y por 0,54 $ para una empresa (Kimi 0,16 $). Frente a LUNA con el mismo documento (paso 117): 29 preguntas de B frente a 20, 7 solo de B en la unión frente a 2, y un acuerdo del emparejamiento con el árbitro del 83 % frente al 70 %. El proyecto no se borra, para que su consumo de Go siga contando (autor).
  - **Comprobado:** 1.093 tests (desde PowerShell y tres veces desde Git Bash), la web y los scripts de Python; imagen de la API reconstruida con ese código y los 30 prompts y esquemas, byte a byte en ella; Claude Code 2.1.283.
  - **Etiqueta `evaluacion-2`,** solo en local. Desde ella no se cambian código ni prompts sin que lo decida el autor.
- **Cerrado por el autor el 17-11.**
- **Paso 118 (26-11): la referencia** (`docs/evaluacion-2/referencia.md`). La preparó Claude Code con la guía para el autor y la comprobó Claude contra los documentos (cuatro retoques aprobados por el autor). 82 funcionalidades, de las que 75 cuentan en la cobertura; G13 pasa a resuelta y G17 a hueco, y se completan G15 y G25; I2-1 a I2-3 corregidas; `un-solo-modelo.cs` deja fuera de la cobertura las líneas «(fuera de alcance)». **Corrección del mismo día (autor):** no la hizo el autor a mano, como decía la primera versión; el autor la revisará a fondo, leyendo todo el proyecto, antes de las hojas del paso 120, y la memoria lo contará así, con su motivo y sus límites.
- **Paso 134 (26-11): PURE en inglés con Kimi** (`docs/evaluacion-2/pure.md`): todo a la primera, sin reparaciones, en 76 minutos y por 10,73 $ para una empresa (13,91 $ a precio completo; Kimi 0,98 $; el mockup, 7,74 $ y 54 minutos). Salen 32 preguntas, 127 requisitos, 56 historias y un mockup de 31 pantallas, todo en inglés, con los textos de la plataforma ya en inglés. Frente a LUNA, las dos propuestas coinciden mucho más (catálogo: 117 de 127 en las dos y 3 solo de SOL, frente a 98 de 122 y 17; backlog: 54 de 56, frente a 27 de 34), y la unión del backlog ya no sigue la granularidad de B (1 historia junta varias de una propuesta, frente a 14). Cuesta un 50 % más a precio completo. El árbitro del backlog no cita 101 de 258 criterios (39 %), como en la evaluación 1 y en el paso 143. El autor aprobó además un documento extra de PURE con requisitos numerados (propuesto SPRAT).
- **Paso 120 (03-12): Concilia frente a un solo modelo** (`docs/evaluacion-2/un-solo-modelo.md`).
  - **Quién juzga (autor, como recomendaba Claude):** Claude, las 750 filas a ciegas; el autor, a ciegas y sin ver lo de Claude, una muestra de 199. Acuerdo del 87 al 100 %, kappa 0,75–1 (`fiel`, 0 por falta de variación); los desacuerdos no se concentran en ninguna propuesta. Manda el autor.
  - **Comprobación con las propuestas completas:** 244 casillas, 140 cambian, casi en la misma proporción en las tres propuestas. El autor la revisó en dos vueltas: la primera hoja solo enseñaba los elementos nuevos, y en la segunda, con los 5 ya juzgados, estuvo de acuerdo en 91 de 92.
  - **Tras ella, SOL, Kimi y Concilia:** cobertura del catálogo, 95, 96 y 96 %; del backlog, 90, 86 y 93 %; precisión, 98, 97 y 100 %; trampas del catálogo, 100 % las tres; preguntas, abiertas 75, 100 y 100 % y resueltas de más 3, 0 y 7 %. Coste del flujo de clínicas, 1,10, 1,54 y 4,85 $.
  - **Conclusión:** con dos modelos fuertes, Concilia queda al nivel del mejor, nunca es la peor y es algo más precisa, por unas 4,4 veces el coste; con LUNA (evaluación 1) empeoraba. Enseñar solo los 5 más parecidos subestima la cobertura en unos 15–16 puntos.
- **Cerrado por el autor el 03-12.**
- **Paso 121 (04 a 11-12): SOL ‖ SOL** (`docs/evaluacion-2/sol-sol.md`).
  - **Ejecuciones (04-12):** B = SOL por la pasarela; las 3 vueltas, 9 trabajos válidos a la primera, sin reparaciones, 15,76* $ para una empresa (paso 119: 16,14 $), sin Go. B volvió a ser Kimi el 09-12.
  - **Juicio:** Claude, las 742 filas a ciegas (commit antes de ver las del autor); el autor, a ciegas, una muestra de 121. Acuerdo del 60 al 100 % (kappa 0,17–1), más bajo que en el 120 en la fidelidad y en las trampas de preguntas, con las mismas dos tendencias de Claude. No se recalifica (autor, 10-12-2026, como recomendaba Claude), para no romper la comparación con el 120.
  - **Comprobación:** 270 casillas; Claude propuso 172 cambios, con los 5 elementos ya juzgados a la vista. El autor estuvo de acuerdo en 157: en 6 quedan «en parte» y en 9 del backlog (F54, F55 y F65) se aplica el criterio del 120 (autor, 11-12-2026, como recomendaba Claude). Cambian 166.
  - **Concilia SOL ‖ SOL frente a SOL ‖ Kimi:** cobertura del catálogo 96 y 96 %; del backlog 94 y 93 %; precisión 97 y 100 %; trampas del catálogo, 100 % las dos; coste medio del flujo de clínicas 5,17* y 5,27* $. Las dos ejecuciones de SOL difieren entre sí como SOL y Kimi en el 120 (catálogo 93–95 %, backlog 87–93 %, precisión 90–97 %).
  - **Conclusión:** lo que aporta Concilia viene de hacer dos intentos y fusionarlos, no del fabricante del segundo modelo; otro fabricante da independencia, que con 4 trampas abiertas no se puede medir.
- **Cerrado por el autor el 11-12.**
- **Tutoría del 10-12-2026:** el ponente da por buena la conclusión de la evaluación; sus indicaciones para la memoria se tratan aparte. Resumen para la tutoría en `docs/evaluacion-2/resumen-tutoria-10-12-2026.md` y `.pdf`.
- **Plan enviado al tutor (23-11):** un documento con el estado y el plan de la evaluación y un correo corto con tres preguntas (planteamiento, alcance y si basta un solo revisor). Pendiente su respuesta.
- **Calendario (23-11, autor):** con unas 4 horas al día de lunes a viernes del autor, la evaluación termina hacia el 11–14-12-2026, con margen antes de Navidad. Lo que marca el ritmo es el límite mensual de Go: los arbitrajes de catálogo del paso 136 con Kimi de árbitro esperan al ciclo que empieza el 11-12.

### Análisis de seguridad con VibeBreach (13-11, a petición del autor, fuera del plan)

- **Qué es:** VibeBreach, la plataforma de la empresa para analizar la seguridad del código (análisis estático, secretos y dependencias), pensada para aplicaciones hechas con IA. El autor, con acceso de la empresa, analizó el repositorio de GitHub; el informe SARIF queda en `docs/vibebreach/`, fuera de git.
- **Resultado, tras revisar cada aviso contra el código:** 293 avisos de 13 reglas.
  - **Reales:** 7 de dependencias (6 de Vite 8.3.1 y 1 de `source-map-js` 1.2.1, gravedad 2,5 a 7,5), solo en el servidor de desarrollo y la compilación: la imagen de la web sirve estáticos con nginx. Y 6 de buena práctica: los `FROM` de Docker sin hash.
  - **Falsos positivos (181):** 22 rutas con `Path.Combine`, que salen de GUID, ids y nombres fijos; el `.zip` de estilo ya estaba protegido contra *zip slip*. 158 `return` en lambdas de los scripts de prueba en Python y 1 en `usePersistentState`.
  - **Informativos (99):** dónde se nombra a Anthropic u OpenAI. **Secretos:** ninguno.
- **Corregido el 24-11-2026 (fase 1, a petición del autor):** Vite a 8.3.3 y `source-map-js` a 1.2.2 (esta, solo en el lockfile: su rango `^1.2.1` ya la admite, sin `overrides` permanente). Lint y compilación de la web bien; `npm audit` sin vulnerabilidades. Sin tocar la etiqueta `evaluacion-2` ni los contenedores: Vite solo compila la web, que nginx sirve ya compilada.
- **Decisión del autor (24-11-2026): las imágenes de Docker no se fijan por hash**, para que reciban las correcciones de seguridad de su versión; lo que debe ser reproducible, el modelo de embeddings, ya va con su commit y su SHA-256.
- **Segundo análisis (24-11-2026, a petición del autor):** 147 avisos de 5 reglas. Las 7 vulnerabilidades han desaparecido, sin secretos ni nada nuevo real; siguen los 22 falsos positivos de rutas (revisados de nuevo), el de React, los 6 `FROM` de Docker (a propósito) y 118 informativos (más documentación que nombra modelos); los 158 `return` de Python ya no salen, sin cambios en esos ficheros. Las correcciones propuestas por IA de la exportación no se aplican: varias estaban mal.
- **En la memoria (24-11):** un párrafo en la calidad del software (2.2.6) y un anexo nuevo, «Análisis de seguridad», con la tabla de los dos análisis; Semgrep, OSV-Scanner y SARIF en la bibliografía; SARIF y SAST en los acrónimos; la decisión de Docker en el registro de decisiones. Punto 17 de la sección temporal, borrado. Tarea terminada.
- **Para la memoria, en palabras sencillas:** la herramienta de seguridad de la empresa no encontró claves en el código ni fallos en lo que se ejecuta; los únicos problemas reales están en las herramientas de programar. Casi dos de cada tres avisos eran falsas alarmas: hace falta una persona que revise, igual que en Concilia. En la memoria, en la 2.2.6 y en el anexo «Análisis de seguridad».

### Documentación de la API (20-10, a petición del autor, fuera del plan)

- **Qué hay:** el documento OpenAPI 3.1 de la API (`/openapi/v1.json`), generado por ASP.NET Core, y Swagger UI encima (`/swagger`, también en <http://localhost:8080/swagger> con Docker), con los colores de Concilia en claro y en oscuro. Los 42 endpoints van en 10 grupos en el orden del flujo, cada uno con su resumen, su descripción en español, sus parámetros y lo que devuelve en cada caso (incluidos los `400` con los mensajes de la web, los `404` y los `202` de las tareas en segundo plano).
- **Se actualiza sola, en tres capas:** el documento sale de los propios endpoints en cada petición; cada compilación en Debug reescribe la copia `docs/api/openapi.json`, así que los cambios de la API se ven en git; y `OpenApiDocumentTests` falla si un endpoint queda sin grupo, sin resumen o sin decir qué devuelve, o si la copia no coincide. CLAUDE.md pide documentar cada endpoint nuevo junto a su código. Hasta el 10-11 la comparación de la copia fallaba en el CI (Linux) porque una descripción en varias líneas llevaba los saltos `
` del checkout de Windows; desde entonces las descripciones se normalizan a `
`.
- **Librerías:** `Microsoft.AspNetCore.OpenApi` (la oficial de .NET 10) y `Swashbuckle.AspNetCore.SwaggerUI` 10.2.3 (MIT), solo la interfaz; la 10.3 tenía un día y se descartó por prudencia.
- **Para la memoria, en palabras sencillas:** cualquiera puede ver qué ofrece la API y probarla desde el navegador sin leer el código, y esa descripción no se queda vieja: está escrita al lado de cada endpoint y los tests no dejan subir uno sin ella.

## Pregunta clave para la evaluación: ¿el árbitro prefiere a su propio modelo?

> **Prioridad alta (autor, 16-10-2026).** Afecta al valor de la verificación cruzada, que es la idea central del TFG. Diseño completo del experimento, estado y resultados en [`experimento-sesgo-arbitro.md`](experimento-sesgo-arbitro.md): es material directo para el capítulo de evaluación de la memoria.

**Lo observado** en el proyecto grande de ejemplo, con A y el árbitro con `SS - GPT-6-SOL` y B con `SS - GPT-6-LUNA`:

| Fase | Propone A | Propone B | Unión del árbitro | De ambas | Solo de A | Solo de B |
| --- | --- | --- | --- | --- | --- | --- |
| Preguntas | 50 | 17 | 55 | 11 | 38 | 6 |
| Catálogo | 299 | 192 | 209 | 180 | 28 | 1 |
| Backlog | 109 | 54 | 109 | 89 | 20 | 0 |

A propone mucho más que B, y la unión se parece mucho a A: lo que aporta solo B son 6 preguntas, 1 requisito y ninguna historia.

**Dos explicaciones posibles:**
1. **A es simplemente más completo:** SOL cubre más de la documentación y lo que propone B ya está en A.
2. **El árbitro prefiere la propuesta de su mismo modelo.** El árbitro también es SOL. Las propuestas le llegan anónimas y en orden aleatorio, pero podría reconocer y favorecer el estilo de su propio modelo.

**Por qué importa:** si pasa lo segundo, la verificación cruzada pierde parte de su valor. El resultado dependería de qué modelo hace de árbitro más que de lo que aportan los dos, y la memoria tendría que reconocerlo como una limitación o proponer cómo corregirlo.

**Cómo comprobarlo:** repetir una fase con el mismo documento cambiando solo el reparto de modelos, por ejemplo con `SS - GPT-6-LUNA` de árbitro (`RUNNER_MODEL_ARBITER`), y comparar qué parte de la unión viene de A y de B.
- Si con LUNA de árbitro la unión sigue pareciéndose a A, es que A es más completo.
- Si pasa a parecerse a B, hay preferencia del árbitro por su propio modelo.
- Para que sea comparable, conviene repetir cada configuración 2 o 3 veces, por la variabilidad entre ejecuciones.
- Lo más barato es hacerlo en la fase de preguntas o en la del backlog; el informe por trabajo ya da los recuentos necesarios.

**Experimento en curso (16-10-2026):** en preguntas y catálogo, 3 arbitrajes con SOL (el original más 2 nuevos) y 3 con LUNA sobre las mismas propuestas. Se repite 3 veces porque el mismo árbitro no da siempre el mismo resultado: así se distingue una diferencia real de una casualidad. El backlog se deja fuera porque depende del catálogo.

**Resultado (16-10-2026): no hay preferencia del árbitro por su propio modelo.** Con las mismas propuestas, lo que entra solo de B es igual con SOL y con LUNA de árbitro: 6 en los 6 arbitrajes de preguntas, y una media de 2,7 con SOL y 1,5 con LUNA en el catálogo. La unión se parece a A porque A propone más y casi todo lo que propone B ya está en A. Hallazgo secundario: LUNA es poco fiable como árbitro de un catálogo grande (2 válidos de 6 intentos, frente a 3 de 3 de SOL), por errores de formato y tamaño. Detalle en `experimento-sesgo-arbitro.md`.

**Referencia independiente con embeddings (paso 87, 19-10-2026):** sin ningún LLM de por medio, lo que solo está en B (sin nada «mismo» ni «parecido» en A) es muy poco: en clínicas, 8 preguntas, 1 requisito y 1 historia, frente a 6, 1 y 0 según el árbitro. Confirma la conclusión del experimento: la unión se parece a A porque casi todo lo que propone B ya está en A.

**Herramienta (16-10-2026):** «Volver a arbitrar» repite solo el árbitro de un trabajo terminado sobre las mismas propuestas de A y B, con el modelo que se elija, sin cambiar nada del proyecto. Así lo único que cambia es el árbitro. El plan es hacer 3 arbitrajes con SOL y 3 con LUNA sobre el proyecto grande y comparar las proporciones de A y B en la unión.

## Evolución de los prompts

| Versión | Fecha | Idea principal |
| --- | --- | --- |
| Catálogo v1 a v1.2 | 28-09 y 29-09 | Prompt del autor con esquema, fragmentos citados y validador estricto |
| Catálogo v1.3 | 02-10 | Independencia de A y B, un requisito por capacidad, inventario, normalizador y aceptación parcial |
| Catálogo v1.4 | 05-10 | Ajustes sobre la v1.3; el proceso por lotes toca techo |
| Catálogo v2 | 05-10 (aplazado; quitado del plan el 10-11) | De arriba abajo: inventario global y requisitos por funcionalidad |
| v0 | 08-10 | Prompts básicos para las cinco fases del flujo |
| v0.1 a v0.3 | 09-10 | Lectura de la documentación por partes, con un plan de lectura exacto |
| v0.4 | 13-10 | Mockup por partes |
| v0.5 | 14-10 | Referencia de estilo del mockup |
| v0.6 y v0.7 | 14-10 | Mockup como una sola aplicación; árbitro que consulta la documentación por tramos |
| v0.8 y v0.9 | 15-10 | La plataforma junta y revisa el mockup; mockup navegable con inicio de sesión |
| v0.11 | 19-10 | Reparar editando, sugerencias prudentes y estilo propio del mockup por proyecto |
| v0.10 | 19-10 | El árbitro parte del emparejamiento por significado de la plataforma, y sus desviaciones se marcan como discrepancia |
| v0.12 | 22-10 | El árbitro del catálogo consulta solo las fuentes que necesita (paso 107) y el del backlog cita por su id los criterios y las tareas (paso 108) |
| v0.14 | 16-11 | El árbitro del backlog lee las propuestas resumidas y solo consulta criterios y requisitos; mantiene las historias pequeñas (paso 143). Los demás prompts de siempre no cambian. Medida el 16-11: los tres backlogs que no cabían salen a la primera, también con Kimi |
| v0.13 | 26-10 y 27-10 | Preguntas centradas en unas iteraciones (paso 112) y actualizar el catálogo (paso 113) y el backlog (paso 114) con ellas: lo nuevo, lo anterior relacionado y los requisitos validados relacionados; preguntas nuevas, contradicciones y revisiones de las pendientes (paso 112). Los prompts de siempre siguen en la v0.12. Medida en el paso 116 (03-11): detecta todos los cambios puestos a propósito y conserva lo validado, por un coste parecido al de empezar de cero |

El detalle y las mediciones de cada versión están en `docs/evolucion-prompt-requisitos.md`.

## Decisiones que siguen abiertas

- ~~Umbral de «discrepancia grave»~~: cerrado por el autor el 19-10-2026. Dos umbrales del emparejamiento (0,90 y 0,70, paso 87), y la discrepancia la marcan las desviaciones del árbitro respecto al emparejamiento (paso 88). El origen de los embeddings lo decidió el autor el 16-10-2026: un modelo local.
- ~~Abaratar las pantallas del mockup.~~ Quitado del plan por el autor el 10-11-2026: no se hace.
- ~~Del hito 23: la referencia del catálogo y del backlog en el paso 120~~: cerrada por el autor el 27-10-2026. El proyecto grande, con una lista de funcionalidades hecha por el autor (cobertura), una muestra revisada a ciegas (precisión) y las 26 trampas revisadas. SOL solo y LUNA solo son las propuestas de A y B de cada trabajo de Concilia.
- ~~Del hito 22 (26-10-2026): si se hace un CSV solo con lo nuevo de una iteración~~: cerrada por el autor el 04-11-2026 sin hacerlo, como mejora futura. ~~El tope de fragmentos relacionados~~: cerrado por el autor el mismo día, 20.000 tokens, tras medirlo con clínicas (`docs/fragmentos-relacionados.md`).
- **Desde el 10-11-2026:**
  - ~~qué modelo de OpenCode Go es el nuevo B~~: cerrado por el autor el 12-11-2026 en el paso 130, Kimi K3.1 Pro;
  - ~~para el paso 128, el precio de la caché~~: cerrado por el autor el 10-11-2026. El coste principal cobra las lecturas de caché a su precio, y otro cálculo a precio completo sirve para comparar con lo de antes;
  - ~~el backlog de un catálogo grande~~ (paso 145: el árbitro no cabe con 329 requisitos): decidido el 11-11-2026, el autor lo deja a Claude. Se arregla en la v0.14 (paso 143), leyendo solo los requisitos necesarios, y hasta entonces se vigila el tamaño del catálogo antes de cada backlog (corregido el 13-11 tras el paso 131: con Kimi no cupo con 228; hasta la v0.14, ningún backlog de clínicas con el nuevo B). Hecho el 16-11 en el paso 143: con la v0.14 cabe con 329 requisitos y con las propuestas de Kimi;

  Cerradas el mismo día: el resto de «Después», punto por punto; las mejoras de GitHub del paso 142 (issue types, Projects y nivel 3; el botón de la web, para después); y que el nuevo B haga de árbitro en el experimento del sesgo, con tope de consumo.

## Siguientes pasos

Acordados con el autor el 16-10-2026 y recogidos en `docs/plan-de-construccion.md` como hitos 17 a 22; el 26-10-2026 el autor añade las iteraciones del proyecto como hito 22 y la evaluación pasa a ser el 23:

1. ~~Terminar el experimento del árbitro~~ Cerrado el 16-10-2026: no hay preferencia (paso 103).
2. ~~**Hito 17, embeddings en local**~~: modelo multilingüe en la API (paso 86), emparejamiento de A y B con los umbrales calibrados (paso 87) y árbitro con embeddings con su prueba real (paso 88), todo el 19-10-2026. Cierra la decisión abierta del origen de los embeddings y da una referencia objetiva al experimento del sesgo.
3. ~~**Hito 18, fiabilidad y calidad**~~ (pasos 89 a 95, 19-10-2026, prompts v0.11, con las tablas de coste), completado el 22-10-2026 con su prueba real. ~~**Hito 18b**~~ (pasos 107 y 108, prompts v0.12), completado el mismo día.
4. ~~**Hito 19, exportar**~~: el catálogo a Word y PDF (paso 96, 20-10-2026), y el backlog a Gherkin (paso 97) y a CSV para Jira o Azure DevOps (paso 98), los dos el 22-10-2026. Importado en un Jira real por el autor (23-10-2026); Azure DevOps sin probar en real, y el hito, cerrado por el autor el mismo día.
5. ~~**Hito 20, trazabilidad visual y comparación de A, B y el árbitro**~~: la trazabilidad en un panel lateral (paso 99) y la comparación de A, B y el árbitro, con los embeddings guardados una sola vez para el informe y el CSV (paso 100), los dos el 22-10-2026. Revisado en el navegador por Claude y por el autor (23-10-2026): cerrado.
6. ~~**Hito 21, historial de versiones de los entregables**~~: cada versión se guarda con su fecha y su origen (paso 101) y se puede ver, comparar con la actual y recuperar (paso 102), los dos el 23-10-2026. Revisado en el navegador por el autor (26-10-2026): cerrado.
7. ~~**Hito 22, iteraciones del proyecto**~~ (pasos 109 a 116, completado el 03-11-2026 a falta de que el autor revise los resultados): ~~iteraciones en Documentos~~ (paso 109) y ~~ids estables~~ (paso 110), los dos el 26-10-2026; ~~la iteración de cada elemento~~ (paso 111, revisado por el autor el mismo día); ~~preguntas centradas~~ (paso 112, revisado el 27-10); ~~actualizar el catálogo y el backlog~~ (pasos 113 y 114, revisados el 27-10); ~~desde cero frente a lo anterior~~ (paso 115, revisado el 27-10); ~~la prueba real con clínicas en dos iteraciones~~ (paso 116, 03-11); ~~sus mejoras~~ (paso 122, 03-11); ~~la lectura relacionada con una documentación grande~~ (paso 123, 04-11).
8. **Hito 23, evaluación 1** (interrumpida el 10-11-2026 por el cambio del modelo B; lo hecho queda como evidencia del cambio y como el «antes»; ~~la versión congelada, paso 117~~, 04-11-2026, etiqueta `evaluacion-1`; ~~PURE en inglés, paso 105~~, 04-11-2026, 9,29 $; ~~métricas externas, paso 104~~, 04-11-2026; ~~la prueba como analista, paso 106~~, 05-11-2026; siguiente, el paso 118): métricas externas, un documento de PURE, una prueba editando de verdad y la comparación entre actualizar y empezar de cero. Desde el 27-10-2026 (autor), además: la versión congelada antes de evaluar (paso 117), la referencia revisada por el autor (118), 3 repeticiones de cada fase para ver cuánto varía (119), Concilia frente a un solo modelo con recall, precisión, F1 y coste, que es la comparación que responde a la hipótesis (120), y SOL ‖ SOL, para saber si lo que aporta el patrón viene de usar dos modelos distintos (121). Orden: 117, 105, 104, 106, 118, 119, 120 y 121. Todo lo pendiente, en orden, está en «Lo que queda, en orden» de `docs/plan-de-construccion.md`.
9. ~~**Hito 24, el backlog en GitHub**~~ (paso 124): probado en real, incluido en la memoria y con su guía de uso en `README.md`, reescrito el 09-11 con los pasos de Jira y Azure DevOps; el autor ya lo usa desde la web con su proyecto (09-11). Integrado en `main` el 10-11-2026 (paso 125).
- **Desde el 10-11-2026, en este orden** (detalle en «Lo que queda, en orden» del plan):
  - **hito 25, el modelo B por OpenCode Go** (pasos 127 a 132; ~~el 127, estudio de los candidatos~~, hecho el 10-11-2026; ~~el 145, SOL 6.1 frente a SOL 6~~, hecho el 11-11-2026 (se mantiene SOL 6); ~~el 128, un proveedor por papel~~ y ~~el 144, todo el consumo en un solo fichero~~, hechos el 11-11-2026; ~~el 129, la prueba de humo~~, hecho el 11-11-2026, con Go contratado ese día; ~~el 130, elegir el modelo~~, hecho el 12-11-2026: Kimi K3.1 Pro; ~~el 131, el flujo de clínicas con Kimi~~, hecho el 13-11-2026, con el backlog fallido porque su árbitro no cabe; ~~el 132, cerrar el cambio~~, hecho el 13-11-2026. Todos los pasos hechos; el autor decide si cierra el hito con el backlog pendiente de la v0.14);
  - **hito 26, antes de la evaluación 2** (completado el 16-11-2026; empezó el 13-11-2026, con el hito 25 cerrado por el autor; ~~el 126~~, ~~el 138~~, ~~el 139~~, ~~el 140~~ y ~~el 141~~, hechos el 13-11-2026; ~~el 142~~, cerrado el 16-11-2026; ~~el 143~~, cerrado el 16-11-2026): el paso 126 (que el aviso de un par «mismo» separado diga en qué elemento está el otro; sale de un falso aviso en LasCuarenta) y los pasos 138 a 143 (lo de «Después» que el autor decidió hacer antes, con los prompts v0.14 los últimos);
  - **hito 27, la evaluación 2** desde cero (pasos 133, 118, 134, 135, 119, 120, 121, 136 y 137; ~~el 133, la versión congelada~~, hecho y cerrado el 17-11-2026, etiqueta `evaluacion-2`; ~~el 118, la referencia~~, cerrado el 01-12-2026 tras la revisión del autor; ~~el 134, PURE en inglés~~ y ~~el 135, métricas externas~~, hechos el 26-11-2026; ~~SPRAT~~, hecho el 26-11-2026, con la cobertura del autor del 01-12-2026; ~~el 119, las repeticiones~~, hecho el 02-12-2026 y cerrado por el autor el 03-12-2026; ~~el 120, Concilia frente a un solo modelo~~, hecho y cerrado por el autor el 03-12-2026; ~~el 121, SOL ‖ SOL~~, hecho y cerrado por el autor el 11-12-2026; el 136 (sesgo del árbitro), a medias: 7 de 10 arbitrajes hechos el 11-12-2026, faltan los 3 de catálogo con Kimi, desde el 14-12-2026; fin previsto hacia el 11–14-12-2026).
10. **Después:** ~~hito 7 (catálogo v2)~~ (quitado del plan el 10-11-2026). Lo que queda abierto en «Trabajo futuro» del plan (antes «Después»: aprobación por umbral, leer todo con documentación pequeña, CSV solo con lo nuevo, botón de GitHub en la web, comprobación previa del árbitro del backlog y criterios repetidos) es trabajo futuro, fuera del TFG; si al terminar la evaluación sobra tiempo, el autor decidirá si hace alguno (24-11-2026). Y redactar la memoria, que desde el 10-11-2026 se trabaja en paralelo. Estructura del autor (22-10-2026, sustituye a la del 14-10): 1 Introducción; 2 Desarrollo (2.1 especificación del sistema, 2.2 construcción del sistema y 2.3 validación de la solución); 3 Conclusiones. **La memoria, empezada el 04-11-2026:** redactadas la introducción (unas 2.070 palabras) y las secciones 2.1 y 2.2 (unas 4.400 palabras, con los cuatro diagramas); la 2.3 y las conclusiones, pendientes. Unas 6.500 de las 10.000 palabras. (23-11-2026: capítulos 1 y 2 y anexos al día con `evaluacion-2`, para enviar al tutor la memoria completa. Texto corrido: 2.347 la introducción, 6.500 el desarrollo y 1.562 las conclusiones, 10.409 en total sin la 2.3: hay que recortar antes de escribirla. 25-11-2026: revisada antes de enviarla al tutor; antes, quitar los metadatos de la plantilla, «Integra Tecnología» de la 2.2.6 y del anexo M y la fecha de Kimi de la 1.2, y enviarla con los anexos o avisando de que faltan. Para la versión final, el recorte a unas 8.500 palabras y las amenazas a la validez en la 2.3.) (11-12-2026, ponente: la estructura pasa a 5 capítulos: 1 Introducción, 2 Especificación del sistema, 3 Construcción del sistema, 4 Validación de la solución y 5 Conclusiones. La extensión no preocupa por ahora. Se trabaja en `memoria/tfg-v3/`.)

- ~~**Por decidir (16-10-2026):** herramientas externas candidatas tras una búsqueda en GitHub~~. Todas decididas:
  - los embeddings en local (hito 17) y el analizador de Gherkin (paso 97), ya hechos;
  - AQUSA y `vale-ears` (paso 104) y el dataset PURE (paso 105), en el hito 23.
- ~~**Aparcado (15-10-2026):**~~ Quitado del plan por el autor el 10-11-2026: el mockup es siempre SOL. Era: rehacer el mockup del proyecto grande de ejemplo con la suscripción del autor (Sonnet 5.5) y la skill `frontend-design`, para ver si mejora la calidad; se retoma tras el paso 65. Riesgos: agotar el límite de 5 horas de la suscripción (se puede reanudar) y cambiar dos cosas a la vez, el modelo y las skills.

## Cifras de seguimiento

- **Commits:** 269 entre el 28-09 y el 05-11-2026.
- **Tests de C#:** 289 (30-09), 339 (02-10), 620 (08-10), 759 (13-10), 835 (16-10), 890 (19-10; 6 de ellos se saltan sin el modelo de embeddings), 897 (20-10, paso 96), 903 (20-10, con la corrección del paso 92 y los de la documentación de la API), 908 (22-10, paso 97), 912 (22-10, paso 98 con su revisión) 918 (22-10, paso 99), 937 (22-10, paso 100), 943 (22-10, pasos 107 y 108), 948 (23-10, paso 101), 951 (23-10, paso 102), 966 (26-10, paso 109), 974 (26-10, paso 110) y 983 (26-10, paso 111), 990 (26-10, instantánea de la v0.12), 1.002 (26-10, paso 112), 1.013 (27-10, paso 113), 1.020 (27-10, paso 114), 1.024 (27-10, paso 115), 1.025 (27-10, ronda que lo lee todo del paso 116) , 1.026 (27-10, arreglo de `REF-PREG`) 1.028 (03-11, paso 122), 1.038 (10-11, con los del paso 124) y 1.053 (11-11, paso 128) y 1.060 (13-11, paso 132), 1.062 (13-11, paso 126), 1.064 (13-11, paso 138), 1.071 (13-11, paso 140), 1.073 (13-11, paso 141), 1.079 (13-11, código del paso 142), 1.083 (16-11, arreglos de la prueba real del 142) y 1.093 (16-11, paso 143).
