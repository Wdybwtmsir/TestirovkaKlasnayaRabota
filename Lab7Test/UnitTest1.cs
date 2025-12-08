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
            IWebElement busbutton = webDriver.FindElement(By.XPath("/html/body/div[1]/div[2]/div/div/div[2]/div[1]/button[4]"));
            busbutton.Click();
            IWebElement moskowbut = webDriver.FindElement(By.XPath("/html/body/div[1]/div[2]/div/div/div[2]/div[2]/div/div[1]/div[1]/div[2]/button[1]"));
            moskowbut.Click();
            IWebElement piterbut = webDriver.FindElement(By.XPath("/html/body/div[1]/div[2]/div/div/div[2]/div[2]/div/div[1]/div[2]/div[2]/button[1]"));
            piterbut.Click();
            IWebElement segodnyabut = webDriver.FindElement(By.XPath("/html/body/div[1]/div[2]/div/div/div[2]/div[2]/div/div[2]/div[1]/div[2]/button[1]"));
            segodnyabut.Click();
            IWebElement findbus = webDriver.FindElement(By.XPath("/html/body/div[1]/div[2]/div/div/div[2]/div[2]/div/div[2]/div[3]/button"));
            findbus.Click();


            moskowbut.Click();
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
