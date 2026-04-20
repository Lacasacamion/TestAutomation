using FluentAssertions;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System.Diagnostics;
namespace TestAutomation.Tests.Inicio
{
    [TestFixture]
    public class TestBasico
    {
#pragma warning disable NUnit1032
        ChromeDriver driver;
        [SetUp]
        public void Setup()
        {
            // Este método se ejecutará antes de cada prueba, puedes usarlo para configurar el entorno de prueba si es necesario.
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize(); // sentencia para maximizar navegador
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(3); // para establecer un tiempo de espera implícito para encontrar elementos
            driver.Url = "https://curso.testautomation.es"; //para navegar a la pj web que vamos a testear
        }
        [TearDown]
        public void TearDown()
        {
            // Este método se ejecutará después de cada prueba, puedes usarlo para limpiar el entorno de prueba si es necesario.
            driver.Quit(); // para cerrar el navegador y liberar los recursos
        }
        [Test]
        public void TestBasicWebPage()
        {
            var normalLoadWeb = driver.FindElement(By.Id("NormalWeb"));// para ubicar por id el elemento de la pagina
            normalLoadWeb.Click();// para hacer click en el elemento.
            var titulo = driver.FindElement(By.CssSelector("h1"));//para obtener el elemento que tine el tag h1
            titulo.Text.Should().Be("Normal load website"); //para obtener el valor texto.
        }
        [Test]
        public void TestSlowLoadWebPage()
        { 
            var sloLoadWeb = driver.FindElement(By.Id("SlowLoadWeb"));// para ubicar por id el elemento de la pagina
            sloLoadWeb.Click();
            var titulo = driver.FindElement(By.Id("title"));
            titulo.Text.Should().Be("Slow load website");
        }
        [Test]
        public void TestSlowLoadTextWebPage()
        {
            var slowLoadTextWeb = driver.FindElement(By.Id("SlowSpeedTextWeb"));// para ubicar por id el elemento de la pagina
            slowLoadTextWeb.Click();
            var titulo = driver.FindElement(By.Id("title"));
            WaitForCondition(() => IsTextElement(titulo, "Slow load website"));// es una expresion lambda.
        }
        private bool IsTextElement(IWebElement element, string expectedText)
        {
            return element.Text.Equals(expectedText); //
        }
        private void WaitForCondition(Func<bool> condition, int msTimeout = 4000)
        {
            // este codigo es muy util para controlar l
            var stopWatch = new Stopwatch(); // definimos una variable de tipo Stopwatch
            stopWatch.Start(); //iniciamos la variable.
            Exception? ex;
            do
            {
                try
                {
                    ex = null;
                    if (condition())
                    {
                        return;
                    }
                }
                catch (Exception e)
                {
                    ex = e;
                }
            } while (stopWatch.ElapsedMilliseconds < msTimeout);
            stopWatch.Stop();
            if (ex != null)
            {
                throw new TimeoutException("Error executing the condition", ex);
            }
            throw new TimeoutException("Error the condition was false", ex);// si la condicion es fase siempre
        }
    }
}