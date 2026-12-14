// DataFenceComponents Copyright (c) 2026 All rights reserved.

using DataFence.Guardrails;

namespace Demo.Tests
{
    internal class ResultGuardrailsDemo
    {
        // Shows how ResultGuardrails masks sensitive values returned by a database. The examples
        // configure masks for personal data, secrets and sensitive columns, or turn a check off.
        // They also show how to block results containing selected sensitive values.
        public static void StartDemo()
        {
            Console.WriteLine("1. (approved) Mask an SSN");
            // API: DataFenceGuardrailsOptions.DatabaseGuardrails, DataFenceGuardrailsOptions.ResultGuardrails, DataFenceGuardrailsOptions.DisableAllGuardrails, DatabaseSection.Enable, ResultSection.Enable, DatabaseSection.Connection, ResultSection.Ssn, SensitiveDataAction.Redact, DataFenceInput.Sql, DataFenceGuardrails.DataFenceGuardrails, DataFenceGuardrails.Validate, DataFenceGuardrails.Submit, DataFenceResult.Approved, DataFenceResult.Data, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Message
            // Check a note for an SSN.
            // Replace the SSN with the default mask.

            using var connection1 = new SimulatedDatabaseConnectionObject("Verify 123-45-6789 before filing.");
            var options1 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options1.DisableAllGuardrails();
            options1.DatabaseGuardrails.Enable();
            options1.ResultGuardrails.Enable();

            options1.DatabaseGuardrails.Connection = connection1;
            options1.ResultGuardrails.Ssn = SensitiveDataAction.Redact;
            var guardrails1 = new DataFenceGuardrails(options1);
            var input1 = new DataFenceInput { Sql = "SELECT Notes FROM SalesLT.Customer" };

            var result1 = guardrails1.Validate(input1);
            if (result1.Approved) result1 = guardrails1.Submit(result1);
            Console.WriteLine("   Result: " + (result1.Approved ? "APPROVED" : "BLOCKED"));
            if (result1.Approved) Console.WriteLine("   Returned: " + result1.Data!.Rows[0][0]);
            foreach (var violation1 in result1.Violations) Console.WriteLine("   Reason: " + violation1.Code + " - " + violation1.Message);
            Console.WriteLine();

            Console.WriteLine("2. (approved) SSN with last four digits");
            // API: DataFenceGuardrailsOptions.DatabaseGuardrails, DataFenceGuardrailsOptions.ResultGuardrails, DataFenceGuardrailsOptions.DisableAllGuardrails, DatabaseSection.Enable, ResultSection.Enable, DatabaseSection.Connection, ResultSection.Ssn, SensitiveDataAction.Redact, ResultSection.MaskStyle, MaskStyle.Formatted, ResultSection.SsnShowLastFour, DataFenceInput.Sql, DataFenceGuardrails.DataFenceGuardrails, DataFenceGuardrails.Validate, DataFenceGuardrails.Submit, DataFenceResult.Approved, DataFenceResult.Data, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Message
            // Use a formatted SSN mask.
            // Keep the last four digits.

            using var connection3 = new SimulatedDatabaseConnectionObject("Verify 123-45-6789 before filing.");
            var options3 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options3.DisableAllGuardrails();
            options3.DatabaseGuardrails.Enable();
            options3.ResultGuardrails.Enable();

            options3.DatabaseGuardrails.Connection = connection3;
            options3.ResultGuardrails.Ssn = SensitiveDataAction.Redact;
            options3.ResultGuardrails.MaskStyle = MaskStyle.Formatted;
            options3.ResultGuardrails.SsnShowLastFour = true;
            var guardrails3 = new DataFenceGuardrails(options3);
            var input3 = new DataFenceInput { Sql = "SELECT Notes FROM SalesLT.Customer" };

            var result3 = guardrails3.Validate(input3);
            if (result3.Approved) result3 = guardrails3.Submit(result3);
            Console.WriteLine("   Result: " + (result3.Approved ? "APPROVED" : "BLOCKED"));
            if (result3.Approved) Console.WriteLine("   Returned: " + result3.Data!.Rows[0][0]);
            foreach (var violation3 in result3.Violations) Console.WriteLine("   Reason: " + violation3.Code + " - " + violation3.Message);
            Console.WriteLine();

            Console.WriteLine("3. (approved) Mask a card number");
            // API: DataFenceGuardrailsOptions.DatabaseGuardrails, DataFenceGuardrailsOptions.ResultGuardrails, DataFenceGuardrailsOptions.DisableAllGuardrails, DatabaseSection.Enable, ResultSection.Enable, DatabaseSection.Connection, ResultSection.CreditCard, SensitiveDataAction.Redact, ResultSection.MaskStyle, MaskStyle.Formatted, DataFenceInput.Sql, DataFenceGuardrails.DataFenceGuardrails, DataFenceGuardrails.Validate, DataFenceGuardrails.Submit, DataFenceResult.Approved, DataFenceResult.Data, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Message
            // Mask a test card number.
            // Keep its formatted last four digits.

            using var connection4 = new SimulatedDatabaseConnectionObject("Refund card 4111-1111-1111-1111.");
            var options4 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options4.DisableAllGuardrails();
            options4.DatabaseGuardrails.Enable();
            options4.ResultGuardrails.Enable();

            options4.DatabaseGuardrails.Connection = connection4;
            options4.ResultGuardrails.CreditCard = SensitiveDataAction.Redact;
            options4.ResultGuardrails.MaskStyle = MaskStyle.Formatted;
            var guardrails4 = new DataFenceGuardrails(options4);
            var input4 = new DataFenceInput { Sql = "SELECT Notes FROM SalesLT.Customer" };

            var result4 = guardrails4.Validate(input4);
            if (result4.Approved) result4 = guardrails4.Submit(result4);
            Console.WriteLine("   Result: " + (result4.Approved ? "APPROVED" : "BLOCKED"));
            if (result4.Approved) Console.WriteLine("   Returned: " + result4.Data!.Rows[0][0]);
            foreach (var violation4 in result4.Violations) Console.WriteLine("   Reason: " + violation4.Code + " - " + violation4.Message);
            Console.WriteLine();

            Console.WriteLine("4. (approved) Mask an email address");
            // API: DataFenceGuardrailsOptions.DatabaseGuardrails, DataFenceGuardrailsOptions.ResultGuardrails, DataFenceGuardrailsOptions.DisableAllGuardrails, DatabaseSection.Enable, ResultSection.Enable, DatabaseSection.Connection, ResultSection.Email, SensitiveDataAction.Redact, ResultSection.MaskStyle, MaskStyle.Labeled, DataFenceInput.Sql, DataFenceGuardrails.DataFenceGuardrails, DataFenceGuardrails.Validate, DataFenceGuardrails.Submit, DataFenceResult.Approved, DataFenceResult.Data, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Message
            // Enable masking for a fictional email address.
            // Use a label identifying the masked value.

            using var connection5 = new SimulatedDatabaseConnectionObject("Contact alex@example.com for pickup.");
            var options5 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options5.DisableAllGuardrails();
            options5.DatabaseGuardrails.Enable();
            options5.ResultGuardrails.Enable();

            options5.DatabaseGuardrails.Connection = connection5;
            options5.ResultGuardrails.Email = SensitiveDataAction.Redact;
            options5.ResultGuardrails.MaskStyle = MaskStyle.Labeled;
            var guardrails5 = new DataFenceGuardrails(options5);
            var input5 = new DataFenceInput { Sql = "SELECT Notes FROM SalesLT.Customer" };

            var result5 = guardrails5.Validate(input5);
            if (result5.Approved) result5 = guardrails5.Submit(result5);
            Console.WriteLine("   Result: " + (result5.Approved ? "APPROVED" : "BLOCKED"));
            if (result5.Approved) Console.WriteLine("   Returned: " + result5.Data!.Rows[0][0]);
            foreach (var violation5 in result5.Violations) Console.WriteLine("   Reason: " + violation5.Code + " - " + violation5.Message);
            Console.WriteLine();

            Console.WriteLine("5. (approved) Mask a phone number");
            // API: DataFenceGuardrailsOptions.DatabaseGuardrails, DataFenceGuardrailsOptions.ResultGuardrails, DataFenceGuardrailsOptions.DisableAllGuardrails, DatabaseSection.Enable, ResultSection.Enable, DatabaseSection.Connection, ResultSection.Phone, SensitiveDataAction.Redact, ResultSection.MaskStyle, MaskStyle.Formatted, DataFenceInput.Sql, DataFenceGuardrails.DataFenceGuardrails, DataFenceGuardrails.Validate, DataFenceGuardrails.Submit, DataFenceResult.Approved, DataFenceResult.Data, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Message
            // Enable phone number checking.
            // Hide the digits while keeping the number's format.

            using var connection6 = new SimulatedDatabaseConnectionObject("Call (202) 555-0123 after noon.");
            var options6 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options6.DisableAllGuardrails();
            options6.DatabaseGuardrails.Enable();
            options6.ResultGuardrails.Enable();

            options6.DatabaseGuardrails.Connection = connection6;
            options6.ResultGuardrails.Phone = SensitiveDataAction.Redact;
            options6.ResultGuardrails.MaskStyle = MaskStyle.Formatted;
            var guardrails6 = new DataFenceGuardrails(options6);
            var input6 = new DataFenceInput { Sql = "SELECT Notes FROM SalesLT.Customer" };

            var result6 = guardrails6.Validate(input6);
            if (result6.Approved) result6 = guardrails6.Submit(result6);
            Console.WriteLine("   Result: " + (result6.Approved ? "APPROVED" : "BLOCKED"));
            if (result6.Approved) Console.WriteLine("   Returned: " + result6.Data!.Rows[0][0]);
            foreach (var violation6 in result6.Violations) Console.WriteLine("   Reason: " + violation6.Code + " - " + violation6.Message);
            Console.WriteLine();

            Console.WriteLine("6. (approved) Mask a date of birth");
            // API: DataFenceGuardrailsOptions.DatabaseGuardrails, DataFenceGuardrailsOptions.ResultGuardrails, DataFenceGuardrailsOptions.DisableAllGuardrails, DatabaseSection.Enable, ResultSection.Enable, DatabaseSection.Connection, ResultSection.DateOfBirth, SensitiveDataAction.Redact, ResultSection.MaskStyle, MaskStyle.Formatted, DataFenceInput.Sql, DataFenceGuardrails.DataFenceGuardrails, DataFenceGuardrails.Validate, DataFenceGuardrails.Submit, DataFenceResult.Approved, DataFenceResult.Data, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Message
            // Enable date-of-birth pattern checking.
            // Hide the digits while keeping the date's format.

            using var connection7 = new SimulatedDatabaseConnectionObject("DOB 1985-07-28 on file.");
            var options7 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options7.DisableAllGuardrails();
            options7.DatabaseGuardrails.Enable();
            options7.ResultGuardrails.Enable();

            options7.DatabaseGuardrails.Connection = connection7;
            options7.ResultGuardrails.DateOfBirth = SensitiveDataAction.Redact;
            options7.ResultGuardrails.MaskStyle = MaskStyle.Formatted;
            var guardrails7 = new DataFenceGuardrails(options7);
            var input7 = new DataFenceInput { Sql = "SELECT Notes FROM SalesLT.Customer" };

            var result7 = guardrails7.Validate(input7);
            if (result7.Approved) result7 = guardrails7.Submit(result7);
            Console.WriteLine("   Result: " + (result7.Approved ? "APPROVED" : "BLOCKED"));
            if (result7.Approved) Console.WriteLine("   Returned: " + result7.Data!.Rows[0][0]);
            foreach (var violation7 in result7.Violations) Console.WriteLine("   Reason: " + violation7.Code + " - " + violation7.Message);
            Console.WriteLine();

            Console.WriteLine("7. (approved) Mask a secret");
            // API: DataFenceGuardrailsOptions.DatabaseGuardrails, DataFenceGuardrailsOptions.ResultGuardrails, DataFenceGuardrailsOptions.DisableAllGuardrails, DatabaseSection.Enable, ResultSection.Enable, DatabaseSection.Connection, ResultSection.Secrets, RedactOrBlock.Redact, ResultSection.MaskStyle, MaskStyle.Labeled, DataFenceInput.Sql, DataFenceGuardrails.DataFenceGuardrails, DataFenceGuardrails.Validate, DataFenceGuardrails.Submit, DataFenceResult.Approved, DataFenceResult.Data, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Message
            // Check for known secret patterns.
            // Replace a made-up API-key-like value with a label.

            using var connection8 = new SimulatedDatabaseConnectionObject("Test key sk-" + new string('x', 24) + " was removed.");
            var options8 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options8.DisableAllGuardrails();
            options8.DatabaseGuardrails.Enable();
            options8.ResultGuardrails.Enable();

            options8.DatabaseGuardrails.Connection = connection8;
            options8.ResultGuardrails.Secrets = RedactOrBlock.Redact;
            options8.ResultGuardrails.MaskStyle = MaskStyle.Labeled;
            var guardrails8 = new DataFenceGuardrails(options8);
            var input8 = new DataFenceInput { Sql = "SELECT Notes FROM SalesLT.Customer" };

            var result8 = guardrails8.Validate(input8);
            if (result8.Approved) result8 = guardrails8.Submit(result8);
            Console.WriteLine("   Result: " + (result8.Approved ? "APPROVED" : "BLOCKED"));
            if (result8.Approved) Console.WriteLine("   Returned: " + result8.Data!.Rows[0][0]);
            foreach (var violation8 in result8.Violations) Console.WriteLine("   Reason: " + violation8.Code + " - " + violation8.Message);
            Console.WriteLine();

            Console.WriteLine("8. (approved) Custom mask text");
            // API: DataFenceGuardrailsOptions.DatabaseGuardrails, DataFenceGuardrailsOptions.ResultGuardrails, DataFenceGuardrailsOptions.DisableAllGuardrails, DatabaseSection.Enable, ResultSection.Enable, DatabaseSection.Connection, ResultSection.Ssn, SensitiveDataAction.Redact, ResultSection.MaskText, DataFenceInput.Sql, DataFenceGuardrails.DataFenceGuardrails, DataFenceGuardrails.Validate, DataFenceGuardrails.Submit, DataFenceResult.Approved, DataFenceResult.Data, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Message
            // Check the note for an SSN.
            // Replace it with custom text.

            using var connection9 = new SimulatedDatabaseConnectionObject("Verify 123-45-6789 before filing.");
            var options9 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options9.DisableAllGuardrails();
            options9.DatabaseGuardrails.Enable();
            options9.ResultGuardrails.Enable();

            options9.DatabaseGuardrails.Connection = connection9;
            options9.ResultGuardrails.Ssn = SensitiveDataAction.Redact;
            options9.ResultGuardrails.MaskText = "[private]";
            var guardrails9 = new DataFenceGuardrails(options9);
            var input9 = new DataFenceInput { Sql = "SELECT Notes FROM SalesLT.Customer" };

            var result9 = guardrails9.Validate(input9);
            if (result9.Approved) result9 = guardrails9.Submit(result9);
            Console.WriteLine("   Result: " + (result9.Approved ? "APPROVED" : "BLOCKED"));
            if (result9.Approved) Console.WriteLine("   Returned: " + result9.Data!.Rows[0][0]);
            foreach (var violation9 in result9.Violations) Console.WriteLine("   Reason: " + violation9.Code + " - " + violation9.Message);
            Console.WriteLine();

            Console.WriteLine("9. (approved) Build a mask from the category");
            // API: DataFenceGuardrailsOptions.DatabaseGuardrails, DataFenceGuardrailsOptions.ResultGuardrails, DataFenceGuardrailsOptions.DisableAllGuardrails, DatabaseSection.Enable, ResultSection.Enable, DatabaseSection.Connection, ResultSection.Email, SensitiveDataAction.Redact, ResultSection.MaskFactory, DataFenceInput.Sql, DataFenceGuardrails.DataFenceGuardrails, DataFenceGuardrails.Validate, DataFenceGuardrails.Submit, DataFenceResult.Approved, DataFenceResult.Data, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Message
            // Build a custom mask using the detected category.
            // Replace the email address with [HIDDEN:EMAIL].

            using var connection10 = new SimulatedDatabaseConnectionObject("Contact alex@example.com for pickup.");
            var options10 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options10.DisableAllGuardrails();
            options10.DatabaseGuardrails.Enable();
            options10.ResultGuardrails.Enable();

            options10.DatabaseGuardrails.Connection = connection10;
            options10.ResultGuardrails.Email = SensitiveDataAction.Redact;
            // Read as: "Build a replacement label from the detected category."
            options10.ResultGuardrails.MaskFactory = tag => "[HIDDEN:" + tag + "]";
            var guardrails10 = new DataFenceGuardrails(options10);
            var input10 = new DataFenceInput { Sql = "SELECT Notes FROM SalesLT.Customer" };

            var result10 = guardrails10.Validate(input10);
            if (result10.Approved) result10 = guardrails10.Submit(result10);
            Console.WriteLine("   Result: " + (result10.Approved ? "APPROVED" : "BLOCKED"));
            if (result10.Approved) Console.WriteLine("   Returned: " + result10.Data!.Rows[0][0]);
            foreach (var violation10 in result10.Violations) Console.WriteLine("   Reason: " + violation10.Code + " - " + violation10.Message);
            Console.WriteLine();

            Console.WriteLine("10. (approved) Turn off SSN checking");
            // API: DataFenceGuardrailsOptions.DatabaseGuardrails, DataFenceGuardrailsOptions.ResultGuardrails, DataFenceGuardrailsOptions.DisableAllGuardrails, DatabaseSection.Enable, ResultSection.Enable, DatabaseSection.Connection, ResultSection.Ssn, SensitiveDataAction.Off, DataFenceInput.Sql, DataFenceGuardrails.DataFenceGuardrails, DataFenceGuardrails.Validate, DataFenceGuardrails.Submit, DataFenceResult.Approved, DataFenceResult.Data, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Message
            // Turn off the SSN check.
            // The SSN is returned unchanged.

            using var connection11 = new SimulatedDatabaseConnectionObject("Verify 123-45-6789 before filing.");
            var options11 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options11.DisableAllGuardrails();
            options11.DatabaseGuardrails.Enable();
            options11.ResultGuardrails.Enable();

            options11.DatabaseGuardrails.Connection = connection11;
            options11.ResultGuardrails.Ssn = SensitiveDataAction.Off;
            var guardrails11 = new DataFenceGuardrails(options11);
            var input11 = new DataFenceInput { Sql = "SELECT Notes FROM SalesLT.Customer" };

            var result11 = guardrails11.Validate(input11);
            if (result11.Approved) result11 = guardrails11.Submit(result11);
            Console.WriteLine("   Result: " + (result11.Approved ? "APPROVED" : "BLOCKED"));
            if (result11.Approved) Console.WriteLine("   Returned: " + result11.Data!.Rows[0][0]);
            foreach (var violation11 in result11.Violations) Console.WriteLine("   Reason: " + violation11.Code + " - " + violation11.Message);
            Console.WriteLine();

            Console.WriteLine("11. (approved) Mask a bearer token");
            // API: DataFenceGuardrailsOptions.DatabaseGuardrails, DataFenceGuardrailsOptions.ResultGuardrails, DataFenceGuardrailsOptions.DisableAllGuardrails, DatabaseSection.Enable, ResultSection.Enable, DatabaseSection.Connection, ResultSection.BearerTokens, SensitiveDataAction.Redact, ResultSection.MaskStyle, MaskStyle.Labeled, DataFenceInput.Sql, DataFenceGuardrails.DataFenceGuardrails, DataFenceGuardrails.Validate, DataFenceGuardrails.Submit, DataFenceResult.Approved, DataFenceResult.Data, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Message
            // Check for bearer tokens.
            // Replace a generated, fictional token with a label.

            using var bearerConnection = new SimulatedDatabaseConnectionObject("Use " + "Bearer " + new string('x', 24) + " for testing.");
            var bearerOptions = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            bearerOptions.DisableAllGuardrails();
            bearerOptions.DatabaseGuardrails.Enable();
            bearerOptions.ResultGuardrails.Enable();

            bearerOptions.DatabaseGuardrails.Connection = bearerConnection;
            bearerOptions.ResultGuardrails.BearerTokens = SensitiveDataAction.Redact;
            bearerOptions.ResultGuardrails.MaskStyle = MaskStyle.Labeled;
            var bearerGuardrails = new DataFenceGuardrails(bearerOptions);
            var bearerInput = new DataFenceInput { Sql = "SELECT Notes FROM SalesLT.Customer" };

            var bearerResult = bearerGuardrails.Validate(bearerInput);
            if (bearerResult.Approved) bearerResult = bearerGuardrails.Submit(bearerResult);
            Console.WriteLine("   Result: " + (bearerResult.Approved ? "APPROVED" : "BLOCKED"));
            if (bearerResult.Approved) Console.WriteLine("   Returned: " + bearerResult.Data!.Rows[0][0]);
            foreach (var violation in bearerResult.Violations) Console.WriteLine("   Reason: " + violation.Code + " - " + violation.Message);
            Console.WriteLine();

            Console.WriteLine("12. (approved) Mask a custom sensitive column");
            // API: DataFenceGuardrailsOptions.DatabaseGuardrails, DataFenceGuardrailsOptions.ResultGuardrails, DataFenceGuardrailsOptions.DisableAllGuardrails, DatabaseSection.Enable, ResultSection.Enable, DatabaseSection.Connection, ResultSection.SensitiveColumnNames, ResultSection.MaskStyle, MaskStyle.Labeled, DataFenceInput.Sql, DataFenceGuardrails.DataFenceGuardrails, DataFenceGuardrails.Validate, DataFenceGuardrails.Submit, DataFenceResult.Approved, DataFenceResult.Data, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Message
            // Mark InternalReference as sensitive.
            // Replace the whole column value with a label.

            using var columnConnection = new SimulatedDatabaseConnectionObject("Sample reference", "InternalReference");
            var columnOptions = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            columnOptions.DisableAllGuardrails();
            columnOptions.DatabaseGuardrails.Enable();
            columnOptions.ResultGuardrails.Enable();

            columnOptions.DatabaseGuardrails.Connection = columnConnection;
            columnOptions.ResultGuardrails.SensitiveColumnNames.Add("InternalReference");
            columnOptions.ResultGuardrails.MaskStyle = MaskStyle.Labeled;
            var columnGuardrails = new DataFenceGuardrails(columnOptions);
            var columnInput = new DataFenceInput { Sql = "SELECT InternalReference FROM SalesLT.Customer" };

            var columnResult = columnGuardrails.Validate(columnInput);
            if (columnResult.Approved) columnResult = columnGuardrails.Submit(columnResult);
            Console.WriteLine("   Result: " + (columnResult.Approved ? "APPROVED" : "BLOCKED"));
            if (columnResult.Approved) Console.WriteLine("   Returned: " + columnResult.Data!.Rows[0][0]);
            foreach (var columnViolation in columnResult.Violations) Console.WriteLine("   Reason: " + columnViolation.Code + " - " + columnViolation.Message);
            Console.WriteLine();

            Console.WriteLine("13. (blocked) Block an SSN");
            // API: DataFenceGuardrailsOptions.DatabaseGuardrails, DataFenceGuardrailsOptions.ResultGuardrails, DataFenceGuardrailsOptions.DisableAllGuardrails, DatabaseSection.Enable, ResultSection.Enable, DatabaseSection.Connection, ResultSection.Ssn, SensitiveDataAction.Block, DataFenceInput.Sql, DataFenceGuardrails.DataFenceGuardrails, DataFenceGuardrails.Validate, DataFenceGuardrails.Submit, DataFenceResult.Approved, DataFenceResult.Data, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Message
            // Check the note for an SSN.
            // Block the result instead of masking it.

            using var connection12 = new SimulatedDatabaseConnectionObject("Verify 123-45-6789 before filing.");
            var options12 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options12.DisableAllGuardrails();
            options12.DatabaseGuardrails.Enable();
            options12.ResultGuardrails.Enable();

            options12.DatabaseGuardrails.Connection = connection12;
            options12.ResultGuardrails.Ssn = SensitiveDataAction.Block;
            var guardrails12 = new DataFenceGuardrails(options12);
            var input12 = new DataFenceInput { Sql = "SELECT Notes FROM SalesLT.Customer" };

            var result12 = guardrails12.Validate(input12);
            if (result12.Approved) result12 = guardrails12.Submit(result12);
            Console.WriteLine("   Result: " + (result12.Approved ? "APPROVED" : "BLOCKED"));
            if (result12.Approved) Console.WriteLine("   Returned: " + result12.Data!.Rows[0][0]);
            foreach (var violation12 in result12.Violations) Console.WriteLine("   Reason: " + violation12.Code + " - " + violation12.Message);
            Console.WriteLine();

            Console.WriteLine("14. (blocked) Block a card number");
            // API: DataFenceGuardrailsOptions.DatabaseGuardrails, DataFenceGuardrailsOptions.ResultGuardrails, DataFenceGuardrailsOptions.DisableAllGuardrails, DatabaseSection.Enable, ResultSection.Enable, DatabaseSection.Connection, ResultSection.CreditCard, SensitiveDataAction.Block, DataFenceInput.Sql, DataFenceGuardrails.DataFenceGuardrails, DataFenceGuardrails.Validate, DataFenceGuardrails.Submit, DataFenceResult.Approved, DataFenceResult.Data, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Message
            // Check the note for card numbers.
            // Block the result containing a test card.

            using var connection13 = new SimulatedDatabaseConnectionObject("Refund card 4111-1111-1111-1111.");
            var options13 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options13.DisableAllGuardrails();
            options13.DatabaseGuardrails.Enable();
            options13.ResultGuardrails.Enable();

            options13.DatabaseGuardrails.Connection = connection13;
            options13.ResultGuardrails.CreditCard = SensitiveDataAction.Block;
            var guardrails13 = new DataFenceGuardrails(options13);
            var input13 = new DataFenceInput { Sql = "SELECT Notes FROM SalesLT.Customer" };

            var result13 = guardrails13.Validate(input13);
            if (result13.Approved) result13 = guardrails13.Submit(result13);
            Console.WriteLine("   Result: " + (result13.Approved ? "APPROVED" : "BLOCKED"));
            if (result13.Approved) Console.WriteLine("   Returned: " + result13.Data!.Rows[0][0]);
            foreach (var violation13 in result13.Violations) Console.WriteLine("   Reason: " + violation13.Code + " - " + violation13.Message);
            Console.WriteLine();

            Console.WriteLine("15. (blocked) Block an email address");
            // API: DataFenceGuardrailsOptions.DatabaseGuardrails, DataFenceGuardrailsOptions.ResultGuardrails, DataFenceGuardrailsOptions.DisableAllGuardrails, DatabaseSection.Enable, ResultSection.Enable, DatabaseSection.Connection, ResultSection.Email, SensitiveDataAction.Block, DataFenceInput.Sql, DataFenceGuardrails.DataFenceGuardrails, DataFenceGuardrails.Validate, DataFenceGuardrails.Submit, DataFenceResult.Approved, DataFenceResult.Data, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Message
            // Enable email checking.
            // Block the result containing an address.

            using var connection14 = new SimulatedDatabaseConnectionObject("Contact alex@example.com for pickup.");
            var options14 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options14.DisableAllGuardrails();
            options14.DatabaseGuardrails.Enable();
            options14.ResultGuardrails.Enable();

            options14.DatabaseGuardrails.Connection = connection14;
            options14.ResultGuardrails.Email = SensitiveDataAction.Block;
            var guardrails14 = new DataFenceGuardrails(options14);
            var input14 = new DataFenceInput { Sql = "SELECT Notes FROM SalesLT.Customer" };

            var result14 = guardrails14.Validate(input14);
            if (result14.Approved) result14 = guardrails14.Submit(result14);
            Console.WriteLine("   Result: " + (result14.Approved ? "APPROVED" : "BLOCKED"));
            if (result14.Approved) Console.WriteLine("   Returned: " + result14.Data!.Rows[0][0]);
            foreach (var violation14 in result14.Violations) Console.WriteLine("   Reason: " + violation14.Code + " - " + violation14.Message);
            Console.WriteLine();

            Console.WriteLine("16. (blocked) Block a secret");
            // API: DataFenceGuardrailsOptions.DatabaseGuardrails, DataFenceGuardrailsOptions.ResultGuardrails, DataFenceGuardrailsOptions.DisableAllGuardrails, DatabaseSection.Enable, ResultSection.Enable, DatabaseSection.Connection, ResultSection.Secrets, RedactOrBlock.Block, DataFenceInput.Sql, DataFenceGuardrails.DataFenceGuardrails, DataFenceGuardrails.Validate, DataFenceGuardrails.Submit, DataFenceResult.Approved, DataFenceResult.Data, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Message
            // Check for known secret patterns.
            // Block a made-up API-key-like value.

            using var connection15 = new SimulatedDatabaseConnectionObject("Test key sk-" + new string('x', 24) + " was removed.");
            var options15 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options15.DisableAllGuardrails();
            options15.DatabaseGuardrails.Enable();
            options15.ResultGuardrails.Enable();

            options15.DatabaseGuardrails.Connection = connection15;
            options15.ResultGuardrails.Secrets = RedactOrBlock.Block;
            var guardrails15 = new DataFenceGuardrails(options15);
            var input15 = new DataFenceInput { Sql = "SELECT Notes FROM SalesLT.Customer" };

            var result15 = guardrails15.Validate(input15);
            if (result15.Approved) result15 = guardrails15.Submit(result15);
            Console.WriteLine("   Result: " + (result15.Approved ? "APPROVED" : "BLOCKED"));
            if (result15.Approved) Console.WriteLine("   Returned: " + result15.Data!.Rows[0][0]);
            foreach (var violation15 in result15.Violations) Console.WriteLine("   Reason: " + violation15.Code + " - " + violation15.Message);
            Console.WriteLine();
        }
    }
}
