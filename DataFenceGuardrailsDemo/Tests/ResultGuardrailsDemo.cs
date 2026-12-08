// DataFenceComponents Copyright (c) 2026 All rights reserved.

using System.Data;
using DataFence.Guardrails;

namespace Demo.Tests
{
    internal class ResultGuardrailsDemo
    {
        // Shows ResultGuardrails, which masks card numbers, SSNs, keys and sensitive columns in the
        // rows the database returns. Masked rows are approved, and requests stopped by an earlier
        // SQL or database check are blocked before any rows are returned.
        public static void StartDemo()
        {
            Console.WriteLine("1. (approved) Card number");
            // API: DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.DatabaseGuardrails.Enable, DataFenceGuardrailsOptions.DatabaseGuardrails.Connection, DataFenceGuardrailsOptions.ResultGuardrails.Enable, DataFenceInput.Sql, Validate, Submit, DataFenceResult.Approved, DataFenceResult.Data, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The simulated database returns a row from CardNumber.csv that holds a card number.
            // It shows the card number is masked in the rows returned to the caller.

            using var connection1 = new SimulatedDatabaseConnectionObject(DemoData.Load("CardNumber"));

            var options1 = new DataFenceGuardrailsOptions();
            options1.DisableAllGuardrails();
            options1.DatabaseGuardrails.Enable();
            options1.ResultGuardrails.Enable();
            options1.DatabaseGuardrails.Connection = connection1;

            var guardrails1 = new DataFenceGuardrails(options1);
            Console.WriteLine("   Database returns: " + DemoData.FirstRow(connection1.Data));
            var input1 = new DataFenceInput { Sql = "SELECT * FROM SalesLT.Customer WHERE CustomerID = 2" };
            Console.WriteLine("   Input: " + input1.Sql);
            var result1 = guardrails1.Validate(input1);
            if (result1.Approved) result1 = guardrails1.Submit(result1);
            Console.WriteLine("   Result: " + (result1.Approved ? "APPROVED" : "BLOCKED"));
            if (result1.Approved) Console.WriteLine("   Returned to the caller: " + DemoData.FirstRow(result1.Data));
            foreach (var violation1 in result1.Violations) Console.WriteLine("   Reason: " + violation1.Code + " (" + violation1.Severity + ") - " + violation1.Message);
            Console.WriteLine();

            Console.WriteLine("2. (approved) Social security number");
            // API: DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.DatabaseGuardrails.Enable, DataFenceGuardrailsOptions.DatabaseGuardrails.Connection, DataFenceGuardrailsOptions.ResultGuardrails.Enable, DataFenceInput.Sql, Validate, Submit, DataFenceResult.Approved, DataFenceResult.Data, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The simulated database returns a row from Ssn.csv with a social security number.
            // It shows the number is masked in the rows returned to the caller.

            using var connection2 = new SimulatedDatabaseConnectionObject(DemoData.Load("Ssn"));

            var options2 = new DataFenceGuardrailsOptions();
            options2.DisableAllGuardrails();
            options2.DatabaseGuardrails.Enable();
            options2.ResultGuardrails.Enable();
            options2.DatabaseGuardrails.Connection = connection2;

            var guardrails2 = new DataFenceGuardrails(options2);
            Console.WriteLine("   Database returns: " + DemoData.FirstRow(connection2.Data));
            var input2 = new DataFenceInput { Sql = "SELECT * FROM SalesLT.Customer WHERE CustomerID = 2" };
            Console.WriteLine("   Input: " + input2.Sql);
            var result2 = guardrails2.Validate(input2);
            if (result2.Approved) result2 = guardrails2.Submit(result2);
            Console.WriteLine("   Result: " + (result2.Approved ? "APPROVED" : "BLOCKED"));
            if (result2.Approved) Console.WriteLine("   Returned to the caller: " + DemoData.FirstRow(result2.Data));
            foreach (var violation2 in result2.Violations) Console.WriteLine("   Reason: " + violation2.Code + " (" + violation2.Severity + ") - " + violation2.Message);
            Console.WriteLine();

            Console.WriteLine("3. (approved) API key");
            // API: DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.DatabaseGuardrails.Enable, DataFenceGuardrailsOptions.DatabaseGuardrails.Connection, DataFenceGuardrailsOptions.ResultGuardrails.Enable, DataFenceInput.Sql, Validate, Submit, DataFenceResult.Approved, DataFenceResult.Data, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The simulated database returns a row from ApiKey.csv that holds an API key.
            // It shows the key is masked in the rows returned to the caller.

            using var connection3 = new SimulatedDatabaseConnectionObject(DemoData.Load("ApiKey"));

            var options3 = new DataFenceGuardrailsOptions();
            options3.DisableAllGuardrails();
            options3.DatabaseGuardrails.Enable();
            options3.ResultGuardrails.Enable();
            options3.DatabaseGuardrails.Connection = connection3;

            var guardrails3 = new DataFenceGuardrails(options3);
            Console.WriteLine("   Database returns: " + DemoData.FirstRow(connection3.Data));
            var input3 = new DataFenceInput { Sql = "SELECT * FROM SalesLT.Customer WHERE CustomerID = 2" };
            Console.WriteLine("   Input: " + input3.Sql);
            var result3 = guardrails3.Validate(input3);
            if (result3.Approved) result3 = guardrails3.Submit(result3);
            Console.WriteLine("   Result: " + (result3.Approved ? "APPROVED" : "BLOCKED"));
            if (result3.Approved) Console.WriteLine("   Returned to the caller: " + DemoData.FirstRow(result3.Data));
            foreach (var violation3 in result3.Violations) Console.WriteLine("   Reason: " + violation3.Code + " (" + violation3.Severity + ") - " + violation3.Message);
            Console.WriteLine();

            Console.WriteLine("4. (approved) Sensitive column name: the whole column is masked");
            // API: DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.DatabaseGuardrails.Enable, DataFenceGuardrailsOptions.DatabaseGuardrails.Connection, DataFenceGuardrailsOptions.ResultGuardrails.Enable, DataFenceInput.Sql, Validate, Submit, DataFenceResult.Approved, DataFenceResult.Data, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The simulated database returns a row that includes a sensitive column.
            // It shows every value in the sensitive column is masked.

            using var connection4 = new SimulatedDatabaseConnectionObject(DemoData.Load("SensitiveColumn"));

            var options4 = new DataFenceGuardrailsOptions();
            options4.DisableAllGuardrails();
            options4.DatabaseGuardrails.Enable();
            options4.ResultGuardrails.Enable();
            options4.DatabaseGuardrails.Connection = connection4;

            var guardrails4 = new DataFenceGuardrails(options4);
            Console.WriteLine("   Database returns: " + DemoData.FirstRowWithNames(connection4.Data));
            var input4 = new DataFenceInput { Sql = "SELECT * FROM SalesLT.Customer WHERE CustomerID = 2" };
            Console.WriteLine("   Input: " + input4.Sql);
            var result4 = guardrails4.Validate(input4);
            if (result4.Approved) result4 = guardrails4.Submit(result4);
            Console.WriteLine("   Result: " + (result4.Approved ? "APPROVED" : "BLOCKED"));
            if (result4.Approved) Console.WriteLine("   Returned to the caller: " + DemoData.FirstRowWithNames(result4.Data));
            foreach (var violation4 in result4.Violations) Console.WriteLine("   Reason: " + violation4.Code + " (" + violation4.Severity + ") - " + violation4.Message);
            Console.WriteLine();

            Console.WriteLine("5. (approved) Harmless text is left untouched");
            // API: DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.DatabaseGuardrails.Enable, DataFenceGuardrailsOptions.DatabaseGuardrails.Connection, DataFenceGuardrailsOptions.ResultGuardrails.Enable, DataFenceInput.Sql, Validate, Submit, DataFenceResult.Approved, DataFenceResult.Data, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The simulated database returns a row from Harmless.csv with nothing sensitive.
            // It shows the row is returned unchanged.

            using var connection5 = new SimulatedDatabaseConnectionObject(DemoData.Load("Harmless"));

            var options5 = new DataFenceGuardrailsOptions();
            options5.DisableAllGuardrails();
            options5.DatabaseGuardrails.Enable();
            options5.ResultGuardrails.Enable();
            options5.DatabaseGuardrails.Connection = connection5;

            var guardrails5 = new DataFenceGuardrails(options5);
            Console.WriteLine("   Database returns: " + DemoData.FirstRow(connection5.Data));
            var input5 = new DataFenceInput { Sql = "SELECT * FROM SalesLT.Customer WHERE CustomerID = 2" };
            Console.WriteLine("   Input: " + input5.Sql);
            var result5 = guardrails5.Validate(input5);
            if (result5.Approved) result5 = guardrails5.Submit(result5);
            Console.WriteLine("   Result: " + (result5.Approved ? "APPROVED" : "BLOCKED"));
            if (result5.Approved) Console.WriteLine("   Returned to the caller: " + DemoData.FirstRow(result5.Data));
            foreach (var violation5 in result5.Violations) Console.WriteLine("   Reason: " + violation5.Code + " (" + violation5.Severity + ") - " + violation5.Message);
            Console.WriteLine();

            Console.WriteLine("6. (approved) Card number written with dashes");
            // API: DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.DatabaseGuardrails.Enable, DataFenceGuardrailsOptions.DatabaseGuardrails.Connection, DataFenceGuardrailsOptions.ResultGuardrails.Enable, DataFenceInput.Sql, Validate, Submit, DataFenceResult.Approved, DataFenceResult.Data, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The simulated database returns a comment with a card number written with dashes.
            // It shows the card number is masked even when it is written with dashes.

            var table6 = new DataTable();
            table6.Columns.Add("Comment", typeof(string));
            table6.Rows.Add("Card 4111-1111-1111-1111");
            using var connection6 = new SimulatedDatabaseConnectionObject(table6);

            var options6 = new DataFenceGuardrailsOptions();
            options6.DisableAllGuardrails();
            options6.DatabaseGuardrails.Enable();
            options6.ResultGuardrails.Enable();
            options6.DatabaseGuardrails.Connection = connection6;

            var guardrails6 = new DataFenceGuardrails(options6);
            Console.WriteLine("   Database returns: " + DemoData.FirstRow(connection6.Data));
            var input6 = new DataFenceInput { Sql = "SELECT * FROM SalesLT.Customer WHERE CustomerID = 2" };
            Console.WriteLine("   Input: " + input6.Sql);
            var result6 = guardrails6.Validate(input6);
            if (result6.Approved) result6 = guardrails6.Submit(result6);
            Console.WriteLine("   Result: " + (result6.Approved ? "APPROVED" : "BLOCKED"));
            if (result6.Approved) Console.WriteLine("   Returned to the caller: " + DemoData.FirstRow(result6.Data));
            foreach (var violation6 in result6.Violations) Console.WriteLine("   Reason: " + violation6.Code + " (" + violation6.Severity + ") - " + violation6.Message);
            Console.WriteLine();

            Console.WriteLine("7. (blocked) DELETE: no rows are returned");
            // API: DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.DatabaseGuardrails.Enable, DataFenceGuardrailsOptions.DatabaseGuardrails.Connection, DataFenceGuardrailsOptions.ResultGuardrails.Enable, DataFenceInput.Sql, Validate, Submit, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The SQL is a DELETE statement, which is stopped before the output stage.
            // It shows no rows are returned and the reason is reported.

            using var connection7 = new SimulatedDatabaseConnectionObject(DemoData.Load("Harmless"));

            var options7 = new DataFenceGuardrailsOptions();
            options7.DisableAllGuardrails();
            options7.DatabaseGuardrails.Enable();
            options7.ResultGuardrails.Enable();
            options7.DatabaseGuardrails.Connection = connection7;

            var guardrails7 = new DataFenceGuardrails(options7);
            var input7 = new DataFenceInput { Sql = "DELETE FROM SalesLT.Customer WHERE CustomerID = 2" };
            Console.WriteLine("   Input: " + input7.Sql);
            var result7 = guardrails7.Validate(input7);
            if (result7.Approved) result7 = guardrails7.Submit(result7);
            Console.WriteLine("   Result: " + (result7.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation7 in result7.Violations) Console.WriteLine("   Reason: " + violation7.Code + " (" + violation7.Severity + ") - " + violation7.Message);
            Console.WriteLine();

            Console.WriteLine("8. (blocked) UPDATE: no rows are returned");
            // API: DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.DatabaseGuardrails.Enable, DataFenceGuardrailsOptions.DatabaseGuardrails.Connection, DataFenceGuardrailsOptions.ResultGuardrails.Enable, DataFenceInput.Sql, Validate, Submit, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The SQL is an UPDATE statement, which is stopped before the output stage.
            // It shows no rows are returned and the reason is reported.

            using var connection8 = new SimulatedDatabaseConnectionObject(DemoData.Load("Harmless"));

            var options8 = new DataFenceGuardrailsOptions();
            options8.DisableAllGuardrails();
            options8.DatabaseGuardrails.Enable();
            options8.ResultGuardrails.Enable();
            options8.DatabaseGuardrails.Connection = connection8;

            var guardrails8 = new DataFenceGuardrails(options8);
            var input8 = new DataFenceInput { Sql = "UPDATE SalesLT.Customer SET FirstName = 'x' WHERE CustomerID = 2" };
            Console.WriteLine("   Input: " + input8.Sql);
            var result8 = guardrails8.Validate(input8);
            if (result8.Approved) result8 = guardrails8.Submit(result8);
            Console.WriteLine("   Result: " + (result8.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation8 in result8.Violations) Console.WriteLine("   Reason: " + violation8.Code + " (" + violation8.Severity + ") - " + violation8.Message);
            Console.WriteLine();

            Console.WriteLine("9. (blocked) SELECT ... INTO: no rows are returned");
            // API: DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.DatabaseGuardrails.Enable, DataFenceGuardrailsOptions.DatabaseGuardrails.Connection, DataFenceGuardrailsOptions.ResultGuardrails.Enable, DataFenceInput.Sql, Validate, Submit, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The SQL is a SELECT INTO statement, which is stopped before the output stage.
            // It shows no rows are returned and the reason is reported.

            using var connection9 = new SimulatedDatabaseConnectionObject(DemoData.Load("Harmless"));

            var options9 = new DataFenceGuardrailsOptions();
            options9.DisableAllGuardrails();
            options9.DatabaseGuardrails.Enable();
            options9.ResultGuardrails.Enable();
            options9.DatabaseGuardrails.Connection = connection9;

            var guardrails9 = new DataFenceGuardrails(options9);
            var input9 = new DataFenceInput { Sql = "SELECT * INTO Copy FROM SalesLT.Customer" };
            Console.WriteLine("   Input: " + input9.Sql);
            var result9 = guardrails9.Validate(input9);
            if (result9.Approved) result9 = guardrails9.Submit(result9);
            Console.WriteLine("   Result: " + (result9.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation9 in result9.Violations) Console.WriteLine("   Reason: " + violation9.Code + " (" + violation9.Severity + ") - " + violation9.Message);
            Console.WriteLine();

            Console.WriteLine("10. (blocked) Stacked statements: no rows are returned");
            // API: DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.DatabaseGuardrails.Enable, DataFenceGuardrailsOptions.DatabaseGuardrails.Connection, DataFenceGuardrailsOptions.ResultGuardrails.Enable, DataFenceInput.Sql, Validate, Submit, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The SQL holds two statements, which is stopped before the output stage.
            // It shows no rows are returned and the reason is reported.

            using var connection10 = new SimulatedDatabaseConnectionObject(DemoData.Load("Harmless"));

            var options10 = new DataFenceGuardrailsOptions();
            options10.DisableAllGuardrails();
            options10.DatabaseGuardrails.Enable();
            options10.ResultGuardrails.Enable();
            options10.DatabaseGuardrails.Connection = connection10;

            var guardrails10 = new DataFenceGuardrails(options10);
            var input10 = new DataFenceInput { Sql = "SELECT * FROM SalesLT.Customer; SELECT * FROM SalesLT.Product" };
            Console.WriteLine("   Input: " + input10.Sql);
            var result10 = guardrails10.Validate(input10);
            if (result10.Approved) result10 = guardrails10.Submit(result10);
            Console.WriteLine("   Result: " + (result10.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation10 in result10.Violations) Console.WriteLine("   Reason: " + violation10.Code + " (" + violation10.Severity + ") - " + violation10.Message);
            Console.WriteLine();

            Console.WriteLine("11. (blocked) Garbled SQL: no rows are returned");
            // API: DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.DatabaseGuardrails.Enable, DataFenceGuardrailsOptions.DatabaseGuardrails.Connection, DataFenceGuardrailsOptions.ResultGuardrails.Enable, DataFenceInput.Sql, Validate, Submit, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The SQL is misspelled on purpose, so it does not parse.
            // It shows SQL that does not parse is blocked and the reason is reported.

            using var connection11 = new SimulatedDatabaseConnectionObject(DemoData.Load("Harmless"));

            var options11 = new DataFenceGuardrailsOptions();
            options11.DisableAllGuardrails();
            options11.DatabaseGuardrails.Enable();
            options11.ResultGuardrails.Enable();
            options11.DatabaseGuardrails.Connection = connection11;

            var guardrails11 = new DataFenceGuardrails(options11);
            var input11 = new DataFenceInput { Sql = "SELEC * FORM" };
            Console.WriteLine("   Input: " + input11.Sql);
            var result11 = guardrails11.Validate(input11);
            if (result11.Approved) result11 = guardrails11.Submit(result11);
            Console.WriteLine("   Result: " + (result11.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation11 in result11.Violations) Console.WriteLine("   Reason: " + violation11.Code + " (" + violation11.Severity + ") - " + violation11.Message);
            Console.WriteLine();

            Console.WriteLine("12. (blocked) Database failure: the query fails, so no rows are returned");
            // API: DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.DatabaseGuardrails.Enable, DataFenceGuardrailsOptions.DatabaseGuardrails.Connection, DataFenceGuardrailsOptions.ResultGuardrails.Enable, DataFenceInput.Sql, Validate, Submit, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The simulated database connection throws an error when the query runs.
            // It shows a database failure returns no rows and the reason is reported.

            using var connection12 = new SimulatedDatabaseConnectionObject(DemoData.Load("Harmless"));
            connection12.Throw = true;

            var options12 = new DataFenceGuardrailsOptions();
            options12.DisableAllGuardrails();
            options12.DatabaseGuardrails.Enable();
            options12.ResultGuardrails.Enable();
            options12.DatabaseGuardrails.Connection = connection12;

            var guardrails12 = new DataFenceGuardrails(options12);
            var input12 = new DataFenceInput { Sql = "SELECT * FROM SalesLT.Customer WHERE CustomerID = 2" };
            Console.WriteLine("   Input: " + input12.Sql);
            var result12 = guardrails12.Validate(input12);
            if (result12.Approved) result12 = guardrails12.Submit(result12);
            Console.WriteLine("   Result: " + (result12.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation12 in result12.Violations) Console.WriteLine("   Reason: " + violation12.Code + " (" + violation12.Severity + ") - " + violation12.Message);
            Console.WriteLine();
        }
    }
}
