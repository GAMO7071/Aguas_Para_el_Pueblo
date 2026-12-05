# Agua para el Pueblo: documentación del código

Sistema administrativo y contable de escritorio (C#, WPF, SQL Server Express, .NET 10).

El código está dividido en cuatro capas. Cada capa solo conoce a la siguiente:

| Capa | Proyecto | Responsabilidad |
|---|---|---|
| Presentación | AguasPueblo.WPF | Pantallas y eventos. |
| Negocio | AguasPueblo.Negocio | Validaciones, permisos, cálculos y auditoría. |
| Datos | AguasPueblo.Datos | Acceso a SQL Server solo con procedimientos almacenados. |
| Entidades | AguasPueblo.Entidades | Clases de datos compartidas. |

En «Referencia del código» está la documentación de cada clase, método y propiedad, generada automáticamente a partir de los comentarios `///` del código.
