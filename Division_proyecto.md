# Plan de Trabajo Paralelo Ajustado - LinkUp Pro

## Objetivo

Desarrollar la aplicación LinkUp Pro cumpliendo completamente los requisitos funcionales, técnicos y de seguridad establecidos en el documento oficial, permitiendo que dos desarrolladores trabajen en paralelo con la menor cantidad posible de dependencias.

---

# Fase 0: Diseño y Arquitectura (Trabajo Conjunto)

**Duración sugerida: 1-2 días**

Antes de escribir funcionalidades, ambos desarrolladores deben acordar el diseño base del sistema.

## 1. Arquitectura Onion

Crear la solución con los siguientes proyectos:

* LinkUpPro.Web
* LinkUpPro.Application
* LinkUpPro.Domain
* LinkUpPro.Infrastructure
* LinkUpPro.Shared

## 2. Configuración Técnica

Implementar:

* ASP.NET Core MVC (.NET 9)
* Entity Framework Core (Code First)
* ASP.NET Core Identity
* AutoMapper
* Repository Pattern
* Servicios Genéricos
* Servicios Específicos
* Migraciones iniciales

## 3. Entidades Principales

Definir conjuntamente:

### Identity

* ApplicationUser

### Social

* Friendship
* FriendRequest

### Publicaciones

* Post
* Comment
* Reaction

### Notificaciones

* Notification

### Battleship

* Game
* Ship
* ShipPosition
* Attack

## 4. Enumeraciones

Definir desde el inicio:

* PrivacyType
* ReactionType
* FriendRequestStatus
* FriendshipStatus
* NotificationType
* GameStatus
* AttackResult

## 5. DTOs

Crear DTOs base para:

* Usuarios
* Perfil
* Publicaciones
* Comentarios
* Solicitudes
* Amistades
* Notificaciones
* Partidas

## 6. Interfaces de Servicios

Definir contratos desde el inicio:

```csharp
IAccountService
IProfileService

IFriendRequestService
IFriendshipService

IPostService
ICommentService
IReactionService

INotificationService

IBattleshipService
```

## 7. Shared

Configurar:

* Servicio de correo
* Servicio de almacenamiento de imágenes
* Helpers comunes

## 8. Seguridad Base

Configurar desde el inicio:

* ASP.NET Identity
* Políticas de autorización
* HTTPS
* Cookies seguras
* AntiForgery
* Manejo global de errores

---

# Fase 1: Desarrollo Paralelo - Núcleo del Sistema

## Programador 1 - Identidad y Perfil

### Registro

* Registro de usuarios
* Validaciones de ViewModels
* Validación teléfono RD
* Validación de imágenes
* Indicador de fortaleza

### Login

* Inicio de sesión
* Mantener sesión iniciada
* Bloqueo por intentos fallidos
* Redirecciones automáticas

### Activación

* Token de activación
* Reenvío de activación
* Activación de cuenta

### Recuperación

* Solicitud de recuperación
* Token de recuperación
* Cambio de contraseña

### Mi Perfil

* Editar información
* Cambio de fotografía
* Cambio de contraseña
* Invalidación de sesiones

---

## Programador 2 - Amigos y Solicitudes

### Solicitudes

* Crear solicitud
* Aceptar solicitud
* Rechazar solicitud
* Cancelar solicitud
* Eliminar historial

### Amistades

* Crear amistad
* Reactivar amistad eliminada
* Eliminar amistad

### Listados

* Usuarios disponibles
* Solicitudes pendientes
* Amigos activos

### Amigos en común

* Cálculo de intersección
* Vista de amigos compartidos

### Concurrencia

Implementar desde esta fase:

* Prevención de solicitudes duplicadas
* Prevención de amistades duplicadas
* Transacciones de aceptación

---

# Fase 2: Desarrollo Paralelo - Funcionalidades Principales

## Programador 1 - Publicaciones e Interacciones

### Publicaciones

* Crear
* Editar
* Eliminar
* Filtros
* Búsquedas

### Multimedia

* Imágenes
* Videos de YouTube

### Comentarios

* Crear
* Editar
* Eliminar

### Respuestas

* Comentarios anidados
* Eliminación lógica

### Reacciones

* Me gusta
* No me gusta
* Cambio de reacción

### Notificaciones (Backend)

Implementar desde esta fase:

* Generación de notificaciones
* Marcar leídas
* Marcar todas leídas

La interfaz visual podrá terminarse en la fase siguiente.

---

## Programador 2 - Battleship (Configuración)

### Partidas

* Crear partida
* Historial
* Listado de partidas activas

### Posicionamiento

* Tablero 12x12
* Posición inicial
* Dirección
* Validación de límites
* Validación de superposición

### Espera

* Pantalla de configuración pendiente
* Validación de jugadores listos

### Concurrencia

Implementar:

* Una sola partida activa por pareja
* Evitar barcos duplicados
* Validación antes de guardar

---

# Fase 3: Integración y Lógica Avanzada

## Programador 1

### Publicaciones de Amigos

* Feed de amigos
* Aplicación de privacidad
* Filtros

### Notificaciones (Frontend)

* Bandeja
* Filtros
* Contador
* Navegación

### Integración con Amigos

Consumir:

```csharp
AreFriendsAsync(userId, otherUserId)
```

---

## Programador 2

### Combate

* Turnos
* Ataques
* Impactos
* Fallos

### Validaciones

* Celda repetida
* Turno incorrecto
* Acceso no autorizado

### Finalización

* Victoria
* Rendición
* Abandono

### Historial

* Resultado final
* Tableros finales

### Concurrencia

Evitar:

* Ataques duplicados
* Dos turnos simultáneos
* Finalización múltiple

---

# Fase 4: Seguridad, Consistencia y QA

## Seguridad

Verificar:

* [Authorize]
* [AllowAnonymous]
* [ValidateAntiForgeryToken]
* Validación de recursos

## Autorización

Comprobar:

* Propietario de publicación
* Propietario de comentario
* Propietario de perfil
* Participantes de partidas
* Dueño de notificaciones

## Protección de Datos

* Encoding HTML
* Validación de imágenes
* Validación de tamaño
* Validación de contenido

## Concurrencia

Pruebas simultáneas para:

* Solicitudes
* Amistades
* Posicionamiento
* Ataques
* Rendiciones

## UI/UX

* Responsive
* Mensajes de error
* Mensajes de éxito
* Navegación

## Pruebas Finales

* Casos funcionales
* Casos de seguridad
* Casos de autorización
* Casos de concurrencia

---

# Contratos de Integración

## Servicio de Amistad

```csharp
Task<bool> AreFriendsAsync(
    string userId,
    string otherUserId
);
```

## Servicio de Notificaciones

```csharp
Task CreateNotificationAsync(
    NotificationDto dto
);
```

## Regla General

Ningún controlador:

* Accede directamente al DbContext.
* Implementa lógica de negocio.
* Manipula entidades directamente desde las vistas.

Toda lógica debe pasar por servicios de Application.
