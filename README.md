## 🧠 Balanced Brackets Validator
### 🎯 Goal

Check whether a given string has balanced parentheses or brackets.

The validator supports:

Round brackets ()

Square brackets []

Curly braces {}

Angle brackets < > (extended support)

### 📝 Description

Implement the following static method:

public static bool IsBalanced(string input);


This method verifies that every opening bracket has a corresponding closing bracket in the correct order.

### ⚙️ Algorithm Overview

Use a stack to track opening brackets.

When a closing bracket is found:

Check if the stack is empty (invalid if it is).

Pop the last opening bracket.

Verify it matches the type of the closing bracket.

After scanning the entire string:

If the stack is empty → ✅ Balanced.

If not → ❌ Unbalanced.

### 🧩 Supported Pairs

|Opening	|	Closing 
|----------	|----------
| (|)|
| [	|]
| { 	|}
| <	|>
### 💡 Edge Case Handling
Case	Expected Result	Reason

"" (empty string)	✅ true	No unbalanced brackets

" " (only whitespace)	✅ true	Ignored as empty

null	❌ false	Invalid input

"a(b)c"	✅ true	Non-bracket characters are ignored

### 🧪 Example
|Input		|	Output |
|----------	|----------|
|"([]){}"	|true
|"([)]"		|false
|"((("		| false
|"<{[()]}>“ |	true
|"<(>)"	|false
### 🧱 Implementation


### 🧰 Unit Tests (xUnit)


### 🚀 How to Run Tests

1. Create the test project:
```
dotnet new xunit -n BracketValidator.Tests
dotnet add BracketValidator.Tests reference ../BracketValidator/BracketValidator.csproj
```

2. Run the tests:
```
dotnet test
```

### 🧠 Bonus Ideas

Extend support for custom bracket pairs (e.g., "begin/end" or "/* */").

Add performance benchmarking for very large strings.

Integrate into a web API endpoint to validate input dynamically.

### 🏁 Summary

This project demonstrates:

- Classic stack-based algorithm design 🧩

- Clean, testable, and thread-safe C# implementation ⚙️

- Modern xUnit testing practices 🧪

- Extendable design for new bracket types or custom rules 🚀