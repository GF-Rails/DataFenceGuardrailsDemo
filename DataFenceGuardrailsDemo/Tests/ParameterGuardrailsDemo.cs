// DataFenceComponents Copyright (c) 2026 All rights reserved.

using System.Data;
using DataFence.Guardrails;

namespace Demo.Tests
{
    internal class ParameterGuardrailsDemo
    {
        // Shows ParameterGuardrails, which checks each variable against its defined SQL type. A
        // value that can be cast to the type is approved and a value that cannot is blocked. Each
        // example prints the verdict and every reason.
        public static void StartDemo()
        {
            Console.WriteLine("1. (approved) Valid: integer text is cast to an int (CustomerID)");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.ParameterGuardrails, DataFenceSection.Enable, ParametersSection.Define, DataFenceInput.Sql, DataFenceInput.Variables, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // CustomerID is defined as an Int and the value passed is the text 101.
            // It shows integer text is cast to an int and the request is approved.

            var options1 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options1.DisableAllGuardrails();
            options1.ParameterGuardrails.Enable();

            options1.ParameterGuardrails.Define("CustomerID", SqlDbType.Int);
            var guardrails1 = new DataFenceGuardrails(options1);
            var input1 = new DataFenceInput { Sql = "SELECT SalesOrderID FROM SalesLT.SalesOrderHeader WHERE CustomerID = @CustomerID" };
            input1.Variables = new Dictionary<string, object> { { "CustomerID", "101" } };
            Console.WriteLine("   Variable: CustomerID = 101");

            var result1 = guardrails1.Validate(input1);
            Console.WriteLine("   Result: " + (result1.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation1 in result1.Violations) Console.WriteLine("   Reason: " + violation1.Code + " (" + violation1.Severity + ") - " + violation1.Message);
            Console.WriteLine();

            Console.WriteLine("2. (approved) Valid: date text is cast to a DateTime (Created)");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.ParameterGuardrails, DataFenceSection.Enable, ParametersSection.Define, DataFenceInput.Sql, DataFenceInput.Variables, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // Created is defined as a DateTime2 and the value passed is date text.
            // It shows date text is cast to a DateTime and the request is approved.

            var options2 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options2.DisableAllGuardrails();
            options2.ParameterGuardrails.Enable();

            options2.ParameterGuardrails.Define("Created", SqlDbType.DateTime2);
            var guardrails2 = new DataFenceGuardrails(options2);
            var input2 = new DataFenceInput { Sql = "SELECT SalesOrderID FROM SalesLT.SalesOrderHeader WHERE OrderDate > @Created" };
            input2.Variables = new Dictionary<string, object> { { "Created", "2026-01-15T10:00:00Z" } };
            Console.WriteLine("   Variable: Created = 2026-01-15T10:00:00Z");

            var result2 = guardrails2.Validate(input2);
            Console.WriteLine("   Result: " + (result2.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation2 in result2.Violations) Console.WriteLine("   Reason: " + violation2.Code + " (" + violation2.Severity + ") - " + violation2.Message);
            Console.WriteLine();

            Console.WriteLine("3. (approved) Valid: guid text is cast to a Guid (Token)");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.ParameterGuardrails, DataFenceSection.Enable, ParametersSection.Define, DataFenceInput.Sql, DataFenceInput.Variables, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // Token is defined as a UniqueIdentifier and the value passed is guid text.
            // It shows guid text is cast to a Guid and the request is approved.

            var options3 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options3.DisableAllGuardrails();
            options3.ParameterGuardrails.Enable();

            options3.ParameterGuardrails.Define("Token", SqlDbType.UniqueIdentifier);
            var guardrails3 = new DataFenceGuardrails(options3);
            var input3 = new DataFenceInput { Sql = "SELECT SalesOrderID FROM SalesLT.SalesOrderHeader WHERE rowguid = @Token" };
            input3.Variables = new Dictionary<string, object> { { "Token", "3f2504e0-4f89-11d3-9a0c-0305e82c3301" } };
            Console.WriteLine("   Variable: Token = 3f2504e0-4f89-11d3-9a0c-0305e82c3301");

            var result3 = guardrails3.Validate(input3);
            Console.WriteLine("   Result: " + (result3.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation3 in result3.Violations) Console.WriteLine("   Reason: " + violation3.Code + " (" + violation3.Severity + ") - " + violation3.Message);
            Console.WriteLine();

            Console.WriteLine("4. (approved) Valid: boolean text is cast to a bit (Active is Bit)");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.ParameterGuardrails, DataFenceSection.Enable, ParametersSection.Define, DataFenceInput.Sql, DataFenceInput.Variables, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The variable Active is defined as a Bit and the value passed for it is the text true.
            // It shows boolean text is cast to a bit and the request is approved.

            var options4 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options4.DisableAllGuardrails();
            options4.ParameterGuardrails.Enable();

            options4.ParameterGuardrails.Define("Active", SqlDbType.Bit);
            var guardrails4 = new DataFenceGuardrails(options4);
            var input4 = new DataFenceInput { Sql = "SELECT SalesOrderID FROM SalesLT.SalesOrderHeader WHERE OnlineOrderFlag = @Active" };
            input4.Variables = new Dictionary<string, object> { { "Active", "true" } };
            Console.WriteLine("   Variable: Active = true");

            var result4 = guardrails4.Validate(input4);
            Console.WriteLine("   Result: " + (result4.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation4 in result4.Violations) Console.WriteLine("   Reason: " + violation4.Code + " (" + violation4.Severity + ") - " + violation4.Message);
            Console.WriteLine();

            Console.WriteLine("5. (approved) Injection text in a string variable stays a value");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.ParameterGuardrails, DataFenceSection.Enable, ParametersSection.Define, DataFenceInput.Sql, DataFenceInput.Variables, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // Name is defined as an NVarChar(10) and the value is short text with SQL in it.
            // It shows the text is only ever a value, so the request is approved.

            var options5 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options5.DisableAllGuardrails();
            options5.ParameterGuardrails.Enable();

            options5.ParameterGuardrails.Define("Name", SqlDbType.NVarChar, 10);
            var guardrails5 = new DataFenceGuardrails(options5);
            var input5 = new DataFenceInput { Sql = "SELECT SalesOrderID FROM SalesLT.SalesOrderHeader WHERE Comment = @Name" };
            input5.Variables = new Dictionary<string, object> { { "Name", "x'; DROP--" } };
            Console.WriteLine("   Variable: Name = x'; DROP--");

            var result5 = guardrails5.Validate(input5);
            Console.WriteLine("   Result: " + (result5.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation5 in result5.Violations) Console.WriteLine("   Reason: " + violation5.Code + " (" + violation5.Severity + ") - " + violation5.Message);
            Console.WriteLine();

            Console.WriteLine("6. (approved) Overlength string: truncation notice through OnViolation");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.ParameterGuardrails, DataFenceSection.Enable, ParametersSection.Define, DataFenceSection.OnViolation, OverLength.Truncate, DataFenceInput.Sql, DataFenceInput.Variables, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // Notes is an NVarChar(10) with OverLength.Truncate and a longer value.
            // It shows truncation is reported through OnViolation and the request is approved.

            var options6 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options6.DisableAllGuardrails();
            options6.ParameterGuardrails.Enable();

            options6.ParameterGuardrails.Define("Notes", SqlDbType.NVarChar, 10, OverLength.Truncate);
            options6.ParameterGuardrails.OnViolation = notice6 => Console.WriteLine("   Notice: " + notice6.Code + " (" + notice6.Severity + ") - " + notice6.Message);
            var guardrails6 = new DataFenceGuardrails(options6);
            var input6 = new DataFenceInput { Sql = "SELECT SalesOrderID FROM SalesLT.SalesOrderHeader WHERE Comment = @Notes" };
            input6.Variables = new Dictionary<string, object> { { "Notes", "A very long customer note" } };
            Console.WriteLine("   Variable: Notes = A very long customer note");

            var result6 = guardrails6.Validate(input6);
            Console.WriteLine("   Result: " + (result6.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation6 in result6.Violations) Console.WriteLine("   Reason: " + violation6.Code + " (" + violation6.Severity + ") - " + violation6.Message);
            Console.WriteLine();

            Console.WriteLine("7. (approved) Valid: a short string within the length limit");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.ParameterGuardrails, DataFenceSection.Enable, ParametersSection.Define, DataFenceInput.Sql, DataFenceInput.Variables, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // Name is defined as an NVarChar(10) and the value Ann is within the limit.
            // It shows a string that fits the length is approved.

            var options7 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options7.DisableAllGuardrails();
            options7.ParameterGuardrails.Enable();

            options7.ParameterGuardrails.Define("Name", SqlDbType.NVarChar, 10);
            var guardrails7 = new DataFenceGuardrails(options7);
            var input7 = new DataFenceInput { Sql = "SELECT SalesOrderID FROM SalesLT.SalesOrderHeader WHERE Comment = @Name" };
            input7.Variables = new Dictionary<string, object> { { "Name", "Ann" } };
            Console.WriteLine("   Variable: Name = Ann");

            var result7 = guardrails7.Validate(input7);
            Console.WriteLine("   Result: " + (result7.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation7 in result7.Violations) Console.WriteLine("   Reason: " + violation7.Code + " (" + violation7.Severity + ") - " + violation7.Message);
            Console.WriteLine();

            Console.WriteLine("8. (blocked) Injection text in a numeric variable cannot be cast");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.ParameterGuardrails, DataFenceSection.Enable, ParametersSection.Define, DataFenceInput.Sql, DataFenceInput.Variables, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The variable CustomerID is defined as an Int and the value passed for it is 1 OR 1=1.
            // It shows text that is not a whole number cannot be cast, so the request is blocked.

            var options8 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options8.DisableAllGuardrails();
            options8.ParameterGuardrails.Enable();

            options8.ParameterGuardrails.Define("CustomerID", SqlDbType.Int);
            var guardrails8 = new DataFenceGuardrails(options8);
            var input8 = new DataFenceInput { Sql = "SELECT SalesOrderID FROM SalesLT.SalesOrderHeader WHERE CustomerID = @CustomerID" };
            input8.Variables = new Dictionary<string, object> { { "CustomerID", "1 OR 1=1" } };
            Console.WriteLine("   Variable: CustomerID = 1 OR 1=1");

            var result8 = guardrails8.Validate(input8);
            Console.WriteLine("   Result: " + (result8.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation8 in result8.Violations) Console.WriteLine("   Reason: " + violation8.Code + " (" + violation8.Severity + ") - " + violation8.Message);
            Console.WriteLine();

            Console.WriteLine("9. (blocked) Bad date text cannot be cast (Created is DateTime2)");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.ParameterGuardrails, DataFenceSection.Enable, ParametersSection.Define, DataFenceInput.Sql, DataFenceInput.Variables, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // Created is defined as a DateTime2 and the value passed is SQL text.
            // It shows text that is not a date cannot be cast, so the request is blocked.

            var options9 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options9.DisableAllGuardrails();
            options9.ParameterGuardrails.Enable();

            options9.ParameterGuardrails.Define("Created", SqlDbType.DateTime2);
            var guardrails9 = new DataFenceGuardrails(options9);
            var input9 = new DataFenceInput { Sql = "SELECT SalesOrderID FROM SalesLT.SalesOrderHeader WHERE OrderDate > @Created" };
            input9.Variables = new Dictionary<string, object> { { "Created", "'; DROP TABLE x; --" } };
            Console.WriteLine("   Variable: Created = '; DROP TABLE x; --");

            var result9 = guardrails9.Validate(input9);
            Console.WriteLine("   Result: " + (result9.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation9 in result9.Violations) Console.WriteLine("   Reason: " + violation9.Code + " (" + violation9.Severity + ") - " + violation9.Message);
            Console.WriteLine();

            Console.WriteLine("10. (blocked) Decimal point in an integer variable (Int)");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.ParameterGuardrails, DataFenceSection.Enable, ParametersSection.Define, DataFenceInput.Sql, DataFenceInput.Variables, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The variable CustomerID is defined as an Int and the value passed for it is 1.5.
            // It shows a decimal number is not a whole number, so it is blocked.

            var options10 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options10.DisableAllGuardrails();
            options10.ParameterGuardrails.Enable();

            options10.ParameterGuardrails.Define("CustomerID", SqlDbType.Int);
            var guardrails10 = new DataFenceGuardrails(options10);
            var input10 = new DataFenceInput { Sql = "SELECT SalesOrderID FROM SalesLT.SalesOrderHeader WHERE CustomerID = @CustomerID" };
            input10.Variables = new Dictionary<string, object> { { "CustomerID", "1.5" } };
            Console.WriteLine("   Variable: CustomerID = 1.5");

            var result10 = guardrails10.Validate(input10);
            Console.WriteLine("   Result: " + (result10.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation10 in result10.Violations) Console.WriteLine("   Reason: " + violation10.Code + " (" + violation10.Severity + ") - " + violation10.Message);
            Console.WriteLine();

            Console.WriteLine("11. (blocked) Undefined variable (Salary was never defined)");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.ParameterGuardrails, DataFenceSection.Enable, ParametersSection.Define, DataFenceInput.Sql, DataFenceInput.Variables, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // Only CustomerID is defined, and the value is passed for a variable named Salary.
            // It shows a variable that was never defined is blocked.

            var options11 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options11.DisableAllGuardrails();
            options11.ParameterGuardrails.Enable();

            options11.ParameterGuardrails.Define("CustomerID", SqlDbType.Int);
            var guardrails11 = new DataFenceGuardrails(options11);
            var input11 = new DataFenceInput { Sql = "SELECT SalesOrderID FROM SalesLT.SalesOrderHeader WHERE CustomerID = @CustomerID" };
            input11.Variables = new Dictionary<string, object> { { "Salary", "100" } };
            Console.WriteLine("   Variable: Salary = 100");

            var result11 = guardrails11.Validate(input11);
            Console.WriteLine("   Result: " + (result11.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation11 in result11.Violations) Console.WriteLine("   Reason: " + violation11.Code + " (" + violation11.Severity + ") - " + violation11.Message);
            Console.WriteLine();

            Console.WriteLine("12. (blocked) Invalid variable name: SQL hidden in the name");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.ParameterGuardrails, DataFenceSection.Enable, ParametersSection.Define, DataFenceInput.Sql, DataFenceInput.Variables, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // The variable name itself contains SQL text, while only Name is defined.
            // It shows an invalid variable name is blocked.

            var options12 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options12.DisableAllGuardrails();
            options12.ParameterGuardrails.Enable();

            options12.ParameterGuardrails.Define("Name", SqlDbType.NVarChar, 10);
            var guardrails12 = new DataFenceGuardrails(options12);
            var input12 = new DataFenceInput { Sql = "SELECT SalesOrderID FROM SalesLT.SalesOrderHeader WHERE Comment = @Name" };
            input12.Variables = new Dictionary<string, object> { { "Name; DROP TABLE x", "1" } };
            Console.WriteLine("   Variable: Name; DROP TABLE x = 1");

            var result12 = guardrails12.Validate(input12);
            Console.WriteLine("   Result: " + (result12.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation12 in result12.Violations) Console.WriteLine("   Reason: " + violation12.Code + " (" + violation12.Severity + ") - " + violation12.Message);
            Console.WriteLine();

            Console.WriteLine("13. (blocked) String too long: rejected (limited to 10 characters)");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.ParameterGuardrails, DataFenceSection.Enable, ParametersSection.Define, DataFenceInput.Sql, DataFenceInput.Variables, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // Name is defined as an NVarChar(10) and the value passed is longer.
            // It shows longer text is rejected when the variable is not set to truncate.

            var options13 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options13.DisableAllGuardrails();
            options13.ParameterGuardrails.Enable();

            options13.ParameterGuardrails.Define("Name", SqlDbType.NVarChar, 10);
            var guardrails13 = new DataFenceGuardrails(options13);
            var input13 = new DataFenceInput { Sql = "SELECT SalesOrderID FROM SalesLT.SalesOrderHeader WHERE Comment = @Name" };
            input13.Variables = new Dictionary<string, object> { { "Name", "A very long customer name" } };
            Console.WriteLine("   Variable: Name = A very long customer name");

            var result13 = guardrails13.Validate(input13);
            Console.WriteLine("   Result: " + (result13.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation13 in result13.Violations) Console.WriteLine("   Reason: " + violation13.Code + " (" + violation13.Severity + ") - " + violation13.Message);
            Console.WriteLine();

            Console.WriteLine("14. (blocked) Control character in a string value (NVarChar)");
            // API: DataFenceGuardrailsOptions, DataFenceGuardrails, DataFenceInput, Validate, DataFenceGuardrailsOptions.DisableAllGuardrails, DataFenceGuardrailsOptions.ParameterGuardrails, DataFenceSection.Enable, ParametersSection.Define, DataFenceInput.Sql, DataFenceInput.Variables, DataFenceResult.Approved, DataFenceResult.Violations, DataFenceViolation.Code, DataFenceViolation.Severity, DataFenceViolation.Message
            // Name is defined as an NVarChar(10) and the value contains a NUL character.
            // It shows a control character in a string value is blocked.

            var options14 = new DataFenceGuardrailsOptions();
            // Demo Only, filter guardrails that will run
            options14.DisableAllGuardrails();
            options14.ParameterGuardrails.Enable();

            options14.ParameterGuardrails.Define("Name", SqlDbType.NVarChar, 10);
            var guardrails14 = new DataFenceGuardrails(options14);
            var input14 = new DataFenceInput { Sql = "SELECT SalesOrderID FROM SalesLT.SalesOrderHeader WHERE Comment = @Name" };
            input14.Variables = new Dictionary<string, object> { { "Name", "Ann" + (char)0 + "Lee" } };
            Console.WriteLine("   Variable: Name = Ann, a NUL character, Lee");

            var result14 = guardrails14.Validate(input14);
            Console.WriteLine("   Result: " + (result14.Approved ? "APPROVED" : "BLOCKED"));
            foreach (var violation14 in result14.Violations) Console.WriteLine("   Reason: " + violation14.Code + " (" + violation14.Severity + ") - " + violation14.Message);
            Console.WriteLine();
        }
    }
}
