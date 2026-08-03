using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Billing.Classes;
using Billing;

namespace Billing.Tests
{
    [TestClass]
    public class ItemSelectionTests
    {
        [TestMethod]
        public void Clone_CreatesIndependentCopy()
        {
            var a = new Single_ItemData { ItemNo = "1", Name = "X", SubName = "A", Rate = "10", Weight = "2" };
            var b = a.Clone();
            Assert.AreNotSame(a, b);
            Assert.AreEqual(a.ItemNo, b.ItemNo);
            b.Rate = "20";
            Assert.AreEqual("10", a.Rate);
        }

        [TestMethod]
        public void SelectingItem_CopiesIntoRowItem()
        {
            var cache = new System.Collections.Generic.List<Single_ItemData>(){
                new Single_ItemData{ ItemNo = "0", Name = null, SubName = null, Rate = null, Weight = null},
                new Single_ItemData{ ItemNo = "1", Name = "Item", SubName = "S", Rate = "5", Weight = "1"}
            };

            var row = new Item();
            // simulate selection
            var selected = cache[1];
            row.Chosen_Item = selected;

            // chosen item must be a clone
            Assert.AreNotSame(selected, row.Chosen_Item);
            Assert.AreEqual("Item", row.Item_Name);
            Assert.AreEqual(5.0, row.Rate, 0.001);
            Assert.AreEqual(1.0, row.Weight, 0.001);

            // modifying cache must not affect row
            selected.Rate = "100";
            Assert.AreEqual(5.0, row.Rate, 0.001);
        }

        [TestMethod]
        public void ChosenItem_SetToNull_ClearsChosenItem()
        {
            var row = new Item
            {
                Chosen_Item = new Single_ItemData { Name = "A", SubName = "B", Rate = "12", Weight = "2" }
            };

            row.Chosen_Item = null;

            Assert.IsNull(row.Chosen_Item);
        }

        [TestMethod]
        public void ChosenItem_InvalidNumericValues_DefaultRateAndWeightToZero()
        {
            var row = new Item();
            row.Chosen_Item = new Single_ItemData
            {
                Name = "ItemName",
                SubName = "Sub",
                Rate = "not-a-number",
                Weight = "bad"
            };

            Assert.AreEqual("ItemName", row.Item_Name);
            Assert.AreEqual("Sub", row.Item_Sub_Name);
            Assert.AreEqual(0d, row.Rate, 0.001);
            Assert.AreEqual(0d, row.Weight, 0.001);
        }

        [TestMethod]
        public void Amount_Updates_WhenRateOrQuantityChanges()
        {
            var row = new Item();
            row.Quantity = 3;
            row.Rate = 4;

            Assert.AreEqual(12d, row.Amount, 0.001);

            row.Rate = 2.5;
            Assert.AreEqual(7.5d, row.Amount, 0.001);
        }

        [TestMethod]
        public void ItemList_Total_Updates_WhenItemAmountChanges()
        {
            var list = new ItemList();
            list.Items.Add(new Item { Quantity = 1, Rate = 10 }); // amount 10
            list.Items.Add(new Item { Quantity = 2, Rate = 7 });  // amount 14

            Assert.AreEqual(24d, list.Total, 0.001);

            list.Items[1].Quantity = 3; // amount 21
            Assert.AreEqual(31d, list.Total, 0.001);
        }

        [TestMethod]
        public void ItemList_Total_Updates_WhenItemAddedOrRemoved()
        {
            var list = new ItemList();
            var first = new Item { Quantity = 2, Rate = 5 }; // 10
            var second = new Item { Quantity = 4, Rate = 2 }; // 8

            list.Items.Add(first);
            list.Items.Add(second);
            Assert.AreEqual(18d, list.Total, 0.001);

            list.Items.Remove(first);
            Assert.AreEqual(8d, list.Total, 0.001);
        }

        [TestMethod]
        public void ItemList_Total2_RaisesChange_WhenTotalChanges()
        {
            var list = new ItemList();
            bool total2Raised = false;
            list.PropertyChanged += (sender, args) =>
            {
                if (args.PropertyName == nameof(ItemList.Total_2))
                {
                    total2Raised = true;
                }
            };

            list.Items.Add(new Item { Quantity = 1, Rate = 1 });

            Assert.IsTrue(total2Raised);
            Assert.AreEqual("1", list.Total_2);
        }

        [TestMethod]
        public void FullConfig_DefaultIndustry_SetterAndGetter_ValidateMembership()
        {
            var config = new FullConfigJSON
            {
                Industries_Name = new List<string> { "A", "B" },
                Industries_Data = new List<ConfigJSONData>()
            };

            config.Default_Industry = "A";
            Assert.AreEqual("A", config.Default_Industry);

            config.Default_Industry = "X";
            Assert.IsNull(config.Default_Industry);
        }

        [TestMethod]
        public void Form1_IsNumeric_WorksForValidAndInvalidInput()
        {
            Assert.IsTrue(Form1.IsNumeric("10"));
            Assert.IsTrue(Form1.IsNumeric("10.25"));
            Assert.IsFalse(Form1.IsNumeric("abc"));
            Assert.IsFalse(Form1.IsNumeric(""));
        }
    }
}
