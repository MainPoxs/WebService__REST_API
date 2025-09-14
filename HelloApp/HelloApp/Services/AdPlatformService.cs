using HelloApp.Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HelloApp.Services
{
    public class AdPlatformService
    {
        public List<AdPlatform> Platforms { get; set; } = new ();
        
        public void LoadFromText(string text)
        {
            var lines = text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
            var newPlatforms = new List<AdPlatform>();

            foreach (var line in lines)
            {
                var parts = line.Split(':');
                if (parts.Length != 2) continue; // некорректная строка - пропустить
                var name = parts[0].Trim();
                var locationsPart = parts[1];

                var locations = locationsPart.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                             .Select(l => l.Trim())
                                             .ToList();

                newPlatforms.Add(new AdPlatform { Name = name, Locations = locations });
            }

            Platforms = newPlatforms;
        }

        // Поиск рекламных площадок для указанной локации
        public List<string> FindPlatforms(string location)
        {
            if (string.IsNullOrEmpty(location))          
                throw new ArgumentException("Локация не может быть пустой!");

            if (!location.StartsWith("/"))        
                location = string.Concat('/', location);          

            var result = new List<string>();

            foreach (var platform in Platforms)
            {
                // Проверяем, есть ли у площадки локация, которая является предком или равна искомой
                foreach (var loc in platform.Locations)
                {
                    if (location.StartsWith(loc))
                    {
                        result.Add(platform.Name);
                        break; // можно сразу перейти к следующей площадке
                    }
                }
            }
            if (result.Count == 0)
            {               
                return null;
            }

            return result;
        }
    }
}
