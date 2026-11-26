# SPRAT: los requisitos del propio documento (referencia escrita por personas)

Referencia del documento extra de PURE de la evaluación 2. Son los 70 requisitos numerados de la especificación de SPRAT, tal como los escribieron sus autores, con su prioridad. Sirven para medir la cobertura del catálogo frente a una referencia que no ha hecho ni el autor ni una IA.

- **Fuente:** dataset PURE 2.0 (Ferrari, Spagnolo y Gnesi, RE 2017; Zenodo 7118517, licencia CC BY 4.0), documento `req/2004 - sprat.pdf`: *Security and Privacy Requirements Analysis Tool (SPRAT) Software Requirements Specification*, de N. Jain, A. I. Antón, Q. He, W. Stufflebeam y J. Frink (North Carolina State University, 2004). SHA-256 del PDF: `6a5f54ed6401cb947abf9af27c781786a86c55768c3edb51e0d9e74d27bf2beb`.
- **Cómo se extrajo:** con `pdftotext`, cada «Requirement Definition» con el id que lo precede y la «Priority» de su bloque, sin cambiar el texto (salvo quitar un número de página pegado). 69 son `FR`/`NFR` de la sección 3 y uno, `SR 1`, de la sección 4.
- **Prioridad del documento:** 1, alta (crítico, debe cumplirse); 2, media; 3, baja (deseable, no necesario). Hay 23 de prioridad 1, 2 de prioridad 2 y 45 de prioridad 3.
- **Ojo, el alcance:** la respuesta a la pregunta P-001 de la ronda (una decisión del cliente, respondida con la regla del paso 105) deja fuera de esta versión el trabajo de prioridad 3, salvo lo de GSM, ADM y RS que haga falta como base. La cobertura se da frente a los 70 y frente a los 25 de prioridad 1 y 2.

| Id | Prioridad | Requirement Definition |
| --- | --- | --- |
| FR-UA 1 | 1 | The system shall support an administrator level. |
| FR-UA 2 | 1 | The system shall support a project manager level. |
| FR-UA 3 | 1 | The system shall support an analyst level. |
| FR-UA 4 | 1 | The system shall support a guest level. |
| NFR-UAM 1 | 1 | The system shall allow all users to have different access levels to the projects. |
| NFR-UAM 2 | 1 | The system shall allow secure storage of passwords in the database. |
| NFR-UAM 3 | 1 | The system shall allow users to securely log onto the system. |
| FR-GSM 1 | 3 | The system shall allow analysts to add a new goal. |
| FR-GSM 2 | 3 | The system shall provide templates for goals, scenarios, P3P statments, EPAL rules and access control policies. |
| FR-GSM 3 | 3 | The system shall allow analysts to classify goals. |
| FR-GSM 4 | 3 | The system shall allow multiple subject classifications for each goal. |
| FR-GSM 5 | 3 | The system shall provide the ability to dynamically add a new classification type of goals to the tool. |
| FR-GSM 6 | 3 | The system shall allow the analysts to request a new classification type of goals and also allow the project manager to create that classification type. |
| FR-GSM 7 | 3 | The system shall provide the ability to update an existing goal. |
| FR-GSM 8 | 3 | The system shall provide the ability to delete a goal. |
| FR-GSM 9 | 3 | The system shall provide the ability to automatically propagate associated policy information upon deletion or replacement of a goal. |
| FR-GSM 10 | 3 | The system shall maintain traceability links between a goal and the policy from which the goal was derived. |
| FR-GSM 11 | 3 | The system shall provide the ability to display the number of occurrences of a goal in a policy, in multiple policies and within a domain. |
| FR-GSM 12 | 3 | The system shall provide the ability to display the number of different goals that occur in a policy. |
| FR-GSM 13 | 3 | The system shall display the context of a goal. |
| FR-GSM 14 | 3 | The system shall allow analysts to create and update goal keyword definitions and allow guests to view keyword definitions. |
| FR-GSM 15 | 3 | The system shall provide the ability to lock and unlock the keyword definition by either the project manager or the first person who created the definition in the repository. |
| FR-GSM 16 | 3 | The system shall allow analysts and guests to search goals according to analyst chosen attributes. |
| FR-GSM 17 | 3 | The system shall allow analysts to view elements of a goal returned by a query. |
| FR-GSM 18 | 3 | The system shall provide a template to express goals in BNF grammar. |
| FR-GSM 19 | 3 | The system shall support conflict identification and resolution. |
| FR-GSM 20 | 3 | The system shall allow analysts to view scenarios associated with individual scenarios. |
| FR-GSM 21 | 3 | The system shall provide a P3P dedicated section in the tool. |
| FR-GSM 22 | 3 | The system shall provide an EPAL dedicated section in the tool. |
| FR-ADM 1 | 3 | The system shall allow project managers to add analysis documents and assign a domain to each document. |
| FR-ADM 2 | 3 | The system shall allow project managers to edit the domain for the documents. |
| FR-ADM 3 | 3 | The system shall allow project managers to delete the domain for the documents. |
| FR-ADM 4 | 3 | The system shall allow project managers to create document types. |
| FR-ADM 5 | 3 | The system shall provide the ability to display document names and links to the actual document text within a specific domain in an alphabetical order. |
| FR-ADM 6 | 3 | The system shall allow project managers to create a new domain and assign existing documents to this domain. |
| FR-ADM 7 | 3 | The system shall support automatic multi-user analysis results comparison upon the project manager's request. |
| FR-FRE 1 | 2 | The system shall provide a way calculate the Flesch Readability for textual documents. |
| FR-SSM 1 | 1 | The system shall provide the ability to add a scenario to the system. |
| FR-SSM 2 | 3 | The system shall allow analysts to edit/modify a scenario within a project |
| FR-SSM 3 | 1 | The system shall provide the ability to delete a scenario from a project without deleting it from the system |
| FR-SSM 4 | 1 | The system shall allow analysts to reuse other scenarios. |
| FR-SSM 5 | 3 | The system shall allow analysts to view goals associated with individual scenarios. |
| FR-SSM 6 | 1 | The system shall allow analysts to view the elements of any scenario in the project. |
| FR-SSM 7 | 2 | The system shall generate a list of all scenarios that share the same attribute or sets of attributes |
| FR-RS 1 | 3 | The system shall provide the ability to specify requirements. |
| FR-RS 2 | 3 | The system shall provide the ability to add a requirement. |
| FR-RS 3 | 3 | The system shall provide the ability to delete a requirement. |
| FR-RS 4 | 3 | The system shall provide the ability to edit a requirement. |
| FR-RS 5 | 3 | The system shall provide a template for specifying requirements. |
| FR-LC 1 | 3 | The system shall provide a demo version of the tool |
| FR-RACAF 1 | 1 | The system shall allow analysts to add new objects (names, types and other attributes). |
| FR-RACAF 2 | 1 | The system shall support association of privacy preferences with objects. |
| FR-RACAF 3 | 1 | The system shall support hierarchical structure of dataand its type. |
| FR-RACAF 4 | 3 | The system shall allow graphical view of data structures. |
| FR-RACAF 5 | 1 | The system shall support deriving access control elements. |
| FR-RACAF 6 | 1 | The system shall allow analysts to view scenario elements and edit access control rules at the same time. |
| FR-RACAF 7 | 1 | The system shall support a hierarchical representation of organizational structures. |
| FR-RACAF 8 | 1 | The system shall support the representation of organizational boundaries. |
| FR-RACAF 9 | 1 | The system shall support the representation of actor relationships. |
| FR-RACAF 10 | 1 | The system shall support the definition of roles. |
| FR-RACAF 11 | 1 | The system shall support role delegation. |
| FR-RACAF 12 | 3 | The system shall support analysis of a specific type of data flow within or across the boundary of an organization, given a set of access control policies. |
| FR-RACAF 13 | 1 | The system shall support access control specification using Ponder language. |
| FR-RACAF 14 | 3 | The system shall provide partial support for translating Ponder policy into Alloy specifications for security verification. |
| FR-P3P 1 | 3 | The system shall provide a way to extract goals data-usage information from a P3P privacy policy according to the P3P standard. |
| FR-P3P 2 | 3 | The system shall provide a way to extract goalsdata-usage information according toas per the user's privacy preferences in accordance with the P3P standard. |
| FR-P3P 3 | 3 | The system shall provide a way to capture the mined goalsinformation from the P3P policy into a database corresponding to a P3P privacy policy. |
| FR-P3P 4 | 3 | The system shall provide a way to capture the mined goalsinformation from the user's privacy preferences into a database corresponding to the user's privacy preferences. |
| FR-P3P 5 | 3 | The system shall provide a way to evaluate the information extracted from the P3P privacy policy against the information extracted from the user's privacy preferences. |
| SR 1 | 1 | The system shall generate an access log for every add, delete and edit action in the system. |
