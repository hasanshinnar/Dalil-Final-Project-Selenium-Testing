# EduShop Selenium UI Automation Suite

## Execution Summary

- **Total Tests Run:** 25
- **Passed:** 24
- **Failed:** 1 (`SEL06_ChangeQuantityDataDriven` above-stock case `5` — failed due to a real EduShop defect)
- **Stability:** Verified across 2 consecutive full runs with identical results (24 passed, 1 failed)
- **Bugs Found:** `BUG-01` (`SEL-06` — Cart page allows increasing item quantity above available product stock because `PUT /api/Cart/items/{cartItemId}` and the Cart `+` button do not enforce product stock limits)
- **Report:** [reports/ExtentReport.html](reports/ExtentReport.html) (includes step logs and failure screenshot in [reports/Screenshots](reports/Screenshots))

---

## How to Run (5 Steps)

1. Start the EduShop application locally (`http://localhost:4200`, API `http://localhost:5000`, PostgreSQL `localhost:5433`) using `docker compose up --build`.
2. Ensure **.NET 8 SDK** and **Google Chrome** are installed.
3. Open a terminal in the solution folder `EduShopSeleniumTest`.
4. Run the full suite with one command:
   ```bash
   dotnet test
   ```
5. Open `reports/ExtentReport.html` in a browser to inspect test step logs and failure screenshots.

---

## Automated Scenarios (`SEL-01` – `SEL-13`)

| ID | Module | Test Method | Type | Result |
| --- | --- | --- | --- | --- |
| `SEL-01` | Account | `SEL01_LoginDataDriven` (5 Excel rows) | Data-driven (`EduShopTestData.xlsx`) | 5/5 Passed |
| `SEL-02` | Account | `SEL02_RegisterAndLogin` | Positive | Passed |
| `SEL-03` | Products | `SEL03_SearchByKeyword` (4 Excel rows) | Data-driven (`EduShopTestData.xlsx`) | 4/4 Passed |
| `SEL-04` | Products | `SEL04_FilterByCategory` (DB verified) | Positive | Passed |
| `SEL-05` | Cart | `SEL05_AddProductToCart` | Positive | Passed |
| `SEL-06` | Cart | `SEL06_ChangeQuantityDataDriven` (5 Excel rows) | Data-driven (`EduShopTestData.xlsx`) | 4/5 Passed, 1 Failed (`BUG-01`) |
| `SEL-07` | Wishlist | `SEL07_AddProductToWishlist` | Positive | Passed |
| `SEL-08` | Checkout | `SEL08_PlaceOrderEndToEnd` | End-to-end | Passed |
| `SEL-09` | Checkout | `SEL09_CheckoutValidationDataDriven` (2 Excel rows) | Data-driven (`EduShopTestData.xlsx`) | 2/2 Passed |
| `SEL-10` | Reviews | `SEL10_SubmitAndValidateReview` | Positive + Negative | Passed |
| `SEL-11` | Admin | `SEL11_AdminCreateProductCustomerFindsIt` | End-to-end | Passed |
| `SEL-12` | Admin | `SEL12_AdminUpdateOrderStatusCustomerSeesIt` | End-to-end | Passed |
| `SEL-13` | Security | `SEL13_CustomerCannotAccessAdmin` | Negative | Passed |

---

## Project Structure

- `EduShopSeleniumTest/Data/` — Strongly typed model objects (`UserRegistrationData`, `CheckoutData`, `ProductData`, `ReviewData`)
- `EduShopSeleniumTest/TestData/EduShopTestData.xlsx` — Excel workbook with sheets `SEL-01`, `SEL-03`, `SEL-06`, `SEL-09`
- `EduShopSeleniumTest/Helpers/` — `BaseTest`, `GlobalConstants`, `ExcelHelper`, `ExtentReportHelper`, `DatabaseHelper`, `ApiHelper`
- `EduShopSeleniumTest/POM/` — Page Objects (`BasePage`, `NavBar`, `LoginPage`, `RegisterPage`, `HomePage`, `ProductListPage`, `ProductDetailsPage`, `CartPage`, `WishlistPage`, `CheckoutPage`, `OrdersPage`, `AdminDashboardPage`, `AdminProductsPage`, `AdminOrdersPage`)
- `EduShopSeleniumTest/AssistantMethods/` — Reusable workflows (`AccountAssistant`, `ShoppingAssistant`, `AdminAssistant`)
- `EduShopSeleniumTest/TestMethods/` — MSTest test classes (`AccountTests`, `ProductTests`, `CartTests`, `WishlistTests`, `CheckoutTests`, `ReviewTests`, `AdminTests`, `SecurityTests`)
- `reports/` — `ExtentReport.html` and failure screenshots

---

Developed as part of a course for [Dalil Information Technology](https://www.linkedin.com/company/dalil-information-technology-jo).

<img width="1128" height="191" alt="image" src="https://github.com/user-attachments/assets/0e1b05a0-3036-422a-9669-48575e4fb930" />
