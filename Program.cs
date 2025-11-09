using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

namespace lab4
{
    public static class Program
    {
        public static void Main()
        {
            var currentDirectory = System.IO.Directory.GetCurrentDirectory();
            var filePath = System.IO.Directory.GetFiles(currentDirectory, "*.csv").First();

            IReadOnlyList<MovieCredit> movieCredits = null;
            try
            {
                var parser = new MovieCreditsParser(filePath);
                movieCredits = parser.Parse();
            }
            catch (Exception exc)
            {
                Console.WriteLine("Не удалось распарсить csv");
                Environment.Exit(1);
            }

            Console.WriteLine("=== АНАЛИЗ КИНОДАННЫХ ===\n");

            // 1. Найти все фильмы, снятые режиссером "Steven Spielberg"
            FindMoviesByDirector(movieCredits, "Steven Spielberg");

            // 2. Получить список всех персонажей, которых сыграл актер "Tom Hanks"
            FindCharactersByActor(movieCredits, "Tom Hanks");

            // 3. Найти 5 фильмов с самым большим количеством актеров в составе
            FindMoviesWithLargestCast(movieCredits, 5);

            // 4. Найти топ-10 самых востребованных актеров (по количеству фильмов)
            FindTop10Actors(movieCredits);

            // 5. Получить список всех уникальных департаментов (department) съемочной группы
            FindUniqueDepartments(movieCredits);

            // 6. Найти все фильмы, где "Hans Zimmer" был композитором
            FindMoviesByComposer(movieCredits, "Hans Zimmer");

            // 7. Создать словарь, где ключ — ID фильма, а значение — имя режиссера
            CreateDirectorDictionary(movieCredits);

            // 8. Найти фильмы, где в актерском составе есть и "Brad Pitt", и "George Clooney"
            FindMoviesWithBothActors(movieCredits, "Brad Pitt", "George Clooney");

            // 9. Посчитать, сколько всего человек работает в департаменте "Camera" по всем фильмам
            CountPeopleInDepartment(movieCredits, "Camera");

            // 10. Найти людей, которые в фильме "Titanic" были одновременно и в съемочной группе, и в списке актеров
            FindPeopleInBothCastAndCrew(movieCredits, "Titanic");

            // 11. Найти "внутренний круг" режиссера для "Quentin Tarantino"
            FindDirectorsInnerCircle(movieCredits, "Quentin Tarantino");

            // 12. Определить экранные "дуэты": пары актеров, которые чаще всего снимались вместе
            FindActorDuos(movieCredits, 10);

            // 13. Найти членов съемочной группы с наибольшим количеством различных департаментов
            FindMostVersatileCrewMembers(movieCredits, 5);

            // 14. Найти "творческие трио": где один человек был режиссером, сценаристом и продюсером
            FindCreativeTrios(movieCredits);

            // 15. Два шага до Кевина Бейкона
            FindTwoStepsFromKevinBacon(movieCredits);

            // 16. Проанализировать "командную работу" по режиссерам
            AnalyzeTeamworkByDirector(movieCredits);

            // 17. Определить карьерный путь "универсалов"
            FindCareerPathsOfVersatilePeople(movieCredits);

            // 18. Найти пересечение "элитных клубов"
            FindPeopleWhoWorkedWithBothDirectors(movieCredits, "Martin Scorsese", "Christopher Nolan");

            // 19. Выявить "скрытое влияние" департаментов
            AnalyzeDepartmentInfluence(movieCredits);

            // 20. Проанализировать "архетипы" персонажей для "Johnny Depp"
            AnalyzeCharacterArchetypes(movieCredits, "Johnny Depp");
        }

        // 1. Найти все фильмы, снятые режиссером
        public static void FindMoviesByDirector(IReadOnlyList<MovieCredit> movieCredits, string directorName)
        {
            var movies = movieCredits
                .Where(movie => movie.Crew.Any(crew =>
                    crew.Name == directorName && crew.Job?.ToLower() == "director"))
                .Select(movie => movie.Title)
                .ToList();

            Console.WriteLine($"1. ФИЛЬМЫ РЕЖИССЕРА '{directorName}':");
            Console.WriteLine(string.Join(Environment.NewLine, movies.Select((title, index) => $"   {index + 1}. {title}")));
            Console.WriteLine();
        }

        // 2. Получить список всех персонажей актера
        public static void FindCharactersByActor(IReadOnlyList<MovieCredit> movieCredits, string actorName)
        {
            var characters = movieCredits
                .SelectMany(movie => movie.Cast)
                .Where(cast => cast.Name == actorName)
                .Select(cast => new { Character = cast.Character, Movie = GetMovieTitle(movieCredits, cast) })
                .ToList();

            Console.WriteLine($"2. ПЕРСОНАЖИ АКТЕРА '{actorName}':");
            foreach (var character in characters)
            {
                Console.WriteLine($"   Фильм: {character.Movie}");
                Console.WriteLine($"   Персонаж: {character.Character}");
            }
            Console.WriteLine();
        }

        // 3. Найти фильмы с самым большим количеством актеров
        public static void FindMoviesWithLargestCast(IReadOnlyList<MovieCredit> movieCredits, int count)
        {
            var movies = movieCredits
                .Select(movie => new { movie.Title, CastSize = movie.Cast.Count })
                .OrderByDescending(m => m.CastSize)
                .Take(count)
                .ToList();

            Console.WriteLine($"3. ТОП-{count} ФИЛЬМОВ ПО РАЗМЕРУ АКТЕРСКОГО СОСТАВА:");
            foreach (var movie in movies)
            {
                Console.WriteLine($"   {movie.Title} - {movie.CastSize} актеров");
            }
            Console.WriteLine();
        }

        // 4. Найти топ-10 самых востребованных актеров
        public static void FindTop10Actors(IReadOnlyList<MovieCredit> movieCredits)
        {
            var topActors = movieCredits
                .SelectMany(movie => movie.Cast)
                .GroupBy(cast => cast.Name)
                .Select(group => new { Actor = group.Key, MovieCount = group.Count() })
                .OrderByDescending(a => a.MovieCount)
                .Take(10)
                .ToList();

            Console.WriteLine("4. ТОП-10 САМЫХ ВОСТРЕБОВАННЫХ АКТЕРОВ:");
            foreach (var actor in topActors)
            {
                Console.WriteLine($"   {actor.Actor} - {actor.MovieCount} фильмов");
            }
            Console.WriteLine();
        }

        // 5. Получить список всех уникальных департаментов
        public static void FindUniqueDepartments(IReadOnlyList<MovieCredit> movieCredits)
        {
            var departments = movieCredits
                .SelectMany(movie => movie.Crew)
                .Select(crew => crew.Department)
                .Where(dept => !string.IsNullOrEmpty(dept))
                .Distinct()
                .OrderBy(dept => dept)
                .ToList();

            Console.WriteLine("5. УНИКАЛЬНЫЕ ДЕПАРТАМЕНТЫ СЪЕМОЧНОЙ ГРУППЫ:");
            Console.WriteLine(string.Join(", ", departments));
            Console.WriteLine();
        }

        // 6. Найти все фильмы, где композитором был указанный человек
        public static void FindMoviesByComposer(IReadOnlyList<MovieCredit> movieCredits, string composerName)
        {
            var movies = movieCredits
                .Where(movie => movie.Crew.Any(crew =>
                    crew.Name == composerName &&
                    (crew.Job?.ToLower().Contains("music") == true || crew.Department?.ToLower() == "sound")))
                .Select(movie => movie.Title)
                .ToList();

            Console.WriteLine($"6. ФИЛЬМЫ С КОМПОЗИТОРОМ '{composerName}':");
            Console.WriteLine(string.Join(Environment.NewLine, movies.Select((title, index) => $"   {index + 1}. {title}")));
            Console.WriteLine();
        }

        // 7. Создать словарь ID фильма -> имя режиссера
        public static void CreateDirectorDictionary(IReadOnlyList<MovieCredit> movieCredits)
        {
            var directorDict = movieCredits
                .ToDictionary(
                    movie => movie.MovieId,
                    movie => movie.Crew
                        .FirstOrDefault(crew => crew.Job?.ToLower() == "director")?.Name ?? "Unknown"
                );

            Console.WriteLine("7. СЛОВАРЬ РЕЖИССЕРОВ (первые 10 записей):");
            foreach (var entry in directorDict.Take(10))
            {
                Console.WriteLine($"   Фильм ID {entry.Key}: {entry.Value}");
            }
            Console.WriteLine();
        }

        // 8. Найти фильмы с двумя указанными актерами
        public static void FindMoviesWithBothActors(IReadOnlyList<MovieCredit> movieCredits, string actor1, string actor2)
        {
            var movies = movieCredits
                .Where(movie =>
                    movie.Cast.Any(cast => cast.Name == actor1) &&
                    movie.Cast.Any(cast => cast.Name == actor2))
                .Select(movie => movie.Title)
                .ToList();

            Console.WriteLine($"8. ФИЛЬМЫ С АКТЕРАМИ '{actor1}' И '{actor2}':");
            if (movies.Any())
            {
                Console.WriteLine(string.Join(Environment.NewLine, movies.Select((title, index) => $"   {index + 1}. {title}")));
            }
            else
            {
                Console.WriteLine("   Фильмы не найдены");
            }
            Console.WriteLine();
        }

        // 9. Посчитать людей в указанном департаменте
        public static void CountPeopleInDepartment(IReadOnlyList<MovieCredit> movieCredits, string department)
        {
            var count = movieCredits
                .SelectMany(movie => movie.Crew)
                .Where(crew => crew.Department == department)
                .Select(crew => crew.Id)
                .Distinct()
                .Count();

            Console.WriteLine($"9. ЛЮДЕЙ В ДЕПАРТАМЕНТЕ '{department}': {count}");
            Console.WriteLine();
        }

        // 10. Найти людей, которые были и в актерском составе, и в съемочной группе одного фильма
        public static void FindPeopleInBothCastAndCrew(IReadOnlyList<MovieCredit> movieCredits, string movieTitle)
        {
            var movie = movieCredits.FirstOrDefault(m => m.Title.Contains(movieTitle));
            if (movie == null)
            {
                Console.WriteLine($"10. ФИЛЬМ '{movieTitle}' НЕ НАЙДЕН");
                Console.WriteLine();
                return;
            }

            var peopleInBoth = movie.Cast
                .Where(cast => movie.Crew.Any(crew => crew.Id == cast.Id))
                .Select(cast => cast.Name)
                .Distinct()
                .ToList();

            Console.WriteLine($"10. ЛЮДИ В ФИЛЬМЕ '{movieTitle}', РАБОТАВШИЕ И В АКТЕРСКОМ СОСТАВЕ, И В СЪЕМОЧНОЙ ГРУППЕ:");
            foreach (var person in peopleInBoth)
            {
                Console.WriteLine($"   {person}");
            }
            Console.WriteLine();
        }

        // 11. Найти "внутренний круг" режиссера
        public static void FindDirectorsInnerCircle(IReadOnlyList<MovieCredit> movieCredits, string directorName)
        {
            var innerCircle = movieCredits
                .Where(movie => movie.Crew.Any(crew =>
                    crew.Name == directorName && crew.Job?.ToLower() == "director"))
                .SelectMany(movie => movie.Crew)
                .Where(crew => crew.Name != directorName)
                .GroupBy(crew => crew.Name)
                .Select(group => new { Name = group.Key, MovieCount = group.Count() })
                .OrderByDescending(x => x.MovieCount)
                .Take(5)
                .ToList();

            Console.WriteLine($"11. ВНУТРЕННИЙ КРУГ РЕЖИССЕРА '{directorName}':");
            foreach (var person in innerCircle)
            {
                Console.WriteLine($"   {person.Name} - {person.MovieCount} совместных фильмов");
            }
            Console.WriteLine();
        }

        // 12. Определить экранные "дуэты"
        public static void FindActorDuos(IReadOnlyList<MovieCredit> movieCredits, int count)
        {
            var duos = movieCredits
                .SelectMany(movie =>
                    from actor1 in movie.Cast
                    from actor2 in movie.Cast
                    where actor1.Id < actor2.Id // Чтобы избежать дубликатов (A,B) и (B,A)
                    select new { Actor1 = actor1.Name, Actor2 = actor2.Name })
                .GroupBy(duo => new { duo.Actor1, duo.Actor2 })
                .Select(group => new
                {
                    Actor1 = group.Key.Actor1,
                    Actor2 = group.Key.Actor2,
                    MovieCount = group.Count()
                })
                .OrderByDescending(duo => duo.MovieCount)
                .Take(count)
                .ToList();

            Console.WriteLine($"12. ТОП-{count} АКТЕРСКИХ ДУЭТОВ:");
            foreach (var duo in duos)
            {
                Console.WriteLine($"   {duo.Actor1} & {duo.Actor2} - {duo.MovieCount} совместных фильмов");
            }
            Console.WriteLine();
        }

        // 13. Найти членов съемочной группы с наибольшим количеством различных департаментов
        public static void FindMostVersatileCrewMembers(IReadOnlyList<MovieCredit> movieCredits, int count)
        {
            var versatileMembers = movieCredits
                .SelectMany(movie => movie.Crew)
                .GroupBy(crew => crew.Name)
                .Select(group => new
                {
                    Name = group.Key,
                    DepartmentCount = group.Select(c => c.Department).Distinct().Count(),
                    Departments = string.Join(", ", group.Select(c => c.Department).Distinct())
                })
                .OrderByDescending(x => x.DepartmentCount)
                .Take(count)
                .ToList();

            Console.WriteLine($"13. ТОП-{count} УНИВЕРСАЛЬНЫХ ЧЛЕНОВ СЪЕМОЧНОЙ ГРУППЫ:");
            foreach (var member in versatileMembers)
            {
                Console.WriteLine($"   {member.Name} - {member.DepartmentCount} департаментов: {member.Departments}");
            }
            Console.WriteLine();
        }

        // 14. Найти "творческие трио"
        public static void FindCreativeTrios(IReadOnlyList<MovieCredit> movieCredits)
        {
            var trios = movieCredits
                .Select(movie => new
                {
                    Movie = movie.Title,
                    People = movie.Crew
                        .Where(crew => new[] { "director", "writer", "producer" }
                            .Contains(crew.Job?.ToLower()))
                        .GroupBy(crew => crew.Id)
                        .Where(group => group.Count() >= 3) // Один человек в 3+ ролях
                        .Select(group => new
                        {
                            Name = group.First().Name,
                            Roles = string.Join(", ", group.Select(g => g.Job))
                        })
                        .ToList()
                })
                .Where(movie => movie.People.Any())
                .ToList();

            Console.WriteLine("14. ТВОРЧЕСКИЕ ТРИО (РЕЖИССЕР-СЦЕНАРИСТ-ПРОДЮСЕР):");
            foreach (var movie in trios)
            {
                foreach (var person in movie.People)
                {
                    Console.WriteLine($"   Фильм: {movie.Movie}");
                    Console.WriteLine($"   Человек: {person.Name}");
                    Console.WriteLine($"   Роли: {person.Roles}");
                }
            }
            Console.WriteLine();
        }

        // 15. Два шага до Кевина Бейкона
        public static void FindTwoStepsFromKevinBacon(IReadOnlyList<MovieCredit> movieCredits)
        {
            const string kevinBacon = "Kevin Bacon";

            // Фильмы с Кевином Бейконом
            var baconMovies = movieCredits
                .Where(movie => movie.Cast.Any(cast => cast.Name == kevinBacon))
                .Select(movie => movie.MovieId)
                .ToList();

            // Актеры, снимавшиеся с Кевином Бейконом
            var baconCoactors = movieCredits
                .Where(movie => baconMovies.Contains(movie.MovieId))
                .SelectMany(movie => movie.Cast)
                .Where(cast => cast.Name != kevinBacon)
                .Select(cast => cast.Id)
                .Distinct()
                .ToList();

            // Актеры, снимавшиеся с актерами, которые снимались с Кевином Бейконом
            var twoStepsActors = movieCredits
                .Where(movie => movie.Cast.Any(cast => baconCoactors.Contains(cast.Id)))
                .SelectMany(movie => movie.Cast)
                .Where(cast => !baconCoactors.Contains(cast.Id) && cast.Name != kevinBacon)
                .Select(cast => cast.Name)
                .Distinct()
                .Take(20)
                .ToList();

            Console.WriteLine("15. ДВА ШАГА ДО КЕВИНА БЕЙКОНА (первые 20 актеров):");
            Console.WriteLine(string.Join(", ", twoStepsActors));
            Console.WriteLine();
        }

        // 16. Проанализировать "командную работу" по режиссерам
        public static void AnalyzeTeamworkByDirector(IReadOnlyList<MovieCredit> movieCredits)
        {
            var directorAnalysis = movieCredits
                .Select(movie => new
                {
                    Director = movie.Crew.FirstOrDefault(crew => crew.Job?.ToLower() == "director")?.Name ?? "Unknown",
                    CastSize = movie.Cast.Count,
                    CrewSize = movie.Crew.Count
                })
                .Where(movie => movie.Director != "Unknown")
                .GroupBy(movie => movie.Director)
                .Select(group => new
                {
                    Director = group.Key,
                    AvgCastSize = group.Average(m => m.CastSize),
                    AvgCrewSize = group.Average(m => m.CrewSize),
                    MovieCount = group.Count()
                })
                .OrderByDescending(x => x.MovieCount)
                .Take(10)
                .ToList();

            Console.WriteLine("16. АНАЛИЗ КОМАНДНОЙ РАБОТЫ ПО РЕЖИССЕРАМ (ТОП-10):");
            foreach (var director in directorAnalysis)
            {
                Console.WriteLine($"   {director.Director}:");
                Console.WriteLine($"     Средний размер актерского состава: {director.AvgCastSize:F1}");
                Console.WriteLine($"     Средний размер съемочной группы: {director.AvgCrewSize:F1}");
                Console.WriteLine($"     Всего фильмов: {director.MovieCount}");
            }
            Console.WriteLine();
        }

        // 17. Определить карьерный путь "универсалов"
        public static void FindCareerPathsOfVersatilePeople(IReadOnlyList<MovieCredit> movieCredits)
        {
            var versatilePeople = movieCredits
                .SelectMany(movie => movie.Cast.Select(cast => new { cast.Id, cast.Name, Role = "Actor" })
                    .Concat(movie.Crew.Select(crew => new { crew.Id, crew.Name, Role = crew.Department })))
                .GroupBy(person => new { person.Id, person.Name })
                .Where(group => group.Select(g => g.Role).Distinct().Count() > 1) // Те, кто работал в разных ролях
                .Select(group => new
                {
                    Name = group.Key.Name,
                    MainDepartment = group
                        .Where(g => g.Role != "Actor")
                        .GroupBy(g => g.Role)
                        .OrderByDescending(g => g.Count())
                        .FirstOrDefault()?.Key ?? "Actor",
                    RoleCount = group.Select(g => g.Role).Distinct().Count()
                })
                .OrderByDescending(x => x.RoleCount)
                .Take(10)
                .ToList();

            Console.WriteLine("17. КАРЬЕРНЫЕ ПУТИ УНИВЕРСАЛОВ (ТОП-10):");
            foreach (var person in versatilePeople)
            {
                Console.WriteLine($"   {person.Name} - главный департамент: {person.MainDepartment}, различных ролей: {person.RoleCount}");
            }
            Console.WriteLine();
        }

        // 18. Найти пересечение "элитных клубов"
        public static void FindPeopleWhoWorkedWithBothDirectors(IReadOnlyList<MovieCredit> movieCredits, string director1, string director2)
        {
            var director1Movies = movieCredits
                .Where(movie => movie.Crew.Any(crew => crew.Name == director1 && crew.Job?.ToLower() == "director"))
                .SelectMany(movie => movie.Crew.Concat(movie.Cast.Select(c => new CrewMember(c.CreditId, "Cast", c.Gender, c.Id, "Actor", c.Name))))
                .Select(person => person.Id)
                .Distinct()
                .ToList();

            var director2Movies = movieCredits
                .Where(movie => movie.Crew.Any(crew => crew.Name == director2 && crew.Job?.ToLower() == "director"))
                .SelectMany(movie => movie.Crew.Concat(movie.Cast.Select(c => new CrewMember(c.CreditId, "Cast", c.Gender, c.Id, "Actor", c.Name))))
                .Select(person => person.Id)
                .Distinct()
                .ToList();

            var commonPeople = director1Movies
                .Intersect(director2Movies)
                .ToList();

            var peopleNames = movieCredits
                .SelectMany(movie => movie.Crew.Concat(movie.Cast.Select(c => new CrewMember(c.CreditId, "Cast", c.Gender, c.Id, "Actor", c.Name))))
                .Where(person => commonPeople.Contains(person.Id))
                .Select(person => person.Name)
                .Distinct()
                .Take(20)
                .ToList();

            Console.WriteLine($"18. ЛЮДИ, РАБОТАВШИЕ И С '{director1}', И С '{director2}' (первые 20):");
            Console.WriteLine(string.Join(", ", peopleNames));
            Console.WriteLine();
        }

        // 19. Выявить "скрытое влияние" департаментов
        public static void AnalyzeDepartmentInfluence(IReadOnlyList<MovieCredit> movieCredits)
        {
            var departmentInfluence = movieCredits
                .SelectMany(movie => movie.Crew.Select(crew => new
                {
                    Department = crew.Department,
                    CastSize = movie.Cast.Count
                }))
                .Where(x => !string.IsNullOrEmpty(x.Department))
                .GroupBy(x => x.Department)
                .Select(group => new
                {
                    Department = group.Key,
                    AvgCastSize = group.Average(x => x.CastSize),
                    MovieCount = group.Count()
                })
                .OrderByDescending(x => x.AvgCastSize)
                .ToList();

            Console.WriteLine("19. ВЛИЯНИЕ ДЕПАРТАМЕНТОВ НА РАЗМЕР АКТЕРСКОГО СОСТАВА:");
            foreach (var dept in departmentInfluence.Take(10))
            {
                Console.WriteLine($"   {dept.Department}: средний размер актерского состава {dept.AvgCastSize:F1} ({dept.MovieCount} фильмов)");
            }
            Console.WriteLine();
        }

        // 20. Проанализировать "архетипы" персонажей
        public static void AnalyzeCharacterArchetypes(IReadOnlyList<MovieCredit> movieCredits, string actorName)
        {
            var archetypes = movieCredits
                .SelectMany(movie => movie.Cast)
                .Where(cast => cast.Name == actorName && !string.IsNullOrEmpty(cast.Character))
                .Select(cast => new
                {
                    Character = cast.Character,
                    FirstWord = cast.Character.Split(' ').First()
                })
                .GroupBy(x => x.FirstWord)
                .Select(group => new
                {
                    Archetype = group.Key,
                    Count = group.Count(),
                    Characters = group.Select(g => g.Character).Take(3).ToList()
                })
                .OrderByDescending(x => x.Count)
                .Take(10)
                .ToList();

            Console.WriteLine($"20. АРХЕТИПЫ ПЕРСОНАЖЕЙ АКТЕРА '{actorName}':");
            foreach (var archetype in archetypes)
            {
                Console.WriteLine($"   '{archetype.Archetype}': {archetype.Count} ролей");
                Console.WriteLine($"     Примеры: {string.Join(", ", archetype.Characters)}");
            }
            Console.WriteLine();
        }

        // Вспомогательный метод для получения названия фильма по актеру
        private static string GetMovieTitle(IReadOnlyList<MovieCredit> movieCredits, CastMember castMember)
        {
            return movieCredits
                .FirstOrDefault(movie => movie.Cast.Any(c => c.Id == castMember.Id))?.Title ?? "Unknown";
        }
    }
}