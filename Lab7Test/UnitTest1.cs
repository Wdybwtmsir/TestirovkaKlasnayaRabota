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
            IWebElement search1 = webDriver.FindElement(By.XPath("/html/body/div[1]/div[2]/div/div/div[2]/div[2]/div/div[2]/div[1]/div[1]/div/label/span"));
            search.SendKeys("1");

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
