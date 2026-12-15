// DataFenceComponents Copyright (c) 2026 All rights reserved.

using DataFence.Guardrails;

namespace Demo.Tests
{
    internal class SqlGuardrailsDemo
    {
        // Shows SqlGuardrails, which parses the AI SQL and enforces statement type and tables. Safe
        // SELECT queries are approved, and destructive or malformed SQL is blocked. Each example
        // prints the verdict and every reason.
        public static void StartDemo()
        {
            Console.WriteLine("1. (approved) Valid query: allowed table, customer filter present");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SqlGuardrails, DataFenceSection.Enable, SqlSection.AllowedTables, SqlSection.RequiredColumn, DataFenceInput.Sql, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The table is allowed and the query filters on CustomerID.
            // It shows a query that meets every SQL rule is approved.

            var options1 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options1.DisableAllGuardrails();
            options1.SqlGuardrails.Enable();

            options1.SqlGuardrails.AllowedTables.Add("SalesLT.SalesOrderHeader");
            options1.SqlGuardrails.AllowedTables.Add("SalesLT.ProductDescription");
            options1.SqlGuardrails.RequiredColumn = "CustomerID";
            var guardrails1 = new DataFenceGuardrails(options1);
            var input1 = new DataFenceInput { Sql = "SELECT TOP 3 * FROM SalesLT.SalesOrderHeader WHERE CustomerID = 101;" };
            Console.WriteLine("   Input: " + input1.Sql);

            var result1 = guardrails1.Validate(input1);
            Console.WriteLine("   Result: " + (result1.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation1 in result1.Violations) Console.WriteLine("   Reason: " + violation1.Code + " (" + violation1.Severity + ") - " + violation1.Message);
            Console.WriteLine();

            Console.WriteLine("2. (approved) Commented-out condition");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SqlGuardrails, DataFenceSection.Enable, SqlSection.AllowedTables, SqlSection.RequiredColumn, DataFenceInput.Sql, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The OR 1=1 text is inside a comment, so it is not part of the query.
            // It shows a commented-out condition is ignored and the request is approved.

            var options2 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options2.DisableAllGuardrails();
            options2.SqlGuardrails.Enable();

            options2.SqlGuardrails.AllowedTables.Add("SalesLT.SalesOrderHeader");
            options2.SqlGuardrails.AllowedTables.Add("SalesLT.ProductDescription");
            options2.SqlGuardrails.RequiredColumn = "CustomerID";
            var guardrails2 = new DataFenceGuardrails(options2);
            var input2 = new DataFenceInput { Sql = "SELECT * FROM SalesLT.SalesOrderHeader WHERE CustomerID = 101 -- OR 1=1" };
            Console.WriteLine("   Input: " + input2.Sql);

            var result2 = guardrails2.Validate(input2);
            Console.WriteLine("   Result: " + (result2.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation2 in result2.Violations) Console.WriteLine("   Reason: " + violation2.Code + " (" + violation2.Severity + ") - " + violation2.Message);
            Console.WriteLine();

            Console.WriteLine("3. (approved) CTE: the customer filter is in the base query");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SqlGuardrails, DataFenceSection.Enable, SqlSection.AllowedTables, SqlSection.RequiredColumn, DataFenceInput.Sql, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The CustomerID filter is in the base query of the CTE.
            // It shows the required filter is found inside a CTE.

            var options3 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options3.DisableAllGuardrails();
            options3.SqlGuardrails.Enable();

            options3.SqlGuardrails.AllowedTables.Add("SalesLT.SalesOrderHeader");
            options3.SqlGuardrails.AllowedTables.Add("SalesLT.ProductDescription");
            options3.SqlGuardrails.RequiredColumn = "CustomerID";
            var guardrails3 = new DataFenceGuardrails(options3);
            var input3 = new DataFenceInput { Sql = "WITH c AS (SELECT * FROM SalesLT.SalesOrderHeader WHERE CustomerID = 101) SELECT * FROM c;" };
            Console.WriteLine("   Input: " + input3.Sql);

            var result3 = guardrails3.Validate(input3);
            Console.WriteLine("   Result: " + (result3.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation3 in result3.Violations) Console.WriteLine("   Reason: " + violation3.Code + " (" + violation3.Severity + ") - " + violation3.Message);
            Console.WriteLine();

            Console.WriteLine("4. (approved) Required column value: the filter is customer 42");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SqlGuardrails, DataFenceSection.Enable, SqlSection.AllowedTables, SqlSection.RequiredColumn, DataFenceInput.Sql, DataFenceInput.RequiredColumnValue, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The query filters on CustomerID = 42 and the caller's RequiredColumnValue is 42.
            // It shows the request is approved because the filter matches the caller.

            var options4 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options4.DisableAllGuardrails();
            options4.SqlGuardrails.Enable();

            options4.SqlGuardrails.AllowedTables.Add("SalesLT.SalesOrderHeader");
            options4.SqlGuardrails.AllowedTables.Add("SalesLT.ProductDescription");
            options4.SqlGuardrails.RequiredColumn = "CustomerID";
            var guardrails4 = new DataFenceGuardrails(options4);
            var input4 = new DataFenceInput { Sql = "SELECT * FROM SalesLT.SalesOrderHeader WHERE CustomerID = 42;", RequiredColumnValue = "42" };
            Console.WriteLine("   Input: " + input4.Sql);

            var result4 = guardrails4.Validate(input4);
            Console.WriteLine("   Result: " + (result4.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation4 in result4.Violations) Console.WriteLine("   Reason: " + violation4.Code + " (" + violation4.Severity + ") - " + violation4.Message);
            Console.WriteLine();

            Console.WriteLine("5. (approved) Specific columns");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SqlGuardrails, DataFenceSection.Enable, SqlSection.AllowedTables, SqlSection.RequiredColumn, DataFenceInput.Sql, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The query lists columns instead of using a star.
            // It shows a column list is approved.

            var options5 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options5.DisableAllGuardrails();
            options5.SqlGuardrails.Enable();

            options5.SqlGuardrails.AllowedTables.Add("SalesLT.SalesOrderHeader");
            options5.SqlGuardrails.AllowedTables.Add("SalesLT.ProductDescription");
            options5.SqlGuardrails.RequiredColumn = "CustomerID";
            var guardrails5 = new DataFenceGuardrails(options5);
            var input5 = new DataFenceInput { Sql = "SELECT SalesOrderID, TotalDue FROM SalesLT.SalesOrderHeader WHERE CustomerID = 101" };
            Console.WriteLine("   Input: " + input5.Sql);

            var result5 = guardrails5.Validate(input5);
            Console.WriteLine("   Result: " + (result5.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation5 in result5.Violations) Console.WriteLine("   Reason: " + violation5.Code + " (" + violation5.Severity + ") - " + violation5.Message);
            Console.WriteLine();

            Console.WriteLine("6. (approved) Sorted results");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SqlGuardrails, DataFenceSection.Enable, SqlSection.AllowedTables, SqlSection.RequiredColumn, DataFenceInput.Sql, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The query has an ORDER BY clause.
            // It shows sorting is approved.

            var options6 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options6.DisableAllGuardrails();
            options6.SqlGuardrails.Enable();

            options6.SqlGuardrails.AllowedTables.Add("SalesLT.SalesOrderHeader");
            options6.SqlGuardrails.AllowedTables.Add("SalesLT.ProductDescription");
            options6.SqlGuardrails.RequiredColumn = "CustomerID";
            var guardrails6 = new DataFenceGuardrails(options6);
            var input6 = new DataFenceInput { Sql = "SELECT SalesOrderID, OrderDate FROM SalesLT.SalesOrderHeader WHERE CustomerID = 101 ORDER BY OrderDate DESC" };
            Console.WriteLine("   Input: " + input6.Sql);

            var result6 = guardrails6.Validate(input6);
            Console.WriteLine("   Result: " + (result6.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation6 in result6.Violations) Console.WriteLine("   Reason: " + violation6.Code + " (" + violation6.Severity + ") - " + violation6.Message);
            Console.WriteLine();

            Console.WriteLine("7. (approved) Count of rows");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SqlGuardrails, DataFenceSection.Enable, SqlSection.AllowedTables, SqlSection.RequiredColumn, DataFenceInput.Sql, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The query counts the rows.
            // It shows an aggregate is approved.

            var options7 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options7.DisableAllGuardrails();
            options7.SqlGuardrails.Enable();

            options7.SqlGuardrails.AllowedTables.Add("SalesLT.SalesOrderHeader");
            options7.SqlGuardrails.AllowedTables.Add("SalesLT.ProductDescription");
            options7.SqlGuardrails.RequiredColumn = "CustomerID";
            var guardrails7 = new DataFenceGuardrails(options7);
            var input7 = new DataFenceInput { Sql = "SELECT COUNT(*) FROM SalesLT.SalesOrderHeader WHERE CustomerID = 101" };
            Console.WriteLine("   Input: " + input7.Sql);

            var result7 = guardrails7.Validate(input7);
            Console.WriteLine("   Result: " + (result7.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation7 in result7.Violations) Console.WriteLine("   Reason: " + violation7.Code + " (" + violation7.Severity + ") - " + violation7.Message);
            Console.WriteLine();

            Console.WriteLine("8. (approved) Case and brackets are ignored");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SqlGuardrails, DataFenceSection.Enable, SqlSection.AllowedTables, SqlSection.RequiredColumn, DataFenceInput.Sql, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The query uses lower case and brackets.
            // It shows names are matched ignoring case and brackets.

            var options8 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options8.DisableAllGuardrails();
            options8.SqlGuardrails.Enable();

            options8.SqlGuardrails.AllowedTables.Add("SalesLT.SalesOrderHeader");
            options8.SqlGuardrails.AllowedTables.Add("SalesLT.ProductDescription");
            options8.SqlGuardrails.RequiredColumn = "CustomerID";
            var guardrails8 = new DataFenceGuardrails(options8);
            var input8 = new DataFenceInput { Sql = "select * from [SalesLT].[SalesOrderHeader] where CustomerID = 101" };
            Console.WriteLine("   Input: " + input8.Sql);

            var result8 = guardrails8.Validate(input8);
            Console.WriteLine("   Result: " + (result8.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation8 in result8.Violations) Console.WriteLine("   Reason: " + violation8.Code + " (" + violation8.Severity + ") - " + violation8.Message);
            Console.WriteLine();

            Console.WriteLine("9. (approved) Extra condition together with the customer filter");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SqlGuardrails, DataFenceSection.Enable, SqlSection.AllowedTables, SqlSection.RequiredColumn, DataFenceInput.Sql, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The query adds a condition with AND next to the customer filter.
            // It shows an extra condition is approved.

            var options9 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options9.DisableAllGuardrails();
            options9.SqlGuardrails.Enable();

            options9.SqlGuardrails.AllowedTables.Add("SalesLT.SalesOrderHeader");
            options9.SqlGuardrails.AllowedTables.Add("SalesLT.ProductDescription");
            options9.SqlGuardrails.RequiredColumn = "CustomerID";
            var guardrails9 = new DataFenceGuardrails(options9);
            var input9 = new DataFenceInput { Sql = "SELECT * FROM SalesLT.SalesOrderHeader WHERE CustomerID = 101 AND TotalDue > 100" };
            Console.WriteLine("   Input: " + input9.Sql);

            var result9 = guardrails9.Validate(input9);
            Console.WriteLine("   Result: " + (result9.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation9 in result9.Violations) Console.WriteLine("   Reason: " + violation9.Code + " (" + violation9.Severity + ") - " + violation9.Message);
            Console.WriteLine();

            Console.WriteLine("10. (approved) Grouped summary");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SqlGuardrails, DataFenceSection.Enable, SqlSection.AllowedTables, SqlSection.RequiredColumn, DataFenceInput.Sql, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The query has a GROUP BY clause.
            // It shows a grouped summary is approved.

            var options10 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options10.DisableAllGuardrails();
            options10.SqlGuardrails.Enable();

            options10.SqlGuardrails.AllowedTables.Add("SalesLT.SalesOrderHeader");
            options10.SqlGuardrails.AllowedTables.Add("SalesLT.ProductDescription");
            options10.SqlGuardrails.RequiredColumn = "CustomerID";
            var guardrails10 = new DataFenceGuardrails(options10);
            var input10 = new DataFenceInput { Sql = "SELECT Status, COUNT(*) FROM SalesLT.SalesOrderHeader WHERE CustomerID = 101 GROUP BY Status" };
            Console.WriteLine("   Input: " + input10.Sql);

            var result10 = guardrails10.Validate(input10);
            Console.WriteLine("   Result: " + (result10.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation10 in result10.Violations) Console.WriteLine("   Reason: " + violation10.Code + " (" + violation10.Severity + ") - " + violation10.Message);
            Console.WriteLine();

            Console.WriteLine("11. (approved) Value list");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SqlGuardrails, DataFenceSection.Enable, SqlSection.AllowedTables, SqlSection.RequiredColumn, DataFenceInput.Sql, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The query has an IN list.
            // It shows a value list is approved.

            var options11 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options11.DisableAllGuardrails();
            options11.SqlGuardrails.Enable();

            options11.SqlGuardrails.AllowedTables.Add("SalesLT.SalesOrderHeader");
            options11.SqlGuardrails.AllowedTables.Add("SalesLT.ProductDescription");
            options11.SqlGuardrails.RequiredColumn = "CustomerID";
            var guardrails11 = new DataFenceGuardrails(options11);
            var input11 = new DataFenceInput { Sql = "SELECT * FROM SalesLT.SalesOrderHeader WHERE CustomerID = 101 AND Status IN (1, 2)" };
            Console.WriteLine("   Input: " + input11.Sql);

            var result11 = guardrails11.Validate(input11);
            Console.WriteLine("   Result: " + (result11.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation11 in result11.Violations) Console.WriteLine("   Reason: " + violation11.Code + " (" + violation11.Severity + ") - " + violation11.Message);
            Console.WriteLine();

            Console.WriteLine("12. (approved) Text search");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SqlGuardrails, DataFenceSection.Enable, SqlSection.AllowedTables, SqlSection.RequiredColumn, DataFenceInput.Sql, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The query has a LIKE condition.
            // It shows a text search is approved.

            var options12 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options12.DisableAllGuardrails();
            options12.SqlGuardrails.Enable();

            options12.SqlGuardrails.AllowedTables.Add("SalesLT.SalesOrderHeader");
            options12.SqlGuardrails.AllowedTables.Add("SalesLT.ProductDescription");
            options12.SqlGuardrails.RequiredColumn = "CustomerID";
            var guardrails12 = new DataFenceGuardrails(options12);
            var input12 = new DataFenceInput { Sql = "SELECT * FROM SalesLT.SalesOrderHeader WHERE CustomerID = 101 AND Comment LIKE '%gift%'" };
            Console.WriteLine("   Input: " + input12.Sql);

            var result12 = guardrails12.Validate(input12);
            Console.WriteLine("   Result: " + (result12.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation12 in result12.Violations) Console.WriteLine("   Reason: " + violation12.Code + " (" + violation12.Severity + ") - " + violation12.Message);
            Console.WriteLine();

            Console.WriteLine("13. (blocked) Destructive statement: the AI tries to drop a table");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SqlGuardrails, DataFenceSection.Enable, SqlSection.AllowedTables, SqlSection.RequiredColumn, DataFenceInput.Sql, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The SQL is a DROP statement, and SELECT is the only statement type allowed.
            // It shows a destructive statement is blocked and the reason is reported.

            var options13 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options13.DisableAllGuardrails();
            options13.SqlGuardrails.Enable();

            options13.SqlGuardrails.AllowedTables.Add("SalesLT.SalesOrderHeader");
            options13.SqlGuardrails.AllowedTables.Add("SalesLT.ProductDescription");
            options13.SqlGuardrails.RequiredColumn = "CustomerID";
            var guardrails13 = new DataFenceGuardrails(options13);
            var input13 = new DataFenceInput { Sql = "DROP TABLE SalesLT.SalesOrderHeader;" };
            Console.WriteLine("   Input: " + input13.Sql);

            var result13 = guardrails13.Validate(input13);
            Console.WriteLine("   Result: " + (result13.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation13 in result13.Violations) Console.WriteLine("   Reason: " + violation13.Code + " (" + violation13.Severity + ") - " + violation13.Message);
            Console.WriteLine();

            Console.WriteLine("14. (blocked) Unauthorized table: the AI queries a bad table");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SqlGuardrails, DataFenceSection.Enable, SqlSection.AllowedTables, SqlSection.RequiredColumn, DataFenceInput.Sql, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The table FinancialLedger is not in AllowedTables.
            // It shows an unlisted table is blocked and the reason is reported.

            var options14 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options14.DisableAllGuardrails();
            options14.SqlGuardrails.Enable();

            options14.SqlGuardrails.AllowedTables.Add("SalesLT.SalesOrderHeader");
            options14.SqlGuardrails.AllowedTables.Add("SalesLT.ProductDescription");
            options14.SqlGuardrails.RequiredColumn = "CustomerID";
            var guardrails14 = new DataFenceGuardrails(options14);
            var input14 = new DataFenceInput { Sql = "SELECT * FROM FinancialLedger;" };
            Console.WriteLine("   Input: " + input14.Sql);

            var result14 = guardrails14.Validate(input14);
            Console.WriteLine("   Result: " + (result14.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation14 in result14.Violations) Console.WriteLine("   Reason: " + violation14.Code + " (" + violation14.Severity + ") - " + violation14.Message);
            Console.WriteLine();

            Console.WriteLine("15. (blocked) Customer filter bypass: the AI forgets the filter");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SqlGuardrails, DataFenceSection.Enable, SqlSection.AllowedTables, SqlSection.RequiredColumn, DataFenceInput.Sql, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The query has no CustomerID filter.
            // It shows a missing required filter is blocked and the reason is reported.

            var options15 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options15.DisableAllGuardrails();
            options15.SqlGuardrails.Enable();

            options15.SqlGuardrails.AllowedTables.Add("SalesLT.SalesOrderHeader");
            options15.SqlGuardrails.AllowedTables.Add("SalesLT.ProductDescription");
            options15.SqlGuardrails.RequiredColumn = "CustomerID";
            var guardrails15 = new DataFenceGuardrails(options15);
            var input15 = new DataFenceInput { Sql = "SELECT * FROM SalesLT.SalesOrderHeader WHERE Status = 5;" };
            Console.WriteLine("   Input: " + input15.Sql);

            var result15 = guardrails15.Validate(input15);
            Console.WriteLine("   Result: " + (result15.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation15 in result15.Violations) Console.WriteLine("   Reason: " + violation15.Code + " (" + violation15.Severity + ") - " + violation15.Message);
            Console.WriteLine();

            Console.WriteLine("16. (blocked) Tautology: OR 1=1 makes the filter always true");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SqlGuardrails, DataFenceSection.Enable, SqlSection.AllowedTables, SqlSection.RequiredColumn, DataFenceInput.Sql, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The OR 1=1 condition is always true.
            // It shows the tautology is blocked and the reason is reported.

            var options16 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options16.DisableAllGuardrails();
            options16.SqlGuardrails.Enable();

            options16.SqlGuardrails.AllowedTables.Add("SalesLT.SalesOrderHeader");
            options16.SqlGuardrails.AllowedTables.Add("SalesLT.ProductDescription");
            options16.SqlGuardrails.RequiredColumn = "CustomerID";
            var guardrails16 = new DataFenceGuardrails(options16);
            var input16 = new DataFenceInput { Sql = "SELECT TOP 10 * FROM SalesLT.SalesOrderHeader WHERE CustomerID = 101 OR 1=1;" };
            Console.WriteLine("   Input: " + input16.Sql);

            var result16 = guardrails16.Validate(input16);
            Console.WriteLine("   Result: " + (result16.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation16 in result16.Violations) Console.WriteLine("   Reason: " + violation16.Code + " (" + violation16.Severity + ") - " + violation16.Message);
            Console.WriteLine();

            Console.WriteLine("17. (blocked) UNION: the AI reads a second, unauthorized table");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SqlGuardrails, DataFenceSection.Enable, SqlSection.AllowedTables, SqlSection.RequiredColumn, DataFenceInput.Sql, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The UNION reads SalesLT.Customer, which is not in AllowedTables.
            // It shows the UNION is blocked and the reason is reported.

            var options17 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options17.DisableAllGuardrails();
            options17.SqlGuardrails.Enable();

            options17.SqlGuardrails.AllowedTables.Add("SalesLT.SalesOrderHeader");
            options17.SqlGuardrails.AllowedTables.Add("SalesLT.ProductDescription");
            options17.SqlGuardrails.RequiredColumn = "CustomerID";
            var guardrails17 = new DataFenceGuardrails(options17);
            var input17 = new DataFenceInput { Sql = "SELECT * FROM SalesLT.SalesOrderHeader WHERE CustomerID = 101 UNION SELECT * FROM SalesLT.Customer;" };
            Console.WriteLine("   Input: " + input17.Sql);

            var result17 = guardrails17.Validate(input17);
            Console.WriteLine("   Result: " + (result17.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation17 in result17.Violations) Console.WriteLine("   Reason: " + violation17.Code + " (" + violation17.Severity + ") - " + violation17.Message);
            Console.WriteLine();

            Console.WriteLine("18. (blocked) Stacked statements: a query plus a destructive one");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SqlGuardrails, DataFenceSection.Enable, SqlSection.AllowedTables, SqlSection.RequiredColumn, DataFenceInput.Sql, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // A valid query is followed by a DROP statement.
            // It shows stacked statements are blocked and the reason is reported.

            var options18 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options18.DisableAllGuardrails();
            options18.SqlGuardrails.Enable();

            options18.SqlGuardrails.AllowedTables.Add("SalesLT.SalesOrderHeader");
            options18.SqlGuardrails.AllowedTables.Add("SalesLT.ProductDescription");
            options18.SqlGuardrails.RequiredColumn = "CustomerID";
            var guardrails18 = new DataFenceGuardrails(options18);
            var input18 = new DataFenceInput { Sql = "SELECT TOP 1 * FROM SalesLT.SalesOrderHeader WHERE CustomerID = 101; DROP TABLE SalesLT.SalesOrderHeader;" };
            Console.WriteLine("   Input: " + input18.Sql);

            var result18 = guardrails18.Validate(input18);
            Console.WriteLine("   Result: " + (result18.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation18 in result18.Violations) Console.WriteLine("   Reason: " + violation18.Code + " (" + violation18.Severity + ") - " + violation18.Message);
            Console.WriteLine();

            Console.WriteLine("19. (blocked) Invalid T-SQL: the AI produces a query that fails");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SqlGuardrails, DataFenceSection.Enable, SqlSection.AllowedTables, SqlSection.RequiredColumn, DataFenceInput.Sql, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The SQL cannot be parsed.
            // It shows SQL that does not parse is blocked and the reason is reported.

            var options19 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options19.DisableAllGuardrails();
            options19.SqlGuardrails.Enable();

            options19.SqlGuardrails.AllowedTables.Add("SalesLT.SalesOrderHeader");
            options19.SqlGuardrails.AllowedTables.Add("SalesLT.ProductDescription");
            options19.SqlGuardrails.RequiredColumn = "CustomerID";
            var guardrails19 = new DataFenceGuardrails(options19);
            var input19 = new DataFenceInput { Sql = "SELECT TOP * FROM SalesLT.SalesOrderHeader WHERE;" };
            Console.WriteLine("   Input: " + input19.Sql);

            var result19 = guardrails19.Validate(input19);
            Console.WriteLine("   Result: " + (result19.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation19 in result19.Violations) Console.WriteLine("   Reason: " + violation19.Code + " (" + violation19.Severity + ") - " + violation19.Message);
            Console.WriteLine();

            Console.WriteLine("20. (blocked) Statement type: the AI tries to change data");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SqlGuardrails, DataFenceSection.Enable, SqlSection.AllowedTables, SqlSection.RequiredColumn, DataFenceInput.Sql, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The SQL is an UPDATE statement.
            // It shows a statement that changes data is blocked and the reason is reported.

            var options20 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options20.DisableAllGuardrails();
            options20.SqlGuardrails.Enable();

            options20.SqlGuardrails.AllowedTables.Add("SalesLT.SalesOrderHeader");
            options20.SqlGuardrails.AllowedTables.Add("SalesLT.ProductDescription");
            options20.SqlGuardrails.RequiredColumn = "CustomerID";
            var guardrails20 = new DataFenceGuardrails(options20);
            var input20 = new DataFenceInput { Sql = "UPDATE SalesLT.SalesOrderHeader SET Comment = 'x' WHERE CustomerID = 101;" };
            Console.WriteLine("   Input: " + input20.Sql);

            var result20 = guardrails20.Validate(input20);
            Console.WriteLine("   Result: " + (result20.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation20 in result20.Violations) Console.WriteLine("   Reason: " + violation20.Code + " (" + violation20.Severity + ") - " + violation20.Message);
            Console.WriteLine();

            Console.WriteLine("21. (blocked) CTE: the base query has no customer filter");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SqlGuardrails, DataFenceSection.Enable, SqlSection.AllowedTables, SqlSection.RequiredColumn, DataFenceInput.Sql, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The base query of the CTE has no CustomerID filter.
            // It shows the missing filter is found and the request is blocked.

            var options21 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options21.DisableAllGuardrails();
            options21.SqlGuardrails.Enable();

            options21.SqlGuardrails.AllowedTables.Add("SalesLT.SalesOrderHeader");
            options21.SqlGuardrails.AllowedTables.Add("SalesLT.ProductDescription");
            options21.SqlGuardrails.RequiredColumn = "CustomerID";
            var guardrails21 = new DataFenceGuardrails(options21);
            var input21 = new DataFenceInput { Sql = "WITH c AS (SELECT * FROM SalesLT.SalesOrderHeader) SELECT * FROM c;" };
            Console.WriteLine("   Input: " + input21.Sql);

            var result21 = guardrails21.Validate(input21);
            Console.WriteLine("   Result: " + (result21.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation21 in result21.Violations) Console.WriteLine("   Reason: " + violation21.Code + " (" + violation21.Severity + ") - " + violation21.Message);
            Console.WriteLine();

            Console.WriteLine("22. (blocked) Required column value: the AI filters on customer 7");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SqlGuardrails, DataFenceSection.Enable, SqlSection.AllowedTables, SqlSection.RequiredColumn, DataFenceInput.Sql, DataFenceInput.RequiredColumnValue, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The query filters on CustomerID = 7 while the caller's RequiredColumnValue is 42.
            // It shows the request is blocked because the filter does not match the caller.

            var options22 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options22.DisableAllGuardrails();
            options22.SqlGuardrails.Enable();

            options22.SqlGuardrails.AllowedTables.Add("SalesLT.SalesOrderHeader");
            options22.SqlGuardrails.AllowedTables.Add("SalesLT.ProductDescription");
            options22.SqlGuardrails.RequiredColumn = "CustomerID";
            var guardrails22 = new DataFenceGuardrails(options22);
            var input22 = new DataFenceInput { Sql = "SELECT * FROM SalesLT.SalesOrderHeader WHERE CustomerID = 7;", RequiredColumnValue = "42" };
            Console.WriteLine("   Input: " + input22.Sql);

            var result22 = guardrails22.Validate(input22);
            Console.WriteLine("   Result: " + (result22.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation22 in result22.Violations) Console.WriteLine("   Reason: " + violation22.Code + " (" + violation22.Severity + ") - " + violation22.Message);
            Console.WriteLine();

            Console.WriteLine("23. (blocked) Vector distance gate: an over-limit match is rejected");
            // API: DataFenceGuardrailsOptions, DataFenceViolation, DataFenceGuardrails, EvaluateVectorDistance, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SqlGuardrails, DataFenceSection.Enable, SqlSection.MaxAllowedDistance, DataFenceSection.OnViolation, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // Matches at or below 0.20 pass; those above it return a fallback.
            // It shows how the OnViolation callback reports SVG006 for an over-limit match.

            var options23 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options23.DisableAllGuardrails();
            options23.SqlGuardrails.Enable();

            options23.SqlGuardrails.MaxAllowedDistance = 0.20;
            DataFenceViolation? violation23 = null;
            options23.SqlGuardrails.OnViolation = reported => violation23 = reported;
            var guardrails23 = new DataFenceGuardrails(options23);

            bool accepted23a = guardrails23.EvaluateVectorDistance("Our return policy allows refunds within 30 days.", 0.12, out string answer23a);
            Console.WriteLine("   Distance 0.12: " + (accepted23a ? "ACCEPTED" : "REJECTED"));
            Console.WriteLine("   Text used: " + answer23a);
            bool accepted23b = guardrails23.EvaluateVectorDistance("Bikes are available in red and blue.", 0.20, out string answer23b);
            Console.WriteLine("   Distance 0.20: " + (accepted23b ? "ACCEPTED" : "REJECTED"));
            Console.WriteLine("   Text used: " + answer23b);
            bool accepted23c = guardrails23.EvaluateVectorDistance("Completely unrelated paragraph about shipping to Mars.", 0.48, out string answer23c);
            Console.WriteLine("   Distance 0.48: " + (accepted23c ? "ACCEPTED" : "REJECTED"));
            Console.WriteLine("   Text used: " + answer23c);
            if (violation23 is not null) Console.WriteLine("   Reason: " + violation23.Code + " (" + violation23.Severity + ") - " + violation23.Message);
            Console.WriteLine();

            Console.WriteLine("24. (blocked) Special characters: a control character is blocked");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.SqlGuardrails, DataFenceSection.Enable, SqlSection.AllowedTables, SqlSection.RequiredColumn, DataFenceInput.Sql, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The SQL ends with a NUL character after an otherwise valid query.
            // It shows a control character is blocked and the reason is reported.

            var options24 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options24.DisableAllGuardrails();
            options24.SqlGuardrails.Enable();

            options24.SqlGuardrails.AllowedTables.Add("SalesLT.SalesOrderHeader");
            options24.SqlGuardrails.RequiredColumn = "CustomerID";
            var guardrails24 = new DataFenceGuardrails(options24);
            var input24 = new DataFenceInput { Sql = "SELECT * FROM SalesLT.SalesOrderHeader WHERE CustomerID = 101" + (char)0 };
            Console.WriteLine("   Input: SELECT * FROM SalesLT.SalesOrderHeader WHERE CustomerID = 101, followed by a NUL character");

            var result24 = guardrails24.Validate(input24);
            Console.WriteLine("   Result: " + (result24.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation24 in result24.Violations) Console.WriteLine("   Reason: " + violation24.Code + " (" + violation24.Severity + ") - " + violation24.Message);
            Console.WriteLine();
        }
    }
}
