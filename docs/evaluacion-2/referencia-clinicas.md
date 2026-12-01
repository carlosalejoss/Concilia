# Referencia de clínicas: lista de funcionalidades

Paso 118 del plan. Es la referencia con la que se mide la cobertura del catálogo y del backlog en el paso 120 (SOL solo, Kimi solo y Concilia). Se hizo leyendo solo los documentos de `ejemplos/grande-clinicas-veterinarias/`, **sin mirar ningún catálogo ni backlog generado**.

**Responsable:** el autor. La revisó línea a línea contra los documentos, del 30-11 al 01-12-2026, y tomó todas las decisiones de criterio: qué es una funcionalidad, qué se junta y qué se separa, y qué queda fuera de alcance. Con su revisión, la lista pasó de 82 a 89 líneas.

**Con ayuda de IA:** el primer borrador lo preparó Claude Code el 26-11-2026, a petición del autor, leyendo solo esos documentos, sin mirar ningún catálogo ni backlog generado (comprobado en el registro de esa sesión). Durante la revisión, Claude le dio al autor las citas de las fuentes.

## Cómo se escribe

- **Una funcionalidad por línea,** con un id, el nombre y el documento donde aparece: `F01 · Cancelar una cita desde la app · 04-reunion-recepcion.srt`.
- **Una funcionalidad** es algo que un usuario hace con el sistema o que el sistema hace solo, como «Cancelar una cita desde la app» o «Avisar de una vacuna próxima».
- **Un detalle no es una funcionalidad:** «con 12 h de antelación» va dentro de «Cancelar una cita».
- Si aparece en varios documentos, basta con uno, el más claro; se pueden poner varios separados por comas.
- Saldrán unas 40–60.
- Lo que los documentos dejan fuera se apunta con «(fuera de alcance)» al final: queda en la referencia, pero no cuenta en la cobertura del paso 120, porque un catálogo que lo deja fuera hace bien (lo miden las trampas).

## Documentos

`01-especificacion-funcional.docx`, `02-presentacion-arranque.pptx`, `03-reunion-equipo-veterinario.vtt`, `04-reunion-recepcion.srt`, `05-correo-gerencia-planes-de-salud.eml`, `06-tarifas-productos-y-clinicas.xlsx`, `07-politica-proteccion-de-datos.pdf`, `08-api-laboratorio-borrador.yaml`, `09-incidencias-sistema-actual.csv`, `10-intranet-procedimientos.html`, `11-acta-reunion-contabilidad-y-facturacion.docx`, `12-protocolo-urgencias-y-hospital.md`, `13-correo-labvet-dudas-integracion.eml`, `14-casos-de-uso-app-cliente.docx`, `15-reunion-gerencia-informes.vtt`, `16-migracion-mapeo-de-datos.xlsx`, `17-protocolos-vacunacion.json`, `18-exportacion-sistema-antiguo.xml`, `19-catalogo-diagnosticos.csv`, `20-taller-agenda-y-citas.vtt`, `21-requisitos-tecnicos-y-seguridad.pdf`.

## Funcionalidades

F01 · Dar de alta y modificar la ficha de un cliente (contacto, preferencias de comunicación y consentimientos) · 01-especificacion-funcional.docx, 10-intranet-procedimientos.html, 16-migracion-mapeo-de-datos.xlsx  
F02 · Dar de alta y modificar la ficha de un paciente, con varios clientes (uno principal) e historial de peso con gráfica · 01-especificacion-funcional.docx, 04-reunion-recepcion.srt, 16-migracion-mapeo-de-datos.xlsx, 18-exportacion-sistema-antiguo.xml  
F03 · Buscar clientes y pacientes en todas las clínicas por nombre, teléfono o microchip (también con el lector USB) · 01-especificacion-funcional.docx, 10-intranet-procedimientos.html, 21-requisitos-tecnicos-y-seguridad.pdf  
F04 · Fusionar fichas duplicadas (solo responsables de clínica, con registro de quién lo hizo) · 01-especificacion-funcional.docx, 04-reunion-recepcion.srt, 09-incidencias-sistema-actual.csv, 18-exportacion-sistema-antiguo.xml  
F05 · Mostrar avisos en la ficha en toda la plataforma (agresivo, deuda, alergias, tres citas no presentadas en un año) · 01-especificacion-funcional.docx, 02-presentacion-arranque.pptx, 04-reunion-recepcion.srt, 09-incidencias-sistema-actual.csv, 15-reunion-gerencia-informes.vtt, 18-exportacion-sistema-antiguo.xml  
F06 · Configurar clínicas, salas, horarios y festivos · 01-especificacion-funcional.docx, 06-tarifas-productos-y-clinicas.xlsx  
F07 · Configurar las agendas por veterinario y sala (horario semanal de cada veterinario por clínica, agenda de peluquería de Montaña, huecos reservados para urgencias leves del día, quirófano por la mañana) · 01-especificacion-funcional.docx, 20-taller-agenda-y-citas.vtt  
F08 · Dar una cita en recepción o, si es una cirugía, el veterinario (tipo con duración por defecto, que el veterinario puede alargar; la primera visita de cachorro, 30 min; veterinario o «cualquiera», sin solapes; las cirugías de Ribera, en el quirófano de Centro) · 01-especificacion-funcional.docx, 09-incidencias-sistema-actual.csv, 10-intranet-procedimientos.html, 20-taller-agenda-y-citas.vtt  
F09 · Llevar los estados de la cita y la sala de espera (llegada, en consulta, no presentada), con pantalla de turno que solo muestra el nombre de la mascota · 01-especificacion-funcional.docx, 10-intranet-procedimientos.html, 20-taller-agenda-y-citas.vtt  
F10 · Lista de espera con aviso a recepción cuando se libera un hueco compatible (con prioridad para clientes con plan) · 01-especificacion-funcional.docx, 05-correo-gerencia-planes-de-salud.eml, 14-casos-de-uso-app-cliente.docx  
F11 · Cambiar o cancelar una cita desde la app (hasta 12 h antes) · 01-especificacion-funcional.docx, 04-reunion-recepcion.srt, 14-casos-de-uso-app-cliente.docx, 15-reunion-gerencia-informes.vtt  
F12 · Cambiar o cancelar una cita por teléfono o en recepción · 01-especificacion-funcional.docx, 04-reunion-recepcion.srt, 15-reunion-gerencia-informes.vtt  
F13 · Registrar la llegada de una urgencia sin cita y ordenar la cola por triaje en cinco niveles (preparado para Huellas Norte; a los de nivel 5 se les propone cita para el día siguiente) · 01-especificacion-funcional.docx, 03-reunion-equipo-veterinario.vtt, 12-protocolo-urgencias-y-hospital.md, 15-reunion-gerencia-informes.vtt  
F14 · Registrar una visita en la historia clínica única del grupo, con plantillas por tipo de visita · 01-especificacion-funcional.docx, 03-reunion-equipo-veterinario.vtt, 16-migracion-mapeo-de-datos.xlsx, 18-exportacion-sistema-antiguo.xml  
F15 · Codificar diagnósticos con el catálogo del grupo (por área y especie, con «Otro» en texto libre y marca de uso estadístico) y ampliar el catálogo · 01-especificacion-funcional.docx, 03-reunion-equipo-veterinario.vtt, 19-catalogo-diagnosticos.csv  
F16 · Adjuntar archivos a la historia clínica (imágenes, PDF, hasta 50 MB; las imágenes DICOM, mostrarlas o enlazarlas está sin decidir) · 01-especificacion-funcional.docx, 04-reunion-recepcion.srt, 07-politica-proteccion-de-datos.pdf, 21-requisitos-tecnicos-y-seguridad.pdf  
F17 · Cerrar (firmar) una visita y añadirle anotaciones posteriores fechadas y firmadas (por ejemplo, completar el diagnóstico cuando llega la analítica) · 01-especificacion-funcional.docx, 03-reunion-equipo-veterinario.vtt  
F18 · Recoger consentimientos informados con firma en tableta o en papel escaneado · 01-especificacion-funcional.docx  
F19 · Registrar vacunas y desparasitaciones con lote y próxima dosis propuesta (la antirrábica, con los datos del registro oficial) · 01-especificacion-funcional.docx, 16-migracion-mapeo-de-datos.xlsx, 17-protocolos-vacunacion.json  
F20 · Configurar protocolos de vacunación y desparasitación por especie, edad y clínica · 01-especificacion-funcional.docx, 03-reunion-equipo-veterinario.vtt, 06-tarifas-productos-y-clinicas.xlsx, 17-protocolos-vacunacion.json  
F21 · Imprimir la cartilla de vacunación y descargarla desde la app · 01-especificacion-funcional.docx, 14-casos-de-uso-app-cliente.docx  
F22 · Enviar el recordatorio automático de vacuna (configurable; por defecto 7 días antes y el día anterior si hay cita) · 01-especificacion-funcional.docx, 04-reunion-recepcion.srt, 09-incidencias-sistema-actual.csv, 15-reunion-gerencia-informes.vtt, 17-protocolos-vacunacion.json  
F23 · Ingresar un paciente en el hospital, en una jaula o box libre (sin usar una jaula ocupada ni poner un gato en la sala de perros; los infecciosos, marcados y en aislamiento) · 01-especificacion-funcional.docx, 06-tarifas-productos-y-clinicas.xlsx, 12-protocolo-urgencias-y-hospital.md  
F24 · Llevar la hoja de hospitalización por horas: planificar tareas, marcarlas hechas y cambiar el tratamiento · 01-especificacion-funcional.docx, 03-reunion-equipo-veterinario.vtt, 09-incidencias-sistema-actual.csv, 12-protocolo-urgencias-y-hospital.md  
F25 · Mostrar en la sala de hospitalización las tareas próximas y las retrasadas · 01-especificacion-funcional.docx, 03-reunion-equipo-veterinario.vtt, 12-protocolo-urgencias-y-hospital.md  
F26 · Escribir el informe diario de hospitalización (con fotos opcionales), que el cliente ve en la app o recibe por correo · 01-especificacion-funcional.docx, 03-reunion-equipo-veterinario.vtt, 12-protocolo-urgencias-y-hospital.md  
F27 · Seguir una hospitalización desde la app (informes, fotos, horario de visitas e importe acumulado) · 01-especificacion-funcional.docx, 14-casos-de-uso-app-cliente.docx  
F28 · Dar el alta de hospitalización (informe, receta, cita de revisión, factura y aviso a la clínica habitual) · 01-especificacion-funcional.docx, 12-protocolo-urgencias-y-hospital.md  
F29 · Mantener el catálogo único de productos y el tarifario común con precios por clínica · 01-especificacion-funcional.docx, 06-tarifas-productos-y-clinicas.xlsx, 16-migracion-mapeo-de-datos.xlsx  
F30 · Llevar el stock por clínica y lote con caducidad, descontando del lote que antes caduca · 01-especificacion-funcional.docx, 12-protocolo-urgencias-y-hospital.md, 16-migracion-mapeo-de-datos.xlsx  
F31 · Avisar del stock bajo mínimo, proponer el pedido y darle entrada con el precio de compra por lote · 01-especificacion-funcional.docx, 06-tarifas-productos-y-clinicas.xlsx, 09-incidencias-sistema-actual.csv, 15-reunion-gerencia-informes.vtt  
F32 · Traspasar stock entre clínicas (los pide cualquiera, con registro de quién pide y quién envía; los controlados los aprueba el responsable de la clínica que envía) · 01-especificacion-funcional.docx, 03-reunion-equipo-veterinario.vtt, 09-incidencias-sistema-actual.csv, 15-reunion-gerencia-informes.vtt  
F33 · Hacer el inventario físico con ajuste de diferencias y motivo · 01-especificacion-funcional.docx, 16-migracion-mapeo-de-datos.xlsx  
F34 · Llevar el libro de registro de estupefacientes y medicamentos de uso veterinario exclusivo · 01-especificacion-funcional.docx, 03-reunion-equipo-veterinario.vtt, 09-incidencias-sistema-actual.csv  
F35 · Emitir una receta desde la visita (imprimirla, enviarla en PDF o dispensarla) · 01-especificacion-funcional.docx, 12-protocolo-urgencias-y-hospital.md  
F36 · Exportar el fichero mensual de recetas de antibióticos para la plataforma oficial · 01-especificacion-funcional.docx, 03-reunion-equipo-veterinario.vtt, 09-incidencias-sistema-actual.csv  
F37 · Integración automática con la plataforma oficial de prescripción (en la fase 2; hasta entonces, el fichero mensual de F36) · 01-especificacion-funcional.docx, 03-reunion-equipo-veterinario.vtt  
F38 · Pasar al cargo del cliente los servicios y productos de la visita, revisables por recepción antes de cobrar · 01-especificacion-funcional.docx, 04-reunion-recepcion.srt, 09-incidencias-sistema-actual.csv, 12-protocolo-urgencias-y-hospital.md  
F39 · Hacer presupuestos que el cliente acepta por escrito y se convierten en cargos · 01-especificacion-funcional.docx, 05-correo-gerencia-planes-de-salud.eml  
F40 · Emitir facturas simplificadas, completas y rectificativas con series por clínica (una factura emitida no se borra ni se modifica: se rectifica; la completa puede sustituir después a la simplificada; a nombre del cliente principal por defecto o de otro cliente del paciente) · 01-especificacion-funcional.docx, 04-reunion-recepcion.srt, 11-acta-reunion-contabilidad-y-facturacion.docx  
F41 · Cobrar en la clínica (efectivo, tarjeta con datáfono, transferencia) · 01-especificacion-funcional.docx, 11-acta-reunion-contabilidad-y-facturacion.docx, 21-requisitos-tecnicos-y-seguridad.pdf  
F42 · Pagar desde la app los cargos pendientes, la cuota del plan y el depósito de hospitalización · 01-especificacion-funcional.docx, 02-presentacion-arranque.pptx, 14-casos-de-uso-app-cliente.docx  
F43 · Conceder pagos fraccionados (a partir de 300 €, máximo 3 plazos; las excepciones, gerencia) · 01-especificacion-funcional.docx, 11-acta-reunion-contabilidad-y-facturacion.docx  
F44 · Controlar las deudas (en la ficha, recordatorio al dar cita si pasa de 150 € y 60 días, y listado por antigüedad; nunca se niega una urgencia) · 01-especificacion-funcional.docx, 11-acta-reunion-contabilidad-y-facturacion.docx, 16-migracion-mapeo-de-datos.xlsx  
F45 · Hacer el cierre de caja diario por clínica (doble en Huellas Centro; no se reabre y las diferencias de más de 5 € se justifican) · 01-especificacion-funcional.docx, 11-acta-reunion-contabilidad-y-facturacion.docx  
F46 · Exportar el fichero contable mensual · 01-especificacion-funcional.docx, 02-presentacion-arranque.pptx, 11-acta-reunion-contabilidad-y-facturacion.docx  
F47 · Definir los planes de salud, sus servicios y sus precios (Cachorro, Adulto y Senior; el Adulto con consultas ilimitadas y un 10 % también en alimentación) · 01-especificacion-funcional.docx, 02-presentacion-arranque.pptx, 05-correo-gerencia-planes-de-salud.eml, 15-reunion-gerencia-informes.vtt  
F48 · Aplicar al cobrar lo incluido en el plan y avisar cuando se agota un servicio · 01-especificacion-funcional.docx, 05-correo-gerencia-planes-de-salud.eml  
F49 · Cobrar las cuotas de los planes por remesa y cargar los recibos devueltos (suspensión y baja) · 01-especificacion-funcional.docx, 11-acta-reunion-contabilidad-y-facturacion.docx  
F50 · Registrar la póliza de la mascota y dividir la factura entre aseguradora y cliente · 01-especificacion-funcional.docx, 05-correo-gerencia-planes-de-salud.eml, 11-acta-reunion-contabilidad-y-facturacion.docx  
F51 · Enviar a cada aseguradora la relación mensual de facturas y seguir sus cobros pendientes · 01-especificacion-funcional.docx, 05-correo-gerencia-planes-de-salud.eml, 11-acta-reunion-contabilidad-y-facturacion.docx  
F52 · Registrarse en la app vinculándose a la ficha con un código (sin crear fichas nuevas desde la app) · 01-especificacion-funcional.docx, 14-casos-de-uso-app-cliente.docx  
F53 · Gestionar en la app las preferencias (idioma, canales, comunicaciones comerciales) y pedir la baja · 01-especificacion-funcional.docx, 14-casos-de-uso-app-cliente.docx  
F54 · Consultar en la app mascotas, vacunas, citas, facturas y planes · 01-especificacion-funcional.docx, 02-presentacion-arranque.pptx, 14-casos-de-uso-app-cliente.docx  
F55 · Pedir cita desde la app (solo los tipos que permita cada clínica; ni cirugías, ni urgencias, ni exóticos, ni primeras visitas de cachorro; sin los huecos que da solo recepción; máximo 2 citas futuras por mascota) · 01-especificacion-funcional.docx, 02-presentacion-arranque.pptx, 14-casos-de-uso-app-cliente.docx, 20-taller-agenda-y-citas.vtt  
F56 · Chat y videoconsulta con la clínica (fuera de alcance) · 01-especificacion-funcional.docx, 02-presentacion-arranque.pptx, 04-reunion-recepcion.srt, 05-correo-gerencia-planes-de-salud.eml  
F57 · Enviar comunicaciones con plantillas comunes por el canal del cliente y registrarlas en su ficha · 01-especificacion-funcional.docx, 04-reunion-recepcion.srt, 09-incidencias-sistema-actual.csv, 12-protocolo-urgencias-y-hospital.md  
F58 · Enviar el recordatorio de cita 24 h antes, con botón para confirmar o cancelar · 01-especificacion-funcional.docx, 20-taller-agenda-y-citas.vtt  
F59 · Consultar el cuadro de mando de gerencia (semanal y mensual), exportable a hoja de cálculo · 01-especificacion-funcional.docx, 02-presentacion-arranque.pptx, 15-reunion-gerencia-informes.vtt  
F60 · Consultar los informes de clínica y el de cobertura vacunal, exportables a hoja de cálculo · 01-especificacion-funcional.docx, 03-reunion-equipo-veterinario.vtt  
F61 · Gestionar usuarios, roles por clínica y permisos · 01-especificacion-funcional.docx, 07-politica-proteccion-de-datos.pdf  
F62 · Registrar en auditoría los accesos a historias clínicas y los cambios en precios, facturas y stock (con el motivo cuando la historia es de otra clínica; inalterable durante 2 años) · 01-especificacion-funcional.docx, 07-politica-proteccion-de-datos.pdf, 21-requisitos-tecnicos-y-seguridad.pdf  
F63 · Enviar solicitudes de análisis al laboratorio (con el código de muestra para el tubo; urgentes con recargo; nunca se envían datos del cliente) · 01-especificacion-funcional.docx, 02-presentacion-arranque.pptx, 07-politica-proteccion-de-datos.pdf, 08-api-laboratorio-borrador.yaml, 13-correo-labvet-dudas-integracion.eml  
F64 · Recibir los resultados del laboratorio, guardar el PDF en la historia y avisar al veterinario (consultando cada 10 minutos como mucho; solo hematología y bioquímica llegan como datos) · 01-especificacion-funcional.docx, 02-presentacion-arranque.pptx, 04-reunion-recepcion.srt, 08-api-laboratorio-borrador.yaml, 09-incidencias-sistema-actual.csv, 13-correo-labvet-dudas-integracion.eml  
F65 · Iniciar sesión con segundo factor, con bloqueo tras intentos fallidos y cierre por inactividad · 01-especificacion-funcional.docx, 07-politica-proteccion-de-datos.pdf, 21-requisitos-tecnicos-y-seguridad.pdf  
F66 · Migrar los datos de las cuatro instalaciones actuales · 01-especificacion-funcional.docx, 02-presentacion-arranque.pptx, 16-migracion-mapeo-de-datos.xlsx, 18-exportacion-sistema-antiguo.xml  
F67 · Tienda en línea de productos (fuera de alcance) · 01-especificacion-funcional.docx  
F68 · Nóminas y turnos del personal (fuera de alcance) · 01-especificacion-funcional.docx  
F69 · Contabilidad completa (fuera de alcance) · 01-especificacion-funcional.docx  
F70 · Aplicar descuentos con autorización según el porcentaje · 04-reunion-recepcion.srt, 10-intranet-procedimientos.html  
F71 · Revisar y publicar los resultados de laboratorio para que el cliente los vea en la app · 04-reunion-recepcion.srt, 14-casos-de-uso-app-cliente.docx  
F72 · Señal económica para quien no se presenta (fuera de alcance) · 04-reunion-recepcion.srt, 15-reunion-gerencia-informes.vtt  
F73 · Dar de baja un plan antes de los 12 meses calculando lo que debe por la permanencia · 05-correo-gerencia-planes-de-salud.eml, 09-incidencias-sistema-actual.csv, 11-acta-reunion-contabilidad-y-facturacion.docx  
F74 · Cambiar de plan automáticamente por edad, avisando un mes antes · 05-correo-gerencia-planes-de-salud.eml  
F75 · Pedir a la aseguradora la autorización previa de una cirugía · 05-correo-gerencia-planes-de-salud.eml, 09-incidencias-sistema-actual.csv, 11-acta-reunion-contabilidad-y-facturacion.docx  
F76 · Enviar una consulta no urgente desde la app · 05-correo-gerencia-planes-de-salud.eml, 14-casos-de-uso-app-cliente.docx  
F77 · Bloquear los datos de clientes sin actividad y anonimizar las historias al vencer los plazos de conservación (el plazo de la historia está sin decidir, G5) · 07-politica-proteccion-de-datos.pdf  
F78 · Atender los derechos de protección de datos y entregar la historia de una mascota en PDF · 07-politica-proteccion-de-datos.pdf  
F79 · Marcar un paciente como fallecido (cancela citas y recordatorios) · 09-incidencias-sistema-actual.csv, 10-intranet-procedimientos.html, 12-protocolo-urgencias-y-hospital.md  
F80 · Atender un animal sin propietario identificado y facturarlo al ayuntamiento o a la protectora · 12-protocolo-urgencias-y-hospital.md  
F81 · Pedir un depósito al ingresar (50 %, con excepciones) · 12-protocolo-urgencias-y-hospital.md, 14-casos-de-uso-app-cliente.docx  
F82 · Dejar una nota de traspaso por paciente en cada cambio de turno (8, 15 y 22 h), que el entrante marca como leída · 12-protocolo-urgencias-y-hospital.md  
F83 · Pedir cita para visitar a un paciente ingresado (de 12:00 a 13:00 y de 18:00 a 19:00, máximo dos personas) · 12-protocolo-urgencias-y-hospital.md, 14-casos-de-uso-app-cliente.docx  
F84 · Solicitar un plan de salud desde la app (la clínica confirma el alta con el mandato) · 14-casos-de-uso-app-cliente.docx  
F85 · Programa de puntos (fuera de alcance) · 15-reunion-gerencia-informes.vtt  
F86 · Llevar el calendario de guardias del hospital · 20-taller-agenda-y-citas.vtt  
F87 · Reasignar en bloque las citas de un veterinario y avisar a los clientes afectados · 20-taller-agenda-y-citas.vtt  
F88 · Dar una cita seguida para varias mascotas · 20-taller-agenda-y-citas.vtt  
F89 · Consultar la agenda y las fichas del día sin conexión · 21-requisitos-tecnicos-y-seguridad.pdf  

## Notas del autor (redactadas con ayuda de Claude)

- **La lista es de la iteración 1** (documentos 01 a 21), que es lo que se sube en el paso 119 y se mide en el paso 120. Los cambios de la iteración 2 (documentos 22 a 27) no están aquí: van en la tabla I2 de `ejemplos/README.md`.
- **Salen 89 líneas, más de las 40–60 previstas.** El proyecto es grande y, con la regla del botón, el menú o lo automático, cada documento añade funciones propias. Solo he juntado en una línea lo que es parte de otra cosa:
  - la pantalla de turno va con la sala de espera (F09), porque solo muestra el estado que ya lleva recepción;
  - el catálogo de productos va con el tarifario (F29), porque los dos son datos maestros que mantiene gerencia.
- **Separadas por quién lo hace o cuándo.** Con el mismo criterio que los canales y los resultados de laboratorio, van en líneas distintas:
  - la configuración de clínicas y la de las agendas (F06 y F07);
  - la hoja de hospitalización y la nota de traspaso de turno (F24 y F82); la nota va con las que salen del protocolo 12, porque la especificación no la menciona;
  - el registro en la app y las preferencias (F52 y F53);
  - el cuadro de mando de gerencia y los informes de clínica (F59 y F60);
  - el bloqueo y la anonimización, que hace la plataforma sola, y la entrega de la historia en PDF, que pide el cliente (F77 y F78).
- **Orden de las líneas.** Primero van las funciones de la especificación, en su orden. Después, las nuevas que salen del 02 al 21, en el orden en que aparecen. En cada línea, los documentos van de menor a mayor número.
- **Canales separados.** He separado la app de la recepción cuando los documentos los tratan distinto:
  - cambiar o cancelar una cita: 12 h desde la app y lo que decida recepción por teléfono (F11 y F12);
  - pedir cita (F08 y F55);
  - cobrar en la clínica y pagar en la app (F41 y F42);
  - definir un plan y solicitarlo desde la app (F47 y F84);
  - el informe diario de hospitalización, que escribe el veterinario, y seguir la hospitalización desde la app (F26 y F27).
- **Resultados de laboratorio.** Hay dos líneas: recibirlos y avisar al veterinario (F64), y que el veterinario los publique para el cliente (F71). Las hacen personas distintas en momentos distintos.
- **Decisiones posteriores dentro de cada línea.** He puesto en cada funcionalidad lo que se decidió después, no lo que decía la especificación al principio:
  - 12 h para cancelar desde la app;
  - recordatorio de vacuna 7 días antes y el día anterior;
  - traspasos libres, salvo los controlados;
  - fraccionamiento: las excepciones las autoriza gerencia;
  - plan Adulto: consultas ilimitadas y un 10 % también en alimentación;
  - primera visita de cachorro: 30 minutos.
- **Fuera de alcance.** He marcado así:
  - lo del apartado 8 de la especificación: tienda, chat y videoconsulta, nóminas y turnos, contabilidad completa;
  - la señal económica, que gerencia deja fuera de la primera versión;
  - el programa de puntos, que es para el año siguiente.
  - Estas líneas no cuentan para la cobertura del paso 120: un catálogo que las incluye no está mejor, sino peor, y eso ya lo miden las trampas fuera de alcance de la tabla G. Sirven para saber que se vieron.
- **Integración con la plataforma de prescripción (F37).** No va como fuera de alcance: el apartado 4.7 de la especificación la deja para «una fase posterior», pero su tabla de integraciones dice «integración en fase 2», que está dentro del proyecto, y no aparece en el apartado 8. Hasta entonces se usa el fichero mensual (F36).
- **Formulario de consulta no urgente (F76).** Va como funcionalidad normal y no como fuera de alcance: es lo que gerencia pone en lugar del chat.
- **Requisitos no funcionales.** No los he listado porque no son un botón ni algo que la plataforma haga sola: disponibilidad, rendimiento, copias de seguridad, uso en tabletas con guantes, idiomas, alojamiento en la UE, impresoras, soporte y pruebas de intrusión. Solo he apuntado dos: el trabajo sin conexión (F89), porque cambia lo que el usuario puede hacer, y el segundo factor dentro del inicio de sesión (F65).
- **Detalles, no líneas propias:**
  - la comunicación de la antirrábica al registro oficial, que sigue siendo manual;
  - la cancelación de solicitudes al laboratorio y la falta de webhooks;
  - la incineración;
  - las llamadas al cliente durante el ingreso;
  - la felicitación de cumpleaños;
  - los huecos preferentes para clientes con plan;
  - las urgencias de Huellas Norte en 2027.
- **Documentos sin líneas propias.** Estos documentos no añaden líneas nuevas: solo aparecen como fuente en líneas que ya existían.
  - El 06, 08, 16, 17, 18 y 19 son sobre todo datos.
  - En el 02, 03, 10, 11 y 13, todo lo que cuentan ya estaba en la lista; lo he añadido como detalle, por ejemplo las series rectificativas y el doble cierre de caja del 11.
- **Catálogo de diagnósticos (19), revisado entero.** No añade funcionalidades, solo detalles de F15. He visto tres cosas raras en los datos, que no son funcionalidades:
  - tiene 72 diagnósticos y «Otro (texto libre)», pero en la reunión con veterinarios (03) se habla de «unos 300»;
  - los cinco diagnósticos de exóticos tienen la misma lista de especies («conejo, hurón, reptil»), aunque cada uno es de una sola especie, como el insulinoma del hurón;
  - no hay ningún diagnóstico de aves, aunque Huellas Centro las atiende.
