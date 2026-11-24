# Documentación Técnica: Sesión 5 — Visualización e Interacción con Listados de Información (Listas y Tablas)

Esta documentación sintetiza el contenido íntegro de la presentación **`S5-ListasTablas.pdf`** y de la carpeta de recursos de laboratorio **`S5-Recursos-ListasTablas`**, proporcionados por el equipo docente de **Interacción Persona-Ordenador I** (Grupo CHICO, ESI Ciudad Real, UCLM).

---

## 1. Objetivos y Contenidos de la Sesión

La sesión aborda el diseño y la implementación en WPF (XAML / C#) de mecanismos avanzados de presentación e interacción con colecciones de datos, tanto en formato de **lista (`ListBox`)** como en formato de **tabla (`DataGrid`)**, garantizando consistencia mediante **Data Binding** y aplicando patrones de diseño de interfaz como **Master-Detail**.

### Contenidos Principales:
1. **Controles clave de colección en WPF:** Comparativa entre `ComboBox`, `ListBox`, `ListView`, `GridView`, `DataGrid` y `TreeView`.
2. **Carga y parseo de datos de prueba desde XML:** Carga de recursos embebidos mediante `Application.GetResourceStream` y `XmlDocument`.
3. **Listados dinámicos con `ListBox`:**
   - Vinculación a colecciones mediante la propiedad `ItemsSource`.
   - Renderizado personalizado de ítems mediante `ItemTemplate` y `DataTemplate` (composición de `Image` y `TextBlock`).
   - Personalización del contenedor de ítem (`ItemContainerStyle` para `ListBoxItem`).
   - Disparadores reactivos de selección (`Trigger Property="IsSelected"`).
4. **Patrón de diseño Master-Detail:**
   - División de pantalla con `Grid` y `GridSplitter`: Maestro a la izquierda (`ListBox`) y Detalle a la derecha (`StackPanel`).
   - Sincronización declarativa pura sin código C# usando `{Binding ElementName=lstListaPeliculas, Path=SelectedItem.Propiedad}`.
5. **Representación tabular con `DataGrid`:**
   - Desactivación de columnas automáticas (`AutoGenerateColumns="False"`).
   - Columnas tipadas: `DataGridTextColumn`, `DataGridCheckBoxColumn`.
   - Columnas enriquecidas con plantilla: `DataGridTemplateColumn` con `CellTemplate` para imágenes y selectores de fecha (`DatePicker`).
   - Sincronización bidireccional automática entre múltiples vistas conectadas al mismo origen de datos.
6. **Trabajo Autónomo y Extensiones:**
   - Estilos para elementos alternos (cebreado/alternancia) con `AlternationCount="2"` y `ItemsControl.AlternationIndex`.
   - Menús contextuales (`ContextMenu` con `MenuItem` e iconos) para añadir y eliminar elementos dinámicamente, refrescando las vistas con `Items.Refresh()`.

---

## 2. Inventario de Recursos de la Carpeta `S5-Recursos-ListasTablas`

La carpeta proporcionada contiene los elementos necesarios para el ejercicio guiado de la videoteca:

| Ruta del Recurso | Tipo | Descripción |
| :--- | :---: | :--- |
| **`Pelicula.cs`** | Código C# | Clase de dominio con atributos: `Titulo`, `Anio`, `Duracion`, `Argumento`, `Caratula` (`Uri`), `Director`, `GeneroPelicula`, `AltaEnVideoteca` (`DateTime`), `Visualizada` (`bool`) y `URL_IMDB` (`Uri`). |
| **`Datos/peliculas.xml`** | Datos XML | Archivo con 12 películas completas en atributos XML (Nebraska, Entrevista con el vampiro, Pequeña Miss Sunshine, El cuervo, El día de la bestia, Thelma y Louise, etc.). |
| **`Imagenes/`** | Recursos gráficos | 12 carteles de cine (`cartel1.jpg` a `cartel12.jpg`), imagen por defecto (`Caratula-defecto.jpg`) e iconos de acción para menús contextuales (`add_c.png` y `remove_c.png`). |

---

## 3. Síntesis Teórica y Ejemplos de Código XAML / C#

### 3.1. Carga Dinámica desde Archivo XML
En lugar de codificar datos estáticos en el XAML, se leen desde un archivo XML incluido como recurso del proyecto:

```csharp
using System;
using System.Collections.Generic;
using System.Windows;
using System.Xml;

private List<Pelicula> CargarContenidoXML()
{
    List<Pelicula> listado = new List<Pelicula>();
    XmlDocument doc = new XmlDocument();
    
    // Obtención del flujo del recurso embebido
    var fichero = Application.GetResourceStream(new Uri("Datos/peliculas.xml", UriKind.Relative));
    doc.Load(fichero.Stream);

    foreach (XmlNode node in doc.DocumentElement.ChildNodes)
    {
        var p = new Pelicula("", 0, null, "", 0)
        {
            Titulo = node.Attributes["Titulo"].Value,
            Anio = Convert.ToInt32(node.Attributes["Anio"].Value),
            Duracion = Convert.ToInt32(node.Attributes["Duracion"].Value),
            Argumento = node.Attributes["Argumento"].Value,
            Caratula = new Uri(node.Attributes["Caratula"].Value, UriKind.Relative),
            Director = node.Attributes["Director"].Value,
            GeneroPelicula = node.Attributes["Genero"].Value,
            AltaEnVideoteca = Convert.ToDateTime(node.Attributes["AltaEnVideoteca"].Value),
            Visualizada = Convert.ToBoolean(node.Attributes["Visualizada"].Value),
            URL_IMDB = new Uri(node.Attributes["URL_IMDB"].Value, UriKind.Absolute)
        };
        listado.Add(p);
    }
    return listado;
}
```

---

### 3.2. Renderizado Personalizado en `ListBox` (ItemTemplate)
Se sustituye el texto plano por defecto por una plantilla con imagen y texto horizontal:

```xml
<ListBox x:Name="lstListaPeliculas" SelectedIndex="0" Margin="5">
    <ListBox.ItemTemplate>
        <DataTemplate>
            <StackPanel Orientation="Horizontal">
                <Image Width="32" Height="37" Source="{Binding Caratula}" Margin="0,0,8,0"/>
                <TextBlock Text="{Binding Titulo}" VerticalAlignment="Center" FontWeight="SemiBold"/>
            </StackPanel>
        </DataTemplate>
    </ListBox.ItemTemplate>
</ListBox>
```

---

### 3.3. Estilos y Triggers de Selección (`ItemContainerStyle`)
Para modificar el aspecto visual del ítem cuando el usuario lo selecciona:

```xml
<ListBox.ItemContainerStyle>
    <Style TargetType="ListBoxItem">
        <Setter Property="Margin" Value="2"/>
        <Style.Triggers>
            <Trigger Property="IsSelected" Value="True">
                <Setter Property="Foreground" Value="#0284c7"/>
                <Setter Property="FontWeight" Value="Bold"/>
                <Setter Property="BorderBrush" Value="#0284c7"/>
                <Setter Property="BorderThickness" Value="2"/>
            </Trigger>
            <!-- Filas alternas (Cebreado) -->
            <Trigger Property="ItemsControl.AlternationIndex" Value="1">
                <Setter Property="Background" Value="#f0f9ff"/>
            </Trigger>
        </Style.Triggers>
    </Style>
</ListBox.ItemContainerStyle>
```

---

### 3.4. Implementación del Patrón Master-Detail
Permite consultar los detalles completos de la entidad seleccionada en la lista sin escribir eventos en C#:

```xml
<!-- Detalle a la derecha vinculado a SelectedItem -->
<StackPanel x:Name="spDetallesPelicula" Grid.Column="2" Orientation="Vertical" Margin="16">
    <Label Content="{Binding ElementName=lstListaPeliculas, Path=SelectedItem.Titulo}"
           FontWeight="Bold" FontSize="20"/>

    <Image Source="{Binding ElementName=lstListaPeliculas, Path=SelectedItem.Caratula}"
           Height="140" Width="100" HorizontalAlignment="Left" Margin="0,8"/>

    <Label FontWeight="Bold" Content="Año:"/>
    <Label Content="{Binding ElementName=lstListaPeliculas, Path=SelectedItem.Anio}"/>

    <Label FontWeight="Bold" Content="Duración:"/>
    <Label Content="{Binding ElementName=lstListaPeliculas, Path=SelectedItem.Duracion}"/>

    <Label FontWeight="Bold" Content="Argumento:"/>
    <TextBlock Text="{Binding ElementName=lstListaPeliculas, Path=SelectedItem.Argumento}"
               TextWrapping="Wrap" Margin="4,0,0,0"/>
</StackPanel>
```

---

### 3.5. Representación en `DataGrid` con Columnas Especializadas
Configuración de `AutoGenerateColumns="False"` y definición de columnas enriquecidas:

```xml
<DataGrid x:Name="dgPeliculas" AutoGenerateColumns="False" Margin="5" CanUserAddRows="False">
    <DataGrid.Columns>
        <!-- Columna de texto estándar -->
        <DataGridTextColumn Header="Año" Binding="{Binding Anio}" Width="70"/>
        <DataGridTextColumn Header="Título" Binding="{Binding Titulo}" Width="*"/>

        <!-- Columna booleana con checkbox interactivo -->
        <DataGridCheckBoxColumn Header="Visualizada" Binding="{Binding Visualizada}" Width="90"/>

        <!-- Columna con plantilla para imagen -->
        <DataGridTemplateColumn Header="Carátula" Width="80">
            <DataGridTemplateColumn.CellTemplate>
                <DataTemplate>
                    <Image Source="{Binding Caratula}" Width="30" Height="40" HorizontalAlignment="Center"/>
                </DataTemplate>
            </DataGridTemplateColumn.CellTemplate>
        </DataGridTemplateColumn>

        <!-- Columna con selector de fecha -->
        <DataGridTemplateColumn Header="Alta en Videoteca" Width="130">
            <DataGridTemplateColumn.CellTemplate>
                <DataTemplate>
                    <DatePicker SelectedDate="{Binding AltaEnVideoteca}" BorderBrush="Transparent"/>
                </DataTemplate>
            </DataGridTemplateColumn.CellTemplate>
        </DataGridTemplateColumn>
    </DataGrid.Columns>
</DataGrid>
```

---

### 3.6. Menús Contextuales (`ContextMenu`) para Altas y Bajas
Asociación de un menú flotante con botón derecho sobre la lista:

```xml
<ListBox.ContextMenu>
    <ContextMenu>
        <MenuItem x:Name="miAniadirItem" Header="Añadir ítem" Click="miAniadirItem_Click">
            <MenuItem.Icon>
                <Image Source="Imagenes/add_c.png" Width="16" Height="16"/>
            </MenuItem.Icon>
        </MenuItem>
        <MenuItem x:Name="miEliminarItem" Header="Eliminar ítem" Click="miEliminarItem_Click">
            <MenuItem.Icon>
                <Image Source="Imagenes/remove_c.png" Width="16" Height="16"/>
            </MenuItem.Icon>
        </MenuItem>
    </ContextMenu>
</ListBox.ContextMenu>
```

---

## 4. Aplicación Directa al Proyecto CampManager

Las técnicas de la Sesión 5 son exactamente las requeridas para los módulos pendientes del proyecto:

1. **Módulo de Alojamientos (Boceto 06):**
   - Empleo de `DataGrid` con `DataGridTemplateColumn` para renderizar el chip de estado coloreado (*Libre, Ocupado, En reparación, Limpieza*) según la propiedad `EstadoBadgeColor`.
   - Renderizado de miniatura de fotos de los bungalows.
2. **Módulo de Reservas (Bocetos 04 y 05):**
   - Implementación de `DataGrid` con filtros por cliente y fechas.
   - Posibilidad de implementar vista Master-Detail para ver los ocupantes y solicitudes especiales sin abrir un diálogo modal.
3. **Módulo de Empleados (Boceto 07) y Actividades (Boceto 09):**
   - `ListBox` enriquecido o `DataGrid` con foto del monitor, badges de idiomas y menú contextual para edición/baja rápida.
