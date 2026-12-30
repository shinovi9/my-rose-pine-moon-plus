# Rosé Pine Moon Plus

Tema declarativo de Visual Studio Code basado directamente en el tema oficial
[Rosé Pine Moon](https://github.com/rose-pine/vscode). Conserva la paleta,
interfaz y reglas originales, con cambios de resaltado C# para tipos
predefinidos, palabras reservadas, operadores y números.

Código fuente: [shinovi9/my-rose-pine-moon-plus](https://github.com/shinovi9/my-rose-pine-moon-plus).

La extensión conserva el publisher `daniel`, el icono existente
`assets/icon.png` y la licencia MIT original en `LICENSE`. No incluye código de
ejecución, comandos ni ajustes dinámicos.

## Reglas C#

- Las palabras reservadas, incluido `this`, usan rojo Tokyo Night (`#F7768E`).
- Los tipos predefinidos C# reconocidos por el scope TextMate
  `keyword.type.*.cs` usan Foam (`#9CCFD8`), distinto del Gold de las cadenas.
- Los scopes TextMate de operadores C# usan rojo Tokyo Night intenso
  (`#FF5370`), más fuerte que el rojo de `this` (`#F7768E`); los números
  conservan el naranja Tokyo Night (`#FF9E64`).
- Los modificadores de acceso usan el púrpura Tokyo Night (`#BB9AF7`).
- No se recolorean delimitadores ni palabras contextuales como `new` y `await`.
- Los nombres de tipos propios, como `Persona`, conservan el color original.

Las reglas semánticas originales del tema no existen: el archivo de Rosé Pine
Moon no define `semanticTokenColors` ni `semanticHighlighting`. Esta variante
no deshabilita ni reconfigura el resaltado semántico; si el proveedor activo
sobrescribe un color TextMate, hay que comprobar su token en **Developer:
Inspect Editor Tokens and Scopes**. En este entorno no está instalada una
extensión C# y no se pudo verificar el color final en un editor activo.

El ejemplo `tests/Persona.cs` sirve para comprobar las declaraciones,
parámetros, modificadores, palabras reservadas y operadores.

## Empaquetar con Bun

Con Bun y VS Code instalados, ejecuta en PowerShell:

```powershell
bun run package
```

El paquete `.vsix` se genera localmente. Para instalarlo sin publicarlo:

```powershell
code --install-extension .\rose-pine-moon-plus-1.1.1.vsix
```

El comando de empaquetado usa `@vscode/vsce` mediante Bun; no requiere npm ni
añade dependencias de ejecución a la extensión.

## Atribución

El tema base procede de [Rosé Pine para VS Code](https://github.com/rose-pine/vscode),
proyecto de Rosé Pine. Se mantiene la licencia MIT y sus atribuciones; esta
extensión derivada no es un proyecto oficial de Rosé Pine.
