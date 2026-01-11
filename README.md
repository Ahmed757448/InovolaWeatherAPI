# Inovola Weather API

A .NET8 Web API for weather information and user authentication, following clean architecture principles.

## Solution Structure

```
├── Application/ # Application logic and service interfaces
├── Domain/ # Domain entities and interfaces
├── Infrastructure/ # Data access, repositories, and authentication
├── Inovola_WeatherAPI/ # API project (entry point)

```

## Features

- **User Registration & Login**: Secure JWT-based authentication.
- **Weather Service**: Get weather data for cities, with caching for performance.
- **Clean Architecture**: Separation of concerns across layers.

## Getting Started

### Prerequisites

- [.NET8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Visual Studio2022](https://visualstudio.microsoft.com/) or VS Code

### Build & Run

```sh
dotnet restore
dotnet build
dotnet run --project Inovola_WeatherAPI
```

The API will be available at `https://localhost:5001` or `http://localhost:5000`.

### API Endpoints

- `POST /api/auth/register` — Register a new user
- `POST /api/auth/login` — Login and receive JWT token
- `GET /api/weather?city={city}` — Get weather info for a city (requires authentication)




## Technologies

- ASP.NET Core (.NET8)
- xUnit, Moq (testing)
- JWT Authentication
- In-memory caching

## Contributing

Pull requests are welcome! For major changes, please open an issue first to discuss what you would like to change.

## License

This project is licensed under the MIT License.
