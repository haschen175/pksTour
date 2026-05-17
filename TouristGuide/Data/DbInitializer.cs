using TouristGuide.Models;

namespace TouristGuide.Data
{
    /// <summary>
    /// Класс для инициализации БД тестовыми данными
    /// </summary>
    public static class DbInitializer
    {
        public static void Initialize(TouristGuideDbContext context)
        {
            // Если БД уже содержит данные, выходим
            var cities = new City[]
            {
                new City
                {
                    Name = "Москва",
                    Region = "Центральный федеральный округ",
                    Population = 12500000,
                    ShortDescription = "Столица России, культурный и экономический центр страны",
                    FullDescription = "Москва — столица Российской Федерации, крупнейший город России и центр московской агломерации. Это один из самых больших городов мира, расположенный на реке Москва. Город имеет богатую историю и является центром культуры, науки и политики России.",
                    History = "Основана в 1147 году. В XII веке была центром удельного княжества, позже стала центром Московского государства.",
                    CoatOfArmsUrl = "",
                    PhotoUrl = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTjDmSLjzbF0vZ7MCxQoeC5IJwv2Qv0vHueLw&s",
                    CreatedAt = DateTime.Now
                },
                new City
                {
                    Name = "Санкт-Петербург",
                    Region = "Северо-Западный федеральный округ",
                    Population = 5500000,
                    ShortDescription = "Второй по величине город России, культурная столица",
                    FullDescription = "Санкт-Петербург — второй по величине город России и культурная столица страны. Построенный Петром I в начале XVIII века, город является памятником архитектуры и истории мирового значения. Его величественные дворцы, мосты и каналы привлекают миллионы туристов ежегодно.",
                    History = "Основан в 1703 году как новая столица России Петром I. Был столицей Российской империи с 1712 по 1918 год.",
                    CoatOfArmsUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/3/32/Coat_of_Arms_of_Saint_Petersburg.svg/200px-Coat_of_Arms_of_Saint_Petersburg.svg.png",
                    PhotoUrl = "https://cdn2.tu-tu.ru/image/pagetree_node_data/1/946e5a774d39cb5d7d8a5a4afb22834f/",
                    CreatedAt = DateTime.Now
                },
                new City
                {
                    Name = "Казань",
                    Region = "Приволжский федеральный округ",
                    Population = 1300000,
                    ShortDescription = "Город на Волге, многонациональный центр Татарстана",
                    FullDescription = "Казань — столица Республики Татарстан, один из крупнейших городов России. Расположенный на берегу Волги, город известен своей уникальной архитектурой, сочетающей русские и татарские традиции. Казань является центром татарской культуры и науки.",
                    History = "Основана в 1438 году. Была главным городом Казанского ханства, затем присоединена к Московскому государству в 1552 году.",
                    CoatOfArmsUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/0/08/Coat_of_Arms_of_Kazan.svg/200px-Coat_of_Arms_of_Kazan.svg.png",
                    PhotoUrl = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSBZNzDBXFw8Bl4BIaD-GMSB6pkunOao2cIHQ&s",
                    CreatedAt = DateTime.Now
                }
            };

            // Добавляем достопримечательности для Москвы
            var attractions = new Attraction[]
            {
                // Москва
                new Attraction
                {
                    Name = "Красная площадь",
                    Description = "Одна из самых знаменитых площадей России и мира, расположена в центре Москвы. На площади находятся Кремль, Собор Василия Блаженного и другие исторические памятники.",
                    History = "Красная площадь существует с XV века. Название «красная» означает «красивая». На протяжении веков площадь была местом важных исторических событий.",
                    PhotoUrl = "https://www.msk-guide.ru/img/9071/krasnaya-ploshchad-v-moskve-46398big.jpg",
                    WorkingHours = "Круглосуточно",
                    EntryPrice = null,
                    CityId = 1,
                    CreatedAt = DateTime.Now
                },
                new Attraction
                {
                    Name = "Московский Кремль",
                    Description = "Исторический центр Москвы и официальная резиденция президента России. Кремль содержит множество исторических памятников, музеев и администра­тивных зданий.",
                    History = "Построен в конце XV века. За свою историю пережил многие осады и трансформации, став символом России.",
                    PhotoUrl = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQLlPzOoHuVx9iHAZv6aqZ0O7V6l6NW7mPxwg&s",
                    WorkingHours = "09:30 - 17:00",
                    EntryPrice = 700,
                    CityId = 1,
                    CreatedAt = DateTime.Now
                },
                new Attraction
                {
                    Name = "Собор Василия Блаженного",
                    Description = "Исторический храм на Красной площади, одно из самых узнаваемых зданий России. Известен своей необычной архитектурой с разноцветными луковичными куполами.",
                    History = "Построен в 1561 году при Иване Грозном. Первоначально назывался Храмом Покрова Пресвятой Богородицы.",
                    PhotoUrl = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcS5PiUujGWVB4eMOUXSBt6T55o3Zuv0fhLksw&s",
                    WorkingHours = "11:00 - 18:00",
                    EntryPrice = 500,
                    CityId = 1,
                    CreatedAt = DateTime.Now
                },

                // Санкт-Петербург
                new Attraction
                {
                    Name = "Зимний дворец",
                    Description = "Один из крупнейших дворцов в мире, резиденция российских императоров. Сейчас здесь располагается Государственный Эрмитаж.",
                    History = "Построен в 1754-1762 годах как зимняя резиденция Елизаветы Петровны. После революции 1917 года превращен в музей.",
                    PhotoUrl = "https://lh3.googleusercontent.com/gps-cs-s/APNQkAHIptvliAJjZutAWNN9lGsN_Q_qrO3zMO9bVObnW16tQyYxwwEg8o756oRiu1ltg8u_eIUKf2_cUOgtHj8BWcBLf9cmWJNr2rJL0UfKkJ4lRq-DNNuR7-LDrZuYj2O2LUomFmUsAg=s1360-w1360-h1020",
                    WorkingHours = "10:30 - 18:00",
                    EntryPrice = 600,
                    CityId = 2,
                    CreatedAt = DateTime.Now
                },
                new Attraction
                {
                    Name = "Государственный Эрмитаж",
                    Description = "Один из крупнейших музеев мира, содержит огромную коллекцию произведений искусства, включая картины, скульптуры и предметы прикладного искусства.",
                    History = "Основан в 1764 году Екатериной II как личная коллекция произведений искусства. Открыт для публики с 1852 года.",
                    PhotoUrl = "https://lh3.googleusercontent.com/gps-cs-s/APNQkAHYIzK4Dh_Ut20drO5nls0PzA_TA6YNYrGDFY6nWKSALzGZe4bf82XBV3MNSkVYpK-BOzWITMq0dj4pR1kxstWLoAU74rrCaI-e5Z8f3HDaFOiZx8Fs2K9kM8d4_D4j1l_lX2jH=s1360-w1360-h1020",
                    WorkingHours = "10:30 - 18:00",
                    EntryPrice = 1200,
                    CityId = 2,
                    CreatedAt = DateTime.Now
                },
                new Attraction
                {
                    Name = "Исаакиевский собор",
                    Description = "Величественный собор, построенный в стиле неоклассицизма. Его золотой купол видно со многих точек города. Внутри находятся прекрасные мозаики и фрески.",
                    History = "Строительство началось в 1818 году и продолжалось более 40 лет. Является четвёртым по величине соборам мира.",
                    PhotoUrl = "https://ethnomir.ru/upload/medialibrary/bb0/sobor1.jpg",
                    WorkingHours = "10:30 - 18:00",
                    EntryPrice = 450,
                    CityId = 2,
                    CreatedAt = DateTime.Now
                },

                // Казань
                new Attraction
                {
                    Name = "Казанский Кремль",
                    Description = "Крепость, расположенная в центре Казани. Это один из самых значительных памятников истории и архитектуры Татарстана.",
                    History = "Существует с X века. Современные укрепления были построены в XVI веке после завоевания Казани Иваном Грозным.",
                    PhotoUrl = "https://kuda-kazan.ru/uploads/972c66592e784dbd45b7c8200c3c8b49.jpg",
                    WorkingHours = "08:00 - 22:00",
                    EntryPrice = 350,
                    CityId = 3,
                    CreatedAt = DateTime.Now
                },
                new Attraction
                {
                    Name = "Мечеть Кул-Шариф",
                    Description = "Одна из крупнейших мечетей России, расположена внутри Казанского Кремля. Мечеть сочетает современные и традиционные архитектурные элементы.",
                    History = "Построена в 2005 году на месте исторической мечети XVI века, разрушенной при завоевании Казани Иваном Грозным.",
                    PhotoUrl = "https://tur-kazan.ru/storage/mechet-kul-sharif-6.jpg",
                    WorkingHours = "09:00 - 20:00",
                    EntryPrice = null,
                    CityId = 3,
                    CreatedAt = DateTime.Now
                },
                new Attraction
                {
                    Name = "Преображенский монастырь",
                    Description = "Исторический монастырь в Казани, один из памятников русского деревянного зодчества. Представляет собой уникальный пример многоярусной деревянной архитектуры.",
                    History = "Основан в XVI веке. Является объектом культурного наследия.",
                    PhotoUrl = "https://i.novgorod.ru/www/images/07/06/607.jpg",
                    WorkingHours = "10:00 - 17:00",
                    EntryPrice = 150,
                    CityId = 3,
                    CreatedAt = DateTime.Now
                }
            };

            if (context.Cities.Any())
            {
                foreach (var seedCity in cities)
                {
                    var city = context.Cities.FirstOrDefault(existingCity => existingCity.Name == seedCity.Name);

                    if (city == null)
                    {
                        continue;
                    }

                    city.PhotoUrl = seedCity.PhotoUrl;
                    city.CoatOfArmsUrl = seedCity.CoatOfArmsUrl;
                }

                foreach (var seedAttraction in attractions)
                {
                    var attraction = context.Attractions.FirstOrDefault(existingAttraction => existingAttraction.Name == seedAttraction.Name);

                    if (attraction == null)
                    {
                        continue;
                    }

                    attraction.PhotoUrl = seedAttraction.PhotoUrl;
                }

                context.SaveChanges();
                return;
            }

            context.Cities.AddRange(cities);
            context.SaveChanges();

            context.Attractions.AddRange(attractions);
            context.SaveChanges();
        }
    }
}
