# Среда

- [.NET SDK 7.0](https://dotnet.microsoft.com/en-us/download/dotnet/7.0).
- Node.js 22.12 или новее.
- Docker Desktop с поддержкой Linux-контейнеров.

Настройки подключений находятся в `PixlparcTestTask.Api/appsettings.json` и `PixlparcTestTask.MailSender/appsettings.json`. Redis нужен только API.

# Запуск

Команды ниже выполняются из корня решения. API, MailSender и React запускаются в отдельных терминалах.

Сначала поднимите RabbitMQ и Redis:

```powershell
docker compose -f PixlparcTestTask.Api/docker-compose.yaml up -d
```

Для локального HTTPS один раз добавьте сертификат в доверенные:

```powershell
dotnet dev-certs https --trust
```

Запустите API:

```powershell
dotnet run --project PixlparcTestTask.Api --launch-profile https
```

Во втором терминале запустите отправитель:

```powershell
dotnet run --project PixlparcTestTask.MailSender
```

В третьем терминале запустите интерфейс:

```powershell
cd PixlparcTestTask.Web
npm ci
npm run dev
```

Откройте http://127.0.0.1:5173. API работает по адресу https://localhost:7195.

Введите email и нажмите «Продолжить». В консоли MailSender появится письмо, например:


Для сборки .NET-проектов выполните из корня решения:

```powershell
dotnet build PixlparcTestTask.Api/PixlparcTestTask.Api.csproj
dotnet build PixlparcTestTask.MailSender/PixlparcTestTask.MailSender.csproj
```

Для React выполните `npm run build` из папки Web. Результат появится в `dist`.