using System.Globalization;
using EduShopSeleniumTest.Helpers;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace EduShopSeleniumTest.POM
{
    public class BasePage
    {
        protected readonly IWebDriver Driver;
        protected readonly WebDriverWait Wait;

        public BasePage(IWebDriver driver)
        {
            Driver = driver;
            Wait = new WebDriverWait(
                driver,
                TimeSpan.FromSeconds(GlobalConstants.DefaultTimeoutSeconds)
            );
            Wait.IgnoreExceptionTypes(
                typeof(NoSuchElementException),
                typeof(StaleElementReferenceException),
                typeof(ElementClickInterceptedException)
            );
        }

        // SEL-R5: Explicit wait everywhere instead of Thread.Sleep
        protected IWebElement WaitAndFindElement(By locator)
        {
            return Wait.Until(d =>
            {
                var el = d.FindElement(locator);
                return el.Displayed ? el : null;
            })!;
        }

        protected IReadOnlyCollection<IWebElement> FindElementsSafe(By locator)
        {
            return Driver.FindElements(locator);
        }

        protected bool IsElementVisible(By locator, int timeoutSeconds = 2)
        {
            var shortWait = new WebDriverWait(Driver, TimeSpan.FromSeconds(timeoutSeconds));
            shortWait.IgnoreExceptionTypes(
                typeof(NoSuchElementException),
                typeof(StaleElementReferenceException)
            );
            try
            {
                return shortWait.Until(d =>
                {
                    var els = d.FindElements(locator);
                    return els.Any(e => e.Displayed);
                });
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        protected void WaitUntilInvisible(By locator)
        {
            Wait.Until(d =>
            {
                var els = d.FindElements(locator);
                return els.Count == 0 || els.All(e => !e.Displayed);
            });
        }

        protected void ClickElement(By locator)
        {
            Wait.Until(d =>
            {
                var el = d.FindElement(locator);
                if (!el.Displayed || !el.Enabled)
                {
                    return false;
                }

                ((IJavaScriptExecutor)d).ExecuteScript(
                    "arguments[0].scrollIntoView({block:'center', inline:'nearest', behavior:'instant'});",
                    el
                );
                el.Click();
                return true;
            });
        }

        protected void TypeText(By locator, string text)
        {
            Wait.Until(d =>
            {
                var el = d.FindElement(locator);
                if (!el.Displayed || !el.Enabled)
                {
                    return false;
                }

                el.Clear();
                if (!string.IsNullOrEmpty(el.GetAttribute("value")))
                {
                    el.SendKeys(Keys.Control + "a");
                    el.SendKeys(Keys.Delete);
                }

                if (!string.IsNullOrEmpty(text))
                {
                    el.SendKeys(text);
                }
                else
                {
                    // Trigger Angular input/blur validation when clearing a field
                    el.SendKeys("a");
                    el.SendKeys(Keys.Backspace);
                }

                return true;
            });
        }

        protected void SelectByText(By locator, string text)
        {
            Wait.Until(d =>
            {
                var el = d.FindElement(locator);
                if (!el.Displayed || !el.Enabled)
                {
                    return false;
                }

                var select = new SelectElement(el);
                if (
                    select.Options.All(o =>
                        !o.Text.Trim().Equals(text, StringComparison.OrdinalIgnoreCase)
                        && !o.Text.Trim().StartsWith(text, StringComparison.OrdinalIgnoreCase)
                    )
                )
                {
                    return false;
                }

                var match = select.Options.First(o =>
                    o.Text.Trim().Equals(text, StringComparison.OrdinalIgnoreCase)
                    || o.Text.Trim().StartsWith($"{text} (", StringComparison.OrdinalIgnoreCase)
                    || o.Text.Trim().Contains(text, StringComparison.OrdinalIgnoreCase)
                );
                select.SelectByText(match.Text);
                return true;
            });
        }

        protected void SelectByValue(By locator, string value)
        {
            Wait.Until(d =>
            {
                var el = d.FindElement(locator);
                if (!el.Displayed || !el.Enabled)
                {
                    return false;
                }

                var select = new SelectElement(el);
                if (select.Options.All(o => o.GetAttribute("value") != value))
                {
                    return false;
                }

                select.SelectByValue(value);
                return true;
            });
        }

        public bool WaitForUrlContains(string fragment)
        {
            try
            {
                return Wait.Until(d =>
                    d.Url.Contains(fragment, StringComparison.OrdinalIgnoreCase)
                );
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        public bool WaitForUrlNotContains(string fragment)
        {
            try
            {
                return Wait.Until(d =>
                    !d.Url.Contains(fragment, StringComparison.OrdinalIgnoreCase)
                );
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        protected static decimal ParsePrice(string rawText)
        {
            string cleaned = new string(rawText.Where(c => char.IsDigit(c) || c == '.').ToArray());
            return decimal.Parse(cleaned, CultureInfo.InvariantCulture);
        }
    }
}
