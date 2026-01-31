using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.Threading;

namespace JomashopAutomation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ChromeOptions options = new ChromeOptions();
            options.AddArgument("--start-maximized");
            options.AddArgument("--disable-blink-features=AutomationControlled");
            options.AddExcludedArgument("enable-automation");

            IWebDriver driver = new ChromeDriver(options);
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));

            // Danh sách orders mẫu
            var orders = new List<(string SKU, int Quantity)>
            {
                ( "TIST0914204705701", 1),
                ("TISTT1214204705102", 1),
                ( "TIST0639073603800", 1),
                ( "OM42410372001001", 3),
                ( "OM42410402001001", 1),
                ("TIST0914204705701", 1)
            };


            try
            {
                driver.Navigate().GoToUrl("https://www.jomashop.com/");
                Console.WriteLine("🧭 Đã vào trang chủ Jomashop.");

                // 1️⃣ Đóng popup newsletter nếu có
                try
                {
                    WebDriverWait popupWait = new WebDriverWait(driver, TimeSpan.FromSeconds(6));
                    var popupClose = popupWait.Until(d =>
                        d.FindElement(By.CssSelector(".ltkpopup-close.ltkpopup-close-button"))
                    );

                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", popupClose);
                    popupWait.Until(d =>
                    {
                        try
                        {
                            return !d.FindElement(By.Id("ltkpopup-wrapper")).Displayed;
                        }
                        catch { return true; }
                    });
                    Console.WriteLine("✔ Popup đã đóng.");
                }
                catch { Console.WriteLine("⏩ Không có popup."); }

                // 2️⃣ Click Sign In
                var loginTrigger = wait.Until(d =>
                    d.FindElement(By.XPath("//span[contains(@class, 'rhs-text') and contains(text(), 'Sign in')]"))
                );
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", loginTrigger);
                Console.WriteLine("🧩 Đã click Sign In.");

                // 3️⃣ Nhập email + Click Continue lần 1
                var emailInput = wait.Until(d => d.FindElement(By.Id("email_address")));
                emailInput.Clear();
                emailInput.SendKeys("bvtsk1901@gmail.com");
                Console.WriteLine("📧 Đã nhập email.");

                var continueButton1 = wait.Until(d =>
                    d.FindElement(By.XPath("//button[contains(text(), 'Continue')]"))
                );
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", continueButton1);
                Console.WriteLine("➡️ Đã click Continue lần 1.");

                // 4️⃣ Chờ CAPTCHA xác nhận (~30s)
                Console.WriteLine("⏳ Vui lòng giải CAPTCHA trong 30 giây...");
                Thread.Sleep(30000);
                Console.WriteLine("✅ Tiếp tục script sau khi CAPTCHA đã được xác nhận.");

                // 5️⃣ Click Continue lần 2 nếu cần
                try
                {
                    var continueButton2 = driver.FindElement(By.XPath("//button[contains(text(), 'Continue')]"));
                    if (continueButton2.Displayed)
                    {
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", continueButton2);
                        Console.WriteLine("➡️ Đã click Continue lần 2.");
                        wait.Until(d => d.FindElement(By.Name("password")).Displayed);
                    }
                }
                catch { /* Không có nút Continue lần 2 */ }

                // 6️⃣ Nhập mật khẩu
                var passwordInput = wait.Until(d => d.FindElement(By.Name("password")));
                passwordInput.SendKeys("Thicuclqd123@");
                Console.WriteLine("🔑 Đã nhập mật khẩu.");

                // 7️⃣ Click Sign In lần 1
                var signInButton = wait.Until(d =>
                    d.FindElement(By.XPath("//button[@type='submit' and contains(text(), 'Sign In')]"))
                );
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", signInButton);
                Console.WriteLine("🚀 Đã nhấn Sign In lần 1.");

                // 8️⃣ Đợi thêm 15 giây trước Sign In lần 2
                Console.WriteLine("⏳ Đợi 15 giây trước khi click Sign In lần 2...");
                Thread.Sleep(15000);

                // 9️⃣ Click Sign In lần 2
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", signInButton);
                Console.WriteLine("🚀 Đã nhấn Sign In lần 2.");

                // Chờ login hoàn tất
                wait.Until(d => d.Url.Contains("account"));
                Console.WriteLine("🎉 Login thành công (nếu mật khẩu đúng).");
                foreach (var order in orders)
                {
                    try
                    {
                        Console.WriteLine($"\n🔍 Đang xử lý SKU: {order.SKU}");

                        // ---------------------------------------------------------
                        // 1) TÌM VÀ XÓA SẠCH Ô SEARCH
                        // ---------------------------------------------------------
                        var searchBox = wait.Until(d =>
                        {
                            var el = d.FindElement(By.CssSelector("input.search-field-input"));
                            return (el.Displayed && el.Enabled) ? el : null;
                        });

                        searchBox.Click();
                        Thread.Sleep(150);

                        // Xóa sạch dữ liệu cũ
                        searchBox.SendKeys(Keys.Control + "a");
                        searchBox.SendKeys(Keys.Delete);
                        Thread.Sleep(200);

                        // Kiểm tra giá trị thật sự đã rỗng chưa
                        wait.Until(_ => searchBox.GetAttribute("value") == "");

                        // Đảm bảo React update focus
                        searchBox.Click();
                        Thread.Sleep(150);

                        // ---------------------------------------------------------
                        // 2) NHẬP SKU MỚI + ENTER
                        // ---------------------------------------------------------
                        searchBox.SendKeys(order.SKU);
                        Thread.Sleep(300);
                        searchBox.SendKeys(Keys.Enter);
                        Console.WriteLine("⏳ Đang tìm sản phẩm...");

                        // ---------------------------------------------------------
                        // 3) CHỜ SẢN PHẨM HIỂN THỊ
                        // ---------------------------------------------------------
                        wait.Until(d =>
                        {
                            try
                            {
                                var productName = d.FindElement(By.CssSelector("h2.productName a"));
                                return productName.Displayed;
                            }
                            catch { return false; }
                        });

                        // ---------------------------------------------------------
                        // 4) CLICK SẢN PHẨM ĐẦU TIÊN
                        // ---------------------------------------------------------
                        var firstProduct = driver.FindElement(By.XPath("(//h2[contains(@class,'productName')]//a)[1]"));
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", firstProduct);
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", firstProduct);

                        // ---------------------------------------------------------
                        // 5) CLICK "ADD TO BAG"
                        // ---------------------------------------------------------
                        var addToBagButton = wait.Until(d =>
                        {
                            var el = d.FindElement(By.CssSelector("button.add-to-cart-btn"));
                            return (el.Displayed && el.Enabled) ? el : null;
                        });
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", addToBagButton);
                        Console.WriteLine("🛒 Đã nhấn Add to Bag.");

                        Thread.Sleep(2000); // chờ popup load

                        // ---------------------------------------------------------
                        // KIỂM TRA NẾU XUẤT HIỆN NÚT "Continue Adding to Cart"
                        // ---------------------------------------------------------
                        try
                        {
                            var continueBtn = wait.Until(d =>
                            {
                                try
                                {
                                    var btn = d.FindElement(By.XPath("//button[contains(@class,'btn') and contains(@class,'primary') and contains(text(),'Continue Adding to Cart')]"));
                                    return (btn.Displayed && btn.Enabled) ? btn : null;
                                }
                                catch { return null; }
                            });

                            if (continueBtn != null)
                            {
                                Console.WriteLine("ℹ️ Phát hiện popup 'Continue Adding to Cart' → đang click...");
                                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", continueBtn);
                                Thread.Sleep(1200); // chờ popup biến mất
                            }
                        }
                        catch
                        {
                            // Không có popup này thì bỏ qua
                        }

                        // ---------------------------------------------------------
                        // 6) CHỈNH SỐ LƯỢNG THEO order.Quantity
                        // ---------------------------------------------------------
                        try
                        {
                            var qtyInput = wait.Until(d =>
                                d.FindElement(By.CssSelector(".cart-item-qty input.quantity-input"))
                            );

                            ((IJavaScriptExecutor)driver).ExecuteScript(@"
                arguments[0].value = arguments[1];
                arguments[0].dispatchEvent(new Event('input', { bubbles: true }));
            ", qtyInput, order.Quantity);

                            Console.WriteLine($"🔢 Đã cập nhật số lượng: {order.Quantity}");
                            Thread.Sleep(500);
                        }
                        catch
                        {
                            Console.WriteLine("⚠️ Không chỉnh được quantity.");
                        }

                        // ---------------------------------------------------------
                        // 7) ĐÓNG POPUP GIỎ HÀNG
                        // ---------------------------------------------------------
                        try
                        {
                            var closeBtn = wait.Until(d =>
                                d.FindElement(By.CssSelector("button.btn-close"))
                            );

                            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", closeBtn);
                            Console.WriteLine("❌ Đã tắt popup giỏ hàng.");

                            // Chờ popup biến mất thật sự
                            Thread.Sleep(1500);
                        }
                        catch
                        {
                            Console.WriteLine("⚠️ Không tìm thấy nút Close.");
                        }

                        Console.WriteLine($"✅ Hoàn thành SKU {order.SKU}");
                    }

                    catch (Exception ex)
                    {
                        Console.WriteLine($"⚠️ Lỗi khi xử lý SKU {order.SKU}: {ex.Message}");
                        continue;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("⚠️ Lỗi: " + ex.Message);
            }
            finally
            {
                Console.WriteLine("Nhấn phím bất kỳ để thoát...");
                Console.ReadKey();
                driver.Quit();
            }
        }
    }
}
