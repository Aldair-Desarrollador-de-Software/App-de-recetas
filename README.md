# 🍳 Mis Recetas

Aplicación de escritorio para Windows que funciona como un **recetario digital**. Muestra una lista de recetas de cocina fáciles, permite **buscarlas** por nombre, categoría o ingrediente, y presenta cada una con sus **ingredientes** y su **preparación paso a paso** en una vista limpia y colorida.

Está desarrollada en **C# con Windows Forms (.NET Framework 4.5)**, sin bases de datos ni librerías externas: las recetas viven dentro del propio código y toda la interfaz se construye por programación.

---

## 📸 Captura de pantalla

<p align="center">
  <img src="https://github.com/user-attachments/assets/ceb24fa1-7c21-42c7-b879-d869a917da3c" width="850" alt="Pantalla principal de Mis Recetas">
</p>

La ventana (1000 × 640 px, redimensionable hasta un mínimo de 760 × 480) se divide en tres zonas:

| Zona | Qué muestra |
|------|-------------|
| **Encabezado (naranja)** | El título *Mis Recetas* a la izquierda y, a la derecha, el botón **Sorpréndeme** y la caja de **Buscar**. |
| **Lista lateral (izquierda)** | Todas las recetas en una columna de 290 px. Cada elemento muestra el **nombre**, la **categoría** y el **tiempo** de preparación, con una **barra vertical del color de su categoría**. La receta seleccionada se resalta con un fondo durazno claro. |
| **Detalle (derecha)** | La receta elegida: categoría en mayúsculas, nombre grande, tiempo y porciones, una **tarjeta blanca con los ingredientes** y la sección **Preparación** con los pasos numerados en círculos de color. Si la receta es larga, el panel tiene scroll. |

### Cómo leer el detalle de una receta

1. **Categoría** (por ejemplo, `DESAYUNO`): aparece arriba, escrita en el color que identifica a esa categoría.
2. **Nombre y datos**: título grande seguido de `Tiempo: 20 min · Porciones: 4`.
3. **Ingredientes**: lista con viñetas dentro de una tarjeta blanca con una franja lateral del color de la categoría.
4. **Preparación**: cada paso lleva un número sobre un cuadro del color de la categoría, para seguir el orden sin perderse.

---

## ✨ Características

- 📖 **12 recetas** listas para usar, con ingredientes y pasos detallados.
- 🔎 **Búsqueda en tiempo real** que filtra por **nombre**, **categoría** o **ingredientes**. Por ejemplo, escribir `huevo` muestra todas las recetas que lo usan.
- 🎲 **Botón "Sorpréndeme"**: elige una receta al azar de las que están visibles en la lista.
- 🎨 **Código de colores por categoría**, visible en la lista y en el detalle.
- 📐 **Diseño adaptable**: el texto se vuelve a acomodar al cambiar el tamaño de la ventana, conservando la posición del scroll.
- 🚫 **Mensaje de "No se encontraron recetas"** cuando la búsqueda no tiene resultados.

---

## 🥘 Recetas incluidas

| Receta | Categoría | Tiempo | Porciones |
|--------|-----------|--------|-----------|
| Sándwich de jamón y queso | Rápido | 10 min | 2 |
| Hot cakes esponjosos | Desayuno | 20 min | 4 |
| Huevos rancheros | Desayuno | 25 min | 2 |
| Guacamole clásico | Botana | 10 min | 4 |
| Tacos de pollo | Mexicana | 35 min | 4 |
| Quesadillas de queso | Rápido | 10 min | 2 |
| Espagueti con salsa de tomate | Pasta | 30 min | 4 |
| Ensalada César con pollo | Ensalada | 20 min | 2 |
| Sopa de verduras | Sopa | 40 min | 4 |
| Arroz con pollo | Plato fuerte | 50 min | 4 |
| Pizza casera | Plato fuerte | 60 min | 4 |
| Chilaquiles verdes | Desayuno | 25 min | 3 |

---

## 🧰 Tecnologías

| Tecnología | Uso |
|------------|-----|
| C# | Lenguaje principal |
| Windows Forms | Interfaz gráfica de escritorio |
| .NET Framework 4.5 | Plataforma de ejecución |
| System.Drawing (GDI+) | Dibujo personalizado de la lista de recetas |

---

## 📁 Estructura del proyecto

```
App-de-recetas/
├── README.md
├── RecetasApp.zip              # Copia comprimida del proyecto
└── RecetasApp/
    ├── RecetasApp.sln          # Solución de Visual Studio
    └── RecetasApp/
        ├── RecetasApp.csproj   # Archivo de proyecto
        ├── Program.cs          # Punto de entrada
        ├── Receta.cs           # Modelo de una receta
        ├── RecetasData.cs      # Datos: las 12 recetas y sus colores
        └── MainForm.cs         # Interfaz completa y lógica de búsqueda
```

### Cómo funciona

- **`Receta.cs`** define el modelo: nombre, categoría, tiempo, porciones, color, lista de ingredientes y lista de pasos.
- **`RecetasData.cs`** devuelve la lista de recetas con `RecetasData.Obtener()` y asigna un color a cada categoría.
- **`MainForm.cs`** construye toda la interfaz por código:
  - `Filtrar()` aplica la búsqueda y recarga la lista.
  - `Lista_DrawItem()` dibuja cada elemento de la lista (barra de color, nombre y subtítulo).
  - `MostrarReceta()` arma el panel de detalle midiendo el texto para que se ajuste al ancho disponible.

---

## ▶️ Cómo ejecutarlo

### Requisitos

- Windows 7 o superior.
- [Visual Studio](https://visualstudio.microsoft.com/) (incluida la edición Community) con la carga de trabajo **Desarrollo de escritorio con .NET**.
- .NET Framework 4.5 o superior.

### Pasos

1. Clona el repositorio:
   ```bash
   git clone https://github.com/Aldair-Desarrollador-de-Software/App-de-recetas.git
   ```
2. Abre `RecetasApp/RecetasApp.sln` con Visual Studio.
3. Pulsa **F5** (o *Depurar → Iniciar depuración*) para compilar y ejecutar.

### Desde la línea de comandos

En un *Developer Command Prompt for Visual Studio*:

```bash
cd RecetasApp
msbuild RecetasApp.sln /p:Configuration=Release
RecetasApp\bin\Release\RecetasApp.exe
```

---

## ➕ Cómo agregar tu propia receta

Abre `RecetasData.cs` y añade un bloque antes de `return l;`:

```csharp
l.Add(new Receta("Nombre de la receta", "Categoría", "30 min", 4, Fuerte,
    new string[] {
        "Ingrediente 1",
        "Ingrediente 2"
    },
    new string[] {
        "Primer paso.",
        "Segundo paso."
    }));
```

El quinto parámetro (`Fuerte`) es el **color de la categoría**. Puedes reutilizar uno existente (`Desayuno`, `Rapido`, `Mexicana`, `Ensalada`, `Sopa`, `Pasta`, `Fuerte`) o declarar uno nuevo con `Color.FromArgb(r, g, b)`.

---

## 🚀 Ideas para mejorar

- Guardar las recetas en un archivo JSON o en una base de datos para poder editarlas sin recompilar.
- Agregar, editar y eliminar recetas desde la propia aplicación.
- Marcar recetas como favoritas.
- Filtrar por categoría con botones o una lista desplegable.
- Incluir fotografías de cada platillo.
- Ajustar automáticamente las cantidades según las porciones.
- Imprimir o exportar una receta a PDF.

---

## 📄 Licencia

Proyecto con fines educativos. Agrega aquí la licencia de tu preferencia (por ejemplo, MIT).
