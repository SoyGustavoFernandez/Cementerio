# Sistema de Cementerio 🏛️

Sistema web para la búsqueda y gestión de nichos en el Cementerio San Miguel Arcángel de Piura.

> **Estado:** el proyecto usa .NET 5, que ya no tiene soporte, y su seguridad necesita reforzarse. No lo despliegues en producción tal como está.

## Funcionalidades

- Búsqueda pública de difuntos por nombres y apellidos.
- Gestión de pabellones, nichos, difuntos y colaboradores.
- Carga masiva de pabellones y nichos desde Excel.
- Ubicación de pabellones en Google Maps.
- Panel con totales e inicio de sesión con recuperación de contraseña por correo.

## Tecnologías

C# · ASP.NET Core MVC (.NET 5) · SQL Server con procedimientos almacenados · Bootstrap · jQuery

## Requisitos

- SDK y runtime de .NET 5.
- SQL Server.
- Una clave de la API de Google Maps.
- Una cuenta de correo con SMTP (para el envío de contraseñas).

## Instalación

### 1. Configuración

Las credenciales no van en el repositorio. `appsettings.json` solo define las claves, vacías; los valores se guardan como [secretos de usuario](https://learn.microsoft.com/aspnet/core/security/app-secrets) de .NET, fuera de la carpeta del proyecto.

```powershell
cd SW.CEMENTERIO/SW.CEMENTERIO
$clave = New-Object byte[] 32; [Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($clave)
dotnet user-secrets set "Seguridad:ClaveCifrado" ([Convert]::ToBase64String($clave))
dotnet user-secrets set "ConnectionStrings:DBConnection" "Data Source=localhost;Initial Catalog=BD_CEMENTERIO;Integrated Security=True"
dotnet user-secrets set "GoogleMaps:ApiKey" "TU_API_KEY"
dotnet user-secrets set "Correo:Usuario" "tu-correo@ejemplo.com"
dotnet user-secrets set "Correo:Contrasena" "TU_CONTRASENA_DE_APLICACION"
dotnet user-secrets set "Correo:Smtp" "smtp.gmail.com"
dotnet user-secrets set "Correo:Ssl" "true"
dotnet user-secrets set "Correo:Puerto" "587"
dotnet user-secrets set "Sistema:Url" "https://localhost:5001/"
cd ../..
```

Los secretos de usuario solo se cargan en el entorno `Development`. En un servidor usa variables de entorno con `__` en lugar de `:` (por ejemplo, `ConnectionStrings__DBConnection`).

### 2. Base de datos

Los scripts están en `Base de Datos/YA EJECUTADOS`. Ejecútalos en este orden:

1. `2.SCRIPT_CEMENTERIO.sql`: crea la base `BD_CEMENTERIO`, las tablas y los datos iniciales. Antes, completa el hash del administrador (ver abajo).
2. Los scripts `TA_*.sql` y `Dashboard_*.sql`: crean los procedimientos almacenados.
3. `Creacion_de_llaves_unicas.sql`.

`1.LIMPIAR_BD.sql` **borra todas las tablas**. Úsalo solo para empezar de cero.

### 3. Usuario administrador

La contraseña se guarda cifrada con tu clave `Seguridad:ClaveCifrado` (puedes verla con `dotnet user-secrets list`). Calcula el valor y ponlo en lugar de `<HASH_DE_TU_CONTRASENA>`:

```powershell
$clave = 'TU_CLAVE_DE_CIFRADO'
$password = Read-Host 'Contraseña del administrador'
$iv = New-Object byte[] 16
(New-Object Random 20110103).NextBytes($iv)
$aes = [Security.Cryptography.Aes]::Create()
$datos = [Text.Encoding]::UTF8.GetBytes($password)
[Convert]::ToBase64String($aes.CreateEncryptor([Convert]::FromBase64String($clave), $iv).TransformFinalBlock($datos, 0, $datos.Length))
```

El usuario inicial es `admin@admin.admin`.

### 4. Ejecutar

```powershell
dotnet run --project SW.CEMENTERIO/SW.CEMENTERIO
```

La aplicación queda en `https://localhost:5001`.

## Estructura

| Carpeta | Contenido |
|---|---|
| `Controllers`, `Views`, `wwwroot` | Interfaz web |
| `BLL` | Lógica de negocio |
| `DAL` | Acceso a datos |
| `ENT` | Entidades |
| `Models` | Utilidades, correo y registro |
