using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace PruebasUIWebb
{
    public class GoogleSearchTest
    {
        private IWebDriver driver;

        public GoogleSearchTest()
        {
            driver = new ChromeDriver();
        }

        [TestMethod]
        public void SearchInGoogle()
        {
            driver.Navigate().GoToUrl("https://www.google.com");

            var searchBox = driver.FindElement(By.Name("q"));

            searchBox.SendKeys("OpenIA");

            searchBox.Submit();

            System.Threading.Thread.Sleep(2000);

            Assert.IsTrue(driver.Title.Contains("OpenIA"), "El titulo no contiene 'OpenIA'");
        }

        public void Dispose()
        {
            driver.Quit();
        }
    }
}
