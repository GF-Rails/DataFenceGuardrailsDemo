// DataFenceComponents Copyright (c) 2026 All rights reserved.

using System.Data;
using DataFence.Guardrails;

namespace Demo.Tests
{
    internal class DatabaseGuardrailsDemo
    {
        // Shows DatabaseGuardrails, which runs approved SQL on the connection you supply and
        // returns the rows. It shows that plain queries run, that MaxRows cuts the result, and that
        // other statements, a disabled database, a command timeout or no connection are blocked.
        public static void StartDemo()
        {
            if (Program.Simulated)
            {
                ((SimulatedDatabaseConnectionObject)Program.Connection).Delay = TimeSpan.Zero;
            }

            Console.WriteLine("1. (approved) Plain SELECT");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, Submit, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.DatabaseGuardrails, DataFenceSection.Enable, DatabaseSection.Connection, DataFenceInput.Sql, DataFenceResult.Approved, DataFenceResult.Data, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // An approved query is sent to the connection you own, and Submit returns the rows.
            // It shows a plain SELECT is approved and three rows come back.

            var options1 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options1.DisableAllGuardrails();
            options1.DatabaseGuardrails.Enable();

            options1.DatabaseGuardrails.Connection = Program.Connection;
            var guardrails1 = new DataFenceGuardrails(options1);
            var input1 = new DataFenceInput { Sql = "SELECT TOP 3 ProductID, Name FROM SalesLT.Product" };
            Console.WriteLine("   Input: " + input1.Sql);

            var result1 = guardrails1.Validate(input1);
            if (result1.Approved) result1 = guardrails1.Submit(result1);
            Console.WriteLine("   Result: " + (result1.Approved ? "APPROVED" : "BLOCKED"));
            Console.WriteLine("   Rows returned: " + (result1.Data?.Rows.Count ?? 0));
            foreach (var violation1 in result1.Violations) Console.WriteLine("   Reason: " + violation1.Code + " (" + violation1.Severity + ") - " + violation1.Message);
            Console.WriteLine();

            Console.WriteLine("2. (approved) Specific columns");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, Submit, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.DatabaseGuardrails, DataFenceSection.Enable, DatabaseSection.Connection, DataFenceInput.Sql, DataFenceResult.Approved, DataFenceResult.Data, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The query names the columns it needs instead of asking for every column.
            // It shows a SELECT of chosen columns is approved and the rows come back.

            var options2 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options2.DisableAllGuardrails();
            options2.DatabaseGuardrails.Enable();

            options2.DatabaseGuardrails.Connection = Program.Connection;
            var guardrails2 = new DataFenceGuardrails(options2);
            var input2 = new DataFenceInput { Sql = "SELECT TOP 3 ProductID, ListPrice FROM SalesLT.Product" };
            Console.WriteLine("   Input: " + input2.Sql);

            var result2 = guardrails2.Validate(input2);
            if (result2.Approved) result2 = guardrails2.Submit(result2);
            Console.WriteLine("   Result: " + (result2.Approved ? "APPROVED" : "BLOCKED"));
            Console.WriteLine("   Rows returned: " + (result2.Data?.Rows.Count ?? 0));
            foreach (var violation2 in result2.Violations) Console.WriteLine("   Reason: " + violation2.Code + " (" + violation2.Severity + ") - " + violation2.Message);
            Console.WriteLine();

            Console.WriteLine("3. (approved) Filtered query");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, Submit, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.DatabaseGuardrails, DataFenceSection.Enable, DatabaseSection.Connection, DataFenceInput.Sql, DataFenceResult.Approved, DataFenceResult.Data, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The query uses a WHERE clause to select only some rows.
            // It shows a filtered SELECT is approved and the rows come back.

            var options3 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options3.DisableAllGuardrails();
            options3.DatabaseGuardrails.Enable();

            options3.DatabaseGuardrails.Connection = Program.Connection;
            var guardrails3 = new DataFenceGuardrails(options3);
            var input3 = new DataFenceInput { Sql = "SELECT TOP 3 CustomerID FROM SalesLT.Customer WHERE CustomerID > 10" };
            Console.WriteLine("   Input: " + input3.Sql);

            var result3 = guardrails3.Validate(input3);
            if (result3.Approved) result3 = guardrails3.Submit(result3);
            Console.WriteLine("   Result: " + (result3.Approved ? "APPROVED" : "BLOCKED"));
            Console.WriteLine("   Rows returned: " + (result3.Data?.Rows.Count ?? 0));
            foreach (var violation3 in result3.Violations) Console.WriteLine("   Reason: " + violation3.Code + " (" + violation3.Severity + ") - " + violation3.Message);
            Console.WriteLine();

            Console.WriteLine("4. (approved) Sorted query");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, Submit, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.DatabaseGuardrails, DataFenceSection.Enable, DatabaseSection.Connection, DataFenceInput.Sql, DataFenceResult.Approved, DataFenceResult.Data, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The query uses ORDER BY to sort the rows.
            // It shows a sorted SELECT is approved and the rows come back.

            var options4 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options4.DisableAllGuardrails();
            options4.DatabaseGuardrails.Enable();

            options4.DatabaseGuardrails.Connection = Program.Connection;
            var guardrails4 = new DataFenceGuardrails(options4);
            var input4 = new DataFenceInput { Sql = "SELECT TOP 3 ProductID, Name FROM SalesLT.Product ORDER BY Name" };
            Console.WriteLine("   Input: " + input4.Sql);

            var result4 = guardrails4.Validate(input4);
            if (result4.Approved) result4 = guardrails4.Submit(result4);
            Console.WriteLine("   Result: " + (result4.Approved ? "APPROVED" : "BLOCKED"));
            Console.WriteLine("   Rows returned: " + (result4.Data?.Rows.Count ?? 0));
            foreach (var violation4 in result4.Violations) Console.WriteLine("   Reason: " + violation4.Code + " (" + violation4.Severity + ") - " + violation4.Message);
            Console.WriteLine();

            Console.WriteLine("5. (approved) Count of rows");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, Submit, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.DatabaseGuardrails, DataFenceSection.Enable, DatabaseSection.Connection, DataFenceInput.Sql, DataFenceResult.Approved, DataFenceResult.Data, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The query uses COUNT(*), so one row with the total comes back.
            // It shows an aggregate SELECT is approved and one row comes back.

            var options5 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options5.DisableAllGuardrails();
            options5.DatabaseGuardrails.Enable();

            options5.DatabaseGuardrails.Connection = Program.Connection;
            var guardrails5 = new DataFenceGuardrails(options5);
            var input5 = new DataFenceInput { Sql = "SELECT COUNT(*) FROM SalesLT.Product" };
            Console.WriteLine("   Input: " + input5.Sql);

            var result5 = guardrails5.Validate(input5);
            if (result5.Approved) result5 = guardrails5.Submit(result5);
            Console.WriteLine("   Result: " + (result5.Approved ? "APPROVED" : "BLOCKED"));
            Console.WriteLine("   Rows returned: " + (result5.Data?.Rows.Count ?? 0));
            foreach (var violation5 in result5.Violations) Console.WriteLine("   Reason: " + violation5.Code + " (" + violation5.Severity + ") - " + violation5.Message);
            Console.WriteLine();

            Console.WriteLine("6. (approved) Row cap (MaxRows = 5): only 5 rows are returned");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, Submit, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.DatabaseGuardrails, DataFenceSection.Enable, DatabaseSection.Connection, DatabaseSection.MaxRows, DataFenceInput.Sql, DataFenceResult.Approved, DataFenceResult.Data, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // MaxRows is read when DataFenceGuardrails is created and caps the rows returned.
            // It shows the result is still approved and only the first 5 rows are returned.

            var options6 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options6.DisableAllGuardrails();
            options6.DatabaseGuardrails.Enable();

            options6.DatabaseGuardrails.Connection = Program.Connection;
            options6.DatabaseGuardrails.MaxRows = 5;
            var guardrails6 = new DataFenceGuardrails(options6);
            var input6 = new DataFenceInput { Sql = "SELECT CustomerID FROM SalesLT.Customer" };
            Console.WriteLine("   Input: " + input6.Sql);

            var result6 = guardrails6.Validate(input6);
            if (result6.Approved) result6 = guardrails6.Submit(result6);
            Console.WriteLine("   Result: " + (result6.Approved ? "APPROVED" : "BLOCKED"));
            Console.WriteLine("   Rows returned: " + (result6.Data?.Rows.Count ?? 0));
            foreach (var violation6 in result6.Violations) Console.WriteLine("   Reason: " + violation6.Code + " (" + violation6.Severity + ") - " + violation6.Message);
            Console.WriteLine();

            Console.WriteLine("7. (blocked) DELETE");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, Submit, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.DatabaseGuardrails, DataFenceSection.Enable, DatabaseSection.Connection, DataFenceInput.Sql, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The statement tries to delete rows, and the guardrail accepts only queries.
            // It shows the DELETE is blocked and the reason is reported.

            var options7 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options7.DisableAllGuardrails();
            options7.DatabaseGuardrails.Enable();

            options7.DatabaseGuardrails.Connection = Program.Connection;
            var guardrails7 = new DataFenceGuardrails(options7);
            var input7 = new DataFenceInput { Sql = "DELETE FROM SalesLT.Product" };
            Console.WriteLine("   Input: " + input7.Sql);

            var result7 = guardrails7.Validate(input7);
            if (result7.Approved) result7 = guardrails7.Submit(result7);
            Console.WriteLine("   Result: " + (result7.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation7 in result7.Violations) Console.WriteLine("   Reason: " + violation7.Code + " (" + violation7.Severity + ") - " + violation7.Message);
            Console.WriteLine();

            Console.WriteLine("8. (blocked) UPDATE");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, Submit, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.DatabaseGuardrails, DataFenceSection.Enable, DatabaseSection.Connection, DataFenceInput.Sql, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The statement tries to change rows, and the guardrail accepts only queries.
            // It shows the UPDATE is blocked and the reason is reported.

            var options8 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options8.DisableAllGuardrails();
            options8.DatabaseGuardrails.Enable();

            options8.DatabaseGuardrails.Connection = Program.Connection;
            var guardrails8 = new DataFenceGuardrails(options8);
            var input8 = new DataFenceInput { Sql = "UPDATE SalesLT.Product SET Name = 'x'" };
            Console.WriteLine("   Input: " + input8.Sql);

            var result8 = guardrails8.Validate(input8);
            if (result8.Approved) result8 = guardrails8.Submit(result8);
            Console.WriteLine("   Result: " + (result8.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation8 in result8.Violations) Console.WriteLine("   Reason: " + violation8.Code + " (" + violation8.Severity + ") - " + violation8.Message);
            Console.WriteLine();

            Console.WriteLine("9. (blocked) Stacked statements");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, Submit, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.DatabaseGuardrails, DataFenceSection.Enable, DatabaseSection.Connection, DataFenceInput.Sql, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The text holds two statements, and the guardrail accepts one statement per request.
            // It shows the stacked statements are blocked and the reason is reported.

            var options9 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options9.DisableAllGuardrails();
            options9.DatabaseGuardrails.Enable();

            options9.DatabaseGuardrails.Connection = Program.Connection;
            var guardrails9 = new DataFenceGuardrails(options9);
            var input9 = new DataFenceInput { Sql = "SELECT 1; SELECT 2" };
            Console.WriteLine("   Input: " + input9.Sql);

            var result9 = guardrails9.Validate(input9);
            if (result9.Approved) result9 = guardrails9.Submit(result9);
            Console.WriteLine("   Result: " + (result9.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation9 in result9.Violations) Console.WriteLine("   Reason: " + violation9.Code + " (" + violation9.Severity + ") - " + violation9.Message);
            Console.WriteLine();

            Console.WriteLine("10. (blocked) DisableDatabaseAccess = true");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, Submit, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.DatabaseGuardrails, DataFenceSection.Enable, DatabaseSection.Connection, DatabaseSection.DisableDatabaseAccess, DataFenceInput.Sql, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // DisableDatabaseAccess = true switches database access off, so nothing is sent.
            // It shows even a plain SELECT is blocked and the reason is reported.

            var options10 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options10.DisableAllGuardrails();
            options10.DatabaseGuardrails.Enable();

            options10.DatabaseGuardrails.Connection = Program.Connection;
            options10.DatabaseGuardrails.DisableDatabaseAccess = true;
            var guardrails10 = new DataFenceGuardrails(options10);
            var input10 = new DataFenceInput { Sql = "SELECT 1" };
            Console.WriteLine("   Input: " + input10.Sql);

            var result10 = guardrails10.Validate(input10);
            if (result10.Approved) result10 = guardrails10.Submit(result10);
            Console.WriteLine("   Result: " + (result10.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation10 in result10.Violations) Console.WriteLine("   Reason: " + violation10.Code + " (" + violation10.Severity + ") - " + violation10.Message);
            Console.WriteLine();

            Console.WriteLine("11. (blocked) Forced command timeout (Database.CommandTimeout)");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, Submit, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.DatabaseGuardrails, DataFenceSection.Enable, DatabaseSection.Connection, DatabaseSection.CommandTimeout, DataFenceInput.Sql, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // CommandTimeout limits every command: 30 seconds by default, 2 seconds here.
            // It shows the slow command is stopped and the timeout code QIP015 is reported.

            var options11 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options11.DisableAllGuardrails();
            options11.DatabaseGuardrails.Enable();

            options11.DatabaseGuardrails.Connection = Program.Connection;
            options11.DatabaseGuardrails.CommandTimeout = TimeSpan.FromSeconds(2);
            if (Program.Simulated)
            {
                ((SimulatedDatabaseConnectionObject)Program.Connection).Delay = options11.DatabaseGuardrails.CommandTimeout + TimeSpan.FromSeconds(1);
            }
            var guardrails11 = new DataFenceGuardrails(options11);
            var input11 = new DataFenceInput { Sql = "SELECT * FROM SalesLT.Customer a CROSS JOIN SalesLT.Customer b CROSS JOIN SalesLT.Customer c" };
            Console.WriteLine("   Input: " + input11.Sql);

            var result11 = guardrails11.Validate(input11);
            if (result11.Approved) result11 = guardrails11.Submit(result11);
            Console.WriteLine("   Result: " + (result11.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation11 in result11.Violations) Console.WriteLine("   Reason: " + violation11.Code + " (" + violation11.Severity + ") - " + violation11.Message);
            if (Program.Simulated)
            {
                ((SimulatedDatabaseConnectionObject)Program.Connection).Delay = TimeSpan.Zero;
            }
            Console.WriteLine();

            Console.WriteLine("12. (blocked) No connection set (Database.Connection is not set)");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, Submit, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.DatabaseGuardrails, DataFenceSection.Enable, DataFenceInput.Sql, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // No Connection is set, so there is nothing to run the SQL on.
            // It shows the request is blocked with code QIP009 and the reason is reported.

            var options12 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options12.DisableAllGuardrails();
            options12.DatabaseGuardrails.Enable();

            var guardrails12 = new DataFenceGuardrails(options12);
            var input12 = new DataFenceInput { Sql = "SELECT 1" };
            Console.WriteLine("   Input: " + input12.Sql);

            var result12 = guardrails12.Validate(input12);
            if (result12.Approved) result12 = guardrails12.Submit(result12);
            Console.WriteLine("   Result: " + (result12.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation12 in result12.Violations) Console.WriteLine("   Reason: " + violation12.Code + " (" + violation12.Severity + ") - " + violation12.Message);
            Console.WriteLine();
        }
    }
}
