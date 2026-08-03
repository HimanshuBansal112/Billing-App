using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Billing;
using Billing.Classes;
using System.Windows.Forms;

namespace Billing.Tests
{
    [TestClass]
    [DoNotParallelize]
    public class MyControlUiTests
    {
        private static readonly object CacheLock = new object();

        private static void PrepareBillingRows(int rowCount = 26)
        {
            var billing = BillingDataService.Instance;
            billing.Item_For_Page = new System.Collections.Generic.List<ItemList>();
            var page = new ItemList();
            for (int i = 0; i < rowCount; i++)
            {
                page.Items.Add(new Item());
            }
            billing.Item_For_Page.Add(page);
            billing.Page_No = 1;
        }

        private static List<Single_ItemData> SeedCache(string key)
        {
            var cached = new List<Single_ItemData>
            {
                new Single_ItemData{ ItemNo = "0", Name = null, SubName = null, Rate = null, Weight = null},
                new Single_ItemData{ ItemNo = "1", Name = "UIItem", SubName = "A", Rate = "7", Weight = "3"},
                new Single_ItemData{ ItemNo = "2", Name = "Other", SubName = "B", Rate = "9", Weight = "4"}
            };
            var cachedDisplay = new List<string> { "", "UIItem A", "Other B" };

            var type = typeof(MyControl);
            var itemsCacheField = type.GetField("ItemsCache", BindingFlags.Static | BindingFlags.NonPublic);
            var itemsDisplayCacheField = type.GetField("ItemsDisplayCache", BindingFlags.Static | BindingFlags.NonPublic);
            var itemsCache = (Dictionary<string, List<Single_ItemData>>)itemsCacheField.GetValue(null);
            var itemsDisplayCache = (Dictionary<string, List<string>>)itemsDisplayCacheField.GetValue(null);
            lock (CacheLock)
            {
                itemsCache[key] = cached;
                itemsDisplayCache[key] = cachedDisplay;
            }

            return cached;
        }

        private static void AddBillingPage(int rowCount = 26)
        {
            var page = new ItemList();
            for (int i = 0; i < rowCount; i++)
            {
                page.Items.Add(new Item());
            }
            BillingDataService.Instance.Item_For_Page.Add(page);
        }

        [STATestMethod]
        public void LoadItems_Populates_Autocomplete_And_Selection_Clones()
        {
            PrepareBillingRows();
            var cached = SeedCache("unittest");
            var type = typeof(MyControl);

            // create control and call LoadItems
            var ctrl = new MyControl(0);
            ctrl.LoadItems(0, "unittest");

            // access combo box
            var combo = ctrl.Controls["Item_Name"] as ComboBox;
            Assert.IsNotNull(combo);

            // simulate dropdown to set DataSource (lazy)
            var dropDownMethod = type.GetMethod("Item_Name_DropDown", BindingFlags.Instance | BindingFlags.NonPublic);
            dropDownMethod.Invoke(ctrl, new object[] { combo, EventArgs.Empty });

            // now simulate selecting the second item
            combo.SelectedIndex = 1;
            var selChanged = type.GetMethod("Item_Name_SelectedIndexChanged", BindingFlags.Instance | BindingFlags.NonPublic);
            selChanged.Invoke(ctrl, new object[] { combo, EventArgs.Empty });

            // verify the row's Item has a cloned chosen item
            var rowItem = BillingDataService.Instance.Item_For_Page[BillingDataService.Instance.Page_No - 1].Items[0];
            Assert.IsNotNull(rowItem.Chosen_Item);
            Assert.AreEqual("UIItem", rowItem.Chosen_Item.Name);
            // ensure it's not the same instance as cache
            Assert.AreNotSame(cached[1], rowItem.Chosen_Item);

            // modifying cache should not affect row
            cached[1].Rate = "999";
            Assert.AreEqual("7", rowItem.Chosen_Item.Rate);
        }

        [STATestMethod]
        public void DropDown_LazyPopulates_DataSource_OnlyOnDropDown()
        {
            PrepareBillingRows();
            SeedCache("lazy");
            var type = typeof(MyControl);
            var ctrl = new MyControl(0);
            ctrl.LoadItems(0, "lazy");

            var combo = (ComboBox)ctrl.Controls["Item_Name"];
            Assert.IsNull(combo.DataSource);

            var dropDownMethod = type.GetMethod("Item_Name_DropDown", BindingFlags.Instance | BindingFlags.NonPublic);
            dropDownMethod.Invoke(ctrl, new object[] { combo, EventArgs.Empty });

            Assert.IsNotNull(combo.DataSource);
            Assert.HasCount(3, combo.Items);
        }

        [STATestMethod]
        public void SelectedIndexChanged_SetsDefaultMeasurement_PC_ForRealSelection()
        {
            PrepareBillingRows();
            SeedCache("measure");
            var type = typeof(MyControl);
            var ctrl = new MyControl(0);
            ctrl.LoadItems(0, "measure");

            var combo = (ComboBox)ctrl.Controls["Item_Name"];
            var measurement = (ComboBox)ctrl.Controls["Measurement"];
            measurement.SelectedIndex = -1;

            var dropDownMethod = type.GetMethod("Item_Name_DropDown", BindingFlags.Instance | BindingFlags.NonPublic);
            dropDownMethod.Invoke(ctrl, new object[] { combo, EventArgs.Empty });

            combo.SelectedIndex = 1;
            var selChanged = type.GetMethod("Item_Name_SelectedIndexChanged", BindingFlags.Instance | BindingFlags.NonPublic);
            selChanged.Invoke(ctrl, new object[] { combo, EventArgs.Empty });

            Assert.AreEqual("PC", measurement.Text);
        }

        [STATestMethod]
        public void SelectedIndexChanged_Throws_WhenTextAndSelectedIndexMismatch()
        {
            PrepareBillingRows();
            SeedCache("mismatch");
            var type = typeof(MyControl);
            var ctrl = new MyControl(0);
            ctrl.LoadItems(0, "mismatch");

            var combo = (ComboBox)ctrl.Controls["Item_Name"];
            var dropDownMethod = type.GetMethod("Item_Name_DropDown", BindingFlags.Instance | BindingFlags.NonPublic);
            dropDownMethod.Invoke(ctrl, new object[] { combo, EventArgs.Empty });

            combo.SelectedIndex = 1;
            combo.Text = "Unknown Item";
            var selChanged = type.GetMethod("Item_Name_SelectedIndexChanged", BindingFlags.Instance | BindingFlags.NonPublic);

            try
            {
                selChanged.Invoke(ctrl, new object[] { combo, EventArgs.Empty });
                Assert.Fail("Expected TargetInvocationException was not thrown.");
            }
            catch (TargetInvocationException ex)
            {
                Assert.IsInstanceOfType(ex.InnerException, typeof(IndexOutOfRangeException));
            }
        }

        [STATestMethod]
        public void EditingFullItemName_UpdatesExistingSubName_WhenBaseNameIsUnchanged()
        {
            PrepareBillingRows();
            SeedCache("edit-full-name");
            var type = typeof(MyControl);
            var rowItem = BillingDataService.Instance.Item_For_Page[0].Items[0];
            rowItem.Item_Name = "Product Name";
            rowItem.Item_Sub_Name = "SubName";

            var ctrl = new MyControl(0);
            ctrl.LoadItems(0, "edit-full-name");
            var combo = (ComboBox)ctrl.Controls["Item_Name"];
            var subName = (TextBox)ctrl.Controls["Item_Subname"];

            combo.Text = "Product Name SubName1";
            Assert.AreEqual("Product Name SubName1", combo.Text);
            var textChanged = type.GetMethod("Item_Name_TextChanged", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(textChanged);
            textChanged.Invoke(ctrl, new object[] { combo, EventArgs.Empty });

            Assert.AreEqual("Product Name", rowItem.Item_Name);
            Assert.AreEqual("SubName1", rowItem.Item_Sub_Name);
            Assert.AreEqual("SubName1", subName.Text);
        }

        [STATestMethod]
        public void LoadingSecondPage_DoesNotCarryWeightFromFirstPage()
        {
            PrepareBillingRows();
            AddBillingPage();
            SeedCache("page-weight");

            var firstPageItem = BillingDataService.Instance.Item_For_Page[0].Items[0];
            firstPageItem.Item_Name = "UIItem";
            firstPageItem.Item_Sub_Name = "A";
            firstPageItem.Weight = 3;
            firstPageItem.Rate = 7;

            BillingDataService.Instance.Page_No = 1;
            var firstPageControl = new MyControl(0);
            firstPageControl.LoadItems(0, "page-weight");

            BillingDataService.Instance.Page_No = 2;
            var secondPageControl = new MyControl(0);
            secondPageControl.LoadItems(0, "page-weight");
            var secondPageWeight = (TextBox)secondPageControl.Controls["Weight"];

            Assert.AreEqual(0d, BillingDataService.Instance.Item_For_Page[1].Items[0].Weight, 0.001);
            Assert.AreEqual(string.Empty, secondPageWeight.Text);
        }

        [STATestMethod]
        public void ReusedControlLoadItems_ClearsWeightAndRate_ForEmptySecondPageRow()
        {
            PrepareBillingRows();
            AddBillingPage();
            SeedCache("reuse-page-weight");

            var firstPageItem = BillingDataService.Instance.Item_For_Page[0].Items[0];
            firstPageItem.Weight = 3;
            firstPageItem.Rate = 7;

            BillingDataService.Instance.Page_No = 1;
            var control = new MyControl(0);
            control.LoadItems(0, "reuse-page-weight");
            var weight = (TextBox)control.Controls["Weight"];
            var rate = (TextBox)control.Controls["Rate"];
            Assert.AreEqual("3.00", weight.Text);
            Assert.AreEqual("7.00", rate.Text);

            BillingDataService.Instance.Page_No = 2;
            control.Rate_save = BillingDataService.Instance.Item_For_Page[1].Items[0].Rate.ToString("F");
            control.Weight_save = BillingDataService.Instance.Item_For_Page[1].Items[0].Weight.ToString("F");
            control.LoadItems(0, "reuse-page-weight");

            Assert.AreEqual(0d, BillingDataService.Instance.Item_For_Page[1].Items[0].Weight, 0.001);
            Assert.AreEqual(0d, BillingDataService.Instance.Item_For_Page[1].Items[0].Rate, 0.001);
            Assert.AreEqual(string.Empty, weight.Text);
            Assert.AreEqual(string.Empty, rate.Text);
        }

        [STATestMethod]
        public void PageSwitching_PreservesFullRowValues_ForPageOneAndPageTwo()
        {
            PrepareBillingRows(26);
            AddBillingPage(26);

            var pageOneItem = BillingDataService.Instance.Item_For_Page[0].Items[0];
            var pageTwoItem = BillingDataService.Instance.Item_For_Page[1].Items[0];

            // 1. Page 1 create
            BillingDataService.Instance.Page_No = 1;
            MyControl.Save_total();
            var control1 = new MyControl(0);
            EnableBindingPush(control1);
            control1.LoadItems(0, null);
            MyControl.Load_total();
            // User inputs values manually on Page 1
            ((ComboBox)control1.Controls["Item_Name"]).Text = "Manual Item";
            ((TextBox)control1.Controls["Item_Subname"]).Text = "SubOne";
            ((TextBox)control1.Controls["Quantity"]).Text = "10.000";
            ((TextBox)control1.Controls["Rate"]).Text = "4.00";
            ((ComboBox)control1.Controls["Measurement"]).Text = "PC";
            AssertRowAndControlMatch(pageOneItem, control1, "10", "Manual Item SubOne", "SubOne", "", "4.00", "PC", "40.00");
            Assert.AreEqual(40.00, BillingDataService.Instance.Item_For_Page[0].Total, 0.001);
            control1.Dispose();

            // 2. Page 2 create
            BillingDataService.Instance.Page_No = 2;
            MyControl.Save_total();
            var control2 = new MyControl(0);
            EnableBindingPush(control2);
            control2.LoadItems(0, null);
            MyControl.Load_total();
            // User inputs values manually on Page 2
            ((ComboBox)control2.Controls["Item_Name"]).Text = "Manual Item";
            ((TextBox)control2.Controls["Item_Subname"]).Text = "SubTwo";
            ((TextBox)control2.Controls["Quantity"]).Text = "20.000";
            ((TextBox)control2.Controls["Rate"]).Text = "3.00";
            ((ComboBox)control2.Controls["Measurement"]).Text = "Kg";
            AssertRowAndControlMatch(pageTwoItem, control2, "20", "Manual Item SubTwo", "SubTwo", "", "3.00", "Kg", "60.00");
            Assert.AreEqual(60.00, BillingDataService.Instance.Item_For_Page[1].Total, 0.001);
            control2.Dispose();

            // 3. Visit Page 1 again (new control instance)
            BillingDataService.Instance.Page_No = 1;
            MyControl.Save_total();
            var control3 = new MyControl(0);
            EnableBindingPush(control3);
            control3.LoadItems(0, null);
            MyControl.Load_total();
            AssertRowAndControlMatch(pageOneItem, control3, "10", "Manual Item SubOne", "SubOne", "", "4.00", "PC", "40.00");
            Assert.AreEqual(40.00, BillingDataService.Instance.Item_For_Page[0].Total, 0.001);

            // 4. Visit Page 2 again (new control instance)
            BillingDataService.Instance.Page_No = 2;
            MyControl.Save_total();

            // Simulate clearing of old controls (happens when cleared from panel/disposed)
            control3.Dispose();

            var control4 = new MyControl(0);
            EnableBindingPush(control4);
            control4.LoadItems(0, null);
            MyControl.Load_total();
            AssertRowAndControlMatch(pageTwoItem, control4, "20", "Manual Item SubTwo", "SubTwo", "", "3.00", "Kg", "60.00");
            Assert.AreEqual(60.00, BillingDataService.Instance.Item_For_Page[1].Total, 0.001);
        }

        [STATestMethod]
        public void PageSwitching_PreservesFullRowValues_WithListSelection()
        {
            PrepareBillingRows(26);
            AddBillingPage(26);
            SeedCache("page-switch-list");

            var pageOneItem = BillingDataService.Instance.Item_For_Page[0].Items[0];
            var pageTwoItem = BillingDataService.Instance.Item_For_Page[1].Items[0];

            // 1. Page 1 create
            BillingDataService.Instance.Page_No = 1;
            MyControl.Save_total();
            var control1 = new MyControl(0);
            EnableBindingPush(control1);
            control1.LoadItems(0, "page-switch-list");
            MyControl.Load_total();

            // Select index 1 from DropDown (UIItem A: Rate = 7, Weight = 3)
            var combo1 = (ComboBox)control1.Controls["Item_Name"];
            var type = typeof(MyControl);
            var dropDownMethod = type.GetMethod("Item_Name_DropDown", BindingFlags.Instance | BindingFlags.NonPublic);
            dropDownMethod.Invoke(control1, new object[] { combo1, EventArgs.Empty });
            combo1.SelectedIndex = 1;
            var selChanged = type.GetMethod("Item_Name_SelectedIndexChanged", BindingFlags.Instance | BindingFlags.NonPublic);
            selChanged.Invoke(control1, new object[] { combo1, EventArgs.Empty });

            // Set Quantity
            ((TextBox)control1.Controls["Quantity"]).Text = "10.000";

            AssertRowAndControlMatch(pageOneItem, control1, "10", "UIItem A", "A", "3.00", "7.00", "PC", "70.00");
            Assert.AreEqual(70.00, BillingDataService.Instance.Item_For_Page[0].Total, 0.001);
            control1.Dispose();

            // 2. Page 2 create
            BillingDataService.Instance.Page_No = 2;
            MyControl.Save_total();
            var control2 = new MyControl(0);
            EnableBindingPush(control2);
            control2.LoadItems(0, "page-switch-list");
            MyControl.Load_total();

            // Select index 2 from DropDown (Other B: Rate = 9, Weight = 4)
            var combo2 = (ComboBox)control2.Controls["Item_Name"];
            dropDownMethod.Invoke(control2, new object[] { combo2, EventArgs.Empty });
            combo2.SelectedIndex = 2;
            selChanged.Invoke(control2, new object[] { combo2, EventArgs.Empty });

            // Set Quantity
            ((TextBox)control2.Controls["Quantity"]).Text = "20.000";
            ((ComboBox)control2.Controls["Measurement"]).Text = "Kg";

            AssertRowAndControlMatch(pageTwoItem, control2, "20", "Other B", "B", "4.00", "9.00", "Kg", "180.00");
            Assert.AreEqual(180.00, BillingDataService.Instance.Item_For_Page[1].Total, 0.001);
            control2.Dispose();

            // 3. Visit Page 1 again (new control instance)
            BillingDataService.Instance.Page_No = 1;
            MyControl.Save_total();
            var control3 = new MyControl(0);
            EnableBindingPush(control3);
            control3.LoadItems(0, "page-switch-list");
            MyControl.Load_total();

            // Trigger Dropdown to simulate user interaction
            var combo3 = (ComboBox)control3.Controls["Item_Name"];
            dropDownMethod.Invoke(control3, new object[] { combo3, EventArgs.Empty });

            AssertRowAndControlMatch(pageOneItem, control3, "10", "UIItem A", "A", "3.00", "7.00", "PC", "70.00");
            Assert.AreEqual(70.00, BillingDataService.Instance.Item_For_Page[0].Total, 0.001);

            // 4. Visit Page 2 again (new control instance)
            BillingDataService.Instance.Page_No = 2;
            MyControl.Save_total();

            // Simulate clearing of old controls (happens when cleared from panel/disposed)
            control3.Dispose();

            var control4 = new MyControl(0);
            EnableBindingPush(control4);
            control4.LoadItems(0, "page-switch-list");
            MyControl.Load_total();

            // Trigger Dropdown to simulate user interaction
            var combo4 = (ComboBox)control4.Controls["Item_Name"];
            dropDownMethod.Invoke(control4, new object[] { combo4, EventArgs.Empty });

            AssertRowAndControlMatch(pageTwoItem, control4, "20", "Other B", "B", "4.00", "9.00", "Kg", "180.00");
            Assert.AreEqual(180.00, BillingDataService.Instance.Item_For_Page[1].Total, 0.001);
        }

        private static void EnableBindingPush(MyControl control)
        {
            control.BindingContext = new BindingContext();
            ForceHandleCreation(control);
            foreach (Control child in control.Controls)
            {
                child.TextChanged += (sender, args) =>
                {
                    Console.WriteLine($"TextChanged fired on {child.Name}, text: '{child.Text}', bindings count: {child.DataBindings.Count}");
                    foreach (Binding b in child.DataBindings)
                    {
                        if (b.PropertyName == "Text" && b.DataSourceUpdateMode == DataSourceUpdateMode.OnPropertyChanged)
                        {
                            try
                            {
                                Console.WriteLine($"Calling WriteValue on {child.Name} to DataSource: {b.DataSource}");
                                b.WriteValue();
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"WriteValue failed on {child.Name}: {ex}");
                                throw;
                            }
                        }
                    }
                };
            }
        }

        private static void ForceHandleCreation(Control control)
        {
            IntPtr h = control.Handle;
            foreach (Control child in control.Controls)
            {
                ForceHandleCreation(child);
            }
        }

        private static double ParseDoubleOrZero(string s)
        {
            if (string.IsNullOrEmpty(s)) return 0d;
            return double.Parse(s);
        }

        private static void AssertRowAndControlMatch(
            Item row,
            MyControl control,
            string quantity,
            string itemName,
            string subName,
            string weight,
            string rate,
            string measurement,
            string amount)
        {
            Assert.AreEqual(quantity, ((TextBox)control.Controls["Quantity"]).Text);
            Assert.AreEqual(itemName, ((ComboBox)control.Controls["Item_Name"]).Text);
            Assert.AreEqual(subName, ((TextBox)control.Controls["Item_Subname"]).Text);
            Assert.AreEqual(weight, ((TextBox)control.Controls["Weight"]).Text);
            Assert.AreEqual(rate, ((TextBox)control.Controls["Rate"]).Text);
            Assert.AreEqual(measurement, ((ComboBox)control.Controls["Measurement"]).Text);
            Assert.AreEqual(amount, ((TextBox)control.Controls["Amount"]).Text);

            Assert.AreSame(row, ((TextBox)control.Controls["Quantity"]).DataBindings["Text"].DataSource);
            Assert.AreSame(row, ((TextBox)control.Controls["Weight"]).DataBindings["Text"].DataSource);
            Assert.AreSame(row, ((TextBox)control.Controls["Rate"]).DataBindings["Text"].DataSource);
            Assert.AreSame(row, ((ComboBox)control.Controls["Measurement"]).DataBindings["Text"].DataSource);
            Assert.AreSame(row, ((TextBox)control.Controls["Amount"]).DataBindings["Text"].DataSource);

            var itemNameParts = itemName.Split(' ');
            Assert.AreEqual(string.Join(" ", itemNameParts, 0, itemNameParts.Length - 1), row.Item_Name);
            Assert.AreEqual(subName, row.Item_Sub_Name);
            Assert.AreEqual(ParseDoubleOrZero(quantity), row.Quantity, 0.001);
            Assert.AreEqual(ParseDoubleOrZero(weight), row.Weight, 0.001);
            Assert.AreEqual(ParseDoubleOrZero(rate), row.Rate, 0.001);
            Assert.AreEqual(measurement, row.Measurement);
            Assert.AreEqual(ParseDoubleOrZero(amount), row.Amount, 0.001);
        }

        [STATestMethod]
        public void ItemNameTextChanged_PopulatesDetails_OnAutocompleteSelection()
        {
            PrepareBillingRows();
            SeedCache("autocomplete-test");
            var type = typeof(MyControl);
            var ctrl = new MyControl(0);
            EnableBindingPush(ctrl);
            ctrl.LoadItems(0, "autocomplete-test");

            var combo = (ComboBox)ctrl.Controls["Item_Name"];
            var rate = (TextBox)ctrl.Controls["Rate"];
            var weight = (TextBox)ctrl.Controls["Weight"];
            var subName = (TextBox)ctrl.Controls["Item_Subname"];

            // Simulate user choosing "UIItem A" from autocomplete suggestion (sets Text and triggers TextChanged)
            combo.Text = "UIItem A";
            var textChanged = type.GetMethod("Item_Name_TextChanged", BindingFlags.Instance | BindingFlags.NonPublic);
            textChanged.Invoke(ctrl, new object[] { combo, EventArgs.Empty });

            // Verify details are populated in UI
            Assert.AreEqual("7.00", rate.Text);
            Assert.AreEqual("3.00", weight.Text);
            Assert.AreEqual("A", subName.Text);

            // Verify details are populated in model
            var rowItem = BillingDataService.Instance.Item_For_Page[0].Items[0];
            Assert.IsNotNull(rowItem.Chosen_Item);
            Assert.AreEqual("UIItem", rowItem.Chosen_Item.Name);
            Assert.AreEqual("A", rowItem.Chosen_Item.SubName);
            Assert.AreEqual(7.00, rowItem.Rate, 0.001);
            Assert.AreEqual(3.00, rowItem.Weight, 0.001);
        }
    }
}
