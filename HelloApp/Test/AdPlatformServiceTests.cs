using HelloApp.Services;

namespace Test
{
    [TestClass]
    public sealed class AdPlatformServiceTests
    {
        private AdPlatformService adPlatformService;

        [TestInitialize]
        public void Setup()
        {
            adPlatformService = new AdPlatformService();
        }

        //Проверяет, что метод правильно парсит входной текст и
        //подтверждает, что разделение строк и обработка данных работают корректно.
        
        [TestMethod]
        public void LoadFromText_ParseDataCorrectly()
        {
            // arrange
            string data = "Platform1: /ru\nPlatform2: /ru/svrd/revda,/ru/svrd/pervik";

            // act
            adPlatformService.LoadFromText(data);

            // assert
            //подтверждает, что в списке 2 элемента
            Assert.AreEqual(2, adPlatformService.Platforms.Count);

            //проверяет, что у второй платформы (по индексу 1) название равно "Platform2"
            Assert.AreEqual("Platform2", adPlatformService.Platforms[1].Name);

            //проверяет наличие пути
            CollectionAssert.Contains(adPlatformService.Platforms[1].Locations, "/ru/svrd/revda");
            CollectionAssert.Contains(adPlatformService.Platforms[1].Locations, "/ru/svrd/pervik");
        }

        [TestMethod]
        public void FindPlatforms_ReturnPlatforms_WhenLocationMatches()
        {
            // arrange (подготовка)          
            string data = "Platform1: /ru\nPlatform2: /ru/svrd/revda\nPlatform3: /ru/svrd ";
            adPlatformService.LoadFromText(data);

            // act (действие)
            var result = adPlatformService.FindPlatforms("/ru/svrd ");

            // assert (проверка)
            Assert.IsNotNull(result); //проверка, что не Null

            //проверяет, что список содержит нужную локацию
            CollectionAssert.Contains(result, "Platform1"); 
        }

        [TestMethod]
        public void FindPlatforms_ReturnNull_WhenNoMatchingLocation()
        {
            // arrange
            string data = "Platform1: /ru\nPlatform2: /ru/svrd/revda\nPlatform3: /ru/svrd ";
            adPlatformService.LoadFromText(data);

            // act
            var result = adPlatformService.FindPlatforms("Gjdjh");

            // assert
            Assert.IsNull(result); //проверяет что возвращает Null
        }
    }
}
