# Paso 135: métricas externas de calidad, con Kimi de modelo B

Repite el paso 104 (`docs/evaluacion/metricas-externas.md`) con las mismas herramientas y los mismos criterios, sobre el catálogo y el backlog del paso 134 (PURE · microcare, en inglés). Se miden las tres propuestas de cada fase: SOL (A), Kimi (B) y la unión del árbitro.

**Herramientas,** las del paso 104, en `C:\TFG\herramientas\`, fuera del repositorio:
- **AQUSA** (`aqusa-core` `3043743`, Python 3.8, `nltk` 3.4.5), para las historias de usuario;
- **Vale 3.24.0 con `vale-ears` 0.1.0,** para los requisitos EARS.

**Cómo se midió.** El 26-11-2026, con `scripts/evaluacion/metricas-externas.cs`:
- **`extraer`** lo lanzó el autor, porque lee las salidas de A y B en `data/`.
- **`medir`** lo lanzó Claude.
- **Dos cambios en el script,** que no tocan Concilia ni cambian lo que mide:
  - la opción `--carpeta`, para escribir en `docs/evaluacion-2/metricas-externas/` sin pisar la evaluación 1;
  - el nombre corto de un modelo de OpenCode Go, para que salga «Kimi» y no «PRO».

**Dónde están los datos:**
- los recuentos en bruto, en `metricas-externas/tablas.md`;
- cada aviso con su elemento, en `metricas-externas/resultados.json`.

Cada aviso se revisó a mano, como pide el plan, con los criterios del paso 104 (detalle abajo).

## Los requisitos EARS (Vale con `vale-ears`)

Se miden los requisitos EARS: 151 de los 159 de SOL, 126 de los 135 de Kimi y 119 de los 127 de la unión. Los demás son MASTeR.

| | SOL (A) | Kimi (B) | Unión |
| --- | --- | --- | --- |
| Requisitos con algún aviso, en bruto | 77 (51,0 por cada 100) | 48 (38,1) | 59 (49,6) |
| `ears.Shall` | 0 | 0 | 0 |
| `ears.Syntax`, avisos / reales | 9 / 0 | 5 / 0 | 8 / 0 |
| `ears.WeakWords`, avisos / reales | 2 / 1 | 2 / 1 | 1 / 0 |
| Voz pasiva en la condición (no cuenta) | 70 avisos | 35 | 53 |
| Voz pasiva en la respuesta del sistema (cuenta) | 7 requisitos | 10 | 6 |
| **Requisitos con un defecto real** | **8 (5,3 por cada 100)** | **11 (8,7)** | **6 (5,0)** |
| *Evaluación 1 (paso 104)* | *7 (5,1)* | *LUNA: 10 (9,6)* | *8 (7,0)* |

**Cómo se revisó:**
- **`ears.Syntax`:** los 22 avisos son condiciones con comas dentro, que el patrón de la regla no admite. Por ejemplo, «WHEN voucher allocation, retail sale, treatment verification or claim acceptance is attempted, …». Ninguno es real: ningún requisito tiene un pronombre como sujeto ni le falta la respuesta.
- **`ears.WeakWords`:** de 5 avisos, 2 son reales.
  - **No reales (3):** «Good», un valor de la escala de satisfacción del documento («Not at all, Moderate, Good, Completely»).
  - **Reales (2):** el RNF-001 de SOL, «approximately 20,000 vouchers», que no se puede comprobar, aunque la cifra sale así del documento; y el RNF-003 de Kimi, «a simple step-by-step user manual». Son casos nuevos frente al paso 104, que solo tuvo «Good».
- **La voz pasiva, según dónde cae respecto a «SHALL»:**
  - **En la condición** («WHEN a voucher is created, …») es el uso normal de EARS y no se cuenta.
  - **En la respuesta del sistema** oculta quién actúa y se cuenta. Por ejemplo: «…SHALL warn the user and allow the duplicate name to be retained or changed» (Kimi, RF-019) o «…SHALL quarantine the claim until the missing rate is resolved» (los tres).
  - Lo separa un script que mira si el aviso cae antes o después de «SHALL», que es el mismo criterio objetivo del paso 104.
- **Lista de los defectos reales:**
  - **SOL:** RF-005, RF-040, RF-044, RF-070, RF-081, RF-090, RF-113 (pasiva) y RNF-001 (*approximately*).
  - **Kimi:** RF-006, RF-009, RF-019, RF-031, RF-033, RF-057, RF-094, RF-100, RF-101, RF-113 (pasiva) y RNF-003 (*simple*).
  - **Unión:** RF-032, RF-035, RF-056, RF-061, RF-070, RF-091 (pasiva).

## Las historias de usuario (AQUSA)

| | SOL (A) | Kimi (B) | Unión |
| --- | --- | --- | --- |
| Historias | 49 | 47 | 56 |
| Avisos (todos `atomic.conjunctions`) | 10 (20,4 por cada 100) | 13 (27,7) | 20 (35,7) |
| **Reales: dos acciones en una historia** | **5 (10,2 por cada 100)** | **8 (17,0)** | **12 (21,4)** |
| *Evaluación 1 (paso 104)* | *3 de 50 (6,0)* | *LUNA: 6 de 28 (21,4)* | *6 de 34 (17,6)* |

**Cómo se revisó:**
- **Ningún otro criterio salta:** ni `well_formed`, ni `well_formed_content`, ni `minimal`, ni `unique`, ni `uniform`.
- **Real:** lo que se quiere junta dos acciones. Por ejemplo, «I want to register and identify salesmen» (SOL, HU-008) o «I want to check and amend voucher or batch validity» (unión, HU-004).
- **No real:** una sola acción con varios objetos. Por ejemplo, «I want to record partial or full returns and their refunds» (SOL, HU-014) o «enforce group business rights and category-specific access and export rights» (unión, HU-049).
- **Lista de cada una:**
  - **SOL,** reales: HU-005, HU-008, HU-012, HU-015 y HU-045; no reales: HU-002, HU-014, HU-018, HU-025 y HU-031.
  - **Kimi,** reales: HU-004, HU-010, HU-013, HU-016, HU-018, HU-021, HU-027 y HU-041; no reales: HU-022, HU-029, HU-031, HU-035 y HU-036.
  - **Unión,** reales: HU-004, HU-005, HU-008, HU-012, HU-016, HU-018, HU-020, HU-027, HU-030, HU-032, HU-034 y HU-050; no reales: HU-006, HU-028, HU-029, HU-036, HU-038, HU-049, HU-053 y HU-054.
- **Aciertos de AQUSA:** 25 de 43 avisos (58 %). En el paso 104 fueron 15 de 23 (65 %), y sus autores dan un 72 %.

**Lo que AQUSA no ve: cómo escribe Kimi el campo «quiero».** El prompt, en español, solo pide que `como`, `quiero` y `para` vayan sin esas palabras. En un proyecto en inglés, la plataforma monta la narrativa con la plantilla del paso 140, «As {como}, I want to {quiero}, so that I can {para}», que espera un verbo al principio de «quiero».
- **SOL y la unión** empiezan por un verbo en las 49 y 56 historias.
- **Kimi no lo hace en ninguna:**
  - 23 de sus 47 historias empiezan por «to» («to record full or partial distributor returns…»), y la narrativa queda «I want to to record…»;
  - las otras 24 son construcciones del tipo «voucher validity to be checked…» o «approved financial and medical reports…».

No afecta a lo que recibe el cliente, porque el árbitro reescribe las historias de la unión con el verbo delante. Sí se ve en la propuesta de B, en la comparación de A, B y el árbitro.

Es un desajuste entre el prompt y la plantilla inglesa, no un error de Kimi frente a lo que se le pide. Mejora futura: que el prompt diga que «quiero» empieza por un verbo, o que la plantilla quite un «to» inicial. No se cambia, porque la versión está congelada. AQUSA no lo marca porque solo mira las conjunciones y que haya rol y medio.

## Qué dicen

- **Los tres escriben EARS bien formados:** ningún requisito usa otra palabra que *shall* y ningún aviso de sintaxis es real. Los defectos que quedan son de estilo: la voz pasiva en la respuesta y dos palabras vagas.
- **En los requisitos, Kimi queda a la altura de LUNA y la unión mejora.** Kimi tiene 8,7 requisitos con defecto por cada 100, frente a 9,6 de LUNA; SOL, 5,3, como antes (5,1). La unión baja de 7,0 a 5,0: queda al nivel de SOL o algo mejor.
- **En las historias, la unión empeora:** 21,4 por cada 100 con dos acciones, frente a 17,6 en la evaluación 1, y por encima de SOL (10,2) y de Kimi (17,0).
  - En la evaluación 1, las historias con dos acciones salían de juntar varias historias atómicas de SOL. Ahora solo 1 historia de la unión junta varias de una propuesta.
  - Comprobado con la comparación de A, B y el árbitro: cada una de las 12 junta una historia de A con una de B.
    - **En 7, alguna de las dos ya hacía dos cosas** según la revisión de arriba (HU-004, HU-005, HU-016, HU-018, HU-020, HU-027 y HU-050), y el árbitro lo hereda. Kimi aporta 6 de esas 7.
    - **En 5, ninguna de las dos lo hacía, y la historia doble la crea el árbitro al fusionar:** HU-008, HU-012, HU-030, HU-032 y HU-034. Por ejemplo, «maintain and select geographic reference entries» (HU-008) o «receive and adjust an ordered proposal» (HU-012).
  - Es otra forma del mismo efecto: al conciliar, el árbitro tiende a sumar en lugar de elegir, y además hereda las historias dobles de B.
- **SOL escribe historias algo menos atómicas que en la evaluación 1:** 10,2 frente a 6,0 por cada 100. Es una sola ejecución, y el paso 119 dirá cuánto varía.
- **Las herramientas en bruto exageran todavía más:** Vale daría un 50 % de requisitos de la unión con defecto y la cifra revisada es un 5 %. Casi todo el ruido son las pasivas del disparador y las comas en las condiciones.

## Limitaciones

- **Un solo documento y una sola ejecución,** como en el paso 104.
- **La revisión de los avisos es de Claude,** con los criterios del paso 104. Para la memoria conviene que el autor revise al menos los casos dudosos:
  - las historias de la unión con dos acciones;
  - las dos palabras vagas.
- **AQUSA solo ve las conjunciones,** igual que en el paso 104.

## En palabras sencillas

Se pasaron dos herramientas públicas, hechas por otros investigadores, que revisan cómo están escritos los requisitos y las historias de usuario. Después se revisó a mano cada aviso, porque la mayoría son falsas alarmas.

**Requisitos:** los tres están bien escritos. El modelo nuevo comete algunos fallos de estilo más que SOL, como LUNA, pero la versión final que combina los dos queda tan bien como la de SOL.

**Historias:** la versión final tiene más historias que piden dos cosas a la vez que las de cada modelo por separado. Unas veces el árbitro hereda una historia doble del modelo nuevo, y otras, al juntar dos historias parecidas, suma lo que pide cada una en lugar de quedarse con una. No se pierde información, pero las historias quedan menos divididas de lo ideal.
