// DataFenceComponents Copyright (c) 2026 All rights reserved.

using System.Data;
using DataFence.Guardrails;

namespace Demo.Tests
{
    internal class ResultGuardrailsDemo
    {
        // StartDemo is demo only, not part of the component. The menu in Program.cs calls StartDemo to start this demo.
        public static void StartDemo()
        {
            Console.WriteLine("=== ResultGuardrails - Custom Test Console ===");
            // Only the Database and Result guardrails are used in this demo. Normally you would have all the guardrails enabled together.
            // The others are switched off here only to illustrate what this one guardrail does.
            // ResultGuardrails only checks the rows after they are returned and never connects to the database itself.
            // The simulated database returns the rows shown below, so the results are always the same.
            // Each sample loads its row from a CSV file in Tests\Data (CardNumber.csv, Ssn.csv and so on). The first line holds the
            // column names. Edit the files to try your own values. The SQL text is the same in every sample because the simulated
            // database ignores it and returns the loaded row.

            // QUICK START: masking sensitive data in query results takes four steps.
            //
            // Step 1. Enable the Result guardrail (and the Database guardrail that runs the query).
            //         options.ResultGuardrails.Enable();
            //         options.DatabaseGuardrails.Enable();
            //         options.DatabaseGuardrails.Connection = Program.Connection;
            //
            // Step 2. Create the DataFenceGuardrails object from the options. Do this once, when your program starts.
            //         var guardrails = new DataFenceGuardrails(options);
            //
            // Step 3. For each request, put the SQL in a DataFenceInput, call Validate, and when it is approved call Submit.
            //         input.Sql = "SELECT ...";
            //         var result = guardrails.Validate(input);
            //         if (result.Approved) result = guardrails.Submit(result);
            //
            // Step 4. Read the result.
            //         result.Data holds the rows, with sensitive values already masked.
            //         When result.Approved is false, result.Violation holds the code, severity and message.

            using var connection = new SimulatedDatabaseConnectionObject(new DataTable());

            var options = new DataFenceGuardrailsOptions();
            options.DisableAllGuardrails();
            options.DatabaseGuardrails.Enable();
            options.ResultGuardrails.Enable();
            options.DatabaseGuardrails.Connection = connection;
            var guardrails = new DataFenceGuardrails(options);

            DataFenceInput input;
            DataFenceResult result;

            Console.WriteLine("1. Card number");
            connection.Data = DemoData.Load("CardNumber");
            Console.WriteLine("Database returns: " + DemoData.FirstRow(connection.Data));
            input = new DataFenceInput();
            input.Sql = "SELECT * FROM SalesLT.Customer WHERE CustomerID = 2";
            result = guardrails.Validate(input);
            if (result.Approved) result = guardrails.Submit(result);
            if (result.Approved)
            {
                Console.WriteLine("Returned to the caller: " + DemoData.FirstRow(result.Data));
                Console.WriteLine("Result: APPROVED\n");
            }
            else Console.WriteLine("Result: BLOCKED " + result.ErrorCode + " (" + result.Violation?.Severity + ") - " + result.ErrorMessage + "\n");

            Console.WriteLine("2. Social security number");
            connection.Data = DemoData.Load("Ssn");
            Console.WriteLine("Database returns: " + DemoData.FirstRow(connection.Data));
            input = new DataFenceInput();
            input.Sql = "SELECT * FROM SalesLT.Customer WHERE CustomerID = 2";
            result = guardrails.Validate(input);
            if (result.Approved) result = guardrails.Submit(result);
            if (result.Approved)
            {
                Console.WriteLine("Returned to the caller: " + DemoData.FirstRow(result.Data));
                Console.WriteLine("Result: APPROVED\n");
            }
            else Console.WriteLine("Result: BLOCKED " + result.ErrorCode + " (" + result.Violation?.Severity + ") - " + result.ErrorMessage + "\n");

            Console.WriteLine("3. API key");
            connection.Data = DemoData.Load("ApiKey");
            Console.WriteLine("Database returns: " + DemoData.FirstRow(connection.Data));
            input = new DataFenceInput();
            input.Sql = "SELECT * FROM SalesLT.Customer WHERE CustomerID = 2";
            result = guardrails.Validate(input);
            if (result.Approved) result = guardrails.Submit(result);
            if (result.Approved)
            {
                Console.WriteLine("Returned to the caller: " + DemoData.FirstRow(result.Data));
                Console.WriteLine("Result: APPROVED\n");
            }
            else Console.WriteLine("Result: BLOCKED " + result.ErrorCode + " (" + result.Violation?.Severity + ") - " + result.ErrorMessage + "\n");

            Console.WriteLine("4. Sensitive column name: the whole column is masked");
            connection.Data = DemoData.Load("SensitiveColumn");
            Console.WriteLine("Database returns: " + DemoData.FirstRowWithNames(connection.Data));
            input = new DataFenceInput();
            input.Sql = "SELECT * FROM SalesLT.Customer WHERE CustomerID = 2";
            result = guardrails.Validate(input);
            if (result.Approved) result = guardrails.Submit(result);
            if (result.Approved)
            {
                Console.WriteLine("Returned to the caller: " + DemoData.FirstRowWithNames(result.Data));
                Console.WriteLine("Result: APPROVED\n");
            }
            else Console.WriteLine("Result: BLOCKED " + result.ErrorCode + " (" + result.Violation?.Severity + ") - " + result.ErrorMessage + "\n");

            Console.WriteLine("5. Harmless text is left untouched");
            connection.Data = DemoData.Load("Harmless");
            Console.WriteLine("Database returns: " + DemoData.FirstRow(connection.Data));
            input = new DataFenceInput();
            input.Sql = "SELECT * FROM SalesLT.Customer WHERE CustomerID = 2";
            result = guardrails.Validate(input);
            if (result.Approved) result = guardrails.Submit(result);
            if (result.Approved)
            {
                Console.WriteLine("Returned to the caller: " + DemoData.FirstRow(result.Data));
                Console.WriteLine("Result: APPROVED\n");
            }
            else Console.WriteLine("Result: BLOCKED " + result.ErrorCode + " (" + result.Violation?.Severity + ") - " + result.ErrorMessage + "\n");
        }
    }
}
