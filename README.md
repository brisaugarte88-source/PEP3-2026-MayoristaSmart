# PEP3-2026-MayoristaSmart

## Mayorista Smart

Repositorio oficial del proyecto Mayorista Smart, desarrollado para la materia de Probabilidad y Estadística P3.

## Descripción

Mayorista Smart es una propuesta de sistema para organizar la información de un negocio mayorista y apoyar el análisis de sus operaciones y la toma de decisiones.

## Módulos del sistema

El sistema se organizará en cuatro módulos:

- **Inventario**
- **Clientes**
- **Pedidos**
- **Reportes**

Mantendremos estos nombres en los documentos, la planificación y el desarrollo del sistema.

## Tecnologías y arquitectura

Desarrollaremos la aplicación en **C# con Windows Forms** y organizaremos su arquitectura en tres capas: presentación, lógica de negocio y datos. Utilizaremos **SQL Server / LocalDB** como base de datos.

Para analizar y visualizar los datos, contemplamos el uso de **Apache Superset**.

## Análisis y pruebas

Aplicaremos técnicas de estadística descriptiva y regresión lineal para analizar los datos y apoyar la predicción de la demanda. Según nuestra planificación, realizaremos las pruebas durante la semana 8. Revisaremos, entre otros aspectos, el control de inventario, el registro de operaciones y la exactitud de los cálculos y reportes.

## Organización del repositorio

- [`docs/proyecto`](docs/proyecto/): informe y documentos del proyecto.
- [`docs/planificacion`](docs/planificacion/): cronograma, planificación y seguimiento.
- [`docs/presentaciones`](docs/presentaciones/): presentaciones del proyecto.
- [`docs/requisitos`](docs/requisitos/): requisitos del sistema.
- [`equipo`](equipo/): documentos del equipo y responsabilidades.

## Equipo

La información de los integrantes y sus responsabilidades está en la carpeta [`equipo`](equipo/).

## Estado del proyecto

El repositorio contiene documentación del proyecto, planificación y materiales del equipo. Actualizaremos esta sección y los documentos relacionados conforme avancemos en el desarrollo y las pruebas.


## Funcionalidades implementadas

La versión actual del prototipo permite:

- Iniciar sesión con perfiles de demostración para administración, ventas e inventario.
- Registrar, editar y eliminar productos.
- Registrar, editar y eliminar ventas, validando las existencias y actualizando el inventario.
- Consultar indicadores de ventas, productos más vendidos y alertas de stock bajo.
- Revisar estadísticas descriptivas y estimaciones de demanda mediante regresión lineal.
- Consultar el conjunto de datos de ventas y descargarlo como archivo CSV.

## Instrucciones de ejecución

1. Usar Windows 10 u 11 e instalar Visual Studio 2022 con la carga de trabajo **Desarrollo de escritorio de .NET**.
2. Abrir `MayoristaSmart/MayoristaSmart.csproj`.
3. Esperar a que Visual Studio restaure el paquete NuGet de WebView2.
4. Ejecutar el sistema con **F5**. Se requiere Microsoft Edge WebView2 Runtime.
5. También se puede abrir `MayoristaSmart/wwwroot/index.html` directamente en un navegador para ver la interfaz del prototipo.

Las cuentas de demostración están indicadas en [MayoristaSmart/LEEME.txt](MayoristaSmart/LEEME.txt). Son solo para pruebas.

## Estado de la implementación

El prototipo guarda sus datos localmente en el equipo. La conexión con SQL Server/LocalDB y la integración con Apache Superset siguen dentro de la planificación y aún no están conectadas en esta versión.

## Evidencias de funcionamiento

Agregaremos capturas del sistema en ejecución en `docs/evidencias/` después de probar sus funciones.
