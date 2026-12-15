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
            var options = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options.DisableAllGuardrails();
            options.SchemaGuardrails.Enable();

            options.SchemaGuardrails.AddTable("SalesLT.Product");
            options.SchemaGuardrails.AddTable("SalesLT.SalesOrderHeader");
            options.SchemaGuardrails.AddTable("sp_orders");
            var guardrails = new DataFenceGuardrails(options);

            Console.WriteLine("1. (approved) Known table");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SchemaGuardrails, DataFenceSection.Enable, SchemaSection.AddTable, DataFenceInput.Sql, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The table SalesLT.Product was added with AddTable.
            // It shows a listed table is approved.

            var input1 = new DataFenceInput { Sql = "SELECT * FROM SalesLT.Product" };
            Console.WriteLine("   Input: " + input1.Sql);

            var result1 = guardrails.Validate(input1);
            Console.WriteLine("   Result: " + (result1.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation1 in result1.Violations) Console.WriteLine("   Reason: " + violation1.Code + " (" + violation1.Severity + ") - " + violation1.Message);
            Console.WriteLine();

            Console.WriteLine("2. (approved) Case and brackets are ignored");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SchemaGuardrails, DataFenceSection.Enable, SchemaSection.AddTable, DataFenceInput.Sql, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The SQL names the table in other letter case and with brackets.
            // It shows the table name is matched ignoring case and brackets.

            var input2 = new DataFenceInput { Sql = "SELECT * FROM [SALESLT].[salesorderheader]" };
            Console.WriteLine("   Input: " + input2.Sql);

            var result2 = guardrails.Validate(input2);
            Console.WriteLine("   Result: " + (result2.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation2 in result2.Violations) Console.WriteLine("   Reason: " + violation2.Code + " (" + violation2.Severity + ") - " + violation2.Message);
            Console.WriteLine();

            Console.WriteLine("3. (approved) Several known tables");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SchemaGuardrails, DataFenceSection.Enable, SchemaSection.AddTable, DataFenceInput.Sql, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // Both tables in the join were added with AddTable.
            // It shows a query is approved when every table is listed.

            var input3 = new DataFenceInput { Sql = "SELECT p.Name FROM SalesLT.Product p JOIN SalesLT.SalesOrderHeader o ON o.SalesOrderID = p.ProductID" };
            Console.WriteLine("   Input: " + input3.Sql);

            var result3 = guardrails.Validate(input3);
            Console.WriteLine("   Result: " + (result3.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation3 in result3.Violations) Console.WriteLine("   Reason: " + violation3.Code + " (" + violation3.Severity + ") - " + violation3.Message);
            Console.WriteLine();

            Console.WriteLine("4. (approved) Dangerous-looking prefix, but listed: allowed");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SchemaGuardrails, DataFenceSection.Enable, SchemaSection.AddTable, DataFenceInput.Sql, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The name sp_orders looks like a system procedure, but it was added with AddTable.
            // It shows a name the customer listed on purpose is allowed.

            var input4 = new DataFenceInput { Sql = "EXEC sp_orders" };
            Console.WriteLine("   Input: " + input4.Sql);

            var result4 = guardrails.Validate(input4);
            Console.WriteLine("   Result: " + (result4.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation4 in result4.Violations) Console.WriteLine("   Reason: " + violation4.Code + " (" + violation4.Severity + ") - " + violation4.Message);
            Console.WriteLine();

            Console.WriteLine("5. (approved) CTE name is not a table");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SchemaGuardrails, DataFenceSection.Enable, SchemaSection.AddTable, DataFenceInput.Sql, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The CTE x is a name inside the query, and the only real table is SalesLT.Product.
            // It shows a CTE name is not checked as a table.

            var input5 = new DataFenceInput { Sql = "WITH x AS (SELECT * FROM SalesLT.Product) SELECT * FROM x" };
            Console.WriteLine("   Input: " + input5.Sql);

            var result5 = guardrails.Validate(input5);
            Console.WriteLine("   Result: " + (result5.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation5 in result5.Violations) Console.WriteLine("   Reason: " + violation5.Code + " (" + violation5.Severity + ") - " + violation5.Message);
            Console.WriteLine();

            Console.WriteLine("6. (approved) Table alias");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SchemaGuardrails, DataFenceSection.Enable, SchemaSection.AddTable, DataFenceInput.Sql, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The query gives SalesLT.Product the alias p.
            // It shows an alias is not checked as a table.

            var input6 = new DataFenceInput { Sql = "SELECT p.Name FROM SalesLT.Product AS p" };
            Console.WriteLine("   Input: " + input6.Sql);

            var result6 = guardrails.Validate(input6);
            Console.WriteLine("   Result: " + (result6.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation6 in result6.Violations) Console.WriteLine("   Reason: " + violation6.Code + " (" + violation6.Severity + ") - " + violation6.Message);
            Console.WriteLine();

            Console.WriteLine("7. (approved) Known table inside a subquery");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SchemaGuardrails, DataFenceSection.Enable, SchemaSection.AddTable, DataFenceInput.Sql, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The subquery reads a listed table.
            // It shows a listed table inside a subquery is approved.

            var input7 = new DataFenceInput { Sql = "SELECT * FROM SalesLT.Product WHERE ProductID IN (SELECT SalesOrderID FROM SalesLT.SalesOrderHeader)" };
            Console.WriteLine("   Input: " + input7.Sql);

            var result7 = guardrails.Validate(input7);
            Console.WriteLine("   Result: " + (result7.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation7 in result7.Violations) Console.WriteLine("   Reason: " + violation7.Code + " (" + violation7.Severity + ") - " + violation7.Message);
            Console.WriteLine();

            Console.WriteLine("8. (blocked) Unmapped table: not in the allowlist");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SchemaGuardrails, DataFenceSection.Enable, SchemaSection.AddTable, DataFenceInput.Sql, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The table Salaries was never added with AddTable.
            // It shows a table that is not listed is blocked and the reason is reported.

            var input8 = new DataFenceInput { Sql = "SELECT * FROM SalesLT.Product p JOIN Salaries s ON s.Id = p.ProductID" };
            Console.WriteLine("   Input: " + input8.Sql);

            var result8 = guardrails.Validate(input8);
            Console.WriteLine("   Result: " + (result8.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation8 in result8.Violations) Console.WriteLine("   Reason: " + violation8.Code + " (" + violation8.Severity + ") - " + violation8.Message);
            Console.WriteLine();

            Console.WriteLine("9. (blocked) System catalog: sys.objects");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SchemaGuardrails, DataFenceSection.Enable, SchemaSection.AddTable, DataFenceInput.Sql, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The query reads the sys catalog, and system objects are always rejected.
            // It shows the system catalog is blocked and the reason is reported.

            var input9 = new DataFenceInput { Sql = "SELECT * FROM sys.objects" };
            Console.WriteLine("   Input: " + input9.Sql);

            var result9 = guardrails.Validate(input9);
            Console.WriteLine("   Result: " + (result9.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation9 in result9.Violations) Console.WriteLine("   Reason: " + violation9.Code + " (" + violation9.Severity + ") - " + violation9.Message);
            Console.WriteLine();

            Console.WriteLine("10. (blocked) System catalog: INFORMATION_SCHEMA");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SchemaGuardrails, DataFenceSection.Enable, SchemaSection.AddTable, DataFenceInput.Sql, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The query reads INFORMATION_SCHEMA, and system objects are always rejected.
            // It shows the system catalog is blocked and the reason is reported.

            var input10 = new DataFenceInput { Sql = "SELECT * FROM INFORMATION_SCHEMA.TABLES" };
            Console.WriteLine("   Input: " + input10.Sql);

            var result10 = guardrails.Validate(input10);
            Console.WriteLine("   Result: " + (result10.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation10 in result10.Violations) Console.WriteLine("   Reason: " + violation10.Code + " (" + violation10.Severity + ") - " + violation10.Message);
            Console.WriteLine();

            Console.WriteLine("11. (blocked) Cross-database system object");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SchemaGuardrails, DataFenceSection.Enable, SchemaSection.AddTable, DataFenceInput.Sql, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The query reads a system object in another database.
            // It shows the system object is blocked and the reason is reported.

            var input11 = new DataFenceInput { Sql = "SELECT * FROM master.sys.databases" };
            Console.WriteLine("   Input: " + input11.Sql);

            var result11 = guardrails.Validate(input11);
            Console.WriteLine("   Result: " + (result11.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation11 in result11.Violations) Console.WriteLine("   Reason: " + violation11.Code + " (" + violation11.Severity + ") - " + violation11.Message);
            Console.WriteLine();

            Console.WriteLine("12. (blocked) Dangerous prefix, not listed: blocked as system name");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SchemaGuardrails, DataFenceSection.Enable, SchemaSection.AddTable, DataFenceInput.Sql, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The name xp_cmdshell is a system procedure and was not listed.
            // It shows the procedure is blocked and the reason is reported.

            var input12 = new DataFenceInput { Sql = "EXEC xp_cmdshell 'dir'" };
            Console.WriteLine("   Input: " + input12.Sql);

            var result12 = guardrails.Validate(input12);
            Console.WriteLine("   Result: " + (result12.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation12 in result12.Violations) Console.WriteLine("   Reason: " + violation12.Code + " (" + violation12.Severity + ") - " + violation12.Message);
            Console.WriteLine();

            Console.WriteLine("13. (blocked) Unmapped table hidden in a subquery");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SchemaGuardrails, DataFenceSection.Enable, SchemaSection.AddTable, DataFenceInput.Sql, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The subquery reads the table Salaries, which is not listed.
            // It shows a table hidden in a subquery is blocked and the reason is reported.

            var input13 = new DataFenceInput { Sql = "SELECT * FROM SalesLT.Product WHERE ProductID IN (SELECT ProductID FROM Salaries)" };
            Console.WriteLine("   Input: " + input13.Sql);

            var result13 = guardrails.Validate(input13);
            Console.WriteLine("   Result: " + (result13.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation13 in result13.Violations) Console.WriteLine("   Reason: " + violation13.Code + " (" + violation13.Severity + ") - " + violation13.Message);
            Console.WriteLine();

            Console.WriteLine("14. (blocked) Unparsable SQL");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SchemaGuardrails, DataFenceSection.Enable, SchemaSection.AddTable, DataFenceInput.Sql, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The SQL cannot be parsed.
            // It shows SQL that does not parse is blocked and the reason is reported.

            var input14 = new DataFenceInput { Sql = "SELECT FROM WHERE ((" };
            Console.WriteLine("   Input: " + input14.Sql);

            var result14 = guardrails.Validate(input14);
            Console.WriteLine("   Result: " + (result14.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation14 in result14.Violations) Console.WriteLine("   Reason: " + violation14.Code + " (" + violation14.Severity + ") - " + violation14.Message);
            Console.WriteLine();
        }
    }
}
