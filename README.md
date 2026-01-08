# 🎬 GMovie - Movie Discovery Platform

A full-stack movie discovery platform built with **ASP.NET Core GraphQL** backend and **Next.js** frontend, featuring data from the TMDB 5000 dataset.

## 🏗️ Architecture

```
GMovie/
├── src/
│   └── GMovie.GraphQL/          # ASP.NET Core + HotChocolate GraphQL API
├── frontend/                     # Next.js 15 + TypeScript + Tailwind CSS
├── tools/
│   └── DataImporter/            # CSV Data Importer Tool
├── db/                          # SQL Server Database Scripts
└── data/                        # TMDB CSV Dataset
```

## 🚀 Tech Stack

### Backend
- **ASP.NET Core 8.0** - Web framework
- **HotChocolate 14** - GraphQL server
- **Dapper** - Lightweight ORM
- **SQL Server** - Database

### Frontend
- **Next.js 15** - React framework with App Router
- **TypeScript** - Type safety
- **Apollo Client** - GraphQL client
- **Tailwind CSS** - Styling

## 📋 Prerequisites

- **.NET 8.0 SDK** or higher
- **Node.js 18+** and npm
- **SQL Server** (LocalDB, Express, or Full)
- **Git**

## 🔧 Setup Instructions

### 1. Clone the Repository

```bash
git clone https://github.com/YOUR_USERNAME/GMovie.git
cd GMovie
```

### 2. Database Setup

#### Option A: Using SQL Server Management Studio (SSMS)

1. Open SSMS and connect to your SQL Server instance
2. Execute scripts in order:
   - `db/01_create_database.sql`
   - `db/02_create_tables.sql`
   - `db/03_create_indexes.sql`

#### Option B: Using Command Line (Windows)

```bash
cd db
setup_database.bat
```

### 3. Configure Credentials

#### GraphQL API Configuration

```bash
cd src/GMovie.GraphQL
copy appsettings.example.json appsettings.json
```

Edit `appsettings.json` and update:
```json
{
  "ConnectionStrings": {
    "GMovieDb": "Server=localhost;Database=GMovieDb;User Id=YOUR_USERNAME;Password=YOUR_PASSWORD;TrustServerCertificate=true;Encrypt=false;"
  }
}
```

#### DataImporter Configuration

```bash
cd tools/DataImporter
copy appsettings.example.json appsettings.json
```

Edit `appsettings.json` with your database credentials.

### 4. Download Dataset

1. Download the TMDB 5000 Movie Dataset from Kaggle:
   - [TMDB Movie Metadata](https://www.kaggle.com/datasets/tmdb/tmdb-movie-metadata)

2. Extract and place CSV files:
   ```
   data/
   ├── tmdb_5000_movies.csv
   └── tmdb_5000_credits.csv
   ```

### 5. Import Data

```bash
cd tools/DataImporter
dotnet run
```

This will import:
- 4,800+ movies
- Genres
- Cast members
- Crew members

### 6. Start GraphQL API

```bash
cd src/GMovie.GraphQL
dotnet run
```

API will be available at:
- **GraphQL Endpoint**: `http://localhost:5215/graphql`
- **Nitro IDE**: `http://localhost:5215/graphql` (interactive playground)

### 7. Start Frontend

```bash
cd frontend
npm install
npm run dev
```

Frontend will be available at:
- **Application**: `http://localhost:3000`

## 🎯 Features

### Backend Features
- ✅ GraphQL API with HotChocolate
- ✅ Full movie database with relationships
- ✅ Advanced queries (search, filter, pagination)
- ✅ Cast and crew information
- ✅ Genre filtering
- ✅ Optimized database queries with Dapper

### Frontend Features
- ✅ Modern, responsive UI (Netflix-style design)
- ✅ Movie browsing with pagination
- ✅ Genre filtering
- ✅ Real-time search with debouncing
- ✅ Detailed movie pages with cast/crew
- ✅ Dynamic placeholder images
- ✅ Smooth animations and transitions

## 📚 API Examples

### Query Movies
```graphql
query {
  movies(skip: 0, take: 10) {
    id
    title
    overview
    releaseDate
    voteAverage
  }
}
```

### Get Movie Details
```graphql
query {
  movie(id: 1) {
    title
    overview
    runtime
    genres {
      name
    }
    cast(take: 5) {
      character
      person {
        name
      }
    }
  }
}
```

### Search Movies
```graphql
query {
  searchMovies(query: "Avatar") {
    title
    releaseDate
    voteAverage
  }
}
```

## 🗂️ Database Schema

```
Movies (4,800+ records)
  ├── MovieGenres → Genres (20 genres)
  ├── MovieCast → People (Cast members)
  └── MovieCrew → People (Directors, Writers, etc.)
```

## 🔐 Security Notes

- ⚠️ **Never commit** `appsettings.json` files with real credentials
- ✅ Use `appsettings.example.json` as template
- ✅ Store credentials in:
  - Local `appsettings.json` (gitignored)
  - Environment variables
  - Azure Key Vault (for production)

## 🛠️ Development

### Backend Development
```bash
cd src/GMovie.GraphQL
dotnet watch run
```

### Frontend Development
```bash
cd frontend
npm run dev
```

## 📦 Build for Production

### Backend
```bash
cd src/GMovie.GraphQL
dotnet publish -c Release
```

### Frontend
```bash
cd frontend
npm run build
npm start
```

## 🧪 Testing

Access the GraphQL IDE (Nitro) at `http://localhost:5215/graphql` to:
- Explore the schema
- Test queries
- View documentation
- Debug responses

## 📄 License

This project is for educational purposes.

## 🤝 Contributing

1. Fork the repository
2. Create your feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📧 Contact

For questions or support, please open an issue on GitHub.

---

Made with ❤️ using ASP.NET Core, GraphQL, and Next.js
