
# MovieHub

Тема: облік фільмів та їхніх прем'єр.

MovieHub обліковує фільми та дати їхніх прем'єр. Застосунок призначений для кіноглядачів, які хочуть стежити за новинками кіно.

## Особливість проєкту

MovieHub матиме календар кінопрем'єр за місяцями.
Користувач зможе переглядати майбутні прем'єри,
фільтрувати фільми за жанрами та переглядати їхні
дати виходу. Це допоможе зручно стежити за новинками
кіно та планувати перегляд фільмів.


## Діаграма класів

```mermaid
classDiagram
    class Movie {
        +int Id
        +string Title
        +DateOnly ReleaseDate
        +DateOnly AddedOn
        +int DurationMinutes
        +decimal? Rating
        +string? Description
        +MovieStatus Status
        +int GenreId
        +int DirectorId
    }
    class Genre {
        +int Id
        +string Name
    }
    class Director {
        +int Id
        +string Name
    }
    Genre "1" --> "*" Movie
    Director "1" --> "*" Movie
```


## Скріншоти (мобільна версія, 360 px)



![Список фільмів](MovieHub/docs/movies-list.png)




![Створення фільму](MovieHub/docs/movie-create.png)




![Зведення](MovieHub/docs/summary.png)


## Вебсервіс

Мінімальний програмний інтерфейс, який віддає дані у форматі JSON.

- `GET /api/movies` — перелік усіх фільмів.
- `GET /api/movies/{id}` — один фільм за ідентифікатором; якщо такого немає, повертає код 404.
- `GET /api/summary` — зведення: кількість фільмів і сумарна тривалість за режисерами.

Опис інтерфейсу: `/openapi/v1.json`. Сторінка перегляду опису: `/scalar` (доступна лише в середовищі Development).

Приклади запитів лежать у файлі `MovieHub/MovieHub.http`.


## Як запустити

Потрібен .NET SDK 10.0.

```
git clone <адреса вашого репозиторію>
cd MovieHub/MovieHub
dotnet run
```
Відкрийте адресу з консолі. Базу даних буде створено автоматично під час першого запуску.

## Контейнер

```
cd MovieHub
dotnet publish -c Release --os linux --arch x64 -p:ContainerImageTag=latest /t:PublishContainer
docker volume create moviehub-data
docker run --rm -p 8080:8080 -v moviehub-data:/home/app/data -e ConnectionStrings__Default="Data Source=/home/app/data/moviehub.db" moviehub:latest
```
Застосунок відкривається за адресою http://localhost:8080.

### Docker-контейнеризація

Docker Desktop успішно встановлено та запущено. Linux-контейнерний образ MovieHub успішно створено за допомогою .NET SDK без окремого Dockerfile.

Виконано такі команди:

- `dotnet publish .\MovieHub.csproj -c Release --os linux --arch x64 -p:ContainerImageTag=latest /t:PublishContainer` — створює Linux-образ застосунку.
- `docker volume create moviehub-data` — створює постійне сховище для бази даних SQLite.
- `docker run --rm -v moviehub-data:/data alpine chown -R 1654:1654 /data` — налаштовує права доступу до сховища.
- `docker run --rm -p 8080:8080 -v moviehub-data:/home/app/data -e ConnectionStrings__Default="Data Source=/home/app/data/moviehub.db" moviehub:latest` — запускає контейнер із постійним сховищем бази даних.

Контейнер успішно запущено, міграції Entity Framework Core застосовано, застосунок доступний за адресою `http://localhost:8080`.