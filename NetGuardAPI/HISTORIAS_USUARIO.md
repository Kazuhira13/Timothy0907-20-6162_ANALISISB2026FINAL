HU-01 Registrar incidente

Como operador de mesa de ayuda
Quiero registrar un incidente de red
Para iniciar su seguimiento y resolución.

Criterios de aceptación
Debe ingresar título, descripción, tipo y severidad.
El estado inicial debe ser "Registrado".
Debe guardarse la fecha de registro.

HU-02 Registrar técnico

Como administrador de operaciones
Quiero registrar técnicos especializados
Para asignar incidentes según su área de conocimiento.

Criterios de aceptación
Debe ingresar nombre y especialidad.
El técnico debe quedar activo.

HU-03 Asignar incidente

Como coordinador técnico
Quiero asignar un incidente a un técnico
Para que sea atendido.

Criterios de aceptación
El técnico debe existir.
El incidente debe existir.
La especialidad debe coincidir con el tipo de incidente.

HU-04 Limitar carga de trabajo

Como coordinador técnico
Quiero evitar sobrecargar técnicos
Para distribuir mejor los incidentes.

Criterios de aceptación
Un técnico no puede tener más de 3 incidentes activos.
Debe mostrarse un mensaje cuando se alcance el límite.

HU-05 Cambiar estado de incidente

Como técnico asignado
Quiero actualizar el estado del incidente
Para reflejar el avance del trabajo.

Criterios de aceptación
Solo se permiten cambios válidos.
Debe respetarse el flujo definido.

HU-06 Mantener historial

Como administrador
Quiero guardar todos los cambios de estado
Para auditar el proceso.

Criterios de aceptación
Debe registrarse fecha y hora.
Debe guardar estado anterior y nuevo.

HU-07 Reasignar incidente

Como coordinador técnico
Quiero reasignar un incidente a otro técnico
Para mejorar los tiempos de respuesta.

Criterios de aceptación
Debe registrarse en el historial.
El nuevo técnico debe cumplir la especialidad requerida.

HU-08 Escalar incidentes críticos

Como supervisor de operaciones
Quiero escalar incidentes críticos o urgentes sin atención
Para evitar incumplimientos de SLA.

Criterios de aceptación
Debe detectar incidentes sin atención por más de 2 horas.
Debe marcarlos como escalados.

HU-09 Consultar historial

Como supervisor
Quiero consultar el historial de un incidente
Para conocer todas las acciones realizadas.

Criterios de aceptación
Debe mostrar todos los cambios de estado.
Debe mostrar fecha y comentarios.

HU-10 Generar reportes

Como gerente de operaciones
Quiero generar reportes de incidentes y técnicos
Para evaluar el desempeño del servicio.

Criterios de aceptación
Debe listar incidentes registrados.
Debe listar técnicos registrados.
Debe permitir consultar la información actualizada.