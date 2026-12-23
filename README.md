# RCParsing

[![Build](https://github.com/RomeCore/RCParsing/actions/workflows/build.yml/badge.svg)](https://github.com/RomeCore/RCParsing/actions/workflows/build.yml)
[![Tests](https://github.com/RomeCore/RCParsing/actions/workflows/tests.yml/badge.svg)](https://github.com/RomeCore/RCParsing/actions/workflows/tests.yml)
[![Auto Release](https://github.com/RomeCore/RCParsing/actions/workflows/auto-release.yml/badge.svg)](https://github.com/RomeCore/RCParsing/actions/workflows/auto-release.yml)
[![NuGet](https://img.shields.io/nuget/v/RCParsing.svg?style=flat&label=NuGet:%20RCParsing)](https://www.nuget.org/packages/RCParsing/)
[![License](https://img.shields.io/github/license/RomeCore/RCParsing.svg)](https://github.com/RomeCore/RCParsing/blob/main/LICENSE)
[![Star me on GitHub](https://img.shields.io/github/stars/RomeCore/RCParsing.svg?style=social&label=Star%20Me)](https://github.com/RomeCore/RCParsing)

**RCParsing - the fluent, lightweight and powerful .NET lexerless parsing library for language development (DSL) and data scraping.**

This library focuses on **Developer-experience (DX)** first, providing best toolkit for creating your **programming languages**, **file formats** or even **data extraction tools** with declarative API, debugging tools, and more. This allows you to design your parser directly in code and easily fix it using stack and walk traces with detailed error messages.

**Here is some useful links:** 

- [Home page of the project](https://romecore.github.io/RCParsing/)
- [Web demo/playground](https://romecore.github.io/RCParsing.WebDemo/)

## Why RCParsing?

- 🐍 **Hybrid Power**: Unique support for **barrier tokens** to parse indent-sensitive languages like Python and YAML.
- ☄️ **Incremental Parsing**: Edit large documents with instant feedback. Our persistent AST enables efficient re-parsing of only changed sections, perfect for LSP servers and real-time editing scenarios.
- 💪 **Regex on Steroids**: You can find all matches for target structure in the input text with detailed AST information and transformed value.
- 🌀 **Lexerless Freedom**: No token priority headaches. Parse directly from raw text, even with keywords embedded in identifiers. Tokens are used just as lightweight matching primitives.
- 🎨 **Fluent API**: Write parsers in C# that read like clean BNF grammars, boosting readability and maintainability compared to imperative, functional or code-generation approaches.
- 🧩 **Combinator Style**: Unlock maximum performance by defining complex tokens with immediate value transformation, bypassing the AST construction entirely for a direct, allocation-free result. Perfect for high-speed parsing of well-defined formats. Also can be used with AST mode.
- 🐛 **Superior Debugging**: Get detailed, actionable error messages with stack traces, walk traces and precise source locations. Richest API for manual error information included.
- 🚑 **Error Recovery**: Define custom recovery strategies per rule to handle syntax errors and go further.
- ⚡ **Blazing Fast**: Performance is now on par with the fastest .NET parsing libraries, even with most complex grammars (see benchmarks below).
- 🌳 **Rich AST**: Parser makes an AST (Abstract Syntax Tree) from raw text, with ability to optimize, fully analyze and calculate the result value entirely lazy, reducing unnecessary allocations.
- 🔧 **Configurable Skipping**: Advanced strategies for whitespace and comments, allowing you to use conflicting tokens in your main rules.
- 📦 **Batteries Included**: Useful built-in tokens and rules (regex, identifiers, numbers, escaped strings, separated lists, custom tokens, and more...).
- 🖥️ **Broad Compatibility**: Targets `.NET Standard 2.0` (runs on `.NET Framework 4.6.1+`), `.NET 6.0`, and `.NET 8.0`.

# Table of contents

- [Installation](#installation)
- [Tutorials, docs and examples](#tutorials-docs-and-examples)
- [Simple examples](#simple-examples) - The examples that you can copy, paste, run or look!
	- [A + B](#a--b) - Basic arithmetic expression parser with result calculation.
	- [JSON (with incremental parsing)](#json-with-incremental-parsing) - A complete JSON parser with comments and skipping (with incremental parsing example included).
	- [Python-like](#python-like) - Demonstrating barrier tokens for indentation.
	- [JSON token combination](#json-token-combination) - A maximum speed approach for getting values without AST or just to validate inputs with zero-overhead.
	- [Finding patterns](#finding-patterns) - How to find all occurrences of a rule in a string.
	- [Errors example](#errors-example) - Just a simple example of how errors look in default and debug modes.
- [Comparison with other parsing libraries](#comparison-with-other-parsing-libraries)
- [Benchmarks](#benchmarks)
	- [JSON AST](#json-ast) - Comparing JSON parsing with ANTLR, uses JSON parser with default rule-based style.
	- [JSON Combinators](#json-combinators) - Comparing JSON parsing across combinators, uses parser with token combination style for maximum speed.
	- [Expressions](#expressions) - Calculating expressions with '+-*/' operators with precedence rules.
	- [Regex](#regex) - Finding identifiers and emails in plain text using regex-like `FindAllMatches` feature.
	- [Python](#python) - Parsing entire the Python 3.13 grammar.
- [Projects using RCParsing](#projects-using-rcparsing)
- [Roadmap](#roadmap)
- [Contributing](#contributing)

# Installation

You can install the package via NuGet Package Manager or console window, using one of these commands:

```shell
dotnet add package RCParsing
```
```powershell
Install-Package RCParsing
```

Or do it manually by cloning this repository.

# Tutorials, docs and examples

- [Tutorials](https://romecore.github.io/RCParsing/guide/) - The tutorial website.
- [Rules and Tokens Library](https://romecore.github.io/RCParsing/elements_library/) - The library of tutorials for primitives that you can build your parser from.

* [Tests Library](https://github.com/RomeCore/RCParsing/tree/main/tests/RCParsing.Tests) - The tests directory that contains tests for various things, including C, GraphQL and Python.

+ [Syntax colorizer](https://github.com/RomeCore/RCParsing/tree/main/samples/SyntaxColorizer) - The syntax colorizer sample that automatically colorizes text based on provided parser.
+ [Math calculator](https://github.com/RomeCore/RCParsing/tree/main/samples/MathCalculator) - Math expression evaluator with support of power, math functions and constants.
+ [ANTLR to RCParsing converter](https://github.com/RomeCore/RCParsing/tree/main/samples/ANTLRToRCParsingConverter) - Simple tool for generating RCParsing API code from ANTLR rules.

# Simple examples

## A + B

Here is simple example how to make simple parser that parses "a + b" string with numbers and transforms the result:

```csharp
using RCParsing;

// First, you need to create a builder
var builder = new ParserBuilder();

// Enable and configure the auto-skip for 'Whitespaces' (you can replace it with any other rule)
builder.Settings.SkipWhitespaces();

// Create a main sequential expression rule
builder.CreateMainRule("expression")
    .Number<double>()
    .LiteralChoice("+", "-")
    .Number<double>()
    .Transform(v => {
        var value1 = v.GetValue<double>(0);
        var op = v.GetValue<string>(1);
        var value2 = v.GetValue<double>(2);
        return op == "+" ? value1 + value2 : value1 - value2;
    });

// Build the parser
var parser = builder.Build();

// Parse a string using 'expression' rule and get the raw AST (value will be calculated lazily)
var parsedRule = parser.Parse("10 + 15");

// We can now get the value from our 'Transform' functions (value calculates now)
var transformedValue = parsedRule.GetValue<double>();
Console.WriteLine(transformedValue); // 25
```

## JSON (with incremental parsing)

And here is JSON example that also shows the partial re-parsing of parse tree:

```csharp
var builder = new ParserBuilder();

// Configure AST type and skip-rule for whitespace and comments 
builder.Settings
	.Skip(r => r.Rule("skip"), ParserSkippingStrategy.SkipBeforeParsingGreedy)
	.UseLazyAST(); // Use lazy AST type to store cached resuls

// The rule that will be skipped before every parsing attempt
builder.CreateRule("skip")
	.Choice(
		b => b.Whitespaces(),
		b => b.Literal("//").TextUntil('\n', '\r'))
	.ConfigureForSkip();

builder.CreateToken("string")
	.Literal('"')
	.EscapedTextPrefix(prefix: '\\', '\\', '\"') // This sub-token automatically escapes the source string and puts it into intermediate value
	.Literal('"')
	.Pass(index: 1); // Pass the EscapedTextPrefix's intermediate value up (it will be used as token's result value)

builder.CreateToken("number")
	.Number<double>();

builder.CreateToken("boolean")
	.LiteralChoice("true", "false").Transform(v => v.Text == "true");

builder.CreateToken("null")
	.Literal("null").Transform(v => null);

builder.CreateRule("value")
	.Choice(
		c => c.Token("string"),
		c => c.Token("number"),
		c => c.Token("boolean"),
		c => c.Token("null"),
		c => c.Rule("array"),
		c => c.Rule("object")
	); // Choice rule propagates child's value by default

builder.CreateRule("array")
	.Literal("[")
	.ZeroOrMoreSeparated(v => v.Rule("value"), s => s.Literal(","),
		allowTrailingSeparator: true, includeSeparatorsInResult: false)
		.TransformLast(v => v.SelectArray())
	.Literal("]")
	.TransformSelect(index: 1); // Selects the Children[1]'s value

builder.CreateRule("object")
	.Literal("{")
	.ZeroOrMoreSeparated(v => v.Rule("pair"), s => s.Literal(","),
		allowTrailingSeparator: true, includeSeparatorsInResult: false)
		.TransformLast(v => v.SelectValues<KeyValuePair<string, object>>().ToDictionary(k => k.Key, v => v.Value))
	.Literal("}")
	.TransformSelect(index: 1);

builder.CreateRule("pair")
	.Token("string")
	.Literal(":")
	.Rule("value")
	.Transform(v => KeyValuePair.Create(v.GetValue<string>(0), v.GetValue(2)));

builder.CreateMainRule("content")
	.Rule("value")
	.EOF() // Sure that we captured all the input
	.TransformSelect(0);

var jsonParser = builder.Build();

var json =
"""
{
	"id": 1,
	"name": "Sample Data",
	"created": "2023-01-01T00:00:00", // This is a comment
	"tags": ["tag1", "tag2", "tag3"],
	"isActive": true,
	"nested": {
		"value": 123.456,
		"description": "Nested description"
	}
}
""";

// The same JSON, but with 'tags' value changed
var changedJson =
"""
{
	"id": 1,
	"name": "Sample Data",
	"created": "2023-01-01T00:00:00", // This is a comment
	"tags": { "nested": ["tag1", "tag2", "tag3"] },
	"isActive": true,
	"nested": {
		"value": 123.456,
		"description": "Nested description"
	}
}
""";

// Parse the input text and calculate values (them will be recorded into the cache because we're using lazy AST)
var ast = jsonParser.Parse(json);
var value = ast.Value as Dictionary<string, object>;
var tags = value!["tags"] as object[];
var nested = value!["nested"] as Dictionary<string, object>;

// Prints: Sample Data
Console.WriteLine(value["name"]);
// Prints: tag1
Console.WriteLine(tags![0]);

// Re-parse the sligtly changed input string and get the values
var changedAst = ast.Reparsed(changedJson);
var changedValue = changedAst.Value as Dictionary<string, object>;
var changedTags = changedValue!["tags"] as Dictionary<string, object>;
var nestedTags = changedTags!["nested"] as object[];
var changedNested = changedValue!["nested"] as Dictionary<string, object>;

// Prints type: System.Object[]
Console.WriteLine(changedTags["nested"]);
// Prints: tag1
Console.WriteLine(nestedTags![0]);

// And untouched values remains the same!
// Prints: True
Console.WriteLine(ReferenceEquals(nested, changedNested));
```

## Python-like

This example involves our killer-feature, **barrier tokens** that allows to parse indentations without missing them:

```csharp
using RCParsing;
using RCParsing.Building;

var builder = new ParserBuilder();

builder.Settings.SkipWhitespaces();

// Add the 'INDENT' and 'DEDENT' barrier tokenizer
// 'INDENT' is emitted when indentation grows
// And 'DEDENT' is emitted when indentation cuts
// They are indentation delta tokens
builder.BarrierTokenizers
	.AddIndent(indentSize: 4, "INDENT", "DEDENT");

// Create the statement rule
builder.CreateRule("statement")
	.Choice(
	b => b
		.Literal("def")
		.Identifier()
		.Literal("():")
		.Rule("block"),
	b => b
		.Literal("if")
		.Identifier()
		.Literal(":")
		.Rule("block"),
	b => b
		.Identifier()
		.Literal("=")
		.Identifier()
		.Literal(";"));

// Create the 'block' rule that matches our 'INDENT' and 'DEDENT' barrier tokens
builder.CreateRule("block")
	.Token("INDENT")
	.OneOrMore(b => b.Rule("statement"))
	.Token("DEDENT");

builder.CreateMainRule("program")
	.ZeroOrMore(b => b.Rule("statement"))
	.EOF();

var parser = builder.Build();

string inputStr =
"""
def a():
    b = c;
    c = a;
a = p;
if c:
    h = i;
    if b:
        a = aa;
""";

// Get the optimized AST...
var ast = parser.Parse(inputStr).Optimized();

// And print it!
foreach (var statement in ast.Children)
{
	Console.WriteLine(statement.Text);
	Console.Write("\n\n");
}

// Outputs:

/*
def a():
    b = c;
    c = a;

a = p;

if c:
    h = i;
    if b:
        a = aa;
*/
```

## JSON token combination

Tokens in this parser can be complex enough to act like the combinators, with immediate value transformation without AST:

```csharp
var builder = new ParserBuilder();

// Use lookahead for 'Choice' tokens
builder.Settings.UseFirstCharacterMatch();

builder.CreateToken("string")
	// 'Between' token pattern matches a sequence of three elements,
	// but calculates and propagates intermediate value of second element
	.Between(
		b => b.Literal('"'),
		b => b.TextUntil('"'),
		b => b.Literal('"'));

builder.CreateToken("number")
	.Number<double>();

builder.CreateToken("boolean")
	// 'Map' token pattern applies intermediate value transformer to child's value
	.Map<string>(b => b.LiteralChoice("true", "false"), m => m == "true");

builder.CreateToken("null")
	// 'Return' does not calculates value for child element, just returns 'null' here
	.Return(b => b.Literal("null"), null);

builder.CreateToken("value")
	// Skip whitespaces before value token
	.SkipWhitespaces(b =>
		// 'Choice' token selects the matched token's value
		b.Choice(
			c => c.Token("string"),
			c => c.Token("number"),
			c => c.Token("boolean"),
			c => c.Token("null"),
			c => c.Token("array"),
			c => c.Token("object")
	));

builder.CreateToken("value_list")
	.ZeroOrMoreSeparated(
		b => b.Token("value"),
		b => b.SkipWhitespaces(b => b.Literal(',')),
		includeSeparatorsInResult: false)
	// You can apply passage function for tokens that
	// matches multiple and variable amount of child elements
	.Pass(v =>
	{
		return v.ToArray();
	});

builder.CreateToken("array")
	.Between(
		b => b.Literal('['),
		b => b.Token("value_list"),
		b => b.SkipWhitespaces(b => b.Literal(']')));

builder.CreateToken("pair")
	.SkipWhitespaces(b => b.Token("string"))
	.SkipWhitespaces(b => b.Literal(':'))
	.Token("value")
	.Pass(v =>
	{
		return KeyValuePair.Create((string)v[0]!, v[2]);
	});

builder.CreateToken("pair_list")
	.ZeroOrMoreSeparated(
		b => b.Token("pair"),
		b => b.SkipWhitespaces(b => b.Literal(',')))
	.Pass(v =>
	{
		return v.Cast<KeyValuePair<string, object>>().ToDictionary();
	});

builder.CreateToken("object")
	.Between(
		b => b.Literal('{'),
		b => b.Token("pair_list"),
		b => b.SkipWhitespaces(b => b.Literal('}')));

var parser = builder.Build();

var json =
"""
{
	"id": 1,
	"name": "Sample Data",
	"created": "2023-01-01T00:00:00",
	"tags": ["tag1", "tag2", "tag3"],
	"isActive": true,
	"nested": {
		"value": 123.456,
		"description": "Nested description"
	}
}
""";

// Match the token directly and produce intermediate value
var result = parser.MatchToken<Dictionary<string, object>>("value", json);
Console.WriteLine(result["name"]); // Outputs: Sample Data

var invalidJson =
"""
{
	"id": 1,
	"name": "Sample Data",
	"created": "2023-01-01T00:00:00",
	"tags": ["tag1", "tag2", "tag3"],,
	"isActive": true,
	"nested": {
		"value": 123.456,
		"description": "Nested description"
	}
}
""";

// Retrieve the furthest error
var error = parser.TryMatchToken("value", invalidJson).Context.CreateErrorGroups().Last!;
Console.WriteLine(error.Column); // 35
Console.WriteLine(error.Line);   // 5

// Also you can check if the input matches token the fastest way, without value calculation:
Console.WriteLine(parser.MatchesToken("value", "[90, 60, true, null]", out int matchedLength)); // true
```

## Finding patterns

The `FindAllMatches` method allows you to extract all occurrences of a pattern from a string, even in complex inputs, while handling optional transformations. Here's an example where will find the `Price: *PRICE* (USD|EUR)` pattern:

```csharp
var builder = new ParserBuilder();

// Skip unnecessary whitespace (you can configure comments here and they will be ignored when matching)
builder.Settings.SkipWhitespaces();

// Create the rule that we will find in text
builder.CreateMainRule()
	.Literal("Price:")
	.Number<double>() // 1
	.LiteralChoice("USD", "EUR") // 2
	.Transform(v =>
	{
		var number = v[1].Value; // Get the number value
		var currency = v[2].Text; // Get the 'USD' or 'EUR' text
		return new { Amount = number, Currency = currency };
	});

var input =
"""
Some log entries.
Price: 42.99 USD
Error: something happened.
Price: 99.50 EUR
Another line.
Price: 2.50 USD
""";

// Find all transformed matches
var prices = builder.Build().FindAllMatches<dynamic>(input).ToList();

foreach (var price in prices)
{
	Console.WriteLine($"Price: {price.Amount}; Currency: {price.Currency}");
}
```

## Errors example

There is how errors are displayed in the default mode:

```
RCParsing.ParsingException : An error occurred during parsing:

The line where the error occurred (position 130):
	"tags": ["tag1", "tag2", "tag3"],,
                   line 5, column 35 ^

',' is unexpected character, expected one of:
  'string'
  literal '}'

... and more errors omitted
```

And there is errors when using the `builder.Settings.UseDebug()` setting:

```
RCParsing.ParsingException : An error occurred during parsing:

['string']: Failed to parse token.
['pair']: Failed to parse sequence rule.
[literal '}']: Failed to parse token.
['object']: Failed to parse sequence rule.

The line where the error occurred (position 130):
	"tags": ["tag1", "tag2", "tag3"],,
                   line 5, column 35 ^

',' is unexpected character, expected one of:
  'string'
  'pair'
  literal '}'
  'object'

['string'] Stack trace (top call recently):
- Sequence 'pair':
    'string' <-- here
    literal ':'
    'value'
- SeparatedRepeat[0..] (allow trailing): 'pair' <-- here
  sep literal ','
- Sequence 'object':
    literal '{'
    SeparatedRepeat[0..] (allow trailing)... <-- here
    literal '}'
- Choice 'value':
    'string'
    'number'
    'boolean'
    'null'
    'array'
    'object' <-- here
- Sequence 'content':
    'value' <-- here
    end of file

[literal '}'] Stack trace (top call recently):
- Sequence 'object':
    literal '{'
    SeparatedRepeat[0..] (allow trailing)...
    literal '}' <-- here
- Choice 'value':
    'string'
    'number'
    'boolean'
    'null'
    'array'
    'object' <-- here
- Sequence 'content':
    'value' <-- here
    end of file

... and more errors omitted

Walk Trace:

... 316 hidden parsing steps. Total: 356 ...
[ENTER]   pos:128   literal '//'
[FAIL]    pos:128   literal '//' failed to match: '],,\r\n\t"isActive...'
[FAIL]    pos:128   Sequence... failed to match: '],,\r\n\t"isActive...'
[FAIL]    pos:128   'skip' failed to match: '],,\r\n\t"isActive...'
[ENTER]   pos:128   literal ','
[FAIL]    pos:128   literal ',' failed to match: '],,\r\n\t"isActive...'
[SUCCESS] pos:106   SeparatedRepeat[0..] (allow trailing)... matched: '"tag1", "tag2", "tag3"' [22 chars]
[ENTER]   pos:128   literal ']'
[SUCCESS] pos:128   literal ']' matched: ']' [1 chars]
[SUCCESS] pos:105   'array' matched: '["tag1", "tag2", "tag3"]' [24 chars]
[SUCCESS] pos:105   'value' matched: '["tag1", "tag2", "tag3"]' [24 chars]
[SUCCESS] pos:97    'pair' matched: '"tags": ["tag1" ..... ", "tag3"]' [32 chars]
[ENTER]   pos:129   'skip'
[ENTER]   pos:129   whitespaces
[FAIL]    pos:129   whitespaces failed to match: ',,\r\n\t"isActive"...'
[ENTER]   pos:129   Sequence...
[ENTER]   pos:129   literal '//'
[FAIL]    pos:129   literal '//' failed to match: ',,\r\n\t"isActive"...'
[FAIL]    pos:129   Sequence... failed to match: ',,\r\n\t"isActive"...'
[FAIL]    pos:129   'skip' failed to match: ',,\r\n\t"isActive"...'
[ENTER]   pos:129   literal ','
[SUCCESS] pos:129   literal ',' matched: ',' [1 chars]
[ENTER]   pos:130   'skip'
[ENTER]   pos:130   whitespaces
[FAIL]    pos:130   whitespaces failed to match: ',\r\n\t"isActive":...'
[ENTER]   pos:130   Sequence...
[ENTER]   pos:130   literal '//'
[FAIL]    pos:130   literal '//' failed to match: ',\r\n\t"isActive":...'
[FAIL]    pos:130   Sequence... failed to match: ',\r\n\t"isActive":...'
[FAIL]    pos:130   'skip' failed to match: ',\r\n\t"isActive":...'
[ENTER]   pos:130   'pair'
[ENTER]   pos:130   'string'
[FAIL]    pos:130   'string' failed to match: ',\r\n\t"isActive":...'
[FAIL]    pos:130   'pair' failed to match: ',\r\n\t"isActive":...'
[SUCCESS] pos:4     SeparatedRepeat[0..] (allow trailing)... matched: '"id": 1,\r\n\t"nam ..... , "tag3"],' [126 chars]
[ENTER]   pos:130   literal '}'
[FAIL]    pos:130   literal '}' failed to match: ',\r\n\t"isActive":...'
[FAIL]    pos:0     'object' failed to match: '{\r\n\t"id": 1,\r\n\t...'
[FAIL]    pos:0     'value' failed to match: '{\r\n\t"id": 1,\r\n\t...'
[FAIL]    pos:0     'content' failed to match: '{\r\n\t"id": 1,\r\n\t...'

... End of walk trace ...
```

# Comparison with Other Parsing Libraries

`RCParsing` is designed to outstand with unique features, and **easy** developer experience, but it performance is good enough to compete with other fastest parser tools.

### Feature Comparison

This table highlights the unique architectural and usability features of each library.

| Feature                    | RCParsing                                   | Pidgin              | Parlot                 | Superpower          | ANTLR4                            |
| :------------------------- | :------------------------------------------ | :------------------ | :--------------------- | :------------------ | :-------------------------------- |
| **Architecture**           | **Scannerless hybrid**                      | Scannerless         | Scannerless            | Lexer-based         | **Lexer-based with modes**        |
| **API**                    | **Fluent, lambda-based**                    | Functional          | Fluent/functional      | Fluent/functional   | **Grammar Files**                 |
| **Barrier/complex Tokens** | **Yes, built-in or manual**                 | None                | None                   | Yes, manual         | Yes, manual                       |
| **Skipping**               | **6 strategies, global or manual**          | Manual              | Global or manual       | Lexer-based         | Lexer-based                       |
| **Error Messages**         | **Extremely Detailed, extendable with API** | Simple              | Manual messages        | Simple              | **Simple by default, extendable** |
| **Minimum .NET Target**    | **.NET Standard 2.0**                       | .NET 7.0            | .NET Standard 2.0      | .NET Standard 2.0   | **.NET Framework 4.5**            |

# Benchmarks

All benchmarks are done via `BenchmarkDotNet`.

Here is machine and runtime information:
```
BenchmarkDotNet v0.15.2, Windows 10 (10.0.19045.3448/22H2/2022Update)
AMD Ryzen 5 5600 3.60GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 9.0.302
  [Host]     : .NET 8.0.18 (8.0.1825.31117), X64 RyuJIT AVX2
  Job-KTXINV : .NET 8.0.18 (8.0.1825.31117), X64 RyuJIT AVX2
```

## JSON AST

The JSON value calculation with the typeset `Dictionary<string, object>`, `object[]`, `string`, `int` and `null`. It uses visitors to transform value from AST (Abstract Syntax Tree).

| Method                                | Mean       | Error      | StdDev     | Ratio | RatioSD | Gen0    | Gen1   | Allocated | Alloc Ratio |
|-------------------------------------- |-----------:|-----------:|-----------:|------:|--------:|--------:|-------:|----------:|------------:|
| JsonBig_RCParsing                     | 188.945 us | 24.1522 us | 10.7237 us |  1.00 |    0.07 |  9.2773 | 2.1973 | 154.57 KB |        1.00 |
| JsonBig_RCParsing_NoValue             | 148.407 us |  1.2563 us |  0.4480 us |  0.79 |    0.04 |  4.3945 | 0.7324 |  72.67 KB |        0.47 |
| JsonBig_RCParsing_Optimized           |  95.255 us |  1.7022 us |  0.6070 us |  0.51 |    0.03 |  9.3994 | 2.0752 | 154.15 KB |        1.00 |
| JsonBig_RCParsing_Optimized_NoValue   |  62.420 us |  0.8320 us |  0.2967 us |  0.33 |    0.02 |  4.3945 | 0.8545 |  72.25 KB |        0.47 |
| JsonBig_ANTLR                         | 184.287 us |  5.1423 us |  2.2832 us |  0.98 |    0.05 | 19.5313 | 7.5684 | 322.84 KB |        2.09 |
| JsonBig_ANTLR_NoValue                 | 128.017 us |  2.3454 us |  1.0414 us |  0.68 |    0.04 | 10.7422 | 3.9063 | 176.01 KB |        1.14 |
|                                       |            |            |            |       |         |         |        |           |             |
| JsonShort_RCParsing                   |   9.252 us |  0.0941 us |  0.0335 us |  1.00 |    0.00 |  0.5493 |      - |   9.19 KB |        1.00 |
| JsonShort_RCParsing_NoValue           |   7.557 us |  0.0539 us |  0.0239 us |  0.82 |    0.00 |  0.2975 |      - |   4.89 KB |        0.53 |
| JsonShort_RCParsing_Optimized         |   5.480 us |  0.0743 us |  0.0330 us |  0.59 |    0.00 |  0.5341 | 0.0076 |   8.77 KB |        0.95 |
| JsonShort_RCParsing_Optimized_NoValue |   3.508 us |  0.0413 us |  0.0184 us |  0.38 |    0.00 |  0.2708 | 0.0038 |   4.47 KB |        0.49 |
| JsonShort_ANTLR                       |  10.525 us |  0.1133 us |  0.0503 us |  1.14 |    0.01 |  1.1444 | 0.0305 |  18.91 KB |        2.06 |
| JsonShort_ANTLR_NoValue               |   7.198 us |  0.0637 us |  0.0283 us |  0.78 |    0.00 |  0.6332 | 0.0229 |  10.35 KB |        1.13 |

Notes:

- `RCParsing` uses its default configuration, without any optimizations and settings applied.
- `RCParsing_Optimized` uses `UseInlining()`, `UseFirstCharacterMatch()`, `IgnoreErrors()` and `SkipWhitespacesOptimized()` settings.
- `*_NoValue` methods does not calculates a value from AST.
- `JsonShort` methods uses ~20 lines of hardcoded (not generated) JSON with simple content.
- `JsonBig` methods uses ~180 lines of hardcoded (not generated) JSON with various content (deep, long objects/arrays).

## JSON Combinators

The JSON value calculation with the typeset `Dictionary<string, object>`, `object[]`, `string`, `int` and `null`. It uses token combination style for immediate transformations without AST.

| Method                      | Mean           | Error        | StdDev       | Ratio | RatioSD | Gen0     | Gen1    | Allocated | Alloc Ratio |
|---------------------------- |---------------:|-------------:|-------------:|------:|--------:|---------:|--------:|----------:|------------:|
| JsonBig_RCParsing           |    29,500.3 ns |    768.38 ns |    274.01 ns |  1.00 |    0.01 |   2.5635 |  0.1831 |   43096 B |        1.00 |
| JsonBig_RCParsing_NoValue   |    18,074.8 ns |    973.83 ns |    432.39 ns |  0.61 |    0.01 |   0.5798 |       - |    9704 B |        0.23 |
| JsonBig_Parlot              |    42,289.1 ns |  1,921.97 ns |    853.37 ns |  1.43 |    0.03 |   1.9531 |  0.1221 |   32848 B |        0.76 |
| JsonBig_Pidgin              |   216,862.3 ns |  6,164.11 ns |  2,736.90 ns |  7.35 |    0.11 |   3.9063 |  0.2441 |   66816 B |        1.55 |
| JsonBig_Superpower          | 1,245,499.8 ns | 39,381.24 ns | 14,043.73 ns | 42.22 |    0.57 |  39.0625 |  5.8594 |  653627 B |       15.17 |
| JsonBig_Sprache             | 1,235,789.1 ns | 42,793.40 ns | 19,000.53 ns | 41.89 |    0.70 | 232.4219 | 27.3438 | 3899736 B |       90.49 |
|                             |                |              |              |       |         |          |         |           |             |
| JsonShort_RCParsing         |     1,576.2 ns |    137.82 ns |     49.15 ns |  1.00 |    0.04 |   0.1354 |       - |    2280 B |        1.00 |
| JsonShort_RCParsing_NoValue |       976.4 ns |     24.48 ns |     10.87 ns |  0.62 |    0.02 |   0.0362 |       - |     616 B |        0.27 |
| JsonShort_Parlot            |     2,482.8 ns |     79.54 ns |     28.37 ns |  1.58 |    0.05 |   0.1144 |       - |    1960 B |        0.86 |
| JsonShort_Pidgin            |    11,715.4 ns |    538.48 ns |    239.09 ns |  7.44 |    0.26 |   0.2136 |       - |    3664 B |        1.61 |
| JsonShort_Superpower        |    68,134.7 ns |  1,892.34 ns |    840.21 ns | 43.26 |    1.33 |   1.9531 |       - |   34117 B |       14.96 |
| JsonShort_Sprache           |    65,411.8 ns |  4,543.47 ns |  2,017.33 ns | 41.53 |    1.69 |  12.6953 |  0.2441 |  213168 B |       93.49 |

Notes:

- `RCParsing` uses complex manual tokens with immediate transformations instead of rules, and `UseFirstCharacterMatch()` setting.
- `RCParsing_NoValue` method does not calculates a value, just validation.
- `Parlot` uses `Compiled()` version of parser.
- `JsonShort` methods uses ~20 lines of hardcoded (not generated) JSON with simple content.
- `JsonBig` methods uses ~180 lines of hardcoded (not generated) JSON with various content (deep, long objects/arrays).

## Expressions

The `int` value calculation from expression with parentheses `()`, spaces and operators `+-/*` with precedence.

| Method                                     | Mean         | Error        | StdDev      | Ratio | RatioSD | Gen0    | Gen1   | Allocated | Alloc Ratio |
|------------------------------------------- |-------------:|-------------:|------------:|------:|--------:|--------:|-------:|----------:|------------:|
| ExpressionBig_RCParsing                    | 312,862.7 ns | 25,617.42 ns | 3,964.32 ns |  1.00 |    0.02 | 20.0195 | 9.2773 |  337840 B |        1.00 |
| ExpressionBig_RCParsing_Optimized          | 184,416.5 ns |  5,100.67 ns |   789.33 ns |  0.59 |    0.01 | 20.0195 | 9.0332 |  337688 B |        1.00 |
| ExpressionBig_RCParsing_TokenCombination   |  50,649.5 ns |  1,092.77 ns |   283.79 ns |  0.16 |    0.00 |  4.1504 | 0.0610 |   70288 B |        0.21 |
| ExpressionBig_Parlot                       |  63,474.8 ns |  1,106.65 ns |   287.39 ns |  0.20 |    0.00 |  3.2959 |      - |   56608 B |        0.17 |
| ExpressionBig_Pidgin                       | 677,906.4 ns |  9,810.32 ns | 2,547.71 ns |  2.17 |    0.03 |  0.9766 |      - |   23536 B |        0.07 |
|                                            |              |              |             |       |         |         |        |           |             |
| ExpressionShort_RCParsing                  |   2,554.1 ns |     96.99 ns |    25.19 ns |  1.00 |    0.01 |  0.2213 |      - |    3736 B |        1.00 |
| ExpressionShort_RCParsing_Optimized        |   1,724.9 ns |     46.94 ns |    12.19 ns |  0.68 |    0.01 |  0.2136 |      - |    3584 B |        0.96 |
| ExpressionShort_RCParsing_TokenCombination |     467.4 ns |     10.97 ns |     2.85 ns |  0.18 |    0.00 |  0.0391 |      - |     656 B |        0.18 |
| ExpressionShort_Parlot                     |     624.4 ns |     29.49 ns |     7.66 ns |  0.24 |    0.00 |  0.0534 |      - |     896 B |        0.24 |
| ExpressionShort_Pidgin                     |   6,462.9 ns |    198.39 ns |    51.52 ns |  2.53 |    0.03 |  0.0153 |      - |     344 B |        0.09 |

Notes:

- `RCParsing` uses its default configuration, without any optimizations and settings applied.
- `RCParsing_Optimized` uses `UseInlining()`, `IgnoreErrors()` and `SkipWhitespacesOptimized()` settings.
- `RCParsing_TokenCombination` uses complex manual tokens with immediate transformations instead of rules, and `UseFirstCharacterMatch()` setting.
- `Parlot` uses `Compiled()` version of parser.
- `ExpressionShort` methods uses single line with 4 operators of hardcoded (not generated) expression.
- `ExpressionBig` methods uses single line with ~400 operators of hardcoded (not generated) expression.

## Regex

Matching identifiers and emails in the plain text.

| Method                               | Mean         | Error        | StdDev       | Ratio | RatioSD | Gen0    | Gen1   | Allocated | Alloc Ratio |
|------------------------------------- |-------------:|-------------:|-------------:|------:|--------:|--------:|-------:|----------:|------------:|
| EmailsBig_RCParsing                  | 276,709.9 ns | 19,868.79 ns |  5,159.86 ns |  1.00 |    0.02 |  0.4883 |      - |   14728 B |        1.00 |
| EmailsBig_Regex                      |  29,637.2 ns |  7,153.41 ns |  1,857.72 ns |  0.11 |    0.01 |  1.5564 | 0.1221 |   26200 B |        1.78 |
|                                      |              |              |              |       |         |         |        |           |             |
| EmailsShort_RCParsing                |   7,171.8 ns |  1,198.18 ns |    311.16 ns |  1.00 |    0.06 |  0.0839 |      - |    1408 B |        1.00 |
| EmailsShort_Regex                    |     941.0 ns |     13.24 ns |      3.44 ns |  0.13 |    0.01 |  0.0601 |      - |    1008 B |        0.72 |
|                                      |              |              |              |       |         |         |        |           |             |
| IdentifiersBig_RCParsing             | 161,302.4 ns |  1,177.21 ns |    305.72 ns |  1.00 |    0.00 |  5.8594 |      - |   99328 B |        1.00 |
| IdentifiersBig_Regex                 |  70,528.7 ns |  3,126.21 ns |    811.87 ns |  0.44 |    0.00 | 11.1084 | 3.6621 |  187248 B |        1.89 |
|                                      |              |              |              |       |         |         |        |           |             |
| IdentifiersShort_RCParsing           |   3,990.3 ns |     74.96 ns |     19.47 ns |  1.00 |    0.01 |  0.2365 |      - |    4048 B |        1.00 |
| IdentifiersShort_Regex               |   2,707.9 ns |    310.74 ns |     80.70 ns |  0.68 |    0.02 |  0.3624 | 0.0076 |    6104 B |        1.51 |

Notes:

- `RCParsing` uses naive pattern for matching, without any optimization settings applied.
- `Regex` uses `RegexOptions.Compiled` flags.
- `Identifiers` pattern is `[a-zA-Z_][a-zA-Z0-9_]*`.
- `Emails` pattern is `[a-zA-Z0-9]+@[a-zA-Z0-9]+\.[a-zA-Z0-9]+`.

## GraphQL

Just GraphQL parsing without transformations from AST. GraphQL is a mid-complex language that can be described in 600 lines of ANTLR's version of BNF notation. 

| Method                                 | Mean        | Error       | StdDev     | Ratio | RatioSD | Gen0     | Gen1     | Gen2    | Allocated  | Alloc Ratio |
|--------------------------------------- |------------:|------------:|-----------:|------:|--------:|---------:|---------:|--------:|-----------:|------------:|
| QueryBig_RCParsing_Default             | 1,636.38 us |  34.814 us | 12.415 us |  1.00 |    0.01 |  21.4844 |   5.8594 |       - |  355.81 KB |        1.00 |
| QueryBig_RCParsing_Optimized           |   389.23 us |   2.318 us |  0.827 us |  0.24 |    0.00 |  20.9961 |   5.3711 |       - |  345.59 KB |        0.97 |
| QueryBig_RCParsing_Memoized            | 2,412.40 us | 134.219 us | 47.864 us |  1.47 |    0.03 | 109.3750 | 101.5625 | 78.1250 | 2524.76 KB |        7.10 |
| QueryBig_RCParsing_MemoizedOptimized   | 1,476.32 us |  35.288 us | 15.668 us |  0.90 |    0.01 |  66.4063 |  60.5469 | 39.0625 | 1354.99 KB |        3.81 |
| QueryBig_ANTLR                         | 1,548.27 us | 183.888 us | 81.647 us |  0.95 |    0.05 |  35.1563 |  11.7188 |       - |  590.55 KB |        1.66 |
|                                        |             |             |            |       |         |          |          |         |            |             |
| QueryShort_RCParsing_Default           |   220.65 us |  50.098 us | 22.244 us |  1.01 |    0.14 |   2.9297 |   0.2441 |       - |   48.53 KB |        1.00 |
| QueryShort_RCParsing_Optimized         |    43.09 us |   0.846 us |  0.302 us |  0.20 |    0.02 |   2.3193 |   0.1221 |       - |   38.31 KB |        0.79 |
| QueryShort_RCParsing_Memoized          |   314.58 us |  28.454 us | 12.634 us |  1.44 |    0.15 |  15.1367 |  11.7188 |  5.3711 |  280.72 KB |        5.78 |
| QueryShort_RCParsing_MemoizedOptimized |    80.62 us |   5.224 us |  2.320 us |  0.37 |    0.04 |   8.9111 |   2.1973 |       - |  146.23 KB |        3.01 |
| QueryShort_ANTLR                       |    74.41 us |   4.804 us |  1.713 us |  0.34 |    0.03 |   5.9814 |   0.7324 |       - |    99.2 KB |        2.04 |

Notes:

- `RCParsing` uses its default configuration, without any optimizations and settings applied.
- `RCParsing_Optimized` uses `UseInlining()`, `IgnoreErrors()` and `UseFirstCharacterMatch()` settings.
- `RCParsing_Memoized` uses `UseCaching()` setting.
- `RCParsing_MemoizedOptimized` uses `UseInlining()`, `IgnoreErrors()`, `UseFirstCharacterMatch()` and `UseCaching()` settings.
- `RCParsing` grammar was ported from this [ANTLR Grammar](https://github.com/antlr/grammars-v4/blob/master/graphql/GraphQL.g4).
- `QueryShort` methods uses ~40 lines of GraphQL query.
- `QueryBig` methods uses ~400 lines of GraphQL query with various content (all syntax structures, long and deep queries).

## Python

Yes, seriously, the entire Python 3.13 parsing, without transformations from AST. Involves barrier tokens for RCParsing and custom lexer for ANTLR.

| Method                                  | Mean        | Error       | StdDev    | Ratio | RatioSD | Gen0     | Gen1     | Gen2    | Allocated   | Alloc Ratio |
|---------------------------------------- |------------:|------------:|----------:|------:|--------:|---------:|---------:|--------:|------------:|------------:|
| PythonBig_RCParsing_Default             | 24,407.3 us | 1,080.10 us | 385.17 us |  1.00 |    0.02 | 281.2500 | 125.0000 |       - |  6789.57 KB |        1.00 |
| PythonBig_RCParsing_Optimized           |  5,476.6 us |    79.83 us |  28.47 us |  0.22 |    0.00 | 226.5625 | 140.6250 |       - |  3975.68 KB |        0.59 |
| PythonBig_RCParsing_Memoized            | 23,637.3 us | 1,111.01 us | 493.29 us |  0.97 |    0.02 | 312.5000 | 281.2500 | 156.2500 | 22863.17 KB |        3.37 |
| PythonBig_RCParsing_MemoizedOptimized   | 11,365.4 us |   529.15 us | 234.95 us |  0.47 |    0.01 | 234.3750 | 218.7500 |  93.7500 | 11965.22 KB |        1.76 |
| PythonBig_ANTLR                         |  5,888.1 us |   114.49 us |  50.83 us |  0.24 |    0.00 | 406.2500 | 281.2500 |       - |  6699.11 KB |        0.99 |
|                                         |             |             |           |       |         |          |          |         |             |             |
| PythonShort_RCParsing_Default           |  3,102.6 us |   108.62 us |  48.23 us |  1.00 |    0.02 |  39.0625 |  11.7188 |       - |  1545.94 KB |        1.00 |
| PythonShort_RCParsing_Optimized         |    607.7 us |    17.94 us |   6.40 us |  0.20 |    0.00 |  28.3203 |   6.8359 |       - |   475.81 KB |        0.31 |
| PythonShort_RCParsing_Memoized          |  1,323.6 us |   105.64 us |  37.67 us |  0.43 |    0.01 |  27.3438 |  21.4844 |  7.8125 |  1243.52 KB |        0.80 |
| PythonShort_RCParsing_MemoizedOptimized |    681.4 us |    26.79 us |  11.90 us |  0.22 |    0.00 |  19.5313 |  15.6250 |  3.9063 |   634.28 KB |        0.41 |
| PythonShort_ANTLR                       |    576.8 us |    10.12 us |   4.49 us |  0.19 |    0.00 |  46.8750 |  12.6953 |       - |   780.65 KB |        0.50 |

Notes:

- `RCParsing` uses its default configuration, without any optimizations and settings applied.
- `RCParsing_Optimized` uses `UseInlining()`, `IgnoreErrors()` and `UseFirstCharacterMatch()` settings.
- `RCParsing_Memoized` uses `UseCaching()` setting.
- `RCParsing_MemoizedOptimized` uses `UseInlining()`, `IgnoreErrors()`, `UseFirstCharacterMatch()` and `UseCaching()` settings.
- `RCParsing` grammar was ported using this [ANTLR Grammar](https://github.com/antlr/grammars-v4/blob/master/graphql/GraphQL.g4) and [Python Reference Grammar](https://docs.python.org/3.13/reference/grammar.html).
- `PythonShort` methods uses ~20 lines of Python code, see [source](https://github.com/python/cpython/blob/3.13/Lib/antigravity.py).
- `PythonBig` methods uses ~430 lines of Python code, see [source](https://github.com/python/cpython/blob/3.13/Lib/fileinput.py).

*More benchmarks will be later here...*

# Projects using RCParsing

- [RCLargeLangugeModels](https://github.com/RomeCore/RCLargeLanguageModels): Used for `LLT`, the template Razor-like language.

*Using RCParsing in your project? We'd love to feature it here! Submit a pull request to add your project to the list.*

# Roadmap

The future development of `RCParsing` is focused on:
- **Performance:** Continued profiling and optimization, especially for large files with deep structures.
- **API Ergonomics:** Introducing even more expressive and fluent methods (such as expression builder).
- **New Built-in Rules:** Adding common patterns (e.g., number with wide range of notations).
- **Visualization Tooling:** Exploring tools for debugging and visualizing resulting AST.
- **Grammar Transformers**: Builder extensions that can be used to optimize parsers, eliminate left recursion and more.
- **Semantic analysis**: Multi-stage tools that simplifies AST semantic analysis.
- **NFA Algorithm**: Adaptive parsing algorithm, which is more powerful for parsing complex rules.

# Contributing

### Contributions are welcome!

This framework is born recently (2 months ago) and some little features may not be tested and be buggy.

If you have an idea about this project, you can report it to `Issues`.  
For contributing code, please fork the repository and make your changes in a new branch. Once you're ready, create a pull request to merge your changes into the main branch. Pull requests should include a clear description of what was changed and why.
