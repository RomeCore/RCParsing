---
title: Initialization flags, debugging and performance
icon: chart-line
---

Some settings in the parser elements (tokens and rules) can be *static* (unlike *runtime* settings that support inheritance, e.g. a skip-rule, skip strategy and error handling) and may be applied to specific elements at the **compiling** stage of building (the `builder.Build()` call).

You can apply initialization flags on parser elements using `Setting` property on builder:
```csharp
builder.Settings.UseInitFlags(...);
```

There is example of applying `EnableMemoization` initialization flag:
```csharp
builder.Settings.UseInitFlags(ParserInitFlags.EnableMemoization);
```

And there is some of shortcut/sugar versions:
```csharp
builder.Settings.UseInlining(); // Inlines some rules instead of calling the Parser
builder.Settings.UseFirstCharacterMatch(); // Will choose rules based on lookahead, not effective on simple grammars
builder.Settings.UseCaching(); // All elements will use memoization, impacts on performance but crucial for complex grammars

builder.Settings.WriteStackTrace(); // All elements will record stack trace, providing a brief look at the structure of the current rule context
builder.Settings.RecordWalkTrace(); // All elements will record walk trace, the list of logs displaying what rules was trying to parse with useful information
builder.Settings.DetailedErrors(); // When parser throws errors, they will display more information
builder.Settings.ErrorFormatting(
	ErrorFormattingFlags.DisplayRules |
	ErrorFormattingFlags.DisplayMessages |
	ErrorFormattingFlags.MoreGroups); // DetailedErrors is the sugar for this
builder.Settings.UseDebug(); // Uses both WriteStackTrace and DetailedErrors

builder.Settings.KeepOnlyLastErrors(); // Default: error list is cleared when a deeper error position is reached
builder.Settings.KeepAllErrors(); // Keep every recorded error, including the ones at earlier positions
```

`KeepOnlyLastErrors()` and `KeepAllErrors()` are parser-wide error-retention switches rather than initialization flags (see [Settings and their override modes](settings-and-their-override-modes)). Keeping only the last errors is the default and keeps the error list small on grammars with heavy backtracking.

If you use one previous methods, initialization flags will be applied to *ALL* parser elements.

*Want to apply these flags more precisely?*  
There is example how to apply `StackTraceWriting` initialization flag on the `TokenParserRule` that holds `WhitespacesTokenPattern`:

```csharp
builder.Settings.UseInitFlagsOn(ParserInitFlags.StackTraceWriting,
	elem => elem is TokenParserRule tokenRule &&
	tokenRule.TokenPattern is WhitespacesTokenPattern);
```

Here is default error example on JSON grammar (ooops, i put extra comma in object definition):

```
RCParsing.ParsingException : An error occurred during parsing:

The line where the error occurred:
	"tags": ["tag1", "tag2", "tag3"],,
                   line 5, column 35 ^

',' is unexpected character, expected one of:
  'string'
  literal: '}'

...and more errors omitted.
```

And here is errors with `UseDebug()` setting applied:

```
RCParsing.ParsingException : An error occurred during parsing:

'string': Failed to parse token.
'pair': Failed to parse sequence rule.
(SeparatedRepeat[0..]...): Expected element after separator, but found none.

The line where the error occurred (position 109):
	"tags": ["tag1", "tag2", "tag3"],,
                   line 5, column 35 ^

',' is unexpected character, expected one of:
  'string'
  'pair'
  SeparatedRepeat[0..]: 'pair' sep literal ','

['string'] Stack trace (top call recently):
- Sequence 'pair':
    'string' <-- here
    literal ':'
    'value'
- SeparatedRepeat[0..]: 'pair' <-- here
  sep literal ','
- Sequence 'object':
    literal '{'
    SeparatedRepeat[0..]... <-- here
    literal '}'
- Choice 'value':
    'string'
    'number'
    'boolean'
    'null'
    'array'
    'object' <-- here
- Sequence:
    'value' <-- here
    end of file

... and more errors omitted

Walk Trace:

... 310 hidden parsing steps. Total: 340 ...
[SUCCESS] pos:107   literal ']' matched: ']' [1 chars]
[SUCCESS] pos:84    'array' matched: '["tag1", "tag2", "tag3"]' [24 chars]
[SUCCESS] pos:84    'value' matched: '["tag1", "tag2", "tag3"]' [24 chars]
[SUCCESS] pos:76    'pair' matched: '"tags": ["tag1" ..... ", "tag3"]' [32 chars]
[ENTER]   pos:108   'skip'
[ENTER]   pos:108   whitespaces
[FAIL]    pos:108   whitespaces failed to match: ',,\r\n\t"isActive"...'
[ENTER]   pos:108   Sequence...
[ENTER]   pos:108   literal '//'
[FAIL]    pos:108   literal '//' failed to match: ',,\r\n\t"isActive"...'
[FAIL]    pos:108   Sequence... failed to match: ',,\r\n\t"isActive"...'
[FAIL]    pos:108   'skip' failed to match: ',,\r\n\t"isActive"...'
[ENTER]   pos:108   literal ','
[SUCCESS] pos:108   literal ',' matched: ',' [1 chars]
[ENTER]   pos:109   'skip'
[ENTER]   pos:109   whitespaces
[FAIL]    pos:109   whitespaces failed to match: ',\r\n\t"isActive":...'
[ENTER]   pos:109   Sequence...
[ENTER]   pos:109   literal '//'
[FAIL]    pos:109   literal '//' failed to match: ',\r\n\t"isActive":...'
[FAIL]    pos:109   Sequence... failed to match: ',\r\n\t"isActive":...'
[FAIL]    pos:109   'skip' failed to match: ',\r\n\t"isActive":...'
[ENTER]   pos:109   'pair'
[ENTER]   pos:109   'string'
[FAIL]    pos:109   'string' failed to match: ',\r\n\t"isActive":...'
[FAIL]    pos:109   'pair' failed to match: ',\r\n\t"isActive":...'
[FAIL]    pos:4     SeparatedRepeat[0..]... failed to match: '"id": 1,\r\n\t"nam...'
[FAIL]    pos:0     'object' failed to match: '{\r\n\t"id": 1,\r\n\t...'
[FAIL]    pos:0     'value' failed to match: '{\r\n\t"id": 1,\r\n\t...'
[FAIL]    pos:0     Sequence... failed to match: '{\r\n\t"id": 1,\r\n\t...'

... End of walk trace ...
```

There is JSON benchmark demonstrating how different settings impacts on performance:

| Method               | Mean        | Error      | StdDev    | Ratio | RatioSD | Gen0     | Gen1     | Gen2     | Allocated  | Alloc Ratio |
|--------------------- |------------:|-----------:|----------:|------:|--------:|---------:|---------:|---------:|-----------:|------------:|
| Default              |   190.90 us |   7.126 us |  2.541 us |  1.00 |    0.02 |   9.2773 |   1.9531 |        - |  154.57 KB |        1.00 |
| NoValue              |   166.51 us |  22.353 us |  7.971 us |  0.87 |    0.04 |   4.3945 |   0.7324 |        - |   72.67 KB |        0.47 |
| OptimizedWhitespaces |   198.54 us |   9.262 us |  3.303 us |  1.04 |    0.02 |   9.2773 |   1.9531 |        - |  154.57 KB |        1.00 |
| Inlined              |   147.51 us |   6.407 us |  2.845 us |  0.77 |    0.02 |   9.2773 |   1.9531 |        - |  154.57 KB |        1.00 |
| FirstCharacterMatch  |   152.54 us |   2.868 us |  1.274 us |  0.80 |    0.01 |   9.2773 |   2.1973 |        - |   154.3 KB |        1.00 |
| IgnoreErrors         |   189.52 us |   3.951 us |  1.754 us |  0.99 |    0.01 |   9.2773 |   1.9531 |        - |  154.15 KB |        1.00 |
| StackTrace           |   225.95 us |   6.631 us |  2.365 us |  1.18 |    0.02 |  17.8223 |   3.4180 |        - |  291.68 KB |        1.89 |
| WalkTrace            |   338.20 us |   8.664 us |  3.090 us |  1.77 |    0.03 |  87.8906 |  75.6836 |  72.7539 |  538.93 KB |        3.49 |
| LazyAST              |   233.67 us |   9.939 us |  4.413 us |  1.22 |    0.03 |  16.8457 |   8.7891 |        - |  279.09 KB |        1.81 |
| Memoized             |   561.62 us | 143.446 us | 63.691 us |  2.94 |    0.31 | 109.8633 | 109.3750 |  92.2852 |  665.34 KB |        4.30 |
| FastestNoValue       |    93.24 us |   4.640 us |  2.060 us |  0.49 |    0.01 |   4.3945 |   0.8545 |        - |   72.25 KB |        0.47 |
| Fastest              |   125.60 us |   1.767 us |  0.785 us |  0.66 |    0.01 |   9.3994 |   2.0752 |        - |  154.15 KB |        1.00 |
| Slowest              | 1,214.75 us | 158.489 us | 70.370 us |  6.36 |    0.35 | 187.5000 | 184.5703 | 148.4375 | 1311.24 KB |        8.48 |

Note: `*NoValue` method doesn't calculate value via transformation functions, just parsing text and returns AST.