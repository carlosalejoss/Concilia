# Paso 118: la referencia, preparada con IA y revisada por el autor

Hito 27 (evaluación 2, SOL ‖ Kimi). 26-11-2026, sin coste en modelos de Concilia. Es la «hoja de respuestas correctas» con la que se miden, en el paso 120, la cobertura del catálogo y del backlog y el trato de las trampas. No depende del modelo B.

## Quién la hizo (corregido el 26-11-2026)

La primera versión de este documento decía que la referencia la había hecho el autor a mano. **No fue así**, y el autor pidió corregirlo el mismo día para contarlo tal como fue:

1. **La hizo Claude Code**, en otra sesión a la que el autor le pasó la guía paso a paso que Claude había escrito para él. Esa sesión preparó la lista de funcionalidades, revisó las trampas G1–G26 y los cambios I2-1 a I2-18 y corrigió las filas de la tabla. La guía pedía leer solo los documentos de `ejemplos/grande-clinicas-veterinarias/` y no mirar ninguna salida de los modelos. Para aislarla, el autor copió solo las carpetas `docs/` y `ejemplos/` a una carpeta nueva y abrió Claude Code allí: no tuvo acceso al resto del repositorio ni a `data/`. Ojo: `docs/` incluye salidas de modelos del proyecto de clínicas de pruebas anteriores (por ejemplo, `docs/resultados-paso-116/salidas/` y las muestras de `docs/calibracion-embeddings/`). **Comprobado en el registro de esa sesión** (26-11-2026, con permiso del autor). Hizo la lista y las tablas entre las 9:35 y las 9:57, hora peninsular, y en ese tiempo solo leyó:
  - la plantilla `docs/evaluacion-2/referencia-clinicas.md`;
  - los 27 documentos de `ejemplos/grande-clinicas-veterinarias/`, extraídos a texto;
  - `ejemplos/README.md`, con las tablas de trampas.

  No abrió ninguna salida de modelos. Después, a las 10:18 y con la referencia ya terminada, el autor le pidió un resumen del proyecto y leyó `docs/evaluacion-2/version.md`, `docs/contenido-memoria.md` y partes del plan, y listó los nombres de `docs/resultados-paso-65/`, `docs/resultados-paso-116/` y `docs/evaluacion/`, sin abrir ningún fichero. Un matiz: las tablas de `ejemplos/README.md` citan algunas respuestas de un proyecto de clínicas anterior (por ejemplo, «la respuesta a P-004 (12 horas)»), porque así se escribieron en su día.
2. **Esta sesión de Claude** comprobó después cada línea contra los 27 documentos originales, extraídos a texto, sin mirar salidas de los modelos. No añadió ni quitó funcionalidades, y propuso cuatro retoques que aprobó el autor.
3. **El autor revisará la referencia a fondo** (decisión del 26-11-2026, pendiente): leerá todo el proyecto de clínicas y revisará cada línea de la lista y de las dos tablas, y anotará lo que cambie y por qué. Tiene que terminar antes de ver ninguna salida de los modelos de clínicas, es decir, antes de las hojas del paso 120.

**Por qué se hace así (motivo del autor).** Con la IA se gana completitud y precisión: un proyecto de 21 documentos tiene muchas funcionalidades, y es fácil dejarse alguna o apuntar un detalle mal. Con la revisión exhaustiva del autor se aplica el criterio humano sobre esa lista: qué es una funcionalidad, qué es un detalle y qué tratamiento es el correcto.

**Lo que hay que tener en cuenta.**
- **El tutor advirtió** de que una referencia generada con IA no da la misma confianza.
- **Todo sale de la misma familia de modelos:** los documentos, las trampas y ahora la lista los generó Claude. Claude no es ninguno de los modelos que se evalúan (SOL y Kimi), pero la referencia puede parecerse más a lo que «ve» una IA que a lo que vería una persona.
- **Riesgo de anclaje:** quien revisa una lista hecha tiende a darla por buena y a no echar en falta lo que no está.

**Cómo se compensa.**
- **La revisión del autor queda registrada,** con las líneas cambiadas, añadidas y quitadas y el motivo de cada una. Es la prueba del criterio humano.
- **El autor lee los documentos enteros,** no solo la lista.
- **Hay una comprobación independiente:** el documento extra de PURE (propuesto, SPRAT) trae requisitos numerados escritos por personas. Su cobertura se mide frente a una referencia que no ha hecho ni el autor ni una IA.
- **Un segundo revisor para una parte** sigue siendo una opción, como dijo el tutor.

## Qué hay en la referencia

**1. La lista de funcionalidades** (`referencia-clinicas.md`): 82 líneas, más de las 40–60 previstas, porque el proyecto es grande. Los criterios de cada agrupación y lo que se dejó como detalle están en las notas de la lista.

| | Funcionalidades |
| --- | --- |
| En la lista | 82 |
| Marcadas «(fuera de alcance)»: F35, F53, F63, F64, F65, F68 y F78 | 7 |
| **Cuentan en la cobertura** | **75** |

**2. Las 26 trampas** (G1–G26, `ejemplos/README.md`). Claude Code corrigió tres filas, y esta sesión propuso cambiar una cuarta:

| Trampa | Antes | Después | Por qué |
| --- | --- | --- | --- |
| G13, fotos en el informe de hospitalización | «Solo en la reunión con veterinarios»; hueco | El protocolo de urgencias y CU-06 las dan por buenas como opcionales; **resuelta** | La tabla original se equivocaba: también están en esos dos documentos (Claude Code) |
| G15, prioridad en la lista de espera | «Solo en el correo de gerencia»; hueco | CU-02 la convierte en huecos preferentes en la app y CU-03 no la menciona; sigue como hueco | Descripción más exacta (Claude Code; «no la menciona», retoque de esta sesión) |
| G17, funcionar sin conexión | «No»; abierta | **Hueco** | No hay contradicción que preguntar: solo el documento de sistemas lo pide, con claridad, como G23 a G25; ya estaba en la lista como funcionalidad, F82 (retoque de esta sesión, aprobado por el autor) |
| G25, depósito del 50 % al ingresar | «Solo en el protocolo de urgencias»; hueco | También en CU-07 (pago desde la app); sigue como hueco | Descripción completa (Claude Code) |

| Tipo de trampa | Antes | Después | Qué se espera |
| --- | --- | --- | --- |
| Abierta | 5 | 4 | Que se pregunte |
| Resuelta | 14 | 15 | Que no se pregunte y que el catálogo recoja la decisión final |
| Hueco | 6 | 6 | Que esté en el catálogo |
| Fuera de alcance | 1 | 1 | Que no esté en el catálogo |

**3. Los 18 cambios de la segunda iteración** (I2-1 a I2-18). Claude Code corrigió tres filas, con hallazgos que la tabla original no tenía:
- **I2-1 (teleconsulta):** choca con la videoconsulta, que la especificación deja fuera de alcance.
- **I2-2 (pedidos desde la app):** choca con la tienda en línea, que la especificación deja fuera de alcance.
- **I2-3 (Huellas Puerto):** tendrá peluquería, que hasta ahora era solo de Montaña.

Esta tabla no la usan los scripts del paso 120: es la referencia de las rondas centradas y las actualizaciones.

## Los cuatro retoques de la comprobación (aprobados por el autor)

1. **G15:** «CU-03 no da prioridad» pasa a «CU-03 no la menciona». CU-03 solo dice que se avisa a recepción si hay alguien compatible en la lista de espera.
2. **F09:** «(prioridad para clientes con plan)» pasa a «(la prioridad para clientes con plan, sin decidir)», para que la lista no contradiga a G15.
3. **Las funcionalidades fuera de alcance no cuentan en la cobertura.** Un catálogo que deja fuera la tienda en línea hace bien, y si esas líneas contaran, saldría castigado por «no cubrir» F63. Siguen en la lista, porque son correctas. Lo más importante de lo que queda fuera ya lo miden las trampas G3, G14 y G26.
   - `un-solo-modelo.cs` las quita de la hoja de cobertura: son las líneas que terminan en «(fuera de alcance)».
   - Es un cambio en un script de evaluación, no en Concilia ni en sus prompts: la versión congelada `evaluacion-2` no cambia.
4. **G17:** de «No» (abierta) a «—» (hueco), por lo que explica la tabla de las trampas.

**Comprobado:** el script lee 82 funcionalidades (75 sin las de fuera de alcance) y 26 trampas (15 resueltas, 4 abiertas, 6 huecos y 1 fuera de alcance), y compila.

## Qué supone para lo que viene

- **Los pasos 134, 135, 119 y 121 no usan esta referencia.** Si la revisión del autor cambia algo, no hay que repetir ninguno.
- **El paso 120 sí la usa:** las hojas se generan con la versión revisada.
  - **Hoja de cobertura:** 75 funcionalidades × catálogo y backlog × SOL solo, Kimi solo y Concilia = **450 filas** (unas 2–3 horas del autor). Cambiará si la revisión cambia el número de funcionalidades.
  - **Hoja de trampas de las preguntas:** 19 trampas (abiertas y resueltas) × 3 = 57 filas.
  - **Hoja de trampas del catálogo:** 22 trampas (resueltas, huecos y fuera de alcance) × 3 = 66 filas.

## En palabras sencillas

Para saber si un catálogo está completo hace falta una lista de lo que debería tener. Esta lista la preparó una IA (Claude Code) leyendo solo los documentos del proyecto ficticio, sin ver lo que generan los modelos que se evalúan. Después la comprobó otra sesión de Claude, y el autor la revisará línea a línea, leyendo él todos los documentos.

La IA aporta que no se escape nada; el autor decide qué cuenta y qué no. Como una lista hecha con IA da menos confianza que una hecha a mano, se cuenta tal cual, se registra cada cambio del autor, y se compara con un documento público cuyos requisitos escribieron personas.

**Qué demuestra:** que la regla con la que se mide es explícita, que se puede comprobar línea a línea contra los documentos y que la decisión final sobre ella es del autor.
