# QuickBuy Online Store

QuickBuy is a web storefront and admin panel. Customers create accounts, browse products, manage a cart, place orders in PKR, and view order history. Administrators manage the catalog, order statuses, and customer accounts.
## 🖥️ Application Preview

![BakarCipher EvidenceVault Application Preview](./application-preview.png)

### Preserve. Protect. Prove.

BakarCipher EvidenceVault is a security-focused digital evidence management platform designed for digital forensic investigators, cybersecurity professionals, and incident response teams.

The platform focuses on secure evidence preservation, cryptographic integrity verification, chain-of-custody tracking, and accountable evidence management through a professional interface.

**Digital Forensics | Evidence Integrity | Chain of Custody**

---
## User roles and features

| Role | Entry point | Features |
| --- | --- | --- |
| Customer | `Login.aspx` or `Register.aspx` | Register, sign in, view dashboard totals, browse products, change cart quantities, place orders, and view order history. Checkout records a pending order and deducts stock on successful completion. |
| Administrator | `Admin/AdminLogin.aspx` | View store totals, add and edit products, delete products where allowed by database constraints, update order statuses, lock or unlock customer accounts, and review recent login attempts. |

## Tech stack and architecture

- **Web app:** C# and ASP.NET Web Forms targeting .NET Framework 4.5. The UI uses ASPX server controls, HTML, and `Styles/Site.css`.
- **Hosting:** Windows, .NET Framework, and IIS Express for local development. IIS Express compiles the ASPX pages and their `CodeFile` classes on demand.
- **Data:** SQL Server via ADO.NET (`System.Data.SqlClient`). Page code-behind contains business logic and SQL queries. `App_Code/DBHelper.cs` reads the connection string and provides database and password helpers.
- **Authentication:** Customer and administrator sign-ins use separate database tables and ASP.NET session keys. New accounts use PBKDF2-HMAC-SHA256 with 600,000 iterations and a unique random salt. Successful legacy sign-ins upgrade the stored verifier in place. Customer sign-in records attempts and temporarily limits repeated failures.
- **Schema:** `Database/CreateDatabase.sql` defines users, admins, products, carts, orders, their line items, and login attempts. It also includes sample products.

## Local setup

1. On Windows, use IIS Express with the .NET Framework 4.x CLR and a local SQL Server instance.
2. In a local SQL Server or SQL Server Express instance, create an empty database named `Test`. If you choose a different name, update the script's `USE` statement and the connection string's `Initial Catalog` to match.
3. Run `Database/CreateDatabase.sql` against the fresh database to create the schema and load sample products. For an existing QuickBuy database, keep its data and skip the setup script. The existing password columns can store the new verifier format.
4. In `Web.config`, set the `MyDB` connection string to your local instance and database. With Windows authentication, grant the identity running IIS Express access to the database and only the permissions needed for the application's data operations. An example using a local SQL Server Express instance is:

   ```text
   Data Source=.\SQLEXPRESS;Initial Catalog=Test;Integrated Security=True;
   ```

5. From the project root in PowerShell, run `& "$env:ProgramFiles\IIS Express\iisexpress.exe" "/path:$PWD" /port:44745 /clr:v4.0`. Open `http://localhost:44745/Default.aspx` for customer sign-in or `http://localhost:44745/Admin/AdminLogin.aspx` for administrator sign-in.

## Demo accounts

- **Customer:** Open `Register.aspx` and register with a disposable email and a unique password. Registration requires at least eight characters with uppercase and lowercase letters, a digit, and a supported special character.
- **Administrator:** Run `& .\Database\New-LocalAdmin.ps1 -Name 'Demo Admin' -Email 'admin@example.test'` in Windows PowerShell. Pass `-Server` and `-Database` if your local settings differ. The script prompts privately for a password and inserts only its salted verifier. Disable or remove any old seeded admin account before using an existing database.

## Testing

Use a disposable database for these manual smoke tests. The standalone `test_hash.cs` checks password verification, wrong-password rejection, and unique salts. Compile it with `App_Code/DBHelper.cs` and `App_Code/PasswordStorage.cs`, referencing `System.Data.dll` and `System.Configuration.dll`.

1. Register a customer, sign in, and sign out. Confirm that a signed-out browser is redirected from protected customer pages.
2. Add an in-stock product, change or remove a cart item, and place an order. Check the order history, stock quantity, and cleared cart.
3. In a separate browser session, sign in as an administrator. Create or edit a demo product, update an order's status, and verify that locking and unlocking a demo customer affects sign-in.

## Limitations

- .NET Framework 4.5 is a legacy target. Treat QuickBuy as a local demo. Legacy accounts retain their old verifier until their next successful sign-in. Reset passwords for inactive accounts if migrating an existing deployment.
- Checkout records an order in SQL Server. Payment processing and shipping integrations are outside the implemented flow.
- Checkout writes the order, line items, stock changes, and cart cleanup without a single database transaction. A partial failure can leave inconsistent data.

## Developer

**Crafted by BakarCipher**  
[LinkedIn](https://www.linkedin.com/in/bakarcipher/)
