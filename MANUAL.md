# Manual de uso — OBS Recording Helper

## Lo que necesitas antes de empezar

- **OBS Studio 28 o superior** — [obsproject.com](https://obsproject.com)
- **VLC Media Player** — [videolan.org](https://www.videolan.org)
- **Windows 10 / 11**
- **.NET Framework 4.8** — si Windows te avisa de que falta, descárgalo desde [aquí](https://dotnet.microsoft.com/download/dotnet-framework/net48)

---

## 1. Instalar la aplicación

1. Ve a la página de [Releases](../../releases) del repositorio
2. Descarga el archivo `ObsHelper.exe` de la última versión
3. Ponlo en la carpeta que quieras — no necesita instalación
4. Ábrelo con doble clic

---

## 2. Configurar OBS para que acepte conexiones

Esto solo lo haces una vez.

1. Abre **OBS Studio**
2. Ve a **Herramientas → obs-websocket Settings**
3. Activa **Enable WebSocket server**
4. Apunta el **puerto** (por defecto es `4455`)
5. Si quieres usar contraseña, activa **Enable Authentication** y ponla
6. Pulsa **OK**

---

## 3. Configurar la aplicación

Cuando abras la app por primera vez irá directamente a la pestaña **Configuración**.

Rellena estos tres bloques y pulsa **Guardar configuración**:

### Carpeta de grabaciones OBS

Pulsa `...` y selecciona la carpeta donde OBS guarda tus vídeos.

> Para saber cuál es: en OBS ve a **Configuración → Salida → Grabación → Ruta de grabación**

### Ruta de VLC

Pulsa **Detectar VLC automáticamente**. Si no lo encuentra, usa `...` para buscarlo tú mismo (`vlc.exe`).

### WebSocket OBS

| Campo | Qué poner |
|---|---|
| **Host** | `localhost` (si OBS está en el mismo PC) |
| **Puerto** | El que anotaste en el paso anterior (normalmente `4455`) |
| **Contraseña** | La que pusiste en OBS, o déjalo vacío si no pusiste ninguna |

---

## 4. Conectar con OBS

1. Asegúrate de que OBS está abierto
2. Ve a la pestaña **OBS Control**
3. Pulsa **Conectar**

Si todo está bien verás:

```
● Conectado
```

en verde. Ya puedes controlar la grabación desde la app.

---

## 5. Grabar

Desde la pestaña **OBS Control**:

- **⬤ Iniciar Grabación** — empieza a grabar
- **■ Detener Grabación** — para la grabación

El indicador de estado te dice en todo momento si OBS está grabando o no. Si inicias o paras la grabación directamente desde OBS, la app también se actualiza sola.

---

## 6. Revisar el clip

Cuando termines de grabar, ve a la pestaña **Grabación**. Verás el nombre del último archivo grabado y cuatro botones:

| Botón | Qué hace |
|---|---|
| **▶ Reproducir** | Abre el clip en VLC a pantalla completa para revisarlo |
| **■ Cerrar Reproductor** | Cierra VLC |
| **✓ Conservar** | Mueve el clip a una carpeta `.keep` — es bueno, lo guardas |
| **✕ Eliminar** | Mueve el clip a una carpeta `.trash` — no vale, lo descartas |

> Los clips eliminados van a `.trash` dentro de tu carpeta de OBS, no se borran del disco. Puedes vaciar esa carpeta manualmente cuando quieras.

---

## Solución de problemas

**"OBS requiere contraseña"**  
Ve a **Configuración**, rellena el campo **Contraseña WebSocket** con la misma que tienes en OBS y guarda.

**"Conexión rechazada" al conectar**  
Comprueba que OBS esté abierto y que el WebSocket esté activado (`Herramientas → obs-websocket Settings`). Verifica que el puerto coincide.

**No aparece ningún archivo en la pestaña Grabación**  
Comprueba que la carpeta configurada es la correcta. Pulsa **↻ Actualizar**.

**Los botones de grabación están en gris**  
Necesitas estar conectado a OBS. Ve a la pestaña **OBS Control** y pulsa **Conectar**.
