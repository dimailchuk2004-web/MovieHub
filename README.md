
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
