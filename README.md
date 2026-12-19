# ADO.NET MySQL Connection & SMTP Email Notification (.NET 8)

Aplicación de consola en **.NET 8** que demuestra cómo conectarse a una base de datos **MySQL** utilizando **ADO.NET (`MySqlConnector`)**, ejecutar procedimientos almacenados (*Stored Procedures*), gestionar configuración e inyección de dependencias con **`Microsoft.Extensions.Hosting`** y enviar notificaciones HTML por correo electrónico mediante **SMTP (Gmail)**.

## Características

- **Conexión a MySQL con ADO.NET (`MySqlConnector`)** de forma asíncrona (`OpenAsync`, `ExecuteReaderAsync`).
- **Ejecución de Stored Procedures** y mapeo tipado de resultados hacia una entidad C# (`Subscription`).
- **Configuración desacoplada** con `appsettings.json` e inyección de dependencias usando `Host.CreateDefaultBuilder`.
- **Servicio de notificaciones por correo (`EmailService`)** con soporte para cuerpo HTML y múltiples destinatarios separados por coma.
- **Manejo de errores (`try / catch`)** con envío automático de correo notificando éxito o fallo en la ejecución.

## Tecnologías utilizadas

- [.NET 8](https://dotnet.microsoft.com/) (C#)
- [MySqlConnector](https://mysqlconnector.net/) (ADO.NET para MySQL)
- `Microsoft.Extensions.Hosting` (DI y configuración)
- `System.Net.Mail` (`SmtpClient` con SSL/TLS)

## Estructura del proyecto

```text
subscription-status-notifier/
├── MyConApp.sln
├── README.md
└── MyConApp/
    ├── EN/
    │   └── Subscription.cs      # Modelo/entidad mapeada desde MySQL
    ├── EmailService.cs          # Servicio de envío de correos HTML vía SMTP
    ├── Program.cs               # Punto de entrada: host, consulta MySQL y notificación
    ├── appsettings.json         # Plantilla de configuración (BD y SMTP)
    └── MyConApp.csproj
```

## Requisitos previos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Un servidor **MySQL** (local o remoto)
- Una cuenta de correo con acceso **SMTP** (por ejemplo, Gmail con [Contraseña de aplicación](https://support.google.com/accounts/answer/185833) habilitada)

## Script SQL de ejemplo

Para probar el proyecto en tu base de datos MySQL, puedes crear la tabla y el procedimiento almacenado de ejemplo:

```sql
CREATE TABLE subscriptions (
    subscriptionId INT AUTO_INCREMENT PRIMARY KEY,
    firstName VARCHAR(100) NOT NULL,
    lastName VARCHAR(100) NOT NULL,
    email VARCHAR(150) NOT NULL,
    amount DECIMAL(10, 2) NOT NULL,
    status INT NOT NULL DEFAULT 1,
    isPaid TINYINT(1) NOT NULL DEFAULT 0,
    createdAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
);

INSERT INTO subscriptions (firstName, lastName, email, amount, status, isPaid)
VALUES ('Juan', 'Pérez', 'juan.perez@example.com', 25.00, 1, 1);

DELIMITER //
CREATE PROCEDURE getLastSubscription()
BEGIN
    SELECT
        subscriptionId,
        firstName,
        lastName,
        email,
        amount,
        status,
        isPaid,
        createdAt
    FROM subscriptions
    ORDER BY subscriptionId DESC
    LIMIT 1;
END //
DELIMITER ;
```

## Configuración

Edita `MyConApp/appsettings.json` con tus credenciales locales:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=3306;Database=your_database;Uid=your_user;Password=your_password;"
  },
  "EmailSettings": {
    "SmtpHost": "smtp.gmail.com",
    "SmtpPort": 587,
    "SmtpUser": "your-email@gmail.com",
    "SmtpPassword": "your-gmail-app-password",
    "SenderEmail": "your-email@gmail.com",
    "RecipientEmails": "recipient1@example.com, recipient2@example.com"
  }
}
```

> **Importante:** Nunca subas contraseñas ni credenciales reales a un repositorio público. Para entornos locales o productivos, usa variables de entorno o `dotnet user-secrets`.

## Cómo ejecutar

1. Clona el repositorio:
   ```bash
   git clone https://github.com/Jensosv/subscription-status-notifier.git
   cd subscription-status-notifier
   ```

2. Restaura los paquetes y compila:
   ```bash
   dotnet restore
   dotnet build
   ```

3. Ejecuta la aplicación:
   ```bash
   dotnet run --project MyConApp/MyConApp.csproj
   ```

## Flujo de ejecución

1. Carga la configuración desde `appsettings.json` y registra `EmailService` en el contenedor de dependencias.
2. Abre una conexión asíncrona a MySQL con `MySqlConnection` y ejecuta el stored procedure `getLastSubscription`.
3. Mapea el registro obtenido a la clase `Subscription`.
4. Envía un correo HTML con el resultado de la ejecución (o con el detalle del error si ocurre una excepción).
