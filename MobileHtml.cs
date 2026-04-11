namespace ObsHelper
{
    /// <summary>
    /// Página HTML móvil servida por el WebServer local.
    /// Misma paleta Windows 11 Dark que la aplicación de escritorio.
    /// Hace polling a /api/status cada 2 segundos y permite controlar OBS.
    /// </summary>
    internal static class MobileHtml
    {
        public static readonly string Content = @"<!DOCTYPE html>
<html lang=""es"">
<head>
<meta charset=""UTF-8"">
<meta name=""viewport"" content=""width=device-width,initial-scale=1,maximum-scale=1,user-scalable=no"">
<meta name=""theme-color"" content=""#202020"">
<title>OBS Helper</title>
<style>
*{box-sizing:border-box;margin:0;padding:0;-webkit-tap-highlight-color:transparent}
body{background:#202020;color:#fff;font-family:'Segoe UI',system-ui,sans-serif;min-height:100dvh;padding-bottom:32px}
header{background:#1a1a1a;padding:14px 20px;display:flex;align-items:center;gap:12px;border-bottom:1px solid #333;position:sticky;top:0;z-index:10}
header h1{font-size:17px;font-weight:700;letter-spacing:.06em;color:#3db96e}
main{padding:16px;display:flex;flex-direction:column;gap:14px;max-width:500px;margin:0 auto}
.card{background:#2c2c2c;border-radius:8px;padding:18px}
.label{font-size:10px;font-weight:700;letter-spacing:.15em;color:#ababab;text-transform:uppercase;margin-bottom:10px}
.status-text{font-size:26px;font-weight:700;text-align:center;padding:6px 0}
.inactive{color:#ababab} .recording{color:#ef5350} .connected{color:#3db96e}
.grid2{display:grid;grid-template-columns:1fr 1fr;gap:12px}
.grid1{display:grid;grid-template-columns:1fr;gap:12px}
button{border:none;border-radius:8px;cursor:pointer;font-family:inherit;font-weight:700;transition:opacity .15s,transform .1s;display:flex;flex-direction:column;align-items:center;justify-content:center;gap:6px}
button:active{transform:scale(.95)}
button:disabled{opacity:.3;pointer-events:none}
.icon{font-size:26px}
.btn-h100{height:100px;font-size:14px;width:100%}
.btn-h52{height:52px;font-size:13px;width:100%}
.btn-start{background:linear-gradient(135deg,#3db96e,#1a6b3a);color:#fff}
.btn-stop{background:linear-gradient(135deg,#ef5350,#b71c1c);color:#fff}
.btn-blue{background:linear-gradient(135deg,#0078d4,#005a9e);color:#fff}
.btn-gray{background:#383838;color:#fff}
.file-row{display:flex;align-items:center;gap:14px;margin-top:10px}
.file-icon{width:50px;height:50px;background:#1a1a1a;border-radius:6px;display:flex;align-items:center;justify-content:center;font-size:20px;color:#555;flex-shrink:0}
.file-name{font-weight:700;font-size:13px;color:#ababab;overflow:hidden;text-overflow:ellipsis;white-space:nowrap}
.file-path{font-size:11px;color:#555;margin-top:3px;overflow:hidden;text-overflow:ellipsis;white-space:nowrap}
.pill{display:inline-flex;align-items:center;gap:5px;padding:3px 10px;border-radius:20px;font-size:10px;font-weight:700;letter-spacing:.05em;margin-left:auto}
.pill-green{background:rgba(61,185,110,.15);color:#3db96e}
.pill-gray{background:rgba(171,171,171,.1);color:#ababab}
.dot{width:6px;height:6px;border-radius:50%;background:currentColor}
</style>
</head>
<body>
<header>
  <svg width=""20"" height=""20"" viewBox=""0 0 24 24"" fill=""none"">
    <circle cx=""12"" cy=""12"" r=""10"" stroke=""#3db96e"" stroke-width=""2""/>
    <circle cx=""12"" cy=""12"" r=""4"" fill=""#3db96e""/>
  </svg>
  <h1>OBS HELPER</h1>
  <span id=""pillObs"" class=""pill pill-gray""><span class=""dot""></span>Desconectado</span>
</header>

<main>
  <!-- Estado grabación -->
  <div class=""card"">
    <div class=""label"">Estado de la sesión</div>
    <div id=""txtStatus"" class=""status-text inactive"">● Inactiva</div>
  </div>

  <!-- Botones principales -->
  <div class=""grid2"">
    <button id=""btnStart"" class=""btn-h100 btn-start"" disabled>
      <span class=""icon"">⏺</span>Iniciar
    </button>
    <button id=""btnStop"" class=""btn-h100 btn-stop"" disabled>
      <span class=""icon"">⏹</span>Detener
    </button>
  </div>

  <!-- Último archivo -->
  <div class=""card"">
    <div class=""label"">Último archivo detectado</div>
    <div class=""file-row"">
      <div class=""file-icon"">▶</div>
      <div style=""flex:1;min-width:0"">
        <div id=""fileName"" class=""file-name"">Sin archivos detectados</div>
        <div id=""filePath"" class=""file-path"">Inicia una grabación para ver los resultados aquí</div>
      </div>
    </div>
  </div>

  <!-- Conexión OBS -->
  <div class=""card"">
    <div class=""label"">Conexión OBS WebSocket</div>
    <div class=""grid2"" style=""margin-top:8px"">
      <button id=""btnConnect"" class=""btn-h52 btn-blue"">Conectar</button>
      <button id=""btnDisconnect"" class=""btn-h52 btn-gray"" disabled>Desconectar</button>
    </div>
  </div>
</main>

<script>
async function poll(){
  try{
    const r=await fetch('/api/status');
    const d=await r.json();
    const rec=d.recording, conn=d.obsConnected;

    const pill=document.getElementById('pillObs');
    if(conn){pill.className='pill pill-green';pill.innerHTML='<span class=""dot""></span>Conectado';}
    else{pill.className='pill pill-gray';pill.innerHTML='<span class=""dot""></span>Desconectado';}

    const st=document.getElementById('txtStatus');
    if(rec){st.textContent='⏺ Grabando';st.className='status-text recording';}
    else{st.textContent='● Inactiva';st.className='status-text inactive';}

    document.getElementById('btnStart').disabled=!conn||rec;
    document.getElementById('btnStop').disabled=!conn||!rec;
    document.getElementById('btnConnect').disabled=conn;
    document.getElementById('btnDisconnect').disabled=!conn;

    if(d.lastFile){
      document.getElementById('fileName').textContent=d.lastFile;
      document.getElementById('fileName').style.color='#fff';
      document.getElementById('filePath').textContent=d.lastFilePath||'';
    }else{
      document.getElementById('fileName').textContent='Sin archivos detectados';
      document.getElementById('fileName').style.color='#ababab';
      document.getElementById('filePath').textContent='Inicia una grabación para ver los resultados aquí';
    }
  }catch(e){}
}

async function api(url){
  try{await fetch(url,{method:'POST'});}catch(e){}
  setTimeout(poll,400);
}

document.getElementById('btnStart').addEventListener('click',()=>api('/api/start'));
document.getElementById('btnStop').addEventListener('click',()=>api('/api/stop'));
document.getElementById('btnConnect').addEventListener('click',()=>api('/api/connect'));
document.getElementById('btnDisconnect').addEventListener('click',()=>api('/api/disconnect'));

poll();
setInterval(poll,2000);
</script>
</body>
</html>";
    }
}
