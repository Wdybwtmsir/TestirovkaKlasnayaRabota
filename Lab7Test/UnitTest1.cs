using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using NUnit.Framework;
namespace Lab7Test
{
    [TestFixture]
    public class Tests
    {
        [TestCase]
        public void HotelTest()
        {
            ChromeOptions options = new ChromeOptions();
            options.AddArguments("--disable-infobars");
            IWebDriver webDriver = new ChromeDriver();
            webDriver.Url = "https://www.tutu.ru/";
            IWebElement button = webDriver.FindElement(By.XPath("/html/body/div[1]/div[2]/div/div/div[2]/div[1]/button[1]"));
            button.Click();
            IWebElement search = webDriver.FindElement(By.XPath("/html/body/div[1]/div[2]/div/div/div[2]/div[2]/div/div[1]/div/div[1]/div/label/input"));
            search.SendKeys("Москва");
            IWebElement moskvaclick = webDriver.FindElement(By.XPath("/html/body/iframe[2]"));
            moskvaclick.Click();
            IWebElement data = webDriver.FindElement(By.XPath("/html/body/div[1]/div[2]/div/div/div[2]/div[2]/div/div[2]/div[1]/div[1]/div/label/input"));
            data.Click();
            IWebElement data1 = webDriver.FindElement(By.XPath("/html/body/div[5]/div/div/div/div/div/div/div[1]/div/div/div[2]/div[1]/div[3]/div[1]/div[3]/span"));
            data1.Click();
            IWebElement data2 = webDriver.FindElement(By.XPath("/html/body/div[5]/div/div/div/div/div/div/div[1]/div/div/div[2]/div[2]/div[3]/div[1]/div[5]/span"));
            data2.Click();
            //webDriver.Close();
            //webDriver.Quit();
        }
        //[TestCase]
        //public void test2()
        //{
        //    ChromeOptions options = new ChromeOptions();
        //    options.AddArguments("--disable-infobars");
        //    IWebDriver webDriver = new ChromeDriver();
        //    webDriver.Url = "https://www.tutu.ru/";
        //    IWebElement button = webDriver.FindElement(By.XPath("//*[@id=\"header\"]/div/ul/li[2]/div/span/a"));
        //    button.Click();
        //    webDriver.Close();
        //    webDriver.Quit();
        //}
        //[TestCase]
        //public void test3()
        //{
        //    ChromeOptions options = new ChromeOptions();
        //    options.AddArguments("--disable-infobars");
        //    IWebDriver webDriver = new ChromeDriver();
        //    webDriver.Url = "https://www.tutu.ru/";
        //    IWebElement button = webDriver.FindElement(By.XPath("//*[@id=\"header\"]/div/ul/li[2]/div/span/a"));
        //    button.Click();
        //    webDriver.Close();
        //    webDriver.Quit();
        //}
        //[TestCase]
        //public void test4()
        //{
        //    ChromeOptions options = new ChromeOptions();
        //    options.AddArguments("--disable-infobars");
        //    IWebDriver webDriver = new ChromeDriver();
        //    webDriver.Url = "https://www.tutu.ru/";
        //    IWebElement button = webDriver.FindElement(By.XPath("//*[@id=\"header\"]/div/ul/li[2]/div/span/a"));
        //    button.Click();
        //    webDriver.Close();
        //    webDriver.Quit();
        //}
        //[TestCase]
        //public void test5()
        //{
        //    ChromeOptions options = new ChromeOptions();
        //    options.AddArguments("--disable-infobars");
        //    IWebDriver webDriver = new ChromeDriver();
        //    webDriver.Url = "https://www.tutu.ru/";
        //    IWebElement button = webDriver.FindElement(By.XPath("//*[@id=\"header\"]/div/ul/li[2]/div/span/a"));
        //    button.Click();
        //    webDriver.Close();
        //    webDriver.Quit();
        //}
    }
}
