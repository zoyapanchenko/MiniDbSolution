using Microsoft.VisualStudio.TestTools.UnitTesting;
using MiniDb.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MiniDb.Tests
{
    [TestClass]
    public class DatabaseTests
    {
        [TestMethod]
        public void CreateTable_And_AddValidRow_ShouldSucceed()
        {
            // Arrange
            var db = new Database("TestDb");

            var fields = new List<FieldDefinition>
            {
                new FieldDefinition("Id", FieldType.Integer),
                new FieldDefinition("Name", FieldType.String),
                new FieldDefinition("Price", FieldType.Real),
            };

            var table = db.CreateTable("Products", fields);

            var rowData = new Dictionary<string, object?>
            {
                ["Id"] = 1,
                ["Name"] = "Apple",
                ["Price"] = 2.5
            };

            // Act
            var row = table.CreateRow(rowData);

            // Assert
            Assert.AreEqual(1, table.Rows.Count);
            Assert.AreEqual(1, row["Id"]);
            Assert.AreEqual("Apple", row["Name"]);
            Assert.AreEqual(2.5, row["Price"]);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void CreateRow_InvalidInteger_ShouldThrow()
        {
            // Arrange
            var db = new Database("TestDb");

            var fields = new List<FieldDefinition>
            {
                new FieldDefinition("Id", FieldType.Integer),
                new FieldDefinition("Title", FieldType.String)
            };

            var table = db.CreateTable("Books", fields);

            var rowData = new Dictionary<string, object?>
            {
                ["Id"] = "not-an-int",  // тут помилка
                ["Title"] = "Some book"
            };

            // Act
            // Очікуємо, що при створенні рядка викинеться ArgumentException
            table.CreateRow(rowData);

            // Assert не потрібен, [ExpectedException] перевіряє сам
        }

        [TestMethod]
        public void ProjectTable_ShouldReturnTableWithSelectedColumns()
        {
            // Arrange
            var db = new Database("TestDb");

            var fields = new List<FieldDefinition>
            {
                new FieldDefinition("Id", FieldType.Integer),
                new FieldDefinition("Name", FieldType.String),
                new FieldDefinition("Price", FieldType.Real),
                new FieldDefinition("Category", FieldType.String)
            };

            var table = db.CreateTable("Products", fields);

            table.CreateRow(new Dictionary<string, object?>
            {
                ["Id"] = 1,
                ["Name"] = "Apple",
                ["Price"] = 2.5,
                ["Category"] = "Food"
            });

            table.CreateRow(new Dictionary<string, object?>
            {
                ["Id"] = 2,
                ["Name"] = "Laptop",
                ["Price"] = 1500.0,
                ["Category"] = "Electronics"
            });

            var selectedColumns = new[] { "Name", "Price" };

            // Act
            var projected = table.Project("ProductsProjection", selectedColumns);

            // Assert
            Assert.AreEqual("ProductsProjection", projected.Name);
            Assert.AreEqual(2, projected.Rows.Count);
            Assert.AreEqual(2, projected.Fields.Count);

            CollectionAssert.AreEquivalent(
                selectedColumns,
                projected.Fields.Select(f => f.Name).ToArray()
            );

            Assert.AreEqual("Apple", projected.Rows[0]["Name"]);
            Assert.AreEqual(2.5, projected.Rows[0]["Price"]);
            Assert.AreEqual("Laptop", projected.Rows[1]["Name"]);
            Assert.AreEqual(1500.0, projected.Rows[1]["Price"]);
        }

        [TestMethod]
        public void UpdateRow_ShouldChangeOnlySpecifiedFields()
        {
            // Arrange
            var db = new Database("TestDb");

            var fields = new List<FieldDefinition>
            {
                new FieldDefinition("Id", FieldType.Integer),
                new FieldDefinition("Name", FieldType.String),
                new FieldDefinition("Price", FieldType.Real)
            };

            var table = db.CreateTable("Products", fields);

            table.CreateRow(new Dictionary<string, object?>
            {
                ["Id"] = 1,
                ["Name"] = "Apple",
                ["Price"] = 2.5
            });

            var updatedValues = new Dictionary<string, object?>
            {
                ["Price"] = 3.0
                // Id і Name не змінюємо
            };

            // Act
            table.UpdateRow(0, updatedValues);

            // Assert
            Assert.AreEqual(1, table.Rows[0]["Id"]);
            Assert.AreEqual("Apple", table.Rows[0]["Name"]);
            Assert.AreEqual(3.0, table.Rows[0]["Price"]);
        }
    }
}
