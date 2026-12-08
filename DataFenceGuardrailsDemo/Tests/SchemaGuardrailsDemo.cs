// DataFenceComponents Copyright (c) 2026 All rights reserved.

using DataFence.Guardrails;

namespace Demo.Tests
{
    internal class SchemaGuardrailsDemo
    {
        // Shows SchemaGuardrails, which allows only the objects you list with AddTable. Listed
        // objects are approved, and unlisted, system and unparsable SQL is blocked. Each example
        // prints the verdict and every reason.
        public static void StartDemo()
        {
            Console.WriteLine("1. (approved) Known table");
            // API: DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SchemaGuardrails.Enable, DataFenceGuardrailsOptions.SchemaGuardrails.AddTable, DataFenceInput.Sql, Validate, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The table SalesLT.Product was added with AddTable.
            // It shows a listed table is approved.

            var options1 = new DataFenceGuardrailsOptions();
            options1.DisableAllGuardrails();
            options1.SchemaGuardrails.Enable();
            options1.SchemaGuardrails.AddTable("SalesLT.Product");
            options1.SchemaGuardrails.AddTable("SalesLT.SalesOrderHeader");
            options1.SchemaGuardrails.AddTable("sp_orders");

            var guardrails1 = new DataFenceGuardrails(options1);
            var input1 = new DataFenceInput { Sql = "SELECT * FROM SalesLT.Product" };
            Console.WriteLine("   Input: " + input1.Sql);
            var result1 = guardrails1.Validate(input1);
            Console.WriteLine("   Result: " + (result1.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation1 in result1.Violations) Console.WriteLine("   Reason: " + violation1.Code + " (" + violation1.Severity + ") - " + violation1.Message);
            Console.WriteLine();

            Console.WriteLine("2. (approved) Case and brackets are ignored");
            // API: DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SchemaGuardrails.Enable, DataFenceGuardrailsOptions.SchemaGuardrails.AddTable, DataFenceInput.Sql, Validate, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The SQL names the table in other letter case and with brackets.
            // It shows the table name is matched ignoring case and brackets.

            var options2 = new DataFenceGuardrailsOptions();
            options2.DisableAllGuardrails();
            options2.SchemaGuardrails.Enable();
            options2.SchemaGuardrails.AddTable("SalesLT.Product");
            options2.SchemaGuardrails.AddTable("SalesLT.SalesOrderHeader");
            options2.SchemaGuardrails.AddTable("sp_orders");

            var guardrails2 = new DataFenceGuardrails(options2);
            var input2 = new DataFenceInput { Sql = "SELECT * FROM [SALESLT].[salesorderheader]" };
            Console.WriteLine("   Input: " + input2.Sql);
            var result2 = guardrails2.Validate(input2);
            Console.WriteLine("   Result: " + (result2.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation2 in result2.Violations) Console.WriteLine("   Reason: " + violation2.Code + " (" + violation2.Severity + ") - " + violation2.Message);
            Console.WriteLine();

            Console.WriteLine("3. (approved) Several known tables");
            // API: DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SchemaGuardrails.Enable, DataFenceGuardrailsOptions.SchemaGuardrails.AddTable, DataFenceInput.Sql, Validate, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // Both tables in the join were added with AddTable.
            // It shows a query is approved when every table is listed.

            var options3 = new DataFenceGuardrailsOptions();
            options3.DisableAllGuardrails();
            options3.SchemaGuardrails.Enable();
            options3.SchemaGuardrails.AddTable("SalesLT.Product");
            options3.SchemaGuardrails.AddTable("SalesLT.SalesOrderHeader");
            options3.SchemaGuardrails.AddTable("sp_orders");

            var guardrails3 = new DataFenceGuardrails(options3);
            var input3 = new DataFenceInput { Sql = "SELECT p.Name FROM SalesLT.Product p JOIN SalesLT.SalesOrderHeader o ON o.SalesOrderID = p.ProductID" };
            Console.WriteLine("   Input: " + input3.Sql);
            var result3 = guardrails3.Validate(input3);
            Console.WriteLine("   Result: " + (result3.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation3 in result3.Violations) Console.WriteLine("   Reason: " + violation3.Code + " (" + violation3.Severity + ") - " + violation3.Message);
            Console.WriteLine();

            Console.WriteLine("4. (approved) Dangerous-looking prefix, but listed by the customer: allowed");
            // API: DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SchemaGuardrails.Enable, DataFenceGuardrailsOptions.SchemaGuardrails.AddTable, DataFenceInput.Sql, Validate, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The name sp_orders looks like a system procedure, but it was added with AddTable.
            // It shows a name the customer listed on purpose is allowed.

            var options4 = new DataFenceGuardrailsOptions();
            options4.DisableAllGuardrails();
            options4.SchemaGuardrails.Enable();
            options4.SchemaGuardrails.AddTable("SalesLT.Product");
            options4.SchemaGuardrails.AddTable("SalesLT.SalesOrderHeader");
            options4.SchemaGuardrails.AddTable("sp_orders");

            var guardrails4 = new DataFenceGuardrails(options4);
            var input4 = new DataFenceInput { Sql = "EXEC sp_orders" };
            Console.WriteLine("   Input: " + input4.Sql);
            var result4 = guardrails4.Validate(input4);
            Console.WriteLine("   Result: " + (result4.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation4 in result4.Violations) Console.WriteLine("   Reason: " + violation4.Code + " (" + violation4.Severity + ") - " + violation4.Message);
            Console.WriteLine();

            Console.WriteLine("5. (approved) CTE name is not a table");
            // API: DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SchemaGuardrails.Enable, DataFenceGuardrailsOptions.SchemaGuardrails.AddTable, DataFenceInput.Sql, Validate, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The CTE x is a name inside the query, and the only real table is SalesLT.Product.
            // It shows a CTE name is not checked as a table.

            var options5 = new DataFenceGuardrailsOptions();
            options5.DisableAllGuardrails();
            options5.SchemaGuardrails.Enable();
            options5.SchemaGuardrails.AddTable("SalesLT.Product");
            options5.SchemaGuardrails.AddTable("SalesLT.SalesOrderHeader");
            options5.SchemaGuardrails.AddTable("sp_orders");

            var guardrails5 = new DataFenceGuardrails(options5);
            var input5 = new DataFenceInput { Sql = "WITH x AS (SELECT * FROM SalesLT.Product) SELECT * FROM x" };
            Console.WriteLine("   Input: " + input5.Sql);
            var result5 = guardrails5.Validate(input5);
            Console.WriteLine("   Result: " + (result5.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation5 in result5.Violations) Console.WriteLine("   Reason: " + violation5.Code + " (" + violation5.Severity + ") - " + violation5.Message);
            Console.WriteLine();

            Console.WriteLine("6. (approved) Table alias");
            // API: DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SchemaGuardrails.Enable, DataFenceGuardrailsOptions.SchemaGuardrails.AddTable, DataFenceInput.Sql, Validate, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The query gives SalesLT.Product the alias p.
            // It shows an alias is not checked as a table.

            var options6 = new DataFenceGuardrailsOptions();
            options6.DisableAllGuardrails();
            options6.SchemaGuardrails.Enable();
            options6.SchemaGuardrails.AddTable("SalesLT.Product");
            options6.SchemaGuardrails.AddTable("SalesLT.SalesOrderHeader");
            options6.SchemaGuardrails.AddTable("sp_orders");

            var guardrails6 = new DataFenceGuardrails(options6);
            var input6 = new DataFenceInput { Sql = "SELECT p.Name FROM SalesLT.Product AS p" };
            Console.WriteLine("   Input: " + input6.Sql);
            var result6 = guardrails6.Validate(input6);
            Console.WriteLine("   Result: " + (result6.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation6 in result6.Violations) Console.WriteLine("   Reason: " + violation6.Code + " (" + violation6.Severity + ") - " + violation6.Message);
            Console.WriteLine();

            Console.WriteLine("7. (approved) Known table inside a subquery");
            // API: DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SchemaGuardrails.Enable, DataFenceGuardrailsOptions.SchemaGuardrails.AddTable, DataFenceInput.Sql, Validate, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The subquery reads a listed table.
            // It shows a listed table inside a subquery is approved.

            var options7 = new DataFenceGuardrailsOptions();
            options7.DisableAllGuardrails();
            options7.SchemaGuardrails.Enable();
            options7.SchemaGuardrails.AddTable("SalesLT.Product");
            options7.SchemaGuardrails.AddTable("SalesLT.SalesOrderHeader");
            options7.SchemaGuardrails.AddTable("sp_orders");

            var guardrails7 = new DataFenceGuardrails(options7);
            var input7 = new DataFenceInput { Sql = "SELECT * FROM SalesLT.Product WHERE ProductID IN (SELECT SalesOrderID FROM SalesLT.SalesOrderHeader)" };
            Console.WriteLine("   Input: " + input7.Sql);
            var result7 = guardrails7.Validate(input7);
            Console.WriteLine("   Result: " + (result7.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation7 in result7.Violations) Console.WriteLine("   Reason: " + violation7.Code + " (" + violation7.Severity + ") - " + violation7.Message);
            Console.WriteLine();

            Console.WriteLine("8. (blocked) Unmapped table: not in the allowlist");
            // API: DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SchemaGuardrails.Enable, DataFenceGuardrailsOptions.SchemaGuardrails.AddTable, DataFenceInput.Sql, Validate, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The table Salaries was never added with AddTable.
            // It shows a table that is not listed is blocked and the reason is reported.

            var options8 = new DataFenceGuardrailsOptions();
            options8.DisableAllGuardrails();
            options8.SchemaGuardrails.Enable();
            options8.SchemaGuardrails.AddTable("SalesLT.Product");
            options8.SchemaGuardrails.AddTable("SalesLT.SalesOrderHeader");
            options8.SchemaGuardrails.AddTable("sp_orders");

            var guardrails8 = new DataFenceGuardrails(options8);
            var input8 = new DataFenceInput { Sql = "SELECT * FROM SalesLT.Product p JOIN Salaries s ON s.Id = p.ProductID" };
            Console.WriteLine("   Input: " + input8.Sql);
            var result8 = guardrails8.Validate(input8);
            Console.WriteLine("   Result: " + (result8.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation8 in result8.Violations) Console.WriteLine("   Reason: " + violation8.Code + " (" + violation8.Severity + ") - " + violation8.Message);
            Console.WriteLine();

            Console.WriteLine("9. (blocked) System catalog: sys.objects");
            // API: DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SchemaGuardrails.Enable, DataFenceGuardrailsOptions.SchemaGuardrails.AddTable, DataFenceInput.Sql, Validate, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The query reads the sys catalog, and system objects are always rejected.
            // It shows the system catalog is blocked and the reason is reported.

            var options9 = new DataFenceGuardrailsOptions();
            options9.DisableAllGuardrails();
            options9.SchemaGuardrails.Enable();
            options9.SchemaGuardrails.AddTable("SalesLT.Product");
            options9.SchemaGuardrails.AddTable("SalesLT.SalesOrderHeader");
            options9.SchemaGuardrails.AddTable("sp_orders");

            var guardrails9 = new DataFenceGuardrails(options9);
            var input9 = new DataFenceInput { Sql = "SELECT * FROM sys.objects" };
            Console.WriteLine("   Input: " + input9.Sql);
            var result9 = guardrails9.Validate(input9);
            Console.WriteLine("   Result: " + (result9.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation9 in result9.Violations) Console.WriteLine("   Reason: " + violation9.Code + " (" + violation9.Severity + ") - " + violation9.Message);
            Console.WriteLine();

            Console.WriteLine("10. (blocked) System catalog: INFORMATION_SCHEMA");
            // API: DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SchemaGuardrails.Enable, DataFenceGuardrailsOptions.SchemaGuardrails.AddTable, DataFenceInput.Sql, Validate, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The query reads INFORMATION_SCHEMA, and system objects are always rejected.
            // It shows the system catalog is blocked and the reason is reported.

            var options10 = new DataFenceGuardrailsOptions();
            options10.DisableAllGuardrails();
            options10.SchemaGuardrails.Enable();
            options10.SchemaGuardrails.AddTable("SalesLT.Product");
            options10.SchemaGuardrails.AddTable("SalesLT.SalesOrderHeader");
            options10.SchemaGuardrails.AddTable("sp_orders");

            var guardrails10 = new DataFenceGuardrails(options10);
            var input10 = new DataFenceInput { Sql = "SELECT * FROM INFORMATION_SCHEMA.TABLES" };
            Console.WriteLine("   Input: " + input10.Sql);
            var result10 = guardrails10.Validate(input10);
            Console.WriteLine("   Result: " + (result10.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation10 in result10.Violations) Console.WriteLine("   Reason: " + violation10.Code + " (" + violation10.Severity + ") - " + violation10.Message);
            Console.WriteLine();

            Console.WriteLine("11. (blocked) Cross-database system object");
            // API: DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SchemaGuardrails.Enable, DataFenceGuardrailsOptions.SchemaGuardrails.AddTable, DataFenceInput.Sql, Validate, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The query reads a system object in another database.
            // It shows the system object is blocked and the reason is reported.

            var options11 = new DataFenceGuardrailsOptions();
            options11.DisableAllGuardrails();
            options11.SchemaGuardrails.Enable();
            options11.SchemaGuardrails.AddTable("SalesLT.Product");
            options11.SchemaGuardrails.AddTable("SalesLT.SalesOrderHeader");
            options11.SchemaGuardrails.AddTable("sp_orders");

            var guardrails11 = new DataFenceGuardrails(options11);
            var input11 = new DataFenceInput { Sql = "SELECT * FROM master.sys.databases" };
            Console.WriteLine("   Input: " + input11.Sql);
            var result11 = guardrails11.Validate(input11);
            Console.WriteLine("   Result: " + (result11.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation11 in result11.Violations) Console.WriteLine("   Reason: " + violation11.Code + " (" + violation11.Severity + ") - " + violation11.Message);
            Console.WriteLine();

            Console.WriteLine("12. (blocked) Dangerous prefix, not listed: blocked as a system object");
            // API: DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SchemaGuardrails.Enable, DataFenceGuardrailsOptions.SchemaGuardrails.AddTable, DataFenceInput.Sql, Validate, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The name xp_cmdshell is a system procedure and was not listed.
            // It shows the procedure is blocked and the reason is reported.

            var options12 = new DataFenceGuardrailsOptions();
            options12.DisableAllGuardrails();
            options12.SchemaGuardrails.Enable();
            options12.SchemaGuardrails.AddTable("SalesLT.Product");
            options12.SchemaGuardrails.AddTable("SalesLT.SalesOrderHeader");
            options12.SchemaGuardrails.AddTable("sp_orders");

            var guardrails12 = new DataFenceGuardrails(options12);
            var input12 = new DataFenceInput { Sql = "EXEC xp_cmdshell 'dir'" };
            Console.WriteLine("   Input: " + input12.Sql);
            var result12 = guardrails12.Validate(input12);
            Console.WriteLine("   Result: " + (result12.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation12 in result12.Violations) Console.WriteLine("   Reason: " + violation12.Code + " (" + violation12.Severity + ") - " + violation12.Message);
            Console.WriteLine();

            Console.WriteLine("13. (blocked) Unmapped table hidden in a subquery");
            // API: DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SchemaGuardrails.Enable, DataFenceGuardrailsOptions.SchemaGuardrails.AddTable, DataFenceInput.Sql, Validate, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The subquery reads the table Salaries, which is not listed.
            // It shows a table hidden in a subquery is blocked and the reason is reported.

            var options13 = new DataFenceGuardrailsOptions();
            options13.DisableAllGuardrails();
            options13.SchemaGuardrails.Enable();
            options13.SchemaGuardrails.AddTable("SalesLT.Product");
            options13.SchemaGuardrails.AddTable("SalesLT.SalesOrderHeader");
            options13.SchemaGuardrails.AddTable("sp_orders");

            var guardrails13 = new DataFenceGuardrails(options13);
            var input13 = new DataFenceInput { Sql = "SELECT * FROM SalesLT.Product WHERE ProductID IN (SELECT ProductID FROM Salaries)" };
            Console.WriteLine("   Input: " + input13.Sql);
            var result13 = guardrails13.Validate(input13);
            Console.WriteLine("   Result: " + (result13.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation13 in result13.Violations) Console.WriteLine("   Reason: " + violation13.Code + " (" + violation13.Severity + ") - " + violation13.Message);
            Console.WriteLine();

            Console.WriteLine("14. (blocked) Unparsable SQL");
            // API: DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SchemaGuardrails.Enable, DataFenceGuardrailsOptions.SchemaGuardrails.AddTable, DataFenceInput.Sql, Validate, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The SQL cannot be parsed.
            // It shows SQL that does not parse is blocked and the reason is reported.

            var options14 = new DataFenceGuardrailsOptions();
            options14.DisableAllGuardrails();
            options14.SchemaGuardrails.Enable();
            options14.SchemaGuardrails.AddTable("SalesLT.Product");
            options14.SchemaGuardrails.AddTable("SalesLT.SalesOrderHeader");
            options14.SchemaGuardrails.AddTable("sp_orders");

            var guardrails14 = new DataFenceGuardrails(options14);
            var input14 = new DataFenceInput { Sql = "SELECT FROM WHERE ((" };
            Console.WriteLine("   Input: " + input14.Sql);
            var result14 = guardrails14.Validate(input14);
            Console.WriteLine("   Result: " + (result14.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation14 in result14.Violations) Console.WriteLine("   Reason: " + violation14.Code + " (" + violation14.Severity + ") - " + violation14.Message);
            Console.WriteLine();
        }
    }
}
