# Adaptación a español mexicano

Fecha: 8 de diciembre de 2026. Base: `19a61b9`, repositorio Somafet/qnotch, licencia MIT.

## Uso

Abre `dist/self-contained/QNotch.exe`: incluye .NET y no requiere registrar un runtime en Windows. `dist/QNotch.exe` es la variante más pequeña para equipos con .NET 10 Desktop Runtime instalado. Ambas se generaron localmente; no se publicó una versión en GitHub ni en la tienda.

En General, Language, selecciona **Español (México)** y reinicia QNotch. En un sistema con idioma de interfaz `es-MX`, la selección automática también encuentra el catálogo. La calculadora puede conservar un idioma propio si ya se eligió uno; selecciona Idioma del sistema o Español (México) en sus preferencias.

## Alcance implementado

- Catálogos compartido, Windows y macOS: cobertura de 1,192 identificadores en Windows y 1,113 en macOS, contando las capas compartidas.
- Calculadora: 192 textos de interfaz por plataforma, a partir del español existente con ajustes mexicanos.
- Página de transferencia al celular de Windows: textos y atributo `lang` en es-MX cuando QNotch usa ese idioma. Conserva protocolos, rutas reales, nombres de archivo y seguridad de la página.
- Vocabulario: audífonos, celular, computadora, configuración, Inicio y atajos de teclado. Se conservan marcas, comandos y parámetros técnicos.
- Fechas de Windows: día antes del mes; nombres del calendario con cultura es-MX. Los números conservan el contrato existente (punto decimal y coma de miles en Windows).
- Títulos de IA, periodos de uso generados y mensajes conocidos de permisos de Claude y Codex traducidos al mostrar la interfaz. La CLI conserva su contrato en inglés. Las etiquetas largas de la bienvenida y los reinicios de uso se acortaron tras revisar las capturas.

Los catálogos de la interfaz parten de traducción automática de textos públicos con correcciones del agente. No se enviaron configuraciones, archivos de usuario ni credenciales al traductor. Siguen pendientes de revisión humana de estilo y contexto.

## Validación y pendientes

`node scripts/ui-strings.mjs`: cobertura completa y cero problemas de estructura, variables, plurales y claves.

Pruebas del repositorio: 131 aprobadas. En Windows se usa Git Bash para la prueba del contrato de CI. Se corrigió una prueba que trataba las rutas con espacios como una URL sin decodificar (`fileURLToPath`). Ambos catálogos de la calculadora se comprobaron además por presencia de es-MX y conservación de variables en sus 192 entradas.

Regresiones de Windows: 23 aprobadas, incluida una prueba específica de es-MX (IA, periodos singulares/plurales, permisos, calculadora, página del celular y conservación de mensajes externos y de la salida en inglés). Transferencia al celular: 10 comprobaciones aprobadas. Estas pruebas requieren permisos locales de Windows que el sandbox bloquea; se ejecutaron fuera del aislamiento con directorios de prueba propios.

Actualizaciones: 27 comprobaciones aprobadas. Bienvenida: 41 comprobaciones aprobadas. Motor de calculadora: 16,670 pruebas aprobadas, sin fallas ni omisiones.

La validación nativa también detectó dos problemas presentes en inglés: una cápsula con demasiados indicadores podía exceder el ancho de la ventana y la comprobación del tamaño de las tarjetas no toleraba el redondeo a píxeles físicos. Se limita la medida de la cápsula a su ventana (con prueba de contenido largo) y el diagnóstico mide después de la animación con tolerancia de un píxel. Se corrigió además el diagnóstico de Inicio vacío para buscar la acción de recuperación en el idioma activo.

`review-smoke-es-MX-ok/smoke.txt`: terminó en `done`; comprobador de capturas aprobado. Pasaron posición, tarjetas, pestañas, notificaciones, permisos de agentes, accesibilidad, bienvenida, temporizador y terminal de prueba. No hubo una segunda pantalla para probar el cambio entre monitores. Windows no cedió el foco a dos acciones de atajo sin intervención física, aunque se comprobó la apertura y el foco interno; el cambio de módulos al reiniciar es una omisión documentada por el propio diagnóstico.

Compilación Release con advertencias como errores: correcta, cero errores y cero advertencias. Se generaron 75 capturas es-MX en `review-es-MX-final/`, con reporte terminado en `done` y comprobador de capturas aprobado. Se inspeccionaron las pantallas principales de configuración, bienvenida, IA, agentes y calculadora; los datos de demostración conservan su contenido original. No se ha validado macOS en este equipo Windows.

El usuario autorizó instalar lo necesario. Se instaló el SDK oficial 10.0.405 x64 en `08_Herramientas/dotnet10/`, desde los [metadatos oficiales de Microsoft](https://dotnetcli.blob.core.windows.net/dotnet/release-metadata/10.0/releases.json). El ZIP se comprobó con SHA-512 antes de extraerlo. Los datos y cachés de compilación quedan en el proyecto; `08_Herramientas/qnotch-dotnet.mjs` configura el entorno solo para sus procesos.

Compilar desde esta carpeta:

```cmd
node ..\qnotch-dotnet.mjs build src/QNotch/QNotch.csproj -c Release -warnaserror -m:1 -nr:false -p:UseSharedCompilation=false
node ..\qnotch-dotnet.mjs publish src/QNotch/QNotch.csproj -p:PublishProfile=win-x64 -m:1 -nr:false -p:UseSharedCompilation=false
node ..\qnotch-dotnet.mjs publish src/QNotch/QNotch.csproj -p:PublishProfile=win-x64-self-contained -m:1 -nr:false -p:UseSharedCompilation=false
```

La cobertura de catálogos no garantiza que toda la app esté traducida: los textos de servicios externos, errores del sistema, resultados y explicaciones del motor de cálculo y los textos Mac que aún están fuera de sus catálogos tienen alcance propio. Consulta las limitaciones de `spec/localization.md`. El sitio web, los comentarios del código, la documentación original, los logs y la CLI mantienen su idioma original.

Para inspección visual, después de compilar, utiliza los modos aislados de `docs/windows/development.md` con `--language es-MX`; revisa recortes, ancho de botones, accesibilidad y todos los módulos antes de dar por terminada la adaptación.
