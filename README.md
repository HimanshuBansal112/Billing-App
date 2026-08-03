# Billing-App

A robust C# Windows Forms desktop application designed for retail billing, customer management, inventory control, and GST-compliant invoice generation with MS Word export support.

---

## Key Features

- **GST Invoice Generation**: Automated calculations for tax structures (CGST, SGST, IGST), customizable discount rates, page totals, round-off adjustments, and gross billing amounts.
- **Customer Master Directory**: Enter, modify, and lookup customer records (GSTIN, Address, State, State Code).
- **Item Master Registry**: Organize items into different list numbers, manage unit rates, default weights, and item identification codes.
- **Word Document Export**: Generate formatted `.doc` invoices and slips automatically using the `Spire.Doc` API, complete with professional tables, custom margins, and dynamic styling.
- **Automated Database Setup**: Automatic initialization of local SQL Express databases and schema tables on first run.
- **Multi-Page Support**: Invoices can span multiple pages with automatic carry-forward totals and page-wise breakdowns.

---

## Tech Stack & Dependencies

- **Framework**: .NET Framework / C# Windows Forms
- **Database**: Microsoft SQL Server (target connection is local `.\sqlexpress` using Windows Authentication)
- **Document Generation**: [Spire.Doc by E-iceblue](https://www.e-iceblue.com/Introduce/wpf-word-component.html)
- **Testing**: MSTest Framework for UI control calculations and database list preloading verification

---

## Project Structure

- **`Classes/`**: Contains core data models (`Basic_Class.cs`) like `BillingCopy`, `Single_CustomerData`, `Single_ItemData`, `Amounts`, and `ConfigJSONData` (stores configurations in JSON), as well as singletons like `BillingDataService` (`Advanced_Class.cs`).
- **`DataBase_Functions/`**: Handles database connection checking and schema creation (`Initialize_DataBase.cs`).
- **`Pages/`**: Contains the code-behind files for each functional UI page (Customer Entry, Customer Modify, GST Invoice, Item Master, Settings, etc.).
- **`Word/`**: Contains classes that handle standard Word document formatting, slip saving, and table layout rules using the `Spire.Doc` API.
- **`Tests/`**: Automated unit tests for preloading items, rate bindings, and control updates.

---

## Database Schema

The database `BillingData` contains the following tables:
- **`Cus_mas`**: Stores customer details (Number, Name, Address, City, GSTIN, Date, State, State Code).
- **`Item_mas`**: Stores item directories (Code, Name, SubName, Rate, Weight, List Number).
- **`listnumber`**: Stores item category/list groupings.
- **`Retail`**: Stores completed bills and invoices. To allow high-speed querying of multi-item forms, it uses a flat layout accommodating up to 26 items per page (`qty1`, `itemname1`, `rate1` ... `qty26`, `itemname26`, `rate26`).

---

## Usage Tips & Tricks

### Item Name & Sub-Name Splitting Behavior
When adding custom items on the billing items page:
* **Single Word (No Space)**: If you type a single word without any spaces (e.g. `Steel`), it is treated entirely as the main **Item Name**, and the **Sub-Name** remains empty.
* **Multiple Words (Contains Spaces)**: Once the input contains a space, the application splits it:
  * The **last word** (from the 2nd word onward) is treated as the **Sub-Name**.
  * All **preceding words** are treated as the main **Item Name**.
  * *Example*: Typing `Copper Pipe` sets the Item Name to `Copper` and the Sub-Name to `Pipe`.
* **Preventing Splitting (Forcing No Sub-Name)**:
  * If you type multiple words but want to keep the last word as part of the main Item Name (or prevent any word from being treated as a Sub-Name), simply **type a space at the end** of the text box.
  * *Example*: Typing `Steel Pipe ` (with a trailing space) ensures that the main Item Name becomes `Steel Pipe` and the Sub-Name is discarded (remains empty).


---

## System Requirements & Database Setup

### Storage & Partition Requirements (Critical)
The application currently has hardcoded file path dependencies pointing directly to the **`D:\` drive**. Your host system **must have a `D:` drive partition** to run successfully:
1. **SQL Server Database Files**: The automatic database initialization script attempts to create and store the database primary data file (`D:\BillingDataData.mdf`) and transactional logs (`D:\BillingDataLog.ldf`) on the D drive.
2. **Word Invoice Generation**: When exporting an invoice or a slip, the generated MS Word document files are saved directly to `D:\Document.doc` and `D:\Document Slip.doc`.
3. **Auto-Open feature**: The app automatically triggers processes to open document files from the path `D:\Document.doc` and `D:\Document Slip.doc` after creation.

---

### Setup Steps
1. Ensure **SQL Server Express** is running locally on your computer.
2. The application uses the connection string: `Data Source=.\sqlexpress;Initial Catalog=BillingData;Integrated Security=True`.
3. Verify that you have a writable `D:\` partition.
4. Run the application; it will automatically create the `BillingData` database and set up the tables (`Cus_mas`, `Item_mas`, `listnumber`, `Retail`).