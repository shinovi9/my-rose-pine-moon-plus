<p align="center">
  <img src="assets/icon.png" alt="Icono de Rosé Pine Moon Plus" width="128">
</p>

<h1 align="center">Rosé Pine Moon Plus</h1>

<p align="center">
  Una variante comunitaria de Rosé Pine Moon con sintaxis más clara en varios lenguajes.
</p>

<p align="center">
  <a href="https://github.com/shinovi9/my-rose-pine-moon-plus">Código fuente</a>
  ·
  <a href="https://github.com/rose-pine/vscode">Tema original Rosé Pine</a>
</p>

Rosé Pine Moon Plus es un tema de color para Visual Studio Code basado en
[Rosé Pine Moon](https://github.com/rose-pine/vscode). Conserva su base visual
y aplica reglas TextMate compartidas para distinguir operadores, tipos,
palabras reservadas y otros elementos del código.

Incluye reglas para **C#**, **Go**, **JavaScript**, **TypeScript**, **Rust**,
**F#** y **Elixir**. El tema cambia los colores de la sintaxis, pero no instala
gramáticas, compiladores ni servidores de lenguaje; para cada lenguaje instala
la extensión de VS Code que prefieras.

## Colores de sintaxis

| Elemento | Color |
| --- | --- |
| Palabras reservadas, incluido `this` | Rojo Tokyo Night `#F7768E` |
| Tipos predefinidos | Foam `#9CCFD8` |
| Operadores | Rojo Tokyo Night intenso `#FF5370` |
| Números | Naranja Tokyo Night `#FF9E64` |
| Modificadores de acceso | Púrpura Tokyo Night `#BB9AF7` |
| Cadenas | Gold original `#F6C177` |

Las mismas reglas TextMate se comparten entre los siete lenguajes. Los tipos
predefinidos y declarados usan Foam; los operadores usan rojo Tokyo Night
intenso. Los nombres de tipos propios conservan los scopes de tipo del lenguaje.

Los ejemplos en `tests/` permiten revisar la apariencia de cada sintaxis. El
color final puede variar si una extensión de lenguaje aplica resaltado
semántico; inspecciona el token y su scope con **Developer: Inspect Editor
Tokens and Scopes** en VS Code.

## Instalar desde el código fuente

Se necesita [Bun](https://bun.sh/) para generar el paquete `.vsix`:

```powershell
bun run package
code --install-extension .\rose-pine-moon-plus-1.2.0.vsix
```

Después, selecciona **Rosé Pine Moon Plus** en **Preferences: Color Theme**.
El archivo `.vsix` generado no se incluye en el repositorio.

## Licencia y atribución

Este proyecto es una modificación comunitaria y no es oficial ni está afiliado
a Rosé Pine. La base del tema procede del
[tema de Rosé Pine para VS Code](https://github.com/rose-pine/vscode), cuyo
aviso de copyright y licencia MIT se conservan en [`LICENSE`](LICENSE).

Los cambios de esta variante y el icono se atribuyen a Copyright (c) 2026
shinovi9 y se distribuyen bajo los términos MIT incluidos en
[`LICENSE`](LICENSE). La licencia MIT se proporciona sin garantías; consulta el
texto completo para conocer sus términos.
