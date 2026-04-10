# Manual de uso — OBS Recording Helper

## Índice

1. [Instalación](#1-instalación)
2. [Primera configuración](#2-primera-configuración)
3. [Conectar con OBS](#3-conectar-con-obs)
4. [Controlar la grabación](#4-controlar-la-grabación)
5. [Revisar y gestionar clips](#5-revisar-y-gestionar-clips)
6. [Preguntas frecuentes](#6-preguntas-frecuentes)

---

## 1. Instalación

### Requisitos previos

| Programa | Versión mínima | Descarga |
|---|---|---|
| Windows | 10 / 11 | — |
| .NET Framework | 4.8 | [microsoft.com](https://dotnet.microsoft.com/download/dotnet-framework) |
| OBS Studio | 28.0 | [obsproject.com](https://obsproject.com) |
| VLC Media Player | cualquiera | [videolan.org](https://www.videolan.org) |

### Ejecutar la aplicación

1. Descarga o compila `ObsHelper.exe`
2. Colócalo en la carpeta que prefieras
3. Ejecuta `ObsHelper.exe` — no requiere instalación

> La primera vez que se abre, la app te llevará directamente a la pestaña **Configuración**.

---

## 2. Primera configuración

Abre la pestaña **Configuración** y rellena los siguientes campos:

### Carpeta de grabaciones OBS

Ruta donde OBS guarda los archivos de vídeo.

- Haz clic en **`...`** para navegar hasta la carpeta
- Ejemplo: `C:\Users\TuNombre\Videos\OBS`

> Comprueba en OBS: `Configuración → Salida → Grabación → Ruta de grabación`

### Ruta de VLC

Ruta al ejecutable `vlc.exe`.

- Haz clic en **Detectar VLC automáticamente** — la app lo encuentra en la ubicación por defecto
- Si no lo detecta, usa **`...`** para buscarlo manualmente
- Ejemplo: `C:\Program Files\VideoLAN\VLC\vlc.exe`

### WebSocket OBS

| Campo | Descripción | Valor por defecto |
|---|---|---|
| **Host** | IP o nombre del equipo donde corre OBS | `localhost` |
| **Puerto** | Puerto del servidor WebSocket de OBS | `4455` |
| **Contraseña** | Contraseña configurada en OBS (opcional) | _(vacío)_ |

Una vez rellenado todo, pulsa **Guardar configuración**.

---

## 3. Conectar con OBS

### Activar WebSocket en OBS

1. Abre OBS Studio
2. Ve a **Herramientas → obs-websocket Settings**
3. Marca **Enable WebSocket server**
4. Anota el puerto (por defecto `4455`)
5. Si quieres contraseña, activa **Enable Authentication** y ponla
6. Haz clic en **OK**

### Conectar desde la app

1. Asegúrate de tener OBS abierto
2. Ve a la pestaña **OBS Control**
3. Pulsa **Conectar**

El indicador cambiará:

| Estado | Color | Significado |
|---|---|---|
| ● Desconectado | Gris | Sin conexión |
| ● Conectando… | Naranja | Estableciendo conexión |
| ● Conectado | Verde | Listo para controlar OBS |

> Si aparece un error, revisa que OBS esté abierto, el puerto sea correcto y la contraseña coincida con la de OBS.

---

## 4. Controlar la grabación

Una vez conectado, los botones de grabación se activan:

### Iniciar grabación

Pulsa **⬤ Iniciar Grabación** (botón verde).

El indicador de grabación cambiará a:

```
● Grabando   (rojo)
```

### Detener grabación

Pulsa **■ Detener Grabación** (botón rojo).

Al detenerse:
- El indicador vuelve a gris (`● Inactiva`)
- La pestaña **Grabación** detecta automáticamente el nuevo archivo

> Los botones reflejan el estado real de OBS. Si inicias o paras la grabación desde OBS directamente, la app se actualiza sola en tiempo real.

### Desconectar

Pulsa **Desconectar** para cerrar la conexión WebSocket. OBS sigue funcionando con normalidad.

---

## 5. Revisar y gestionar clips

Ve a la pestaña **Grabación** para gestionar el último archivo grabado.

```
┌──────────────────────────────────────────────┐
│ Último archivo detectado:                    │
│ 2024-01-15 18-32-00.mkv                      │
└──────────────────────────────────────────────┘
  [ ▶ Reproducir ]    [ ■ Cerrar Reproductor ]
  [ ✓ Conservar   ]    [ ✕ Eliminar          ]

           [ ↻ Actualizar ]
```

### Botones

| Botón | Acción |
|---|---|
| **▶ Reproducir** | Abre el clip en VLC a pantalla completa |
| **■ Cerrar Reproductor** | Cierra VLC si está abierto |
| **✓ Conservar** | Mueve el archivo a la subcarpeta `.keep` |
| **✕ Eliminar** | Mueve el archivo a la subcarpeta `.trash` |
| **↻ Actualizar** | Redetecta el archivo más reciente en la carpeta |

### Flujo recomendado de revisión

```
Grabar en OBS
     ↓
Detener grabación (desde la app o OBS)
     ↓
▶ Reproducir — ver si el clip es bueno
     ↓
   ¿Vale?
   ├── Sí → ✓ Conservar   (va a .keep/)
   └── No → ✕ Eliminar    (va a .trash/)
```

> Los archivos en `.trash` no se borran permanentemente — están en una subcarpeta dentro de tu carpeta de OBS. Puedes vaciarla manualmente cuando quieras.

---

## 6. Preguntas frecuentes

**La app no detecta el archivo reciente después de grabar**  
Pulsa **↻ Actualizar**. Si la carpeta OBS no está configurada correctamente, ve a **Configuración** y comprueba la ruta.

**Error al conectar: "OBS requiere contraseña"**  
En la pestaña **Configuración**, rellena el campo **Contraseña WebSocket** con la misma que tienes en OBS y guarda.

**Error al conectar: conexión rechazada**  
Comprueba que OBS esté abierto y que el WebSocket esté activado en `Herramientas → obs-websocket Settings`. Verifica también que el puerto coincida.

**Inicié la grabación desde OBS y la app no lo detectó**  
La app detecta cambios en tiempo real solo mientras está **conectada**. Si no estás conectado, usa **↻ Actualizar** después de grabar para que detecte el archivo.

**¿Puedo usar la app con OBS en otro ordenador de la red?**  
Sí. En el campo **Host** de la configuración, pon la IP del equipo donde corre OBS (por ejemplo `192.168.1.10`). Asegúrate de que el firewall permita el puerto 4455.

**Los botones de grabación están deshabilitados**  
Solo se activan cuando hay una conexión activa con OBS. Pulsa **Conectar** primero en la pestaña **OBS Control**.
